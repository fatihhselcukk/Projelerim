using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	[Serializable]
	public partial class FormPlaneProperty : Form
	{
		private FormPlane formPlane;

		public static FormPlaneProperty formPlaneProperty;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public static ListBox selectedListBox;

		public FormPlaneProperty(FormPlane form)
		{
			Location = lastPosition;
			InitializeComponent();
			formPlane = form;
			formPlaneProperty = this;
			tbFeatureName.Text = form.lblFeatureName.Text;
			cbSubFeature.SelectedIndex = 0;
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
			formPlane.Location = new Point(-50, formPlane.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (lbSelectedItems.Items.Count == 0)
			{
				MessageBox.Show("Lütfen Düzlem Oluşturmak için 3D Noktaları Seçiniz !");
				return;
			}
			int[] array = new int[lbSelectedItems.Items.Count];
			int i;
			for (i = 0; i < lbSelectedItems.Items.Count; i++)
			{
				array[i] = NewReferenceForm.newReferenceForm.reff.listFeatures.FindIndex((Feature x) => x.Type == FeatureType.stereo_triangulation && x.Name == (string)lbSelectedItems.Items[i]);
			}
			if (array.Contains(-1))
			{
				MessageBox.Show("Belirtilen Stereo Triangulation Argümanlara Erişilemedi !");
				return;
			}
			List<StereoTriangulation> list = new List<StereoTriangulation>();
			for (int num = 0; num < array.Length; num++)
			{
				list.Add(NewReferenceForm.newReferenceForm.reff.listFeatures[array[num]].stereoTriangulation);
			}
			if (list.Find((StereoTriangulation x) => x.points3D == null) == null)
			{
				List<Point3D> list2 = new List<Point3D>();
				for (int num2 = 0; num2 < list.Count; num2++)
				{
					list2.AddRange(list[num2].points3D);
				}
				formPlane.plane3d.fittedPlane = Plane3d.FitPlane(list2);
				formPlane.plane3d.stereoTriangulations = list;
				formPlane.lblNumPoints.Text = formPlane.plane3d.fittedPlane.d.ToString();
				formPlane.Name = tbFeatureName.Text;
				formPlane.plane3d.name = tbFeatureName.Text;
				formPlane.lblFeatureName.Text = formPlane.Name;
				formPlane.Location = new Point(-50, formPlane.Location.Y);
				Close();
			}
		}

		private void FormCreateCenteringProperty_Load(object sender, EventArgs e)
		{
		}

		private void lbSelectedItems_DoubleClick(object sender, EventArgs e)
		{
			selectedListBox.Items.Clear();
		}

		private void lbSelectedItems_Click(object sender, EventArgs e)
		{
			selectedListBox = lbSelectedItems;
			selectedListBox.BackColor = Color.LimeGreen;
		}
	}
}
