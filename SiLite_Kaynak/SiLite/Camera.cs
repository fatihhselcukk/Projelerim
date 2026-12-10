using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Matrox.MatroxImagingLibrary;
using TIS.Imaging;

namespace SiLite
{
	public class Camera
	{
		private ICImagingControl icCamera;

		public bool isCameraOnline;

		public float fps = 30f;

		public int cropWidth;

		public int cropHeight;

		public int cropYOffset;

		private Image<Gray, byte> image;

		private Image<Gray, byte> hdrImage;

		public MIL_ID uniformCalibration;

		public MIL_ID tsai_calibration;

		private int bytesPerLine;

		public CamInfo camInfo;

		public VideoCapture vidCapDirectShow;

		private Thread thProfiler;

		private System.Threading.Timer tmrFPS;

		public int frameCounter;

		public int realFps;

		private VCDSwitchProperty TriggerMode;

		private VCDButtonProperty SoftwareTrigger;

		public bool deviceTriggerEnable;

		private string liveFps;

		public int rectImageROIWidth = 3072;

		public int rectImageROIHeight = 348;

		private Point rectImageROIPoint = new Point(0, 596);

		private ManualResetEvent imageGrabbed = new ManualResetEvent(initialState: false);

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

		public IntPtr getImagePtr
		{
			get
			{
				if (image != null)
				{
					return image.Mat.Ptr;
				}
				return IntPtr.Zero;
			}
		}

		public Image<Gray, byte> getImage
		{
			get
			{
				// Alanı bir kez oku ve kopyala: başka iş parçacığı image'ı değiştirirse eski görüntü
				// kopyalama sürerken GC tarafından serbest bırakılıp cvextern'de çökme olmasın.
				Image<Gray, byte> img = image;
				if (img == null)
				{
					return null;
				}
				Image<Gray, byte> copy = img.Clone();
				GC.KeepAlive(img);
				return copy;
			}
		}

		public Image<Gray, byte> getHdrImage
		{
			get
			{
				Image<Gray, byte> img = hdrImage;
				if (img == null)
				{
					return null;
				}
				Image<Gray, byte> copy = img.Clone();
				GC.KeepAlive(img);
				return copy;
			}
		}

		public int getLiveFps
		{
			get
			{
				if (!string.IsNullOrEmpty(liveFps))
				{
					return int.Parse(liveFps);
				}
				return 0;
			}
		}

		public void resetImageData()
		{
			image = null;
		}

		public Camera(CamInfo camInfo)
		{
			this.camInfo = camInfo;
			if (camInfo != null)
			{
				fps = (float)Math.Max(1.0, camInfo.fps);
			}
		}

		public void GetRotationMatrixMIL()
		{
			if (!(tsai_calibration == 0))
			{
				MIL_ID BufIdPtr = MIL.M_NULL;
				MIL.MbufAlloc2d(StartMeasurement.MilSystem, 3, 3, 1207959584, 64L, ref BufIdPtr);
				MIL.McalGetCoordinateSystem(tsai_calibration, 2L, 16777216L, 3410L, BufIdPtr, MIL.M_NULL, MIL.M_NULL, MIL.M_NULL, MIL.M_NULL);
				if (!(BufIdPtr == 0))
				{
					float[,] userArrayPtr = new float[3, 3];
					MIL.MbufGet2d(BufIdPtr, 0, 0, 3, 3, userArrayPtr);
					new Mat(3, 3, DepthType.Cv64F, 1);
				}
			}
		}

		public void ShowProperty()
		{
			if (icCamera.DeviceValid)
			{
				icCamera.Invoke((MethodInvoker)(() =>
				{
					icCamera.ShowPropertyDialog();
				}));
			}
		}

		public void PushDeviceTrigger()
		{
			if (!deviceTriggerEnable)
			{
				UpdateErrorInfo.ShowOnRunInfo("Device Trigger Mode Kapalı !!!", clearBeforeText: true, isFault: true);
				return;
			}
			WithReconnect(() =>
			{
				imageGrabbed.Reset();
				SoftwareTrigger.Push();
				if (!imageGrabbed.WaitOne(5000))
				{
					UpdateErrorInfo.ShowOnRunInfo("Image Grabbed Timeout !!!", clearBeforeText: true, isFault: true);
					return false;
				}
				return true;
			});
		}

		public void TriggerDirectShow()
		{
			if (vidCapDirectShow != null)
			{
				imageGrabbed.Reset();
				image = new Image<Gray, byte>(camInfo.width, camInfo.height);
				vidCapDirectShow.Grab();
			}
		}

		public void VidCapDirectShow_ImageGrabbed(object sender, EventArgs e)
		{
			vidCapDirectShow.Retrieve(image);
			imageGrabbed.Set();
		}

		private void Callback(object state)
		{
			tmrFPS.Change(new TimeSpan(0, 0, 1), new TimeSpan(1, 0, 0));
			liveFps = frameCounter.ToString();
			frameCounter = 0;
		}

		private bool initCropping;

		private bool initFlipVertical;

		private string initFormat = "Y800 (3072x2048)";

		/// <summary>Init tetik modunda istendi mi (açılışta bulunamayan kamera da Reconnect'te tetik modunda açılsın).</summary>
		private bool initDeviceTrigger;

