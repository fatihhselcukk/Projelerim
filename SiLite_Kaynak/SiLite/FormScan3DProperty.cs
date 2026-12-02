using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormScan3DProperty : Form
	{
		private FormScan3D formScan3D;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormScan3DProperty(FormScan3D form)
		{
			Location = lastPosition;
			InitializeComponent();
			formScan3D = form;
			if (Devices.dev.listScanners != null)
			{
				for (int i = 0; i < Devices.dev.listScanners.Count; i++)
				{
					cbSelectedCam.Items.Add(Devices.dev.listScanners[i].Name);
				}
			}
		}

		private void FormModelProperty_Load(object sender, EventArgs e)
		{
			cbAccuracy.Items.Clear();
			cbAccuracy.DataSource = Enum.GetValues(typeof(patternAccuracy));
			tbFeatureName.Text = formScan3D.lblFeatureName.Text;
			if (formScan3D.scan3D != null)
			{
				cbSelectedCam.SelectedText = formScan3D.scan3D.scanner.Name;
				if (formScan3D.scan3D.scanner != null)
				{
					cbSelectedCam.SelectedText = formScan3D.scan3D.scanner.Name;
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
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formScan3D.Location = new Point(-50, formScan3D.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formScan3D.scan3D != null)
			{
				formScan3D.lblSearchResult.Text = formScan3D.scan3D.result.ToString();
				if (Devices.dev.listScanners != null)
				{
					int num = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cbSelectedCam.SelectedItem);
					if (num != -1)
					{
						formScan3D.scan3D.scanner = Devices.dev.listScanners[num];
					}
				}
			}
			formScan3D.Name = tbFeatureName.Text;
			formScan3D.scan3D.name = tbFeatureName.Text;
			formScan3D.lblFeatureName.Text = formScan3D.Name;
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formScan3D.Location = new Point(-50, formScan3D.Location.Y);
			Close();
		}

		private void btnDefineModel_Click(object sender, EventArgs e)
		{
		}

		private void cbUseHdrImage_CheckedChanged(object sender, EventArgs e)
		{
		}
	}
}
