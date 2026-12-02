using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormStereoTriangulationProperty : Form
	{
		private FormStereoTriangulation formStereoTriangulation;

		public static FormStereoTriangulationProperty formStereoTriProperty;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public static TextBox selectedTextBox;

		public bool polyEnable;

		public FormStereoTriangulationProperty(FormStereoTriangulation form)
		{
			Location = lastPosition;
			InitializeComponent();
			formStereoTriProperty = this;
			formStereoTriangulation = form;
			tbFeatureName.Text = form.lblFeatureName.Text;
			cbConstructType.SelectedIndex = 0;
		}

		private void ShowROI()
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
			formStereoTriangulation.selectedDraw = true;
			if (formStereoTriangulation.InvokeRequired)
			{
				formStereoTriangulation.Invoke((MethodInvoker)(() =>
				{
					formStereoTriangulation.Refresh();
				}));
			}
			else
			{
				formStereoTriangulation.Refresh();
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
			formStereoTriangulation.Location = new Point(-50, formStereoTriangulation.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formStereoTriangulation.lblFeatureName.Text);
			if (string.IsNullOrEmpty(tbSelectedItem1.Text) || string.IsNullOrEmpty(tbSelectedItem2.Text))
			{
				MessageBox.Show("Lütfen Triangulasyon Yapılacak Noktaları Seçiniz !!!");
				return;
			}
			int num = NewReferenceForm.newReferenceForm.reff.listFeatures.FindIndex((Feature x) => x.Type == FeatureType.laser_profiler && x.Name == tbSelectedItem1.Text);
			int num2 = NewReferenceForm.newReferenceForm.reff.listFeatures.FindIndex((Feature x) => x.Type == FeatureType.laser_profiler && x.Name == tbSelectedItem2.Text);
			if (num == -1 || num2 == -1)
			{
				MessageBox.Show("Seçmiş Olduğunu Laser Profiler bulunamadı");
				return;
			}
			LaserProfiler laserProfiler = NewReferenceForm.newReferenceForm.reff.listFeatures[num].laserProfiler;
			LaserProfiler laserProfiler2 = NewReferenceForm.newReferenceForm.reff.listFeatures[num2].laserProfiler;
			formStereoTriangulation.stereoTriangulation.profiler_1 = laserProfiler;
			formStereoTriangulation.stereoTriangulation.profiler_2 = laserProfiler2;
			if (laserProfiler == null || laserProfiler2 == null)
			{
				MessageBox.Show("Seçmiş Olduğunu Laser Profiler bulunamadı");
				return;
			}
			formStereoTriangulation.stereoTriangulation.CreatePoint3D();
			formStereoTriangulation.Name = tbFeatureName.Text;
			feature.Name = formStereoTriangulation.Name;
			formStereoTriangulation.stereoTriangulation.name = formStereoTriangulation.Name;
			formStereoTriangulation.lblFeatureName.Text = formStereoTriangulation.Name;
			if (formStereoTriangulation.stereoTriangulation != null && formStereoTriangulation.stereoTriangulation.points3D != null)
			{
				formStereoTriangulation.lblNumPoints.Text = formStereoTriangulation.stereoTriangulation.points3D.Length.ToString();
			}
			formStereoTriangulation.Location = new Point(-50, formStereoTriangulation.Location.Y);
			Close();
		}

		private void btnGetPos_Click(object sender, EventArgs e)
		{
			tbNumPoints.Text = $"{StartMeasurement.yScaleValue:000.000}";
		}

		private void btnPolyEnable_Click(object sender, EventArgs e)
		{
		}

		private void tbYPosition_TextChanged(object sender, EventArgs e)
		{
		}

		private void cbConstructType_SelectedIndexChanged(object sender, EventArgs e)
		{
			_ = cbConstructType.SelectedItem;
		}

		private void FormStereoTriangulationProperty_Load(object sender, EventArgs e)
		{
			ShowROI();
			if (formStereoTriangulation.stereoTriangulation != null)
			{
				if (formStereoTriangulation.stereoTriangulation.profiler_1 != null)
				{
					tbSelectedItem1.Text = formStereoTriangulation.stereoTriangulation.profiler_1.name;
				}
				if (formStereoTriangulation.stereoTriangulation.profiler_2 != null)
				{
					tbSelectedItem2.Text = formStereoTriangulation.stereoTriangulation.profiler_2.name;
				}
				if (formStereoTriangulation.stereoTriangulation.points3D != null)
				{
					tbNumPoints.Text = formStereoTriangulation.stereoTriangulation.points3D.Length.ToString();
				}
			}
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
	}
}
