using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Matrox.MatroxImagingLibrary;
using SiLite.Properties;
using TIS.Imaging;

namespace SiLite
{
	public partial class CalibrationForm : Form
	{
		private enum CoordinateSystems
		{
			M_PIXEL_COORDINATE_SYSTEM = 33554432,
			M_CAMERA_COORDINATE_SYSTEM = 2,
			M_ABSOLUTE_COORDINATE_SYSTEM = 16777216,
			M_LASER_LINE_COORDINATE_SYSTEM = 50331648,
			M_RELATIVE_COORDINATE_SYSTEM = 0
		}

		private ICImagingControl iCam;

		private Image<Gray, byte> imgCamera;

		private float scale = 1f;

		private Bitmap bmpCameraImage;

		public MIL_ID MilCameraLaserContext = MIL.M_NULL;

		public MIL_ID MilUniformCameraCalibration = MIL.M_NULL;

		public MIL_ID MilTsaiCameraCalibration = MIL.M_NULL;

		private Bitmap bmpGraphics;

		private Bitmap bmpGraphics2;

		private MIL_ID ImageContext = MIL.M_NULL;

		private MIL_ID ImageResult = MIL.M_NULL;

		private MIL_ID milImage;

		public static List<PointF> laserPoints;

		private Bitmap bmpGraphic_laser;

		private double HINT_PIXEL_X;

		private double HINT_PIXEL_Y;

		public CameraInfo CalibratedCamInformation;

		private MIL_ID MilLaserLineResult = MIL.M_NULL;

		private List<LaserProfile> listLaserLines = new List<LaserProfile>();

		private Mat detectedCorners;

		private bool isCalibrating;

		private Size patternSize;

		private MCvTermCriteria criteria = new MCvTermCriteria(100, 1E-05);

		private double pixelWorldValue;

		private double pixelWorldValue2;

		private const int PT_RAD = 2;

		private const int PT_WID = 5;

		public bool laserToggle;

		public List<PointF> tempPoints = new List<PointF>();

		public bool imageROISelection;

		public Point pointImageROI;

		public int imageROIWidth;

		public int imageROIHeight;

		public int roiWidth;

		public int roiHeight;

		public Rectangle rectCrop;

		public Point roiStartPoint;

		private float roiScale = 1f;

		private Polygon baseLinePoly;

		private Polygon leftLinePoly;

		private Polygon rightLinePoly;

		public List<PointF> leftLinePoints = new List<PointF>();

		public List<PointF> rightLinePoints = new List<PointF>();

		public List<PointF> baseLinePoints = new List<PointF>();

		private Math3D.Line leftIntersectionLine;

		private Math3D.Line rightIntersectionLine;

		private Math3D.Line baseLine;

		private bool isRawImage = true;

		private bool is3DCalibrationFileEnabled;

		private ManualResetEvent isImageGrabbing = new ManualResetEvent(initialState: false);

		public static ManualResetEvent isLaserPointsExecuted = new ManualResetEvent(initialState: false);

		private ManualResetEvent isImageGrabbed = new ManualResetEvent(initialState: false);

		private ManualResetEvent isImageDrawn = new ManualResetEvent(initialState: true);

		private double originActualZValue;

		private bool hintPixelGetEnable;

		private bool isCalFiducialEnable;

		private bool isImageFileLoaded;

		public static bool warpAuto = false;

		private bool flipImage;

		private bool m_assign = true;

		private int nImage;

		private Size imageSize;

		public int nPoints;

		public static Matrix<float> mapx;

		public static Matrix<float> mapy;

		public MCvPoint3D32f[][] object_corner;

		public Mat corner_count;

		public PointF[][] imageCorners;

		public float actualSizeOfSquare;

		private Mat[] rotationVector;

		private Mat[] translationVector;

		private List<Mat> listCheckerBoardImages = new List<Mat>();

		private Mat cvCameraMatrix;

		private Mat cvDistCoeffs;

		public CalibrationForm()
		{
			InitializeComponent();
			// Alt+F4 / görev çubuğundan kapatılsa da ana pencere geri gelsin (bulgu 7-3)
			FormClosed += (s, e) => RestoreMainWindow();
			ReloadConfigValues();
			if (StartMeasurement.SelectedPiCam != null)
			{
				scale = (float)pBoxImage.Width / (float)StartMeasurement.SelectedPiCam.width;
			}
			if (imgCamera != null)
			{
				pBoxImage.Image = imgCamera.Resize(scale, Inter.Nearest).Bitmap;
			}
			cbSrcCoord.DataSource = Enum.GetValues(typeof(CoordinateSystems));
			cbDstCoord.DataSource = Enum.GetValues(typeof(CoordinateSystems));
		}

		private void SetCameraSize()
		{
			if (Devices.dev.listPiCameras.Count != 0)
			{
				cbCameras.Items.Clear();
				for (int i = 0; i < Devices.dev.listPiCameras.Count; i++)
				{
					cbCameras.Items.Add(Devices.dev.listPiCameras[0].Name);
				}
				cbCameras.SelectedIndex = 0;
			}
		}

		private void MilAllocate2()
		{
			ImageContext = MIL.MimAlloc(StartMeasurement.MilSystem, 12L, 268435456L, MIL.M_NULL);
			ImageResult = MIL.MimAllocResult(StartMeasurement.MilSystem, 268435456, 35184372088832L, MIL.M_NULL);
			MIL.MimControl(ImageContext, 1L, 1);
			MIL.MimControl(ImageContext, 4L, 1);
		}

		private void ReloadConfigValues()
		{
			tbChessBoardSquareSize.Text = Config.conf.chessBoardSquareSize.ToString();
			tbChessBoardWidth.Text = Config.conf.chessBoardWidth.ToString();
			tbChessBoardHeight.Text = Config.conf.chessBoardHeight.ToString();
			tbCalibrationDate.Text = Config.conf.lastCalibrationDate;
			tbPixelToWorldOld.Text = Config.conf.pixelToWorldCoeffficient.ToString();
			tbRotateAngle.Text = Config.conf.axisRotateAngle.ToString();
		}

