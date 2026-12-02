using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormBlobProperty : Form
	{
		private FormBlob formBlob;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormBlobProperty(FormBlob form)
		{
			Location = lastPosition;
			InitializeComponent();
			formBlob = form;
			for (int i = 0; i < StartMeasurement.listCameras.Count; i++)
			{
				cbSelectedCam.Items.Add(StartMeasurement.listCameras[i].camInfo.name);
			}
			cbBlobSelectType.Items.AddRange(Enum.GetValues(typeof(enumBlobSelectType)).Cast<object>().ToArray());
		}

		private void formBlobProperty_Load(object sender, EventArgs e)
		{
			tbFeatureName.Text = formBlob.lblFeatureName.Text;
			if (formBlob.blobFinder != null)
			{
				tbAcceptenceLevel.Text = formBlob.blobFinder.acceptenceLevel.ToString();
				if (formBlob.blobFinder.roi != null)
				{
					tbRoiID.Text = formBlob.blobFinder.roi.getRoiID;
				}
				if (formBlob.blobFinder.useHdrImage)
				{
					cbUseHdrImage.Checked = true;
				}
				else
				{
					cbUseHdrImage.Checked = false;
				}
				cbSelectedCam.SelectedText = formBlob.blobFinder.whichCamera.name;
				cbBlobSelectType.SelectedItem = Enum.Parse(typeof(enumBlobSelectType), formBlob.blobFinder.selectType.ToString());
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
			formBlob.Location = new Point(-50, formBlob.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formBlob.blobFinder != null)
			{
				formBlob.lblSearchResult.Text = formBlob.blobFinder.result.ToString();
				formBlob.blobFinder.acceptenceLevel = int.Parse(tbAcceptenceLevel.Text);
				if (cbUseHdrImage.Checked)
				{
					formBlob.blobFinder.useHdrImage = true;
				}
				else
				{
					formBlob.blobFinder.useHdrImage = false;
				}
				int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbSelectedCam.SelectedItem);
				if (num != -1)
				{
					formBlob.blobFinder.whichCamera = StartMeasurement.listCameras[num].camInfo;
				}
				formBlob.blobFinder.selectType = (enumBlobSelectType)cbBlobSelectType.SelectedItem;
				if (formBlob.blobFinder.roi != null)
				{
					formBlob.blobFinder.roi.blobFinder = formBlob.blobFinder;
				}
			}
			formBlob.Name = tbFeatureName.Text;
			formBlob.blobFinder.name = tbFeatureName.Text;
			formBlob.lblFeatureName.Text = formBlob.Name;
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formBlob.Location = new Point(-50, formBlob.Location.Y);
			Close();
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			if (NewReferenceForm.newReferenceForm.SelectedRoi != null && NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				formBlob.blobFinder.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				tbRoiID.Text = formBlob.blobFinder.roi.getRoiID;
				btnGetRoi.BackColor = Color.LimeGreen;
				NewReferenceForm.newReferenceForm.btnRoi.BackColor = Color.FromArgb(36, 36, 49);
				NewReferenceForm.newReferenceForm.btnCircleMarker.BackColor = Color.FromArgb(36, 36, 49);
			}
			else
			{
				MessageBox.Show("Lütfen Kenar Yakalamak için Roi veya Circle Marker Seçiniz !!!");
			}
		}

		private void btnDefineModel_Click(object sender, EventArgs e)
		{
			if (formBlob.blobFinder == null)
			{
				return;
			}
			double num = 0.0;
			if (formBlob.blobFinder.roi != null)
			{
				if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
				{
					num = ((!Config.conf.hdrImageEnable) ? formBlob.blobFinder.ExecuteBlobFinder(StartMeasurement.SelectedCamera.getImage) : formBlob.blobFinder.ExecuteBlobFinder(StartMeasurement.SelectedCamera.getHdrImage));
					if (num != 0.0)
					{
						formBlob.blobFinder.isBlobNeedUpdate = true;
					}
					tbNfoundModel.Text = formBlob.blobFinder.numberOfBlobsFound.ToString();
				}
				formBlob.blobFinder.whichCamera = StartMeasurement.SelectedCamera.camInfo;
				tbModelResult.Text = num.ToString();
			}
			else
			{
				MessageBox.Show("Lütfen önce Roi seçimini yapınız.");
			}
		}

		private void cbUseHdrImage_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void cbSearchShape_SelectedIndexChanged(object sender, EventArgs e)
		{
			formBlob.blobFinder.selectType = (enumBlobSelectType)cbBlobSelectType.SelectedItem;
		}
	}
}
