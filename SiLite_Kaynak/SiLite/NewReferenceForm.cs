using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Matrox.MatroxImagingLibrary;
using SiLite.Properties;
using TIS.Imaging;

namespace SiLite
{
	public partial class NewReferenceForm : Form
	{
		public enum Gestures
		{
			lineStart,
			lineEnd,
			RectangleStart,
			rectangleEnd
		}

		public static NewReferenceForm newReferenceForm;

		private Bitmap bmpRefPhoto;

		public float scale;

		private BackgroundWorker bgUpdateActualPosition;

		public Bitmap bmpImage;

		public Bitmap bmpGraphics;

		private Measure meas;

		public Reference reff;

		public static DataTable dtToleranceTable;

		public static DataTable dtToleranceTableTemp;

		public static int CounterFormPosition;

		public static int CounterFormModelFinder;

		public static int CounterFormBlobFinder;

		public static int CounterFormScan3D;

		public static int CounterFormDataMatrix;

		public static int CounterFormPrintOut;

		public static int CounterFormTriggerAll;

		public static int CounterFormDataOCR;

		public static int CounterFormLaserProfiler;

		public static int CounterFormStereoTriangulation;

		public static int CounterFormDataExport;

		public static int CounterFormAnomaly;

		public static int CounterFormPatternMatcher;

		public static int CounterFormSaveImage;

		public static int CounterFormCMD;

		public static int CounterFormCenterFind;

		public static int CounterFormIntersection;

		public static int CounterFormPntsSegment;

		public static int CounterFormWait;

		public static int CounterFormMeasurement;

		public static int CounterFormDTV;

		public static int CounterFormPlane;

		public static int CounterFormLeveling;

		public static int CounterFormCircle;

		public static int CounterFormSegment;

		public Bitmap bmpModel;

		public static enumCoordinatePlane coordPlane;

		public static Feature SelectedFeature;

		public static bool InsertAfterEnabled;

		private bool isRenamePending;

		private const int PT_RAD = 2;

		private const int PT_WID = 5;

		public bool isDriverEnabled;

		public int positionValue;

		private Thread thGoHome;

		public List<PointF> tempPoints = new List<PointF>();

		private Gestures mouseGestures;

		private Point lineStartPoint;

		private Point lineEndPoint;

		private bool lineIsMoving;

		private double lineLength;

		private double lineAngle;

		private double rectangleHeight;

		private Point pointImageROI;

		private int imageROIWidth;

		private int imageROIHeight;

		private Polygon roiClamp;

		private Polygon roiRopeL;

		private Polygon roiRopeR;

		private Polygon adaptiveAxis;

		public bool imageROISelection;

		public Point rectImageROIPoint;

		public int rectImageROIWidth;

		public int rectImageROIHeight;

		public bool isSphereMarking;

		public bool isRectangleMarking;

		private float offsetX;

		private float offsetY;

		private float panOffsetX;

		private float panOffsetY;

		private float zoomScale = 1f;

		private const float scale_per_delta = 0.004166667f;

		private Point panStartLocation;

		private bool panOn;

		private PointF roiStartPoint;

		private Rectangle roiShaftSelect;

		private bool roiIsDrawing;

		private float roiWidth;

		private float roiHeight;

		private float measRoiWidth;

		private float measCircleRadius;

		private List<PointF> listSphereMarkingPoints = new List<PointF>();

		private int sphereMarkingCounter;

		public static float imageScale;

		private bool isRoiEditOn;

		private bool isCircleMarkerEditOn;

		private rectDrawingSteps roiDrawingStep;

		private circleDrawingSteps circleDrawingStep;

		private ROI drawnROI;

		private Point moveRoiStartPoint;

		private Point moveCircleMarkerStartPoint;

		public string selectedRoiID = "";

		public static bool drawPatternDefineCenterPoint;

		public static double pat_def_search_x;

		public static double pat_def_search_y;

		private bool isFindCircle;

		private PointF circleMarkerCenterPoint;

		private float circleMarkerRadius;

		public PointF measuredOriginPoint;

		private double measuredRadius;

		private List<PointF> listSpherePoints;

		public static bool OriginReEditMode;

		private bool isMeasurementMode;

		public bool isCalculateShaftAxis;

		public bool isShaftAxisCalculated;

		public PointF shaftMeasuredCenterPoint;

		private PointF tempRoiStartPoint;

		private List<Form> listProgramStepsForms = new List<Form>();

		public FormFeature featureOrigin;

		public int panelProgVerticalOffset = 1;

		private bool isMeasRoiCreating;

		private Point measRoiStartPoint;

		private Point measRoiEndPoint;

		private float measRoiHeight;

		private bool isRoiMovable;

		private bool isCircleMarkerMovable;

		private int indexRoiMoving;

		private int oldRectWidth;

		private int oldRectHeight;

		public ROI SelectedRoi;

		public CircleMarker SelectedCircleMarker;

		private bool isRoiResizable;

		private bool isCircleMarkerResizable;

		private bool isRoiDirectionChangable;

		private bool isCircleMarkerSelected;

		private bool isRoiPropertyOpenable;

		private bool isIntersectPointSelectable;

		private IntersectionPoint selectedInterPoint;

		private bool isConstructedSegmentSelectable;

		private ConstructedSegment selectedConSegment;

		private bool isChildConstructedSegmentSelectable;

		private ChildConSegment selectedChildConSegment;

		private bool isMinMaxPointSelectable;

		private MinMaxPoint selectedMinMaxPoint;

		private bool isLeftFallingEdgePointSelectable;

		private LeftFallingEdgePoint selectedLeftFallingEdgePoint;

		private bool isRightFallingEdgePointSelectable;

		private RightFallingEdgePoint selectedRightFallingEdgePoint;

		public bool isChildReference;

		public MilAdjustForm adj;

		public static bool isModelScreenEnable;

		public bool polygonSelectionEnable;

		private bool isMeasCircleCreating;

		private Point measCircleCenterPoint;

		public NewReferenceForm()
		{
			InitializeComponent();
			newReferenceForm = this;
			// Pasif araç düğmeleri soluk görünsün (aktif olunca eski haline döner)
			DisabledLook.ApplyTree(this);
			BuildToolTabs();
			PolishNewReference();
			RefreshScaleFromCurrentSource();
			pBoxProfile.MouseWheel += PBoxProfile_MouseWheel;
			pBoxProfile.MouseDown += PBoxProfile_MouseDown;
			pBoxProfile.MouseMove += PBoxProfile_MouseMove;
			pBoxProfile.MouseUp += PBoxProfile_MouseUp;
			pBoxProfile.MouseDoubleClick += PBoxProfile_MouseDoubleClick;
			pBoxProfile.MouseEnter += PBoxProfile_MouseHover;
			pBoxProfile.MouseLeave += PBoxProfile_MouseLeave;
			bmpGraphics = new Bitmap(pBoxProfile.Width, pBoxProfile.Height);
			bmpModel = new Bitmap(pBoxProfile.Width, pBoxProfile.Height);
			meas = new Measure();
			reff = new Reference();
			pnlProg.HorizontalScroll.Enabled = false;
			pnlProg.HorizontalScroll.Visible = false;
			pnlProg.VerticalScroll.Enabled = true;
			pnlProg.VerticalScroll.Visible = true;
			pnlProg.HorizontalScroll.Minimum = 0;
			pnlProg.HorizontalScroll.Maximum = 0;
			GraphicModel.CreateAsSingleton();
			KeyPreview = true;
		}

		private int GetCurrentSourceWidth()
		{
			if (StartMeasurement.SelectedScanner != null)
			{
				if (StartMeasurement.SelectedScanner.getImage != null)
				{
					return Math.Max(1, StartMeasurement.SelectedScanner.getImage.Width);
				}
				return Math.Max(1, StartMeasurement.SelectedScanner.width);
			}
			if (StartMeasurement.SelectedPiCam != null)
			{
				if (StartMeasurement.SelectedPiCam.getImage != null)
				{
					return Math.Max(1, StartMeasurement.SelectedPiCam.getImage.Width);
				}
				return Math.Max(1, StartMeasurement.SelectedPiCam.width);
			}
			if (StartMeasurement.SelectedCamera != null)
			{
				if (StartMeasurement.SelectedCamera.getImage != null)
				{
					return Math.Max(1, StartMeasurement.SelectedCamera.getImage.Width);
				}
				if (StartMeasurement.SelectedCamera.camInfo != null)
				{
					return Math.Max(1, StartMeasurement.SelectedCamera.camInfo.width);
				}
			}
			return Math.Max(1, pBoxProfile.Width);
		}

		private void RefreshScaleFromCurrentSource()
		{
			int currentSourceWidth = GetCurrentSourceWidth();
			scale = (float)pBoxProfile.Width / (float)currentSourceWidth;
			imageScale = scale;
		}