		/// <summary>Son Init kamerayı bulup açarken hata verdiyse mesajı (takılı değilse null).</summary>
		public string lastInitError;

		/// <summary>USB bağlantısı koptu (DeviceLost geldi); sonraki tetikte kamera yeniden açılır.</summary>
		private volatile bool deviceLost;

		private int reconnectBusy;

		/// <param name="silent">Kamera yoksa kutu açma, Run Info'ya yaz.</param>
		/// <param name="quiet">Kamera yoksa hiçbir şey yazma (açılış; hata programı seçince o programda verilir).</param>
		public bool Init(bool isCropping = false, bool deviceTrigger = false, bool flipVertical = false, string format = "Y800 (3072x2048)", bool silent = false, bool quiet = false)
		{
			initCropping = isCropping;
			initFlipVertical = flipVertical;
			initFormat = format;
			initDeviceTrigger = deviceTrigger;
			lastInitError = null;
			try
			{
				string[] array = new string[20];
				icCamera = new ICImagingControl();
				// Forma eklenmeden çalışsın: pencere tutamacı oluştur, canlı görüntü kontrolün kendisinde çizilmesin
				icCamera.CreateControl();
				icCamera.LiveDisplay = false;
				for (int i = 0; i < icCamera.Devices.Length; i++)
				{
					icCamera.Devices[i].GetSerialNumber(out array[i]);
				}
				for (int j = 0; j < array.Length; j++)
				{
					if (camInfo.serial == array[j])
					{
						icCamera.Device = icCamera.Devices[j];
					}
				}
				if (icCamera.Devices.Length == 0 || camInfo.serial == null)
				{
					isCameraOnline = false;
					if (quiet)
					{
					}
					else if (silent)
					{
						UpdateErrorInfo.ShowOnRunInfo(camInfo.name + " bulunamadı: USB kablosunu kontrol edin.", clearBeforeText: true, isFault: true);
					}
					else
					{
						MessageBox.Show(camInfo.serial + " Seri No'lu Kamera Takılı Değil !!! \n Lütfen USB Kablosunun Kontrol Ünitesine Takılı Olduğundan Emin Olun.");
					}
					return false;
				}
				if (icCamera.Device != "")
				{
					// Otomatik pozlama açıksa kamera program/HDR pozlamalarını ezer: kapat
					try
					{
						VCDSwitchProperty expAuto = (VCDSwitchProperty)icCamera.VCDPropertyItems.FindInterface(VCDGUIDs.VCDID_Exposure, VCDGUIDs.VCDElement_Auto, VCDGUIDs.VCDInterface_Switch);
						if (expAuto != null)
						{
							expAuto.Switch = false;
						}
					}
					catch
					{
					}
					// Gain her açılışta 0 dB, otomatik gain kapalı
					try
					{
						VCDSwitchProperty gainAuto = (VCDSwitchProperty)icCamera.VCDPropertyItems.FindInterface(VCDGUIDs.VCDID_Gain, VCDGUIDs.VCDElement_Auto, VCDGUIDs.VCDInterface_Switch);
						if (gainAuto != null)
						{
							gainAuto.Switch = false;
						}
						VCDAbsoluteValueProperty gainAbs = (VCDAbsoluteValueProperty)icCamera.VCDPropertyItems.FindInterface(VCDGUIDs.VCDID_Gain, VCDGUIDs.VCDElement_Value, VCDGUIDs.VCDInterface_AbsoluteValue);
						if (gainAbs != null)
						{
							gainAbs.Value = Math.Max(0.0, gainAbs.RangeMin);
						}
						else
						{
							VCDRangeProperty gainRange = (VCDRangeProperty)icCamera.VCDPropertyItems.FindInterface(VCDGUIDs.VCDID_Gain, VCDGUIDs.VCDElement_Value, VCDGUIDs.VCDInterface_Range);
							if (gainRange != null)
							{
								gainRange.Value = gainRange.RangeMin;
							}
						}
					}
					catch
					{
					}
					((VCDAbsoluteValueProperty)icCamera.VCDPropertyItems.FindInterface(VCDGUIDs.VCDID_Exposure.ToString() + ":" + VCDGUIDs.VCDElement_Value.ToString() + ":" + VCDGUIDs.VCDInterface_AbsoluteValue.ToString())).Value = camInfo.exposureTime;
					icCamera.DeviceTrigger = deviceTrigger;
					icCamera.VideoFormat = format;
					icCamera.MemoryPixelFormat = PixelFormat.Format8bppIndexed;
					icCamera.DeviceFrameRate = fps;
					icCamera.LiveCaptureContinuous = true;
					icCamera.ImageAvailableExecutionMode = EventExecutionMode.MultiThreaded;
					if (deviceTrigger)
					{
						TriggerMode = (VCDSwitchProperty)icCamera.VCDPropertyItems.FindInterface(VCDGUIDs.VCDID_TriggerMode, VCDGUIDs.VCDElement_Value, VCDGUIDs.VCDInterface_Switch);
						SoftwareTrigger = (VCDButtonProperty)icCamera.VCDPropertyItems.FindInterface(VCDGUIDs.VCDID_TriggerMode, VCDGUIDs.VCDElement_SoftwareTrigger, VCDGUIDs.VCDInterface_Button);
						TriggerMode.Switch = true;
						deviceTriggerEnable = true;
					}
					if (flipVertical)
					{
						FrameFilter frameFilter = icCamera.FrameFilterCreate("Rotate Flip", "");
						if (frameFilter == null)
						{
							MessageBox.Show("Failed to create RotateFlipFilter");
						}
						else
						{
							icCamera.DeviceFrameFilters.Add(frameFilter);
						}
						frameFilter.SetBoolParameter("Flip V", value: true);
					}
					if (isCropping && (cropHeight != 0 || cropYOffset != 0 || cropWidth != 0))
					{
						VideoFormat videoFormat = FindBestMatchingVideoFormat(icCamera, "Y800", cropWidth, cropHeight, "");
						rectImageROIWidth = videoFormat.Width;
						rectImageROIHeight = videoFormat.Height;
						icCamera.VideoFormat = videoFormat;
						icCamera.DeviceFrameRate = fps;
						Set_Partial_scan_Auto_center_Switch(icCamera, OnOff: false);
						int num = 0;
						int num2 = num % 4;
						if (num2 != 0)
						{
							num -= num2;
						}
						int num3 = cropYOffset;
						int num4 = num3 % 4;
						if (num4 != 0)
						{
							num3 -= num4;
						}
						SetPartial_scanX_OffsetValue(icCamera, num);
						SetPartial_scanY_OffsetValue(icCamera, num3);
						rectImageROIPoint.X = num;
						rectImageROIPoint.Y = num3;
					}
				}
				if (icCamera.Device != "")
				{
					icCamera.ImageAvailable += OnImageAvailable;
					icCamera.DeviceLost += (s, e) =>
					{
						deviceLost = true;
						UpdateErrorInfo.ShowOnRunInfo(camInfo.name + " bağlantısı koptu. Kablo takılınca Trig ile yeniden bağlanır.", clearBeforeText: true, isFault: true);
					};
				}
				if (icCamera.AccessibilityObject == null)
				{
					return false;
				}
				if (icCamera.Device != "")
				{
					icCamera.LiveStart();
				}
				isCameraOnline = true;
				deviceLost = false;
				tmrFPS?.Dispose();
				tmrFPS = new System.Threading.Timer(Callback, null, new TimeSpan(0, 0, 1), new TimeSpan(1, 0, 0));
				return true;
			}
			catch (Exception ex)
			{
				lastInitError = ex.Message;
				if (!quiet)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				}
				return false;
			}
		}

