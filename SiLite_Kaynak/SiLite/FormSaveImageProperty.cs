using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormSaveImageProperty : Form
	{
		private FormSaveImage formSaveImage;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormSaveImageProperty(FormSaveImage form)
		{
			Location = lastPosition;
			InitializeComponent();
			formSaveImage = form;
			for (int i = 0; i < StartMeasurement.listCameras.Count; i++)
			{
				cbSelectedCam.Items.Add(StartMeasurement.listCameras[i].camInfo.name);
			}
		}

		private void formSaveImageProperty_Load(object sender, EventArgs e)
		{
			tbFeatureName.Text = formSaveImage.lblFeatureName.Text;
			if (formSaveImage.saveImage != null)
			{
				cbMaskImage.Checked = formSaveImage.saveImage.maskImage;
				tbJsonFilePath.Text = formSaveImage.saveImage.mask_file_path;
				if (formSaveImage.saveImage.useHdrImage)
				{
					cbUseHdrImage.Checked = true;
				}
				else
				{
					cbUseHdrImage.Checked = false;
				}
				cbSelectedCam.SelectedText = formSaveImage.saveImage.whichCamera.name;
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
			formSaveImage.Location = new Point(-50, formSaveImage.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formSaveImage.saveImage != null)
			{
				if (cbUseHdrImage.Checked)
				{
					formSaveImage.saveImage.useHdrImage = true;
				}
				else
				{
					formSaveImage.saveImage.useHdrImage = false;
				}
				int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbSelectedCam.SelectedItem);
				if (num != -1)
				{
					formSaveImage.saveImage.whichCamera = StartMeasurement.listCameras[num].camInfo;
				}
				formSaveImage.saveImage.maskImage = cbMaskImage.Checked;
				formSaveImage.saveImage.mask_file_path = tbJsonFilePath.Text;
			}
			formSaveImage.Name = tbFeatureName.Text;
			formSaveImage.saveImage.name = tbFeatureName.Text;
			formSaveImage.lblFeatureName.Text = formSaveImage.Name;
			formSaveImage.Location = new Point(-50, formSaveImage.Location.Y);
			Close();
		}
	}
}
