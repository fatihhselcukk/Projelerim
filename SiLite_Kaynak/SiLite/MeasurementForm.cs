using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class MeasurementForm : Form
	{
		public static TextBox selectedTextBox;

		public static string selectedGeometry;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public ROI selectedRoi;

		public static MeasurementForm measurementForm;

		public string selectedItem;

		public MeasurementForm(ROI roi)
		{
			Location = lastPosition;
			InitializeComponent();
			measurementForm = this;
			selectedRoi = roi;
			cbSubFeature.SelectedText = "Average";
		}

		public MeasurementForm()
		{
			Location = lastPosition;
			InitializeComponent();
			measurementForm = this;
			cbSubFeature.SelectedText = "Average";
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
			measurementForm = null;
			Close();
		}

		private void cbConstructType_SelectedIndexChanged(object sender, EventArgs e)
		{
			selectedItem = cbConstructType.SelectedItem.ToString();
			selectedGeometry = selectedItem;
			if (selectedGeometry == "Distance")
			{
				lblSubFeature.Visible = true;
				cbSubFeature.Visible = true;
				btnDel2.Visible = true;
				tbSelectedItem2.Visible = true;
				label3.Visible = true;
				cbSubFeature.SelectedItem = "Average";
			}
			else if (selectedGeometry == "Radius")
			{
				lblSubFeature.Visible = false;
				cbSubFeature.Visible = false;
				btnDel2.Visible = false;
				tbSelectedItem2.Visible = false;
				label3.Visible = false;
			}
			else if (selectedGeometry == "Diameter")
			{
				lblSubFeature.Visible = false;
				cbSubFeature.Visible = true;
				btnDel2.Visible = false;
				tbSelectedItem2.Visible = false;
				label3.Visible = false;
			}
			else if (selectedGeometry == "Angle")
			{
				lblSubFeature.Visible = true;
				cbSubFeature.Visible = true;
				btnDel2.Visible = true;
				tbSelectedItem2.Visible = true;
				label3.Visible = true;
				cbSubFeature.SelectedItem = "FullAngle";
			}
			else if (selectedGeometry == "Flatness")
			{
				lblSubFeature.Visible = true;
				cbSubFeature.Visible = true;
				btnDel2.Visible = true;
				tbSelectedItem2.Visible = true;
				label3.Visible = true;
				cbSubFeature.SelectedItem = "Average";
			}
			else if (selectedGeometry == "Pos_Tolerance")
			{
				lblSubFeature.Visible = true;
				cbSubFeature.Visible = true;
				btnDel2.Visible = false;
				tbSelectedItem2.Visible = false;
				label3.Visible = false;
				cbSubFeature.SelectedItem = "XY";
			}
			else
			{
				lblSubFeature.Visible = false;
				cbSubFeature.Visible = false;
			}
			tbSelectedItem1.BackColor = Color.LawnGreen;
			tbSelectedItem2.BackColor = Color.FromKnownColor(KnownColor.Control);
			selectedTextBox = tbSelectedItem1;
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			FormMeas formFeature = new FormMeas();
			if (selectedGeometry == "Diameter")
			{
				CreateDiameter(ref formFeature);
			}
			else if (selectedGeometry == "Distance")
			{
				CreateDistance(ref formFeature);
			}
			else if (selectedGeometry == "Angle")
			{
				CreateAngle(ref formFeature);
			}
			else if (selectedGeometry == "GO_NOGO")
			{
				CreateGO_NOGO(ref formFeature);
			}
			else if (selectedGeometry == "Flatness")
			{
				CreateFlatness(ref formFeature);
			}
			else if (selectedGeometry == "Pos_Tolerance")
			{
				CreatePosTolerance(ref formFeature);
			}
			Close();
		}

		private void CreateDiameter(ref FormMeas formFeature)
		{
			if (string.IsNullOrEmpty(tbSelectedItem1.Text))
			{
				MessageBox.Show("Lütfen ÇAP için geçerli bir nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes.Count == 0 || GraphicModel.graphicModel.listSelectedTypes.Count == 2)
			{
				MessageBox.Show("Lütfen ÇAP için geçerli bir nesne seçiniz !");
				return;
			}
			_ = GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name;
			if (GraphicModel.graphicModel.listSelectedTypes.Count == 1)
			{
				if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Circle")
				{
					GraphicModel.Circle circle = (GraphicModel.Circle)GraphicModel.graphicModel.listSelectedTypes[0];
					formFeature.lblFeatureName.Text = "Diameter " + NewReferenceForm.CounterFormMeasurement;
					formFeature.Name = "Diameter " + NewReferenceForm.CounterFormMeasurement;
					formFeature.index = NewReferenceForm.CounterFormMeasurement;
					NewReferenceForm.CounterFormMeasurement++;
					formFeature.pnlIcon.BackgroundImage = Resources.iconCircle;
					formFeature.lblResult.Visible = true;
					formFeature.lblResult.Text = Math.Round(circle.radius * 2.0, 3).ToString();
					formFeature.distance = new Distance(DistanceTypeEnum.Diameter, ref circle);
					formFeature.distance.result = Math.Round(circle.radius * 2.0, 3);
					formFeature.Type = FeatureType.Measurement;
				}
				else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Arc")
				{
					GraphicModel.Arc arc = (GraphicModel.Arc)GraphicModel.graphicModel.listSelectedTypes[0];
					formFeature.lblFeatureName.Text = "Diameter " + NewReferenceForm.CounterFormMeasurement;
					formFeature.Name = "Diameter " + NewReferenceForm.CounterFormMeasurement;
					formFeature.index = NewReferenceForm.CounterFormMeasurement;
					NewReferenceForm.CounterFormMeasurement++;
					formFeature.pnlIcon.BackgroundImage = Resources.iconCircle;
					formFeature.lblResult.Visible = true;
					formFeature.lblResult.Text = Math.Round(arc.radius * 2.0, 3).ToString();
					formFeature.distance = new Distance(DistanceTypeEnum.Diameter, ref arc);
					formFeature.distance.result = Math.Round(arc.radius * 2.0, 3);
					formFeature.Type = FeatureType.Measurement;
				}
			}
			else if (GraphicModel.graphicModel.listSelectedTypes.Count == 2 && GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Arc" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Arc")
			{
				GraphicModel.Arc arc2 = (GraphicModel.Arc)GraphicModel.graphicModel.listSelectedTypes[0];
				GraphicModel.Arc arc3 = (GraphicModel.Arc)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Diameter " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Diameter " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconCircle;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(arc2.radius + arc3.radius, 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.Diameter, ref arc2, ref arc3);
				formFeature.distance.result = Math.Round(arc2.radius + arc3.radius, 3);
				formFeature.Type = FeatureType.Measurement;
			}
			NewReferenceForm.newReferenceForm.reff.listFeatures.Add(formFeature.getFeature);
			NewReferenceForm.newReferenceForm.AddPanelToForms(formFeature, autoScrolDown: true);
		}

		private void CreatePosTolerance(ref FormMeas formFeature)
		{
			if (string.IsNullOrEmpty(tbSelectedItem1.Text))
			{
				MessageBox.Show("Lütfen geçerli bir nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes.Count != 1)
			{
				MessageBox.Show("Position tolerans için Lütfen ModFinder ve Regression nesne seçiniz !");
				return;
			}
			if ((string)cbSubFeature.SelectedItem != "XY" && (string)cbSubFeature.SelectedItem != "Z")
			{
				MessageBox.Show("Position tolerans için Lütfen doğru (XY veya Z) Alt nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "ModelFinder")
			{
				ModelFinder mf = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				if ((string)cbSubFeature.SelectedItem == "XY")
				{
					formFeature.lblFeatureName.Text = "Pos Tol XY " + NewReferenceForm.CounterFormMeasurement;
					formFeature.Name = "Pos Tol XY " + NewReferenceForm.CounterFormMeasurement;
					formFeature.index = NewReferenceForm.CounterFormMeasurement;
					NewReferenceForm.CounterFormMeasurement++;
					formFeature.distance = new Distance(DistanceTypeEnum.PosToleranceXY, ref mf);
					mf.GetPoint3D();
					formFeature.distance.result = 0.0;
					formFeature.lblResult.Text = formFeature.distance.result.ToString();
				}
				else if ((string)cbSubFeature.SelectedItem == "Z")
				{
					formFeature.lblFeatureName.Text = "Pos Tol Z " + NewReferenceForm.CounterFormMeasurement;
					formFeature.Name = "Pos Tol Z " + NewReferenceForm.CounterFormMeasurement;
					formFeature.index = NewReferenceForm.CounterFormMeasurement;
					NewReferenceForm.CounterFormMeasurement++;
					formFeature.distance = new Distance(DistanceTypeEnum.PosToleranceZ, ref mf);
					formFeature.distance.result = 0.0;
				}
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Point")
			{
				GraphicModel.Point point = (GraphicModel.Point)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				if ((string)cbSubFeature.SelectedItem == "Z")
				{
					formFeature.lblFeatureName.Text = "Pos Tol Z " + NewReferenceForm.CounterFormMeasurement;
					formFeature.Name = "Pos Tol Z " + NewReferenceForm.CounterFormMeasurement;
					formFeature.index = NewReferenceForm.CounterFormMeasurement;
					NewReferenceForm.CounterFormMeasurement++;
					formFeature.distance = new Distance(DistanceTypeEnum.PosToleranceZ, ref point);
					formFeature.distance.result = ((GraphicModel.Point)point.pntsToRegression.objGeometry).y;
					formFeature.lblResult.Text = formFeature.distance.result.ToString();
				}
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "StereoTriangulation")
			{
				StereoTriangulation stereoTriang = (StereoTriangulation)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				if ((string)cbSubFeature.SelectedItem == "Z")
				{
					formFeature.lblFeatureName.Text = "Pos Tol Z " + NewReferenceForm.CounterFormMeasurement;
					formFeature.Name = "Pos Tol Z " + NewReferenceForm.CounterFormMeasurement;
					formFeature.index = NewReferenceForm.CounterFormMeasurement;
					NewReferenceForm.CounterFormMeasurement++;
					formFeature.distance = new Distance(DistanceTypeEnum.PosToleranceZ, ref stereoTriang);
					formFeature.distance.result = stereoTriang.points3D.ToList().Average((Point3D x) => x.z);
					formFeature.lblResult.Text = formFeature.distance.result.ToString();
				}
				formFeature.Type = FeatureType.Measurement;
			}
			NewReferenceForm.newReferenceForm.reff.listFeatures.Add(formFeature.getFeature);
			NewReferenceForm.newReferenceForm.AddPanelToForms(formFeature, autoScrolDown: true);
		}

		private void CreateFlatness(ref FormMeas formFeature)
		{
			if (string.IsNullOrEmpty(tbSelectedItem1.Text) || string.IsNullOrEmpty(tbSelectedItem2.Text))
			{
				MessageBox.Show("Lütfen geçerli bir nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes.Count != 2)
			{
				MessageBox.Show("Lütfen geçerli 2 nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "ModelFinder" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Plane3d")
			{
				ModelFinder mf = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[0];
				Plane3d plane = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.distance = new Distance(DistanceTypeEnum.Flatness, ref plane, ref mf);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Plane3d" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "ModelFinder")
			{
				Plane3d plane2 = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[0];
				ModelFinder mf2 = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.distance = new Distance(DistanceTypeEnum.Flatness, ref plane2, ref mf2);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Plane3d" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Plane3d")
			{
				Plane3d plane3 = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[0];
				Plane3d plane4 = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				List<Point3D> list = new List<Point3D>();
				for (int i = 0; i < plane3.stereoTriangulations.Count; i++)
				{
					list.AddRange(plane3.stereoTriangulations[i].points3D);
				}
				formFeature.lblResult.Text = Math.Round(Plane3d.CalculateFlatness(list, plane4.fittedPlane), 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.Flatness, ref plane3, ref plane4);
				formFeature.distance.result = Math.Round(Plane3d.CalculateFlatness(list, plane4.fittedPlane), 3);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Plane3d" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "StereoTriangulation")
			{
				Plane3d plane5 = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[0];
				StereoTriangulation stereoTriang = (StereoTriangulation)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(Plane3d.CalculateFlatness(stereoTriang.points3D.ToList(), plane5.fittedPlane), 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.Flatness, ref plane5, ref stereoTriang);
				formFeature.distance.result = Math.Round(Plane3d.CalculateFlatness(stereoTriang.points3D.ToList(), plane5.fittedPlane), 3);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "StereoTriangulation" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Plane3d")
			{
				Plane3d plane6 = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[1];
				StereoTriangulation stereoTriang2 = (StereoTriangulation)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Flatness " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(Plane3d.CalculateFlatness(stereoTriang2.points3D.ToList(), plane6.fittedPlane), 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.Flatness, ref plane6, ref stereoTriang2);
				formFeature.distance.result = Math.Round(Plane3d.CalculateFlatness(stereoTriang2.points3D.ToList(), plane6.fittedPlane), 3);
				formFeature.Type = FeatureType.Measurement;
			}
			NewReferenceForm.newReferenceForm.reff.listFeatures.Add(formFeature.getFeature);
			NewReferenceForm.newReferenceForm.AddPanelToForms(formFeature, autoScrolDown: true);
		}

		private void CreateDistance(ref FormMeas formFeature)
		{
			if (string.IsNullOrEmpty(tbSelectedItem1.Text) || string.IsNullOrEmpty(tbSelectedItem2.Text))
			{
				MessageBox.Show("Lütfen geçerli bir nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes.Count == 0)
			{
				MessageBox.Show("Lütfen geçerli bir nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Segment" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Segment")
			{
				GraphicModel.Segment segment = (GraphicModel.Segment)GraphicModel.graphicModel.listSelectedTypes[0];
				GraphicModel.Segment segment2 = (GraphicModel.Segment)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math3D.SegmentToSegmentDistance(segment, segment2).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.SegmentToSegment, ref segment, ref segment2);
				formFeature.distance.result = Math3D.SegmentToSegmentDistance(segment, segment2);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Segment" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Intersection")
			{
				GraphicModel.Segment segment3 = (GraphicModel.Segment)GraphicModel.graphicModel.listSelectedTypes[0];
				GraphicModel.Intersection interPoint = (GraphicModel.Intersection)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math3D.SegmentToIntersectionPoint(segment3, interPoint).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.SegmentToIntersectionPoint, ref segment3, ref interPoint);
				formFeature.distance.result = Math3D.SegmentToIntersectionPoint(segment3, interPoint);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Intersection" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Segment")
			{
				GraphicModel.Segment segment4 = (GraphicModel.Segment)GraphicModel.graphicModel.listSelectedTypes[1];
				GraphicModel.Intersection interPoint2 = (GraphicModel.Intersection)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math3D.SegmentToIntersectionPoint(segment4, interPoint2).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.SegmentToIntersectionPoint, ref segment4, ref interPoint2);
				formFeature.distance.result = Math3D.SegmentToIntersectionPoint(segment4, interPoint2);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Intersection" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Intersection")
			{
				GraphicModel.Intersection @int = (GraphicModel.Intersection)GraphicModel.graphicModel.listSelectedTypes[0];
				GraphicModel.Intersection int2 = (GraphicModel.Intersection)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math3D.PointToPointDistance(@int.getPoint, int2.getPoint).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.PointToPoint, ref @int, ref int2);
				formFeature.distance.result = Math3D.PointToPointDistance(@int.getPoint, int2.getPoint);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Point" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Point")
			{
				GraphicModel.Point point = (GraphicModel.Point)GraphicModel.graphicModel.listSelectedTypes[0];
				GraphicModel.Point point2 = (GraphicModel.Point)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(Math3D.PointToPointDistance(point.getPoint, point2.getPoint), 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.PointToPoint, ref point, ref point2);
				formFeature.distance.result = Math.Round(Math3D.PointToPointDistance(point.getPoint, point2.getPoint), 3);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Point" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Point")
			{
				GraphicModel.Point point3 = (GraphicModel.Point)GraphicModel.graphicModel.listSelectedTypes[0];
				GraphicModel.Point point4 = (GraphicModel.Point)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(Math3D.PointToPointDistance(point3.getPoint, point4.getPoint), 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.PointToPoint, ref point3, ref point4);
				formFeature.distance.result = Math.Round(Math3D.PointToPointDistance(point3.getPoint, point4.getPoint), 3);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "ModelFinder" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "ModelFinder")
			{
				ModelFinder mf = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.distance = new Distance(DistanceTypeEnum.hdrDistanceZ, ref mf);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "StereoTriangulation" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "StereoTriangulation")
			{
				StereoTriangulation triang_ = (StereoTriangulation)GraphicModel.graphicModel.listSelectedTypes[0];
				StereoTriangulation triang_2 = (StereoTriangulation)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(Math.Abs(triang_.points3D.Average((Point3D x) => x.z) - triang_2.points3D.Average((Point3D x) => x.z)), 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.distance3dZ, ref triang_, ref triang_2);
				formFeature.distance.result = Math.Round(Math.Abs(triang_.points3D.Average((Point3D x) => x.z) - triang_2.points3D.Average((Point3D x) => x.z)), 3);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Plane3d" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "ModelFinder")
			{
				Plane3d plane = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[0];
				ModelFinder mf2 = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.distance = new Distance(DistanceTypeEnum.PlaneToPoint3D, ref plane, ref mf2);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "ModelFinder" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Plane3d")
			{
				ModelFinder mf3 = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[0];
				Plane3d plane2 = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Distance " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.distance = new Distance(DistanceTypeEnum.PlaneToPoint3D, ref plane2, ref mf3);
				formFeature.Type = FeatureType.Measurement;
			}
			else if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Plane3d" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Plane3d")
			{
				Plane3d plane3 = (Plane3d)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "AveregeZ " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "AveregeZ " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.distance = new Distance(DistanceTypeEnum.PlaneAverageZ, ref plane3);
				formFeature.Type = FeatureType.Measurement;
			}
			NewReferenceForm.newReferenceForm.reff.listFeatures.Add(formFeature.getFeature);
			NewReferenceForm.newReferenceForm.AddPanelToForms(formFeature, autoScrolDown: true);
		}

		private void CreateAngle(ref FormMeas formFeature)
		{
			if (string.IsNullOrEmpty(tbSelectedItem1.Text))
			{
				MessageBox.Show("Lütfen AÇI için geçerli bir nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes.Count == 0 || GraphicModel.graphicModel.listSelectedTypes.Count == 1)
			{
				MessageBox.Show("Lütfen ÇAP için geçerli bir nesne seçiniz !");
				return;
			}
			_ = GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name;
			if (GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "Segment" && GraphicModel.graphicModel.listSelectedTypes[1].GetType().Name == "Segment")
			{
				GraphicModel.Segment segment = (GraphicModel.Segment)GraphicModel.graphicModel.listSelectedTypes[0];
				GraphicModel.Segment segment2 = (GraphicModel.Segment)GraphicModel.graphicModel.listSelectedTypes[1];
				formFeature.lblFeatureName.Text = "Angle " + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "Angle " + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(Math3D.SegmentToSegmentFullAngle(segment, segment2), 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.Angle, ref segment, ref segment2);
				formFeature.distance.result = Math.Round(Math3D.SegmentToSegmentFullAngle(segment, segment2), 3);
				formFeature.Type = FeatureType.Measurement;
			}
			NewReferenceForm.newReferenceForm.reff.listFeatures.Add(formFeature.getFeature);
			NewReferenceForm.newReferenceForm.AddPanelToForms(formFeature, autoScrolDown: true);
		}

		private void CreateGO_NOGO(ref FormMeas formFeature)
		{
			if (string.IsNullOrEmpty(tbSelectedItem1.Text))
			{
				MessageBox.Show("Lütfen Ölçüm için geçerli bir nesne seçiniz !");
				return;
			}
			if (GraphicModel.graphicModel.listSelectedTypes.Count == 0)
			{
				MessageBox.Show("Lütfen geçerli bir nesne seçiniz !");
				return;
			}
			string name = GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name;
			if (name == "PatternMatcher")
			{
				PatternMatcher pattern = (PatternMatcher)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "R " + pattern.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "R " + pattern.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(pattern.result, 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.GO_NOGO, ref pattern);
				formFeature.distance.result = Math.Round(pattern.result, 3);
				formFeature.Type = FeatureType.Measurement;
			}
			if (name == "AnomalyDetector")
			{
				AnomalyDetector anomaly = (AnomalyDetector)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "R " + anomaly.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "R " + anomaly.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(anomaly.result, 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.GO_NOGO, ref anomaly);
				formFeature.distance.result = Math.Round(anomaly.result, 3);
				formFeature.Type = FeatureType.Measurement;
			}
			if (name == "DataMatrix")
			{
				DataMatrix dMatrix = (DataMatrix)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "R " + dMatrix.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "R " + dMatrix.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(dMatrix.result, 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.GO_NOGO, ref dMatrix);
				formFeature.distance.result = Math.Round(dMatrix.result, 3);
				formFeature.Type = FeatureType.Measurement;
			}
			if (name == "ModelFinder")
			{
				ModelFinder mf = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "R " + mf.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "R " + mf.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(mf.result, 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.GO_NOGO, ref mf);
				formFeature.distance.result = Math.Round(mf.result, 3);
				formFeature.Type = FeatureType.Measurement;
			}
			if (name == "TesseractOcr")
			{
				TesseractOcr ocr = (TesseractOcr)GraphicModel.graphicModel.listSelectedTypes[0];
				formFeature.lblFeatureName.Text = "R " + ocr.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.Name = "R " + ocr.name + NewReferenceForm.CounterFormMeasurement;
				formFeature.index = NewReferenceForm.CounterFormMeasurement;
				NewReferenceForm.CounterFormMeasurement++;
				formFeature.pnlIcon.BackgroundImage = Resources.iconDistance;
				formFeature.lblResult.Visible = true;
				formFeature.lblResult.Text = Math.Round(ocr.result, 3).ToString();
				formFeature.distance = new Distance(DistanceTypeEnum.GO_NOGO, ref ocr);
				formFeature.distance.result = Math.Round(ocr.result, 3);
				formFeature.Type = FeatureType.Measurement;
			}
			NewReferenceForm.newReferenceForm.reff.listFeatures.Add(formFeature.getFeature);
			NewReferenceForm.newReferenceForm.AddPanelToForms(formFeature, autoScrolDown: true);
		}

		public double getAxisAngleOnCameraAxis(PointF Origin, PointF shaftCntr)
		{
			return Math3D.GetAngleOfLine(Origin.X, Origin.Y, shaftCntr.X, shaftCntr.Y);
		}

		private void tbSelectedItem1_Click(object sender, EventArgs e)
		{
			tbSelectedItem2.BackColor = Color.FromKnownColor(KnownColor.Control);
			tbSelectedItem1.BackColor = Color.LawnGreen;
			selectedTextBox = tbSelectedItem1;
		}

		private void tbSelectedItem2_Click(object sender, EventArgs e)
		{
			tbSelectedItem1.BackColor = Color.FromKnownColor(KnownColor.Control);
			tbSelectedItem2.BackColor = Color.LawnGreen;
			selectedTextBox = tbSelectedItem2;
		}

		private void cbProfinetTags_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnDel1_Click(object sender, EventArgs e)
		{
			if (!(selectedGeometry == "SaveImage"))
			{
				return;
			}
			using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
			{
				if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
				{
					tbSelectedItem1.Text = folderBrowserDialog.SelectedPath;
				}
			}
		}

		private void btnDel2_Click(object sender, EventArgs e)
		{
			if (!(selectedGeometry == "OCR"))
			{
				return;
			}
			using (OpenFileDialog openFileDialog = new OpenFileDialog())
			{
				if (openFileDialog.ShowDialog() == DialogResult.OK)
				{
					tbSelectedItem2.Text = openFileDialog.FileName;
				}
			}
		}

		private void cbSubFeature_SelectedIndexChanged(object sender, EventArgs e)
		{
		}
	}
}
