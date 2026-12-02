using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Emgu.CV;
using Emgu.CV.Structure;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Renci.SshNet;
using Renci.SshNet.Common;

namespace SiLite
{
	[Serializable]
	public class Scanner3D
	{
		[Serializable]
		public struct PointXYZRGBA
		{
			public float X;

			public float Y;

			public float Z;

			public byte R;

			public byte G;

			public byte B;

			public byte A;

			public ushort U;

			public ushort V;
		}

		[Serializable]
		public class RawFrameBatch
		{
			public int FrameCount { get; set; }

			public int Width { get; set; }

			public int Height { get; set; }

			public int Channels { get; set; }

			public byte[] Payload { get; set; }

			public int FrameBytes => Width * Height * Channels;
		}

		[Serializable]
		public class RoiZStats
		{
			public uint ValidCount { get; set; }

			public float ZMin { get; set; }

			public float ZMax { get; set; }

			public double ZMean { get; set; }

			public double ZMedian { get; set; }

			public double ZStdDev { get; set; }
		}

		private struct P3
		{
			public double X;

			public double Y;

			public double Z;
		}

		private struct PlaneFit
		{
			public double A;

			public double B;

			public double C;

			public double D;

			public double CentroidX;

			public double CentroidY;

			public double CentroidZ;

			public int Count;
		}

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

		private static class ImageFormat
		{
			public const uint RAW = 1u;

			public const uint JPEG = 2u;

