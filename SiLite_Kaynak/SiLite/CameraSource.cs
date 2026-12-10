using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;

namespace SiLite
{
	/// <summary>
	/// Bir adımın görüntü kaynağı: USB (The Imaging Source) kamera ya da ağ kamerası (PiCam / Hikrobot).
	/// Yapay zekâ araçları (anomali, OCR) kamerayı bununla seçer ve görüntüyü bununla alır.
	/// </summary>
	internal sealed class CameraSource
	{
		public Camera Usb { get; private set; }

		public PiCamera Pi { get; private set; }

		public string Name => (Pi != null) ? Pi.Name : (Usb?.camInfo?.name ?? "");

		public static CameraSource FromUsb(Camera camera)
		{
			return (camera == null) ? null : new CameraSource { Usb = camera };
		}

		public static CameraSource FromPi(PiCamera camera)
		{
			return (camera == null) ? null : new CameraSource { Pi = camera };
		}

		/// <summary>Kamera seçim listesi: USB kameralar, sonra ağ kameraları (PiCam / Hikrobot). Aynı ad bir kez.</summary>
		public static List<string> ListNames()
		{
			List<string> names = new List<string>();
			if (StartMeasurement.listCameras != null)
			{
				foreach (Camera camera in StartMeasurement.listCameras)
				{
					string name = camera?.camInfo?.name;
					if (!string.IsNullOrEmpty(name) && !names.Contains(name))
					{
						names.Add(name);
					}
				}
			}
			if (Devices.dev?.listPiCameras != null)
			{
				foreach (PiCamera camera in Devices.dev.listPiCameras)
				{
					if (camera != null && !string.IsNullOrEmpty(camera.Name) && !names.Contains(camera.Name))
					{
						names.Add(camera.Name);
					}
				}
			}
			return names;
		}

		/// <summary>Listede görünen addan kaynak: önce USB, sonra ağ kamerası.</summary>
		public static CameraSource FromName(string name)
		{
			if (string.IsNullOrEmpty(name))
			{
				return null;
			}
			return FromUsb(StartMeasurement.FindUsbCamera(name)) ?? FromPi(FindPi(null, name));
		}

		/// <summary>Ağ kamerası: önce IP ile, bulunamazsa adla.</summary>
		public static PiCamera FindPi(string ip, string name = null)
		{
			List<PiCamera> list = Devices.dev?.listPiCameras;
			if (list == null)
			{
				return null;
			}
			PiCamera camera = null;
			if (!string.IsNullOrEmpty(ip))
			{
				camera = list.FirstOrDefault((PiCamera x) => x != null && x.Ip == ip);
			}
			if (camera == null && !string.IsNullOrEmpty(name))
			{
				camera = list.FirstOrDefault((PiCamera x) => x != null && x.Name == name);
			}
			return camera;
		}

		/// <summary>Ana ekranda seçili kamera (ağ kamerası öncelikli, çizim de onu gösterir).</summary>
		public static CameraSource Current()
		{
			return FromPi(StartMeasurement.SelectedPiCam) ?? FromUsb(StartMeasurement.SelectedCamera);
		}

		/// <summary>
		/// Adımın kayıtlı kamerası. Kayıt yoksa ana ekranda seçili kamera. Kayıtlı kamera artık yoksa null
		/// (başka kameradan görüntü alıp yanlış karar vermesin).
		/// </summary>
		public static CameraSource ForStep(string piCamIp, CamInfo usb)
		{
			if (!string.IsNullOrEmpty(piCamIp))
			{
				return FromPi(FindPi(piCamIp));
			}
			if (usb != null && !string.IsNullOrEmpty(usb.name))
			{
				return FromUsb(StartMeasurement.FindUsbCamera(usb.name));
			}
			return Current();
		}

		/// <summary>Adımın kayıtlı kamerasının adı (hata mesajı için).</summary>
		public static string StepCameraName(string piCamIp, CamInfo usb)
		{
			if (!string.IsNullOrEmpty(piCamIp))
			{
				return FindPi(piCamIp)?.Name ?? piCamIp;
			}
			return usb?.name ?? "";
		}

		/// <summary>Kaynağı adıma yazar (ağ kamerası ise IP, USB ise CamInfo).</summary>
		public void SaveTo(out string piCamIp, out CamInfo usb)
		{
			piCamIp = Pi?.Ip;
			usb = (Pi == null) ? Usb?.camInfo : null;
		}

		/// <summary>Ana ekran bu kameranın görüntüsünü göstersin (adımın çizimi aynı görüntünün üstüne gelir).</summary>
		public void MakeCurrent()
		{
			if (Pi != null)
			{
				StartMeasurement.SelectedPiCam = Pi;
			}
			else if (Usb != null)
			{
				StartMeasurement.SelectedCamera = Usb;
			}
		}

