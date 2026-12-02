using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class ConstructionSelectForm : Form
	{
		private ROI selectedROI;

		public static ConstructionSelectForm constructForm;

		public static string selectedGeometry;

		public static TextBox selectedTextBox;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		private string selectedItem = "";

		private string constructIntersectionPoints;

		public ConstructionSelectForm()
		{
			Location = lastPosition;
			InitializeComponent();
		}

		public ConstructionSelectForm(ROI roi)
		{
			Location = lastPosition;
			InitializeComponent();
			foreach (object value in Enum.GetValues(typeof(enumConstructionType)))
			{
				cbConstructType.Items.Add(value);
			}
			selectedROI = roi;
			constructForm = this;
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

		private void cbConstructType_SelectedIndexChanged(object sender, EventArgs e)
		{
			selectedItem = cbConstructType.SelectedItem.ToString();
			selectedGeometry = selectedItem;
			if (selectedGeometry == "Circle")
			{
				label1.Visible = true;
				label3.Visible = true;
				tbSelectedItem1.Visible = true;
				tbSelectedItem2.Visible = true;
				btnDel1.Visible = true;
				btnDel2.Visible = true;
				btnAdd.Visible = true;
				tbSelectedItem1.BackColor = Color.LawnGreen;
				tbSelectedItem2.BackColor = Color.FromKnownColor(KnownColor.Control);
				selectedTextBox = tbSelectedItem1;
			}
			else if (selectedGeometry == "Point")
			{
				label1.Visible = true;
				label3.Visible = true;
				tbSelectedItem1.Visible = true;
				tbSelectedItem2.Visible = true;
				btnDel1.Visible = true;
				btnDel2.Visible = true;
				btnAdd.Visible = false;
				tbSelectedItem1.BackColor = Color.LawnGreen;
				tbSelectedItem2.BackColor = Color.FromKnownColor(KnownColor.Control);
				selectedTextBox = tbSelectedItem1;
			}
			else if (selectedGeometry == "Line")
			{
				label1.Visible = true;
				label3.Visible = true;
				tbSelectedItem1.Visible = true;
				tbSelectedItem2.Visible = true;
				btnDel1.Visible = true;
				btnDel2.Visible = true;
				btnAdd.Visible = true;
				tbSelectedItem1.BackColor = Color.LawnGreen;
				tbSelectedItem2.BackColor = Color.FromKnownColor(KnownColor.Control);
				selectedTextBox = tbSelectedItem1;
			}
			else if (selectedGeometry == "PointMax" || selectedGeometry == "PointMin")
			{
				label1.Visible = true;
				label3.Visible = false;
				tbSelectedItem1.Visible = true;
				tbSelectedItem2.Visible = false;
				btnDel1.Visible = true;
				btnDel2.Visible = false;
				btnAdd.Visible = false;
				tbSelectedItem1.BackColor = Color.LawnGreen;
				selectedTextBox = tbSelectedItem1;
			}
			else if (selectedGeometry == "LeftFallingEdge" || selectedGeometry == "RightFallingEdge")
			{
				label1.Visible = true;
				label3.Visible = false;
				tbSelectedItem1.Visible = true;
				tbSelectedItem2.Visible = true;
				btnDel1.Visible = true;
				btnDel2.Visible = true;
				tbFallingEdgeDistance.Visible = true;
				lblFallingEdge.Visible = true;
				btnAdd.Visible = false;
				tbSelectedItem1.BackColor = Color.LawnGreen;
				selectedTextBox = tbSelectedItem1;
			}
			else
			{
				label1.Visible = false;
				label3.Visible = false;
				tbSelectedItem1.Visible = false;
				tbSelectedItem2.Visible = false;
				btnDel1.Visible = false;
				btnDel2.Visible = false;
				btnAdd.Visible = false;
			}
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			constructForm = null;
			Close();
		}

		private void SegmentSelection(string type)
		{
			if (type == null)
			{
				return;
			}
			switch (type.Length)
			{
			case 8:
				switch (type[6])
				{
				case 'a':
					if (!(type == "PointMax"))
					{
						break;
					}
					if (!string.IsNullOrEmpty(tbSelectedItem1.Text))
					{
						ROI roi3 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem1.Text);
						if (roi3.edgePoints == null || roi3.edgePoints.Length == 0)
						{
							MessageBox.Show("ROI " + roi3.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						roi3.maxPoint = new MinMaxPoint(roi3.edgePoints.ToList().Find((PointF x) => x.Y == roi3.edgePoints.ToList().Min((PointF point) => point.Y)));
						if (roi3.maxPoint != null)
						{
							NewReferenceForm.newReferenceForm.reff.listMinMaxPoints.Add(roi3.maxPoint);
						}
					}
					else
					{
						if (selectedROI == null)
						{
							break;
						}
						ROI roi4 = selectedROI;
						if (roi4.edgePoints == null || roi4.edgePoints.Length == 0)
						{
							MessageBox.Show("ROI " + roi4.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						roi4.maxPoint = new MinMaxPoint(roi4.edgePoints.ToList().Find((PointF x) => x.Y == roi4.edgePoints.ToList().Min((PointF point) => point.Y)));
						if (roi4.maxPoint != null)
						{
							NewReferenceForm.newReferenceForm.reff.listMinMaxPoints.Add(roi4.maxPoint);
						}
					}
					break;
				case 'i':
					if (!(type == "PointMin"))
					{
						break;
					}
					if (!string.IsNullOrEmpty(tbSelectedItem1.Text))
					{
						ROI roi = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem1.Text);
						if (roi.edgePoints == null || roi.edgePoints.Length == 0)
						{
							MessageBox.Show("ROI " + roi.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						roi.minPoint = new MinMaxPoint(roi.edgePoints.ToList().Find((PointF x) => x.Y == roi.edgePoints.ToList().Max((PointF point) => point.Y)));
						if (roi.minPoint != null)
						{
							NewReferenceForm.newReferenceForm.reff.listMinMaxPoints.Add(roi.minPoint);
						}
					}
					else
					{
						if (selectedROI == null)
						{
							break;
						}
						ROI roi2 = selectedROI;
						if (roi2.edgePoints == null || roi2.edgePoints.Length == 0)
						{
							MessageBox.Show("ROI " + roi2.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						roi2.minPoint = new MinMaxPoint(roi2.edgePoints.ToList().Find((PointF x) => x.Y == roi2.edgePoints.ToList().Max((PointF point) => point.Y)));
						if (roi2.minPoint != null)
						{
							NewReferenceForm.newReferenceForm.reff.listMinMaxPoints.Add(roi2.minPoint);
						}
					}
					break;
				}
				break;
			case 5:
			{
				if (!(type == "Point"))
				{
					break;
				}
				ROI rOI3 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem1.Text);
				ROI rOI4 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem2.Text);
				if (!rOI3.hasAConstruction || !rOI4.hasAConstruction)
				{
					MessageBox.Show("Lütfen Roileri Yapılandırın !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					break;
				}
				if (rOI3.segment != null && rOI4.segment != null)
				{
					Measure.meas.CreateSegToSegIntersection(rOI3, rOI4);
				}
				else
				{
					Measure.meas.CreateCircleToSegmentIntersection(rOI3, rOI4);
				}
				if (rOI3.intersectionPoint2 != null || rOI4.intersectionPoint2 != null)
				{
					NewReferenceForm.newReferenceForm.reff.listIntersectPoints.Add(rOI3.intersectionPoint2);
				}
				else
				{
					NewReferenceForm.newReferenceForm.reff.listIntersectPoints.Add(rOI3.intersectionPoint);
				}
				break;
			}
			case 4:
				if (!(type == "Line"))
				{
					break;
				}
				if (constructIntersectionPoints == "InterSectionPoints")
				{
					if (!string.IsNullOrEmpty(tbSelectedItem1.Text) && !string.IsNullOrEmpty(tbSelectedItem2.Text))
					{
						IntersectionPoint Point = NewReferenceForm.newReferenceForm.reff.listIntersectPoints.Find((IntersectionPoint x) => x.ID == int.Parse(tbSelectedItem1.Text));
						IntersectionPoint Point2 = NewReferenceForm.newReferenceForm.reff.listIntersectPoints.Find((IntersectionPoint x) => x.ID == int.Parse(tbSelectedItem2.Text));
						if (Point == null || Point2 == null)
						{
							MessageBox.Show("Lütfen MinMax Noktalarını Seçiniz !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						ConstructedSegment item = new ConstructedSegment(ref Point, ref Point2);
						NewReferenceForm.newReferenceForm.reff.listConstructedSegments.Add(item);
					}
				}
				else if (constructIntersectionPoints == "MinMaxPoints")
				{
					if (!string.IsNullOrEmpty(tbSelectedItem1.Text) && !string.IsNullOrEmpty(tbSelectedItem2.Text))
					{
						MinMaxPoint Point3 = NewReferenceForm.newReferenceForm.reff.listMinMaxPoints.Find((MinMaxPoint x) => x.ID == int.Parse(tbSelectedItem1.Text));
						MinMaxPoint Point4 = NewReferenceForm.newReferenceForm.reff.listMinMaxPoints.Find((MinMaxPoint x) => x.ID == int.Parse(tbSelectedItem2.Text));
						if (Point3 == null || Point4 == null)
						{
							MessageBox.Show("Lütfen MinMax Noktalarını Seçiniz !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						ConstructedSegment item2 = new ConstructedSegment(ref Point3, ref Point4);
						NewReferenceForm.newReferenceForm.reff.listConstructedSegments.Add(item2);
					}
				}
				else if (constructIntersectionPoints == "LeftFallingEdgePoints")
				{
					if (!string.IsNullOrEmpty(tbSelectedItem1.Text) && !string.IsNullOrEmpty(tbSelectedItem2.Text))
					{
						LeftFallingEdgePoint Point5 = NewReferenceForm.newReferenceForm.reff.listLeftFallingEdgePoints.Find((LeftFallingEdgePoint x) => x.ID == int.Parse(tbSelectedItem1.Text));
						LeftFallingEdgePoint Point6 = NewReferenceForm.newReferenceForm.reff.listLeftFallingEdgePoints.Find((LeftFallingEdgePoint x) => x.ID == int.Parse(tbSelectedItem2.Text));
						if (Point5 == null || Point6 == null)
						{
							MessageBox.Show("Lütfen Düşen Kenar Noktalarını Seçiniz !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						ConstructedSegment item3 = new ConstructedSegment(ref Point5, ref Point6);
						NewReferenceForm.newReferenceForm.reff.listConstructedSegments.Add(item3);
					}
				}
				else if (constructIntersectionPoints == "RightFallingEdgePoints")
				{
					if (!string.IsNullOrEmpty(tbSelectedItem1.Text) && !string.IsNullOrEmpty(tbSelectedItem2.Text))
					{
						RightFallingEdgePoint Point7 = NewReferenceForm.newReferenceForm.reff.listRightFallingEdgePoints.Find((RightFallingEdgePoint x) => x.ID == int.Parse(tbSelectedItem1.Text));
						RightFallingEdgePoint Point8 = NewReferenceForm.newReferenceForm.reff.listRightFallingEdgePoints.Find((RightFallingEdgePoint x) => x.ID == int.Parse(tbSelectedItem2.Text));
						if (Point7 == null || Point8 == null)
						{
							MessageBox.Show("Lütfen Düşen Kenar Noktalarını Seçiniz !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
							break;
						}
						ConstructedSegment item4 = new ConstructedSegment(ref Point7, ref Point8);
						NewReferenceForm.newReferenceForm.reff.listConstructedSegments.Add(item4);
					}
				}
				else if (!string.IsNullOrEmpty(tbSelectedItem1.Text) && !string.IsNullOrEmpty(tbSelectedItem2.Text))
				{
					ROI rOI9 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem1.Text);
					ROI rOI10 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem2.Text);
					if (rOI9 == null || rOI10 == null)
					{
						MessageBox.Show("Lütfen Kesişim Noktalarını Seçiniz !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					else
					{
						Measure.meas.CreateSegmentMulti(rOI9, rOI10);
					}
				}
				else
				{
					Measure.meas.CreateSegment(selectedROI);
				}
				break;
			case 6:
				if (!(type == "Circle"))
				{
					break;
				}
				if (!string.IsNullOrEmpty(tbSelectedItem1.Text) && !string.IsNullOrEmpty(tbSelectedItem2.Text))
				{
					ROI rOI5 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem1.Text);
					ROI rOI6 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem2.Text);
					if (rOI5 == null || rOI6 == null)
					{
						MessageBox.Show("Lütfen Kesişim Noktaarını Seçiniz !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
					}
					else
					{
						Measure.meas.CreateCircleFromMultiArc(rOI5, rOI6);
					}
				}
				else
				{
					Measure.meas.CreateCircle(selectedROI);
				}
				break;
			case 3:
				if (type == "Arc")
				{
					Measure.meas.CreateArc(selectedROI);
				}
				break;
			case 15:
				if (!(type == "LeftFallingEdge"))
				{
					break;
				}
				if (!string.IsNullOrEmpty(tbSelectedItem1.Text))
				{
					ROI rOI7 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem1.Text);
					ROI roiRefer3 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem2.Text);
					if (rOI7.edgePoints == null || rOI7.edgePoints.Length == 0)
					{
						MessageBox.Show("ROI " + rOI7.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						break;
					}
					rOI7.leftFallingEdgePoint = new LeftFallingEdgePoint(rOI7, roiRefer3);
					rOI7.leftFallingEdgePoint.maxEdgeDistance = float.Parse(tbFallingEdgeDistance.Text);
					rOI7.leftFallingEdgePoint.CalculateFallingEdge();
					if (rOI7.leftFallingEdgePoint != null)
					{
						NewReferenceForm.newReferenceForm.reff.listLeftFallingEdgePoints.Add(rOI7.leftFallingEdgePoint);
					}
				}
				else
				{
					if (selectedROI == null)
					{
						break;
					}
					ROI rOI8 = selectedROI;
					ROI roiRefer4 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem2.Text);
					if (rOI8.edgePoints == null || rOI8.edgePoints.Length == 0)
					{
						MessageBox.Show("ROI " + rOI8.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						break;
					}
					rOI8.leftFallingEdgePoint = new LeftFallingEdgePoint(rOI8, roiRefer4);
					rOI8.leftFallingEdgePoint.maxEdgeDistance = float.Parse(tbFallingEdgeDistance.Text);
					rOI8.leftFallingEdgePoint.CalculateFallingEdge();
					if (rOI8.leftFallingEdgePoint != null)
					{
						NewReferenceForm.newReferenceForm.reff.listLeftFallingEdgePoints.Add(rOI8.leftFallingEdgePoint);
					}
				}
				break;
			case 16:
				if (!(type == "RightFallingEdge"))
				{
					break;
				}
				if (!string.IsNullOrEmpty(tbSelectedItem1.Text))
				{
					ROI rOI = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem1.Text);
					ROI roiRefer = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem2.Text);
					if (rOI.edgePoints == null || rOI.edgePoints.Length == 0)
					{
						MessageBox.Show("ROI " + rOI.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						break;
					}
					rOI.rightFallingEdgePoint = new RightFallingEdgePoint(rOI, roiRefer);
					rOI.rightFallingEdgePoint.maxEdgeDistance = float.Parse(tbFallingEdgeDistance.Text);
					rOI.rightFallingEdgePoint.CalculateFallingEdge();
					if (rOI.rightFallingEdgePoint != null)
					{
						NewReferenceForm.newReferenceForm.reff.listRightFallingEdgePoints.Add(rOI.rightFallingEdgePoint);
					}
				}
				else
				{
					if (selectedROI == null)
					{
						break;
					}
					ROI rOI2 = selectedROI;
					ROI roiRefer2 = NewReferenceForm.newReferenceForm.reff.ListRois.Find((ROI x) => x.getRoiID == tbSelectedItem2.Text);
					if (rOI2.edgePoints == null || rOI2.edgePoints.Length == 0)
					{
						MessageBox.Show("ROI " + rOI2.getRoiID + "İçerisinde Kenar bulunmamaktadır. Lütfen Execute Ediniz", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
						break;
					}
					rOI2.rightFallingEdgePoint = new RightFallingEdgePoint(rOI2, roiRefer2);
					rOI2.rightFallingEdgePoint.maxEdgeDistance = float.Parse(tbFallingEdgeDistance.Text);
					rOI2.rightFallingEdgePoint.CalculateFallingEdge();
					if (rOI2.rightFallingEdgePoint != null)
					{
						NewReferenceForm.newReferenceForm.reff.listRightFallingEdgePoints.Add(rOI2.rightFallingEdgePoint);
					}
				}
				break;
			}
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			SegmentSelection(selectedItem);
			constructForm = null;
			Close();
		}

		private void tbSelectedItem1_Click(object sender, EventArgs e)
		{
			tbSelectedItem1.BackColor = Color.LawnGreen;
			tbSelectedItem2.BackColor = Color.FromKnownColor(KnownColor.Control);
			selectedTextBox = tbSelectedItem1;
		}

		private void tbSelectedItem2_Click(object sender, EventArgs e)
		{
			tbSelectedItem1.BackColor = Color.FromKnownColor(KnownColor.Control);
			tbSelectedItem2.BackColor = Color.LawnGreen;
			selectedTextBox = tbSelectedItem2;
		}

		private void btnDel1_Click(object sender, EventArgs e)
		{
			tbSelectedItem1.Text = "";
			tbSelectedItem1.BackColor = Color.FromKnownColor(KnownColor.Control);
			if (selectedTextBox == tbSelectedItem1)
			{
				selectedTextBox = null;
			}
		}

		private void btnDel2_Click(object sender, EventArgs e)
		{
			tbSelectedItem2.Text = "";
			tbSelectedItem2.BackColor = Color.FromKnownColor(KnownColor.Control);
			if (selectedTextBox == tbSelectedItem2)
			{
				selectedTextBox = null;
			}
		}

		private void cbConstructPointType_SelectedIndexChanged(object sender, EventArgs e)
		{
			constructIntersectionPoints = (string)cbConstructPointType.SelectedItem;
		}
	}
}