			public const uint DEPTH32F = 3u;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct PointCloudHeader
		{
			public const uint EXPECTED_MAGIC = 1346587716u;

			public uint Magic;

			public uint PointCount;

			public uint Format;

			public uint BytesPerPoint;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct PackedPointXYZRGBA
		{
			public float X;

			public float Y;

			public float Z;

			public byte R;

			public byte G;

			public byte B;

			public byte A;

			public ushort U;

			public ushort V;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct PackedPointXYZRGBA_V1
		{
			public float X;

			public float Y;

			public float Z;

			public byte R;

			public byte G;

			public byte B;

			public byte A;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct RawFramesHeader
		{
			public const uint EXPECTED_MAGIC = 1380341587u;

			public uint Magic;

			public uint FrameCount;

			public uint Width;

			public uint Height;

			public uint Channels;

			public uint DataSize;
		}

		private static class PcNativeDecoder
		{
			private const string DllName = "Si3dNativeDecode.dll";

			private static IntPtr _nativeHandle = IntPtr.Zero;

			private static string _lastLoadError = "";

			public static string LastLoadError => _lastLoadError;

			public static bool IsAvailable
			{
				get
				{
					EnsureDllSearchPath();
					if (_nativeHandle != IntPtr.Zero)
					{
						return true;
					}
					string text = ResolveDllPath();
					if (string.IsNullOrWhiteSpace(text))
					{
						_lastLoadError = "Si3dNativeDecode.dll not found near app.";
						return false;
					}
					_nativeHandle = LoadLibrary(text);
					if (_nativeHandle == IntPtr.Zero)
					{
						int lastWin32Error = Marshal.GetLastWin32Error();
						_lastLoadError = "LoadLibrary failed (" + lastWin32Error + "): " + new Win32Exception(lastWin32Error).Message + " path=" + text;
						return false;
					}
					_lastLoadError = "";
					return true;
				}
			}

			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			private static extern bool SetDllDirectory(string lpPathName);

			[DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
			private static extern IntPtr LoadLibrary(string lpFileName);

			[DllImport("Si3dNativeDecode.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "si3d_decode_preview_to_file")]
			private static extern int DecodePreviewToFile(IntPtr payload, int payloadSize, int frameCount, int width, int height, int channels, string outputPath);

			[DllImport("Si3dNativeDecode.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "si3d_decode_reconstruct")]
			private static extern int DecodeReconstructInternal(IntPtr payload, int payloadSize, int frameCount, int width, int height, int channels);

			[DllImport("Si3dNativeDecode.dll", CallingConvention = CallingConvention.Cdecl, CharSet = CharSet.Ansi, EntryPoint = "si3d_set_calibration_path")]
			private static extern int SetCalibrationPathInternal(string calibrationPath);

			[DllImport("Si3dNativeDecode.dll", CallingConvention = CallingConvention.Cdecl, EntryPoint = "si3d_get_roi_z_stats")]
			private static extern int GetRoiZStatsInternal(int x, int y, int w, int h, out uint validCount, out float zMin, out float zMax, out double zMean, out double zMedian, out double zStddev);

			private static string ResolveDllPath()
			{
				string text = AppDomain.CurrentDomain.BaseDirectory;
				if (string.IsNullOrWhiteSpace(text))
				{
					text = Environment.CurrentDirectory;
				}
				string[] array = new string[3]
				{
					Path.Combine(text, "Si3dNativeDecode.dll"),
					Path.Combine(text, "..", "..", "Si3dNativeDecode.dll"),
					Path.Combine(text, "..", "..", "..", "Si3dNativeDecode.dll")
				};
				foreach (string path in array)
				{
					try
					{
						string fullPath = Path.GetFullPath(path);
						if (File.Exists(fullPath))
						{
							return fullPath;
						}
					}
					catch
					{
					}
				}
				return string.Empty;
			}

			private static void EnsureDllSearchPath()
			{
				string text = ResolveDllPath();
				if (string.IsNullOrWhiteSpace(text))
				{
					return;
				}
				string directoryName = Path.GetDirectoryName(text);
				if (!string.IsNullOrWhiteSpace(directoryName))
				{
					SetDllDirectory(directoryName);
					string text2 = Environment.GetEnvironmentVariable("PATH") ?? "";
					if (!text2.StartsWith(directoryName + ";", StringComparison.OrdinalIgnoreCase) && !text2.Contains(";" + directoryName + ";"))
					{
						Environment.SetEnvironmentVariable("PATH", directoryName + ";" + text2);
					}
				}
			}

			public static int DecodeAndReconstruct(RawFrameBatch frames, string outputPath)
			{
				EnsureDllSearchPath();
				GCHandle gCHandle = GCHandle.Alloc(frames.Payload, GCHandleType.Pinned);
				try
				{
					int num = DecodeReconstructInternal(gCHandle.AddrOfPinnedObject(), frames.Payload.Length, frames.FrameCount, frames.Width, frames.Height, frames.Channels);
					if (num != 0)
					{
						return num;
					}
					return DecodePreviewToFile(gCHandle.AddrOfPinnedObject(), frames.Payload.Length, frames.FrameCount, frames.Width, frames.Height, frames.Channels, outputPath);
				}
				finally
				{
					gCHandle.Free();
				}
			}

			public static int SetCalibrationPath(string calibrationPath)
			{
				EnsureDllSearchPath();
				if (!IsAvailable)
				{
					return -1;
				}
				if (string.IsNullOrWhiteSpace(calibrationPath))
				{
					return -1;
				}
				return SetCalibrationPathInternal(calibrationPath);
			}

			public static int GetRoiZStats(int x, int y, int w, int h, out uint validCount, out float zMin, out float zMax, out double zMean, out double zMedian, out double zStddev)
			{
				EnsureDllSearchPath();
				return GetRoiZStatsInternal(x, y, w, h, out validCount, out zMin, out zMax, out zMean, out zMedian, out zStddev);
			}
		}

		public string Name = "";

		public int width;

		public int height;

		public bool isDeviceOnline;

		public double exposureTime;

		private Image<Gray, byte> image;

		public int PATTERN_COUNT = 42;

		private static int PiPort = 22;

		private static string PiUser = "gsv";

		private static string PiPassword = "gokservision";

		private const string RemoteStagingPath = "/home/gsv/EasyScan3D/bin/_incoming/new.bin";

		private const string ApplyCmd = "sudo /usr/local/sbin/scanner_apply_update.sh";

		public string Ip { get; set; }

		public int CommandPort { get; set; }

		public int ImagePort { get; set; }

		public int TimeoutMs { get; set; }

		public Mat getImageMat
		{
			get
			{
				if (image != null)
				{
					return image.Mat;
				}
				return null;
			}
		}

		public Image<Gray, byte> getImage
		{
			get
			{
				if (image != null)
				{
					return new Image<Gray, byte>(getImageMat.Bitmap);
				}
				return null;
			}
		}

		public int PointCloudPort { get; set; } = 5557;

		public int DecodeImagePort { get; set; } = 5558;

		public int RawFramesPort { get; set; } = 5559;

		public int DepthMapPort { get; set; } = 5560;

		public bool SaveFramesToDisk { get; set; }

		public bool ReconRoiEnabled { get; set; }

		public Rectangle ReconRoi { get; set; } = Rectangle.Empty;

		public bool Move22To26After41Enabled { get; set; }

		public bool ReconDepthEnabled { get; set; }

		public float ReconDepthMinMm { get; set; } = -1f;

		public float ReconDepthMaxMm { get; set; } = -1f;

		public bool PlaneAutoEnabled { get; set; }

		public Rectangle PlaneARoi { get; set; } = Rectangle.Empty;

		public Rectangle PlaneBRoi { get; set; } = Rectangle.Empty;

		public double? LastPlaneDzMm { get; private set; }

		public string LastPlaneDzError { get; private set; } = "";

		public bool DecodeOnPc { get; set; }

		public string CalibrationFilePath { get; set; } = "";

		public bool DebugSaveRawFrames { get; set; }

		public bool DebugFetchPatternFramesAfterScan { get; set; }

		public string RawFramesDebugDirectory { get; set; } = "debug_raw_frames";

		public bool RawPayloadIsRgb { get; set; }

		public PointXYZRGBA[] LastPointCloud { get; private set; } = Array.Empty<PointXYZRGBA>();

		public bool LastPointCloudHasUv { get; private set; }

		public Bitmap LastPointCloudImage { get; private set; }

		public Bitmap LastDecodePreviewImage { get; private set; }

		public Bitmap LastDepthMapImage { get; private set; }

		public float[] LastDepthMapRaw { get; private set; }

		public RawFrameBatch LastRawFrames { get; private set; }

		public Scanner3D(string name, string ip)
		{
			Name = name;
			Ip = ip;
			CommandPort = 5555;
			ImagePort = 5556;
			TimeoutMs = 30000;
		}

		private JObject SendCommand(object cmdObj, int? timeoutMs = null)
		{
			int num = (timeoutMs.HasValue ? timeoutMs.Value : TimeoutMs);
			try
			{
				TcpClient tcpClient = new TcpClient();
				tcpClient.ReceiveTimeout = num;
				tcpClient.SendTimeout = num;
				tcpClient.Connect(Ip, CommandPort);
				NetworkStream stream = tcpClient.GetStream();
				string s = JsonConvert.SerializeObject(cmdObj) + "\n";
				byte[] bytes = Encoding.UTF8.GetBytes(s);
				stream.Write(bytes, 0, bytes.Length);
				MemoryStream memoryStream = new MemoryStream();
				while (true)
				{
					int num2 = stream.ReadByte();
					if (num2 < 0 || num2 == 10)
					{
						break;
					}
					memoryStream.WriteByte((byte)num2);
				}
				string json = Encoding.UTF8.GetString(memoryStream.ToArray());
				stream.Close();
				tcpClient.Close();
				return JObject.Parse(json);
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return null;
			}
		}

		public Task<FwUpdateResult> FW_Update(string localBinaryPath, Action<int, string> progress, int sshTimeoutSeconds, int applyTimeoutSeconds)
		{
			if (progress == null)
			{
				progress = delegate
				{
				};
			}
			if (string.IsNullOrWhiteSpace(localBinaryPath))
			{
				return Task.FromResult(FwUpdateResult.Fail("", "Local binary path is empty"));
			}
			if (!File.Exists(localBinaryPath))
			{
				return Task.FromResult(FwUpdateResult.Fail("", "File not found: " + localBinaryPath));
			}
			if (string.IsNullOrWhiteSpace(Ip))
			{
				return Task.FromResult(FwUpdateResult.Fail("", "PiHost is empty/null"));
			}
			if (string.IsNullOrWhiteSpace(PiUser))
			{
				return Task.FromResult(FwUpdateResult.Fail("", "PiUser is empty/null"));
			}
			if (string.IsNullOrWhiteSpace(PiPassword))
			{
				return Task.FromResult(FwUpdateResult.Fail("", "PiPassword is empty/null"));
			}
			return Task.Run(() =>
			{
				try
				{
					progress(0, "Connecting...");
					PasswordConnectionInfo connectionInfo = new PasswordConnectionInfo(Ip, PiPort, PiUser, PiPassword)
					{
						Timeout = TimeSpan.FromSeconds(sshTimeoutSeconds)
					};
					progress(1, "Uploading...");
					using (SftpClient sftpClient = new SftpClient(connectionInfo))
					{
						sftpClient.Connect();
						using (FileStream fileStream = File.OpenRead(localBinaryPath))
						{
							long total = fileStream.Length;
							sftpClient.UploadFile(fileStream, "/home/gsv/EasyScan3D/bin/_incoming/new.bin", (ulong uploaded) =>
							{
								int num = 0;
								if (total > 0)
								{
									num = (int)((double)uploaded / (double)total * 100.0);
								}
								if (num < 0)
								{
									num = 0;
								}
								if (num > 100)
								{
									num = 100;
								}
								progress(num, "Uploading... " + num + "%");
							});
						}
						sftpClient.Disconnect();
					}
					progress(100, "Upload complete. Applying update...");
					using (SshClient sshClient = new SshClient(connectionInfo))
					{
						sshClient.Connect();
						SshCommand sshCommand = sshClient.CreateCommand("sudo /usr/local/sbin/scanner_apply_update.sh");
						sshCommand.CommandTimeout = TimeSpan.FromSeconds(applyTimeoutSeconds);
						string text = sshCommand.Execute();
						string text2 = sshCommand.Error ?? "";
						int value = sshCommand.ExitStatus.Value;
						sshClient.Disconnect();
						if (value != 0 || !text.Contains("OK") || text.Contains("ERR:"))
						{
							if (string.IsNullOrWhiteSpace(text2))
							{
								text2 = "Update failed (service not active or script error)";
							}
							return FwUpdateResult.Fail(text, text2);
						}
						return FwUpdateResult.Ok(text);
					}
				}
				catch (SshAuthenticationException ex)
				{
					return FwUpdateResult.Fail("", "Auth error: " + ex.Message);
				}
				catch (SshConnectionException ex2)
				{
					return FwUpdateResult.Fail("", "Connection error: " + ex2.Message);
				}
				catch (Exception ex3)
				{
					return FwUpdateResult.Fail("", "Update exception: " + ex3.ToString());
				}
			});
		}

		public void ProjectorOnGreen(int current)
		{
			SendCommand(new
			{
				cmd = "projector_on",
				color = "green",
				current = current
			});
		}

		public bool IsReady()
		{
			Task.Run(() =>
			{
				JObject jObject = SendCommand(new
				{
					cmd = "is_ready"
				});
				if (jObject == null)
				{
					return false;
				}
				JToken value;
				return jObject.TryGetValue("ready", out value) && value.Value<bool>();
			});
			return false;
		}

		public void ProjectorOnWhite(int current)
		{
			SendCommand(new
			{
				cmd = "projector_on",
				color = "white",
				current = current
			});
		}

		public void ProjectorOnBlue(int current)
		{
			SendCommand(new
			{
				cmd = "projector_on",
				color = "blue",
				current = current
			});
		}

		public void ProjectorOnRed(int current)
		{
			SendCommand(new
			{
				cmd = "projector_on",
				color = "red",
				current = current
			});
		}

		public void ProjectorOff()
		{
			SendCommand(new
			{
				cmd = "projector_off"
			});
		}

		public bool StartScan()
		{
			if (DecodeOnPc)
			{
				return StartScanCaptureOnlyAndFetchFrames();
			}
			try
			{
				if (!PlaneAutoEnabled)
				{
					LastPlaneDzMm = null;
					LastPlaneDzError = "";
				}
				int value = Math.Max(TimeoutMs, 120000);
				JObject jObject = SendCommand(new
				{
					cmd = "start_scan",
					pattern_count = PATTERN_COUNT,
					save_frames_to_disk = SaveFramesToDisk,
					recon_roi_enabled = ReconRoiEnabled,
					recon_roi_x = ReconRoi.X,
					recon_roi_y = ReconRoi.Y,
					recon_roi_w = ReconRoi.Width,
					recon_roi_h = ReconRoi.Height,
					move_22_26_after_41_enabled = Move22To26After41Enabled,
					recon_depth_enabled = ReconDepthEnabled,
					recon_depth_min_mm = ReconDepthMinMm,
					recon_depth_max_mm = ReconDepthMaxMm
				}, value);
				if (jObject == null)
				{
					return false;
				}
				if ((string)jObject["status"] != "ok")
				{
					UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "start_scan failed", clearBeforeText: false, isFault: false);
					return false;
				}
				bool valueOrDefault = jObject.Value<bool?>("pointcloud_ready") == true;
				bool valueOrDefault2 = jObject.Value<bool?>("decode_image_ready") == true;
				bool valueOrDefault3 = jObject.Value<bool?>("depth_map_ready") == true;
				int num = jObject.Value<int?>("pointcloud_port") ?? PointCloudPort;
				int num2 = jObject.Value<int?>("point_count") ?? (-1);
				PointCloudPort = num;
				DepthMapPort = jObject.Value<int?>("depth_image_port") ?? DepthMapPort;
				if (valueOrDefault2)
				{
					for (int i = 0; i < 3; i++)
					{
						if (GetDecodeImage() != null)
						{
							break;
						}
						Thread.Sleep(200);
					}
				}
				if (valueOrDefault3)
				{
					for (int j = 0; j < 2; j++)
					{
						if (GetDepthMapImage() != null)
						{
							break;
						}
						Thread.Sleep(150);
					}
				}
				if (DebugFetchPatternFramesAfterScan && DebugSaveRawFrames)
				{
					RawFrameBatch rawFrameBatch = FetchRawFrames();
					if (rawFrameBatch != null)
					{
						SaveRawFramesForDebug(rawFrameBatch);
					}
				}
				if (!valueOrDefault)
				{
					return false;
				}
				int timeoutMs = Math.Max(TimeoutMs, 45000);
				LastPointCloud = ReceivePointCloud(num, timeoutMs);
				if (num2 > 0 && LastPointCloud.Length != num2)
				{
					UpdateErrorInfo.ShowOnRunInfo("Point cloud count mismatch. expected=" + num2 + ", received=" + LastPointCloud.Length, clearBeforeText: false, isFault: false);
				}
				if (PlaneAutoEnabled && PlaneARoi.Width > 0 && PlaneARoi.Height > 0 && PlaneBRoi.Width > 0 && PlaneBRoi.Height > 0)
				{
					if (TryComputeAutoPlaneDzFromLastPointCloud(out var dzMm, out var error))
					{
						LastPlaneDzMm = dzMm;
						LastPlaneDzError = "";
					}
					else
					{
						LastPlaneDzMm = null;
						LastPlaneDzError = error ?? "Auto plane dZ failed.";
					}
				}
				return LastPointCloud.Length != 0;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return false;
			}
		}

		public bool SetScanOptions(bool saveFramesToDisk)
		{
			JObject jObject = SendCommand(new
			{
				cmd = "set_scan_options",
				save_frames_to_disk = saveFramesToDisk,
				recon_roi_enabled = ReconRoiEnabled,
				recon_roi_x = ReconRoi.X,
				recon_roi_y = ReconRoi.Y,
				recon_roi_w = ReconRoi.Width,
				recon_roi_h = ReconRoi.Height,
				move_22_26_after_41_enabled = Move22To26After41Enabled,
				recon_depth_enabled = ReconDepthEnabled,
				recon_depth_min_mm = ReconDepthMinMm,
				recon_depth_max_mm = ReconDepthMaxMm
			});
			if (jObject == null)
			{
				return false;
			}
			if ((string)jObject["status"] != "ok")
			{
				return false;
			}
			SaveFramesToDisk = jObject.Value<bool?>("save_frames_to_disk") ?? saveFramesToDisk;
			ReconRoiEnabled = jObject.Value<bool?>("recon_roi_enabled") ?? ReconRoiEnabled;
			int x = jObject.Value<int?>("recon_roi_x") ?? ReconRoi.X;
			int y = jObject.Value<int?>("recon_roi_y") ?? ReconRoi.Y;
			int num = jObject.Value<int?>("recon_roi_w") ?? ReconRoi.Width;
			int num2 = jObject.Value<int?>("recon_roi_h") ?? ReconRoi.Height;
			ReconRoi = new Rectangle(x, y, num, num2);
			Move22To26After41Enabled = jObject.Value<bool?>("move_22_26_after_41_enabled") ?? Move22To26After41Enabled;
			ReconDepthEnabled = jObject.Value<bool?>("recon_depth_enabled") ?? ReconDepthEnabled;
			ReconDepthMinMm = jObject.Value<float?>("recon_depth_min_mm") ?? ReconDepthMinMm;
			ReconDepthMaxMm = jObject.Value<float?>("recon_depth_max_mm") ?? ReconDepthMaxMm;
			return true;
		}

		public bool StartScanCaptureOnlyAndFetchFrames()
		{
			try
			{
				int value = Math.Max(TimeoutMs, 120000);
				JObject jObject = SendCommand(new
				{
					cmd = "start_scan_capture_only",
					pattern_count = PATTERN_COUNT,
					save_frames_to_disk = SaveFramesToDisk
				}, value);
				if (jObject == null)
				{
					return false;
				}
				if ((string)jObject["status"] != "ok")
				{
					UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "start_scan_capture_only failed", clearBeforeText: false, isFault: false);
					return false;
				}
				bool valueOrDefault = jObject.Value<bool?>("raw_frames_ready") == true;
				int num = jObject.Value<int?>("raw_frames_port") ?? RawFramesPort;
				int valueOrDefault2 = jObject.Value<int?>("raw_frame_count").GetValueOrDefault();
				int valueOrDefault3 = jObject.Value<int?>("raw_frame_width").GetValueOrDefault();
				int valueOrDefault4 = jObject.Value<int?>("raw_frame_height").GetValueOrDefault();
				int valueOrDefault5 = jObject.Value<int?>("raw_frame_channels").GetValueOrDefault();
				RawFramesPort = num;
				if (!valueOrDefault || valueOrDefault2 <= 0 || valueOrDefault3 <= 0 || valueOrDefault4 <= 0 || (valueOrDefault5 != 1 && valueOrDefault5 != 3))
				{
					return false;
				}
				LastRawFrames = ReceiveRawFrames(num, Math.Max(TimeoutMs, 60000));
				if (LastRawFrames == null)
				{
					return false;
				}
				string text = ResolveCalibrationPath();
				if (!PcNativeDecoder.IsAvailable)
				{
					UpdateErrorInfo.ShowOnRunInfo("Native DLL is not loadable yet; skipping calibration set. " + PcNativeDecoder.LastLoadError, clearBeforeText: false, isFault: false);
				}
				else if (!string.IsNullOrWhiteSpace(text))
				{
					int num2 = PcNativeDecoder.SetCalibrationPath(text);
					if (num2 != 0)
					{
						UpdateErrorInfo.ShowOnRunInfo("Native calibration load failed, code=" + num2 + ", path=" + text, clearBeforeText: false, isFault: false);
					}
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Calibration file not found. Expected: <exe>\\Calib\\calibration.yml", clearBeforeText: false, isFault: false);
				}
				if (DebugSaveRawFrames)
				{
					SaveRawFramesForDebug(LastRawFrames);
				}
				if (!TryProcessRawFramesOnPc(LastRawFrames) || LastDecodePreviewImage == null)
				{
					Bitmap bitmap = BuildPseudoDecodePreview(LastRawFrames);
					if (bitmap != null)
					{
						if (LastDecodePreviewImage != null)
						{
							LastDecodePreviewImage.Dispose();
						}
						LastDecodePreviewImage = bitmap;
					}
				}
				DahsBoardForm.refreshDashBoardImage = true;
				return true;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return false;
			}
		}

		public RawFrameBatch FetchRawFrames()
		{
			JObject jObject = SendCommand(new
			{
				cmd = "get_raw_frames"
			}, Math.Max(TimeoutMs, 30000));
			if (jObject == null)
			{
				return null;
			}
			if ((string)jObject["status"] != "ok")
			{
				UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "get_raw_frames failed", clearBeforeText: false, isFault: false);
				return null;
			}
			int port = (RawFramesPort = jObject.Value<int?>("raw_frames_port") ?? RawFramesPort);
			LastRawFrames = ReceiveRawFrames(port, Math.Max(TimeoutMs, 60000));
			return LastRawFrames;
		}

		public RoiZStats GetRoiZStatsPc(int x, int y, int w, int h)
		{
			try
			{
				if (!PcNativeDecoder.IsAvailable)
				{
					return null;
				}
				if (PcNativeDecoder.GetRoiZStats(x, y, w, h, out var validCount, out var zMin, out var zMax, out var zMean, out var zMedian, out var zStddev) != 0)
				{
					return null;
				}
				return new RoiZStats
				{
					ValidCount = validCount,
					ZMin = zMin,
					ZMax = zMax,
					ZMean = zMean,
					ZMedian = zMedian,
					ZStdDev = zStddev
				};
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo("GetRoiZStatsPc failed: " + ex.Message, clearBeforeText: false, isFault: false);
				return null;
			}
		}

		private RawFrameBatch ReceiveRawFrames(int port, int timeoutMs)
		{
			TcpClient tcpClient = ConnectWithRetry(Ip, port, timeoutMs);
			tcpClient.ReceiveTimeout = timeoutMs;
			tcpClient.SendTimeout = timeoutMs;
			checked
			{
				using (NetworkStream ns = tcpClient.GetStream())
				{
					int size = Marshal.SizeOf(typeof(RawFramesHeader));
					RawFramesHeader rawFramesHeader = ByteArrayToStruct<RawFramesHeader>(ReadExact(ns, size));
					if (rawFramesHeader.Magic != 1380341587)
					{
						throw new Exception("Invalid raw frames header magic");
					}
					byte[] payload = ReadExact(ns, (int)rawFramesHeader.DataSize);
					return new RawFrameBatch
					{
						FrameCount = (int)rawFramesHeader.FrameCount,
						Width = (int)rawFramesHeader.Width,
						Height = (int)rawFramesHeader.Height,
						Channels = (int)rawFramesHeader.Channels,
						Payload = payload
					};
				}
			}
		}

		private bool TryProcessRawFramesOnPc(RawFrameBatch frames)
		{
			if (frames == null || frames.Payload == null || frames.Payload.Length == 0)
			{
				return false;
			}
			try
			{
				if (!PcNativeDecoder.IsAvailable)
				{
					UpdateErrorInfo.ShowOnRunInfo("Si3dNativeDecode load failed. " + PcNativeDecoder.LastLoadError + " | Is64BitProcess=" + Environment.Is64BitProcess + " | BaseDir=" + AppDomain.CurrentDomain.BaseDirectory, clearBeforeText: false, isFault: false);
					return false;
				}
				string text = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "decode_preview_native.bmp");
				if (PcNativeDecoder.DecodeAndReconstruct(frames, text) != 0)
				{
					return false;
				}
				if (File.Exists(text))
				{
					using (Bitmap original = new Bitmap(text))
					{
						if (LastDecodePreviewImage != null)
						{
							LastDecodePreviewImage.Dispose();
						}
						LastDecodePreviewImage = new Bitmap(original);
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo("PC native decode hook failed: " + ex.Message, clearBeforeText: false, isFault: false);
				return false;
			}
		}

		private void SaveRawFramesForDebug(RawFrameBatch frames)
		{
			if (frames == null || frames.Payload == null || frames.Payload.Length == 0)
			{
				return;
			}
			string text = AppDomain.CurrentDomain.BaseDirectory;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Environment.CurrentDirectory;
			}
			string text2 = RawFramesDebugDirectory;
			if (string.IsNullOrWhiteSpace(text2))
			{
				text2 = "debug_raw_frames";
			}
			string text3 = Path.Combine(Path.Combine(text, text2), DateTime.Now.ToString("yyyyMMdd_HHmmss"));
			Directory.CreateDirectory(text3);
			int frameBytes = frames.FrameBytes;
			for (int i = 0; i < frames.FrameCount; i++)
			{
				int srcOffset = i * frameBytes;
				byte[] array = new byte[frameBytes];
				Buffer.BlockCopy(frames.Payload, srcOffset, array, 0, frameBytes);
				Bitmap bitmap = null;
				try
				{
					if (frames.Channels != 1)
					{
						bitmap = (RawPayloadIsRgb ? CreateBitmapFromRawRgb(array, frames.Width, frames.Height) : CreateBitmapFromRawBgr(array, frames.Width, frames.Height));
					}
					else
					{
						bitmap = CreateBitmapFromRawGray(array, frames.Width, frames.Height);
					}
					string filename = Path.Combine(text3, "frame_" + i.ToString("D3") + ".bmp");
					bitmap.Save(filename, System.Drawing.Imaging.ImageFormat.Bmp);
				}
				finally
				{
					bitmap?.Dispose();
				}
			}
		}

		private string ResolveCalibrationPath()
		{
			if (!string.IsNullOrWhiteSpace(CalibrationFilePath) && File.Exists(CalibrationFilePath))
			{
				return CalibrationFilePath;
			}
			string text = AppDomain.CurrentDomain.BaseDirectory;
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Environment.CurrentDirectory;
			}
			string text2 = Path.Combine(text, "Calib", "calibration.yml");
			if (File.Exists(text2))
			{
				return text2;
			}
			string text3 = Path.Combine(text, "calibration.yml");
			if (File.Exists(text3))
			{
				return text3;
			}
			return string.Empty;
		}

		private Bitmap BuildPseudoDecodePreview(RawFrameBatch frames)
		{
			if (frames == null || frames.Payload == null || frames.Payload.Length == 0)
			{
				return null;
			}
			if (frames.FrameCount < 2 || frames.Width <= 0 || frames.Height <= 0)
			{
				return null;
			}
			int frameBytes = frames.FrameBytes;
			int num = 0;
			int num2 = (frames.FrameCount - 1) * frameBytes;
			int num3 = frames.Width * frames.Height;
			byte[] array = new byte[num3];
			if (frames.Channels == 1)
			{
				for (int i = 0; i < num3; i++)
				{
					int num4 = Math.Abs(frames.Payload[num + i] - frames.Payload[num2 + i]);
					array[i] = (byte)num4;
				}
			}
			else
			{
				for (int j = 0; j < num3; j++)
				{
					int num5 = j * 3;
					int num6 = frames.Payload[num + num5];
					int num7 = frames.Payload[num + num5 + 1];
					int num8 = frames.Payload[num + num5 + 2];
					int num9 = frames.Payload[num2 + num5];
					int num10 = frames.Payload[num2 + num5 + 1];
					byte b = frames.Payload[num2 + num5 + 2];
					int num11 = (num8 * 30 + num7 * 59 + num6 * 11) / 100;
					int num12 = (b * 30 + num10 * 59 + num9 * 11) / 100;
					int num13 = Math.Abs(num11 - num12);
					array[j] = (byte)num13;
				}
			}
			Bitmap bitmap = new Bitmap(frames.Width, frames.Height, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, frames.Width, frames.Height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
			try
			{
				int stride = bitmapData.Stride;
				byte[] array2 = new byte[stride * frames.Height];
				for (int k = 0; k < frames.Height; k++)
				{
					int num14 = k * frames.Width;
					int num15 = k * stride;
					for (int l = 0; l < frames.Width; l++)
					{
						array2[num15 + l * 3 + 2] = (array2[num15 + l * 3 + 1] = (array2[num15 + l * 3] = array[num14 + l]));
					}
				}
				Marshal.Copy(array2, 0, bitmapData.Scan0, array2.Length);
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			return bitmap;
		}

		private PointXYZRGBA[] ReceivePointCloud(int port, int timeoutMs)
		{
			TcpClient tcpClient = ConnectWithRetry(Ip, port, timeoutMs);
			tcpClient.ReceiveTimeout = timeoutMs;
			tcpClient.SendTimeout = timeoutMs;
			using (NetworkStream ns = tcpClient.GetStream())
			{
				int size = Marshal.SizeOf(typeof(PointCloudHeader));
				PointCloudHeader pointCloudHeader = ByteArrayToStruct<PointCloudHeader>(ReadExact(ns, size));
				if (pointCloudHeader.Magic != 1346587716)
				{
					throw new Exception("Invalid point cloud header magic");
				}
				if (pointCloudHeader.Format != 1)
				{
					throw new Exception("Unsupported point cloud format");
				}
				LastPointCloudHasUv = false;
				int size2 = checked((int)(pointCloudHeader.PointCount * pointCloudHeader.BytesPerPoint));
				byte[] value = ReadExact(ns, size2);
				PointXYZRGBA[] array = new PointXYZRGBA[pointCloudHeader.PointCount];
				int num = Marshal.SizeOf(typeof(PackedPointXYZRGBA));
				int num2 = Marshal.SizeOf(typeof(PackedPointXYZRGBA_V1));
				GCHandle gCHandle = GCHandle.Alloc(value, GCHandleType.Pinned);
				try
				{
					IntPtr pointer = gCHandle.AddrOfPinnedObject();
					for (int i = 0; i < array.Length; i++)
					{
						IntPtr ptr = IntPtr.Add(pointer, i * checked((int)pointCloudHeader.BytesPerPoint));
						if (pointCloudHeader.BytesPerPoint == (uint)num)
						{
							LastPointCloudHasUv = true;
							PackedPointXYZRGBA packedPointXYZRGBA = (PackedPointXYZRGBA)Marshal.PtrToStructure(ptr, typeof(PackedPointXYZRGBA));
							array[i] = new PointXYZRGBA
							{
								X = packedPointXYZRGBA.X,
								Y = packedPointXYZRGBA.Y,
								Z = packedPointXYZRGBA.Z,
								R = packedPointXYZRGBA.R,
								G = packedPointXYZRGBA.G,
								B = packedPointXYZRGBA.B,
								A = packedPointXYZRGBA.A,
								U = packedPointXYZRGBA.U,
								V = packedPointXYZRGBA.V
							};
							continue;
						}
						if (pointCloudHeader.BytesPerPoint == (uint)num2)
						{
							PackedPointXYZRGBA_V1 packedPointXYZRGBA_V = (PackedPointXYZRGBA_V1)Marshal.PtrToStructure(ptr, typeof(PackedPointXYZRGBA_V1));
							array[i] = new PointXYZRGBA
							{
								X = packedPointXYZRGBA_V.X,
								Y = packedPointXYZRGBA_V.Y,
								Z = packedPointXYZRGBA_V.Z,
								R = packedPointXYZRGBA_V.R,
								G = packedPointXYZRGBA_V.G,
								B = packedPointXYZRGBA_V.B,
								A = packedPointXYZRGBA_V.A,
								U = 0,
								V = 0
							};
							continue;
						}
						throw new Exception("Unsupported point bytesPerPoint: " + pointCloudHeader.BytesPerPoint);
					}
				}
				finally
				{
					gCHandle.Free();
					tcpClient.Close();
				}
				return array;
			}
		}

		public void StopScan()
		{
			SendCommand(new
			{
				cmd = "stop_scan"
			});
		}

		public JObject GetStatus()
		{
			JObject jObject = SendCommand(new
			{
				cmd = "get_status"
			});
			if (jObject != null && (string)jObject["status"] == "ok")
			{
				DecodeImagePort = jObject.Value<int?>("decode_image_port") ?? DecodeImagePort;
				PointCloudPort = jObject.Value<int?>("pointcloud_port") ?? PointCloudPort;
				RawFramesPort = jObject.Value<int?>("raw_frames_port") ?? RawFramesPort;
				DepthMapPort = jObject.Value<int?>("depth_image_port") ?? DepthMapPort;
			}
			return jObject;
		}

		public JObject GetRoiZStats(int x, int y, int w, int h)
		{
			try
			{
				JObject jObject = SendCommand(new
				{
					cmd = "get_roi_z_stats",
					x = x,
					y = y,
					w = w,
					h = h
				}, Math.Max(TimeoutMs, 15000));
				if (jObject == null)
				{
					return null;
				}
				if ((string)jObject["status"] != "ok")
				{
					UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "get_roi_z_stats failed", clearBeforeText: false, isFault: false);
				}
				return jObject;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return null;
			}
		}

		public Image GetImage(string camera, bool jpeg, uint expTime)
		{
			try
			{
				SendCommand(new
				{
					cmd = "get_image",
					camera = camera,
					format = (jpeg ? "JPEG" : "RAW"),
					exposure_time = expTime
				});
				TcpClient tcpClient = new TcpClient();
				tcpClient.ReceiveTimeout = TimeoutMs;
				tcpClient.Connect(Ip, ImagePort);
				NetworkStream stream = tcpClient.GetStream();
				int size = Marshal.SizeOf(typeof(ImageHeader));
				ImageHeader imageHeader = ByteArrayToStruct<ImageHeader>(ReadExact(stream, size));
				if (imageHeader.Magic != 1229801299)
				{
					throw new Exception("Invalid image header magic");
				}
				byte[] array = ReadExact(stream, (int)imageHeader.DataSize);
				stream.Close();
				tcpClient.Close();
				if (imageHeader.Format == 2)
				{
					Bitmap bitmap;
					using (MemoryStream stream2 = new MemoryStream(array))
					{
						bitmap = new Bitmap(stream2);
					}
					image = new Image<Gray, byte>(bitmap);
					return bitmap;
				}
				if (imageHeader.Format == 1)
				{
					Bitmap bitmap2 = (RawPayloadIsRgb ? CreateBitmapFromRawRgb(array, (int)imageHeader.Width, (int)imageHeader.Height) : CreateBitmapFromRawBgr(array, (int)imageHeader.Width, (int)imageHeader.Height));
					image = new Image<Gray, byte>(bitmap2);
					return bitmap2;
				}
				throw new NotSupportedException("Unsupported image format: " + imageHeader.Format);
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return null;
			}
		}

		public Image GetDecodeImage(bool jpeg = true, string decodeView = "col")
		{
			try
			{
				if (decodeView != "col" && decodeView != "row" && decodeView != "both")
				{
					decodeView = "col";
				}
				JObject jObject = SendCommand(new
				{
					cmd = "get_decode_image",
					format = (jpeg ? "JPEG" : "RAW"),
					decode_view = decodeView
				});
				if (jObject == null)
				{
					return null;
				}
				if ((string)jObject["status"] != "ok")
				{
					UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "get_decode_image failed", clearBeforeText: false, isFault: false);
					return null;
				}
				int port = (DecodeImagePort = jObject.Value<int?>("image_port") ?? DecodeImagePort);
				int num2 = Math.Max(TimeoutMs, 45000);
				TcpClient tcpClient = ConnectWithRetry(Ip, port, num2);
				tcpClient.ReceiveTimeout = num2;
				tcpClient.SendTimeout = num2;
				NetworkStream stream = tcpClient.GetStream();
				int size = Marshal.SizeOf(typeof(ImageHeader));
				ImageHeader imageHeader = ByteArrayToStruct<ImageHeader>(ReadExact(stream, size));
				if (imageHeader.Magic != 1229801299)
				{
					throw new Exception("Invalid decode image header magic");
				}
				byte[] buffer = ReadExact(stream, (int)imageHeader.DataSize);
				stream.Close();
				tcpClient.Close();
				if (imageHeader.Format == 2)
				{
					Bitmap bitmap = new Bitmap(new MemoryStream(buffer));
					if (LastDecodePreviewImage != null)
					{
						LastDecodePreviewImage.Dispose();
					}
					LastDecodePreviewImage = new Bitmap(bitmap);
					return bitmap;
				}
				UpdateErrorInfo.ShowOnRunInfo("RAW decode image not supported yet in C# side.", clearBeforeText: false, isFault: false);
				throw new NotSupportedException("RAW decode image not supported yet in C# side.");
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				return null;
			}
		}

		public Bitmap GetDepthMapImage(bool jpeg = true, string depthView = "color")
		{
			checked
			{
				try
				{
					if (depthView != "color" && depthView != "raw")
					{
						depthView = "color";
					}
					JObject jObject = SendCommand(new
					{
						cmd = "get_depth_map_image",
						format = (jpeg ? "JPEG" : "RAW"),
						depth_view = depthView
					});
					if (jObject == null)
					{
						return null;
					}
					if ((string)jObject["status"] != "ok")
					{
						UpdateErrorInfo.ShowOnRunInfo(jObject.Value<string>("message") ?? "get_depth_map_image failed", clearBeforeText: false, isFault: false);
						return null;
					}
					int port = (DepthMapPort = jObject.Value<int?>("image_port") ?? DepthMapPort);
					int num2 = Math.Max(TimeoutMs, 45000);
					TcpClient tcpClient = ConnectWithRetry(Ip, port, num2);
					tcpClient.ReceiveTimeout = num2;
					tcpClient.SendTimeout = num2;
					NetworkStream stream = tcpClient.GetStream();
					int size = Marshal.SizeOf(typeof(ImageHeader));
					ImageHeader imageHeader = ByteArrayToStruct<ImageHeader>(ReadExact(stream, size));
					if (imageHeader.Magic != 1229801299)
					{
						throw new Exception("Invalid depth image header magic");
					}
					byte[] array = ReadExact(stream, (int)imageHeader.DataSize);
					stream.Close();
					tcpClient.Close();
					Bitmap bitmap;
					if (imageHeader.Format == 2)
					{
						using (MemoryStream stream2 = new MemoryStream(array))
						{
							using (Bitmap original = new Bitmap(stream2))
							{
								bitmap = new Bitmap(original);
							}
						}
						LastDepthMapRaw = null;
					}
					else if (imageHeader.Format == 1)
					{
						bitmap = (RawPayloadIsRgb ? CreateBitmapFromRawRgb(array, (int)imageHeader.Width, (int)imageHeader.Height) : CreateBitmapFromRawBgr(array, (int)imageHeader.Width, (int)imageHeader.Height));
						LastDepthMapRaw = null;
					}
					else
					{
						if (imageHeader.Format != 3)
						{
							throw new NotSupportedException("Unsupported depth image format: " + imageHeader.Format);
						}
						int num3 = (int)imageHeader.Width;
						int num4 = (int)imageHeader.Height;
						float[] depth = (LastDepthMapRaw = ParseDepth32F(array, num3, num4));
						bitmap = CreateDepthMapPreview(depth, num3, num4);
					}
					if (LastDepthMapImage != null)
					{
						LastDepthMapImage.Dispose();
					}
					LastDepthMapImage = new Bitmap(bitmap);
					return bitmap;
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
					return null;
				}
			}
		}

		private static Bitmap CreateBitmapFromRawBgr(byte[] data, int width, int height)
		{
			if (width <= 0 || height <= 0)
			{
				throw new ArgumentException("Invalid RAW dimensions");
			}
			int num = checked(width * height * 3);
			if (data == null || data.Length != num)
			{
				throw new Exception("Invalid RAW payload size. expected=" + num + ", got=" + (data?.Length ?? 0));
			}
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
			try
			{
				int stride = bitmapData.Stride;
				IntPtr scan = bitmapData.Scan0;
				for (int i = 0; i < height; i++)
				{
					IntPtr destination = IntPtr.Add(scan, i * stride);
					Marshal.Copy(data, i * width * 3, destination, width * 3);
				}
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			return bitmap;
		}

		private static Bitmap CreateBitmapFromRawRgb(byte[] data, int width, int height)
		{
			if (width <= 0 || height <= 0)
			{
				throw new ArgumentException("Invalid RAW dimensions");
			}
			int num = checked(width * height * 3);
			if (data == null || data.Length != num)
			{
				throw new Exception("Invalid RAW RGB payload size. expected=" + num + ", got=" + (data?.Length ?? 0));
			}
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
			try
			{
				int stride = bitmapData.Stride;
				byte[] array = new byte[width * 3];
				for (int i = 0; i < height; i++)
				{
					int num2 = i * width * 3;
					for (int j = 0; j < width; j++)
					{
						int num3 = num2 + j * 3;
						int num4 = j * 3;
						array[num4] = data[num3 + 2];
						array[num4 + 1] = data[num3 + 1];
						array[num4 + 2] = data[num3];
					}
					Marshal.Copy(array, 0, IntPtr.Add(bitmapData.Scan0, i * stride), array.Length);
				}
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			return bitmap;
		}

		private static Bitmap CreateBitmapFromRawGray(byte[] data, int width, int height)
		{
			if (width <= 0 || height <= 0)
			{
				throw new ArgumentException("Invalid RAW dimensions");
			}
			int num = checked(width * height);
			if (data == null || data.Length != num)
			{
				throw new Exception("Invalid RAW Gray payload size. expected=" + num + ", got=" + (data?.Length ?? 0));
			}
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
			try
			{
				int stride = bitmapData.Stride;
				byte[] array = new byte[width * 3];
				for (int i = 0; i < height; i++)
				{
					int num2 = i * width;
					for (int j = 0; j < width; j++)
					{
						byte b = data[num2 + j];
						int num3 = j * 3;
						array[num3] = b;
						array[num3 + 1] = b;
						array[num3 + 2] = b;
					}
					Marshal.Copy(array, 0, IntPtr.Add(bitmapData.Scan0, i * stride), array.Length);
				}
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			return bitmap;
		}

		private static float[] ParseDepth32F(byte[] data, int width, int height)
		{
			int num = checked(width * height * 4);
			if (data == null || data.Length != num)
			{
				throw new Exception("Invalid DEPTH32F payload size. expected=" + num + ", got=" + (data?.Length ?? 0));
			}
			float[] array = new float[width * height];
			Buffer.BlockCopy(data, 0, array, 0, num);
			return array;
		}

		private static Bitmap CreateDepthMapPreview(float[] depth, int width, int height)
		{
			if (depth == null || depth.Length != width * height)
			{
				throw new ArgumentException("Invalid depth buffer");
			}
			float num = float.PositiveInfinity;
			float num2 = float.NegativeInfinity;
			foreach (float num3 in depth)
			{
				if (!float.IsNaN(num3) && !float.IsInfinity(num3))
				{
					if (num3 < num)
					{
						num = num3;
					}
					if (num3 > num2)
					{
						num2 = num3;
					}
				}
			}
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
			try
			{
				int stride = bitmapData.Stride;
				byte[] array = new byte[width * 3];
				bool flag = !float.IsNaN(num) && !float.IsInfinity(num) && !float.IsNaN(num2) && !float.IsInfinity(num2) && !(num2 <= num);
				for (int j = 0; j < height; j++)
				{
					int num4 = j * width;
					for (int k = 0; k < width; k++)
					{
						float num5 = depth[num4 + k];
						byte b = 0;
						byte g = 0;
						byte r = 0;
						if (flag && !float.IsNaN(num5) && !float.IsInfinity(num5))
						{
							float num6 = (num5 - num) / (num2 - num);
							if (num6 < 0f)
							{
								num6 = 0f;
							}
							if (num6 > 1f)
							{
								num6 = 1f;
							}
							JetColor(num6, out r, out g, out b);
						}
						int num7 = k * 3;
						array[num7] = b;
						array[num7 + 1] = g;
						array[num7 + 2] = r;
					}
					Marshal.Copy(array, 0, IntPtr.Add(bitmapData.Scan0, j * stride), array.Length);
				}
			}
			finally
			{
				bitmap.UnlockBits(bitmapData);
			}
			return bitmap;
		}

		private static void JetColor(float t, out byte r, out byte g, out byte b)
		{
			float num = Clamp01(1.5f - Math.Abs(4f * t - 3f));
			float num2 = Clamp01(1.5f - Math.Abs(4f * t - 2f));
			float num3 = Clamp01(1.5f - Math.Abs(4f * t - 1f));
			r = (byte)(num * 255f);
			g = (byte)(num2 * 255f);
			b = (byte)(num3 * 255f);
		}

		private static float Clamp01(float v)
		{
			if (v < 0f)
			{
				return 0f;
			}
			if (v > 1f)
			{
				return 1f;
			}
			return v;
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
					ex = new TimeoutException("Point cloud connect timeout");
				}
				catch (Exception ex2)
				{
					ex = ex2;
					tcpClient.Close();
				}
				Thread.Sleep(200);
			}
			if (ex != null)
			{
				throw new IOException("Point cloud connect failed: " + ex.Message, ex);
			}
			throw new IOException("Point cloud connect failed");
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

		public bool TryComputeAutoPlaneDzFromLastPointCloud(out double dzMm, out string error)
		{
			dzMm = 0.0;
			error = "";
			if (LastPointCloud == null || LastPointCloud.Length == 0)
			{
				error = "Point cloud is empty.";
				return false;
			}
			if (PlaneARoi.Width <= 0 || PlaneARoi.Height <= 0 || PlaneBRoi.Width <= 0 || PlaneBRoi.Height <= 0)
			{
				error = "Plane ROI is not set.";
				return false;
			}
			if (!FitPlaneFromUvRoi(LastPointCloud, PlaneARoi, out var fit))
			{
				error = "Plane A fit failed.";
				return false;
			}
			if (!FitPlaneFromUvRoi(LastPointCloud, PlaneBRoi, out var fit2))
			{
				error = "Plane B fit failed.";
				return false;
			}
			if (Math.Abs(fit.B) < 1E-08 || Math.Abs(fit2.B) < 1E-08)
			{
				error = "Plane equation is unstable.";
				return false;
			}
			double num = (fit.CentroidX + fit2.CentroidX) * 0.5;
			double num2 = (fit.CentroidY + fit2.CentroidY) * 0.5;
			double num3 = (fit.D - fit.A * num - fit.C * num2) / fit.B;
			double num4 = (fit2.D - fit2.A * num - fit2.C * num2) / fit2.B;
			dzMm = Math.Abs(num3 - num4);
			return true;
		}

		private static bool FitPlaneFromUvRoi(PointXYZRGBA[] cloud, Rectangle roi, out PlaneFit fit)
		{
			fit = default;
			if (cloud == null || cloud.Length == 0)
			{
				return false;
			}
			List<P3> list = new List<P3>(2048);
			for (int i = 0; i < cloud.Length; i++)
			{
				PointXYZRGBA pointXYZRGBA = cloud[i];
				if (PointInRectUv(roi, pointXYZRGBA.U, pointXYZRGBA.V) && !float.IsNaN(pointXYZRGBA.X) && !float.IsNaN(pointXYZRGBA.Y) && !float.IsNaN(pointXYZRGBA.Z) && !float.IsInfinity(pointXYZRGBA.X) && !float.IsInfinity(pointXYZRGBA.Y) && !float.IsInfinity(pointXYZRGBA.Z))
				{
					list.Add(new P3
					{
						X = pointXYZRGBA.X,
						Y = pointXYZRGBA.Y,
						Z = pointXYZRGBA.Z
					});
				}
			}
			if (list.Count < 30)
			{
				return false;
			}
			int count = list.Count;
			int num = 12000;
			if (count > num)
			{
				int num2 = Math.Max(1, count / num);
				List<P3> list2 = new List<P3>(num + 8);
				for (int j = 0; j < list.Count; j += num2)
				{
					list2.Add(list[j]);
				}
				list = list2;
				count = list.Count;
			}
			int num3 = 0;
			bool[] array = null;
			Random random = new Random((roi.X * 73856093) ^ (roi.Y * 19349663) ^ (roi.Width * 83492791) ^ (roi.Height * 1237) ^ count);
			for (int k = 0; k < 140; k++)
			{
				int num4 = random.Next(count);
				int num5 = random.Next(count);
				int num6 = random.Next(count);
				if (num4 == num5 || num4 == num6 || num5 == num6)
				{
					continue;
				}
				P3 p = list[num4];
				P3 p2 = list[num5];
				P3 p3 = list[num6];
				double num7 = p2.X - p.X;
				double num8 = p2.Y - p.Y;
				double num9 = p2.Z - p.Z;
				double num10 = p3.X - p.X;
				double num11 = p3.Y - p.Y;
				double num12 = p3.Z - p.Z;
				double num13 = num8 * num12 - num9 * num11;
				double num14 = num9 * num10 - num7 * num12;
				double num15 = num7 * num11 - num8 * num10;
				double num16 = Math.Sqrt(num13 * num13 + num14 * num14 + num15 * num15);
				if (num16 < 1E-09)
				{
					continue;
				}
				num13 /= num16;
				num14 /= num16;
				num15 /= num16;
				double num17 = 0.0 - (num13 * p.X + num14 * p.Y + num15 * p.Z);
				int num18 = 0;
				bool[] array2 = new bool[count];
				for (int l = 0; l < count; l++)
				{
					P3 p4 = list[l];
					if (Math.Abs(num13 * p4.X + num14 * p4.Y + num15 * p4.Z + num17) <= 1.2)
					{
						array2[l] = true;
						num18++;
					}
				}
				if (num18 > num3)
				{
					num3 = num18;
					array = array2;
				}
			}
			if (array == null || num3 < 30)
			{
				return false;
			}
			double num19 = 0.0;
			double num20 = 0.0;
			double num21 = 0.0;
			double num22 = 0.0;
			double num23 = 0.0;
			double num24 = 0.0;
			double num25 = 0.0;
			double num26 = 0.0;
			int num27 = 0;
			for (int m = 0; m < count; m++)
			{
				if (array[m])
				{
					P3 p5 = list[m];
					double x = p5.X;
					double y = p5.Y;
					double z = p5.Z;
					num19 += x;
					num20 += y;
					num21 += z;
					num22 += x * x;
					num23 += y * y;
					num24 += x * y;
					num25 += x * z;
					num26 += y * z;
					num27++;
				}
			}
			if (num27 < 30)
			{
				return false;
			}
			if (!Solve3x3(new double[3, 4]
			{
				{ num22, num24, num19, num25 },
				{ num24, num23, num20, num26 },
				{ num19, num20, num27, num21 }
			}, out var x2, out var y2, out var z2))
			{
				return false;
			}
			fit.A = 0.0 - x2;
			fit.B = 1.0;
			fit.C = 0.0 - y2;
			fit.D = z2;
			fit.CentroidX = num19 / (double)num27;
			fit.CentroidY = num20 / (double)num27;
			fit.CentroidZ = num21 / (double)num27;
			fit.Count = num27;
			return true;
		}

		private static bool PointInRectUv(Rectangle roi, ushort u, ushort v)
		{
			if (u >= roi.Left && u < roi.Right && v >= roi.Top)
			{
				return v < roi.Bottom;
			}
			return false;
		}

		private static bool Solve3x3(double[,] m, out double x, out double y, out double z)
		{
			x = (y = (z = 0.0));
			for (int i = 0; i < 3; i++)
			{
				int num = i;
				double num2 = Math.Abs(m[i, i]);
				for (int j = i + 1; j < 3; j++)
				{
					double num3 = Math.Abs(m[j, i]);
					if (num3 > num2)
					{
						num2 = num3;
						num = j;
					}
				}
				if (num2 < 1E-12)
				{
					return false;
				}
				if (num != i)
				{
					for (int k = i; k < 4; k++)
					{
						double num4 = m[i, k];
						m[i, k] = m[num, k];
						m[num, k] = num4;
					}
				}
				double num5 = m[i, i];
				for (int l = i; l < 4; l++)
				{
					m[i, l] /= num5;
				}
				for (int n = 0; n < 3; n++)
				{
					if (n != i)
					{
						double num6 = m[n, i];
						for (int num7 = i; num7 < 4; num7++)
						{
							m[n, num7] -= num6 * m[i, num7];
						}
					}
				}
			}
			x = m[0, 3];
			y = m[1, 3];
			z = m[2, 3];
			return true;
		}

		public Bitmap RenderPointCloudFrontView(int width, int height, bool useColor = true)
		{
			if (LastPointCloud == null || LastPointCloud.Length == 0)
			{
				return null;
			}
			if (width <= 0 || height <= 0)
			{
				return null;
			}
			float num = float.PositiveInfinity;
			float num2 = float.NegativeInfinity;
			float num3 = float.PositiveInfinity;
			float num4 = float.NegativeInfinity;
			float num5 = float.PositiveInfinity;
			float num6 = float.NegativeInfinity;
			for (int i = 0; i < LastPointCloud.Length; i++)
			{
				PointXYZRGBA pointXYZRGBA = LastPointCloud[i];
				if (!float.IsNaN(pointXYZRGBA.X) && !float.IsNaN(pointXYZRGBA.Y) && !float.IsNaN(pointXYZRGBA.Z) && !float.IsInfinity(pointXYZRGBA.X) && !float.IsInfinity(pointXYZRGBA.Y) && !float.IsInfinity(pointXYZRGBA.Z))
				{
					if (pointXYZRGBA.X < num)
					{
						num = pointXYZRGBA.X;
					}
					if (pointXYZRGBA.X > num2)
					{
						num2 = pointXYZRGBA.X;
					}
					if (pointXYZRGBA.Y < num3)
					{
						num3 = pointXYZRGBA.Y;
					}
					if (pointXYZRGBA.Y > num4)
					{
						num4 = pointXYZRGBA.Y;
					}
					if (pointXYZRGBA.Z < num5)
					{
						num5 = pointXYZRGBA.Z;
					}
					if (pointXYZRGBA.Z > num6)
					{
						num6 = pointXYZRGBA.Z;
					}
				}
			}
			if (float.IsNaN(num) || float.IsInfinity(num) || float.IsNaN(num3) || float.IsInfinity(num3) || float.IsNaN(num5) || float.IsInfinity(num5))
			{
				return null;
			}
			float num7 = num2 - num;
			float num8 = num4 - num3;
			if (num7 <= 0f || num8 <= 0f)
			{
				return null;
			}
			float num9 = num7 * 0.02f;
			float num10 = num8 * 0.02f;
			num -= num9;
			num2 += num9;
			num3 -= num10;
			num4 += num10;
			num7 = num2 - num;
			num8 = num4 - num3;
			float num11 = Math.Min((float)(width - 1) / num7, (float)(height - 1) / num8);
			float num12 = ((num6 > num5) ? (1f / (num6 - num5)) : 0f);
			float[] array = new float[width * height];
			for (int j = 0; j < array.Length; j++)
			{
				array[j] = float.MaxValue;
			}
			Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.WriteOnly, bitmap.PixelFormat);
			int stride = bitmapData.Stride;
			byte[] array2 = new byte[Math.Abs(stride) * height];
			for (int k = 0; k < LastPointCloud.Length; k++)
			{
				PointXYZRGBA pointXYZRGBA2 = LastPointCloud[k];
				if (float.IsNaN(pointXYZRGBA2.X) || float.IsNaN(pointXYZRGBA2.Y) || float.IsNaN(pointXYZRGBA2.Z) || float.IsInfinity(pointXYZRGBA2.X) || float.IsInfinity(pointXYZRGBA2.Y) || float.IsInfinity(pointXYZRGBA2.Z))
				{
					continue;
				}
				int num13 = (int)((pointXYZRGBA2.X - num) * num11);
				int num14 = (int)((num4 - pointXYZRGBA2.Y) * num11);
				if ((uint)num13 >= (uint)width || (uint)num14 >= (uint)height)
				{
					continue;
				}
				int num15 = num14 * width + num13;
				if (pointXYZRGBA2.Z >= array[num15])
				{
					continue;
				}
				array[num15] = pointXYZRGBA2.Z;
				int num16 = num14 * stride + num13 * 3;
				if (num16 < 0 || num16 + 2 >= array2.Length)
				{
					continue;
				}
				byte b;
				byte b2;
				byte b3;
				if (useColor)
				{
					b = pointXYZRGBA2.R;
					b2 = pointXYZRGBA2.G;
					b3 = pointXYZRGBA2.B;
				}
				else
				{
					int num17 = 255;
					if (num12 > 0f)
					{
						float num18 = (pointXYZRGBA2.Z - num5) * num12;
						if (num18 < 0f)
						{
							num18 = 0f;
						}
						if (num18 > 1f)
						{
							num18 = 1f;
						}
						num17 = 255 - (int)(num18 * 255f);
					}
					b = (b2 = (b3 = (byte)num17));
				}
				array2[num16] = b3;
				array2[num16 + 1] = b2;
				array2[num16 + 2] = b;
			}
			Marshal.Copy(array2, 0, bitmapData.Scan0, array2.Length);
			bitmap.UnlockBits(bitmapData);
			if (LastPointCloudImage != null)
			{
				LastPointCloudImage.Dispose();
				LastPointCloudImage = null;
			}
			LastPointCloudImage = bitmap;
			return bitmap;
		}
	}
}
