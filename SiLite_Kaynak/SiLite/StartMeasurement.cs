using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using EposCmd.Net.DeviceCmdSet.Operation;
using MathNet.Spatial.Euclidean;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	public class StartMeasurement
	{
		private delegate void delMeasInProgress();

		public delegate void DisposeForms();

		public static StartMeasurement startMeasurement;

		public static bool isRawImage = true;

		public static bool isProcessStarted;

		public static bool isAdaptiveRoiSet;

		private MIL_ID milImage;

		public Bitmap bmpGraphic;

		public Bitmap bmpGraphic_laser;

		public float scale;

		public bool profilerHasStarted;

		public static MaxonMotorControl maxon;

		public static bool isNewReferenceAdding;

		public static ProfilePositionMode ppm;

		public static ProfileVelocityMode pvm;

		public static HomingMode hMode;

		public static Thread thRunOperation;

		public static SerialPort spModBus;

		public CallMeasure delCallMeasure;

		private Measure meas;

		private OCR ocr;

		private DisposeForms delegeDisposeFormResults;

		public static Thread thProfiler;

		public static CalibrationData calData;

		public static bool xScaleValue_old;

		public static bool yScaleValue_old;

		public static bool zScaleValue_old;

		public static bool laserAngleValue_old;

		public static bool zlScaleValue_old;

		public static bool zrScaleValue_old;

		public static bool dtvPosValue_old;

		public static bool dtvProbePosValue_old;

		public static bool cScaleValue_old;

		public static double xScaleValue;

		public static double yScaleValue;

		public static double zScaleValue;

		public static double laserAngleValue;

		public static double zlScaleValue;

		public static double zrScaleValue;

		public static double dtvPosValue;

		public static double dtvProbePosValue;

		public static double cScaleValue;

		public static Camera SelectedCamera;

		public static List<Camera> listCameras = new List<Camera>();

		public static Scanner3D SelectedScanner;

		public static PiCamera SelectedPiCam;

		public static PythonServer pythonServer;

		public static string modBusData;

		public static bool isLaserEnable = false;

		public static bool isbackLightEnable = false;

		public static bool isProjectorEnable = false;

		public static bool isRingLightEnable = false;

		public static MIL_ID MilApplication;

		public static MIL_ID MilSystem;

		public static MIL_ID ImageContext;

		private MIL_ID ImageResult;

		public static MIL_ID MilCameraLaserContext = MIL.M_NULL;

		private MIL_ID MilOcrContext = MIL.M_NULL;

		private MIL_ID MilOcrResult = MIL.M_NULL;

		public static Queue<Image<Gray, byte>> QueuedFrames = new Queue<Image<Gray, byte>>();

		public static int frameCounter;

		public bool isRoiSet;

		private object imageLocker = new object();

		private bool showCnnImage;

		public static bool isLaserFineAdjusted;

		public static bool systemIsShuttingDown = false;

		public static double sphereResultMax;

		public static double sphereResultMin;

		public static double sphereResult1Max;

		public static double sphereResult1Min;

		public static double sphereResult2Max;

		public static double sphereResult2Min;

		public static List<double> listSphereResults = new List<double>();

		public static List<double> listSphere1Results = new List<double>();

		public static List<double> listSphere2Results = new List<double>();

		public static int NokCounter;

		public List<FormResult> listFormResults = new List<FormResult>();

		private delMeasInProgress delege;

		public ConnectionWaitingForm waitConnectionForm;

		public static bool MasterVerification;

		public static bool verificationMode;

		public static string lastReferenceName;

		public static void ActivateVerification(string reason)
		{
			verificationMode = true;
			MasterVerification = false;
			if (startMeasurement != null)
			{
				startMeasurement.secondVerification = false;
			}
			Form1.form1?.SetVerificationIndicator(on_off: true);
			try
			{
				UpdateErrorInfo.ShowOnRunInfo(reason, clearBeforeText: true, isFault: true);
			}
			catch
			{
			}
		}

		public bool secondVerification;

		public static int panelProgVerticalOffset = 1;

		public static int panelMeasVerticalOffset = 1;

		public static bool interruptReset;

		private bool isTicketPrinted;

		private string ocr_okunan_text = "";

		private Image<Bgr, byte> detected_CNN;

		public static bool partNotFound = false;

		public static int adjustedMilpeakWidthNominal;

		public static int adjustedMilpeakWidthDelta;

		public static int adjustedMilMinContrast;

		public static List<PointF> laserPoints = new List<PointF>();

		public static ManualResetEvent isProfileExecuted = new ManualResetEvent(initialState: false);

		public static ManualResetEvent isBmpGraphicDrawn = new ManualResetEvent(initialState: false);

		public static bool isMeasurementStarted;

		private bool isInRoiClamping;

		private bool isInRoiRopeL;

		private bool isInRoiRopeR;

		private Stopwatch thCycleLeftRopeTime = new Stopwatch();

		private TimeSpan tsStartLeftRope;

		private TimeSpan tsStopLeftRope;

		private double ropeLPos;

		private double ropeRPos;

		private double clampingPos;

		public static object lockerBmpROIGraphic = new object();

		private Thread thCheckLaserClamping;

		private Thread thCheckLaserRopeL;

		private Thread thCheckLaserRopeR;

		private Thread thRunExecuteProfile;

		private bool RopeLisNotTolerance;

		private bool RopeRisNotTolerance;

		private bool RopeDiffisNotTolerance;

		public static int totalMeasuredReference;

		public static int totalGoReference;

		public static int totalNoGoReference;

		public List<double> listResultsMulti;

		public List<double> listResultsMultiR;

		public StartMeasurement()
		{
			startMeasurement = this;
			InitCameras();
			GraphicEngine.CreateAsSingleton();
			GraphicEngine.graphicEngine.InitDirectX(DahsBoardForm.dashBoardForm.pBoxCameraImage);
			bmpGraphic_laser = new Bitmap(DahsBoardForm.dashBoardForm.pBoxCameraImage.Width, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height);
			meas = new Measure();
			delegeDisposeFormResults = DisposeFormResults;
			delCallMeasure = RunAll;
			if (Config.conf.dlServerEnabled)
			{
				if (pythonServer == null)
				{
					pythonServer = new PythonServer();
				}
				Task.Run(() =>
				{
					pythonServer.StartPythonServer();
				});
			}
		}

		private void SpModBus_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			modBusData = spModBus.ReadLine();
		}

		public void InitCameras()
		{
			try
			{
				if (Devices.dev.listScanners != null)
				{
					for (int i = 0; i < Devices.dev.listScanners.Count; i++)
					{
						Devices.dev.listScanners[i].isDeviceOnline = Devices.dev.listScanners[i].IsReady();
						if (Devices.dev.listScanners[i].isDeviceOnline)
						{
							Devices.dev.listScanners[i].ProjectorOff();
						}
					}
				}
				GraphicModel.CreateAsSingleton();
				DahsBoardForm.dashBoardForm.tmrPBRefresher.Enabled = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		public Bitmap Crop(Bitmap image, Rectangle selection)
		{
			if (selection.Width < 10 || selection.Height < 10)
			{
				return image;
			}
			if (selection.X + selection.Width > image.Width)
			{
				selection.Width = image.Width - selection.X;
			}
			if (selection.Y + selection.Height > image.Height)
			{
				selection.Height = image.Height - selection.Y;
			}
			if (selection.Right > image.Width || selection.Top < 0 || selection.Bottom > image.Width)
			{
				MessageBox.Show("Görüntü Dışına Çıktınız, Lütfen Tekrar Seçim Yapın !");
				return image;
			}
			Bitmap result = image.Clone(selection, image.PixelFormat);
			image.Dispose();
			return result;
		}

		private void MilAllocate()
		{
			MilApplication = MIL.MappAlloc(MIL.M_NULL, 268435456L, MIL.M_NULL);
			MilSystem = MIL.MsysAlloc(268435456, "M_DEFAULT", 268435456, 268435456L, ref MilSystem);
			ImageContext = MIL.MimAlloc(MilSystem, 12L, 268435456L, MIL.M_NULL);
			ImageResult = MIL.MimAllocResult(MilSystem, 268435456, 35184372088832L, MIL.M_NULL);
			if (Config.conf.scanDirection == "VERTICAL")
			{
				MIL.MimControl(ImageContext, 1L, 1);
			}
			if (Config.conf.scanDirection == "HORIZONTAL")
			{
				MIL.MimControl(ImageContext, 1L, 2);
			}
			MIL.MimControl(ImageContext, 4L, Config.conf.peakLocatorEdgeSize);
		}

		public void MilFree()
		{
			if (!(MilApplication == 0) && !(MilSystem == 0))
			{
				systemIsShuttingDown = true;
				MIL.MbufFree(milImage);
				MIL.MsysFree(MilSystem);
				MIL.MappFree(MilApplication);
			}
		}

		private MIL_ID ConvertToMILBuffer(Bitmap Bmp, MIL_ID MilSystem)
		{
			MIL_ID BufIdPtr = MIL.M_NULL;
			_ = (MIL_INT)0;
			IntPtr scan = Bmp.LockBits(new Rectangle(0, 0, Bmp.Width, Bmp.Height), ImageLockMode.ReadWrite, PixelFormat.Format8bppIndexed).Scan0;
			MIL.MbufCreate2d(MilSystem, Bmp.Width, Bmp.Height, 8, 20L, 65536L, 268435456, (ulong)(long)scan, ref BufIdPtr);
			return BufIdPtr;
		}

		public void ExecuteLaserProfiler(Bitmap bmpImage)
		{
			if (bmpImage == null)
			{
				return;
			}
			isProfileExecuted.Reset();
			if (MilApplication == 0 || MilSystem == 0 || systemIsShuttingDown)
			{
				return;
			}
			milImage = ConvertToMILBuffer(bmpImage, MilSystem);
			if (ImageContext == 0 || milImage == 0)
			{
				return;
			}
			int UserArrayPtr = 0;
			if (adjustedMilpeakWidthNominal == 0 || adjustedMilpeakWidthDelta == 0 || adjustedMilMinContrast == 0)
			{
				MIL.MimLocatePeak1d(ImageContext, milImage, ImageResult, Config.conf.milPeakWidthNominal, Config.conf.milPeakWidthDelta, Config.conf.milMinContrast, 268435456L, 268435456.0);
			}
			else
			{
				MIL.MimLocatePeak1d(ImageContext, milImage, ImageResult, adjustedMilpeakWidthNominal, adjustedMilpeakWidthDelta, adjustedMilMinContrast, 268435456L, 268435456.0);
			}
			MIL.MimGetResultSingle(ImageResult, 1073741824L, 1073741824L, 549755814897L, ref UserArrayPtr);
			if (UserArrayPtr != 0)
			{
				double[] array = new double[UserArrayPtr];
				double[] array2 = new double[UserArrayPtr];
				MIL.MimGetResultSingle(ImageResult, 1073741824L, 1073741824L, 343605772288L, array);
				MIL.MimGetResultSingle(ImageResult, 1073741824L, 1073741824L, 343614160896L, array2);
				laserPoints.Clear();
				for (int i = 0; i < UserArrayPtr; i++)
				{
					laserPoints.Add(new PointF((float)array[i], (float)array2[i]));
				}
				if (Config.conf.eliminateFilters)
				{
					laserPoints = EliminatesOutliers(laserPoints);
				}
			}
			MIL.MbufFree(milImage);
			isProfileExecuted.Set();
			UpdateLaserPointsDrawing(laserPoints);
		}

		private void UpdateLaserPointsDrawing(List<PointF> realPoints)
		{
			isBmpGraphicDrawn.Reset();
			if (!isNewReferenceAdding)
			{
				bmpGraphic_laser = new Bitmap(DahsBoardForm.dashBoardForm.pBoxCameraImage.Width, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height);
				scale = (float)DahsBoardForm.dashBoardForm.pBoxCameraImage.Width / 3072f;
				DrawPoints(scale, bmpGraphic_laser, realPoints, Color.DodgerBlue);
			}
			else
			{
				bmpGraphic_laser = new Bitmap(NewReferenceForm.newReferenceForm.pBoxProfile.Width, NewReferenceForm.newReferenceForm.pBoxProfile.Height);
				scale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / 3072f;
				DrawPoints(scale, bmpGraphic_laser, realPoints, Color.DodgerBlue);
			}
			isBmpGraphicDrawn.Set();
		}

		public List<PointF> EliminatesOutliers(List<PointF> points)
		{
			List<PointF> list = new List<PointF>();
			try
			{
				for (int i = 5; i < points.Count - 5; i++)
				{
					double num = Math.Sqrt(Math.Pow(points[i + 1].X - points[i].X, 2.0) + Math.Pow(points[i + 1].Y - points[i].Y, 2.0));
					double num2 = Math.Sqrt(Math.Pow(points[i].X - points[i - 1].X, 2.0) + Math.Pow(points[i].Y - points[i - 1].Y, 2.0));
					double num3 = Math.Sqrt(Math.Pow(points[i + 2].X - points[i].X, 2.0) + Math.Pow(points[i + 2].Y - points[i].Y, 2.0));
					double num4 = Math.Sqrt(Math.Pow(points[i].X - points[i - 2].X, 2.0) + Math.Pow(points[i].Y - points[i - 2].Y, 2.0));
					double num5 = Math.Sqrt(Math.Pow(points[i + 3].X - points[i].X, 2.0) + Math.Pow(points[i + 3].Y - points[i].Y, 2.0));
					double num6 = Math.Sqrt(Math.Pow(points[i].X - points[i - 3].X, 2.0) + Math.Pow(points[i].Y - points[i - 3].Y, 2.0));
					if (num < (double)Config.conf.noiseFilterLimit && num2 < (double)Config.conf.noiseFilterLimit && num3 < (double)(Config.conf.noiseFilterLimit * 2) && num4 < (double)(Config.conf.noiseFilterLimit * 2) && num5 < (double)(Config.conf.noiseFilterLimit * 3) && num6 < (double)(Config.conf.noiseFilterLimit * 3) && points[i].X != 0f && points[i].Y != 0f)
					{
						list.Add(points[i]);
					}
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
			return list;
		}

		public static MemoryStream SerializeToStream(object o)
		{
			MemoryStream memoryStream = new MemoryStream();
			((IFormatter)new BinaryFormatter()).Serialize((Stream)memoryStream, o);
			return memoryStream;
		}

		private List<ROI> CLoneListRoi(List<ROI> listROI)
		{
			List<ROI> list = new List<ROI>();
			foreach (ROI item in listROI)
			{
				list.Add(new ROI(item.getStartPoint, item.getEndPoint, item.degree, item.getRectHeight, item.scale));
			}
			return list;
		}

		public static object DeserializeFromStream(MemoryStream stream)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			stream.Seek(0L, SeekOrigin.Begin);
			return ((IFormatter)binaryFormatter).Deserialize((Stream)stream);
		}

		private void MeasurementIsProcessing()
		{
			if (waitConnectionForm == null)
			{
				waitConnectionForm = new ConnectionWaitingForm();
				waitConnectionForm.TopLevel = false;
				Form1.form1.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.Controls.Add(waitConnectionForm);
				}));
				waitConnectionForm.BringToFront();
			}
			waitConnectionForm.Invoke((MethodInvoker)(() =>
			{
				waitConnectionForm.Location = new Point(Form1.form1.Width / 2 - waitConnectionForm.Width / 2, Form1.form1.Height / 2 - waitConnectionForm.Height / 2);
				waitConnectionForm.Show();
			}));
		}

		private static string GetFeatureTypeDisplayName(FeatureType type)
		{
			switch (type)
			{
			case FeatureType.position:
				return "Pozisyon";
			case FeatureType.model_finder:
				return "Model Arama";
			case FeatureType.cmd:
				return "Komut (CMD)";
			case FeatureType.pnts_segment:
				return "Nokta Segmenti";
			case FeatureType.Measurement:
				return "Ölçüm";
			case FeatureType.Wait:
				return "Bekleme";
			case FeatureType.plane3d:
				return "3D Düzlem";
			case FeatureType.circle:
				return "Çember";
			case FeatureType.segment:
				return "Segment";
			case FeatureType.pattern_matcher:
				return "Pattern Eşleştirme";
			case FeatureType.data_matrix:
				return "DataMatrix / QR";
			case FeatureType.anomaly_detector:
				return "Anomali Tespiti";
			case FeatureType.laser_profiler:
				return "Lazer Profiler";
			case FeatureType.stereo_triangulation:
				return "Stereo Triangülasyon";
			case FeatureType.data_export:
				return "Veri Dışa Aktarma";
			case FeatureType.data_ocr:
				return "OCR";
			case FeatureType.scan_3d:
				return "3D Tarama";
			case FeatureType.save_image:
				return "Görsel Kaydetme";
			case FeatureType.blob_finder:
				return "Blob Arama";
			case FeatureType.printOut:
				return "Yazdırma";
			case FeatureType.triggerAll:
				return "Toplu Tetikleme";
			default:
				return type.ToString();
			}
		}

		private void ResetAllSignals()
		{
			if (Communication.plc == null || !Communication.plc.IsConnected)
			{
				return;
			}
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcum_ok);
			ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcum_nok);
			ProfinetObject profinetObject3 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.part_not_found);
			ProfinetObject profinetObject4 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcumler_tamamlandi);
			Form1.isPLCDataSending = true;
			Communication.isProfinetReadyToSend();
			try
			{
				if (profinetObject != null)
				{
					Communication.plc.Write(profinetObject.address, false);
				}
				if (profinetObject2 != null)
				{
					Communication.plc.Write(profinetObject2.address, false);
				}
				if (profinetObject3 != null)
				{
					Communication.plc.Write(profinetObject3.address, false);
				}
				if (profinetObject4 != null)
				{
					Communication.plc.Write(profinetObject4.address, false);
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
			Form1.isPLCDataSending = false;
		}

		private static DialogResult ShowDialogOnUiThread(Form dialog)
		{
			if (dialog == null)
			{
				return DialogResult.Cancel;
			}
			if (DahsBoardForm.dashBoardForm != null && DahsBoardForm.dashBoardForm.InvokeRequired)
			{
				DialogResult result = DialogResult.None;
				DahsBoardForm.dashBoardForm.Invoke((MethodInvoker)(() =>
				{
					result = dialog.ShowDialog(DahsBoardForm.dashBoardForm);
				}));
				return result;
			}
			return dialog.ShowDialog(DahsBoardForm.dashBoardForm);
		}

		public void RunAll(bool isVerification = false)
		{
			isProcessStarted = true;
			DahsBoardForm.dashBoardForm.ResetResultBar();
			ResetAllSignals();
			for (int i = 0; i < listFormResults.Count; i++)
			{
				if (listFormResults[i].distance != null && listFormResults[i].distance.tolerance != null)
				{
					listFormResults[i].distance.tolerance.result = Tolerance.enumResults.GO;
				}
			}
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.dogrulama);
			isVerification = verificationMode;
			if (isVerification)
			{
				UpdateErrorInfo.ShowOnRunInfo(secondVerification ? "DOĞRULAMA: OK PARÇA ÖLÇÜLÜYOR..." : "DOĞRULAMA: HATALI (NOK) PARÇA ÖLÇÜLÜYOR...", clearBeforeText: true, isFault: true);
				MasterVerification = true;
				Config.conf.exitWhenNOK = false;
				Config.conf.whenMeasFinishedShowImage = false;
				Config.SaveConfigurations();
			}
			else if (profinetObject != null)
			{
				MasterVerification = false;
				Config.conf.exitWhenNOK = true;
				Config.conf.whenMeasFinishedShowImage = true;
				Config.SaveConfigurations();
			}
			else
			{
				MasterVerification = false;
			}
			ConnectionWaitingForm.isFinished = false;
			if (DahsBoardForm.resultScreen == EnumShowResults.tolerances)
			{
				if (delege == null)
				{
					delege = MeasurementIsProcessing;
					delege();
				}
				else
				{
					waitConnectionForm.Show();
					waitConnectionForm.Animate();
				}
			}
			Stopwatch stopwatch = new Stopwatch();
			Control.CheckForIllegalCrossThreadCalls = false;
			FormResult.listPassOrFails.Clear();
			interruptReset = false;
			Reference reff = DahsBoardForm.reff;
			CLoneListRoi(reff.ListRois);
			TimeSpan tsStart = stopwatch.Elapsed;
			stopwatch.Start();
			try
			{
				UpdateAllFeatures(listFormResults, reff);
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message + "  Ölçüm Sonuçlarını Güncelleme Hatası !", clearBeforeText: false, isFault: false);
				isProcessStarted = false;
			}
			finally
			{
				Form1.isPLCDataSending = false;
			}
			stopwatch.Stop();
			TimeSpan tsStop = stopwatch.Elapsed;
			DahsBoardForm.dashBoardForm.lblImageProcessingTime.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblImageProcessingTime.Text = Math.Round(tsStop.TotalSeconds - tsStart.TotalSeconds, 2).ToString();
			}));
			ChangePassOrFailNotify(isVerification);
			if (Config.conf.saveResultsToXML && !MasterVerification)
			{
				try
				{
					SaveResults.WriteToXML(string.IsNullOrWhiteSpace(Config.conf.saveImagePath) ? "MeasResults.xml" : Path.Combine(Config.conf.saveImagePath, "MeasResults.xml"), listFormResults, totalMeasuredReference, DahsBoardForm.isAllMeasurementPass);
				}
				catch (Exception ex2)
				{
					UpdateErrorInfo.ShowOnRunInfo("Ölçüm sonucu XML yazma hatası: " + ex2.Message, clearBeforeText: true, isFault: true);
				}
			}
			try
			{
				ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcumler_tamamlandi);
				if (Communication.plc != null && profinetObject2 != null)
				{
					Form1.isPLCDataSending = true;
					Communication.isProfinetReadyToSend();
					Communication.plc.Write(profinetObject2.address, true);
					Form1.isPLCDataSending = false;
				}
				if (DahsBoardForm.isAllMeasurementPass && !MasterVerification)
				{
					ProfinetObject profinetObject3 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcum_ok);
					ProfinetObject profinetObject4 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcum_nok);
					ProfinetObject profinetObject5 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.dogrulama);
					if (Communication.plc != null && profinetObject3 != null && profinetObject4 != null)
					{
						Form1.isPLCDataSending = true;
						Communication.isProfinetReadyToSend();
						Communication.plc.Write(profinetObject3.address, true);
						Communication.plc.Write(profinetObject4.address, false);
					}
					if ((Communication.plc != null && profinetObject5 != null) & isVerification)
					{
						Communication.plc.Write(profinetObject5.address, true);
					}
					Form1.isPLCDataSending = false;
					NokCounter = 0;
				}
				else if (MasterVerification)
				{
					MasterVerification = false;
					bool partPassed = FormResult.listPassOrFails.Count > 0 && FormResult.listPassOrFails.All((bool x) => x);
					if (!secondVerification)
					{
						if (!partPassed)
						{
							secondVerification = true;
							UpdateErrorInfo.ShowOnRunInfo("DOĞRULAMA: HATALI PARÇA YAKALANDI. OK PARÇAYI YERLEŞTİRİN.", clearBeforeText: true, isFault: false);
							using (FormInformation formInformation3 = new FormInformation())
							{
								formInformation3.TopMost = true;
								formInformation3.lblInfo.Text = "HATALI PARÇA YAKALANDI. OK DOĞRULAMA PARÇASINI YERLEŞTİRİN !!!";
								ShowDialogOnUiThread(formInformation3);
							}
						}
						else
						{
							UpdateErrorInfo.ShowOnRunInfo("DOĞRULAMA BAŞARISIZ: HATALI PARÇA OK ÖLÇÜLDÜ. HATALI PARÇAYI TEKRAR ÖLÇÜN.", clearBeforeText: true, isFault: true);
							using (FormInformation formInformation2 = new FormInformation())
							{
								formInformation2.TopMost = true;
								formInformation2.lblInfo.ForeColor = Color.Red;
								formInformation2.lblInfo.Text = "DOĞRULAMA BAŞARISIZ !!! HATALI PARÇA OK ÖLÇÜLDÜ.";
								ShowDialogOnUiThread(formInformation2);
							}
						}
					}
					else if (partPassed)
					{
						secondVerification = false;
						verificationMode = false;
						Form1.form1?.SetVerificationIndicator(on_off: false);
						ProfinetObject profinetObject6 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.dogrulama_yapildi);
						if (Communication.plc != null && profinetObject6 != null)
						{
							Form1.isPLCDataSending = true;
							Communication.isProfinetReadyToSend();
							Communication.plc.Write(profinetObject6.address, true);
							Form1.isPLCDataSending = false;
						}
						Config.conf.exitWhenNOK = true;
						Config.conf.whenMeasFinishedShowImage = true;
						Config.SaveConfigurations();
						UpdateErrorInfo.ShowOnRunInfo("DOĞRULAMA BAŞARILI. NORMAL ÖLÇÜME GEÇİLDİ.", clearBeforeText: true, isFault: false);
						using (FormInformation formInformation = new FormInformation())
						{
							formInformation.TopMost = true;
							formInformation.lblInfo.ForeColor = Color.LimeGreen;
							formInformation.lblInfo.Text = "DOĞRULAMA BAŞARILI!!!";
							ShowDialogOnUiThread(formInformation);
						}
					}
					else
					{
						UpdateErrorInfo.ShowOnRunInfo("DOĞRULAMA BAŞARISIZ: OK PARÇA NOK ÖLÇÜLDÜ. OK PARÇAYI TEKRAR ÖLÇÜN.", clearBeforeText: true, isFault: true);
						using (FormInformation formInformation4 = new FormInformation())
						{
							formInformation4.TopMost = true;
							formInformation4.lblInfo.ForeColor = Color.Red;
							formInformation4.lblInfo.Text = "DOĞRULAMA BAŞARISIZ !!! OK PARÇA NOK ÖLÇÜLDÜ.";
							ShowDialogOnUiThread(formInformation4);
						}
					}
				}
				else
				{
					ProfinetObject profinetObject7 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcum_ok);
					ProfinetObject profinetObject8 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.olcum_nok);
					ProfinetObject profinetObject9 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.dogrulama);
					if (Communication.plc != null && profinetObject7 != null && profinetObject8 != null)
					{
						Form1.isPLCDataSending = true;
						Communication.isProfinetReadyToSend();
						Communication.plc.Write(profinetObject7.address, false);
						Communication.plc.Write(profinetObject8.address, true);
						Form1.isPLCDataSending = false;
					}
					Bitmap bitmap;
					using (Image<Gray, byte> image = SelectedPiCam?.getImage ?? SelectedCamera?.getImage)
					{
						if (image != null)
						{
							bitmap = new Bitmap(image.Bitmap);
						}
						else
						{
							bitmap = new Bitmap(DahsBoardForm.dashBoardForm.pBoxCameraImage.Width, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height);
							DahsBoardForm.dashBoardForm.pBoxCameraImage.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
						}
					}
					if (Config.conf.whenMeasFinishedShowImage && bitmap != null && listFormResults != null)
					{
						try
						{
							using (FormBigScreen dialog = new FormBigScreen(bitmap, listFormResults))
							{
								ShowDialogOnUiThread(dialog);
							}
						}
						catch (Exception ex3)
						{
							UpdateErrorInfo.ShowOnRunInfo(ex3.ToString(), clearBeforeText: false, isFault: false);
						}
					}
					if (NokCounter >= Config.conf.nokCounter)
					{
						if (Communication.plc != null && profinetObject9 != null)
						{
							Form1.isPLCDataSending = true;
							Communication.isProfinetReadyToSend();
							Communication.plc.Write(profinetObject9.address, true);
							Form1.isPLCDataSending = false;
						}
						using (FormInformation formInformation4 = new FormInformation())
						{
							formInformation4.TopMost = true;
							ShowDialogOnUiThread(formInformation4);
						}
					}
					Form1.isPLCDataSending = false;
					NokCounter++;
					UpdateErrorInfo.ShowOnRunInfo("NOK KISMINDAN ÇIKTI", clearBeforeText: false, isFault: false);
				}
			}
			catch (Exception ex4)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex4.Message, clearBeforeText: false, isFault: false);
				isProcessStarted = false;
				Form1.isPLCDataSending = false;
			}
			interruptReset = false;
			UpdateCounters();
			ConnectionWaitingForm.isFinished = true;
			HideProgressOverlay();
			isProcessStarted = false;
			UpdateErrorInfo.ShowOnRunInfo("Program Tamamlandı.", clearBeforeText: true, isFault: false);
		}

		private void HideProgressOverlay()
		{
			ConnectionWaitingForm form = waitConnectionForm;
			if (form == null || form.IsDisposed || !form.IsHandleCreated)
			{
				return;
			}
			try
			{
				form.BeginInvoke((MethodInvoker)(() =>
				{
					form.Hide();
				}));
			}
			catch (Exception)
			{
			}
		}

		private void DisposeFormResults()
		{
			DisposeTrackedFormResults();
		}

		public void DisposeTrackedFormResults()
		{
			for (int i = 0; i < listFormResults.Count; i++)
			{
				FormResult form = listFormResults[i];
				if (form == null)
				{
					continue;
				}
				if (form.InvokeRequired)
				{
					form.Invoke((MethodInvoker)(() =>
					{
						if (!form.IsDisposed)
						{
							form.Dispose();
						}
					}));
				}
				else if (!form.IsDisposed)
				{
					form.Dispose();
				}
				listFormResults[i] = null;
			}
			listFormResults.Clear();
		}

		public void UpdateCounters()
		{
			DahsBoardForm.dashBoardForm.lblTotalGo.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblTotalGo.Text = totalMeasuredReference.ToString();
			}));
			DahsBoardForm.dashBoardForm.lblGo.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblGo.Text = totalGoReference.ToString();
			}));
			DahsBoardForm.dashBoardForm.lblNoGo.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblNoGo.Text = totalNoGoReference.ToString();
			}));
		}

		public void CreateFormFeatures(List<Feature> features)
		{
			DisposeTrackedFormResults();
			foreach (Feature feature in features)
			{
				FormResult formResult = new FormResult();
				if (feature.Type == FeatureType.model_finder)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = true;
					formResult.lblResult.Text = feature.modelFinder[0].result.ToString();
					formResult.modelFinder = feature.modelFinder;
				}
				if (feature.Type == FeatureType.blob_finder)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = true;
					formResult.lblResult.Text = feature.blobFinder.result.ToString();
					formResult.blobFinder = feature.blobFinder;
				}
				if (feature.Type == FeatureType.scan_3d)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = true;
					formResult.lblResult.Text = feature.scan3D.result.ToString();
					formResult.scan3D = feature.scan3D;
				}
				if (feature.Type == FeatureType.data_matrix)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.lblResult.Text = feature.dataMatrix.result.ToString();
					formResult.dataMatrix = feature.dataMatrix;
				}
				if (feature.Type == FeatureType.printOut)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.lblResult.Text = feature.printOut.result.ToString();
					formResult.printOut = feature.printOut;
				}
				if (feature.Type == FeatureType.triggerAll)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.lblResult.Text = feature.triggerAll.result.ToString();
					formResult.triggerAll = feature.triggerAll;
				}
				if (feature.Type == FeatureType.data_ocr)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.lblResult.Text = feature.dataOCR.result.ToString();
					formResult.dataOCR = feature.dataOCR;
				}
				if (feature.Type == FeatureType.data_export)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.dataExport = feature.dataExport;
				}
				if (feature.Type == FeatureType.save_image)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.saveImage = feature.saveImage;
				}
				if (feature.Type == FeatureType.laser_profiler)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					if (feature.laserProfiler.pntsRegression.points != null)
					{
						formResult.lblResult.Text = feature.laserProfiler.pntsRegression.points.Length.ToString();
					}
					formResult.laserProfiler = feature.laserProfiler;
				}
				if (feature.Type == FeatureType.stereo_triangulation)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.lblResult.Text = feature.stereoTriangulation.result.ToString();
					formResult.stereoTriangulation = feature.stereoTriangulation;
				}
				if (feature.Type == FeatureType.anomaly_detector)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.lblResult.Text = feature.anomalyDetector.result.ToString();
					formResult.anomalyDetector = feature.anomalyDetector;
				}
				if (feature.Type == FeatureType.pattern_matcher)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = true;
					formResult.lblResult.Text = feature.patternMatcher.result.ToString();
					formResult.patternMatcher = feature.patternMatcher;
				}
				if (feature.Type == FeatureType.plane3d)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.plane3d = feature.plane3d;
				}
				if (feature.Type == FeatureType.position)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = true;
					formResult.lblNominal.Text = feature.position.xPosition.ToString();
					formResult.lblResult.Text = feature.position.zPosition.ToString();
					formResult.position = feature.position;
				}
				if (feature.Type == FeatureType.cmd)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = false;
					formResult.lblNominal.Visible = false;
					formResult.cmd = feature.cmd;
				}
				if (feature.Type == FeatureType.pnts_segment)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = false;
					formResult.lblNominal.Visible = true;
					formResult.pntsToRegression = feature.pntsToRegression;
				}
				if (feature.Type == FeatureType.circle)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = false;
					formResult.lblNominal.Visible = false;
					formResult.lblFeatureName.Text = feature.Name;
					formResult.circle = feature.circle;
				}
				if (feature.Type == FeatureType.segment)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = false;
					formResult.lblNominal.Visible = false;
					formResult.lblFeatureName.Text = feature.Name;
					formResult.segment = feature.segment;
				}
				if (feature.Type == FeatureType.Measurement)
				{
					formResult.colorProgressBar.Visible = true;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = true;
					formResult.lblFeatureName.Text = feature.Name;
					if (feature.distance != null)
					{
						formResult.distance = feature.distance;
						formResult.lblNominal.Text = feature.distance.tolerance.nominal.ToString();
					}
				}
				if (feature.Type == FeatureType.Wait)
				{
					formResult.colorProgressBar.Visible = false;
					formResult.lblResult.Visible = true;
					formResult.lblNominal.Visible = false;
					formResult.lblFeatureName.Text = feature.Name;
					formResult.waitValue = feature.waitValue;
					if (formResult.waitValue != null)
					{
						formResult.lblResult.Text = formResult.waitValue.waitInMs.ToString();
					}
				}
				formResult.Name = feature.Name;
				formResult.Type = feature.Type;
				formResult.lblFeatureName.Text = feature.Name;
				if (feature.distance != null)
				{
					formResult.distance = feature.distance;
				}
				listFormResults.Add(formResult);
				if (formResult.distance != null)
				{
					AddPanelToMeasurements(formResult);
				}
				else
				{
					AddPanelToForms(formResult);
				}
			}
			if (Form1.form1 != null)
			{
				Form1.form1.UpdateObjectCount();
			}
		}

		public void ChangePassOrFailNotify(bool isVerification = false)
		{
			foreach (bool listPassOrFail in FormResult.listPassOrFails)
			{
				if (!listPassOrFail)
				{
					DahsBoardForm.isAllMeasurementPass = false;
					DahsBoardForm.dashBoardForm.UpdateResultBar();
					if (!isVerification)
					{
						totalNoGoReference++;
					}
					break;
				}
				DahsBoardForm.dashBoardForm.UpdateResultBar();
			}
			if (DahsBoardForm.isAllMeasurementPass && !isVerification)
			{
				totalGoReference++;
			}
			if (!isVerification)
			{
				totalMeasuredReference++;
			}
			DahsBoardForm.dashBoardForm.lblTotalGo.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblTotalGo.Text = totalMeasuredReference.ToString();
			}));
			DahsBoardForm.dashBoardForm.lblGo.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblGo.Text = totalGoReference.ToString();
			}));
			DahsBoardForm.dashBoardForm.lblNoGo.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblNoGo.Text = totalNoGoReference.ToString();
			}));
		}

		public void AddPanelToForms(FormResult step)
		{
			try
			{
				step.TopLevel = false;
				if (DahsBoardForm.dashBoardForm.pnlResults.InvokeRequired)
				{
					DahsBoardForm.dashBoardForm.pnlResults.Invoke((MethodInvoker)(() =>
					{
						DahsBoardForm.dashBoardForm.pnlResults.Controls.Add(step);
					}));
				}
				else
				{
					DahsBoardForm.dashBoardForm.pnlResults.Controls.Add(step);
				}
				if (step.InvokeRequired)
				{
					step.Invoke((MethodInvoker)(() =>
					{
						step.Location = new Point(0, panelProgVerticalOffset);
					}));
					step.Invoke((MethodInvoker)(() =>
					{
						step.Show();
					}));
				}
				else
				{
					step.Location = new Point(0, panelProgVerticalOffset);
					step.Show();
				}
				panelProgVerticalOffset += 46;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		public void AddPanelToMeasurements(FormResult step)
		{
			try
			{
				step.TopLevel = false;
				if (DahsBoardForm.dashBoardForm.pnlMeasurements.InvokeRequired)
				{
					DahsBoardForm.dashBoardForm.pnlMeasurements.Invoke((MethodInvoker)(() =>
					{
						DahsBoardForm.dashBoardForm.pnlMeasurements.Controls.Add(step);
					}));
				}
				else
				{
					DahsBoardForm.dashBoardForm.pnlMeasurements.Controls.Add(step);
				}
				if (step.InvokeRequired)
				{
					step.Invoke((MethodInvoker)(() =>
					{
						step.Location = new Point(0, panelMeasVerticalOffset);
					}));
					step.Invoke((MethodInvoker)(() =>
					{
						step.Show();
					}));
				}
				else
				{
					step.Location = new Point(0, panelMeasVerticalOffset);
					step.Show();
				}
				panelMeasVerticalOffset += 46;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		private double ModelSearch(List<ModelFinder> mfList)
		{
			return 0.0;
		}

		private double PatternSearch(PatternMatcher pm, out double bestScore)
		{
			bestScore = 0.0;
			if (pm == null)
			{
				return 0.0;
			}
			if (pm != null)
			{
				pm.result = 0.0;
				pm.searchedScore = 0.0;
				pm.searchedPatternLocation = default;
				pm.searchedPatternAngle = 0.0;
			}
			if (pm.piCam == null)
			{
				return PatternSearchUsb(pm);
			}
			int num = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Ip == pm.piCam.Ip);
			if (num != -1)
			{
				PiCamera piCamera = Devices.dev.listPiCameras[num];
				pm.piCam = piCamera;
				SelectedPiCam = piCamera;
				if (pm.getNewImage)
				{
					if (!string.IsNullOrEmpty(pm.illuminationType))
					{
						bool flag = false;
						if (pm.illuminationType == "NEO_PIXEL")
						{
							switch (pm.lightColour)
							{
							case "White":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime) == null;
								break;
							case "Red":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 255, 0, 0) == null;
								break;
							case "Green":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 0, 255, 0) == null;
								break;
							case "Blue":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 0, 0) == null;
								break;
							}
						}
						else if (pm.illuminationType == "PLC_LED")
						{
							Form1.isPLCDataSending = true;
							Communication.isProfinetReadyToSend();
							ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
							if (Communication.plc != null && profinetObject != null)
							{
								Communication.plc.Write(profinetObject.address, true);
								isRingLightEnable = true;
							}
							Form1.isPLCDataSending = false;
							Thread.Sleep(250);
							flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 0, 0, 0) == null;
						}
						if (flag)
						{
							UpdateErrorInfo.ShowOnRunInfo("[PatternMatch:" + pm.name + "] Kamera görüntü alamadı, ölçüm atlandı.", clearBeforeText: true, isFault: true);
							return bestScore;
						}
					}
					Image<Gray, byte> getImage = piCamera.getImage;
					if (getImage != null)
					{
						bestScore = pm.RunPatternMatching(getImage);
					}
					else
					{
						UpdateErrorInfo.ShowOnRunInfo("Captured İmage is NULL !!!", clearBeforeText: false, isFault: false);
					}
				}
				else
				{
					Image<Gray, byte> getImage2 = piCamera.getImage;
					if (getImage2 != null)
					{
						bestScore = pm.RunPatternMatching(getImage2);
					}
					else
					{
						UpdateErrorInfo.ShowOnRunInfo("Cache İmage is NULL !!!", clearBeforeText: false, isFault: false);
					}
				}
			}
			return bestScore;
		}

		/// <summary>USB (TIS) kamerayı adıyla bulur; ad boşsa ya da bulunamazsa null.</summary>
		public static Camera FindUsbCamera(string name)
		{
			if (string.IsNullOrEmpty(name) || listCameras == null)
			{
				return null;
			}
			return listCameras.FirstOrDefault((Camera x) => x.camInfo != null && x.camInfo.name == name);
		}

		/// <summary>Desen Eşleme, USB kamera ile: adımın kamerası (yoksa seçili kamera), istenirse yeni görüntü.</summary>
		private double PatternSearchUsb(PatternMatcher pm)
		{
			Camera cam = string.IsNullOrEmpty(pm.usbCamName) ? SelectedCamera : FindUsbCamera(pm.usbCamName);
			if (cam == null || !cam.isCameraOnline)
			{
				UpdateErrorInfo.ShowOnRunInfo("[PatternMatch:" + pm.name + "] Kamera bağlı değil" + (string.IsNullOrEmpty(pm.usbCamName) ? "" : " (" + pm.usbCamName + ")") + ", adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			SelectedCamera = cam;
			if (pm.getNewImage && !cam.CaptureImage())
			{
				UpdateErrorInfo.ShowOnRunInfo("[PatternMatch:" + pm.name + "] Kamera görüntü alamadı, adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			Image<Gray, byte> image = cam.getImage;
			if (image == null)
			{
				UpdateErrorInfo.ShowOnRunInfo("[PatternMatch:" + pm.name + "] Görüntü yok (önce Trig ya da Get New Image).", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			using (image)
			{
				return pm.RunPatternMatching(image);
			}
		}

		private double DataMatrixSearch(DataMatrix dm)
		{
			double result = 0.0;
			int num = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Ip == dm.piCam.Ip);
			if (num != -1)
			{
				PiCamera piCamera = Devices.dev.listPiCameras[num];
				dm.piCam = piCamera;
				SelectedPiCam = piCamera;
				if (dm.getNewImage)
				{
					if (dm.hdrEnable)
					{
						SelectedPiCam.SetCapture((uint)SelectedPiCam.exposureTime, hdrEnable: true, SelectedPiCam.HdrBrightness, SelectedPiCam.HdrContrast);
					}
					if (!string.IsNullOrEmpty(dm.illuminationType))
					{
						bool flag = false;
						if (dm.illuminationType == "NEO_PIXEL")
						{
							switch (dm.lightColour)
							{
							case "White":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime) == null;
								break;
							case "Red":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 255, 0, 0) == null;
								break;
							case "Green":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 0, 255, 0) == null;
								break;
							case "Blue":
								flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 0, 0) == null;
								break;
							}
						}
						else if (dm.illuminationType == "PLC_LED")
						{
							Form1.isPLCDataSending = true;
							Communication.isProfinetReadyToSend();
							ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
							if (Communication.plc != null && profinetObject != null)
							{
								Communication.plc.Write(profinetObject.address, true);
								isRingLightEnable = true;
							}
							Form1.isPLCDataSending = false;
							Thread.Sleep(250);
							flag = SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)SelectedPiCam.exposureTime, jpeg: true, 90, 0, 0, 0) == null;
						}
						if (flag)
						{
							UpdateErrorInfo.ShowOnRunInfo("[DataMatrix:" + dm.name + "] Kamera görüntü alamadı, ölçüm atlandı.", clearBeforeText: true, isFault: true);
							if (dm.hdrEnable)
							{
								SelectedPiCam.SetCapture((uint)SelectedPiCam.exposureTime, hdrEnable: false);
							}
							return 0.0;
						}
						string code_str = "";
						result = dm.ReadDataMatrix(SelectedPiCam.getImage, out code_str);
					}
					else
					{
						string code_str2 = "";
						result = dm.ReadDataMatrix(SelectedPiCam.getImage, out code_str2);
					}
					if (dm.hdrEnable)
					{
						SelectedPiCam.SetCapture((uint)SelectedPiCam.exposureTime, hdrEnable: false);
					}
				}
			}
			return result;
		}

		private double Scan3DProcess(Scan3D scan3d)
		{
			double result = 0.0;
			if (scan3d.scanner == null)
			{
				return 0.0;
			}
			if (scan3d.scanner != null)
			{
				SelectedScanner = scan3d.scanner;
				SelectedScanner.DecodeOnPc = false;
				SelectedScanner.DebugSaveRawFrames = true;
				SelectedScanner.DebugFetchPatternFramesAfterScan = true;
				SelectedScanner.RawFramesDebugDirectory = "debug_raw_frames";
				SelectedScanner.Move22To26After41Enabled = true;
				if (SelectedScanner.StartScan() && SelectedScanner.PlaneAutoEnabled)
				{
					if (SelectedScanner.LastPlaneDzMm.HasValue)
					{
						UpdateErrorInfo.ShowOnRunInfo("Auto dZ = " + SelectedScanner.LastPlaneDzMm.Value.ToString("F3") + " mm", clearBeforeText: false, isFault: false);
					}
					else if (!string.IsNullOrWhiteSpace(SelectedScanner.LastPlaneDzError))
					{
						UpdateErrorInfo.ShowOnRunInfo("Auto dZ failed: " + SelectedScanner.LastPlaneDzError, clearBeforeText: false, isFault: false);
					}
				}
				SelectedScanner.GetDepthMapImage();
				if (DahsBoardForm.dashBoardForm != null)
				{
					DahsBoardForm.refreshDashBoardImage = true;
				}
			}
			return result;
		}

		/// <summary>OCR (PaddleOCR, ONNX): adımın kamerası (yoksa seçili kamera), ROI, beklenen metinle karşılaştırma.</summary>
		private double DataOCRSearch(TesseractOcr ocr)
		{
			string tag = "[OCR:" + ocr.name + "] ";
			ocr.result = 0.0;
			ocr.lastMatch = false;
			if (ocr.roi == null)
			{
				UpdateErrorInfo.ShowOnRunInfo(tag + "ROI seçilmemiş, adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			Camera cam = ((ocr.whichCamera != null) ? FindUsbCamera(ocr.whichCamera.name) : null) ?? SelectedCamera;
			if (cam == null || !cam.isCameraOnline)
			{
				UpdateErrorInfo.ShowOnRunInfo(tag + "Kamera bağlı değil, adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			SelectedCamera = cam;
			Image<Gray, byte> image = cam.getImage;
			if (image == null)
			{
				if (!cam.CaptureImage())
				{
					UpdateErrorInfo.ShowOnRunInfo(tag + "Kamera görüntü alamadı, adım atlandı.", clearBeforeText: false, isFault: true);
					return 0.0;
				}
				image = cam.getImage;
			}
			if (image == null)
			{
				UpdateErrorInfo.ShowOnRunInfo(tag + "Görüntü yok, adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			using (image)
			{
				try
				{
					Stopwatch sw = Stopwatch.StartNew();
					double percent = ocr.FindOCRText(image, out string data);
					bool pass = ocr.lastMatch && percent >= (double)ocr.acceptenceLevel;
					string expected = string.IsNullOrWhiteSpace(ocr.expectedText) ? "" : ("  beklenen \"" + ocr.expectedText + "\"");
					UpdateErrorInfo.ShowOnRunInfo(tag + "\"" + data + "\"  güven %" + (ocr.lastConfidence * 100f).ToString("F1") + expected + $"  ({sw.ElapsedMilliseconds} ms)" + (pass ? "" : (ocr.lastMatch ? "  DÜŞÜK GÜVEN" : "  UYMUYOR")), clearBeforeText: false, !pass);
					DahsBoardForm.refreshDashBoardImage = true;
					return percent;
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(tag + "Hata: " + ex.Message, clearBeforeText: false, isFault: true);
					return 0.0;
				}
			}
		}

		private double ExportGettingImage(SaveImage sm)
		{
			return 0.0;
		}

		private int DataExportSend(DataExport de)
		{
			return 0;
		}

		/// <summary>Yapay zekâ anomali tespiti (PatchCore, ONNX): adımın kamerası (yoksa seçili kamera), ROI, öğretilmiş iyi parça bankası.</summary>
		private double AnomalyChecker(AnomalyDetector ad)
		{
			string tag = "[Anomali:" + ad.name + "] ";
			ad.result = 0.0;
			if (!ad.IsTrained)
			{
				UpdateErrorInfo.ShowOnRunInfo(tag + "Model öğretilmemiş (Yeni Referans > adım özellikleri > İyi Parça Ekle + Öğret), adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			Camera cam = ((ad.whichCamera != null) ? FindUsbCamera(ad.whichCamera.name) : null) ?? SelectedCamera;
			if (cam == null || !cam.isCameraOnline)
			{
				UpdateErrorInfo.ShowOnRunInfo(tag + "Kamera bağlı değil, adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			SelectedCamera = cam;
			Image<Gray, byte> image = ad.getNewImage ? null : cam.getImage;
			if (image == null)
			{
				if (!cam.CaptureImage())
				{
					UpdateErrorInfo.ShowOnRunInfo(tag + "Kamera görüntü alamadı, adım atlandı.", clearBeforeText: false, isFault: true);
					return 0.0;
				}
				image = cam.getImage;
			}
			if (image == null)
			{
				UpdateErrorInfo.ShowOnRunInfo(tag + "Görüntü yok, adım atlandı.", clearBeforeText: false, isFault: true);
				return 0.0;
			}
			using (image)
			{
				try
				{
					Stopwatch sw = Stopwatch.StartNew();
					double percent = ad.Check(image);
					bool anomaly = percent < (double)ad.acceptenceLevel;
					UpdateErrorInfo.ShowOnRunInfo(tag + $"Benzerlik %{percent:F1} (skor {ad.lastRawScore:F3} / eşik {ad.model.threshold:F3}, {sw.ElapsedMilliseconds} ms)" + (anomaly ? "  ANOMALİ" : ""), clearBeforeText: false, anomaly);
					DahsBoardForm.refreshDashBoardImage = true;
					return percent;
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(tag + "Hata: " + ex.Message, clearBeforeText: false, isFault: true);
					return 0.0;
				}
			}
		}

		public void GoPos(Position pos)
		{
			if (Communication.socket_sender != null && Communication.socket_sender.Connected)
			{
				// interruptReset burada sıfırlanmaz: Durdur ölçüm ortasında silinmesin (bulgu 4-4); sıfırlama ölçüm başında/sonunda
				Communication.isPositionDone = false;
				if (!pos.yPosEnable)
				{
					Communication.SendPosCommand(pos);
				}
				else
				{
					Communication.SendYAxisCommand(pos.yPosition);
				}
				UpdateErrorInfo.ShowOnRunInfo("Pozisyonlama Yapılıyor, Bekleyin !", clearBeforeText: true, isFault: true);
				while (!Communication.isPositionDone && !interruptReset)
				{
					Thread.Sleep(5);
				}
				UpdateErrorInfo.ShowOnRunInfo("Pozisyonlama Tamamlandı !", clearBeforeText: true, isFault: true);
				Thread.Sleep(250);
			}
		}

		public void GoYAxis(double val)
		{
			if (Communication.socket_sender != null && Communication.socket_sender.Connected)
			{
				// interruptReset burada sıfırlanmaz: Durdur ölçüm ortasında silinmesin (bulgu 4-4); sıfırlama ölçüm başında/sonunda
				Communication.isPositionDone = false;
				Communication.SendYAxisCommand(val);
				UpdateErrorInfo.ShowOnRunInfo("Y Ekseni Pozisyonlama Yapıyor, Bekleyin !", clearBeforeText: true, isFault: true);
				while (!Communication.isPositionDone && !interruptReset)
				{
					Thread.Sleep(2);
				}
				UpdateErrorInfo.ShowOnRunInfo("Y Eksen Pozisyonlama Tamamlandı !", clearBeforeText: true, isFault: true);
				Thread.Sleep(250);
			}
		}

		public void GoYAxis(CenterFind pos)
		{
			if (Communication.socket_sender != null && Communication.socket_sender.Connected)
			{
				// interruptReset burada sıfırlanmaz: Durdur ölçüm ortasında silinmesin (bulgu 4-4); sıfırlama ölçüm başında/sonunda
				Communication.isPositionDone = false;
				Communication.SendYAxisCommand(pos);
				UpdateErrorInfo.ShowOnRunInfo("Y Ekseni Pozisyonlama Yapıyor, Bekleyin !", clearBeforeText: true, isFault: true);
				while (!Communication.isPositionDone && !interruptReset)
				{
					Thread.Sleep(2);
				}
				UpdateErrorInfo.ShowOnRunInfo("Y Eksen Pozisyonlama Tamamlandı !", clearBeforeText: true, isFault: true);
				Thread.Sleep(250);
			}
		}

		private void UpdateAllFeatures(List<FormResult> features, Reference refer)
		{
			int count = features.Count;
			int num = 0;
			foreach (FormResult feature in features)
			{
				num++;
				if (feature.measurementROI == null && feature.distance == null && feature.position == null && feature.cmd == null && feature.modelFinder == null && feature.centerFind == null && feature.pntsToRegression == null && feature.circle == null && feature.waitValue == null && feature.segment == null && feature.plane3d == null && feature.patternMatcher == null && feature.dataMatrix == null && feature.anomalyDetector == null && feature.laserProfiler == null && feature.stereoTriangulation == null && feature.dataExport == null && feature.dataOCR == null && feature.saveImage == null && feature.scan3D == null && feature.printOut == null && feature.triggerAll == null)
				{
					continue;
				}
				feature.lblFeatureName.ForeColor = Color.LimeGreen;
				feature.drawSelected = true;
				feature.Invoke((MethodInvoker)(() =>
				{
					feature.Refresh();
				}));
				waitConnectionForm?.UpdateStepInfo($"[{num} / {count}]   {feature.Name}   —   {GetFeatureTypeDisplayName(feature.Type)}");
				switch (feature.Type)
				{
				case FeatureType.position:
					if (feature.position != null && !interruptReset)
					{
						GoPos(feature.position);
					}
					break;
				case FeatureType.model_finder:
					if (feature.modelFinder[0] != null && !interruptReset)
					{
						double num8 = 0.0;
						num8 = ModelSearch(feature.modelFinder);
						feature.lblResult.Text = num8.ToString();
						feature.lblNominal.Text = feature.modelFinder[0].numberOfModelFind.ToString();
						DahsBoardForm.refreshDashBoardImage = true;
					}
					break;
				case FeatureType.blob_finder:
					if (feature.blobFinder != null && interruptReset)
					{
					}
					break;
				case FeatureType.scan_3d:
					if (feature.scan3D != null && !interruptReset)
					{
						Scan3DProcess(feature.scan3D);
					}
					break;
				case FeatureType.stereo_triangulation:
					if (feature.stereoTriangulation != null && !interruptReset)
					{
						feature.stereoTriangulation.CreatePoint3D();
						if (feature.stereoTriangulation.points3D != null)
						{
							feature.lblResult.Text = feature.stereoTriangulation.points3D.Length.ToString();
						}
					}
					break;
				case FeatureType.data_matrix:
					if (feature.dataMatrix != null && !interruptReset)
					{
						double num3 = 0.0;
						num3 = DataMatrixSearch(feature.dataMatrix);
						feature.lblResult.Text = num3.ToString();
					}
					break;
				case FeatureType.printOut:
					if (feature.printOut != null && !interruptReset)
					{
						bool flag = feature.printOut.TryPrintFromTemplate(out var error);
						UpdateErrorInfo.ShowOnRunInfo(flag ? "Yazdırma Başarılı !" : ("Yazdırma Başarısız: " + error), !flag, isFault: true);
					}
					break;
				case FeatureType.triggerAll:
					if (feature.triggerAll != null && !interruptReset)
					{
						feature.triggerAll.TriggerAllAndWait();
					}
					break;
				case FeatureType.data_ocr:
					if (feature.dataOCR != null && !interruptReset)
					{
						double num7 = 0.0;
						num7 = DataOCRSearch(feature.dataOCR);
						feature.lblResult.Text = num7.ToString();
					}
					break;
				case FeatureType.save_image:
					if (feature.saveImage != null && !interruptReset)
					{
						double num5 = 0.0;
						num5 = ExportGettingImage(feature.saveImage);
						feature.lblResult.Text = num5.ToString();
					}
					break;
				case FeatureType.data_export:
					if (feature.dataExport != null && !interruptReset)
					{
						int num2 = 0;
						num2 = DataExportSend(feature.dataExport);
						feature.lblResult.Text = num2.ToString();
					}
					break;
				case FeatureType.anomaly_detector:
					if (feature.anomalyDetector != null && !interruptReset)
					{
						double num9 = 0.0;
						num9 = AnomalyChecker(feature.anomalyDetector);
						feature.lblResult.Text = num9.ToString();
					}
					break;
				case FeatureType.pattern_matcher:
					if (feature.patternMatcher != null && !interruptReset)
					{
						double bestScore = 0.0;
						bestScore = PatternSearch(feature.patternMatcher, out bestScore);
						feature.lblResult.Text = bestScore.ToString();
						feature.lblNominal.Text = feature.patternMatcher.index_number.ToString();
					}
					break;
				case FeatureType.plane3d:
					if (feature.plane3d != null && !interruptReset)
					{
						feature.plane3d.Update();
					}
					break;
				case FeatureType.circle:
					if (feature.circle != null && !interruptReset)
					{
						feature.circle.FindCircle();
					}
					break;
				case FeatureType.segment:
					if (feature.segment != null && !interruptReset)
					{
						feature.segment.FindSegment();
					}
					break;
				case FeatureType.cmd:
					if (feature.cmd != null && !interruptReset)
					{
						feature.cmd.RunCommand();
					}
					break;
				case FeatureType.laser_profiler:
					if (feature.laserProfiler == null || interruptReset)
					{
						break;
					}
					SetLaserFilters(feature.laserProfiler);
					if (!feature.laserProfiler.LaserON())
					{
						UpdateErrorInfo.ShowOnRunInfo("Seçili Kameraya Erişim Sağlanamadı. Lazer Poslama Başarısız @LaserOn !", clearBeforeText: false, isFault: false);
						break;
					}
					if (feature.laserProfiler.pntsRegression != null && !interruptReset)
					{
						isBmpGraphicDrawn.Reset();
						try
						{
							using (Graphics graphics2 = Graphics.FromImage(bmpGraphic))
							{
								Polygon polygon2 = feature.laserProfiler.pntsRegression.polygon;
								ROI roi2 = feature.laserProfiler.pntsRegression.roi;
								graphics2.TranslateTransform(DahsBoardForm.dashBoardForm.pBoxCameraImage.Width / 2, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height / 2);
								float num6 = 0.92735f;
								if (polygon2 != null)
								{
									GraphicEngine.graphicEngine.DrawPolygonGDI(graphics2, polygon2.Points, num6, 1f, 0f, 0f, DahsBoardForm.dashBoardForm.pBoxCameraImage.Width, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height);
								}
								else if (roi2 != null)
								{
									GraphicEngine.graphicEngine.DrawRectangleGDI(graphics2, roi2.getStartPoint, (float)roi2.getRectWidth, roi2.getRectHeight, scale, 1f, 0f, 0f, DahsBoardForm.dashBoardForm.pBoxCameraImage.Width, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height);
								}
								graphics2.ResetTransform();
							}
							isBmpGraphicDrawn.Set();
							partNotFound = false;
							int pntLength2 = FindGeometry(ref feature.laserProfiler.pntsRegression);
							if (feature.lblResult.InvokeRequired)
							{
								feature.lblResult.Invoke((MethodInvoker)(() =>
								{
									feature.lblResult.Text = pntLength2.ToString();
								}));
							}
							else
							{
								feature.lblResult.Text = pntLength2.ToString();
							}
						}
						catch (Exception ex2)
						{
							UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: true, isFault: true);
						}
					}
					if (!feature.laserProfiler.LaserOFF())
					{
						UpdateErrorInfo.ShowOnRunInfo("Seçili Kameraya Erişim Sağlanamadı. Lazer Poslama Başarısız @LaserOFF !", clearBeforeText: false, isFault: false);
					}
					break;
				case FeatureType.pnts_segment:
					if (feature.pntsToRegression == null || interruptReset)
					{
						break;
					}
					isBmpGraphicDrawn.Reset();
					try
					{
						using (Graphics graphics = Graphics.FromImage(bmpGraphic))
						{
							Polygon polygon = feature.pntsToRegression.polygon;
							ROI roi = feature.pntsToRegression.roi;
							graphics.TranslateTransform(DahsBoardForm.dashBoardForm.pBoxCameraImage.Width / 2, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height / 2);
							float num4 = 0.92735f;
							if (polygon != null)
							{
								GraphicEngine.graphicEngine.DrawPolygonGDI(graphics, polygon.Points, num4, 1f, 0f, 0f, DahsBoardForm.dashBoardForm.pBoxCameraImage.Width, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height);
							}
							else if (roi != null)
							{
								GraphicEngine.graphicEngine.DrawRectangleGDI(graphics, roi.getStartPoint, (float)roi.getRectWidth, roi.getRectHeight, scale, 1f, 0f, 0f, DahsBoardForm.dashBoardForm.pBoxCameraImage.Width, DahsBoardForm.dashBoardForm.pBoxCameraImage.Height);
							}
							graphics.ResetTransform();
						}
						isBmpGraphicDrawn.Set();
						partNotFound = false;
						int pntLength = FindGeometry(ref feature.pntsToRegression);
						if (feature.lblNominal.InvokeRequired)
						{
							feature.lblNominal.Invoke((MethodInvoker)(() =>
							{
								feature.lblNominal.Text = pntLength.ToString();
							}));
						}
						else
						{
							feature.lblNominal.Text = pntLength.ToString();
						}
					}
					catch (Exception ex)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
					}
					break;
				case FeatureType.Wait:
					if (feature.waitValue != null && !interruptReset)
					{
						feature.waitValue.WaitOperate(ref interruptReset);
					}
					break;
				case FeatureType.Measurement:
					if (feature.distance != null && !interruptReset)
					{
						MeasureAll(feature.distance, out var result);
						feature.lblResult.Text = result.ToString();
						feature.ShowToleranceBar(feature.distance, result);
						if (Config.conf.exitWhenNOK && feature.distance.tolerance.result == Tolerance.enumResults.NOGO)
						{
							interruptReset = true;
						}
					}
					break;
				}
				feature.lblFeatureName.ForeColor = Color.FromArgb(120, 120, 120);
				feature.drawSelected = false;
				feature.Invoke((MethodInvoker)(() =>
				{
					feature.Refresh();
				}));
				if (SelectedPiCam != null)
				{
					bmpGraphic = new Bitmap(SelectedPiCam.width, SelectedPiCam.height);
				}
				if (DahsBoardForm.resultScreen != EnumShowResults.progSteps || feature.distance != null || feature.Top <= DahsBoardForm.dashBoardForm.pnlResults.Height)
				{
					continue;
				}
				foreach (Control control in DahsBoardForm.dashBoardForm.pnlResults.Controls)
				{
					int top = control.Top - control.Height;
					control.Top = top;
				}
			}
		}

		private void SetLaserFilters(LaserProfiler laserProfiler)
		{
			if (laserProfiler.laserFilter != null)
			{
				adjustedMilpeakWidthNominal = laserProfiler.laserFilter.peakWidthNominal;
				adjustedMilpeakWidthDelta = laserProfiler.laserFilter.peakWidthDelta;
				adjustedMilMinContrast = laserProfiler.laserFilter.minContrast;
				isLaserFineAdjusted = true;
			}
			else
			{
				adjustedMilpeakWidthNominal = 20;
				adjustedMilpeakWidthDelta = 20;
				adjustedMilMinContrast = 20;
				isLaserFineAdjusted = false;
			}
		}

		public int FindGeometry(ref PointsToRegression pntsReg)
		{
			// interruptReset burada sıfırlanmaz: Durdur ölçüm ortasında silinmesin (bulgu 4-4); sıfırlama ölçüm başında/sonunda
			PointF[] array = null;
			if (pntsReg.polygon != null)
			{
				if (isProfileExecuted.WaitOne(50))
				{
					array = pntsReg.polygon.getInsidePoints(laserPoints.ToArray());
				}
			}
			else if (pntsReg.roi != null)
			{
				meas.ExecuteRoi(ref pntsReg.roi);
				array = pntsReg.roi.edgePoints;
			}
			if (array != null && array.Length != 0)
			{
				pntsReg.points = array;
				if (pntsReg.objGeometry != null)
				{
					pntsReg.CreateGeometry(pntsReg.objGeometry.GetType().Name);
				}
			}
			else
			{
				partNotFound = true;
				DahsBoardForm.isAllMeasurementPass = false;
			}
			return array?.Length ?? 0;
		}

		private void MeasureAll(Distance distance, out double result)
		{
			result = 0.0;
			if (partNotFound)
			{
				result = 0.0;
				return;
			}
			switch (distance.type)
			{
			case DistanceTypeEnum.Diameter:
			{
				GraphicModel.Circle circle = distance.circles[0];
				result = Math.Round(circle.radius * 2.0 * distance.pixeltoWorldMultiply, Config.conf.measRound);
				break;
			}
			case DistanceTypeEnum.Radius:
			{
				GraphicModel.Arc arc = distance.arcs[0];
				result = arc.radius;
				break;
			}
			case DistanceTypeEnum.Angle:
			{
				GraphicModel.Segment sgmnt3 = distance.segments[0];
				GraphicModel.Segment sgmnt4 = distance.segments[1];
				result = Math.Round(Math3D.SegmentToSegmentFullAngle(sgmnt3, sgmnt4) * distance.pixeltoWorldMultiply, Config.conf.measRound);
				break;
			}
			case DistanceTypeEnum.PointToPoint:
			{
				GraphicModel.Point point2 = distance.points[0];
				GraphicModel.Point point3 = distance.points[1];
				result = Math.Round(Math3D.PointToPointDistance(point2.getPoint, point3.getPoint) * distance.pixeltoWorldMultiply, Config.conf.measRound);
				break;
			}
			case DistanceTypeEnum.PlaneToPoint3D:
				_ = distance.planes[0];
				_ = distance.modFinders[0];
				break;
			case DistanceTypeEnum.Flatness:
				if (distance.planes != null && distance.stereoTriangs != null)
				{
					Plane3d plane3d = distance.planes[0];
					StereoTriangulation stereoTriangulation = distance.stereoTriangs[0];
					result = Math.Abs(Math.Round(Plane3d.CalculateFlatness(stereoTriangulation.points3D.ToList(), plane3d.fittedPlane) * distance.pixeltoWorldMultiply, Config.conf.measRound));
				}
				else if (distance.planes != null && distance.planes.Length == 2)
				{
					Plane3d plane3d2 = distance.planes[0];
					Plane3d plane3d3 = distance.planes[1];
					List<Point3D> list = new List<Point3D>();
					for (int num = 0; num < plane3d2.stereoTriangulations.Count; num++)
					{
						list.AddRange(plane3d2.stereoTriangulations[num].points3D);
					}
					result = Math.Abs(Math.Round(Plane3d.CalculateFlatness(list, plane3d3.fittedPlane) * distance.pixeltoWorldMultiply, Config.conf.measRound));
				}
				break;
			case DistanceTypeEnum.PosToleranceXY:
			{
				ModelFinder modelFinder2 = distance.modFinders[0];
				Point3D point3D = modelFinder2.GetPoint3D();
				PointF pnt = new PointF((float)(modelFinder2.refLocationX + distance.tolerance.deltaX), (float)(modelFinder2.refLocationY + distance.tolerance.deltaY));
				PointF pnt2 = new PointF((float)point3D.x, (float)point3D.y);
				result = Math.Round(Math3D.PointToPointDistance(pnt, pnt2) * distance.pixeltoWorldMultiply, Config.conf.measRound);
				break;
			}
			case DistanceTypeEnum.PosToleranceZ:
				if (distance.stereoTriangs != null)
				{
					StereoTriangulation stereoTriangulation2 = distance.stereoTriangs[0];
					result = Math.Round((stereoTriangulation2.points3D.ToList().Average((Point3D x) => x.z) + distance.pixeltoWorldAddition) * distance.pixeltoWorldMultiply, Config.conf.measRound);
				}
				else if (distance.points != null)
				{
					GraphicModel.Point point = distance.points[0];
					result = Math.Round((point.y + distance.pixeltoWorldAddition) * distance.pixeltoWorldMultiply, Config.conf.measRound);
				}
				break;
			case DistanceTypeEnum.distance3dZ:
				if (distance.stereoTriangs != null)
				{
					StereoTriangulation stereoTriangulation3 = distance.stereoTriangs[0];
					StereoTriangulation stereoTriangulation4 = distance.stereoTriangs[1];
					result = Math.Round(Math.Abs(stereoTriangulation3.points3D.Average((Point3D x) => x.z) - stereoTriangulation4.points3D.Average((Point3D x) => x.z)) * distance.pixeltoWorldMultiply + distance.pixeltoWorldAddition, Config.conf.measRound);
				}
				break;
			case DistanceTypeEnum.GO_NOGO:
				if (distance.patternMatchers != null)
				{
					PatternMatcher patternMatcher = distance.patternMatchers.OrderByDescending((PatternMatcher x) => x.result).FirstOrDefault();
					if (patternMatcher != null)
					{
						result = Math.Round(patternMatcher.result, Config.conf.measRound);
					}
				}
				else if (distance.anomalyDetectors != null)
				{
					AnomalyDetector anomalyDetector = distance.anomalyDetectors[0];
					result = Math.Round(anomalyDetector.result, Config.conf.measRound);
				}
				else if (distance.dataMatrixes != null)
				{
					DataMatrix dataMatrix = distance.dataMatrixes[0];
					result = Math.Round(dataMatrix.result, Config.conf.measRound);
					UpdateErrorInfo.ShowOnRunInfo(dataMatrix.CodeStr, clearBeforeText: true, isFault: true);
				}
				else if (distance.modFinders != null)
				{
					ModelFinder modelFinder = distance.modFinders[0];
					result = Math.Round(modelFinder.result, Config.conf.measRound);
				}
				else if (distance.tesseracts != null)
				{
					TesseractOcr tesseractOcr = distance.tesseracts[0];
					result = Math.Round(tesseractOcr.result, Config.conf.measRound);
					if (tesseractOcr.dataMatrix != null)
					{
						UpdateErrorInfo.ShowOnRunInfo(tesseractOcr.dataMatrix.CodeStr + " & " + tesseractOcr.text, clearBeforeText: true, isFault: true);
					}
					else
					{
						UpdateErrorInfo.ShowOnRunInfo(tesseractOcr.text, clearBeforeText: true, isFault: true);
					}
				}
				break;
			case DistanceTypeEnum.PlaneAverageZ:
				_ = distance.planes[0];
				break;
			case DistanceTypeEnum.hdrDistanceZ:
				_ = distance.modFinders[0];
				break;
			case DistanceTypeEnum.SegmentToSegment:
			{
				GraphicModel.Segment sgmnt = distance.segments[0];
				GraphicModel.Segment sgmnt2 = distance.segments[1];
				result = Math.Round(Math3D.SegmentToSegmentDistance(sgmnt, sgmnt2) * distance.pixeltoWorldMultiply, Config.conf.measRound);
				break;
			}
			case DistanceTypeEnum.PointToLine:
			case DistanceTypeEnum.PointToCircle:
			case DistanceTypeEnum.PointToRadius:
			case DistanceTypeEnum.SegToSegMax:
			case DistanceTypeEnum.SegToSegMin:
			case DistanceTypeEnum.ConSegToConSeg:
			case DistanceTypeEnum.ConSegmentToSegment:
			case DistanceTypeEnum.SegmentToCircle:
			case DistanceTypeEnum.SegmentToIntersectionPoint:
			case DistanceTypeEnum.CircleToCircleMin:
			case DistanceTypeEnum.CircleToCircleMax:
			case DistanceTypeEnum.CircleToCircle:
			case DistanceTypeEnum.ArcToArcMin:
			case DistanceTypeEnum.DiaSegToRefA:
			case DistanceTypeEnum.MinMaxDiff:
				break;
			}
		}

		private void DrawPoints(float scl, Bitmap graphic, List<double> edgePointsX, List<double> edgePointsY)
		{
			using (Graphics graphics = Graphics.FromImage(graphic))
			{
				for (int i = 0; i < edgePointsX.Count; i++)
				{
					if (edgePointsX[i] != 0.0)
					{
						graphics.FillEllipse(Brushes.Red, (int)(edgePointsX[i] * (double)scl) - 1, (int)(edgePointsY[i] * (double)scl) - 1, 2, 2);
					}
				}
			}
		}

		private void DrawPoints(float scl, Bitmap graphic, List<PointF> laPoints, Color clr)
		{
			isBmpGraphicDrawn.Reset();
			using (Graphics graphics = Graphics.FromImage(graphic))
			{
				using (Brush brush = new SolidBrush(clr))
				{
					for (int i = 0; i < laPoints.Count; i++)
					{
						if (laPoints[i].X != 0f && !float.IsInfinity(scale))
						{
							graphics.FillEllipse(brush, (int)(laPoints[i].X * scl) - 1, (int)(laPoints[i].Y * scl) - 1, 2, 2);
						}
					}
				}
			}
			isBmpGraphicDrawn.Set();
		}

		private void DrawPoints(float scl, Bitmap graphic, List<PointF> laPoints)
		{
			isBmpGraphicDrawn.Reset();
			using (Graphics graphics = Graphics.FromImage(graphic))
			{
				for (int i = 0; i < laPoints.Count; i++)
				{
					if (laPoints[i].X != 0f)
					{
						graphics.FillEllipse(Brushes.Red, (int)(laPoints[i].X * scl) - 1, (int)(laPoints[i].Y * scl) - 1, 2, 2);
					}
				}
			}
			isBmpGraphicDrawn.Set();
		}

		private void UpdatePointCount(int count, TextBox tb)
		{
			tb.Invoke((MethodInvoker)(() =>
			{
				tb.Text = count.ToString();
			}));
		}

		private void UpdateCycleTİme()
		{
			DahsBoardForm.dashBoardForm.lblImageProcessingTime.Invoke((MethodInvoker)(() =>
			{
				DahsBoardForm.dashBoardForm.lblImageProcessingTime.Text = Math.Round(tsStopLeftRope.TotalMilliseconds - tsStartLeftRope.TotalMilliseconds, 2).ToString();
			}));
		}

		public void Run()
		{
		}

		private double CalculateStdDev(List<double> rslts)
		{
			double num = rslts.Average();
			List<double> list = new List<double>();
			double num2 = 0.0;
			foreach (double rslt in rslts)
			{
				list.Add(num - rslt);
			}
			foreach (double item in list)
			{
				num2 += Math.Pow(item, 2.0);
			}
			return Math.Sqrt(num2 / (double)(rslts.Count - 1));
		}

		private PointF[] TranslateTransformPoints(PointF[] pnts, float dx, float dy)
		{
			PointF[] array = new PointF[pnts.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new PointF(pnts[i].X + dx, pnts[i].Y + dy);
			}
			return array;
		}

		public static PointF getCenterPointOfLine(Math3D.Line line)
		{
			Point2D point2D = Point2D.Centroid(new Point2D(line.Start.X, line.Start.Y), new Point2D(line.End.X, line.End.Y));
			return new PointF((float)point2D.X, (float)point2D.Y);
		}

		public PointF[] RotateAroundPoint(PointF[] pnts, PointF origin, double angle)
		{
			PointF[] array = new PointF[pnts.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i].X = (float)(Math.Cos(angle) * (double)(pnts[i].X - origin.X) - Math.Sin(angle) * (double)(pnts[i].Y - origin.Y) + (double)origin.X);
				array[i].Y = (float)(Math.Sin(angle) * (double)(pnts[i].X - origin.X) + Math.Cos(angle) * (double)(pnts[i].Y - origin.Y) + (double)origin.Y);
			}
			return array;
		}

		private void ShowResult(bool resL, bool resR, bool resDifference)
		{
			if (resL | resR | resDifference)
			{
				DahsBoardForm.dashBoardForm.SetResultBar("UYGUN DEĞİL", DahsBoardForm.ResultKind.NoGo);
				totalNoGoReference++;
				DahsBoardForm.dashBoardForm.lblNoGo.BeginInvoke((MethodInvoker)(() =>
				{
					DahsBoardForm.dashBoardForm.lblNoGo.Text = totalNoGoReference.ToString();
				}));
			}
			else
			{
				DahsBoardForm.dashBoardForm.SetResultBar("UYGUN", DahsBoardForm.ResultKind.Go);
				totalGoReference++;
				DahsBoardForm.dashBoardForm.lblGo.BeginInvoke((MethodInvoker)(() =>
				{
					DahsBoardForm.dashBoardForm.lblGo.Text = totalGoReference.ToString();
				}));
			}
		}
	}
}