		/// <summary>
		/// Trig düğmesi için: bu kamerayı ana ekranın kamera listesinden seçer (canlı yayın, pozlama ve
		/// Yeni Referans ölçeği orada ayarlanır), böylece çekilen kare ana ekranda ve Yeni Referans'ta görünür.
		/// UI thread'inden çağrılır.
		/// </summary>
		public void ShowOnScreen()
		{
			ComboBox list = DahsBoardForm.dashBoardForm?.cbCameras;
			if (list != null && list.Items.Contains(Name) && !string.Equals(list.SelectedItem as string, Name))
			{
				list.SelectedItem = Name;
			}
			// Liste seçimi ölçüm sırasında ya da bağlı olmayan USB kamerada atlanır; bağlı kamerada yine de seçili yap
			if (Pi != null || (Usb != null && Usb.isCameraOnline))
			{
				MakeCurrent();
			}
		}

		/// <summary>
		/// Adım penceresindeki görüntü al düğmesi için ağ kamerası çekimi: arka planda çeker (pencere donmaz), düğme
		/// çekim bitene kadar kapalı kalır (üst üste basınca kameraya iki komut gitmesin). Alınamazsa nedeni
		/// PiCamera Run Info'ya yazar. UI thread'inden çağrılır.
		/// </summary>
		public static void TriggerPiFromButton(PiCamera cam, string lightColour, Control button)
		{
			StartMeasurement.SelectedPiCam = cam;
			button.Enabled = false;
			Task.Run(() =>
			{
				try
				{
					cam.TriggerWithLight(lightColour);
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo("[" + cam.Name + "] Trig hatası: " + ex.Message, clearBeforeText: false, isFault: true);
				}
				DahsBoardForm.refreshDashBoardImage = true;
				try
				{
					button.BeginInvoke((MethodInvoker)(() =>
					{
						button.Enabled = true;
						NewReferenceForm.newReferenceForm?.pBoxProfile.Invalidate();
					}));
				}
				catch
				{
				}
			});
		}

		/// <summary>
		/// Görüntü alır. newImage: yeni çekim yapar; değilse kameranın son görüntüsü (yoksa çekim yapar).
		/// Dönen görüntü kopyadır, çağıran Dispose eder. Alınamazsa null ve error dolu.
		/// </summary>
		public Image<Gray, byte> Grab(bool newImage, out string error)
		{
			error = null;
			Image<Gray, byte> image;
			if (Pi != null)
			{
				image = newImage ? null : Pi.getImage;
				if (image != null)
				{
					return image;
				}
				using (Image shot = Pi.TriggerCapture("MAIN_CAM", (uint)Math.Max(0.0, Pi.exposureTime)))
				{
					if (shot == null)
					{
						string reason = Pi.LastCaptureError;
						error = Name + " görüntü alamadı" + (string.IsNullOrEmpty(reason) ? " (ağ bağlantısını kontrol edin)" : (": " + reason));
						return null;
					}
				}
				image = Pi.getImage;
				if (image == null)
				{
					error = Name + " görüntü vermedi";
				}
				return image;
			}
			if (Usb == null)
			{
				error = "kamera seçilmemiş";
				return null;
			}
			if (!Usb.isCameraOnline)
			{
				error = Name + " bağlı değil";
				return null;
			}
			image = newImage ? null : Usb.getImage;
			if (image == null)
			{
				if (!Usb.CaptureImage())
				{
					error = Name + " görüntü alamadı";
					return null;
				}
				image = Usb.getImage;
			}
			if (image == null)
			{
				error = Name + " görüntü vermedi";
			}
			return image;
		}
	}

	/// <summary>
	/// Program (referans) seçilince kullandığı kameraları denetler. Bağlı olmayan kamera açılışta değil,
	/// o programın hatası olarak Run Info'ya yazılır: "[Program: X] Kamera bağlı değil: Y (adımlar: ...)" ve ekranın
	/// ortasında Tamam ile kapanan uyarı penceresi açılır (CameraAlert).
	/// Takılı olmayan USB kamera bir kez sessizce yeniden açılmaya çalışılır; ağ kameraları arka planda sorgulanır.
	/// </summary>
	internal static class ReferenceCameraCheck
	{
		private static int generation;

