using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Emgu.CV;
using Emgu.CV.Structure;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Renci.SshNet;

namespace SiLite
{
	[Serializable]
	public class PiCamera
	{
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct ImageHeader
		{
			public const uint EXPECTED_MAGIC = 1229801299u;

			public uint Magic;

			public uint Width;

			public uint Height;

			public uint Format;

			public uint DataSize;
		}

		private static class PiImageFormat
		{
			public const uint BGR = 1u;

			public const uint JPEG = 2u;
		}

		public string Name = "";

		public int width;

		public int height;

		public bool isDeviceOnline;

		public double exposureTime;

		public string SshUser = "rivion";

		public string SshPassword = "rivionai";

		public int SshPort = 22;

		public string ServiceName = "pi-cam";

		public bool HdrEnable;

		public float HdrBrightness;

		public float HdrContrast = 1f;

		[NonSerialized]
		private Image<Gray, byte> image;

		[NonSerialized]
		private object _imageLock;

		[NonSerialized]
		private volatile bool _isLiveStreaming;

		[NonSerialized]
		private CancellationTokenSource _liveCts;

		[NonSerialized]
		private TcpClient _liveClient;

		[NonSerialized]
		private object _ioLock;

		[NonSerialized]
		private int _restartRunning;

		[NonSerialized]
		private string _lastCaptureError;

		/// <summary>Işık rengi adı: ışıksız çekim (PLC ışığı kullanılırken).</summary>
		public const string LightOff = "Off";

		/// <summary>Kamera kapalı ya da ağdan ulaşılamıyorsa Windows'un ~21 sn'lik bağlantı beklemesi yerine bu kadar beklenir.</summary>
		private const int ConnectTimeoutMs = 3000;

		/// <summary>Aynı kameraya giden komutlar sırayla gider; sıradaki komut en çok bu kadar bekler.</summary>
		private const int QueueWaitMs = 30000;

		private enum Failure
		{
			None,
			Busy,
			Unreachable,
			Refused,
			NoReply,
			Device,
			Transfer
		}

		public string Ip { get; set; }

		public int CommandPort { get; set; }

		public int ImagePort { get; set; }

		public int TimeoutMs { get; set; }

		public int LivePort { get; set; } = 5557;

		private object ImageLock
		{
			get
			{
				if (_imageLock == null)
				{
					Interlocked.CompareExchange(ref _imageLock, new object(), null);
				}
				return _imageLock;
			}
		}

		/// <summary>
		/// Kameraya giden komut + görüntü alışverişi bu kilitle tek tek yapılır. Ana ekran Trig'i, adım penceresi,
		/// ölçüm ve program seçilince yapılan durum sorgusu aynı anda gelirse Pi'de görüntü portu karışıp kilitleniyordu.
		/// </summary>
		private object IoLock
		{
			get
			{
				if (_ioLock == null)
				{
					Interlocked.CompareExchange(ref _ioLock, new object(), null);
				}
				return _ioLock;
			}
		}

		/// <summary>Son başarısız çekimin nedeni (başarılı çekimde boş).</summary>
		public string LastCaptureError => _lastCaptureError ?? "";

		/// <summary>Komut yanıtı için bekleme: ayarlı süre, en az 3 en çok 10 sn (eskiden 30 sn; kamera takılınca hat da duruyordu).</summary>
		private int CommandTimeoutMs => Math.Max(3000, Math.Min(TimeoutMs, 10000));

		public virtual bool IsLiveStreaming => _isLiveStreaming;

		public Mat getImageMat
		{
			get
			{
				lock (ImageLock)
				{
					return (image != null) ? image.Mat : null;
				}
			}
		}

		public IntPtr getImagePtr
		{
			get
			{
				lock (ImageLock)
				{
					return (image != null) ? image.Mat.Ptr : IntPtr.Zero;
				}
			}
		}

		public Image<Gray, byte> getImage
		{
			get
			{
				lock (ImageLock)
				{
					if (image == null)
					{
						return null;
					}
					return new Image<Gray, byte>(image.Mat.Bitmap);
				}
			}
		}

