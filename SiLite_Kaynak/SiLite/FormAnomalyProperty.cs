using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormAnomalyProperty : Form
	{
		private FormAnomaly formAI;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormAnomalyProperty(FormAnomaly form)
		{
			Location = lastPosition;
			InitializeComponent();
			formAI = form;
			for (int i = 0; i < StartMeasurement.listCameras.Count; i++)
			{
				cbSelectedCam.Items.Add(StartMeasurement.listCameras[i].camInfo.name);
			}
		}

		private void formAIProperty_Load(object sender, EventArgs e)
		{
			cbAccuracy.Items.Clear();
			cbAccuracy.DataSource = Enum.GetValues(typeof(patternAccuracy));
			tbFeatureName.Text = formAI.lblFeatureName.Text;
			if (formAI.anomalyDetector != null)
			{
				tbAcceptenceLevel.Text = formAI.anomalyDetector.acceptenceLevel.ToString();
				cbSelectedCam.SelectedText = formAI.anomalyDetector.whichCamera.name;
				tbMaskFileName.Text = formAI.anomalyDetector.mask_file_path;
				if (formAI.anomalyDetector.useHdrImage)
				{
					cbUseHdrImage.Checked = true;
				}
				else
				{
					cbUseHdrImage.Checked = false;
				}
				if (formAI.anomalyDetector.roi != null)
				{
					tbRoiID.Text = formAI.anomalyDetector.roi.getRoiID;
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
			formAI.Location = new Point(-50, formAI.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formAI.anomalyDetector != null)
			{
				formAI.lblSearchResult.Text = formAI.anomalyDetector.result.ToString();
				formAI.anomalyDetector.acceptenceLevel = int.Parse(tbAcceptenceLevel.Text);
				if (cbUseHdrImage.Checked)
				{
					formAI.anomalyDetector.useHdrImage = true;
				}
				else
				{
					formAI.anomalyDetector.useHdrImage = false;
				}
				_ = cbAccuracy.SelectedItem;
				formAI.anomalyDetector.mask_file_path = tbMaskFileName.Text;
				int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbSelectedCam.SelectedItem);
				if (num != -1)
				{
					formAI.anomalyDetector.whichCamera = StartMeasurement.listCameras[num].camInfo;
				}
			}
			formAI.Name = tbFeatureName.Text;
			formAI.anomalyDetector.name = tbFeatureName.Text;
			formAI.lblFeatureName.Text = formAI.Name;
			formAI.Location = new Point(-50, formAI.Location.Y);
			Close();
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			if (NewReferenceForm.newReferenceForm.SelectedRoi == null || !NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				MessageBox.Show("Lütfen Kenar Yakalamak için Roi Seçiniz !!!");
			}
			else
			{
				formAI.anomalyDetector.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				tbRoiID.Text = formAI.anomalyDetector.roi.getRoiID;
				btnGetRoi.BackColor = Color.LimeGreen;
			}
			btnGetRoi.BackColor = Color.LimeGreen;
			NewReferenceForm.newReferenceForm.polygonSelectionEnable = false;
			NewReferenceForm.newReferenceForm.btnCreatePolygon.BackColor = Color.FromKnownColor(KnownColor.Transparent);
		}

		private void btnDefineModel_Click(object sender, EventArgs e)
		{
			if (formAI.anomalyDetector == null)
			{
				return;
			}
			if (formAI.anomalyDetector.roi == null)
			{
				MessageBox.Show("Lütfen önce Roi seçimini yapınız.");
				return;
			}
			double num = 0.0;
			if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera != null)
			{
				_ = StartMeasurement.SelectedCamera.isCameraOnline;
			}
			formAI.anomalyDetector.whichCamera = StartMeasurement.SelectedCamera.camInfo;
			tbModelResult.Text = num.ToString();
		}

		private void cbAccuracy_SelectedIndexChanged(object sender, EventArgs e)
		{
			object selectedItem = cbAccuracy.SelectedItem;
			if (selectedItem is patternAccuracy)
			{
				switch ((patternAccuracy)selectedItem)
				{
				}
			}
		}
	}
}