		private void btnSaveReference_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(tbReferenceName.Text))
			{
				MessageBox.Show("Lütfen Referans İsmini Yazınız !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (string.IsNullOrEmpty(tbRefID.Text))
			{
				MessageBox.Show("Lütfen Referans ID Yazınız !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (string.IsNullOrEmpty(tbIndexNumber.Text))
			{
				MessageBox.Show("Lütfen Index Sırasını Yazınız !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (cbIsChild.Checked)
			{
				if (RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceID == tbRefID.Text) != null)
				{
					Reference reference = RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceID == tbRefID.Text);
					if (reference.referenceName == tbReferenceName.Text)
					{
						MessageBox.Show("Ana Program ile Alt Program isimleri aynı olamaz. Lütfen Değiştirin !!!", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						return;
					}
					reff.editedDate = DateTime.Now.ToLongDateString();
					reff.isChildReference = isChildReference;
					reff.referenceName = tbReferenceName.Text;
					reff.referenceID = tbRefID.Text;
					reff.createdDate = DateTime.Now.ToLongDateString();
					reff.editedDate = "-";
					reff.featureCount = reff.listFeatures.Count;
					reff.isChildReference = isChildReference;
					reff.indexNumber = tbIndexNumber.Text;
					if (reference.subReferences == null)
					{
						reference.subReferences = new List<Reference>();
						reference.subReferences.Add(reff);
						DahsBoardForm.dashBoardForm.cbSelectReference.Items.Add(reff.referenceName);
						reference.SaveConfigurations();
						MessageBox.Show("Referans Program Başarı ile Database'e Eklendi", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else if (reference.subReferences.First((Reference x) => x.referenceName == tbReferenceName.Text) == null)
					{
						reference.subReferences.Add(reff);
						DahsBoardForm.dashBoardForm.cbSelectReference.Items.Add(reff.referenceName);
						reference.SaveConfigurations();
						MessageBox.Show("Referans Program Başarı ile Database'e Eklendi", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else if (MessageBox.Show("Mevcut Alt Program Var, ÜZerine Yazılsın Mı ?", "BİLGİ", MessageBoxButtons.YesNo, MessageBoxIcon.Asterisk) == DialogResult.Yes)
					{
						reference.SaveConfigurations();
						MessageBox.Show("Referans Program Başarı ile Database'e Eklendi", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
				}
				else
				{
					MessageBox.Show(tbRefID.Text + " Numaralı Ana Program Bulunamadı !!!");
				}
				return;
			}
			if (RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceName == tbReferenceName.Text) != null && MessageBox.Show("Belirtmiş Olduğunuz Referans İsmi Database de Mevcut. Üzerine Kayıt edilsin mi ?", "UYARI", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
			{
				int index = RefDatabase.dataBase.listReferences.FindIndex((Reference x) => x.referenceName == tbReferenceName.Text);
				reff.editedDate = DateTime.Now.ToLongDateString();
				reff.isChildReference = isChildReference;
				int result = 0;
				if (int.TryParse(tbIndexNumber.Text, out result))
				{
					reff.indexNumber = result.ToString();
				}
				RefDatabase.dataBase.listReferences[index] = reff;
				reff.SaveConfigurations();
				MessageBox.Show("Referans Program Başarı ile Database'e Eklendi", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			if (RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceID == tbRefID.Text) != null && MessageBox.Show("Belirtmiş Olduğunuz Referans ID Database de Mevcut. Üzerine Kayıt Edilsin mi !", "UYARI", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
			{
				int index2 = RefDatabase.dataBase.listReferences.FindIndex((Reference x) => x.referenceName == tbReferenceName.Text);
				reff.editedDate = DateTime.Now.ToLongDateString();
				reff.isChildReference = isChildReference;
				int result2 = 0;
				if (int.TryParse(tbIndexNumber.Text, out result2))
				{
					reff.indexNumber = result2.ToString();
				}
				RefDatabase.dataBase.listReferences[index2] = reff;
				reff.SaveConfigurations();
				MessageBox.Show("Referans Program Başarı ile Database'e Eklendi", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				return;
			}
			try
			{
				reff.referenceName = tbReferenceName.Text;
				reff.referenceID = tbRefID.Text;
				reff.createdDate = DateTime.Now.ToLongDateString();
				reff.editedDate = "-";
				reff.featureCount = reff.listFeatures.Count;
				reff.isChildReference = isChildReference;
				int result3 = 0;
				if (int.TryParse(tbIndexNumber.Text, out result3))
				{
					reff.indexNumber = result3.ToString();
				}
				reff.SaveConfigurations();
				RefDatabase.dataBase.AddDatabase(reff);
				DahsBoardForm.dashBoardForm.cbSelectReference.Items.Add(reff.referenceName);
				MessageBox.Show("Referans Program Başarı ile Database'e Eklendi", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Kayıt Esnasında bir sorun oluştu \n" + ex.Message, "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		private void InsertReferenceToSQL()
		{
		}

		private void btnSelectRefPhoto_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.DefaultExt = "Jpg";
			openFileDialog.Filter = "Resim Dosyaları Jpeg (*.jpg)|*.JPG|All files (*.*)|*.*";
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			try
			{
				bmpRefPhoto = new Bitmap(openFileDialog.FileName);
				if (bmpRefPhoto != null)
				{
					pBoxModelImage.SizeMode = PictureBoxSizeMode.Zoom;
					pBoxModelImage.Image = bmpRefPhoto;
					pBoxModelImage.Refresh();
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void CalculateAngleAndLengthOfLine(Point p1, Point p2, out double angle, out double length)
		{
			angle = 0.0;
			length = 0.0;
			double num = Math.Abs(p2.X - p1.X);
			double num2 = Math.Abs(p2.Y - p1.Y);
			length = Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(num2, 2.0));
			angle = Math.Atan(num2 / num) * (180.0 / Math.PI);
			if (p2.Y < p1.Y && p1.X < p2.X)
			{
				angle *= -1.0;
			}
			else if (p1.X > p2.X && p2.Y < p1.Y)
			{
				angle *= -1.0;
			}
		}

		private void pBoxProfile_MouseClick(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				if (polygonSelectionEnable)
				{
					if (tempPoints == null)
					{
						tempPoints = new List<PointF>();
					}
					tempPoints.Add(new PointF(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale, ((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale));
				}
			}
			else if (e.Button == MouseButtons.Right)
			{
				if (tempPoints != null)
				{
					tempPoints.Clear();
				}
				SelectedRoi = null;
				SelectedCircleMarker = null;
			}
		}

		private void pBoxProfile_MouseDown(object sender, MouseEventArgs e)
		{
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
			}
		}

		private void pBoxProfile_MouseMove(object sender, MouseEventArgs e)
		{
			if (imageROISelection && e.Button == MouseButtons.Left)
			{
				imageROIWidth = e.X - pointImageROI.X;
				imageROIHeight = e.Y - pointImageROI.Y;
			}
		}

		private void pBoxProfile_MouseUp(object sender, MouseEventArgs e)
		{
		}

		private void btnSelectImageROI_Click(object sender, EventArgs e)
		{
			imageROISelection = !imageROISelection;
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

		public void UpdateImage4NewReference()
		{
			pBoxProfile.Invoke((MethodInvoker)(() =>
			{
				if (StartMeasurement.SelectedScanner != null)
				{
					if (StartMeasurement.SelectedScanner.getImage != null)
					{
						try
						{
							bmpImage = StartMeasurement.SelectedScanner.getImage.Clone().Resize(zoomScale * imageScale, Inter.Nearest).Bitmap;
						}
						catch (Exception ex)
						{
							MessageBox.Show(ex.Message);
						}
					}
				}
				else if (StartMeasurement.SelectedPiCam != null && StartMeasurement.SelectedPiCam.getImage != null)
				{
					try
					{
						bmpImage = StartMeasurement.SelectedPiCam.getImage.Clone().Resize(zoomScale * imageScale, Inter.Nearest).Bitmap;
					}
					catch (Exception ex2)
					{
						MessageBox.Show(ex2.Message);
					}
				}
			}));
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			Task.Run(() =>
			{
				UpdateImage4NewReference();
			});
		}

		private void btnRename_Click(object sender, EventArgs e)
		{
			if (!isRenamePending)
			{
				if (reff == null || string.IsNullOrWhiteSpace(reff.referenceID))
				{
					MessageBox.Show("Önce bir referans açın veya kaydedin.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					return;
				}
				tbReferenceName.ReadOnly = false;
				tbRefID.ReadOnly = false;
				tbReferenceName.Focus();
				tbReferenceName.SelectAll();
				btnRename.Text = "Kaydet";
				isRenamePending = true;
			}
			else
			{
				SaveRenamedReference();
			}
		}

		private void SaveRenamedReference()
		{
			string newName = tbReferenceName.Text.Trim();
			string newReferenceId = tbRefID.Text.Trim();
			string text = reff?.referenceName ?? "";
			string currentReferenceId = reff?.referenceID ?? "";
			if (string.IsNullOrWhiteSpace(newName))
			{
				MessageBox.Show("Referans ismi boş olamaz.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (string.IsNullOrWhiteSpace(newReferenceId))
			{
				MessageBox.Show("Referans ID boş olamaz.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
			{
				MessageBox.Show("Referans isminde geçersiz karakter var.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (RefDatabase.dataBase != null && RefDatabase.dataBase.listReferences.Any((Reference x) => x.referenceID != currentReferenceId && string.Equals(x.referenceName, newName, StringComparison.OrdinalIgnoreCase)))
			{
				MessageBox.Show("Bu isimde bir referans zaten var.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (RefDatabase.dataBase != null && RefDatabase.dataBase.listReferences.Any((Reference x) => x.referenceID != currentReferenceId && string.Equals(x.referenceID, newReferenceId, StringComparison.OrdinalIgnoreCase)))
			{
				MessageBox.Show("Bu ID'de bir referans zaten var.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			try
			{
				RenameReferenceDataFiles(text, newName);
				if (reff != null)
				{
					tbReferenceName.Text = newName;
					tbRefID.Text = newReferenceId;
					reff.referenceName = newName;
					reff.referenceID = newReferenceId;
					reff.editedDate = DateTime.Now.ToLongDateString();
					reff.SaveConfigurations();
				}
				if (DahsBoardForm.reff != null && DahsBoardForm.reff.referenceID == currentReferenceId)
				{
					DahsBoardForm.reff.referenceName = newName;
					DahsBoardForm.reff.referenceID = newReferenceId;
				}
				if (RefDatabase.dataBase != null)
				{
					int num = RefDatabase.dataBase.listReferences.FindIndex((Reference x) => x.referenceID == currentReferenceId);
					if (num >= 0)
					{
						RefDatabase.dataBase.listReferences[num].referenceName = newName;
						RefDatabase.dataBase.listReferences[num].referenceID = newReferenceId;
					}
				}
				if (DahsBoardForm.dashBoardForm != null)
				{
					ComboBox cbSelectReference = DahsBoardForm.dashBoardForm.cbSelectReference;
					int num2 = cbSelectReference.Items.IndexOf(text);
					if (num2 >= 0)
					{
						cbSelectReference.Items[num2] = newName;
						cbSelectReference.SelectedItem = newName;
					}
				}
				tbReferenceName.ReadOnly = true;
				tbRefID.ReadOnly = true;
				btnRename.Text = "Değiştir";
				isRenamePending = false;
				MessageBox.Show("Referans adı ve ID güncellendi.", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Referans güncellenirken hata oluştu.\n" + ex.Message, "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		private void RenameReferenceDataFiles(string oldName, string newName)
		{
			if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName) || oldName == newName || reff == null)
			{
				return;
			}
			foreach (Feature listFeature in reff.listFeatures)
			{
				if (listFeature.modelFinder != null && listFeature.modelFinder.Count > 0)
				{
					RenameIfExists(oldName + listFeature.modelFinder[0].name + ".MMF", newName + listFeature.modelFinder[0].name + ".MMF");
				}
				if (listFeature.patternMatcher != null)
				{
					RenameIfExists(oldName + listFeature.patternMatcher.name + ".MPAT", newName + listFeature.patternMatcher.name + ".MPAT");
				}
				if (listFeature.dataMatrix != null)
				{
					RenameIfExists(oldName + listFeature.dataMatrix.name + ".MCO", newName + listFeature.dataMatrix.name + ".MCO");
					RenameIfExists(oldName + listFeature.dataMatrix.name + ".QR", newName + listFeature.dataMatrix.name + ".QR");
				}
				if (listFeature.blobFinder != null)
				{
					RenameIfExists(oldName + listFeature.blobFinder.name + ".MBLOB", newName + listFeature.blobFinder.name + ".MBLOB");
				}
				if (listFeature.dataOCR != null)
				{
					RenameIfExists(oldName + listFeature.dataOCR.name + ".MFO", newName + listFeature.dataOCR.name + ".MFO");
				}
			}
		}

		private void RenameIfExists(string sourceFileName, string targetFileName)
		{
			string text = Path.Combine("Database", sourceFileName);
			string text2 = Path.Combine("Database", targetFileName);
			if (File.Exists(text))
			{
				if (File.Exists(text2))
				{
					throw new IOException(targetFileName + " dosyası zaten mevcut.");
				}
				File.Move(text, text2);
			}
		}

		private void NewReferenceForm_Load(object sender, EventArgs e)
		{
			toolTipSetButtons();
			btnRename.Text = "Değiştir";
			isRenamePending = false;
		}

		private void toolTipSetButtons()
		{
			// Araç ipuçları BuildToolTabs içinde, kutucuk adlarıyla birlikte veriliyor.
		}

		/// <summary>
		/// Dashboard ile aynı görünüm: koyu düğmeler (Raised + ince kenar), koyu giriş kutuları,
		/// yuvarlak köşeli kartlar ve başlıklı kart çerçevesi.
		/// </summary>
		private void PolishNewReference()
		{
			Color text = Color.FromArgb(222, 226, 232);
			foreach (Button b in new[] { btnRename, btnChangeIndex, btnReset, btnSelectRefPhoto, btnSaveReference, btnChadeCoordPlane })
			{
				b.UseVisualStyleBackColor = false;
				b.FlatStyle = FlatStyle.Flat;
				b.BackColor = Theme.Raised;
				b.ForeColor = text;
				b.FlatAppearance.BorderColor = Theme.RaisedHigh;
				b.FlatAppearance.MouseOverBackColor = Theme.RaisedHigh;
				b.FlatAppearance.MouseDownBackColor = Theme.RaisedHigh;
				b.Font = new Font("Segoe UI", b == btnSaveReference ? 12f : (b == btnChadeCoordPlane ? 12f : 9.75f), FontStyle.Regular, GraphicsUnit.Point);
				b.Cursor = Cursors.Hand;
				Rounded.Apply(b, Rounded.Button, Rounded.Fixed(Theme.RaisedHigh));
			}
			foreach (TextBox t in new[] { tbReferenceName, tbRefID, tbIndexNumber })
			{
				t.BorderStyle = BorderStyle.FixedSingle;
				t.BackColor = Theme.Sunken;
				t.ForeColor = text;
			}
			cbIsChild.ForeColor = text;
			Func<Control, Color?> card = Rounded.Fixed(Theme.Raised);
			Rounded.Apply(pBoxProfile, Rounded.Card, card);
			Rounded.Apply(pnlProg, Rounded.Card, card);
			Rounded.Apply(pBoxModelImage, Rounded.Small, card);
			Rounded.ApplyGroupBox(groupBox1, () => Theme.Raised);
		}

		// ---- Araç sekmeleri: düğmeler anlamlı gruplara ayrılır, sekmeyle açılır ----

		private static int lastToolTab;

		private readonly List<Button> toolTabButtons = new List<Button>();

		private readonly List<Panel> toolPages = new List<Panel>();

		private int currentToolTab = -1;

		private void BuildToolTabs()
		{
			// Araç alanı: Execute'un altına kadar, tam iki sıra kutucuk yüksekliğinde.
			// Üstte kalan yer görüntü kutusuna verilir.
			int x = panel1.Left;
			int width = btnExecute.Width;
			// Execute şimdilik gizli: kenar bulma aracı eklenince o aracın altına gelecek
			btnExecute.Visible = false;
			int bottom = btnExecute.Bottom;
			const int stripHeight = 30;
			const int hostHeight = 3 + 4 + 2 * (ToolTileHeight + 4) + 4 + 3;
			int top = bottom - hostHeight - 4 - stripHeight;
			pBoxProfile.Height = top - 6 - pBoxProfile.Top;

			var groups = new List<KeyValuePair<string, Control[][]>>
			{
				Group("Geometri",
					Tool(btnRoi, "ROI Ekle"),
					Tool(btnCircleMarker, "Daire İşaretle"),
					Tool(btnCreatePolygon, "Poligon Çiz"),
					Tool(btnSegment, "Doğru"),
					Tool(btnCreateCircle, "Çember"),
					Tool(btnIntersection, "Kesişim"),
					Tool(btnRegrMaxPoint, "Maks. Nokta"),
					Tool(btnRegrMinPoint, "Min. Nokta"),
					Tool(btnPntsToSegment, "Regresyon")),
				Group("Tanıma",
					Tool(MirrorButton(btnRoi, btnRoi_Click), "ROI Ekle"),
					Tool(btnPatternMatcher, "Desen Eşleme"),
					Tool(btnModelFinder, "Model Bul"),
					Tool(btnAddBlob, "Blob"),
					Tool(btnAddAnomaly, "Anomali"),
					Tool(btnAddDataMatrix, "Data Matrix"),
					Tool(btnAddOCR, "OCR"),
					Tool(btnMeasure, "Sonuç Ekle")),
				Group("3D / Lazer",
					Tool(btnSwitchLaser, "Lazer Aç/Kapa"),
					Tool(btnLaserAdjust, "Lazer Ayar"),
					Tool(bntAddLaserProfiler, "Lazer Profil"),
					Tool(btnChangeScanDir, "Tarama Yönü"),
					Tool(btnAdd3dScan, "3D Tarama"),
					Tool(btnCreatePlane, "Düzlem"),
					Tool(btnAddStereoTriangulation, "Stereo Üçgenleme")),
				Group("Akış / Çıktı",
					Tool(btnGetImageAllCameras, "Tüm Kameralar"),
					Tool(btnWait, "Bekleme"),
					Tool(btnAddCMD, "Komut Ekle"),
					Tool(btnAddSaveImage, "Bitmap Kaydet"),
					Tool(btnAddSendPosData, "Veri Gönder"),
					Tool(btnPrintOut, "Yazdır")),
				Group("Araçlar",
					Tool(btnMoveFeature, "Adım Taşı"),
					Tool(btnSaveImage, "İmajı Kaydet"),
					Tool(btnSwitchModel, "Canlı/Model"))
			};

			// Sonuç Ekle Geometri'den (pnlMetrology) çıktı: ana ekranın kilidi ona da uysun
			pnlMetrology.EnabledChanged += (s, e) => btnMeasure.Enabled = pnlMetrology.Enabled;
			btnMeasure.Enabled = pnlMetrology.Enabled;

			// Yazısı simgenin üstüne binmesin, adı altta
			btnAddSaveImage.Text = "";
			label6.Visible = false;
			panel1.Visible = false;

			Panel strip = new Panel
			{
				Location = new Point(x, top),
				Size = new Size(width, stripHeight),
				BackColor = BackColor
			};
			Panel host = new Panel
			{
				Location = new Point(x, top + stripHeight + 4),
				Size = new Size(width, bottom - (top + stripHeight + 4)),
				Padding = new Padding(3),
				BackColor = Theme.Surface
			};
			Rounded.Apply(host, Rounded.Card, Rounded.Fixed(Theme.RaisedHigh));

			int gap = 4;
			int tabWidth = (width - gap * (groups.Count - 1)) / groups.Count;
			for (int i = 0; i < groups.Count; i++)
			{
				int index = i;
				Button tab = new ToolTabButton
				{
					Text = groups[i].Key,
					FlatStyle = FlatStyle.Flat,
					Location = new Point(i * (tabWidth + gap), 0),
					Size = new Size(i == groups.Count - 1 ? width - i * (tabWidth + gap) : tabWidth, stripHeight),
					Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point),
					Cursor = Cursors.Hand,
					TabStop = false
				};
				tab.FlatAppearance.BorderSize = 0;
				tab.FlatAppearance.MouseOverBackColor = Theme.RaisedHigh;
				tab.FlatAppearance.MouseDownBackColor = Theme.RaisedHigh;
				tab.Click += (s, e) => SelectToolTab(index);
				Rounded.Apply(tab, Rounded.Button, null, Rounded.Corners.TopLeft | Rounded.Corners.TopRight);
				strip.Controls.Add(tab);
				toolTabButtons.Add(tab);

				// Geometri sayfası pnlMetrology'nin kendisi: ana ekran onu Enabled ile açıp kapatıyor
				Panel page = (i == 0) ? pnlMetrology : new Panel();
				if (page.Parent != null)
				{
					page.Parent.Controls.Remove(page);
				}
				page.BorderStyle = BorderStyle.None;
				page.BackColor = Theme.Surface;
				page.Dock = DockStyle.Fill;
				FlowLayoutPanel flow = new FlowLayoutPanel
				{
					Dock = DockStyle.Fill,
					Padding = new Padding(6, 4, 4, 4),
					BackColor = Theme.Surface,
					WrapContents = true
				};
				foreach (Control[] tool in groups[i].Value)
				{
					flow.Controls.Add(MakeToolTile((Button)tool[0], ((Label)tool[1]).Text));
				}
				page.Controls.Add(flow);
				page.Visible = false;
				host.Controls.Add(page);
				toolPages.Add(page);
			}

			Controls.Add(strip);
			Controls.Add(host);
			SelectToolTab(Math.Min(lastToolTab, groups.Count - 1));
		}

		/// <summary>Sekme düğmesi: odak ve "varsayılan düğme" çerçevesi çizmez.</summary>
		private sealed class ToolTabButton : Button
		{
			protected override bool ShowFocusCues => false;

			public override void NotifyDefault(bool value)
			{
				base.NotifyDefault(false);
			}
		}

		/// <summary>
		/// Bir aracın ikinci sekmedeki kopyası: aynı görünüm, tıklayınca asıl düğmenin işlevi çalışır;
		/// asıl düğmenin rengi (seçili/sarı) ve açık/kapalı durumu kopyaya da yansır.
		/// </summary>
		private Button MirrorButton(Button source, EventHandler onClick)
		{
			Button copy = new Button
			{
				Size = source.Size,
				FlatStyle = source.FlatStyle,
				BackgroundImage = source.BackgroundImage,
				BackgroundImageLayout = source.BackgroundImageLayout,
				Cursor = source.Cursor,
				TabStop = false
			};
			copy.FlatAppearance.BorderSize = source.FlatAppearance.BorderSize;
			copy.FlatAppearance.BorderColor = source.FlatAppearance.BorderColor;
			copy.FlatAppearance.MouseOverBackColor = source.FlatAppearance.MouseOverBackColor;
			copy.FlatAppearance.MouseDownBackColor = source.FlatAppearance.MouseDownBackColor;
			if (!source.UseVisualStyleBackColor)
			{
				copy.BackColor = source.BackColor;
			}
			// Asıl düğme başka sekmede gizli olabilir; PerformClick gizli düğmede çalışmaz,
			// bu yüzden asıl düğmenin işleyicisi doğrudan çağrılır (gönderen = asıl düğme).
			copy.Click += (s, e) =>
			{
				if (source.Enabled)
				{
					onClick(source, e);
				}
			};
			source.BackColorChanged += (s, e) => copy.BackColor = source.BackColor;
			source.EnabledChanged += (s, e) => copy.Enabled = source.Enabled;
			copy.Enabled = source.Enabled;
			DisabledLook.Attach(copy);
			return copy;
		}

		private static KeyValuePair<string, Control[][]> Group(string name, params Control[][] tools)
		{
			return new KeyValuePair<string, Control[][]>(name, tools);
		}

		private static Control[] Tool(Button button, string caption)
		{
			return new Control[] { button, new Label { Text = caption } };
		}

		/// <summary>Kutucuk ölçüleri: 46 px simge + iki satıra kadar ad.</summary>
		private const int ToolTileWidth = 72, ToolTileHeight = 76, ToolIconBox = 46;

		private Panel MakeToolTile(Button button, string caption)
		{
			Panel tile = new Panel
			{
				Size = new Size(ToolTileWidth, ToolTileHeight),
				Margin = new Padding(2),
				BackColor = Theme.Surface
			};
			if (button.Parent != null)
			{
				button.Parent.Controls.Remove(button);
			}
			// Büyük (60 px) simgeler kutucuğa sığsın; küçük anahtar düğmeleri olduğu gibi kalır
			if (button.Width > ToolIconBox || button.Height > ToolIconBox)
			{
				button.Size = new Size(ToolIconBox, ToolIconBox);
			}
			button.Anchor = AnchorStyles.None;
			button.Location = new Point((ToolTileWidth - button.Width) / 2, 2 + (ToolIconBox - button.Height) / 2);
			Label label = new Label
			{
				Text = caption,
				AutoSize = false,
				Location = new Point(0, ToolIconBox + 4),
				Size = new Size(ToolTileWidth, ToolTileHeight - ToolIconBox - 4),
				TextAlign = ContentAlignment.TopCenter,
				Font = new Font("Segoe UI", 8f),
				BackColor = Theme.Surface
			};
			EventHandler refresh = (s, e) => label.ForeColor = button.Enabled ? Color.White : Theme.MutedText;
			button.EnabledChanged += refresh;
			refresh(null, EventArgs.Empty);
			// Ad yazısına tıklamak da aracı çalıştırsın
			label.Click += (s, e) =>
			{
				if (button.Enabled)
				{
					button.PerformClick();
				}
			};
			toolTipButtons.SetToolTip(button, caption);
			toolTipButtons.SetToolTip(label, caption);
			tile.Controls.Add(button);
			tile.Controls.Add(label);
			return tile;
		}

		private void SelectToolTab(int index)
		{
			if (index < 0 || index >= toolPages.Count)
			{
				return;
			}
			currentToolTab = index;
			lastToolTab = index;
			for (int i = 0; i < toolPages.Count; i++)
			{
				bool selected = i == index;
				toolPages[i].Visible = selected;
				// Dashboard'daki Ölçüm Sonuçları / Program Adımları sekmeleriyle aynı
				Button tab = toolTabButtons[i];
				tab.BackColor = selected ? Theme.Accent : Theme.Raised;
				tab.ForeColor = selected ? Color.White : Theme.MutedText;
				tab.FlatAppearance.MouseOverBackColor = selected ? Theme.Accent : Theme.RaisedHigh;
				tab.FlatAppearance.MouseDownBackColor = tab.FlatAppearance.MouseOverBackColor;
				tab.Invalidate();
			}
		}

		private void PBoxProfile_MouseWheel(object sender, MouseEventArgs e)
		{
			if (!isModelScreenEnable)
			{
				zoomScale += (float)e.Delta * 0.004166667f;
				float num = (float)pBoxProfile.Width * zoomScale;
				float num2 = (float)pBoxProfile.Height * zoomScale;
				offsetX = ((float)pBoxProfile.Width - num) / 2f;
				offsetY = ((float)pBoxProfile.Height - num2) / 2f;
				if (zoomScale < 1f)
				{
					zoomScale = 1f;
					offsetX = 0f;
					offsetY = 0f;
					panOffsetX = 0f;
					panOffsetY = 0f;
				}
				if (panOffsetX > offsetX * -1f)
				{
					panOffsetX = offsetX * -1f;
				}
				else if (offsetX > panOffsetX)
				{
					panOffsetX = offsetX;
				}
				if (panOffsetY > offsetY * -1f)
				{
					panOffsetY = offsetY * -1f;
				}
				else if (offsetY > panOffsetY)
				{
					panOffsetY = offsetY;
				}
				return;
			}
			GraphicModel.zoomScale += (float)e.Delta * 0.004166667f;
			float num3 = (float)pBoxProfile.Width * GraphicModel.zoomScale;
			float num4 = (float)pBoxProfile.Height * GraphicModel.zoomScale;
			GraphicModel.offsetX = ((float)pBoxProfile.Width - num3) / 2f;
			GraphicModel.offsetY = ((float)pBoxProfile.Height - num4) / 2f;
			if (GraphicModel.zoomScale < 1f)
			{
				GraphicModel.zoomScale = 1f;
				GraphicModel.offsetX = 0f;
				GraphicModel.offsetY = 0f;
				GraphicModel.panOffsetX = 0f;
				GraphicModel.panOffsetY = 0f;
			}
			if (GraphicModel.panOffsetX > GraphicModel.offsetX * -1f)
			{
				GraphicModel.panOffsetX = GraphicModel.offsetX * -1f;
			}
			else if (GraphicModel.offsetX > GraphicModel.panOffsetX)
			{
				GraphicModel.panOffsetX = GraphicModel.offsetX;
			}
			if (GraphicModel.panOffsetY > GraphicModel.offsetY * -1f)
			{
				GraphicModel.panOffsetY = GraphicModel.offsetY * -1f;
			}
			else if (GraphicModel.offsetY > GraphicModel.panOffsetY)
			{
				GraphicModel.panOffsetY = GraphicModel.offsetY;
			}
			GraphicModel.graphicModel.Render();
		}

		private void PBoxProfile_MouseDown(object sender, MouseEventArgs e)
		{
			RefreshScaleFromCurrentSource();
			if (e.Button == MouseButtons.Middle)
			{
				panOn = true;
				if (!isModelScreenEnable)
				{
					panStartLocation = new Point((int)((float)e.Location.X - panOffsetX - offsetX), (int)((float)e.Location.Y - panOffsetY - offsetY));
				}
				else
				{
					panStartLocation = new Point((int)((float)e.Location.X - GraphicModel.panOffsetX - GraphicModel.offsetX), (int)((float)e.Location.Y - GraphicModel.panOffsetY - GraphicModel.offsetY));
				}
			}
			else
			{
				if (e.Button != MouseButtons.Left)
				{
					return;
				}
				if (isRectangleMarking)
				{
					roiStartPoint = new PointF(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale, ((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale);
					roiIsDrawing = true;
				}
				else if (isMeasRoiCreating)
				{
					if (roiDrawingStep == rectDrawingSteps.none)
					{
						measRoiStartPoint = new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale), (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale));
						roiDrawingStep = rectDrawingSteps.drawingRectangle;
					}
				}
				else if (isMeasCircleCreating)
				{
					if (circleDrawingStep == circleDrawingSteps.none)
					{
						measCircleCenterPoint = new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale), (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale));
						circleDrawingStep = circleDrawingSteps.drawingCircle;
					}
				}
				else if (isRoiPropertyOpenable)
				{
					RoiPropertyForm roiPropertyForm = new RoiPropertyForm(SelectedRoi);
					isRoiMovable = false;
					isRoiResizable = false;
					isRoiEditOn = false;
					roiPropertyForm.ShowDialog();
				}
				else if (isRoiMovable)
				{
					isRoiEditOn = true;
				}
				else if (isRoiResizable)
				{
					isRoiEditOn = true;
				}
				else if (isCircleMarkerMovable)
				{
					isCircleMarkerEditOn = true;
				}
				else if (isCircleMarkerResizable)
				{
					isCircleMarkerEditOn = true;
				}
				if (isCircleMarkerSelected)
				{
					if (SelectedCircleMarker != null)
					{
						SelectedCircleMarker.isMarkerSelected = true;
					}
				}
				else if (SelectedCircleMarker != null)
				{
					SelectedCircleMarker.isMarkerSelected = false;
				}
				if (isRoiDirectionChangable)
				{
					foreach (ROI listRoi in reff.ListRois)
					{
						listRoi.isRoiSelected = false;
					}
					if (SelectedRoi != null)
					{
						SelectedRoi.isRoiSelected = true;
					}
				}
				else
				{
					foreach (ROI listRoi2 in reff.ListRois)
					{
						listRoi2.isRoiSelected = false;
					}
				}
				moveRoiStartPoint = new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale), (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale));
				moveCircleMarkerStartPoint = new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale), (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale));
				isRoiMovable = false;
				isRoiResizable = false;
				isCircleMarkerMovable = false;
				isCircleMarkerResizable = false;
				isCircleMarkerSelected = false;
				isIntersectPointSelectable = false;
				isConstructedSegmentSelectable = false;
				isChildConstructedSegmentSelectable = false;
				isMinMaxPointSelectable = false;
				isLeftFallingEdgePointSelectable = false;
				isRightFallingEdgePointSelectable = false;
			}
		}

		private void PBoxProfile_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (isConstructedSegmentSelectable && e.Button == MouseButtons.Right)
			{
				return;
			}
			if (e.Button == MouseButtons.Right)
			{
				if (!isModelScreenEnable)
				{
					zoomScale = 1f;
					offsetX = 0f;
					offsetY = 0f;
					panOffsetX = 0f;
					panOffsetY = 0f;
					SelectedRoi = null;
					SelectedCircleMarker = null;
				}
				else
				{
					GraphicModel.zoomScale = 1f;
					GraphicModel.offsetX = 0f;
					GraphicModel.offsetY = 0f;
					GraphicModel.panOffsetX = 0f;
					GraphicModel.panOffsetY = 0f;
				}
			}
			if (!isRoiDirectionChangable)
			{
				_ = isConstructedSegmentSelectable;
			}
		}

		private void PBoxProfile_MouseUp(object sender, MouseEventArgs e)
		{
			panOn = false;
			if (isRectangleMarking)
			{
				roiIsDrawing = false;
				isCalculateShaftAxis = true;
			}
			else if (isMeasRoiCreating)
			{
				if (roiDrawingStep == rectDrawingSteps.drawingRectangle)
				{
					roiDrawingStep = rectDrawingSteps.none;
					isMeasRoiCreating = false;
					if (reff == null)
					{
						return;
					}
					SelectedRoi = new ROI(measRoiStartPoint, measRoiEndPoint, 0.0, measRoiHeight, scale);
					btnRoi.BackColor = Color.FromArgb(36, 36, 49);
				}
			}
			else if (isMeasCircleCreating && circleDrawingStep == circleDrawingSteps.drawingCircle)
			{
				circleDrawingStep = circleDrawingSteps.none;
				isMeasCircleCreating = false;
				if (reff == null)
				{
					return;
				}
				SelectedCircleMarker = new CircleMarker(measCircleCenterPoint, measCircleRadius, scale);
				btnCircleMarker.BackColor = Color.FromArgb(36, 36, 49);
			}
			isRoiEditOn = false;
			isCircleMarkerEditOn = false;
			isRoiMovable = false;
			isRoiResizable = false;
			isCircleMarkerMovable = false;
			isCircleMarkerResizable = false;
			isCircleMarkerSelected = false;
		}

		private void PBoxProfile_MouseHover(object sender, EventArgs e)
		{
			if (!isModelScreenEnable)
			{
				Cursor = Cursors.Cross;
			}
			else
			{
				Cursor = Cursors.Default;
			}
		}

		private void PBoxProfile_MouseLeave(object sender, EventArgs e)
		{
			if (!isModelScreenEnable)
			{
				Cursor = Cursors.Default;
			}
			else
			{
				Cursor = Cursors.Default;
			}
		}

		[HandleProcessCorruptedStateExceptions]
		private void PBoxProfile_MouseMove(object sender, MouseEventArgs e)
		{
			try
			{
				CheckMouseInRoiPosition(new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale), (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale)), e);
				CheckMouseInCirclePosition(new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale), (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale)), e);
				if (panOn)
				{
					if (!isModelScreenEnable)
					{
						panOffsetX = (float)(e.Location.X - panStartLocation.X) - offsetX;
						panOffsetY = (float)(e.Location.Y - panStartLocation.Y) - offsetY;
						if (panOffsetX > offsetX * -1f)
						{
							panOffsetX = offsetX * -1f;
						}
						else if (offsetX > panOffsetX)
						{
							panOffsetX = offsetX;
						}
						if (panOffsetY > offsetY * -1f)
						{
							panOffsetY = offsetY * -1f;
						}
						else if (offsetY > panOffsetY)
						{
							panOffsetY = offsetY;
						}
						return;
					}
					GraphicModel.panOffsetX = (float)(e.Location.X - panStartLocation.X) - GraphicModel.offsetX;
					GraphicModel.panOffsetY = (float)(e.Location.Y - panStartLocation.Y) - GraphicModel.offsetY;
					if (GraphicModel.panOffsetX > GraphicModel.offsetX * -1f)
					{
						GraphicModel.panOffsetX = GraphicModel.offsetX * -1f;
					}
					else if (GraphicModel.offsetX > GraphicModel.panOffsetX)
					{
						GraphicModel.panOffsetX = GraphicModel.offsetX;
					}
					if (GraphicModel.panOffsetY > GraphicModel.offsetY * -1f)
					{
						GraphicModel.panOffsetY = GraphicModel.offsetY * -1f;
					}
					else if (GraphicModel.offsetY > GraphicModel.panOffsetY)
					{
						GraphicModel.panOffsetY = GraphicModel.offsetY;
					}
					GraphicModel.graphicModel.Render();
				}
				else if (roiIsDrawing)
				{
					roiWidth = ((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale - roiStartPoint.X;
					roiHeight = ((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale - roiStartPoint.Y;
					roiShaftSelect = new Rectangle((int)roiStartPoint.X, (int)roiStartPoint.Y, (int)roiWidth, (int)roiHeight);
				}
				else if (isMeasRoiCreating)
				{
					if (roiDrawingStep == rectDrawingSteps.drawingRectangle)
					{
						measRoiWidth = ((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale - (float)measRoiStartPoint.X;
						measRoiHeight = ((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale - (float)measRoiStartPoint.Y;
						measRoiEndPoint = new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale), (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale));
					}
				}
				else if (isMeasCircleCreating)
				{
					if (circleDrawingStep == circleDrawingSteps.drawingCircle)
					{
						float num = Math.Abs(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale - (float)measCircleCenterPoint.X);
						float num2 = Math.Abs(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale - (float)measCircleCenterPoint.Y);
						measCircleRadius = (float)Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(num2, 2.0));
					}
				}
				else if (isRoiEditOn && isRoiMovable)
				{
					if (SelectedRoi != null)
					{
						SelectedRoi.setStartPoint = new Point(moveRoiStartPoint.X - (moveRoiStartPoint.X - (int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale)), moveRoiStartPoint.Y - (moveRoiStartPoint.Y - (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale)) - SelectedRoi.getRectWithoutScale.Height);
						SelectedRoi.setEndPoint = new Point(oldRectWidth + moveRoiStartPoint.X - (moveRoiStartPoint.X - (int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale)), moveRoiStartPoint.Y - (moveRoiStartPoint.Y - (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale)));
					}
				}
				else if (isCircleMarkerEditOn && isCircleMarkerMovable)
				{
					if (SelectedCircleMarker != null)
					{
						SelectedCircleMarker.setCenterPoint = new Point((int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale) + (int)SelectedCircleMarker.radius, (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale) - (int)SelectedCircleMarker.radius);
					}
				}
				else if (isRoiEditOn && isRoiResizable)
				{
					if (SelectedRoi != null)
					{
						SelectedRoi.setEndPoint = new Point(moveRoiStartPoint.X - (moveRoiStartPoint.X - (int)(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale)), moveRoiStartPoint.Y - (moveRoiStartPoint.Y - (int)(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale)));
						SelectedRoi.setRectHeight = SelectedRoi.getEndPoint.Y - SelectedRoi.getStartPoint.Y;
					}
				}
				else if (isCircleMarkerEditOn && isCircleMarkerResizable && SelectedCircleMarker != null)
				{
					float num3 = Math.Abs(((float)e.Location.X - offsetX) / zoomScale - panOffsetX / zoomScale - SelectedCircleMarker.centerPoint.X);
					Math.Abs(((float)e.Location.Y - offsetY) / zoomScale - panOffsetY / zoomScale - SelectedCircleMarker.centerPoint.Y);
					SelectedCircleMarker.radius = num3;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void pBoxProfile_Paint_1(object sender, PaintEventArgs e)
		{
			e.Graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
			e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
			e.Graphics.Clear(Color.Black);
			if (!isModelScreenEnable)
			{
				if (StartMeasurement.isLaserEnable)
				{
					StartMeasurement.isProfileExecuted.WaitOne(50);
					if (StartMeasurement.laserPoints != null && StartMeasurement.laserPoints.Count > 0)
					{
						PointF[] array = new PointF[StartMeasurement.laserPoints.Count];
						StartMeasurement.laserPoints.CopyTo(array);
						e.Graphics.TranslateTransform(pBoxProfile.Width / 2, pBoxProfile.Height / 2);
						for (int i = 0; i < array.Length; i++)
						{
							if (array[i].X != 0f && !float.IsInfinity(scale) && GraphicEngine.graphicEngine != null)
							{
								GraphicEngine.graphicEngine.DrawLaserPointsGDI(e.Graphics, array[i], scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height, Color.DodgerBlue);
							}
						}
						if (tempPoints != null && tempPoints.Count > 0)
						{
							GraphicEngine.graphicEngine.DrawPolygonGDI(e.Graphics, tempPoints.ToArray(), 1f, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
						}
						e.Graphics.ResetTransform();
					}
				}
				else if (StartMeasurement.SelectedScanner != null)
				{
					imageScale = (float)pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedScanner.width);
					using (Image<Gray, byte> image = StartMeasurement.SelectedScanner.getImage)
					{
						if (image != null && image.Bitmap != null)
						{
							e.Graphics.DrawImage(image.Resize(zoomScale * imageScale, Inter.Nearest).Bitmap, offsetX + panOffsetX, offsetY + panOffsetY);
						}
					}
				}
				else if (StartMeasurement.SelectedPiCam != null)
				{
					imageScale = (float)pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedPiCam.width);
					using (Image<Gray, byte> image2 = StartMeasurement.SelectedPiCam.getImage)
					{
						if (image2 != null && image2.Bitmap != null)
						{
							e.Graphics.DrawImage(image2.Resize(zoomScale * imageScale, Inter.Nearest).Bitmap, offsetX + panOffsetX, offsetY + panOffsetY);
						}
					}
				}
				else if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.camInfo != null)
				{
					// USB kamera (TIS): son alınan kare (Trig/HDR ya da Cam Live)
					imageScale = (float)pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedCamera.camInfo.width);
					Image<Gray, byte> camFrame = StartMeasurement.SelectedCamera.getImage;
					if (camFrame != null)
					{
						using (camFrame)
						using (Image<Gray, byte> scaled = camFrame.Resize(zoomScale * imageScale, Inter.Nearest))
						using (Bitmap bmp = scaled.ToBitmap())
						{
							e.Graphics.DrawImage(bmp, offsetX + panOffsetX, offsetY + panOffsetY);
						}
					}
				}
				if (drawPatternDefineCenterPoint && pat_def_search_x != 0.0 && pat_def_search_y != 0.0)
				{
					e.Graphics.TranslateTransform(pBoxProfile.Width / 2, pBoxProfile.Height / 2);
					if (GraphicEngine.graphicEngine != null)
					{
						GraphicEngine.graphicEngine.DrawCrossGDI(e.Graphics, new PointF((float)pat_def_search_x, (float)pat_def_search_y), scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
					}
					e.Graphics.ResetTransform();
				}
				if (roiDrawingStep == rectDrawingSteps.drawingRectangle)
				{
					e.Graphics.TranslateTransform(pBoxProfile.Width / 2, pBoxProfile.Height / 2);
					if (GraphicEngine.graphicEngine != null)
					{
						GraphicEngine.graphicEngine.DrawRectangleGDI(e.Graphics, measRoiStartPoint, measRoiWidth, measRoiHeight, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
					}
					e.Graphics.ResetTransform();
				}
				if (circleDrawingStep == circleDrawingSteps.drawingCircle)
				{
					e.Graphics.TranslateTransform(pBoxProfile.Width / 2, pBoxProfile.Height / 2);
					if (GraphicEngine.graphicEngine != null)
					{
						GraphicEngine.graphicEngine.DrawCircleMarkerGDI(e.Graphics, measCircleCenterPoint, measCircleRadius, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
					}
					e.Graphics.ResetTransform();
				}
				if (isRectangleMarking)
				{
					e.Graphics.TranslateTransform(pBoxProfile.Width / 2, pBoxProfile.Height / 2);
					GraphicEngine.graphicEngine.DrawRectangleGDI(e.Graphics, roiStartPoint, roiWidth, roiHeight, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
					e.Graphics.ResetTransform();
				}
				if (reff == null)
				{
					return;
				}
				if (SelectedRoi != null && !OriginReEditMode)
				{
					e.Graphics.TranslateTransform(pBoxProfile.Width / 2, pBoxProfile.Height / 2);
					ROI selectedRoi = SelectedRoi;
					if (selectedRoi != null)
					{
						if (GraphicEngine.graphicEngine == null)
						{
							return;
						}
						e.Graphics.DrawRectangle(new Pen(selectedRoi.getRoiColor), selectedRoi.getRectOnZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
						e.Graphics.DrawRectangle(Pens.DeepPink, selectedRoi.getTopLeftCornerOnZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
						e.Graphics.DrawRectangle(Pens.DeepPink, selectedRoi.getBottomRightCornerZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
						e.Graphics.DrawRectangle(Pens.DeepPink, selectedRoi.getMoveCornerBottomLeftZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
						e.Graphics.DrawRectangle(Pens.DeepPink, selectedRoi.getPropertyTopRightCornerOnZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
						DrawSearchPositionArrow(selectedRoi, e.Graphics, selectedRoi.getRoiColor);
						if (selectedRoi.angle != 0.0)
						{
							PointF centerPoint = selectedRoi.getCenterPoint(zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							e.Graphics.DrawLine(Pens.Yellow, centerPoint, getPointOnCoordinate(selectedRoi.getEndPoint));
							e.Graphics.DrawEllipse(Pens.Purple, centerPoint.X - 4f, centerPoint.Y - 4f, 8f, 8f);
							DrawRotatedRectangle(e.Graphics, selectedRoi);
						}
						if (selectedRoi.edgePoints != null && selectedRoi.edgePoints.Length >= 0)
						{
							for (int j = 0; j < selectedRoi.edgePoints.Length; j++)
							{
								GraphicEngine.graphicEngine.DrawSubEdgesGDI(e.Graphics, selectedRoi.edgePoints[j], scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							}
						}
						if (selectedRoi.segment != null || selectedRoi.joinedSegment != null)
						{
							if (selectedRoi.segment != null)
							{
								GraphicEngine.graphicEngine.DrawSegmentGDI(e.Graphics, selectedRoi.getSegmentStartPoint, selectedRoi.getSegmentEndPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							}
							else if (selectedRoi.joinedSegment != null)
							{
								GraphicEngine.graphicEngine.DrawSegmentGDI(e.Graphics, selectedRoi.joinedSegment.getStartPoint, selectedRoi.joinedSegment.getEndPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							}
						}
						else if (selectedRoi.circle != null || selectedRoi.joinedCircle != null)
						{
							if (!selectedRoi.isRelatedAnotherROI)
							{
								GraphicEngine.graphicEngine.DrawCircleGDI(e.Graphics, selectedRoi.circle.centerPoint, (int)selectedRoi.circle.radius, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							}
							else if (selectedRoi.joinedCircle != null)
							{
								GraphicEngine.graphicEngine.DrawCircleGDI(e.Graphics, selectedRoi.joinedCircle.centerPoint, (int)selectedRoi.joinedCircle.radius, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							}
							else
							{
								GraphicEngine.graphicEngine.DrawCircleGDI(e.Graphics, selectedRoi.circle.centerPoint, (int)selectedRoi.circle.radius, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							}
						}
						else if (selectedRoi.arc != null)
						{
							GraphicEngine.graphicEngine.DrawArcGDI(e.Graphics, selectedRoi.arc.centerPoint, (float)selectedRoi.arc.Radius, (float)selectedRoi.arc.startAngle, (float)selectedRoi.arc.endAngle, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
						}
						else if (selectedRoi.maxPoint != null)
						{
							GraphicEngine.graphicEngine.DrawIntersectPointGDI(e.Graphics, selectedRoi.maxPoint.point, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
						}
						else if (selectedRoi.minPoint != null)
						{
							GraphicEngine.graphicEngine.DrawIntersectPointGDI(e.Graphics, selectedRoi.minPoint.point, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
						}
						if (selectedRoi.intersectionPoint != null)
						{
							GraphicEngine.graphicEngine.DrawIntersectPointGDI(e.Graphics, selectedRoi.intersectionPoint.point, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
						}
						if (selectedRoi.intersectionPoint2 != null)
						{
							GraphicEngine.graphicEngine.DrawIntersectPointGDI(e.Graphics, selectedRoi.intersectionPoint2.point, scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
						}
						if (selectedRoi.modFinder != null && selectedRoi.modFinder.models != null)
						{
							float num = 1f;
							if (StartMeasurement.SelectedScanner != null)
							{
								num = (float)pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedScanner.width);
							}
							else if (StartMeasurement.SelectedPiCam != null)
							{
								num = (float)pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedPiCam.width);
							}
							for (int k = 0; k < selectedRoi.modFinder.models.Length; k++)
							{
								if (selectedRoi.modFinder.models[k].radius != 0.0)
								{
									GraphicEngine.graphicEngine.DrawCircleGDI(e.Graphics, selectedRoi.modFinder.models[k].getPointF, (int)selectedRoi.modFinder.models[k].radius, num, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
								}
								if (selectedRoi.modFinder.models[k].chain_x != null && selectedRoi.modFinder.models[k].chain_y != null)
								{
									for (int l = 0; l < selectedRoi.modFinder.models[k].chain_x.Length; l++)
									{
										GraphicEngine.graphicEngine.DrawIntersectPointGDI(e.Graphics, new PointF((float)selectedRoi.modFinder.models[k].chain_x[l], (float)selectedRoi.modFinder.models[k].chain_y[l]), num, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
									}
								}
								GraphicEngine.graphicEngine.DrawCrossGDI(e.Graphics, selectedRoi.modFinder.models[k].getPointF, 30, Color.LimeGreen, num, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
							}
						}
					}
					e.Graphics.ResetTransform();
				}
				if (SelectedCircleMarker == null || GraphicEngine.graphicEngine == null)
				{
					return;
				}
				e.Graphics.TranslateTransform(pBoxProfile.Width / 2, pBoxProfile.Height / 2);
				if (SelectedCircleMarker.subEdgePoints != null)
				{
					float num2 = 1f;
					if (StartMeasurement.SelectedScanner != null)
					{
						num2 = (float)pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedScanner.width);
					}
					else if (StartMeasurement.SelectedPiCam != null)
					{
						num2 = (float)pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedPiCam.width);
					}
					for (int m = 0; m < SelectedCircleMarker.subEdgePoints.Length; m++)
					{
						GraphicEngine.graphicEngine.DrawModelPointsGDI(e.Graphics, SelectedCircleMarker.subEdgePoints[m], num2, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
					}
				}
				e.Graphics.DrawEllipse(new Pen(SelectedCircleMarker.getColor), (float)(SelectedCircleMarker.getBoundaryRect.Left - pBoxProfile.Width / 2) * zoomScale + panOffsetX, (float)(SelectedCircleMarker.getBoundaryRect.Top - pBoxProfile.Height / 2) * zoomScale + panOffsetY, (float)SelectedCircleMarker.getBoundaryRect.Width * zoomScale, (float)SelectedCircleMarker.getBoundaryRect.Width * zoomScale);
				e.Graphics.DrawRectangle(Pens.DeepPink, SelectedCircleMarker.getTopLeftCornerOnZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
				e.Graphics.DrawRectangle(Pens.DeepPink, SelectedCircleMarker.getBottomRightCornerZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
				e.Graphics.DrawRectangle(Pens.DeepPink, SelectedCircleMarker.getMoveCornerBottomLeftZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
				e.Graphics.DrawRectangle(Pens.DeepPink, SelectedCircleMarker.getPropertyTopRightCornerOnZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height));
				e.Graphics.ResetTransform();
			}
			else
			{
				e.Graphics.DrawImage(GraphicModel.graphicModel.getBitmap, 0, 0);
			}
		}

		public PointF getPointOnCoordinate(PointF pnt)
		{
			return new PointF((pnt.X - (float)(pBoxProfile.Width / 2)) * zoomScale + panOffsetX, (pnt.Y - (float)(pBoxProfile.Height / 2)) * zoomScale + panOffsetY);
		}

		private void DrawRotatedRectangle(Graphics gr, ROI roi)
		{
			PointF centerPoint = roi.getCenterPoint(zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height);
			float num = roi.getPropertyTopRightCornerOnZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height).X + 4;
			float num2 = roi.getPropertyTopRightCornerOnZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height).Y + 4;
			PointF pnt = new PointF(num, num2);
			float num3 = roi.getMoveCornerBottomLeftZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height).X + 4;
			float num4 = roi.getMoveCornerBottomLeftZoomPan(scale, zoomScale, panOffsetX, panOffsetY, pBoxProfile.Width, pBoxProfile.Height).Y + 4;
			PointF pnt2 = new PointF(num3, num4);
			PointF pointF = Math3D.RotateAroundPoint(getPointOnCoordinate(roi.getStartPoint), centerPoint, roi.angle * 0.0174532925);
			PointF pointF2 = Math3D.RotateAroundPoint(pnt, centerPoint, roi.angle * 0.0174532925);
			PointF pointF3 = Math3D.RotateAroundPoint(pnt2, centerPoint, roi.angle * 0.0174532925);
			PointF pointF4 = Math3D.RotateAroundPoint(getPointOnCoordinate(roi.getEndPoint), centerPoint, roi.angle * 0.0174532925);
			gr.DrawLine(Pens.Red, pointF, pointF2);
			gr.DrawLine(Pens.Red, pointF2, pointF4);
			gr.DrawLine(Pens.Red, pointF4, pointF3);
			gr.DrawLine(Pens.Red, pointF3, pointF);
		}

		private void DrawSearchPositionArrow(ROI roi, Graphics gr, Color clr)
		{
			if (roi.SearchDirection == SearchDirectionEnum.Horizontal)
			{
				using (Pen pen = new Pen(clr))
				{
					using (GraphicsPath graphicsPath = new GraphicsPath())
					{
						graphicsPath.AddLine(-5, 0, 0, 10);
						graphicsPath.AddLine(0, 10, 5, 0);
						pen.CustomEndCap = new CustomLineCap(null, graphicsPath);
						gr.DrawLine(pen, (float)(roi.getRectWithoutScale.X + roi.getRectWithoutScale.Width - pBoxProfile.Width / 2) * zoomScale + panOffsetX, (float)(roi.getRectWithoutScale.Y - pBoxProfile.Height / 2) * zoomScale + panOffsetY, (float)(roi.getRectWithoutScale.X + roi.getRectWithoutScale.Width - pBoxProfile.Width / 2) * zoomScale + panOffsetX, (float)(roi.getRectWithoutScale.Y + roi.getRectWithoutScale.Height - pBoxProfile.Height / 2) * zoomScale + panOffsetY - 10f - 4f);
						gr.DrawLine(pen, (float)(roi.getRectWithoutScale.X - pBoxProfile.Width / 2) * zoomScale + panOffsetX, (float)(roi.getRectWithoutScale.Y - pBoxProfile.Height / 2) * zoomScale + panOffsetY, (float)(roi.getRectWithoutScale.X - pBoxProfile.Width / 2) * zoomScale + panOffsetX, (float)(roi.getRectWithoutScale.Y + roi.getRectWithoutScale.Height - pBoxProfile.Height / 2) * zoomScale + panOffsetY - 10f - 4f);
						return;
					}
				}
			}
			if (roi.SearchDirection != SearchDirectionEnum.Vertical)
			{
				return;
			}
			using (Pen pen2 = new Pen(clr))
			{
				using (GraphicsPath graphicsPath2 = new GraphicsPath())
				{
					graphicsPath2.AddLine(-5, 0, 0, 10);
					graphicsPath2.AddLine(0, 10, 5, 0);
					pen2.CustomEndCap = new CustomLineCap(null, graphicsPath2);
					gr.DrawLine(pen2, (float)(roi.getRectWithoutScale.X - pBoxProfile.Width / 2) * zoomScale + panOffsetX, (float)(roi.getRectWithoutScale.Y - pBoxProfile.Height / 2) * zoomScale + panOffsetY, (float)(roi.getRectWithoutScale.X + roi.getRectWithoutScale.Width - pBoxProfile.Width / 2) * zoomScale + panOffsetX - 10f - 4f, (float)(roi.getRectWithoutScale.Y - pBoxProfile.Height / 2) * zoomScale + panOffsetY);
					gr.DrawLine(pen2, (float)(roi.getRectWithoutScale.X - pBoxProfile.Width / 2) * zoomScale + panOffsetX, (float)(roi.getRectWithoutScale.Y + roi.getRectWithoutScale.Height - pBoxProfile.Height / 2) * zoomScale + panOffsetY, (float)(roi.getRectWithoutScale.X + roi.getRectWithoutScale.Width - pBoxProfile.Width / 2) * zoomScale + panOffsetX - 10f - 4f, (float)(roi.getRectWithoutScale.Y + roi.getRectWithoutScale.Height - pBoxProfile.Height / 2) * zoomScale + panOffsetY);
				}
			}
		}

		private void btnNext_Click(object sender, EventArgs e)
		{
			reff.originPoint = measuredOriginPoint;
			reff.originMarkerPoints = listSpherePoints.ToArray();
			reff.originMarkerCenterPoint = circleMarkerCenterPoint;
			reff.originMarkerRadius = circleMarkerRadius;
			reff.shaftCenterPoint = shaftMeasuredCenterPoint;
			reff.ShaftStartPoint = tempRoiStartPoint;
			reff.shaftMarkerWidth = roiWidth / scale;
			reff.shaftMarkerHeight = roiHeight / scale;
			if (!OriginReEditMode && featureOrigin == null)
			{
				featureOrigin = new FormFeature();
				AddPanelToForms(featureOrigin);
			}
			pnlMetrology.Enabled = true;
			isRectangleMarking = false;
			isSphereMarking = false;
			Measure.isCircleMarkerCreated = false;
			OriginReEditMode = false;
		}

		public void ClearProgramStepForms()
		{
			foreach (Form item in listProgramStepsForms.ToList())
			{
				if (item != null && !item.IsDisposed)
				{
					item.Dispose();
				}
			}
			listProgramStepsForms.Clear();
			foreach (Control item2 in pnlProg.Controls.OfType<Control>().ToList())
			{
				item2.Dispose();
			}
			pnlProg.Controls.Clear();
			panelProgVerticalOffset = 1;
			featureOrigin = null;
		}

		public void AddPanelToForms(Form step, bool autoScrolDown = false)
		{
			if (InsertAfterEnabled && SelectedFeature != null)
			{
				int num = reff.listFeatures.FindIndex((Feature x) => x.Name == SelectedFeature.Name);
				if (num != -1 && reff.listFeatures.Count > num + 1)
				{
					Feature item = reff.listFeatures.Last();
					reff.listFeatures.Insert(num + 1, item);
					reff.listFeatures.RemoveAt(reff.listFeatures.Count - 1);
					btnInsertAfter.BackColor = Color.FromKnownColor(KnownColor.Transparent);
					InsertAfterEnabled = false;
					ReSortingControls();
					DeSelectOthers();
					SelectedFeature = null;
					return;
				}
			}
			step.TopLevel = false;
			pnlProg.Invoke((MethodInvoker)(() =>
			{
				PlaceStepAtEnd(step);
			}));
			step.Invoke((MethodInvoker)(() =>
			{
				step.Show();
			}));
			listProgramStepsForms.Add(step);
			if (autoScrolDown)
			{
				pnlProg.AutoScrollPosition = new Point(0, pnlProg.VerticalScroll.Maximum);
			}
		}

		private void ReCreateForms(Form form)
		{
			form.TopLevel = false;
			pnlProg.Invoke((MethodInvoker)(() =>
			{
				PlaceStepAtEnd(form);
			}));
			form.Invoke((MethodInvoker)(() =>
			{
				form.Show();
			}));
		}

		// Puts a program step row directly below the lowest row already in the panel.
		// Positions come from the rows themselves (same scroll coordinates), so a stale
		// panelProgVerticalOffset or scroll value can no longer stack rows on top of each other.
		private void PlaceStepAtEnd(Form step)
		{
			int top = 1 + pnlProg.AutoScrollPosition.Y;
			foreach (Control control in pnlProg.Controls)
			{
				if (control is Form && control != step && !control.IsDisposed)
				{
					top = Math.Max(top, control.Top + 72);
				}
			}
			step.Location = new Point(-50, top);
			if (!pnlProg.Controls.Contains(step))
			{
				pnlProg.Controls.Add(step);
			}
			step.Location = new Point(-50, top);
			panelProgVerticalOffset = top - pnlProg.AutoScrollPosition.Y + 72;
		}

		private void ReSortingControls()
		{
			ClearProgramStepForms();
			foreach (Feature listFeature in reff.listFeatures)
			{
				switch (listFeature.Type)
				{
				case FeatureType.position:
					newReferenceForm.ReCreateForms((FormPosition)listFeature);
					break;
				case FeatureType.model_finder:
					newReferenceForm.ReCreateForms((FormModel)listFeature);
					break;
				case FeatureType.cmd:
					newReferenceForm.ReCreateForms((FormCMD)listFeature);
					break;
				case FeatureType.pnts_segment:
					newReferenceForm.ReCreateForms((FormPointsToRegression)listFeature);
					break;
				case FeatureType.intersection:
					newReferenceForm.ReCreateForms((FormIntersection)listFeature);
					break;
				case FeatureType.Measurement:
					newReferenceForm.ReCreateForms((FormMeas)listFeature);
					break;
				case FeatureType.Wait:
					newReferenceForm.ReCreateForms((FormWait)listFeature);
					break;
				case FeatureType.plane3d:
					newReferenceForm.ReCreateForms((FormPlane)listFeature);
					break;
				case FeatureType.leveling:
					newReferenceForm.ReCreateForms((FormCreateLeveling)listFeature);
					break;
				case FeatureType.circle:
					newReferenceForm.ReCreateForms((FormCircle)listFeature);
					break;
				case FeatureType.segment:
					newReferenceForm.ReCreateForms((FormSegment)listFeature);
					break;
				case FeatureType.pattern_matcher:
					newReferenceForm.ReCreateForms((FormPattern)listFeature);
					break;
				case FeatureType.data_matrix:
					newReferenceForm.ReCreateForms((FormDataMatrix)listFeature);
					break;
				case FeatureType.anomaly_detector:
					newReferenceForm.ReCreateForms((FormAnomaly)listFeature);
					break;
				case FeatureType.laser_profiler:
					newReferenceForm.ReCreateForms((FormLaserProfiler)listFeature);
					break;
				case FeatureType.stereo_triangulation:
					newReferenceForm.ReCreateForms((FormStereoTriangulation)listFeature);
					break;
				case FeatureType.data_export:
					newReferenceForm.ReCreateForms((FormDataExport)listFeature);
					break;
				case FeatureType.save_image:
					newReferenceForm.ReCreateForms((FormSaveImage)listFeature);
					break;
				case FeatureType.blob_finder:
					newReferenceForm.ReCreateForms((FormBlob)listFeature);
					break;
				case FeatureType.data_ocr:
					newReferenceForm.ReCreateForms((FormDataOCR)listFeature);
					break;
				case FeatureType.printOut:
					newReferenceForm.ReCreateForms((FormPrintOut)listFeature);
					break;
				case FeatureType.triggerAll:
					newReferenceForm.ReCreateForms((FormTriggerAll)listFeature);
					break;
				case FeatureType.scan_3d:
					newReferenceForm.ReCreateForms((FormScan3D)listFeature);
					break;
				}
			}
		}

		public void DeSelectOthers()
		{
			foreach (Control control in pnlProg.Controls)
			{
				if (control.GetType() == typeof(FormPointsToRegression))
				{
					((FormPointsToRegression)control).selected = false;
				}
				else if (control.GetType() == typeof(FormIntersection))
				{
					((FormIntersection)control).selected = false;
				}
				else if (control.GetType() == typeof(FormCMD))
				{
					((FormCMD)control).selected = false;
				}
				else if (control.GetType() == typeof(FormMeas))
				{
					((FormMeas)control).selected = false;
				}
				else if (control.GetType() == typeof(FormModel))
				{
					((FormModel)control).selected = false;
				}
				else if (control.GetType() == typeof(FormWait))
				{
					((FormWait)control).selected = false;
				}
				else if (control.GetType() == typeof(FormPattern))
				{
					((FormPattern)control).selected = false;
				}
				else if (control.GetType() == typeof(FormDataMatrix))
				{
					((FormDataMatrix)control).selected = false;
				}
				else if (control.GetType() == typeof(FormLaserProfiler))
				{
					((FormLaserProfiler)control).selected = false;
				}
				else if (control.GetType() == typeof(FormStereoTriangulation))
				{
					((FormStereoTriangulation)control).selected = false;
				}
				else if (control.GetType() == typeof(FormSaveImage))
				{
					((FormSaveImage)control).selected = false;
				}
				else if (control.GetType() == typeof(FormDataExport))
				{
					((FormDataExport)control).selected = false;
				}
				else if (control.GetType() == typeof(FormAnomaly))
				{
					((FormAnomaly)control).selected = false;
				}
				else if (control.GetType() == typeof(FormSegment))
				{
					((FormSegment)control).selected = false;
				}
				else if (control.GetType() == typeof(FormCircle))
				{
					((FormCircle)control).selected = false;
				}
				else if (control.GetType() == typeof(FormCreateLeveling))
				{
					((FormCreateLeveling)control).selected = false;
				}
				else if (control.GetType() == typeof(FormPlane))
				{
					((FormPlane)control).selected = false;
				}
				else if (control.GetType() == typeof(FormPosition))
				{
					((FormPosition)control).selected = false;
				}
			}
		}

		private void btnRoi_Click(object sender, EventArgs e)
		{
			if (!isMeasRoiCreating)
			{
				isMeasRoiCreating = true;
				btnRoi.BackColor = Color.LightYellow;
			}
			else
			{
				isMeasRoiCreating = false;
				btnRoi.BackColor = Color.FromKnownColor(KnownColor.Control);
			}
		}

		private void btnExecute_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedPiCam == null || StartMeasurement.SelectedPiCam.getImage == null || SelectedRoi == null)
			{
				return;
			}
			meas.ExecuteRoi(ref SelectedRoi);
			List<Feature> list = reff.listFeatures.FindAll((Feature x) => x.pntsToRegression != null);
			if (list == null || list.Count <= 0)
			{
				return;
			}
			Feature feature = list.First((Feature x) => x.pntsToRegression.roi == SelectedRoi);
			if (feature != null)
			{
				PointF[] array = feature.pntsToRegression.roi.edgePoints.ToArray();
				if (array != null && array.Length != 0)
				{
					feature.pntsToRegression.points = array;
					feature.pntsToRegression.CreateGeometry(feature.pntsToRegression.objGeometry.GetType().Name);
				}
			}
		}

		private void UpdateAllFormFeatures()
		{
			foreach (Form control in pnlProg.Controls)
			{
				_ = control;
			}
		}

		private void btnConstruct_Click(object sender, EventArgs e)
		{
			ConstructionSelectForm constructionSelectForm = new ConstructionSelectForm(SelectedRoi);
			constructionSelectForm.Show();
			constructionSelectForm.TopLevel = true;
		}

		private void btnMeasure_Click(object sender, EventArgs e)
		{
			MeasurementForm measurementForm = new MeasurementForm();
			measurementForm.Show();
			measurementForm.TopLevel = true;
		}

		private void btnReset_Click(object sender, EventArgs e)
		{
			if (newReferenceForm.reff.listFeatures.Count > 0 && MessageBox.Show("Var Olan Referans Programı Silmek İstediğinizden Emin misiniz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				newReferenceForm.reff = new Reference();
				if (GraphicModel.graphicModel.modelInfo != null)
				{
					GraphicModel.graphicModel.modelInfo = new GraphicModel.ModelInfo();
					reff.modelInfo = GraphicModel.graphicModel.modelInfo;
				}
				ROI.Counter = 0;
				newReferenceForm.ClearProgramStepForms();
				tbReferenceName.ReadOnly = false;
				tbRefID.ReadOnly = false;
				btnRename.Text = "Değiştir";
				isRenamePending = false;
				btnSaveReference.Text = "<< DataBase'e Ekle >>";
			}
		}

		private void btnSqlTest_Click(object sender, EventArgs e)
		{
		}

		private void btnRelateResults_Click(object sender, EventArgs e)
		{
			_ = reff;
		}

		private void btnSegmentOffset_Click(object sender, EventArgs e)
		{
			FormCMD formCMD = new FormCMD();
			CMD cmd = new CMD();
			formCMD.cmd = cmd;
			formCMD.Type = FeatureType.cmd;
			formCMD.Name = "CMD " + CounterFormCMD;
			formCMD.index = CounterFormCMD;
			CounterFormCMD++;
			formCMD.lblFeatureName.Text = formCMD.Name;
			reff.listFeatures.Add(formCMD.getFeature);
			AddPanelToForms(formCMD, autoScrolDown: true);
		}

		private void cbIsChild_CheckedChanged(object sender, EventArgs e)
		{
			isChildReference = cbIsChild.Checked;
		}

		private void btnChangeIndex_Click(object sender, EventArgs e)
		{
		}

		private void btnSaveImage_Click(object sender, EventArgs e)
		{
			// PiCam yoksa USB kamera (TIS) görüntüsü kaydedilir; ikisi de yoksa kaydedildi denmez
			Image<Gray, byte> image = StartMeasurement.SelectedPiCam?.getImage ?? StartMeasurement.SelectedCamera?.getImage;
			if (image == null)
			{
				MessageBox.Show("Kaydedilecek görüntü yok. Önce kameradan görüntü alın (DashBoard > Trig ya da Cam Live).");
				return;
			}
			using (image)
			{
				SaveFileDialog saveFileDialog = new SaveFileDialog();
				saveFileDialog.Filter = "Bitmap (*.bmp)|*.bmp";
				saveFileDialog.DefaultExt = "bmp";
				if (saveFileDialog.ShowDialog() != DialogResult.OK)
				{
					return;
				}
				try
				{
					string file = saveFileDialog.FileName;
					if (!file.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
					{
						file += ".bmp";
					}
					image.Save(file);
					MessageBox.Show("Imaj Başarılı bir şekilde kayıt edildi !");
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}

		private void btnGoPos_Click(object sender, EventArgs e)
		{
			FormPosition formPosition = new FormPosition();
			formPosition.position = new Position();
			formPosition.position.xPosition = StartMeasurement.xScaleValue;
			formPosition.position.yPosition = StartMeasurement.yScaleValue;
			formPosition.position.zPosition = StartMeasurement.zScaleValue;
			formPosition.Type = FeatureType.position;
			formPosition.Name = "POS " + CounterFormPosition;
			formPosition.index = CounterFormPosition;
			CounterFormPosition++;
			formPosition.lblPosX.Text = formPosition.position.xPosition.ToString();
			formPosition.lblPosZ.Text = formPosition.position.zPosition.ToString();
			formPosition.lblPosY.Text = formPosition.position.yPosition.ToString();
			formPosition.lblFeatureName.Text = formPosition.Name;
			AddPanelToForms(formPosition);
			reff.listFeatures.Add(formPosition.getFeature);
		}

		private void btnPntsToSegment_Click(object sender, EventArgs e)
		{
			FormPointsToRegression formPointsToRegression = new FormPointsToRegression();
			formPointsToRegression.Type = FeatureType.pnts_segment;
			formPointsToRegression.Name = "REGR " + CounterFormPntsSegment;
			formPointsToRegression.index = CounterFormPntsSegment;
			CounterFormPntsSegment++;
			formPointsToRegression.pntsToRegression = new PointsToRegression();
			formPointsToRegression.lblFeatureName.Text = formPointsToRegression.Name;
			reff.listFeatures.Add(formPointsToRegression.getFeature);
			AddPanelToForms(formPointsToRegression);
		}

		private void pnlProg_DoubleClick(object sender, EventArgs e)
		{
			MessageBox.Show("Merhaba Dünya");
		}

		private void btnSwitchLaser_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.isLaserEnable)
			{
				btnSwitchLaser.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			else
			{
				btnSwitchLaser.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
		}

		private void btnLaserAdjust_Click(object sender, EventArgs e)
		{
			if (adj == null)
			{
				adj = new MilAdjustForm();
				adj.ShowDialog();
			}
			else
			{
				adj.ShowDialog();
			}
		}

		private void btnMoveFeature_Click(object sender, EventArgs e)
		{
			FormMoveFeature formMoveFeature = ((DahsBoardForm.reff == null) ? new FormMoveFeature(reff.listFeatures) : new FormMoveFeature(DahsBoardForm.reff.listFeatures));
			formMoveFeature.ShowDialog();
		}

		private void btnSwitchModel_Click(object sender, EventArgs e)
		{
			if (!isModelScreenEnable)
			{
				btnSwitchModel.BackgroundImage = Resources.switch_on_32px;
				isModelScreenEnable = true;
				pBoxProfile.MouseMove += GraphicModel.graphicModel.pBox_MouseMove;
				pBoxProfile.MouseDown += GraphicModel.graphicModel.pBox_MouseDown;
			}
			else
			{
				btnSwitchModel.BackgroundImage = Resources.switch_off_32px;
				isModelScreenEnable = false;
				pBoxProfile.MouseMove -= GraphicModel.graphicModel.pBox_MouseMove;
				pBoxProfile.MouseDown -= GraphicModel.graphicModel.pBox_MouseDown;
			}
		}

		private void btnModelTest_Click(object sender, EventArgs e)
		{
			FormModelScreenTest formModelScreenTest = new FormModelScreenTest();
			formModelScreenTest.TopMost = true;
			formModelScreenTest.Show();
		}

		private void btnIntersection_Click(object sender, EventArgs e)
		{
			if (isModelScreenEnable)
			{
				GraphicModel.Intersection intersection = GraphicModel.graphicModel.CreateIntersection();
				if (intersection != null)
				{
					FormIntersection formIntersection = new FormIntersection();
					formIntersection.Type = FeatureType.intersection;
					formIntersection.Name = "INTRSCTN " + CounterFormIntersection;
					formIntersection.index = CounterFormIntersection;
					CounterFormIntersection++;
					formIntersection.intersection = intersection;
					formIntersection.lblFeatureName.Text = formIntersection.Name;
					reff.listFeatures.Add(formIntersection.getFeature);
					AddPanelToForms(formIntersection);
				}
			}
		}

		private void btnWait_Click(object sender, EventArgs e)
		{
			FormWait formWait = new FormWait();
			formWait.Type = FeatureType.Wait;
			formWait.Name = "WAIT " + CounterFormWait;
			formWait.index = CounterFormWait;
			CounterFormWait++;
			formWait.waitValue = new Wait();
			formWait.lblFeatureName.Text = formWait.Name;
			reff.listFeatures.Add(formWait.getFeature);
			AddPanelToForms(formWait, autoScrolDown: true);
		}

		private void btnChadeCoordPlane_Click(object sender, EventArgs e)
		{
			if (coordPlane == enumCoordinatePlane.XZ)
			{
				coordPlane = enumCoordinatePlane.XY;
				btnChadeCoordPlane.Text = "XY";
			}
			else
			{
				coordPlane = enumCoordinatePlane.XZ;
				btnChadeCoordPlane.Text = "XZ";
			}
		}

		private void btnCreatePolygon_Click(object sender, EventArgs e)
		{
			if (polygonSelectionEnable)
			{
				polygonSelectionEnable = false;
				btnCreatePolygon.BackColor = Color.FromKnownColor(KnownColor.Transparent);
			}
			else
			{
				polygonSelectionEnable = true;
				btnCreatePolygon.BackColor = Color.LimeGreen;
			}
		}

		private void btnRegrMaxPoint_Click(object sender, EventArgs e)
		{
			FormPointsToRegression formPointsToRegression = new FormPointsToRegression();
			formPointsToRegression.Type = FeatureType.pnts_segment;
			formPointsToRegression.Name = "MAX POINT " + CounterFormPntsSegment;
			formPointsToRegression.index = CounterFormPntsSegment;
			CounterFormPntsSegment++;
			formPointsToRegression.pntsToRegression = new PointsToRegression();
			formPointsToRegression.lblFeatureName.Text = formPointsToRegression.Name;
			reff.listFeatures.Add(formPointsToRegression.getFeature);
			AddPanelToForms(formPointsToRegression);
		}

		private void btnRegrMinPoint_Click(object sender, EventArgs e)
		{
			FormPointsToRegression formPointsToRegression = new FormPointsToRegression();
			formPointsToRegression.Type = FeatureType.pnts_segment;
			formPointsToRegression.Name = "MIN POINT " + CounterFormPntsSegment;
			formPointsToRegression.index = CounterFormPntsSegment;
			CounterFormPntsSegment++;
			formPointsToRegression.pntsToRegression = new PointsToRegression();
			formPointsToRegression.lblFeatureName.Text = formPointsToRegression.Name;
			reff.listFeatures.Add(formPointsToRegression.getFeature);
			AddPanelToForms(formPointsToRegression);
		}

		private void btnRegrCircle_Click(object sender, EventArgs e)
		{
			FormPointsToRegression formPointsToRegression = new FormPointsToRegression();
			formPointsToRegression.Type = FeatureType.pnts_segment;
			formPointsToRegression.Name = "CIRCLE " + CounterFormPntsSegment;
			formPointsToRegression.index = CounterFormPntsSegment;
			CounterFormPntsSegment++;
			formPointsToRegression.pntsToRegression = new PointsToRegression();
			formPointsToRegression.lblFeatureName.Text = formPointsToRegression.Name;
			AddPanelToForms(formPointsToRegression);
			reff.listFeatures.Add(formPointsToRegression.getFeature);
			isMeasRoiCreating = true;
			formPointsToRegression.lblFeatureName.ForeColor = Color.LightGreen;
		}

		private void btnCreateCircle_Click(object sender, EventArgs e)
		{
			if (isModelScreenEnable)
			{
				GraphicModel.Circle circle = GraphicModel.graphicModel.CreateCircle();
				if (circle != null)
				{
					FormCircle formCircle = new FormCircle();
					formCircle.Type = FeatureType.circle;
					formCircle.Name = "CIRCLE " + CounterFormCircle;
					formCircle.index = CounterFormCircle;
					CounterFormCircle++;
					formCircle.circle = circle;
					formCircle.lblFeatureName.Text = formCircle.Name;
					reff.listFeatures.Add(formCircle.getFeature);
					AddPanelToForms(formCircle);
				}
			}
		}

		private void btnChangeScanDir_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.ImageContext != 0)
			{
				MIL_INT mIL_INT = MIL.MimInquire(StartMeasurement.ImageContext, 1L);
				if (mIL_INT == 1)
				{
					MIL.MimControl(StartMeasurement.ImageContext, 1L, 2);
					btnChangeScanDir.BackgroundImage = Resources.icons8_west_direction_80;
				}
				else if (mIL_INT == 2)
				{
					MIL.MimControl(StartMeasurement.ImageContext, 1L, 1);
					btnChangeScanDir.BackgroundImage = Resources.icons8_south_direction_80;
				}
			}
		}

		private void btnSegment_Click(object sender, EventArgs e)
		{
			if (isModelScreenEnable)
			{
				GraphicModel.Segment segment = GraphicModel.graphicModel.CreateSegment();
				if (segment != null)
				{
					FormSegment formSegment = new FormSegment();
					formSegment.Type = FeatureType.segment;
					formSegment.Name = "SEGMENT " + CounterFormSegment;
					formSegment.index = CounterFormSegment;
					CounterFormSegment++;
					formSegment.segment = segment;
					formSegment.lblFeatureName.Text = formSegment.Name;
					reff.listFeatures.Add(formSegment.getFeature);
					AddPanelToForms(formSegment);
				}
			}
		}

		private void btnModelFinder_Click(object sender, EventArgs e)
		{
			FormModel formModel = new FormModel();
			formModel.Type = FeatureType.model_finder;
			formModel.Name = "MOD " + CounterFormModelFinder;
			formModel.index = CounterFormModelFinder;
			CounterFormModelFinder++;
			formModel.modelFinder = new List<ModelFinder>();
			formModel.modelFinder.Add(new ModelFinder());
			formModel.lblFeatureName.Text = formModel.Name;
			formModel.modelFinder[0].name = formModel.Name;
			reff.listFeatures.Add(formModel.getFeature);
			AddPanelToForms(formModel, autoScrolDown: true);
		}

		private void btnCreatePlane_Click(object sender, EventArgs e)
		{
			FormPlane formPlane = new FormPlane();
			formPlane.Type = FeatureType.plane3d;
			formPlane.Name = "PLANE " + CounterFormPlane;
			formPlane.index = CounterFormPlane;
			CounterFormPlane++;
			formPlane.lblFeatureName.Text = formPlane.Name;
			formPlane.plane3d = new Plane3d();
			formPlane.plane3d.name = formPlane.Name;
			reff.listFeatures.Add(formPlane.getFeature);
			AddPanelToForms(formPlane, autoScrolDown: true);
		}

		private void btnPatternMatcher_Click(object sender, EventArgs e)
		{
			FormPattern formPattern = new FormPattern();
			formPattern.Type = FeatureType.pattern_matcher;
			formPattern.Name = "PAT " + CounterFormPatternMatcher;
			formPattern.index = CounterFormPatternMatcher;
			CounterFormPatternMatcher++;
			formPattern.patternMatcher = new PatternMatcher();
			if (StartMeasurement.SelectedPiCam != null)
			{
				formPattern.patternMatcher.piCam = StartMeasurement.SelectedPiCam;
			}
			formPattern.lblFeatureName.Text = formPattern.Name;
			formPattern.patternMatcher.name = formPattern.Name;
			formPattern.patternMatcher.acceptenceLevel = 50;
			formPattern.patternMatcher.selectedAccuracy = patternAccuracy.LOW;
			reff.listFeatures.Add(formPattern.getFeature);
			AddPanelToForms(formPattern, autoScrolDown: true);
		}

		private void btnCircleMarker_Click(object sender, EventArgs e)
		{
			if (!isMeasCircleCreating)
			{
				isMeasCircleCreating = true;
				btnCircleMarker.BackColor = Color.LightYellow;
			}
			else
			{
				isMeasCircleCreating = false;
				btnCircleMarker.BackColor = Color.FromKnownColor(KnownColor.Control);
			}
		}

		private void CheckMouseInCirclePosition(Point loc, MouseEventArgs buttonEvent)
		{
			if (SelectedCircleMarker == null)
			{
				return;
			}
			if (SelectedCircleMarker.getMoveCornerBottomLeft.Contains(loc))
			{
				isCircleMarkerMovable = true;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.SizeAll;
				}));
			}
			else if (SelectedCircleMarker.getBottomRightCorner.Contains(loc))
			{
				isCircleMarkerResizable = true;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.SizeNWSE;
				}));
			}
			else if (SelectedCircleMarker.getTopleftCorner.Contains(loc))
			{
				isCircleMarkerSelected = true;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.Hand;
				}));
			}
			else if (buttonEvent.Button == MouseButtons.None)
			{
				isCircleMarkerSelected = false;
				isCircleMarkerMovable = false;
				isCircleMarkerResizable = false;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.Default;
				}));
			}
		}

		private void btnAddDataMatrix_Click(object sender, EventArgs e)
		{
			FormDataMatrix formDataMatrix = new FormDataMatrix();
			formDataMatrix.Type = FeatureType.data_matrix;
			formDataMatrix.Name = "D.Matrix " + CounterFormDataMatrix;
			formDataMatrix.index = CounterFormDataMatrix;
			CounterFormDataMatrix++;
			formDataMatrix.dataMatrix = new DataMatrix();
			if (StartMeasurement.SelectedPiCam != null)
			{
				formDataMatrix.dataMatrix.piCam = StartMeasurement.SelectedPiCam;
			}
			formDataMatrix.lblFeatureName.Text = formDataMatrix.Name;
			formDataMatrix.dataMatrix.name = formDataMatrix.Name;
			reff.listFeatures.Add(formDataMatrix.getFeature);
			AddPanelToForms(formDataMatrix, autoScrolDown: true);
		}

		private void btnAddAnomaly_Click(object sender, EventArgs e)
		{
			FormAnomaly formAnomaly = new FormAnomaly();
			formAnomaly.Type = FeatureType.anomaly_detector;
			formAnomaly.Name = "Anomaly " + CounterFormAnomaly;
			formAnomaly.index = CounterFormAnomaly;
			CounterFormAnomaly++;
			formAnomaly.anomalyDetector = new AnomalyDetector();
			formAnomaly.lblFeatureName.Text = formAnomaly.Name;
			formAnomaly.anomalyDetector.name = formAnomaly.Name;
			reff.listFeatures.Add(formAnomaly.getFeature);
			AddPanelToForms(formAnomaly, autoScrolDown: true);
		}

		private void bntAddLaserProfiler_Click(object sender, EventArgs e)
		{
			FormLaserProfiler formLaserProfiler = new FormLaserProfiler();
			formLaserProfiler.Type = FeatureType.laser_profiler;
			formLaserProfiler.Name = "LSR-PRF " + CounterFormLaserProfiler;
			formLaserProfiler.index = CounterFormLaserProfiler;
			CounterFormLaserProfiler++;
			formLaserProfiler.laserProfiler = new LaserProfiler();
			formLaserProfiler.laserProfiler.pntsRegression = new PointsToRegression();
			formLaserProfiler.lblFeatureName.Text = formLaserProfiler.Name;
			formLaserProfiler.laserProfiler.name = formLaserProfiler.Name;
			reff.listFeatures.Add(formLaserProfiler.getFeature);
			AddPanelToForms(formLaserProfiler, autoScrolDown: true);
		}

		private void btnAddStereoTriangulation_Click(object sender, EventArgs e)
		{
			FormStereoTriangulation formStereoTriangulation = new FormStereoTriangulation();
			formStereoTriangulation.Type = FeatureType.stereo_triangulation;
			formStereoTriangulation.Name = "TRIANG " + CounterFormStereoTriangulation;
			formStereoTriangulation.index = CounterFormStereoTriangulation;
			CounterFormStereoTriangulation++;
			formStereoTriangulation.stereoTriangulation = new StereoTriangulation();
			formStereoTriangulation.stereoTriangulation.profiler_1 = new LaserProfiler();
			formStereoTriangulation.stereoTriangulation.profiler_2 = new LaserProfiler();
			formStereoTriangulation.stereoTriangulation.profiler_1.pntsRegression = new PointsToRegression();
			formStereoTriangulation.stereoTriangulation.profiler_2.pntsRegression = new PointsToRegression();
			formStereoTriangulation.lblFeatureName.Text = formStereoTriangulation.Name;
			formStereoTriangulation.stereoTriangulation.name = formStereoTriangulation.Name;
			reff.listFeatures.Add(formStereoTriangulation.getFeature);
			AddPanelToForms(formStereoTriangulation, autoScrolDown: true);
		}

		private void btnAddSendPosData_Click(object sender, EventArgs e)
		{
			FormDataExport formDataExport = new FormDataExport();
			formDataExport.Type = FeatureType.data_export;
			formDataExport.Name = "Data-Export " + CounterFormDataExport;
			formDataExport.index = CounterFormDataExport;
			CounterFormDataExport++;
			formDataExport.dataExport = new DataExport();
			formDataExport.lblFeatureName.Text = formDataExport.Name;
			formDataExport.dataExport.name = formDataExport.Name;
			reff.listFeatures.Add(formDataExport.getFeature);
			AddPanelToForms(formDataExport, autoScrolDown: true);
		}

		private void btnAddSaveImage_Click(object sender, EventArgs e)
		{
			FormSaveImage formSaveImage = new FormSaveImage();
			formSaveImage.Type = FeatureType.save_image;
			formSaveImage.Name = "SAVE_IMG " + CounterFormSaveImage;
			formSaveImage.index = CounterFormSaveImage;
			CounterFormSaveImage++;
			formSaveImage.saveImage = new SaveImage();
			formSaveImage.lblFeatureName.Text = formSaveImage.Name;
			formSaveImage.saveImage.name = formSaveImage.Name;
			reff.listFeatures.Add(formSaveImage.getFeature);
			AddPanelToForms(formSaveImage, autoScrolDown: true);
		}

		private void btnInsertAfter_Click(object sender, EventArgs e)
		{
			if (SelectedFeature != null || InsertAfterEnabled)
			{
				if (InsertAfterEnabled)
				{
					btnInsertAfter.BackColor = Color.FromKnownColor(KnownColor.Transparent);
					InsertAfterEnabled = false;
					SelectedFeature = null;
					DeSelectOthers();
				}
				else
				{
					btnInsertAfter.BackColor = Color.LimeGreen;
					InsertAfterEnabled = true;
				}
			}
			else
			{
				MessageBox.Show("Lütfen *' dan sonra eklemek istediğiniz Nesneyi Çift Tıklayarak Seçiniz !!!");
			}
		}

		private void btnAddOCR_Click(object sender, EventArgs e)
		{
			FormDataOCR formDataOCR = new FormDataOCR();
			formDataOCR.Type = FeatureType.data_ocr;
			formDataOCR.Name = "OCR " + CounterFormDataOCR;
			formDataOCR.index = CounterFormDataOCR;
			CounterFormDataOCR++;
			formDataOCR.dataOCR = new TesseractOcr();
			formDataOCR.lblFeatureName.Text = formDataOCR.Name;
			formDataOCR.dataOCR.name = formDataOCR.Name;
			reff.listFeatures.Add(formDataOCR.getFeature);
			AddPanelToForms(formDataOCR, autoScrolDown: true);
		}

		private void btnAddBlob_Click(object sender, EventArgs e)
		{
			FormBlob formBlob = new FormBlob();
			formBlob.Type = FeatureType.blob_finder;
			formBlob.Name = "BLOB " + CounterFormBlobFinder;
			formBlob.index = CounterFormBlobFinder;
			CounterFormBlobFinder++;
			formBlob.blobFinder = new BlobFinder();
			formBlob.lblFeatureName.Text = formBlob.Name;
			formBlob.blobFinder.name = formBlob.Name;
			reff.listFeatures.Add(formBlob.getFeature);
			AddPanelToForms(formBlob, autoScrolDown: true);
		}

		private void btnAdd3dScan_Click(object sender, EventArgs e)
		{
			FormScan3D formScan3D = new FormScan3D();
			formScan3D.Type = FeatureType.scan_3d;
			formScan3D.Name = "SCAN3D " + CounterFormScan3D;
			formScan3D.index = CounterFormScan3D;
			CounterFormScan3D++;
			formScan3D.scan3D = new Scan3D();
			if (Devices.dev.listScanners != null && Devices.dev.listScanners.Count > 0)
			{
				formScan3D.scan3D.scanner = Devices.dev.listScanners[0];
			}
			formScan3D.lblFeatureName.Text = formScan3D.Name;
			formScan3D.scan3D.name = formScan3D.Name;
			reff.listFeatures.Add(formScan3D.getFeature);
			AddPanelToForms(formScan3D, autoScrolDown: true);
		}

		private void btnPrintOut_Click(object sender, EventArgs e)
		{
			FormPrintOut formPrintOut = new FormPrintOut();
			formPrintOut.Type = FeatureType.printOut;
			formPrintOut.Name = "Print-Out " + CounterFormPrintOut;
			formPrintOut.index = CounterFormPrintOut;
			CounterFormPrintOut++;
			formPrintOut.printOut = new PrintOut();
			formPrintOut.lblFeatureName.Text = formPrintOut.Name;
			formPrintOut.printOut.name = formPrintOut.Name;
			reff.listFeatures.Add(formPrintOut.getFeature);
			AddPanelToForms(formPrintOut, autoScrolDown: true);
		}

		private void btnGetImageAllCameras_Click(object sender, EventArgs e)
		{
			FormTriggerAll formTriggerAll = new FormTriggerAll();
			formTriggerAll.Type = FeatureType.triggerAll;
			formTriggerAll.Name = "Trigger All " + CounterFormTriggerAll;
			formTriggerAll.index = CounterFormTriggerAll;
			CounterFormTriggerAll++;
			formTriggerAll.triggerAll = new TriggerAll();
			formTriggerAll.lblFeatureName.Text = formTriggerAll.Name;
			formTriggerAll.triggerAll.name = formTriggerAll.Name;
			reff.listFeatures.Add(formTriggerAll.getFeature);
			AddPanelToForms(formTriggerAll, autoScrolDown: true);
		}

		private void CheckMouseInRoiPosition(Point loc, MouseEventArgs mouseEvent)
		{
			if (SelectedRoi == null)
			{
				return;
			}
			if (SelectedRoi.getMoveCornerBottomLeft.Contains(loc))
			{
				isRoiMovable = true;
				oldRectWidth = SelectedRoi.getRectWithoutScale.Width;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.SizeAll;
				}));
			}
			else if (SelectedRoi.getBottomRightCorner.Contains(loc))
			{
				isRoiResizable = true;
				oldRectHeight = (int)SelectedRoi.getRectHeightWithoutScale;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.SizeNWSE;
				}));
			}
			else if (SelectedRoi.getTopleftCorner.Contains(loc))
			{
				isRoiDirectionChangable = true;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.Hand;
				}));
			}
			else if (SelectedRoi.getPropertyTopRightCorner.Contains(loc))
			{
				isRoiPropertyOpenable = true;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.Hand;
				}));
			}
			else if (mouseEvent.Button == MouseButtons.None)
			{
				isRoiDirectionChangable = false;
				isRoiPropertyOpenable = false;
				isRoiMovable = false;
				isRoiResizable = false;
				BeginInvoke((MethodInvoker)(() =>
				{
					Cursor = Cursors.Default;
				}));
			}
		}
	}
}