		public PiCamera(string name, string ip)
		{
			Name = name;
			Ip = ip;
			CommandPort = 5555;
			ImagePort = 5556;
			TimeoutMs = 30000;
			ApplyDefaults();
		}

		public PiCamera()
		{
			CommandPort = 5555;
			ImagePort = 5556;
			TimeoutMs = 30000;
			ApplyDefaults();
		}

		[OnDeserialized]
		private void OnDeserialized(StreamingContext ctx)
		{
			ApplyDefaults();
		}

		private void ApplyDefaults()
		{
			if (string.IsNullOrEmpty(SshUser))
			{
				SshUser = "rivion";
			}
			if (string.IsNullOrEmpty(SshPassword))
			{
				SshPassword = "rivionai";
			}
			if (SshPort == 0)
			{
				SshPort = 22;
			}
			if (string.IsNullOrEmpty(ServiceName))
			{
				ServiceName = "pi-cam";
			}
			if (LivePort == 0)
			{
				LivePort = 5557;
			}
			if (HdrContrast == 0f)
			{
				HdrContrast = 1f;
			}
		}

		private JObject SendCommand(object cmdObj, int? timeoutMs = null)
		{
			JObject reply = TrySendCommand(cmdObj, timeoutMs ?? CommandTimeoutMs, out string error, out Failure _);
			if (reply == null)
			{
				UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] " + error, clearBeforeText: false, isFault: false);
			}
			return reply;
		}

