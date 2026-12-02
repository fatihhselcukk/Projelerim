using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormLaserProfilerProperty : Form
	{
		private FormLaserProfiler formLaserProfiler;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public bool polyEnable;

		private MilAdjustForm adj;

		public FormLaserProfilerProperty(FormLaserProfiler form)
		{
			Location = lastPosition;
			InitializeComponent();
			formLaserProfiler = form;
			tbFeatureName.Text = form.lblFeatureName.Text;
			for (int i = 0; i < StartMeasurement.listCameras.Count; i++)
			{
				cbSelectedCam.Items.Add(StartMeasurement.listCameras[i].camInfo.name);
			}
		}

		private void ShowROI()
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
			if (formLaserProfiler.laserProfiler.pntsRegression != null && formLaserProfiler.laserProfiler.pntsRegression.roi != null)
			{
				NewReferenceForm.newReferenceForm.selectedRoiID = formLaserProfiler.laserProfiler.pntsRegression.roi.getRoiID;
				tbNumPoints.Text = formLaserProfiler.laserProfiler.pntsRegression.points.Length.ToString();
			}
			else
			{
				NewReferenceForm.newReferenceForm.selectedRoiID = "";
			}
			NewReferenceForm.newReferenceForm.pBoxProfile.Refresh();
			formLaserProfiler.selectedDraw = true;
			if (formLaserProfiler.InvokeRequired)
			{
				formLaserProfiler.Invoke((MethodInvoker)(() =>
				{
					formLaserProfiler.Refresh();
				}));
			}
			else
			{
				formLaserProfiler.Refresh();
			}
		}

		private void SelectGeometry()
		{
			if (formLaserProfiler.laserProfiler.pntsRegression.objGeometry != null)
			{
				switch (formLaserProfiler.laserProfiler.pntsRegression.objGeometry.GetType().Name)
				{
				case "Point":
					cbConstructType.SelectedItem = "Point";
					break;
				case "Segment":
					cbConstructType.SelectedItem = "Segment";
					break;
				case "Circle":
					cbConstructType.SelectedItem = "Circle";
					break;
				case "Arc":
					cbConstructType.SelectedItem = "Arc";
					break;
				}
			}
		}

		private void panel1_MouseDown(object sender, MouseEventArgs e)
		{
			isDraggable = true;
			dragStartPoint = e.Location;
		}

		private void panel1_MouseUp(object sender, MouseEventArgs e)
		{
			isDraggable = false;
		}

		private void panel1_MouseMove(object sender, MouseEventArgs e)
		{
			if (isDraggable)
			{
				actualPoint = new Point(dragStartPoint.X - e.Location.X, dragStartPoint.Y - e.Location.Y);
				Location = new Point(Left - actualPoint.X, Top - actualPoint.Y);
				lastPosition = Location;
			}
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			formLaserProfiler.Location = new Point(-50, formLaserProfiler.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formLaserProfiler.lblFeatureName.Text);
			if (tbNumPoints.Text == "")
			{
				MessageBox.Show("Lütfen Hedef konumu giriniz !!!");
				return;
			}
			if (formLaserProfiler.laserProfiler != null)
			{
				int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbSelectedCam.SelectedItem);
				if (num != -1)
				{
					formLaserProfiler.laserProfiler.whichCamera = StartMeasurement.listCameras[num].camInfo;
				}
			}
			formLaserProfiler.Name = tbFeatureName.Text;
			formLaserProfiler.laserProfiler.name = formLaserProfiler.Name;
			formLaserProfiler.lblFeatureName.Text = formLaserProfiler.Name;
			if (feature.laserProfiler.pntsRegression.points != null)
			{
				formLaserProfiler.lblNumPoints.Text = feature.laserProfiler.pntsRegression.points.Length.ToString();
				if ((string)cbConstructType.SelectedItem == "Point")
				{
					feature.laserProfiler.pntsRegression.CreateGeometry((string)cbConstructType.SelectedItem, (GraphicModel.Point.PointTypeEnum)Enum.Parse(typeof(GraphicModel.Point.PointTypeEnum), (string)cbSubFeature.SelectedItem));
				}
				else
				{
					feature.laserProfiler.pntsRegression.CreateGeometry((string)cbConstructType.SelectedItem);
				}
				formLaserProfiler.laserProfiler = feature.laserProfiler;
			}
			if (feature != null)
			{
				feature.Name = formLaserProfiler.Name;
			}
			formLaserProfiler.Location = new Point(-50, formLaserProfiler.Location.Y);
			NewReferenceForm.newReferenceForm.polygonSelectionEnable = false;
			NewReferenceForm.newReferenceForm.btnCreatePolygon.BackColor = Color.FromKnownColor(KnownColor.Transparent);
			Close();
		}

		private void btnGetPos_Click(object sender, EventArgs e)
		{
			tbNumPoints.Text = $"{StartMeasurement.yScaleValue:000.000}";
		}

		private void btnPolyEnable_Click(object sender, EventArgs e)
		{
		}

		private void btnGetPolyPoints_Click(object sender, EventArgs e)
		{
			PointF[] array = null;
			if (NewReferenceForm.newReferenceForm.tempPoints != null && NewReferenceForm.newReferenceForm.tempPoints.Count > 0)
			{
				Polygon polygon = new Polygon(NewReferenceForm.newReferenceForm.tempPoints.ToArray(), NewReferenceForm.newReferenceForm.scale);
				if (formLaserProfiler.laserProfiler.pntsRegression != null)
				{
					formLaserProfiler.laserProfiler.pntsRegression.polygon = polygon;
				}
				StartMeasurement.isProfileExecuted.WaitOne(50);
				if (StartMeasurement.laserPoints != null && StartMeasurement.laserPoints.Count > 0)
				{
					new List<PointF>();
					PointF[] array2 = new PointF[StartMeasurement.laserPoints.Count];
					StartMeasurement.laserPoints.CopyTo(array2);
					array = polygon.getInsidePoints(array2);
				}
			}
			else if (NewReferenceForm.newReferenceForm.SelectedRoi == null || !NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				MessageBox.Show("Lütfen Kenar Yakalamak için Roi Seçiniz !!!");
			}
			else
			{
				formLaserProfiler.laserProfiler.pntsRegression.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				Measure.meas.ExecuteRoi(ref formLaserProfiler.laserProfiler.pntsRegression.roi);
				array = formLaserProfiler.laserProfiler.pntsRegression.roi.edgePoints.ToArray();
				if (array != null && array.Length != 0)
				{
					tbNumPoints.Text = array.Length.ToString();
					formLaserProfiler.laserProfiler.pntsRegression.points = array;
					formLaserProfiler.laserProfiler.pntsRegression.CreateGeometry((string)cbConstructType.SelectedItem);
				}
				else
				{
					tbNumPoints.Text = "0";
				}
				btnGetRoi.BackColor = Color.LimeGreen;
			}
			if (array != null && array.Length != 0)
			{
				tbNumPoints.Text = array.Length.ToString();
				formLaserProfiler.laserProfiler.pntsRegression.points = array;
			}
			else
			{
				tbNumPoints.Text = "0";
			}
			btnGetRoi.BackColor = Color.LimeGreen;
			NewReferenceForm.newReferenceForm.polygonSelectionEnable = false;
			NewReferenceForm.newReferenceForm.btnCreatePolygon.BackColor = Color.FromKnownColor(KnownColor.Transparent);
		}

		private void tbYPosition_TextChanged(object sender, EventArgs e)
		{
		}

		private void cbConstructType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cbConstructType.SelectedItem != null)
			{
				btnGetRoi.Enabled = true;
				switch ((string)cbConstructType.SelectedItem)
				{
				case "Point":
					cbSubFeature.Enabled = true;
					break;
				case "Segment":
					tbFeatureName.Text = "REGR " + formLaserProfiler.index;
					cbSubFeature.Enabled = false;
					break;
				case "Circle":
					tbFeatureName.Text = "CIRCLE " + formLaserProfiler.index;
					cbSubFeature.Enabled = false;
					break;
				case "Arc":
					tbFeatureName.Text = "ARC " + formLaserProfiler.index;
					cbSubFeature.Enabled = false;
					break;
				}
			}
		}

		private void FormLaserProfilerProperty_Load(object sender, EventArgs e)
		{
			ShowROI();
			SelectGeometry();
			if (formLaserProfiler.laserProfiler == null)
			{
				return;
			}
			cbSelectedCam.SelectedText = formLaserProfiler.laserProfiler.whichCamera.name;
			if ((string)cbConstructType.SelectedItem == "Point")
			{
				cbSubFeature.Enabled = true;
				if (formLaserProfiler.laserProfiler.pntsRegression != null)
				{
					cbSubFeature.SelectedItem = ((GraphicModel.Point)formLaserProfiler.laserProfiler.pntsRegression.objGeometry).pointType.ToString();
					tbNumPoints.Text = formLaserProfiler.laserProfiler.pntsRegression.points.Length.ToString();
				}
			}
		}

		private void btnAdjLaser_Click(object sender, EventArgs e)
		{
			if (adj == null)
			{
				if (formLaserProfiler.laserProfiler != null && formLaserProfiler.laserProfiler.laserFilter == null)
				{
					formLaserProfiler.laserProfiler.laserFilter = new LaserFilter();
				}
				adj = new MilAdjustForm(formLaserProfiler.laserProfiler.laserFilter);
				adj.ShowDialog();
			}
			else
			{
				adj.ShowDialog();
			}
		}
	}
}
