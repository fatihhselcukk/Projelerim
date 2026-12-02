using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormDataOCRProperty : Form
	{
		private FormDataOCR formDataOCR;

		public static FormDataOCRProperty formDataOcrProperty;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormDataOCRProperty(FormDataOCR form)
		{
			Location = lastPosition;
			InitializeComponent();
			formDataOCR = form;
			formDataOcrProperty = this;
			for (int i = 0; i < StartMeasurement.listCameras.Count; i++)
			{
				cbSelectedCam.Items.Add(StartMeasurement.listCameras[i].camInfo.name);
			}
		}

		private void formDataMatrixProperty_Load(object sender, EventArgs e)
		{
			tbFeatureName.Text = formDataOCR.lblFeatureName.Text;
			if (formDataOCR.dataOCR == null)
			{
				return;
			}
			tbAcceptenceLevel.Text = formDataOCR.dataOCR.acceptenceLevel.ToString();
			cbSelectedCam.SelectedText = formDataOCR.dataOCR.whichCamera.name;
			if (formDataOCR.dataOCR.roi != null)
			{
				tbRoiID.Text = formDataOCR.dataOCR.roi.getRoiID;
			}
			if (formDataOCR.dataOCR.useHdrImage)
			{
				cbUseHdrImage.Checked = true;
			}
			else
			{
				cbUseHdrImage.Checked = false;
			}
			if (formDataOCR.dataOCR.dataMatrix != null)
			{
				tbDataMatrixName.Text = formDataOCR.dataOCR.dataMatrix.name;
			}
			if (formDataOCR.dataOCR.listOcrForCombining.Count > 0)
			{
				cbOcrCombineEnabled.Checked = true;
				for (int i = 0; i < formDataOCR.dataOCR.listOcrForCombining.Count; i++)
				{
					lbOcrFeatures.Items.Add(formDataOCR.dataOCR.listOcrForCombining[i].name);
				}
			}
			else
			{
				cbOcrCombineEnabled.Checked = false;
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
			formDataOCR.Location = new Point(-50, formDataOCR.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formDataOCR.dataOCR != null)
			{
				formDataOCR.lblSearchResult.Text = formDataOCR.dataOCR.result.ToString();
				formDataOCR.dataOCR.acceptenceLevel = int.Parse(tbAcceptenceLevel.Text);
				if (cbUseHdrImage.Checked)
				{
					formDataOCR.dataOCR.useHdrImage = true;
				}
				else
				{
					formDataOCR.dataOCR.useHdrImage = false;
				}
				int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbSelectedCam.SelectedItem);
				if (num != -1)
				{
					formDataOCR.dataOCR.whichCamera = StartMeasurement.listCameras[num].camInfo;
				}
				if (!string.IsNullOrEmpty(tbDataMatrixName.Text))
				{
					int num2 = DahsBoardForm.reff.listFeatures.FindIndex((Feature x) => x.Name == tbDataMatrixName.Text);
					if (num2 != -1 && DahsBoardForm.reff.listFeatures[num2].dataMatrix != null)
					{
						formDataOCR.dataOCR.dataMatrix = DahsBoardForm.reff.listFeatures[num2].dataMatrix;
					}
				}
				if (lbOcrFeatures.Items.Count > 0)
				{
					formDataOCR.dataOCR.listOcrForCombining.Clear();
					int i;
					for (i = 0; i < lbOcrFeatures.Items.Count; i++)
					{
						int num3 = DahsBoardForm.reff.listFeatures.FindIndex((Feature x) => x.dataOCR != null && x.dataOCR.name == lbOcrFeatures.Items[i].ToString());
						if (num3 != -1)
						{
							formDataOCR.dataOCR.listOcrForCombining.Add(DahsBoardForm.reff.listFeatures[num3].dataOCR);
							continue;
						}
						MessageBox.Show("ilgili Nesneye erişilemedi !!!");
						return;
					}
					cbOcrCombineEnabled.Checked = true;
				}
			}
			formDataOCR.Name = tbFeatureName.Text;
			formDataOCR.dataOCR.name = tbFeatureName.Text;
			formDataOCR.lblFeatureName.Text = formDataOCR.Name;
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formDataOCR.Location = new Point(-50, formDataOCR.Location.Y);
			Close();
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			if (NewReferenceForm.newReferenceForm.SelectedRoi != null && NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				formDataOCR.dataOCR.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				tbRoiID.Text = formDataOCR.dataOCR.roi.getRoiID;
				btnGetRoi.BackColor = Color.LimeGreen;
				NewReferenceForm.newReferenceForm.btnRoi.BackColor = Color.FromArgb(36, 36, 49);
			}
			else
			{
				MessageBox.Show("Lütfen Kenar Yakalamak için Roi Seçiniz !!!");
			}
		}

		private void btnDefineModel_Click(object sender, EventArgs e)
		{
			if (formDataOCR.dataOCR == null)
			{
				return;
			}
			double num = 0.0;
			if (formDataOCR.dataOCR.roi == null)
			{
				return;
			}
			if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				num = formDataOCR.dataOCR.DefineOCR(StartMeasurement.SelectedCamera.getImage);
				if (num != 0.0)
				{
					formDataOCR.dataOCR.isPatternNeedUpdate = true;
				}
			}
			formDataOCR.dataOCR.whichCamera = StartMeasurement.SelectedCamera.camInfo;
			tbModelResult.Text = num.ToString();
		}

		private void btnLoadModel_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.InitialDirectory = Path.Combine(Path.GetDirectoryName(Application.StartupPath), "Database");
			openFileDialog.Filter = "Data Matrix Dosyası |*.MCO| MCode Dosyası|*.MCO";
			openFileDialog.FilterIndex = 2;
			openFileDialog.Title = "Data Matrix Dosyası Seçiniz..";
			openFileDialog.Multiselect = false;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				_ = openFileDialog.FileName;
				string safeFileName = openFileDialog.SafeFileName;
				if (formDataOCR.dataOCR != null)
				{
					tbModelPathName.Text = safeFileName;
				}
			}
		}

		private void cbUseHdrImage_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void cbOcrCombineEnabled_CheckedChanged(object sender, EventArgs e)
		{
			if (!cbOcrCombineEnabled.Checked && MessageBox.Show("Birleştirilmiş OCR Nesneler silinecek. Emin misiniz ?", "UYARI", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				formDataOCR.dataOCR.listOcrForCombining.Clear();
				lbOcrFeatures.Items.Clear();
			}
		}
	}
}
