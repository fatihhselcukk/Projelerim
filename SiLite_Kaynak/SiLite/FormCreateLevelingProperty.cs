using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormCreateLevelingProperty : Form
	{
		private FormCreateLeveling formLevel;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormCreateLevelingProperty(FormCreateLeveling form)
		{
			Location = lastPosition;
			InitializeComponent();
			formLevel = form;
			tbFeatureName.Text = form.lblFeatureName.Text;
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
			formLevel.Location = new Point(-50, formLevel.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formLevel.lblFeatureName.Text);
			if (tbNumPoints.Text == "" || tbNumPoints.Text == "0")
			{
				MessageBox.Show("Lütfen bir ROI Seçiniz !!!");
				return;
			}
			formLevel.Name = tbFeatureName.Text;
			formLevel.leveling = feature.leveling;
			formLevel.lblFeatureName.Text = formLevel.Name;
			formLevel.lblNumPoints.Text = tbNumPoints.Text;
			if (feature != null)
			{
				feature.Name = formLevel.Name;
			}
			formLevel.Location = new Point(-50, formLevel.Location.Y);
			Close();
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			if (NewReferenceForm.newReferenceForm.SelectedRoi == null || !NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				MessageBox.Show("Lütfen Kenar Yakalamak için Roi Seçiniz !!!");
				return;
			}
			formLevel.leveling.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
			PointF[] insidePoints = formLevel.leveling.roi.getInsidePoints(StartMeasurement.laserPoints.ToArray());
			if (insidePoints != null && insidePoints.Length != 0)
			{
				tbNumPoints.Text = insidePoints.Length.ToString();
			}
			else
			{
				tbNumPoints.Text = "0";
			}
			btnGetRoi.BackColor = Color.LimeGreen;
		}

		private void ShowROI()
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
			if (formLevel.leveling.roi != null)
			{
				NewReferenceForm.newReferenceForm.selectedRoiID = formLevel.leveling.roi.getRoiID;
				tbNumPoints.BackColor = Color.LimeGreen;
				if (formLevel.leveling.points != null)
				{
					tbNumPoints.Text = formLevel.leveling.points.Length.ToString();
				}
			}
			else
			{
				NewReferenceForm.newReferenceForm.selectedRoiID = "";
			}
			formLevel.selectedDraw = true;
			if (formLevel.InvokeRequired)
			{
				formLevel.Invoke((MethodInvoker)(() =>
				{
					formLevel.Refresh();
				}));
			}
			else
			{
				formLevel.Refresh();
			}
		}

		private void FormCreateCenteringProperty_Load(object sender, EventArgs e)
		{
			ShowROI();
		}

		private void tbNumPoints_MouseClick(object sender, MouseEventArgs e)
		{
			tbNumPoints.BackColor = Color.LimeGreen;
			if (formLevel.leveling.roi != null)
			{
				NewReferenceForm.newReferenceForm.selectedRoiID = formLevel.leveling.roi.getRoiID;
			}
		}
	}
}