		public void CameraCalibRestoreTsai(string fileName)
		{
			if (File.Exists(fileName))
			{
				MIL.McalRestore(fileName, StartMeasurement.MilSystem, 268435456L, ref tsai_calibration);
			}
			else
			{
				UpdateErrorInfo.ShowOnRunInfo(fileName + " Kalibrasyon Dosyası Bulunamadı !", clearBeforeText: true, isFault: true);
			}
		}

		public void CameraCalibRestoreUniform(string fileName)
		{
			if (File.Exists(fileName))
			{
				MIL.McalRestore(fileName, StartMeasurement.MilSystem, 268435456L, ref uniformCalibration);
			}
			else
			{
				UpdateErrorInfo.ShowOnRunInfo(fileName + " Kalibrasyon Dosyası Bulunamadı !", clearBeforeText: true, isFault: true);
			}
		}

		public void OpenDeviceProperties()
		{
			if (icCamera != null)
			{
				icCamera.ShowPropertyDialog();
			}
		}

		/// <summary>Kameradaki güncel pozlama (s); okunamazsa NaN.</summary>
		public double ReadCameraExposure()
		{
			try
			{
				VCDAbsoluteValueProperty p = (VCDAbsoluteValueProperty)icCamera.VCDPropertyItems.FindInterface(VCDIDs.VCDID_Exposure + ":" + VCDIDs.VCDElement_Value + ":" + VCDIDs.VCDInterface_AbsoluteValue);
				return (p != null) ? p.Value : double.NaN;
			}
			catch
			{
				return double.NaN;
			}
		}

		public void CropCamera(int height, int yOffset, int xOffset = 0, int width = 3072)
		{
			if (icCamera != null)
			{
				icCamera.LiveStop();
				VideoFormat videoFormat = FindBestMatchingVideoFormat(icCamera, "Y800", width, height, "");
				_ = videoFormat.Width;
				_ = videoFormat.Height;
				icCamera.VideoFormat = videoFormat;
				icCamera.DeviceFrameRate = fps;
				Set_Partial_scan_Auto_center_Switch(icCamera, OnOff: false);
				int num = xOffset;
				int num2 = num % 4;
				if (num2 != 0)
				{
					num -= num2;
				}
				int num3 = yOffset;
				int num4 = num3 % 4;
				if (num4 != 0)
				{
					num3 -= num4;
				}
				SetPartial_scanX_OffsetValue(icCamera, num);
				SetPartial_scanY_OffsetValue(icCamera, num3);
				icCamera.LiveStart();
			}
		}

		public void StartCamera()
		{
			if (icCamera == null)
			{
				return;
			}
			if (icCamera.InvokeRequired)
			{
				icCamera.Invoke((MethodInvoker)(() =>
				{
					icCamera.LiveStart();
				}));
			}
			else
			{
				icCamera.LiveStart();
			}
			isCameraOnline = true;
		}