		public static void Run(Reference reference)
		{
			if (reference?.listFeatures == null)
			{
				return;
			}
			int myGeneration = Interlocked.Increment(ref generation);
			string tag = "[Program: " + reference.referenceName + "] ";
			Dictionary<string, List<string>> usbSteps = new Dictionary<string, List<string>>();
			Dictionary<string, List<string>> piSteps = new Dictionary<string, List<string>>();
			foreach (Feature feature in reference.listFeatures)
			{
				if (feature != null)
				{
					Collect(feature, usbSteps, piSteps);
				}
			}
			foreach (KeyValuePair<string, List<string>> item in usbSteps)
			{
				string problem = CheckUsb(item.Key);
				if (problem != null)
				{
					Report(tag, item.Key, problem, item.Value);
				}
			}
			if (piSteps.Count == 0)
			{
				return;
			}
			Task.Run(() =>
			{
				Parallel.ForEach(piSteps, (KeyValuePair<string, List<string>> item) =>
				{
					PiCamera camera = CameraSource.FindPi(item.Key);
					string problem = (camera == null) ? "cihaz listesinde yok" : CheckPi(camera);
					if (problem != null && myGeneration == Volatile.Read(ref generation))
					{
						Report(tag, camera?.Name ?? item.Key, problem, item.Value);
					}
				});
			});
		}

		private static void Collect(Feature f, Dictionary<string, List<string>> usb, Dictionary<string, List<string>> pi)
		{
			if (f.anomalyDetector != null)
			{
				Add(f.anomalyDetector.piCamIp, f.anomalyDetector.whichCamera?.name, f.anomalyDetector.name, usb, pi);
			}
			if (f.dataOCR != null)
			{
				Add(f.dataOCR.piCamIp, f.dataOCR.whichCamera?.name, f.dataOCR.name, usb, pi);
			}
			if (f.patternMatcher != null)
			{
				Add(f.patternMatcher.piCam?.Ip, f.patternMatcher.usbCamName, f.patternMatcher.name, usb, pi);
			}
			if (f.dataMatrix != null)
			{
				Add(f.dataMatrix.piCam?.Ip, f.dataMatrix.whichCamera?.name, f.dataMatrix.name, usb, pi);
			}
			if (f.blobFinder != null)
			{
				Add(null, f.blobFinder.whichCamera?.name, f.blobFinder.name, usb, pi);
			}
			if (f.laserProfiler != null)
			{
				Add(null, f.laserProfiler.whichCamera?.name, f.laserProfiler.name, usb, pi);
			}
			if (f.saveImage != null)
			{
				Add(null, f.saveImage.whichCamera?.name, f.saveImage.name, usb, pi);
			}
		}

		private static void Add(string piIp, string usbName, string step, Dictionary<string, List<string>> usb, Dictionary<string, List<string>> pi)
		{
			Dictionary<string, List<string>> target;
			string key;
			if (!string.IsNullOrEmpty(piIp))
			{
				target = pi;
				key = piIp;
			}
			else if (!string.IsNullOrEmpty(usbName))
			{
				target = usb;
				key = usbName;
			}
			else
			{
				return;
			}
			if (!target.TryGetValue(key, out List<string> steps))
			{
				steps = new List<string>();
				target[key] = steps;
			}
			if (!string.IsNullOrEmpty(step) && !steps.Contains(step))
			{
				steps.Add(step);
			}
		}

		/// <summary>USB kamera: listede yoksa ya da bağlı değilse (bir kez sessizce yeniden açmayı dener) sorunu döndürür.</summary>
		private static string CheckUsb(string name)
		{
			Camera camera = StartMeasurement.FindUsbCamera(name);
			if (camera == null)
			{
				CamInfo info = Config.conf?.cameraInfos?.FirstOrDefault((CamInfo x) => x != null && x.name == name);
				if (info != null && info.directShowCam)
				{
					// DirectShow kameralar listCameras'a girmez; burada denetlenmez
					return null;
				}
				return "ayarlarda tanımlı değil";
			}
			if (camera.isCameraOnline)
			{
				return null;
			}
			try
			{
				if (camera.Reconnect(quiet: true))
				{
					return null;
				}
			}
			catch (Exception)
			{
			}
			return string.IsNullOrEmpty(camera.lastInitError) ? "takılı değil (USB kablosunu kontrol edin)" : ("açılamadı: " + camera.lastInitError);
		}

		/// <summary>Ağ kamerası: canlı yayındaysa bağlı sayılır; değilse durum sorgulanır.</summary>
		private static string CheckPi(PiCamera camera)
		{
			if (camera.IsLiveStreaming)
			{
				return null;
			}
			try
			{
				camera.GetStatus();
			}
			catch (Exception)
			{
				camera.isDeviceOnline = false;
			}
			return camera.isDeviceOnline ? null : ("yanıt vermiyor (" + camera.Ip + ")");
		}

		private static void Report(string tag, string camera, string problem, List<string> steps)
		{
			string stepText = (steps.Count > 0) ? ("  adımlar: " + string.Join(", ", steps)) : "";
			UpdateErrorInfo.ShowOnRunInfo(tag + "Kamera bağlı değil: " + camera + " " + problem + stepText, clearBeforeText: false, isFault: true);
			CameraAlert.Show(camera, tag + camera + " " + problem + ((steps.Count > 0) ? (Environment.NewLine + "Adımlar: " + string.Join(", ", steps)) : ""));
		}
	}
}