		public void KillISourceCameras()
		{
			try
			{
				iCam.LiveStop();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private List<PointF> ExecuteLaserProfiler(Bitmap bmpImage)
		{
			int UserArrayPtr = 0;
			List<PointF> list = new List<PointF>();
			milImage = ConvertToMILBuffer(bmpImage);
			MIL.MimLocatePeak1d(ImageContext, milImage, ImageResult, Config.conf.milPeakWidthNominal, Config.conf.milPeakWidthDelta, Config.conf.milMinContrast, 268435456L, 268435456.0);
			MIL.MimGetResultSingle(ImageResult, 1073741824L, 1073741824L, 549755814897L, ref UserArrayPtr);
			if (UserArrayPtr != 0)
			{
				double[] array = new double[UserArrayPtr];
				double[] array2 = new double[UserArrayPtr];
				MIL.MimGetResultSingle(ImageResult, 1073741824L, 1073741824L, 343605772288L, array);
				MIL.MimGetResultSingle(ImageResult, 1073741824L, 1073741824L, 343614160896L, array2);
				list.Clear();
				for (int i = 0; i < UserArrayPtr; i++)
				{
					list.Add(new PointF((int)array[i], (int)array2[i]));
				}
				if (Config.conf.eliminateFilters)
				{
					list = EliminatesOutliers(list);
				}
			}
			MIL.MbufFree(milImage);
			if (list.Count > 0)
			{
				UpdateLaserPointsDrawing(list);
			}
			return list;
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

		private void UpdateLaserPointsDrawing(List<PointF> realPoints)
		{
			bmpGraphic_laser = new Bitmap(pBoxImage.Width, pBoxImage.Height);
			scale = (float)pBoxImage.Width / 3072f;
			DrawPoints(scale, bmpGraphic_laser, realPoints, Color.DodgerBlue);
		}

		private void DrawPoints(float scl, Bitmap graphic, List<PointF> laPoints, Color clr)
		{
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
		}

		private void ReCalculateAllPoints(double[] xPnts, double[] yPnts, out List<double> realXPnts, out List<double> realYPnts)
		{
			realXPnts = new List<double>();
			realYPnts = new List<double>();
			for (int i = 0; i < xPnts.Length; i++)
			{
				if (xPnts[i] != 0.0)
				{
					realXPnts.Add(xPnts[i]);
				}
			}
			for (int j = 0; j < yPnts.Length; j++)
			{
				if (yPnts[j] != 0.0)
				{
					realYPnts.Add(yPnts[j]);
				}
			}
		}

		private void DrawCalibrationPointsToImage(Bitmap bmpImage, MIL_ID MilCalibration, out Bitmap img, string camName = "")
		{
			MIL_ID mIL_ID = ConvertToMILBuffer(bmpImage);
			MIL_ID BufIdPtr = MIL.M_NULL;
			MIL.MbufAllocColor(StartMeasurement.MilSystem, 3, bmpImage.Width, bmpImage.Height, 8, 133140L, ref BufIdPtr);
			MIL.MbufCopy(mIL_ID, BufIdPtr);
			MIL.MgraColor(268435456, MIL.M_RGB888(0, 255, 0));
			MIL.McalDraw(268435456, MilCalibration, BufIdPtr, 1L, 268435456, 268435456L);
			MIL.MgraColor(268435456, MIL.M_RGB888(0, 0, 255));
			MIL.McalDraw(268435456, MilCalibration, BufIdPtr, 66981L, 268435456, 268435456L);
			MIL.MbufSave("CAL\\" + camName + "_CalibrationPoints_MIL.bmp", BufIdPtr);
			Bitmap bitmap = CreateBitmapFromMILBuffer(BufIdPtr);
			bitmap.Save("CAL\\" + camName + "_CalibrationPoints_Bitmap.bmp");
			img = bitmap;
			MIL.MbufFree(mIL_ID);
		}

		private void DrawRelativeAxisToImage(Bitmap bmpImage, MIL_ID MilCalibration, out Bitmap img, string camName = "")
		{
			MIL_ID mIL_ID = ConvertToMILBuffer(bmpImage);
			MIL_ID BufIdPtr = MIL.M_NULL;
			MIL.MbufAllocColor(StartMeasurement.MilSystem, 3, bmpImage.Width, bmpImage.Height, 8, 133140L, ref BufIdPtr);
			MIL.MbufCopy(mIL_ID, BufIdPtr);
			MIL.MgraColor(268435456, MIL.M_RGB888(0, 255, 0));
			MIL.McalDraw(268435456, MilCalibration, BufIdPtr, 1L, 268435456, 268435456L);
			MIL.MgraColor(268435456, MIL.M_RGB888(0, 0, 255));
			MIL.McalDraw(268435456, MilCalibration, BufIdPtr, 66982L, 268435456, 268435456L);
			MIL.MbufSave("CAL\\" + camName + "_CalibrationPoints_MIL.bmp", BufIdPtr);
			Bitmap bitmap = CreateBitmapFromMILBuffer(BufIdPtr);
			bitmap.Save("CAL\\" + camName + "_CalibrationPoints_Bitmap.bmp");
			img = bitmap;
			MIL.MbufFree(mIL_ID);
		}

		private bool LinearInterpolationCalibration(Image<Gray, byte> img, ref MIL_ID MilCalibration)
		{
			MIL_ID m_NULL = MIL.M_NULL;
			bool result = false;
			MIL_INT UserVarPtr = 0;
			MIL_INT rowNumber = int.Parse(tbChessBoardWidth.Text);
			MIL_INT columnNumber = int.Parse(tbChessBoardHeight.Text);
			double rowSpacing = double.Parse(tbChessBoardSquareSize.Text);
			double columnSpacing = double.Parse(tbChessBoardSquareSize.Text);
			m_NULL = ConvertToMILBuffer(img.Bitmap);
			MIL.McalAlloc(StartMeasurement.MilSystem, 1L, 268435456L, ref MilCalibration);
			if (!isCalFiducialEnable)
			{
				if (HINT_PIXEL_X == 0.0 || HINT_PIXEL_Y == 0.0)
				{
					MessageBox.Show("HINT PİKSEL ALMADAN KALİBRE EDİLEMEZ !!!");
					return false;
				}
				MIL.McalControl(MilCalibration, 162L, HINT_PIXEL_X);
				MIL.McalControl(MilCalibration, 163L, HINT_PIXEL_Y);
				MIL.McalGrid(MilCalibration, m_NULL, 0.0, 0.0, 0.0, rowNumber, columnNumber, rowSpacing, columnSpacing, 257L, 34L);
			}
			else
			{
				MIL.McalControl(MilCalibration, 2185L, -9997L);
				MIL.McalControl(MilCalibration, 2186L, 2L);
				MIL.McalGrid(MilCalibration, m_NULL, 0.0, 0.0, 0.0, -9999, -9999, rowSpacing, columnSpacing, 257L, 34L);
			}
			MIL.McalInquire(MilCalibration, 549755814047L, ref UserVarPtr);
			if (UserVarPtr == 768)
			{
				result = true;
			}
			else
			{
				MIL.McalFree(MilCalibration);
			}
			MIL.MbufFree(m_NULL);
			return result;
		}

		private bool TsaiBasedCalibration(Bitmap bmp, ref MIL_ID MilCalibration)
		{
			bool result = false;
			MIL_ID mIL_ID = ConvertToMILBuffer(bmp);
			MIL_INT UserVarPtr = 0;
			try
			{
				MIL_INT rowNumber = int.Parse(tbChessBoardWidth.Text);
				MIL_INT columnNumber = int.Parse(tbChessBoardHeight.Text);
				double rowSpacing = double.Parse(tbChessBoardSquareSize.Text);
				double columnSpacing = double.Parse(tbChessBoardSquareSize.Text);
				MIL.McalAlloc(StartMeasurement.MilSystem, 8L, 268435456L, ref MilCalibration);
				if (!isCalFiducialEnable)
				{
					if (HINT_PIXEL_X == 0.0 || HINT_PIXEL_Y == 0.0)
					{
						MessageBox.Show("HINT PİKSEL ALMADAN KALİBRE EDİLEMEZ !!!");
						return false;
					}
					MIL.McalControl(MilCalibration, 162L, HINT_PIXEL_X);
					MIL.McalControl(MilCalibration, 163L, HINT_PIXEL_Y);
					MIL.McalGrid(MilCalibration, mIL_ID, 0.0, 0.0, 0.0, rowNumber, columnNumber, rowSpacing, columnSpacing, 257L, 34L);
				}
				else
				{
					MIL.McalControl(MilCalibration, 2185L, -9997L);
					MIL.McalControl(MilCalibration, 2186L, 2L);
					MIL.McalGrid(MilCalibration, mIL_ID, 0.0, 0.0, 0.0, -9999, -9999, rowSpacing, columnSpacing, 257L, 34L);
				}
				MIL.McalInquire(MilCalibration, 549755814047L, ref UserVarPtr);
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
			if (UserVarPtr == 768)
			{
				result = true;
				CalibratedCamInformation = ShowCameraInfo(MilCalibration);
				UpdateCameraInformation(CalibratedCamInformation);
			}
			else
			{
				MIL.McalFree(MilCalibration);
			}
			MIL.MbufFree(mIL_ID);
			return result;
		}

		private bool UniformCalibration(Image<Gray, byte> img, ref MIL_ID MilCalibration)
		{
			bool result = false;
			MIL_ID mIL_ID = ConvertToMILBuffer(img.Bitmap);
			MIL_INT UserVarPtr = 0;
			try
			{
				MIL_INT rowNumber = int.Parse(tbChessBoardWidth.Text);
				MIL_INT columnNumber = int.Parse(tbChessBoardHeight.Text);
				double rowSpacing = double.Parse(tbChessBoardSquareSize.Text);
				double columnSpacing = double.Parse(tbChessBoardSquareSize.Text);
				MIL.McalAlloc(StartMeasurement.MilSystem, 2L, 268435456L, ref MilCalibration);
				if (!isCalFiducialEnable)
				{
					if (HINT_PIXEL_X == 0.0 || HINT_PIXEL_Y == 0.0)
					{
						MessageBox.Show("HINT PİKSEL ALMADAN KALİBRE EDİLEMEZ !!!");
						return false;
					}
					MIL.McalControl(MilCalibration, 162L, HINT_PIXEL_X);
					MIL.McalControl(MilCalibration, 163L, HINT_PIXEL_Y);
					MIL.McalGrid(MilCalibration, mIL_ID, 0.0, 0.0, 0.0, rowNumber, columnNumber, rowSpacing, columnSpacing, 257L, 2L);
				}
				else
				{
					MIL.McalControl(MilCalibration, 2185L, -9997L);
					MIL.McalControl(MilCalibration, 2186L, 2L);
					MIL.McalGrid(MilCalibration, mIL_ID, 0.0, 0.0, 0.0, -9999, -9999, rowSpacing, columnSpacing, 257L, 2L);
				}
				MIL.McalInquire(MilCalibration, 549755814047L, ref UserVarPtr);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: false, isFault: false);
				});
			}
			if (UserVarPtr == 768)
			{
				result = true;
			}
			else
			{
				MIL.McalFree(MilCalibration);
			}
			MIL.MbufFree(mIL_ID);
			return result;
		}

		private void UpdateCameraInformation(CameraInfo info)
		{
			tbCamPosX.Text = info.CameraPosX.ToString();
			tbCamPosY.Text = info.CameraPosY.ToString();
			tbCamPosZ.Text = info.CameraPosZ.ToString();
			tbCamYaw.Text = info.CameraYaw.ToString();
			tbCamPitch.Text = info.CameraPitch.ToString();
			tbCamRoll.Text = info.CameraRoll.ToString();
		}

		private CameraInfo ShowCameraInfo(MIL_ID MilCalibration)
		{
			double Param1Ptr = 0.0;
			double Param2Ptr = 0.0;
			double Param3Ptr = 0.0;
			double Param1Ptr2 = 0.0;
			double Param2Ptr2 = 0.0;
			double Param3Ptr2 = 0.0;
			MIL.McalGetCoordinateSystem(MilCalibration, 2L, 16777216L, 1L, MIL.M_NULL, ref Param1Ptr, ref Param2Ptr, ref Param3Ptr, MIL.M_NULL);
			MIL.McalGetCoordinateSystem(MilCalibration, 2L, 16777216L, 4L, MIL.M_NULL, ref Param1Ptr2, ref Param2Ptr2, ref Param3Ptr2, MIL.M_NULL);
			CameraInfo result = default;
			result.CameraPosX = Param1Ptr;
			result.CameraPosY = Param2Ptr;
			result.CameraPosZ = Param3Ptr;
			result.CameraYaw = Param1Ptr2;
			result.CameraPitch = Param2Ptr2;
			result.CameraRoll = Param3Ptr2;
			return result;
		}

		private void AllocateM3DMapContexts(ref MIL_ID MilCameraLaserCtx, ref MIL_ID MilLaserLineRes)
		{
			MIL.M3dmapAlloc(StartMeasurement.MilSystem, 1L, 1L, ref MilCameraLaserCtx);
			MIL.M3dmapAllocResult(StartMeasurement.MilSystem, 1901L, 268435456L, ref MilLaserLineRes);
			MIL_ID UserVarPtr = MIL.M_NULL;
			MIL.M3dmapInquire(MilCameraLaserCtx, 268435456, 412316862419L, ref UserVarPtr);
			MIL.MimControl(UserVarPtr, 6L, Config.conf.milPeakWidthNominal);
			MIL.MimControl(UserVarPtr, 7L, Config.conf.milPeakWidthDelta);
			MIL.MimControl(UserVarPtr, 600L, Config.conf.milMinContrast);
			MIL.MimControl(UserVarPtr, 1L, 1);
		}

		private bool AddProfile()
		{
			if (listLaserLines == null)
			{
				listLaserLines = new List<LaserProfile>();
			}
			if (StartMeasurement.SelectedPiCam == null)
			{
				return false;
			}
			listLaserLines.Add(new LaserProfile
			{
				height = StartMeasurement.zScaleValue * 0.001,
				image = new Image<Gray, byte>(StartMeasurement.SelectedPiCam.getImage.Bitmap)
			});
			return true;
		}

		private bool AddProfile(double val)
		{
			if (listLaserLines == null)
			{
				listLaserLines = new List<LaserProfile>();
			}
			if (StartMeasurement.SelectedPiCam == null)
			{
				return false;
			}
			listLaserLines.Add(new LaserProfile
			{
				height = val,
				image = new Image<Gray, byte>(StartMeasurement.SelectedPiCam.getImage.Bitmap)
			});
			return true;
		}

		private void Map3DCalibrate(ref MIL_ID MilCameraCalibration, List<LaserProfile> listProfiles, ref MIL_ID MilCameraLaserCtx)
		{
			MIL_ID m_NULL = MIL.M_NULL;
			MIL_INT UserVarPtr = 0;
			for (int i = 0; i < listProfiles.Count; i++)
			{
				MIL.M3dmapControl(MilCameraLaserCtx, 268435456, 18L, listProfiles[i].height);
				m_NULL = ConvertToMILBuffer(listProfiles[i].image.Bitmap);
				MIL.M3dmapAddScan(MilCameraLaserCtx, MilLaserLineResult, m_NULL, MIL.M_NULL, MIL.M_NULL, 268435456, 268435456L);
			}
			MIL.M3dmapCalibrate(MilCameraLaserCtx, MilLaserLineResult, MilCameraCalibration, 268435456L);
			MIL.McalInquire(MilCameraLaserCtx, 549755814047L, ref UserVarPtr);
			if (UserVarPtr == 768)
			{
				MessageBox.Show("3D Kalibrasyon Başarılı ");
			}
			MIL.M3dmapFree(MilLaserLineResult);
			MilLaserLineResult = MIL.M_NULL;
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

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			SaveToConfig();
			Config.SaveConfigurations();
			Close();
		}

		private static void RestoreMainWindow()
		{
			if (Form1.form1 != null && !Form1.form1.IsDisposed)
			{
				Form1.form1.Show();
				Form1.form1.Activate();
			}
			if (DahsBoardForm.dashBoardForm != null)
			{
				DahsBoardForm.dashBoardForm.tmrPBRefresher.Enabled = true;
			}
		}

		private void SaveToConfig()
		{
			Config.conf.chessBoardSquareSize = float.Parse(tbChessBoardSquareSize.Text);
			Config.conf.chessBoardWidth = float.Parse(tbChessBoardWidth.Text);
			Config.conf.chessBoardHeight = float.Parse(tbChessBoardHeight.Text);
		}

		private void btnFindChessBoard_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedPiCam != null)
			{
				Task.Run(() => findCorners(StartMeasurement.SelectedPiCam.getImage, out detectedCorners));
			}
		}