		public void RotateCamera(int degree)
		{
			if (icCamera != null && icCamera.LiveVideoRunning)
			{
				icCamera.LiveStop();
				FrameFilter frameFilter = icCamera.FrameFilterCreate("Rotate Flip", "");
				if (frameFilter == null)
				{
					MessageBox.Show("Failed to create RotateFlipFilter");
				}
				else
				{
					icCamera.DeviceFrameFilters.Add(frameFilter);
				}
				frameFilter.SetIntParameter("Rotation Angle", degree);
				icCamera.LiveStart();
			}
		}

		public void FlipCameraHorizontal()
		{
			if (icCamera != null && icCamera.LiveVideoRunning)
			{
				icCamera.LiveStop();
				FrameFilter frameFilter = icCamera.FrameFilterCreate("Rotate Flip", "");
				if (frameFilter == null)
				{
					MessageBox.Show("Failed to create RotateFlipFilter");
				}
				else
				{
					icCamera.DeviceFrameFilters.Add(frameFilter);
				}
				frameFilter.SetBoolParameter("Flip H", value: true);
				icCamera.LiveStart();
			}
		}

		public void FlipCameraVertical()
		{
			if (icCamera != null && icCamera.LiveVideoRunning)
			{
				icCamera.LiveStop();
				FrameFilter frameFilter = icCamera.FrameFilterCreate("Rotate Flip", "");
				if (frameFilter == null)
				{
					MessageBox.Show("Failed to create RotateFlipFilter");
				}
				else
				{
					icCamera.DeviceFrameFilters.Add(frameFilter);
				}
				frameFilter.SetBoolParameter("Flip V", value: true);
				icCamera.LiveStart();
			}
		}

		private VideoFormat FindBestMatchingVideoFormat(ICImagingControl IC, string Format, int vWidth, int vHeight, string BinnSkip)
		{
			if (IC.DeviceValid)
			{
				VideoFormatDesc[] videoFormatDescs = IC.VideoFormatDescs;
				foreach (VideoFormatDesc videoFormatDesc in videoFormatDescs)
				{
					if (!videoFormatDesc.Name.Contains(Format))
					{
						continue;
					}
					bool flag = false;
					if (BinnSkip != "")
					{
						if (videoFormatDesc.Name.Contains(BinnSkip))
						{
							flag = true;
						}
					}
					else if (!videoFormatDesc.Name.Contains("ing"))
					{
						flag = true;
					}
					if (flag)
					{
						if (vWidth > videoFormatDesc.MaxSize.Width)
						{
							vWidth = videoFormatDesc.MaxSize.Width;
						}
						if (vHeight > videoFormatDesc.MaxSize.Height)
						{
							vHeight = videoFormatDesc.MaxSize.Height;
						}
						if (vWidth < videoFormatDesc.MinSize.Width)
						{
							vWidth = videoFormatDesc.MinSize.Width;
						}
						if (vHeight < videoFormatDesc.MinSize.Height)
						{
							vHeight = videoFormatDesc.MinSize.Height;
						}
						vHeight = vHeight / videoFormatDesc.StepSize.Height * videoFormatDesc.StepSize.Height;
						vWidth = vWidth / videoFormatDesc.StepSize.Width * videoFormatDesc.StepSize.Width;
						if (videoFormatDesc.IsValidSize(vWidth, vHeight))
						{
							return videoFormatDesc.CreateVideoFormat(vWidth, vHeight);
						}
					}
				}
			}
			return null;
		}

