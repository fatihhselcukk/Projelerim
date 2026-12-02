using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormPointsToRegressionProperty : Form
	{
		private FormPointsToRegression formPntsToRegression;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public bool polyEnable;

		public FormPointsToRegressionProperty(FormPointsToRegression form)
		{
			Location = lastPosition;
			InitializeComponent();
			formPntsToRegression = form;
			tbFeatureName.Text = form.lblFeatureName.Text;
		}

		private void ShowROI()
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
			if (formPntsToRegression.pntsToRegression.roi != null)
			{
				NewReferenceForm.newReferenceForm.selectedRoiID = formPntsToRegression.pntsToRegression.roi.getRoiID;
				tbNumPoints.Text = formPntsToRegression.pntsToRegression.points.Length.ToString();
			}
			else
			{
				NewReferenceForm.newReferenceForm.selectedRoiID = "";
			}
			NewReferenceForm.newReferenceForm.pBoxProfile.Refresh();
			formPntsToRegression.selectedDraw = true;
			if (formPntsToRegression.InvokeRequired)
			{
				formPntsToRegression.Invoke((MethodInvoker)(() =>
				{
					formPntsToRegression.Refresh();
				}));
			}
			else
			{
				formPntsToRegression.Refresh();
			}
		}

		private void SelectGeometry()
		{
			if (formPntsToRegression.pntsToRegression.objGeometry != null)
			{
				switch (formPntsToRegression.pntsToRegression.objGeometry.GetType().Name)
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
			formPntsToRegression.Location = new Point(-50, formPntsToRegression.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formPntsToRegression.lblFeatureName.Text);
			if (tbNumPoints.Text == "")
			{
				MessageBox.Show("Lütfen Hedef konumu giriniz !!!");
				return;
			}
			formPntsToRegression.Name = tbFeatureName.Text;
			formPntsToRegression.lblFeatureName.Text = formPntsToRegression.Name;
			if (feature.pntsToRegression.points != null)
			{
				formPntsToRegression.lblNumPoints.Text = feature.pntsToRegression.points.Length.ToString();
				if ((string)cbConstructType.SelectedItem == "Point")
				{
					feature.pntsToRegression.CreateGeometry((string)cbConstructType.SelectedItem, (GraphicModel.Point.PointTypeEnum)Enum.Parse(typeof(GraphicModel.Point.PointTypeEnum), (string)cbSubFeature.SelectedItem));
				}
				else
				{
					feature.pntsToRegression.CreateGeometry((string)cbConstructType.SelectedItem);
				}
				formPntsToRegression.pntsToRegression = feature.pntsToRegression;
			}
			if ((string)cbConstructType.SelectedItem == "Circle" && formPntsToRegression.pntsToRegression.circleMarker != null)
			{
				formPntsToRegression.pntsToRegression.circleMarker.innerOffset = float.Parse(tbCircleInnerOffset.Text);
				formPntsToRegression.pntsToRegression.circleMarker.outerOffset = float.Parse(tbCircleOuterOffset.Text);
			}
			if (feature != null)
			{
				feature.Name = formPntsToRegression.Name;
			}
			formPntsToRegression.Location = new Point(-50, formPntsToRegression.Location.Y);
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
				formPntsToRegression.pntsToRegression.polygon = polygon;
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
			else if (NewReferenceForm.newReferenceForm.SelectedCircleMarker != null && (string)cbConstructType.SelectedItem == "Circle")
			{
				formPntsToRegression.pntsToRegression.circleMarker = NewReferenceForm.newReferenceForm.SelectedCircleMarker;
				formPntsToRegression.pntsToRegression.circleMarker.ExecuteCircleMarker();
			}
			else
			{
				formPntsToRegression.pntsToRegression.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				Measure.meas.ExecuteRoi(ref formPntsToRegression.pntsToRegression.roi);
				array = formPntsToRegression.pntsToRegression.roi.edgePoints.ToArray();
				if (array != null && array.Length != 0)
				{
					tbNumPoints.Text = array.Length.ToString();
					formPntsToRegression.pntsToRegression.points = array;
					formPntsToRegression.pntsToRegression.CreateGeometry((string)cbConstructType.SelectedItem);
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
				formPntsToRegression.pntsToRegression.points = array;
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
					tbCircleInnerOffset.ReadOnly = true;
					tbCircleOuterOffset.ReadOnly = true;
					break;
				case "Segment":
					tbFeatureName.Text = "REGR " + formPntsToRegression.index;
					cbSubFeature.Enabled = false;
					tbCircleInnerOffset.ReadOnly = true;
					tbCircleOuterOffset.ReadOnly = true;
					break;
				case "Circle":
					tbFeatureName.Text = "CIRCLE " + formPntsToRegression.index;
					cbSubFeature.Enabled = false;
					tbCircleInnerOffset.ReadOnly = false;
					tbCircleOuterOffset.ReadOnly = false;
					break;
				case "Arc":
					tbFeatureName.Text = "ARC " + formPntsToRegression.index;
					cbSubFeature.Enabled = false;
					tbCircleInnerOffset.ReadOnly = false;
					tbCircleOuterOffset.ReadOnly = false;
					break;
				}
			}
		}

		private void FormPointsToSegmentProperty_Load(object sender, EventArgs e)
		{
			ShowROI();
			SelectGeometry();
			if (formPntsToRegression.pntsToRegression == null)
			{
				return;
			}
			if ((string)cbConstructType.SelectedItem == "Point")
			{
				cbSubFeature.Enabled = true;
				cbSubFeature.SelectedItem = ((GraphicModel.Point)formPntsToRegression.pntsToRegression.objGeometry).pointType.ToString();
				tbNumPoints.Text = formPntsToRegression.pntsToRegression.points.Length.ToString();
			}
			else if ((string)cbConstructType.SelectedItem == "Circle")
			{
				tbCircleInnerOffset.ReadOnly = false;
				tbCircleOuterOffset.ReadOnly = false;
				if (formPntsToRegression.pntsToRegression.circleMarker != null)
				{
					tbCircleInnerOffset.Text = formPntsToRegression.pntsToRegression.circleMarker.innerOffset.ToString();
					tbCircleOuterOffset.Text = formPntsToRegression.pntsToRegression.circleMarker.outerOffset.ToString();
				}
			}
		}
	}
}