		private bool findCorners(Image<Gray, byte> chessboardImage, out Mat cornersDetected)
		{
			cornersDetected = new Mat();
			try
			{
				patternSize = new Size(int.Parse(tbChessBoardWidth.Text), int.Parse(tbChessBoardHeight.Text));
				CvInvoke.FindChessboardCorners(chessboardImage, patternSize, cornersDetected);
				if (cornersDetected.Height != patternSize.Width * patternSize.Height)
				{
					return false;
				}
				CvInvoke.CornerSubPix(chessboardImage, cornersDetected, new Size(11, 11), new Size(-1, -1), criteria);
				Image<Bgr, byte> image = chessboardImage.Convert<Bgr, byte>();
				CvInvoke.DrawChessboardCorners(image, patternSize, cornersDetected, patternWasFound: true);
				isCalibrating = true;
				bmpGraphics = image.Resize(scale, Inter.Linear).Bitmap;
				if (StartMeasurement.SelectedPiCam == null)
				{
					pBoxImage.Invoke((MethodInvoker)(() =>
					{
						pBoxImage.Refresh();
					}));
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return true;
		}

		private PointF[] ConvertPointFArrayToMat(Mat matrixData)
		{
			VectorOfPointF vectorOfPointF = new VectorOfPointF();
			matrixData.ConvertTo(vectorOfPointF, DepthType.Cv32F);
			return vectorOfPointF.ToArray();
		}

		private double CalculateDiagonalPixelValue(PointF[] pnts, out double pixelToWorldCoeff, out double pixelToWorldCoeff2)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = Math.Abs(pnts[0].X - pnts[int.Parse(tbChessBoardWidth.Text) - 1].X);
			double num4 = Math.Abs(pnts[0].Y - pnts[pnts.Length - int.Parse(tbChessBoardWidth.Text)].Y);
			num = Math.Sqrt(Math.Pow(num3, 2.0) + Math.Pow(num4, 2.0));
			double num5 = Math.Abs(pnts[0].X - pnts[int.Parse(tbChessBoardWidth.Text) - 1].X);
			double num6 = Math.Abs(pnts[int.Parse(tbChessBoardWidth.Text) - 1].Y - pnts[pnts.Length - 1].Y);
			num2 = Math.Sqrt(Math.Pow(num5, 2.0) + Math.Pow(num6, 2.0));
			double num7 = double.Parse(tbChessBoardSquareSize.Text) * (double.Parse(tbChessBoardWidth.Text) - 1.0);
			double num8 = double.Parse(tbChessBoardSquareSize.Text) * (double.Parse(tbChessBoardHeight.Text) - 1.0);
			double num9 = Math.Sqrt(Math.Pow(num7, 2.0) + Math.Pow(num8, 2.0));
			pixelToWorldCoeff = num9 / num;
			pixelToWorldCoeff2 = num9 / num2;
			return num;
		}

		private void refreshImage_Click(object sender, EventArgs e)
		{
			bmpGraphics = null;
			bmpGraphics2 = null;
		}

		private void pBoxImage_Paint(object sender, PaintEventArgs e)
		{
			isImageDrawn.Reset();
			isImageGrabbing.WaitOne(100);
			e.Graphics.Clear(Color.Black);
			if (imgCamera != null && isRawImage)
			{
				e.Graphics.DrawImage(imgCamera.Resize(scale, Inter.Area).Bitmap, 0, 0);
			}
			if (bmpGraphic_laser != null)
			{
				e.Graphics.DrawImage(bmpGraphic_laser, 0, 0, pBoxImage.Width, pBoxImage.Height);
			}
			if (bmpGraphics != null)
			{
				e.Graphics.DrawImage(bmpGraphics, 0, 0, pBoxImage.Width, pBoxImage.Height);
			}
			if (bmpGraphics2 != null)
			{
				e.Graphics.DrawImage(bmpGraphics2, 0, 0, pBoxImage.Width, pBoxImage.Height);
			}
			if (!imageROISelection)
			{
				if (tempPoints.Count >= 3)
				{
					e.Graphics.DrawPolygon(Pens.Blue, tempPoints.ToArray());
				}
				else if (tempPoints.Count == 2)
				{
					e.Graphics.DrawLines(Pens.Blue, tempPoints.ToArray());
				}
				if (tempPoints.Count > 0)
				{
					foreach (PointF tempPoint in tempPoints)
					{
						e.Graphics.FillRectangle(Brushes.White, tempPoint.X - 2f, tempPoint.Y - 2f, 5f, 5f);
						e.Graphics.DrawRectangle(Pens.Black, tempPoint.X - 2f, tempPoint.Y - 2f, 5f, 5f);
					}
				}
			}
			if (imageROISelection)
			{
				e.Graphics.DrawRectangle(Pens.Red, new Rectangle(pointImageROI, new Size(imageROIWidth, imageROIHeight)));
			}
			isImageDrawn.Set();
		}

		private void btnAddLaserLines_Click(object sender, EventArgs e)
		{
			if (originActualZValue > 0.0)
			{
				double val = originActualZValue - StartMeasurement.zScaleValue * 0.001;
				AddProfile(val);
			}
			else
			{
				AddProfile();
			}
		}

		private void btnM3dCalibrate_Click(object sender, EventArgs e)
		{
		}

		private void btnLaserToggle_Click(object sender, EventArgs e)
		{
			if (laserToggle)
			{
				Communication.SendCommand("lsr_1");
				laserToggle = false;
			}
			else
			{
				Communication.SendCommand("lsr_2");
				laserToggle = true;
			}
		}

		private void CameraCalibRestore(ref MIL_ID MilCalibration, string fileName)
		{
			if (File.Exists(fileName))
			{
				MIL.McalRestore(fileName, StartMeasurement.MilSystem, 268435456L, ref MilCalibration);
			}
			else
			{
				UpdateErrorInfo.ShowOnRunInfo(fileName + " Kalibrasyon Dosyası Bulunamadı !", clearBeforeText: false, isFault: false);
			}
		}

		private void CameraCalibSave(MIL_ID MilCalibID, string fileName)
		{
			if (!(MilCalibID != MIL.M_NULL))
			{
				return;
			}
			if (File.Exists(fileName))
			{
				if (MessageBox.Show(fileName + " Kalibrasyon Dosyası Mevcut. \n Üzerine Yazılsın mı ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
				{
					MIL.McalSave(fileName, MilCalibID, 268435456L);
				}
			}
			else
			{
				MIL.McalSave(fileName, MilCalibID, 268435456L);
			}
		}

		private void Mil3DCalibRestore(ref MIL_ID MilLaser, string fileName)
		{
			if (File.Exists(fileName))
			{
				MIL.M3dmapRestore(fileName, StartMeasurement.MilSystem, 268435456L, ref MilLaser);
			}
		}

		private void Save3DCalibration(MIL_ID MilLaser, string fileName)
		{
			MIL.M3dmapSave(fileName, MilLaser, 268435456L);
		}

		private void cbLaserLines_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btn3dCalibSave_Click(object sender, EventArgs e)
		{
			if (!Directory.Exists("CAL"))
			{
				try
				{
					Directory.CreateDirectory("CAL");
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
			if (Directory.Exists("CAL"))
			{
				SaveCameraCalibrations();
				MessageBox.Show("Kamera Kalibrasyon Başarıyla Kaydedildi\n !");
			}
		}

		private void SaveCameraCalibrations()
		{
			if (MilTsaiCameraCalibration != 0)
			{
				CameraCalibSave(MilTsaiCameraCalibration, "CAL\\CamTsaiCalib_" + StartMeasurement.SelectedPiCam.Ip + ".MCAL");
			}
			if (MilUniformCameraCalibration != 0)
			{
				CameraCalibSave(MilUniformCameraCalibration, "CAL\\CamUniformCalib_" + StartMeasurement.SelectedPiCam.Ip + ".MCAL");
			}
		}

		private void btnUpdateAutoCalPos_Click(object sender, EventArgs e)
		{
			Config.conf.autoCalPosX = StartMeasurement.xScaleValue;
			Config.conf.autoCalPosY = StartMeasurement.yScaleValue;
			Config.conf.autoCalPosZ = StartMeasurement.zScaleValue;
			Config.SaveConfigurations();
		}

		private void pBoxImage_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (tempPoints == null)
				{
					tempPoints = new List<PointF>();
				}
				tempPoints.Add(e.Location);
			}
			_ = pBoxImage.InvokeRequired;
		}

		private void pBoxImage_MouseDown(object sender, MouseEventArgs e)
		{
			if (hintPixelGetEnable)
			{
				HINT_PIXEL_X = (float)e.Location.X / scale;
				HINT_PIXEL_Y = (float)e.Location.Y / scale;
				hintPixelGetEnable = false;
				btnHintPixel.BackColor = Color.LimeGreen;
				Cursor = Cursors.Default;
			}
			if (e.Button == MouseButtons.Right)
			{
				tempPoints = new List<PointF>();
				if (imageROISelection)
				{
					pointImageROI = new Point(0, 0);
					imageROIWidth = 0;
					imageROIHeight = 0;
				}
			}
			if (imageROISelection && e.Button == MouseButtons.Left)
			{
				pointImageROI = new Point(e.X, e.Y);
				roiStartPoint = e.Location;
			}
		}

		private void pBoxImage_MouseMove(object sender, MouseEventArgs e)
		{
			if (imageROISelection && e.Button == MouseButtons.Left)
			{
				imageROIWidth = e.X - pointImageROI.X;
				imageROIHeight = e.Y - pointImageROI.Y;
				roiWidth = e.Location.X - roiStartPoint.X;
				roiHeight = e.Location.Y - roiStartPoint.Y;
				rectCrop = new Rectangle(roiStartPoint.X, roiStartPoint.Y, roiWidth, roiHeight);
			}
			_ = imageROISelection;
		}

		private void pBoxImage_MouseUp(object sender, MouseEventArgs e)
		{
			if (roiWidth != 0 && roiHeight != 0)
			{
				roiScale = (float)pBoxImage.Width / 3072f;
				_ = (float)roiHeight / roiScale;
				_ = (float)roiStartPoint.Y / roiScale;
			}
		}

		private void btnPolyEnable_Click(object sender, EventArgs e)
		{
			if (!imageROISelection)
			{
				imageROISelection = true;
				btnPolyEnable.BackColor = Color.FromKnownColor(KnownColor.Transparent);
			}
			else
			{
				imageROISelection = false;
				btnPolyEnable.BackColor = Color.LimeGreen;
			}
		}

		private void btnSetLeftPolyArea_Click(object sender, EventArgs e)
		{
			if (tempPoints == null || tempPoints.Count == 0)
			{
				return;
			}
			PointF[] array = new PointF[tempPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new PointF(tempPoints[i].X / scale, tempPoints[i].Y / scale);
			}
			leftLinePoly = new Polygon(array);
			leftLinePoints.Clear();
			if (laserPoints != null && laserPoints.Count > 0)
			{
				for (int j = 0; j < laserPoints.Count; j++)
				{
					if (leftLinePoly.PointInPolygon(laserPoints[j].X, laserPoints[j].Y))
					{
						leftLinePoints.Add(laserPoints[j]);
					}
				}
				if (bmpGraphics2 == null)
				{
					bmpGraphics2 = new Bitmap(pBoxImage.Width, pBoxImage.Height);
				}
				Math3D.createLine(leftLinePoints, out leftIntersectionLine);
				using (Graphics graphics = Graphics.FromImage(bmpGraphics2))
				{
					graphics.DrawLine(Pens.LimeGreen, leftIntersectionLine.getStart.X * scale, leftIntersectionLine.getStart.Y * scale, leftIntersectionLine.getEnd.X * scale, leftIntersectionLine.getEnd.Y * scale);
				}
			}
			btnSetLeftPolyArea.BackColor = Color.LimeGreen;
			tempPoints = new List<PointF>();
			if (imageROISelection)
			{
				pointImageROI = new Point(0, 0);
				imageROIWidth = 0;
				imageROIHeight = 0;
			}
		}

		private void GetPointsInsidePoly()
		{
		}

		private void btnChangeRawImage_Click(object sender, EventArgs e)
		{
			if (isRawImage)
			{
				btnChangeRawImage.BackgroundImage = Resources.icons8_Toggle_On_100px;
				isRawImage = false;
				lblImageType.Text = "Laser Points";
			}
			else
			{
				btnChangeRawImage.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				isRawImage = true;
				lblImageType.Text = "Raw Image";
			}
		}

		private void btnSetRightPolyArea_Click(object sender, EventArgs e)
		{
			if (tempPoints == null || tempPoints.Count == 0)
			{
				return;
			}
			PointF[] array = new PointF[tempPoints.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new PointF(tempPoints[i].X / scale, tempPoints[i].Y / scale);
			}
			rightLinePoly = new Polygon(array);
			rightLinePoints.Clear();
			if (laserPoints != null && laserPoints.Count > 0)
			{
				for (int j = 0; j < laserPoints.Count; j++)
				{
					if (rightLinePoly.PointInPolygon(laserPoints[j].X, laserPoints[j].Y))
					{
						rightLinePoints.Add(laserPoints[j]);
					}
				}
				Math3D.createLine(rightLinePoints, out rightIntersectionLine);
				if (bmpGraphics2 == null)
				{
					bmpGraphics2 = new Bitmap(pBoxImage.Width, pBoxImage.Height);
				}
				using (Graphics graphics = Graphics.FromImage(bmpGraphics2))
				{
					graphics.DrawLine(Pens.LimeGreen, rightIntersectionLine.getStart.X * scale, rightIntersectionLine.getStart.Y * scale, rightIntersectionLine.getEnd.X * scale, rightIntersectionLine.getEnd.Y * scale);
				}
			}
			btnSetRightPolyArea.BackColor = Color.LimeGreen;
			tempPoints = new List<PointF>();
			if (imageROISelection)
			{
				pointImageROI = new Point(0, 0);
				imageROIWidth = 0;
				imageROIHeight = 0;
			}
		}

		private void btnIntersect_Click(object sender, EventArgs e)
		{
		}

		private void label32_Click(object sender, EventArgs e)
		{
		}

		private void btnSwitchCalFile_Click(object sender, EventArgs e)
		{
			if (is3DCalibrationFileEnabled)
			{
				btnSwitchCalFile.BackgroundImage = Resources.icons8_Toggle_On_100px;
				is3DCalibrationFileEnabled = false;
				label32.Text = "2D Cal";
			}
			else
			{
				btnSwitchCalFile.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				is3DCalibrationFileEnabled = true;
				label32.Text = "3D Cal";
			}
		}

		private void btnTest_Click(object sender, EventArgs e)
		{
			_ = (CoordinateSystems)Enum.Parse(typeof(CoordinateSystems), cbSrcCoord.SelectedItem.ToString());
			_ = (CoordinateSystems)Enum.Parse(typeof(CoordinateSystems), cbDstCoord.SelectedText);
		}

		private Image<Gray, byte> WarpImage(Image<Gray, byte> img)
		{
			if (img == null)
			{
				return img;
			}
			MIL_ID m_NULL = MIL.M_NULL;
			MIL_ID BufIdPtr = MIL.M_NULL;
			m_NULL = ConvertToMILBuffer(img.Bitmap);
			MIL.MbufAlloc2d(StartMeasurement.MilSystem, img.Width, img.Height, 8, 20L, ref BufIdPtr);
			_ = StartMeasurement.SelectedPiCam;
			if (flipImage)
			{
				MIL.MimFlip(BufIdPtr, BufIdPtr, 1L, 268435456L);
			}
			Image<Gray, byte> result = new Image<Gray, byte>(CreateBitmapFromMILBuffer(BufIdPtr));
			MIL.MbufFree(m_NULL);
			MIL.MbufFree(BufIdPtr);
			return result;
		}

		private void tmrPbRefresher_Tick(object sender, EventArgs e)
		{
			isImageGrabbed.Reset();
			isImageGrabbing.Set();
			isImageDrawn.WaitOne(100);
			if (isRawImage)
			{
				if (!isImageFileLoaded && StartMeasurement.SelectedPiCam != null)
				{
					imgCamera = StartMeasurement.SelectedPiCam.getImage;
				}
				if (imgCamera != null)
				{
					if (pBoxImage.InvokeRequired)
					{
						pBoxImage.Invoke((MethodInvoker)(() =>
						{
							pBoxImage.Invalidate();
						}));
					}
					else
					{
						pBoxImage.Invalidate();
					}
				}
			}
			else if (StartMeasurement.SelectedPiCam != null && StartMeasurement.SelectedPiCam.getImage != null)
			{
				isLaserPointsExecuted.Reset();
				laserPoints = ExecuteLaserProfiler(StartMeasurement.SelectedPiCam.getImage.Bitmap);
				if (laserPoints != null && laserPoints.Count > 0)
				{
					if (pBoxImage.InvokeRequired)
					{
						pBoxImage.Invoke((MethodInvoker)(() =>
						{
							pBoxImage.Invalidate();
						}));
					}
					else
					{
						pBoxImage.Invalidate();
					}
				}
				isLaserPointsExecuted.Set();
			}
			isImageGrabbing.Reset();
			isImageGrabbed.Set();
		}

		private void btnRotateCoord_Click(object sender, EventArgs e)
		{
			RotateOnAxis(double.Parse(tbRotateAngle.Text));
		}

		private void RotateOnAxis(double angle)
		{
			if (StartMeasurement.SelectedPiCam != null)
			{
				if (MilTsaiCameraCalibration != 0)
				{
					if (m_assign)
					{
						MIL.McalRelativeOrigin(MilTsaiCameraCalibration, 0.0, 0.0, (long)MIL.M_NULL, angle, 256L);
					}
					else
					{
						MIL.McalRelativeOrigin(MilTsaiCameraCalibration, 0.0, 0.0, (long)MIL.M_NULL, angle, 512L);
					}
				}
				else if (MilUniformCameraCalibration != 0)
				{
					if (m_assign)
					{
						MIL.McalRelativeOrigin(MilUniformCameraCalibration, 0.0, 0.0, (long)MIL.M_NULL, angle, 256L);
					}
					else
					{
						MIL.McalRelativeOrigin(MilUniformCameraCalibration, 0.0, 0.0, (long)MIL.M_NULL, angle, 512L);
					}
				}
			}
			if (!isImageFileLoaded)
			{
				if (!warpAuto)
				{
				}
			}
			else if (warpAuto)
			{
				if (MilTsaiCameraCalibration != 0)
				{
					DrawRelativeAxisToImage(WarpImage(imgCamera).Bitmap, MilTsaiCameraCalibration, out bmpGraphics);
				}
			}
			else if (MilTsaiCameraCalibration != 0)
			{
				DrawRelativeAxisToImage(imgCamera.Bitmap, MilTsaiCameraCalibration, out bmpGraphics);
			}
			_ = warpAuto;
		}

		private void tbCalibrationDate_TextChanged(object sender, EventArgs e)
		{
		}

		private void tbRotateAngle_TextChanged(object sender, EventArgs e)
		{
			try
			{
				if (!string.IsNullOrEmpty(tbRotateAngle.Text))
				{
					Config.conf.axisRotateAngle = double.Parse(tbRotateAngle.Text);
					Config.SaveConfigurations();
				}
			}
			catch (Exception)
			{
			}
		}

		private void btnGetCoordinate_Click(object sender, EventArgs e)
		{
		}

		private void CalibrationForm_Load(object sender, EventArgs e)
		{
			tmrPbRefresher.Enabled = true;
			if (StartMeasurement.SelectedPiCam != null)
			{
				cbCameras.SelectedItem = StartMeasurement.SelectedPiCam.Name;
			}
		}

		private void btnHintPixel_Click(object sender, EventArgs e)
		{
			Cursor = Cursors.Cross;
			hintPixelGetEnable = true;
			btnHintPixel.BackColor = Color.BlueViolet;
		}

		private void pBoxImage_Click(object sender, EventArgs e)
		{
		}

		private void btnFiducialEnable_Click(object sender, EventArgs e)
		{
			if (isCalFiducialEnable)
			{
				isCalFiducialEnable = false;
				btnFiducialEnable.BackColor = Color.FromKnownColor(KnownColor.Control);
			}
			else
			{
				isCalFiducialEnable = true;
				btnFiducialEnable.BackColor = Color.LimeGreen;
			}
		}

		private void btnTurnLaserAngle_Click(object sender, EventArgs e)
		{
		}

		private void btnWarpImage_Click(object sender, EventArgs e)
		{
			MIL_ID m_NULL = MIL.M_NULL;
			MIL_ID BufIdPtr = MIL.M_NULL;
			m_NULL = ConvertToMILBuffer(imgCamera.Bitmap);
			MIL.MbufAlloc2d(StartMeasurement.MilSystem, imgCamera.Width, imgCamera.Height, 8, 20L, ref BufIdPtr);
			if (StartMeasurement.SelectedPiCam != null)
			{
				if (MilTsaiCameraCalibration != 0)
				{
					MIL.McalTransformImage(m_NULL, BufIdPtr, MilTsaiCameraCalibration, 268435456L, 268435456L, 17L);
					MIL.McalAssociate(MilTsaiCameraCalibration, BufIdPtr, 268435456L);
				}
				else if (MilUniformCameraCalibration != 0)
				{
					MIL.McalTransformImage(m_NULL, BufIdPtr, MilUniformCameraCalibration, 268435456L, 268435456L, 17L);
					MIL.McalAssociate(MilUniformCameraCalibration, BufIdPtr, 268435456L);
				}
			}
			bmpGraphics = CreateBitmapFromMILBuffer(BufIdPtr);
			MIL.MbufFree(m_NULL);
			MIL.MbufFree(BufIdPtr);
		}

		private void btnLoadImage_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Bitmap Files (*.bmp)|*.bmp|All files (*.*)|*.*";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				isImageFileLoaded = true;
				imgCamera = new Image<Gray, byte>(openFileDialog.FileName);
			}
		}

		private void btnWarpAuto_Click(object sender, EventArgs e)
		{
			if (warpAuto)
			{
				btnWarpAuto.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				warpAuto = false;
			}
			else
			{
				btnWarpAuto.BackgroundImage = Resources.icons8_Toggle_On_100px;
				warpAuto = true;
			}
		}

		private void btnFlipImage_Click(object sender, EventArgs e)
		{
			if (flipImage)
			{
				btnFlipImage.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				flipImage = false;
			}
			else
			{
				btnFlipImage.BackgroundImage = Resources.icons8_Toggle_On_100px;
				flipImage = true;
			}
		}

		private void btnGetCircle_Click(object sender, EventArgs e)
		{
		}

		private void btnCalibSphere_Click(object sender, EventArgs e)
		{
		}

		private void btnSetRelativeToOrigin_Click(object sender, EventArgs e)
		{
			_ = warpAuto;
			if (!isImageFileLoaded)
			{
				if (!warpAuto)
				{
				}
			}
			else
			{
				_ = warpAuto;
			}
			MessageBox.Show("Kordinat Sistemi Taşıma İŞlemi Başarılı !!!");
		}

		private void button2_Click(object sender, EventArgs e)
		{
			CalibrateUniformCamera();
		}

		private void CalibrateUniformCamera()
		{
			if (StartMeasurement.SelectedPiCam != null)
			{
				if (imgCamera != null || isImageFileLoaded)
				{
					if (!isImageFileLoaded)
					{
						if (!UniformCalibration(imgCamera, ref MilUniformCameraCalibration))
						{
							return;
						}
						int UserVarPtr = 0;
						int UserVarPtr2 = 0;
						double num = 0.0;
						MIL.McalInquire(MilUniformCameraCalibration, 549755814005L, ref UserVarPtr);
						MIL.McalInquire(MilUniformCameraCalibration, 549755814004L, ref UserVarPtr2);
						double[] array = new double[UserVarPtr * UserVarPtr2];
						MIL.McalInquire(MilUniformCameraCalibration, 202L, array);
						double num2 = 0.0;
						for (int i = 0; i < UserVarPtr; i++)
						{
							num2 += array[i];
						}
						num = num2 / (double)UserVarPtr;
						MessageBox.Show($"Average Y Value of First Coloumn Y : {num} \n Seçili Kamera için Bu Değeri Kaydetmek İster misiniz !!!", "BİLGİ", MessageBoxButtons.YesNo);
						_ = 6;
						Config.SaveConfigurations();
					}
					else
					{
						if (!UniformCalibration(imgCamera, ref MilUniformCameraCalibration))
						{
							return;
						}
						Config.SaveConfigurations();
					}
					if (!isImageFileLoaded && StartMeasurement.SelectedCamera != null)
					{
						DrawCalibrationPointsToImage(StartMeasurement.SelectedCamera.getImage.Bitmap, MilUniformCameraCalibration, out bmpGraphics, StartMeasurement.SelectedCamera.camInfo.name);
					}
					MessageBox.Show("Kamera Kalibrasyonları Başarılı bir Şekilde Yapıldı\n !");
				}
				else
				{
					MessageBox.Show("Kamera üzerinden imaj alınamadı\n !");
				}
			}
			else
			{
				MessageBox.Show("Kalibrasyon için kamera açık olmalı\n !");
			}
		}

		private void CalibrateLineerInterpolationCamera()
		{
			if (StartMeasurement.SelectedCamera != null)
			{
				if (imgCamera != null || isImageFileLoaded)
				{
					if (!isImageFileLoaded)
					{
						if (StartMeasurement.SelectedCamera != null)
						{
							if (!LinearInterpolationCalibration(StartMeasurement.SelectedCamera.getImage, ref MilUniformCameraCalibration))
							{
								return;
							}
							MIL.McalInquire(MilUniformCameraCalibration, 139L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeX);
							MIL.McalInquire(MilUniformCameraCalibration, 140L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeY);
							MIL.McalTransformCoordinate(MilUniformCameraCalibration, 1L, 0.0, 0.0, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY);
							Config.SaveConfigurations();
							MessageBox.Show($"Pixel Rotation : {StartMeasurement.SelectedCamera.camInfo.pixelRotation} \nPixel Size X : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX} \nPixel Size Y : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY} \nWorld Pos X : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX} \nWorld Pos Y : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY}");
						}
					}
					else
					{
						if (!LinearInterpolationCalibration(imgCamera, ref MilUniformCameraCalibration))
						{
							return;
						}
						MIL.McalInquire(MilUniformCameraCalibration, 139L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeX);
						MIL.McalInquire(MilUniformCameraCalibration, 140L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeY);
						MIL.McalTransformCoordinate(MilUniformCameraCalibration, 1L, 0.0, 0.0, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY);
						Config.SaveConfigurations();
						MessageBox.Show($"Pixel Rotation : {StartMeasurement.SelectedCamera.camInfo.pixelRotation} \nPixel Size X : {StartMeasurement.SelectedCamera.camInfo.pixelSizeX} \nPixel Size Y : {StartMeasurement.SelectedCamera.camInfo.pixelSizeY} \nWorld Pos X : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX} \nWorld Pos Y : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY}");
					}
					if (!isImageFileLoaded && StartMeasurement.SelectedCamera != null)
					{
						DrawCalibrationPointsToImage(StartMeasurement.SelectedCamera.getImage.Bitmap, MilUniformCameraCalibration, out bmpGraphics, StartMeasurement.SelectedCamera.camInfo.name);
					}
					MessageBox.Show("Kamera Kalibrasyonları Başarılı bir Şekilde Yapıldı\n !");
				}
				else
				{
					MessageBox.Show("Kamera üzerinden imaj alınamadı\n !");
				}
			}
			else
			{
				MessageBox.Show("Kalibrasyon için kamera açık olmalı\n !");
			}
		}

		private void CalibrateTsaiBasedCamera()
		{
			if (StartMeasurement.SelectedCamera != null)
			{
				if (imgCamera != null || isImageFileLoaded)
				{
					if (!isImageFileLoaded)
					{
						if (!TsaiBasedCalibration(StartMeasurement.SelectedCamera.getImage.Bitmap, ref MilTsaiCameraCalibration))
						{
							return;
						}
						MIL.McalInquire(MilTsaiCameraCalibration, 139L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeX);
						MIL.McalInquire(MilTsaiCameraCalibration, 140L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeY);
						MIL.McalTransformCoordinate(MilTsaiCameraCalibration, 1L, 0.0, 0.0, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY);
						Config.SaveConfigurations();
						MessageBox.Show($"Pixel Rotation : {StartMeasurement.SelectedCamera.camInfo.pixelRotation} \nPixel Size X : {StartMeasurement.SelectedCamera.camInfo.pixelSizeX} \nPixel Size Y : {StartMeasurement.SelectedCamera.camInfo.pixelSizeY} \nWorld Pos X : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX} \nWorld Pos Y : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY}");
					}
					else
					{
						if (!TsaiBasedCalibration(imgCamera.Bitmap, ref MilTsaiCameraCalibration))
						{
							return;
						}
						MIL.McalInquire(MilTsaiCameraCalibration, 139L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeX);
						MIL.McalInquire(MilTsaiCameraCalibration, 140L, ref StartMeasurement.SelectedCamera.camInfo.pixelSizeY);
						MIL.McalTransformCoordinate(MilTsaiCameraCalibration, 1L, 0.0, 0.0, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX, ref StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY);
						Config.SaveConfigurations();
						MessageBox.Show($"Pixel Rotation : {StartMeasurement.SelectedCamera.camInfo.pixelRotation} \nPixel Size X : {StartMeasurement.SelectedCamera.camInfo.pixelSizeX} \nPixel Size Y : {StartMeasurement.SelectedCamera.camInfo.pixelSizeY} \nWorld Pos X : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX} \nWorld Pos Y : {StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY}");
					}
					if (!isImageFileLoaded)
					{
						if (StartMeasurement.SelectedCamera != null)
						{
							DrawCalibrationPointsToImage(StartMeasurement.SelectedCamera.getImage.Bitmap, MilTsaiCameraCalibration, out bmpGraphics, StartMeasurement.SelectedCamera.camInfo.name);
						}
					}
					else if (imgCamera != null)
					{
						DrawCalibrationPointsToImage(imgCamera.Bitmap, MilTsaiCameraCalibration, out bmpGraphics);
					}
					MessageBox.Show("Kamera Kalibrasyonları Başarılı bir Şekilde Yapıldı\n !");
				}
				else
				{
					MessageBox.Show("Kamera üzerinden imaj alınamadı\n !");
				}
			}
			else
			{
				MessageBox.Show("Kalibrasyon için kamera açık olmalı\n !");
			}
		}

		private void btnRotateFlag_Click(object sender, EventArgs e)
		{
			if (m_assign)
			{
				btnRotateFlag.BackgroundImage = Resources.icons8_Toggle_On_100px;
				m_assign = false;
				lbl_m_assign.Text = "M_COMPOSE_CURRENT";
			}
			else
			{
				btnRotateFlag.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				m_assign = true;
				lbl_m_assign.Text = "M_ASSIGN";
			}
		}

		private void lblImageType_Click(object sender, EventArgs e)
		{
		}

		private void btnGetRelativeOrigin_Click(object sender, EventArgs e)
		{
			double UserVarPtr = 0.0;
			double UserVarPtr2 = 0.0;
			if (warpAuto && StartMeasurement.SelectedCamera != null)
			{
				if (MilTsaiCameraCalibration != 0)
				{
					MIL.McalInquire(MilTsaiCameraCalibration, 112L, ref UserVarPtr);
					MIL.McalInquire(MilTsaiCameraCalibration, 113L, ref UserVarPtr2);
				}
				else
				{
					MIL.McalInquire(StartMeasurement.SelectedCamera.tsai_calibration, 112L, ref UserVarPtr);
					MIL.McalInquire(StartMeasurement.SelectedCamera.tsai_calibration, 113L, ref UserVarPtr2);
				}
			}
			if (MessageBox.Show("Relative Origin \n X: " + UserVarPtr + " \n Y: " + UserVarPtr2 + "\nConfig Dosyasına Kayıt Edilsin mi ?", "UYARI", MessageBoxButtons.YesNo) != DialogResult.Yes)
			{
				return;
			}
			try
			{
				if (StartMeasurement.SelectedCamera != null)
				{
					StartMeasurement.SelectedCamera.camInfo.pixelWorldPosX = UserVarPtr;
					StartMeasurement.SelectedCamera.camInfo.pixelWorldPosY = UserVarPtr2;
				}
				Config.SaveConfigurations();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnMinus45Test_Click(object sender, EventArgs e)
		{
			double ResXPtr = 0.0;
			double ResYPtr = 0.0;
			double num = 0.0;
			double num2 = 0.0;
			MIL.McalTransformCoordinate(StartMeasurement.SelectedCamera.tsai_calibration, 1L, num, num2, ref ResXPtr, ref ResYPtr);
			if (MessageBox.Show($"X : {ResXPtr}    Y : {ResYPtr}", "Kordinat Sistemi Taşınsın mı ?", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				MIL.McalRelativeOrigin(StartMeasurement.SelectedCamera.tsai_calibration, ResXPtr, 0.0, (long)MIL.M_NULL, 0.0, 512L);
			}
			DrawRelativeAxisToImage(WarpImage(imgCamera).Bitmap, StartMeasurement.SelectedCamera.tsai_calibration, out bmpGraphics);
		}

		private void btnLaserAngle_Click(object sender, EventArgs e)
		{
		}

		private void btnLineerInterpolCal_Click(object sender, EventArgs e)
		{
			CalibrateLineerInterpolationCamera();
		}

		private void btnTsaiBasedCalibration_Click(object sender, EventArgs e)
		{
			CalibrateTsaiBasedCamera();
		}

		private void btnZInterpolation_Click(object sender, EventArgs e)
		{
			new FormModeLInterpolate().ShowDialog();
		}

		private void btnCamSettings_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera != null)
			{
				StartMeasurement.SelectedCamera.OpenDeviceProperties();
			}
		}

		private void cbCameras_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cbCameras.SelectedItem == null)
			{
				return;
			}
			int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbCameras.SelectedItem);
			if (StartMeasurement.listCameras.Count > 0)
			{
				if (num != -1)
				{
					if (StartMeasurement.listCameras[num].isCameraOnline)
					{
						StartMeasurement.SelectedCamera = StartMeasurement.listCameras[num];
						lblSelectedCam.Text = StartMeasurement.SelectedCamera.camInfo.name;
						StartMeasurement.isRawImage = true;
						scale = (float)pBoxImage.Width / (float)StartMeasurement.SelectedCamera.camInfo.width;
					}
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Seçili Kamera index Bulunamadı !", clearBeforeText: true, isFault: true);
				}
			}
			else
			{
				UpdateErrorInfo.ShowOnRunInfo("Seçili Kamera index Bulunamadı !", clearBeforeText: true, isFault: true);
			}
		}

		private void objectCorners3D(MCvPoint3D32f[][] corners3D, Size chessBoardSize, int nImages, float squareSize)
		{
			for (int i = 0; i < nImages; i++)
			{
				for (int j = 0; j < chessBoardSize.Height; j++)
				{
					for (int k = 0; k < chessBoardSize.Width; k++)
					{
						int num = j * chessBoardSize.Width + k;
						corners3D[i][num].X = (float)k * squareSize;
						corners3D[i][num].Y = (float)j * squareSize;
						corners3D[i][num].Z = 0f;
					}
				}
			}
		}

		public void initAll()
		{
			nImage = listCheckerBoardImages.Count;
			if (nImage == 0)
			{
				return;
			}
			int num = int.Parse(tbChessBoardWidth.Text);
			int num2 = int.Parse(tbChessBoardHeight.Text);
			actualSizeOfSquare = float.Parse(tbChessBoardSquareSize.Text);
			if (num != 0 && num2 != 0 && actualSizeOfSquare != 0f)
			{
				Config.conf.chessBoardWidth = num;
				Config.conf.chessBoardHeight = num2;
				Config.conf.chessBoardSquareSize = actualSizeOfSquare;
				Config.SaveConfigurations();
				patternSize = new Size(num, num2);
				imageSize = new Size(listCheckerBoardImages[0].Width, listCheckerBoardImages[0].Height);
				nPoints = patternSize.Width * patternSize.Height;
				mapx = new Matrix<float>(listCheckerBoardImages[0].Height, listCheckerBoardImages[0].Width);
				mapy = new Matrix<float>(listCheckerBoardImages[0].Height, listCheckerBoardImages[0].Width);
				object_corner = new MCvPoint3D32f[nImage][];
				imageCorners = new PointF[nImage][];
				for (int i = 0; i < nImage; i++)
				{
					object_corner[i] = new MCvPoint3D32f[nPoints];
					imageCorners[i] = new PointF[nPoints];
				}
				objectCorners3D(object_corner, patternSize, nImage, actualSizeOfSquare);
			}
		}

		private void btnCalibrateOpenCV_Click(object sender, EventArgs e)
		{
			initAll();
			Task.Run(() =>
			{
				CalibrateCameraCV();
			});
			btnCalibrateOpenCV.BackColor = Color.LimeGreen;
		}

		private void CalibrateCameraCV()
		{
			Mat cornersDetected = new Mat();
			double num = 0.0;
			try
			{
				for (int i = 0; i < listCheckerBoardImages.Count; i++)
				{
					if (findCorners(listCheckerBoardImages[i].ToImage<Gray, byte>(), out cornersDetected))
					{
						VectorOfPointF vectorOfPointF = new VectorOfPointF();
						cornersDetected.ConvertTo(vectorOfPointF, DepthType.Cv32F);
						imageCorners[i] = vectorOfPointF.ToArray();
					}
				}
				rotationVector = new Mat[nImage];
				translationVector = new Mat[nImage];
				cvCameraMatrix = new Mat();
				cvDistCoeffs = new Mat();
				num = CvInvoke.CalibrateCamera(object_corner, imageCorners, imageSize, cvCameraMatrix, cvDistCoeffs, CalibType.ZeroTangentDist | CalibType.RationalModel, criteria, out rotationVector, out translationVector);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			btnCalibrateOpenCV.BackColor = Color.FromKnownColor(KnownColor.Control);
			MessageBox.Show("Rep Error: " + num);
		}

		private void btnSelectImages_Click(object sender, EventArgs e)
		{
			FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
			if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
			{
				string selectedPath = folderBrowserDialog.SelectedPath;
				int num = Directory.GetFiles(selectedPath).Length;
				if (num <= 0)
				{
					MessageBox.Show("Klasör Boş!");
					return;
				}
				string[] extensions = new string[5] { ".jpg", ".jpeg", ".png", ".bmp", ".tiff" };
				string[] array = (from f in Directory.GetFiles(selectedPath)
					where extensions.Contains(Path.GetExtension(f).ToLower())
					select f).ToArray();
				listCheckerBoardImages.Clear();
				string[] array2 = array;
				foreach (string text in array2)
				{
					try
					{
						Mat mat = new Mat(text);
						if (!mat.IsEmpty)
						{
							listCheckerBoardImages.Add(mat);
						}
						else
						{
							MessageBox.Show("Hata: " + text + " yüklenemedi.");
						}
					}
					catch (Exception ex)
					{
						MessageBox.Show("Hata: " + text + " - " + ex.Message);
					}
				}
				MessageBox.Show($"Toplam {listCheckerBoardImages.Count} görüntü yüklendi.");
				btnCalibrateOpenCV.Enabled = true;
				btnCalibrateOpenCV.Text += $" ({num})";
			}
			else
			{
				MessageBox.Show("Klasör seçilmedi.");
			}
		}

		private void tbChessBoardWidth_TextChanged(object sender, EventArgs e)
		{
		}

		private void tbChessBoardHeight_TextChanged(object sender, EventArgs e)
		{
		}
	}
}