		public void SetCameraExposure(double ExposureTime)
		{
			try
			{
				if (icCamera != null)
				{
					icCamera.Invoke((MethodInvoker)(() =>
					{
						((VCDAbsoluteValueProperty)icCamera.VCDPropertyItems.FindInterface(VCDIDs.VCDID_Exposure + ":" + VCDIDs.VCDElement_Value + ":" + VCDIDs.VCDInterface_AbsoluteValue)).Value = ExposureTime;
					}));
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		public void SetFrameRate(float rate)
		{
			try
			{
				fps = Math.Max(1f, rate);
				if (icCamera != null)
				{
					icCamera.Invoke((MethodInvoker)(() =>
					{
						icCamera.LiveStop();
						icCamera.DeviceFrameRate = fps;
						icCamera.LiveStart();
					}));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Tetik modunu aç/kapat. DMM 37UX gibi kameralar canlı akış sürerken Trigger Mode yazılmasına izin vermiyor
		/// ("A set operation on a VCDProperty object failed"): akış durdurulur, mod yazılır, akış yeniden başlatılır.
		/// </summary>
		private void SetTriggerSwitch(bool on)
		{
			bool wasLive = icCamera.LiveVideoRunning;
			if (wasLive) icCamera.LiveStop();
			try
			{
				TriggerMode = (VCDSwitchProperty)icCamera.VCDPropertyItems.FindInterface(VCDIDs.VCDID_TriggerMode, VCDIDs.VCDElement_Value, VCDIDs.VCDInterface_Switch);
				SoftwareTrigger = (VCDButtonProperty)icCamera.VCDPropertyItems.FindInterface(VCDIDs.VCDID_TriggerMode, VCDIDs.VCDElement_SoftwareTrigger, VCDIDs.VCDInterface_Button);
				if (TriggerMode != null) TriggerMode.Switch = on;
				else icCamera.DeviceTrigger = on;
				deviceTriggerEnable = on;
			}
			finally
			{
				if (wasLive) icCamera.LiveStart();
			}
		}

		public void DeviceTriggerEnable()
		{
			try
			{
				if (icCamera != null)
				{
					icCamera.Invoke((MethodInvoker)(() =>
					{
						SetTriggerSwitch(true);
					}));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public void DeviceTriggerDisable()
		{
			try
			{
				if (icCamera != null)
				{
					icCamera.Invoke((MethodInvoker)(() =>
					{
						SetTriggerSwitch(false);
					}));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		/// <summary>
		/// Kamerayı aynı ayarlarla yeniden açar (USB kablosu çıkıp takıldığında eski bağlantı ölür ve
		/// her ayar/tetik "A set operation on a VCDProperty object failed" verir). UI thread'inde çalışır.
		/// </summary>
		/// <param name="quiet">Kamera bulunamazsa Run Info'ya yazma (çağıran kendi mesajını verir).</param>
		public bool Reconnect(bool quiet = false)
		{
			if (camInfo == null || camInfo.directShowCam)
			{
				return false;
			}
			if (Interlocked.Exchange(ref reconnectBusy, 1) == 1)
			{
				return false;
			}
			try
			{
				// Açılışta bulunamayan kamerada deviceTriggerEnable hiç true olmadı: istenen tetik modu initDeviceTrigger'da
				bool trig = deviceTriggerEnable || initDeviceTrigger || icCamera == null;
				Func<bool> work = () =>
				{
					ICImagingControl old = icCamera;
					if (old != null)
					{
						try { old.ImageAvailable -= OnImageAvailable; } catch { }
						try { if (old.LiveVideoRunning) old.LiveStop(); } catch { }
						try { old.Dispose(); } catch { }
					}
					isCameraOnline = false;
					deviceTriggerEnable = false;
					return Init(initCropping, trig, initFlipVertical, initFormat, silent: true, quiet: quiet);
				};
				Control ui = (Application.OpenForms.Count > 0) ? Application.OpenForms[0] : null;
				bool ok = (ui != null && ui.InvokeRequired) ? (bool)ui.Invoke(work) : work();
				if (ok)
				{
					UpdateErrorInfo.ShowOnRunInfo(camInfo.name + " yeniden bağlandı.", clearBeforeText: !quiet, isFault: false);
				}
				return ok;
			}
			catch (Exception ex)
			{
				lastInitError = ex.Message;
				if (!quiet)
				{
					UpdateErrorInfo.ShowOnRunInfo(camInfo.name + " yeniden bağlanamadı: " + ex.Message, clearBeforeText: true, isFault: true);
				}
				return false;
			}
			finally
			{
				Interlocked.Exchange(ref reconnectBusy, 0);
			}
		}

		/// <summary>
		/// Kamera işini yapar; bağlantı kopmuşsa ya da iş hata verirse kamerayı yeniden açıp bir kez daha dener.
		/// </summary>
		private bool WithReconnect(Func<bool> action)
		{
			if (deviceLost || (icCamera != null && !icCamera.DeviceValid))
			{
				if (!Reconnect())
				{
					return false;
				}
			}
			try
			{
				return action();
			}
			catch (Exception)
			{
				if (!Reconnect())
				{
					throw;
				}
				return action();
			}
		}

		private void Set_Partial_scan_Auto_center_Switch(ICImagingControl IC, bool OnOff)
		{
			if (IC.DeviceValid)
			{
				VCDSwitchProperty vCDSwitchProperty = (VCDSwitchProperty)IC.VCDPropertyItems.FindInterface(VCDIDs.VCDID_PartialScanOffset, VCDIDs.VCDElement_PartialScanAutoCenter, VCDIDs.VCDInterface_Switch);
				if (vCDSwitchProperty != null)
				{
					vCDSwitchProperty.Switch = OnOff;
				}
			}
		}

		private void SetPartial_scanX_OffsetValue(ICImagingControl ic, int Value)
		{
			if (ic.DeviceValid)
			{
				VCDRangeProperty vCDRangeProperty = (VCDRangeProperty)ic.VCDPropertyItems.FindInterface(VCDIDs.VCDID_PartialScanOffset, VCDIDs.VCDElement_PartialScanOffsetX, VCDIDs.VCDInterface_Range);
				if (vCDRangeProperty != null)
				{
					vCDRangeProperty.Value = Value;
				}
			}
		}

		private void SetPartial_scanY_OffsetValue(ICImagingControl ic, int Value)
		{
			if (ic.DeviceValid)
			{
				VCDRangeProperty vCDRangeProperty = (VCDRangeProperty)ic.VCDPropertyItems.FindInterface(VCDIDs.VCDID_PartialScanOffset, VCDIDs.VCDElement_PartialScanOffsetY, VCDIDs.VCDInterface_Range);
				if (vCDRangeProperty != null)
				{
					vCDRangeProperty.Value = Value;
				}
			}
		}

		public void StopCamera()
		{
			if (icCamera == null || !isCameraOnline)
			{
				return;
			}
			if (icCamera.InvokeRequired)
			{
				icCamera.Invoke((MethodInvoker)(() =>
				{
					icCamera.LiveStop();
				}));
			}
			else
			{
				icCamera.LiveStop();
			}
			isCameraOnline = false;
			image = null;
		}

		public void KillCamera()
		{
			if (icCamera != null)
			{
				if (isCameraOnline)
				{
					if (icCamera.InvokeRequired)
					{
						icCamera.Invoke((MethodInvoker)(() =>
						{
							icCamera.LiveStop();
						}));
					}
					else
					{
						icCamera.LiveStop();
					}
					isCameraOnline = false;
					image = null;
				}
				icCamera = null;
				isCameraOnline = false;
				image = null;
			}
			else
			{
				icCamera = null;
				isCameraOnline = false;
				image = null;
			}
		}

		/// <returns>HDR görüntü alındıysa true.</returns>
		public bool GetHdrImage(double hdrFC = 0.0)
		{
			if (hdrFC == 0.0)
			{
				hdrFC = Config.conf.hdrFusionCoverage;
			}
			if (!deviceTriggerEnable)
			{
				UpdateErrorInfo.ShowOnRunInfo("HDR Image sadece Device Trigger Modunda alınabilir !", clearBeforeText: true, isFault: true);
				return false;
			}
			// Aynı anda ikinci HDR çekimi başlarsa kareler birbirine karışıyor: sürerken yeni Trig yok sayılır
			if (Interlocked.Exchange(ref hdrBusy, 1) == 1)
			{
				UpdateErrorInfo.ShowOnRunInfo("HDR çekimi sürüyor, bitmesini bekleyin.", clearBeforeText: true, isFault: false);
				return false;
			}
			try
			{
				System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
				hdrCaptureMs = 0;
				if (WithReconnect(() => GetHdrImageCore(hdrFC)))
				{
					long total = sw.ElapsedMilliseconds;
					UpdateErrorInfo.ShowOnRunInfo(string.Format("HDR: {0} poz, toplam {1} ms (çekim {2} ms + birleştirme {3} ms)",
						Config.conf.hdrImageSize, total, hdrCaptureMs, total - hdrCaptureMs), clearBeforeText: true, isFault: false);
					return true;
				}
				return false;
			}
			finally
			{
				Interlocked.Exchange(ref hdrBusy, 0);
			}
		}

		/// <summary>
		/// Yeni bir görüntü al ve gelmesini bekle (Desen Eşleme vb. için).
		/// Live açıksa son canlı kare kullanılır; değilse Ayarlar'daki HDR açıksa HDR, kapalıysa tek tetik.
		/// </summary>
		public bool CaptureImage()
		{
			if (!isCameraOnline)
			{
				return false;
			}
			if (camInfo.directShowCam)
			{
				TriggerDirectShow();
				return imageGrabbed.WaitOne(5000);
			}
			if (!deviceTriggerEnable)
			{
				return image != null;
			}
			if (Config.conf.hdrImageEnable)
			{
				return GetHdrImage();
			}
			return WithReconnect(() => GrabTriggeredFrame(1000 + (int)(Math.Max(0.0, camInfo.exposureTime) * 1000.0)));
		}

		private int hdrBusy;

		private long hdrCaptureMs;

		/// <summary>Tetikle ve bu tetiğe ait yeni karenin gelmesini bekle (eski/geç kareler sayılmaz).</summary>
		private bool GrabTriggeredFrame(int timeoutMs)
		{
			int before = totalFrames;
			imageGrabbed.Reset();
			SoftwareTrigger.Push();
			System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();
			while (Volatile.Read(ref totalFrames) == before)
			{
				int left = timeoutMs - (int)sw.ElapsedMilliseconds;
				if (left <= 0 || !imageGrabbed.WaitOne(left))
				{
					UpdateErrorInfo.ShowOnRunInfo("Image Grabbed Timeout !", clearBeforeText: true, isFault: true);
					return false;
				}
				imageGrabbed.Reset();
			}
			return true;
		}

		private bool GetHdrImageCore(double hdrFC)
		{
			System.Diagnostics.Stopwatch hdrSw = System.Diagnostics.Stopwatch.StartNew();
			Image<Gray, byte>[] array = new Image<Gray, byte>[Config.conf.hdrImageSize];
			{
				int n = Config.conf.hdrImageSize;
				double[] exposures = new double[n];
				double lo = Config.conf.hdrLowExposure;
				double hi = Config.conf.hdrHighExposure;
				for (int i = 0; i < n; i++)
				{
					double t = (double)i / Math.Max(1, n - 1);
					// Pozlamalar geometrik (her adım aynı oranda): HDR için ışık aralığını eşit böler.
					// Alt sınır 0 ise eski doğrusal dağılım kullanılır.
					exposures[i] = (lo > 0.0 && hi > lo) ? lo * Math.Pow(hi / lo, t) : lo + (hi - lo) * t;
				}
				int timeout = 1000 + (int)(Math.Max(Config.conf.hdrHighExposure, camInfo.exposureTime) * 1000.0);
				// DMM 37UX'te yeni pozlama bir sonraki tetikten sonraki kareye uygulanıyor (1 kare gecikme).
				// Bu yüzden pozlama hep bir kare önden yazılır; ilk kare (eski pozlama) atılır.
				SetCameraExposure(exposures[0]);
				if (!GrabTriggeredFrame(timeout))
				{
					return false;
				}
				for (int i = 0; i < n; i++)
				{
					SetCameraExposure((i + 1 < n) ? exposures[i + 1] : camInfo.exposureTime);
					if (!GrabTriggeredFrame(timeout))
					{
						return false;
					}
					array[i] = image.Clone();
				}
				hdrCaptureMs = hdrSw.ElapsedMilliseconds;
			}
			if (StartMeasurement.MilSystem == MIL.M_NULL)
			{
				// MIL kurulu/baslatilmamis: HDR birlestirme OpenCV (Mertens exposure fusion) ile
				hdrImage = FuseHdrOpenCv(array);
				image = hdrImage.Clone();
				return true;
			}
			MIL_ID[] array2 = new MIL_ID[Config.conf.hdrImageSize];
			MIL_ID BufIdPtr = MIL.M_NULL;
			for (int j = 0; j < Config.conf.hdrImageSize; j++)
			{
				array2[j] = utils.ConvertToMILBuffer(array[j].Bitmap, StartMeasurement.MilSystem);
			}
			MIL_ID ContextIdPtr = MIL.M_NULL;
			MIL_ID ResultIdPtr = MIL.M_NULL;
			MIL.MregAlloc(StartMeasurement.MilSystem, 5L, 268435456L, ref ContextIdPtr);
			MIL.MregAllocResult(StartMeasurement.MilSystem, 5L, ref ResultIdPtr);
			MIL.MregControl(ContextIdPtr, 268435456, 2807L, hdrFC);
			MIL.MregCalculate(ContextIdPtr, array2, ResultIdPtr, array2.Length, 513L);
			MIL.MbufAlloc2d(StartMeasurement.MilSystem, array[0].Width, array[0].Height, 8, 20L, ref BufIdPtr);
			MIL.MregDraw(268435456, ResultIdPtr, BufIdPtr, 15L, 268435456, 268435456L);
			hdrImage = new Image<Gray, byte>(CreateBitmapFromMILBuffer(BufIdPtr));
			image = hdrImage.Clone();
			MIL.MbufFree(BufIdPtr);
			MIL.MregFree(ContextIdPtr);
			MIL.MregFree(ResultIdPtr);
			for (int k = 0; k < array2.Length; k++)
			{
				MIL.MbufFree(array2[k]);
			}
			return true;
		}

		private static Image<Gray, byte> FuseHdrOpenCv(Image<Gray, byte>[] frames)
		{
			System.Collections.Generic.List<OpenCvSharp.Mat> mats = new System.Collections.Generic.List<OpenCvSharp.Mat>();
			try
			{
				foreach (Image<Gray, byte> f in frames)
				{
					MIplImage ipl = f.MIplImage;
					using (OpenCvSharp.Mat wrap = OpenCvSharp.Mat.FromPixelData(f.Height, f.Width, OpenCvSharp.MatType.CV_8UC1, ipl.ImageData, ipl.WidthStep))
					{
						mats.Add(wrap.Clone());
					}
				}
				int w = frames[0].Width;
				int h = frames[0].Height;
				using (OpenCvSharp.MergeMertens merge = OpenCvSharp.MergeMertens.Create())
				using (OpenCvSharp.Mat fused = new OpenCvSharp.Mat())
				using (OpenCvSharp.Mat fused8 = new OpenCvSharp.Mat())
				{
					merge.Process(mats, fused);
					fused.ConvertTo(fused8, OpenCvSharp.MatType.CV_8UC1, 255.0);
					Image<Gray, byte> result = new Image<Gray, byte>(w, h);
					MIplImage dst = result.MIplImage;
					byte[] row = new byte[w];
					for (int y = 0; y < h; y++)
					{
						System.Runtime.InteropServices.Marshal.Copy(fused8.Ptr(y), row, 0, w);
						System.Runtime.InteropServices.Marshal.Copy(row, 0, dst.ImageData + y * dst.WidthStep, w);
					}
					return result;
				}
			}
			finally
			{
				foreach (OpenCvSharp.Mat m in mats)
				{
					m.Dispose();
				}
			}
		}

		public void ShowHdrImage()
		{
			image = hdrImage.Clone();
		}

		private void OnImageAvailable(object sender, ICImagingControl.ImageAvailableEventArgs e)
		{
			bytesPerLine = e.ImageBuffer.FrameType.BytesPerLine;
			if (camInfo.warpImage)
			{
				using (Image<Gray, byte> image = new Image<Gray, byte>(e.ImageBuffer.FrameType.Width, e.ImageBuffer.FrameType.Height, e.ImageBuffer.FrameType.BytesPerLine, e.ImageBuffer.GetIntPtr()))
				{
					if (this.image == null)
					{
						this.image = new Image<Gray, byte>(WarpImage(image.Clone()).Bitmap);
					}
					else
					{
						this.image = WarpImage(image.Clone());
					}
				}
			}
			else
			{
				using (Image<Gray, byte> image2 = new Image<Gray, byte>(e.ImageBuffer.FrameType.Width, e.ImageBuffer.FrameType.Height, e.ImageBuffer.FrameType.BytesPerLine, e.ImageBuffer.GetIntPtr()))
				{
					if (this.image == null)
					{
						this.image = new Image<Gray, byte>(image2.Clone().Bitmap);
					}
					this.image = image2.Clone();
				}
			}
			if (camInfo.profilerEnable && this.image != null)
			{
				StartMeasurement.startMeasurement.ExecuteLaserProfiler(this.image.Bitmap);
			}
			frameCounter++;
			Interlocked.Increment(ref totalFrames);
			imageGrabbed.Set();
		}

		/// <summary>Kameradan gelen toplam kare (FPS sayacı gibi sıfırlanmaz); HDR tetik-kare eşleştirmesi için.</summary>
		private int totalFrames;

		private Image<Gray, byte> WarpImage(Image<Gray, byte> img)
		{
			if (StartMeasurement.MilSystem == 0)
			{
				return img;
			}
			if (tsai_calibration == 0 && uniformCalibration == 0)
			{
				return img;
			}
			MIL_ID m_NULL = MIL.M_NULL;
			MIL_ID BufIdPtr = MIL.M_NULL;
			MIL_ID BufIdPtr2 = MIL.M_NULL;
			m_NULL = ConvertToMILBuffer(img.Bitmap);
			MIL.MbufAlloc2d(StartMeasurement.MilSystem, img.Width, img.Height, 8, 20L, ref BufIdPtr);
			MIL.MbufAlloc2d(StartMeasurement.MilSystem, img.Width, img.Height, 8, 20L, ref BufIdPtr2);
			if (tsai_calibration != 0)
			{
				MIL.McalTransformImage(m_NULL, BufIdPtr, tsai_calibration, 268435456L, 268435456L, 17L);
				MIL.McalAssociate(tsai_calibration, BufIdPtr, 268435456L);
			}
			else if (uniformCalibration != 0)
			{
				MIL.McalTransformImage(m_NULL, BufIdPtr, uniformCalibration, 268435456L, 268435456L, 17L);
				MIL.McalAssociate(uniformCalibration, BufIdPtr, 268435456L);
			}
			Image<Gray, byte> result;
			if (camInfo.stereoYShiftValue != 0.0)
			{
				MIL.MimTranslate(BufIdPtr, BufIdPtr2, 0.0, camInfo.stereoYShiftValue, 8L);
				result = new Image<Gray, byte>(CreateBitmapFromMILBuffer(BufIdPtr2));
			}
			else
			{
				result = new Image<Gray, byte>(CreateBitmapFromMILBuffer(BufIdPtr));
			}
			MIL.MbufFree(m_NULL);
			MIL.MbufFree(BufIdPtr);
			MIL.MbufFree(BufIdPtr2);
			return result;
		}

		private MIL_ID ConvertToMILBuffer(Bitmap Bmp)
		{
			MIL_ID BufIdPtr = MIL.M_NULL;
			_ = (MIL_INT)0;
			IntPtr scan = Bmp.LockBits(new Rectangle(0, 0, Bmp.Width, Bmp.Height), ImageLockMode.ReadWrite, PixelFormat.Format8bppIndexed).Scan0;
			MIL.MbufCreate2d(StartMeasurement.MilSystem, Bmp.Width, Bmp.Height, 8, 20L, 65536L, 268435456, (ulong)(long)scan, ref BufIdPtr);
			return BufIdPtr;
		}

		public unsafe static Bitmap CreateBitmapFromMILBuffer(MIL_ID buffer)
		{
			int UserVarPtr = 0;
			int UserVarPtr2 = 0;
			int UserVarPtr3 = 0;
			int UserVarPtr4 = 0;
			MIL_INT UserVarPtr5 = 0;
			MIL.MbufInquire(buffer, 1536L, ref UserVarPtr);
			MIL.MbufInquire(buffer, 1537L, ref UserVarPtr2);
			MIL.MbufInquire(buffer, 134217728L, ref UserVarPtr3);
			MIL.MbufInquire(buffer, 1005L, ref UserVarPtr4);
			MIL.MbufInquire(buffer, 1041L, ref UserVarPtr5);
			PixelFormat format = PixelFormat.Format8bppIndexed;
			if (UserVarPtr4 >= 3)
			{
				format = ((!(UserVarPtr5 == 135424)) ? PixelFormat.Format24bppRgb : PixelFormat.Format32bppRgb);
			}
			try
			{
				Bitmap bitmap = new Bitmap(UserVarPtr, UserVarPtr2, format);
				BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, UserVarPtr, UserVarPtr2), ImageLockMode.WriteOnly, format);
				byte* ptr = (byte*)((IntPtr)MIL.MbufInquire(buffer, 65536L, MIL.M_NULL)).ToPointer();
				byte* ptr2 = (byte*)bitmapData.Scan0.ToPointer();
				int num = 0;
				if (UserVarPtr4 == 1)
				{
					num = UserVarPtr * UserVarPtr4;
				}
				else
				{
					num = ((!(UserVarPtr5 == 135424)) ? (UserVarPtr * UserVarPtr4) : (UserVarPtr * (UserVarPtr4 + 1)));
				}
				int num2 = UserVarPtr3 - num;
				int num3 = bitmapData.Stride - num;
				for (int i = 0; i < UserVarPtr2; i++)
				{
					for (int j = 0; j < num; j++)
					{
						*(ptr2++) = *(ptr++);
					}
					ptr += num2;
					ptr2 += num3;
				}
				bitmap.UnlockBits(bitmapData);
				if (UserVarPtr4 == 1)
				{
					ColorPalette palette = bitmap.Palette;
					for (int k = 0; k < 256; k++)
					{
						palette.Entries[k] = Color.FromArgb(k, k, k);
					}
					bitmap.Palette = palette;
				}
				return bitmap;
			}
			catch (Exception)
			{
				return null;
			}
		}
	}
}