		/// <summary>Komutu gönderir, tek satır JSON yanıtı okur. Ağ hatasında null döner, nedeni error/failure'dadır.</summary>
		private JObject TrySendCommand(object cmdObj, int timeoutMs, out string error, out Failure failure)
		{
			error = null;
			failure = Failure.None;
			if (!Monitor.TryEnter(IoLock, QueueWaitMs))
			{
				error = "kamera meşgul (önceki komut " + QueueWaitMs / 1000 + " sn içinde bitmedi)";
				failure = Failure.Busy;
				return null;
			}
			try
			{
				TcpClient tcpClient;
				try
				{
					tcpClient = ConnectOnce(Ip, CommandPort, ConnectTimeoutMs);
				}
				catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionRefused)
				{
					error = "kamera servisi çalışmıyor (" + Ip + ":" + CommandPort + " bağlantıyı reddetti)";
					failure = Failure.Refused;
					return null;
				}
				catch (Exception ex)
				{
					error = "ağdan ulaşılamıyor (" + Ip + ":" + CommandPort + ", " + ConnectTimeoutMs / 1000 + " sn): " + ex.Message + " — kabloyu ve PC'nin IP ayarını kontrol edin";
					failure = Failure.Unreachable;
					return null;
				}
				using (tcpClient)
				{
					try
					{
						tcpClient.ReceiveTimeout = timeoutMs;
						tcpClient.SendTimeout = timeoutMs;
						NetworkStream networkStream = tcpClient.GetStream();
						byte[] bytes = Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(cmdObj) + "\n");
						networkStream.Write(bytes, 0, bytes.Length);
						string text = ReadJsonLine(networkStream);
						if (string.IsNullOrWhiteSpace(text))
						{
							error = "kamera servisi boş yanıt verdi";
							failure = Failure.NoReply;
							return null;
						}
						return JObject.Parse(text);
					}
					catch (IOException ex)
					{
						error = IsSocketTimeout(ex) ? ("kamera servisi " + timeoutMs / 1000 + " sn içinde yanıt vermedi") : ("bağlantı koptu: " + ex.Message);
						failure = Failure.NoReply;
						return null;
					}
					catch (Exception ex)
					{
						error = "kamera yanıtı okunamadı: " + ex.Message;
						failure = Failure.Device;
						return null;
					}
				}
			}
			finally
			{
				Monitor.Exit(IoLock);
			}
		}

		private static bool IsSocketTimeout(Exception ex)
		{
			return (ex.InnerException as SocketException)?.SocketErrorCode == SocketError.TimedOut;
		}

		/// <summary>Tek bağlantı denemesi, en çok timeoutMs bekler (TcpClient.Connect ulaşılamayan adreste ~21 sn bekletir).</summary>
		private static TcpClient ConnectOnce(string ip, int port, int timeoutMs)
		{
			TcpClient tcpClient = new TcpClient();
			try
			{
				IAsyncResult asyncResult = tcpClient.BeginConnect(ip, port, null, null);
				if (!asyncResult.AsyncWaitHandle.WaitOne(timeoutMs))
				{
					throw new TimeoutException("bağlantı zaman aşımı");
				}
				tcpClient.EndConnect(asyncResult);
				return tcpClient;
			}
			catch
			{
				tcpClient.Close();
				throw;
			}
		}

		public virtual JObject GetStatus()
		{
			JObject jObject = SendCommand(new
			{
				cmd = "get_status"
			});
			if (jObject != null && (string)jObject["status"] == "ok")
			{
				ImagePort = jObject.Value<int?>("image_port") ?? ImagePort;
				string a = jObject.Value<string>("state") ?? string.Empty;
				isDeviceOnline = !string.Equals(a, "ERROR", StringComparison.OrdinalIgnoreCase);
			}
			else
			{
				isDeviceOnline = false;
			}
			return jObject;
		}

		public bool SetCapture(uint exposureUs, bool jpeg = true, int jpegQuality = 90)
		{
			return SetCapture(exposureUs, HdrEnable, HdrBrightness, HdrContrast, jpeg, jpegQuality);
		}

		public virtual bool SetCapture(uint exposureUs, bool hdrEnable, float hdrBrightness = 0f, float hdrContrast = 1f, bool jpeg = true, int jpegQuality = 90)
		{
			try
			{
				int jpeg_quality = Math.Max(30, Math.Min(100, jpegQuality));
				float num = Math.Max(-1f, Math.Min(1f, hdrBrightness));
				float num2 = Math.Max(0f, Math.Min(32f, hdrContrast));
				JObject jObject = SendCommand(new
				{
					cmd = "set_capture",
					exposure_us = exposureUs,
					jpeg = jpeg,
					jpeg_quality = jpeg_quality,
					hdr_enable = hdrEnable,
					brightness = num,
					contrast = num2
				});
				if (jObject == null)
				{
					return false;
				}
				if ((string)jObject["status"] != "ok")
				{
					UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "set_capture failed", clearBeforeText: false, isFault: false);
					return false;
				}
				exposureTime = exposureUs;
				HdrEnable = hdrEnable;
				HdrBrightness = num;
				HdrContrast = num2;
				return true;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return false;
			}
		}

		public virtual bool SetLight(int r, int g, int b)
		{
			try
			{
				JObject jObject = SendCommand(new
				{
					cmd = "set_light",
					r = Math.Max(0, Math.Min(255, r)),
					g = Math.Max(0, Math.Min(255, g)),
					b = Math.Max(0, Math.Min(255, b))
				});
				if (jObject == null)
				{
					return false;
				}
				if ((string)jObject["status"] != "ok")
				{
					UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "set_light failed", clearBeforeText: false, isFault: false);
					return false;
				}
				return true;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return false;
			}
		}

		public virtual Image GetImage(string camera = "MAIN_CAM", uint exposureUs = 9000u, bool jpeg = true, int jpegQuality = 90)
		{
			exposureTime = exposureUs;
			return Capture(new
			{
				cmd = "get_image",
				camera = camera,
				exposure_us = exposureUs,
				jpeg = jpeg,
				jpeg_quality = Math.Max(30, Math.Min(100, jpegQuality))
			}, exposureUs, flipX: false);
		}

		public virtual Image TriggerCapture(string camera = "MAIN_CAM", uint exposureUs = 9000u, bool jpeg = true, int jpegQuality = 90, int r = 255, int g = 255, int b = 255)
		{
			exposureTime = exposureUs;
			return Capture(new
			{
				cmd = "trigger_capture",
				camera = camera,
				exposure_us = exposureUs,
				jpeg = jpeg,
				jpeg_quality = Math.Max(30, Math.Min(100, jpegQuality)),
				light = new
				{
					r = Math.Max(0, Math.Min(255, r)),
					g = Math.Max(0, Math.Min(255, g)),
					b = Math.Max(0, Math.Min(255, b))
				}
			}, exposureUs, flipX: true);
		}

		/// <summary>
		/// Işık rengi adıyla çekim: White/Red/Green/Blue; boş ya da tanınmayan renk beyaz, <see cref="LightOff"/> ışıksız.
		/// Başarılıysa true; görüntü getImage'da, hata nedeni <see cref="LastCaptureError"/>'da.
		/// Eskiden renk boşsa hiç çekim yapılmıyor, ışık yanmıyor ve önceki görüntü kullanılıyordu.
		/// </summary>
		public bool TriggerWithLight(string lightColour)
		{
			int r = 255;
			int g = 255;
			int b = 255;
			switch (lightColour)
			{
			case "Red":
				g = 0;
				b = 0;
				break;
			case "Green":
				r = 0;
				b = 0;
				break;
			case "Blue":
				r = 0;
				g = 0;
				break;
			case LightOff:
				r = 0;
				g = 0;
				b = 0;
				break;
			}
			using (Image shot = TriggerCapture("MAIN_CAM", (uint)Math.Max(0.0, exposureTime), jpeg: true, 90, r, g, b))
			{
				return shot != null;
			}
		}

		/// <summary>Son görüntüyü bırakır: çekim olmadıysa sonraki adımlar önceki parçanın görüntüsüyle karar vermesin.</summary>
		public void ClearCachedImage()
		{
			lock (ImageLock)
			{
				// Dispose edilmez: ekran çizimi aynı anda eski görüntüyü kullanıyor olabilir (GC bırakır)
				image = null;
			}
		}

		/// <summary>
		/// Çekim komutu + görüntü alma, kameraya tek seferde (aynı kameraya iki çekim karışmasın).
		/// Hızlı biten hatada (ret, kopma, ulaşılamama) bir kez daha dener; zaman aşımında tekrar bekletmez.
		/// Servis çalışmıyor ya da takılıysa arka planda yeniden başlatır; nedeni Run Info'ya ve LastCaptureError'a yazar.
		/// </summary>
		private Bitmap Capture(object cmdObj, uint exposureUs, bool flipX)
		{
			int timeoutMs = CommandTimeoutMs + (int)Math.Min(exposureUs / 1000u, 60000u);
			string error = null;
			string firstError = null;
			Failure failure = Failure.None;
			if (!Monitor.TryEnter(IoLock, QueueWaitMs))
			{
				return CaptureFailed("kamera meşgul (önceki komut " + QueueWaitMs / 1000 + " sn içinde bitmedi)", Failure.Busy);
			}
			try
			{
				for (int attempt = 1; attempt <= 2; attempt++)
				{
					Stopwatch stopwatch = Stopwatch.StartNew();
					Bitmap bitmap = CaptureOnce(cmdObj, timeoutMs, out error, out failure);
					if (bitmap != null)
					{
						if (flipX)
						{
							bitmap.RotateFlip(RotateFlipType.RotateNoneFlipX);
						}
						UpdateCachedImage(bitmap);
						isDeviceOnline = true;
						_lastCaptureError = null;
						if (firstError != null)
						{
							UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] Çekim ikinci denemede alındı (ilk deneme: " + firstError + ")", clearBeforeText: false, isFault: false);
						}
						return bitmap;
					}
					if (stopwatch.ElapsedMilliseconds > 4000)
					{
						break;
					}
					firstError = error;
					Thread.Sleep(300);
				}
			}
			catch (Exception ex)
			{
				error = ex.Message;
				failure = Failure.Device;
			}
			finally
			{
				Monitor.Exit(IoLock);
			}
			return CaptureFailed(error, failure);
		}

		private Bitmap CaptureOnce(object cmdObj, int timeoutMs, out string error, out Failure failure)
		{
			JObject reply = TrySendCommand(cmdObj, timeoutMs, out error, out failure);
			if (reply == null)
			{
				return null;
			}
			if ((string)reply["status"] != "ok")
			{
				error = "kamera hata döndürdü: " + (reply.Value<string>("message") ?? "(açıklama yok)");
				failure = Failure.Device;
				return null;
			}
			int port = (ImagePort = reply.Value<int?>("image_port") ?? ImagePort);
			try
			{
				return ReceiveImage(port, timeoutMs);
			}
			catch (Exception ex)
			{
				error = "görüntü aktarılamadı (" + Ip + ":" + port + "): " + ex.Message;
				failure = Failure.Transfer;
				return null;
			}
		}

		private Bitmap CaptureFailed(string error, Failure failure)
		{
			isDeviceOnline = false;
			_lastCaptureError = error;
			bool restarting = (failure == Failure.Refused || failure == Failure.NoReply || failure == Failure.Transfer) && RestartInBackground();
			string restartText = restarting ? " — servis yeniden başlatılıyor" : "";
			UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] Çekim yapılamadı: " + error + restartText, clearBeforeText: false, isFault: true);
			// Ekranın ortasında, Tamam ile kapanan uyarı (aynı kamera tekrar hata verirse aynı pencerede güncellenir)
			CameraAlert.Show(Name, Name + " çekim yapamadı: " + error + restartText);
			return null;
		}

		/// <summary>
		/// Servisi SSH ile arka planda yeniden başlatır, aynı anda yalnız bir kez. Bitene kadar bu kameraya komut gitmez;
		/// sıradaki çekim bekler ve yeniden başlamış servise gider.
		/// </summary>
		private bool RestartInBackground()
		{
			if (string.IsNullOrEmpty(SshPassword) || Interlocked.CompareExchange(ref _restartRunning, 1, 0) != 0)
			{
				return false;
			}
			Task.Run(() =>
			{
				try
				{
					lock (IoLock)
					{
						RestartService();
					}
				}
				finally
				{
					Interlocked.Exchange(ref _restartRunning, 0);
				}
			});
			return true;
		}

		public virtual bool RestartService()
		{
			try
			{
				// Run Info temizlenmez: yeniden başlatmanın nedeni (çekim hatası) ekranda kalsın
				UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] Servis yeniden başlatılıyor...", clearBeforeText: false, isFault: true);
				AuthenticationMethod authenticationMethod = (string.IsNullOrEmpty(SshPassword) ? ((AuthenticationMethod)new PrivateKeyAuthenticationMethod(SshUser)) : ((AuthenticationMethod)new PasswordAuthenticationMethod(SshUser, SshPassword)));
				using (SshClient sshClient = new SshClient(new ConnectionInfo(Ip, SshPort, SshUser, authenticationMethod)
				{
					Timeout = TimeSpan.FromSeconds(10.0)
				}))
				{
					sshClient.Connect();
					string commandText = "sudo systemctl restart " + ServiceName + ".service";
					SshCommand sshCommand = sshClient.RunCommand(commandText);
					sshClient.Disconnect();
					if (sshCommand.ExitStatus == 0)
					{
						UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] Servis yeniden başlatıldı. Hazır olması bekleniyor...", clearBeforeText: false, isFault: true);
						Thread.Sleep(8000);
						isDeviceOnline = true;
						UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] Servis hazır.", clearBeforeText: false, isFault: false);
						return true;
					}
					UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] Restart başarısız: " + sshCommand.Error, clearBeforeText: false, isFault: true);
					return false;
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo("[" + Name + "] SSH restart hatası: " + ex.Message, clearBeforeText: false, isFault: true);
				return false;
			}
		}

		public virtual bool StartLive(uint exposureUs = 0u, int jpegQuality = 80)
		{
			if (_isLiveStreaming)
			{
				return true;
			}
			uint exposure_us = ((exposureUs != 0) ? exposureUs : ((uint)Math.Max(1.0, exposureTime)));
			int jpeg_quality = Math.Max(30, Math.Min(100, jpegQuality));
			JObject jObject = SendCommand(new
			{
				cmd = "start_live",
				exposure_us = exposure_us,
				jpeg_quality = jpeg_quality
			}, 5000);
			if (jObject == null || (string)jObject["status"] != "ok")
			{
				return false;
			}
			LivePort = jObject.Value<int?>("live_port") ?? LivePort;
			_liveCts = new CancellationTokenSource();
			_isLiveStreaming = true;
			CancellationToken token = _liveCts.Token;
			Task.Run(() =>
			{
				LiveReadLoop(token);
			}, token);
			return true;
		}

		public virtual void StopLive()
		{
			if (!_isLiveStreaming)
			{
				return;
			}
			_isLiveStreaming = false;
			_liveCts?.Cancel();
			TcpClient liveClient = _liveClient;
			_liveClient = null;
			try
			{
				liveClient?.Close();
			}
			catch
			{
			}
			try
			{
				SendCommand(new
				{
					cmd = "stop_live"
				}, 3000);
			}
			catch
			{
			}
		}

		private void LiveReadLoop(CancellationToken token)
		{
			TcpClient tcpClient = null;
			checked
			{
				try
				{
					tcpClient = ConnectWithRetry(Ip, LivePort, 10000);
					tcpClient.ReceiveTimeout = 5000;
					_liveClient = tcpClient;
					using (NetworkStream ns = tcpClient.GetStream())
					{
						int size = Marshal.SizeOf(typeof(ImageHeader));
						while (!token.IsCancellationRequested && _isLiveStreaming)
						{
							ImageHeader imageHeader = ByteArrayToStruct<ImageHeader>(ReadExact(ns, size));
							if (imageHeader.Magic != 1229801299)
							{
								break;
							}
							byte[] buffer = ReadExact(ns, (int)imageHeader.DataSize);
							if (imageHeader.Format != 2)
							{
								continue;
							}
							Bitmap bitmap;
							using (MemoryStream stream = new MemoryStream(buffer))
							{
								using (Bitmap original = new Bitmap(stream))
								{
									bitmap = new Bitmap(original);
								}
							}
							bitmap.RotateFlip(RotateFlipType.RotateNoneFlipX);
							width = (int)imageHeader.Width;
							height = (int)imageHeader.Height;
							UpdateCachedImage(bitmap);
							bitmap.Dispose();
						}
					}
				}
				catch (OperationCanceledException)
				{
				}
				catch (Exception ex2)
				{
					if (_isLiveStreaming)
					{
						UpdateErrorInfo.ShowOnRunInfo("Pi live stream: " + ex2.Message, clearBeforeText: false, isFault: false);
					}
				}
				finally
				{
					_isLiveStreaming = false;
					if (_liveClient == tcpClient)
					{
						_liveClient = null;
					}
					try
					{
						tcpClient?.Close();
					}
					catch
					{
					}
				}
			}
		}

		private Bitmap ReceiveImage(int port, int timeoutMs)
		{
			checked
			{
				// Pi görüntü portunu yanıttan hemen sonra açar; bağlantı için uzun beklemeye gerek yok
				using (TcpClient tcpClient = ConnectWithRetry(Ip, port, Math.Min(timeoutMs, 5000)))
				{
					tcpClient.ReceiveTimeout = timeoutMs;
					tcpClient.SendTimeout = timeoutMs;
					using (NetworkStream ns = tcpClient.GetStream())
					{
						int size = Marshal.SizeOf(typeof(ImageHeader));
						ImageHeader imageHeader = ByteArrayToStruct<ImageHeader>(ReadExact(ns, size));
						if (imageHeader.Magic != 1229801299)
						{
							throw new Exception("Invalid image header magic");
						}
						width = (int)imageHeader.Width;
						height = (int)imageHeader.Height;
						byte[] array = ReadExact(ns, (int)imageHeader.DataSize);
						if (imageHeader.Format == 2)
						{
							using (MemoryStream stream = new MemoryStream(array))
							{
								using (Bitmap original = new Bitmap(stream))
								{
									return new Bitmap(original);
								}
							}
						}
						if (imageHeader.Format == 1)
						{
							return CreateBitmapFromRawBgr(array, width, height);
						}
						throw new NotSupportedException("Unsupported image format: " + imageHeader.Format);
					}
				}
			}
		}

		protected void UpdateCachedImage(Bitmap bmp)
		{
			if (bmp == null)
			{
				return;
			}
			lock (ImageLock)
			{
				image?.Dispose();
				image = new Image<Gray, byte>(bmp);
			}
		}

		protected void SetCachedImage(Image<Gray, byte> img)
		{
			if (img == null)
			{
				return;
			}
			lock (ImageLock)
			{
				image?.Dispose();
				image = img;
			}
		}

		private static string ReadJsonLine(NetworkStream ns)
		{
			using (MemoryStream memoryStream = new MemoryStream())
			{
				while (true)
				{
					int num = ns.ReadByte();
					if (num < 0 || num == 10)
					{
						break;
					}
					memoryStream.WriteByte((byte)num);
				}
				return Encoding.UTF8.GetString(memoryStream.ToArray());
			}
		}

		private static byte[] ReadExact(NetworkStream ns, int size)
		{
			byte[] array = new byte[size];
			int num;
			for (int i = 0; i < size; i += num)
			{
				num = ns.Read(array, i, size - i);
				if (num <= 0)
				{
					throw new IOException("Socket closed unexpectedly");
				}
			}
			return array;
		}

		private static TcpClient ConnectWithRetry(string ip, int port, int timeoutMs)
		{
			DateTime dateTime = DateTime.UtcNow.AddMilliseconds(timeoutMs);
			Exception ex = null;
			while (DateTime.UtcNow < dateTime)
			{
				TcpClient tcpClient = new TcpClient();
				try
				{
					IAsyncResult asyncResult = tcpClient.BeginConnect(ip, port, null, null);
					int millisecondsTimeout = (int)Math.Min(1000.0, Math.Max(1.0, (dateTime - DateTime.UtcNow).TotalMilliseconds));
					bool flag = asyncResult.AsyncWaitHandle.WaitOne(millisecondsTimeout);
					asyncResult.AsyncWaitHandle.Close();
					if (flag)
					{
						tcpClient.EndConnect(asyncResult);
						return tcpClient;
					}
					tcpClient.Close();
					ex = new TimeoutException("Image connect timeout");
				}
				catch (Exception ex2)
				{
					ex = ex2;
					tcpClient.Close();
				}
				Thread.Sleep(100);
			}
			if (ex != null)
			{
				throw new IOException("Image connect failed: " + ex.Message, ex);
			}
			throw new IOException("Image connect failed");
		}

		private static T ByteArrayToStruct<T>(byte[] data) where T : struct
		{
			GCHandle gCHandle = GCHandle.Alloc(data, GCHandleType.Pinned);
			try
			{
				return (T)Marshal.PtrToStructure(gCHandle.AddrOfPinnedObject(), typeof(T));
			}
			finally
			{
				gCHandle.Free();
			}
		}

		private static Bitmap CreateBitmapFromRawBgr(byte[] data, int w, int h)
		{
			if (w <= 0 || h <= 0)
			{
				throw new ArgumentException("Invalid RAW dimensions");
			}
			int num = checked(w * h * 3);
			if (data == null || data.Length != num)
			{
				throw new Exception("Invalid RAW payload size. expected=" + num + ", got=" + (data?.Length ?? 0));
			}
			Bitmap bitmap = new Bitmap(w, h, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
			try
			{
				int stride = bitmapData.Stride;
				IntPtr scan = bitmapData.Scan0;
				for (int i = 0; i < h; i++)
				{
					IntPtr destination = IntPtr.Add(scan, i * stride);
					Marshal.Copy(data, i * w * 3, destination, w * 3);
				}
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			return bitmap;
		}
	}
}
