using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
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
				if (formAI.anomalyDetector.whichCamera != null)
				{
					cbSelectedCam.SelectedItem = formAI.anomalyDetector.whichCamera.name;
				}
				tbMaskFileName.Text = formAI.anomalyDetector.mask_file_path;
				cbGetNewImage.Checked = formAI.anomalyDetector.getNewImage;
				tbModelResult.Text = formAI.anomalyDetector.result.ToString("F1");
				UpdateAiStatus();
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
				formAI.anomalyDetector.getNewImage = cbGetNewImage.Checked;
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

		/// <summary>Seçili kamera (listeden; yoksa programın seçili kamerası).</summary>
		private Camera TeachCamera => StartMeasurement.FindUsbCamera(cbSelectedCam.SelectedItem as string) ?? StartMeasurement.SelectedCamera;

		private void UpdateAiStatus()
		{
			AnomalyDetector ad = formAI.anomalyDetector;
			if (ad == null)
			{
				return;
			}
			tbNfoundModel.Text = ad.TeachSampleCount.ToString();
			lblAiStatus.Text = "Model: " + ((ad.model != null) ? ad.model.ToString() : "öğretilmedi") + "  |  bekleyen örnek: " + ad.TeachSampleCount;
			lblAiStatus.ForeColor = ad.IsTrained ? Color.LimeGreen : Color.Silver;
		}

		private void SetTeachButtonsEnabled(bool enabled)
		{
			btnDefineModel.Enabled = enabled;
			btnTrain.Enabled = enabled;
			btnClearSamples.Enabled = enabled;
			btnOK.Enabled = enabled;
		}

		/// <summary>İyi Parça Ekle: kameradan yeni görüntü alır, ROI'sini öğretme listesine ekler. Model öğretilmişse benzerliği de gösterir.</summary>
		private void btnDefineModel_Click(object sender, EventArgs e)
		{
			AnomalyDetector ad = formAI.anomalyDetector;
			if (ad == null)
			{
				return;
			}
			if (ad.roi == null)
			{
				MessageBox.Show("Lütfen önce Roi seçimini yapınız.");
				return;
			}
			Camera cam = TeachCamera;
			if (cam == null || !cam.isCameraOnline)
			{
				MessageBox.Show("Kamera bağlı değil.");
				return;
			}
			ad.whichCamera = cam.camInfo;
			StartMeasurement.SelectedCamera = cam;
			SetTeachButtonsEnabled(enabled: false);
			lblAiStatus.Text = "Görüntü alınıyor...";
			Task.Run(() =>
			{
				string error = null;
				double percent = -1.0;
				try
				{
					cam.CaptureImage();
					Image<Gray, byte> image = cam.getImage;
					if (image == null)
					{
						error = "Görüntü alınamadı (" + cam.camInfo.name + ").";
					}
					else
					{
						using (image)
						{
							ad.AddTeachSample(image);
							if (ad.IsTrained)
							{
								percent = ad.Check(image);
							}
						}
					}
				}
				catch (Exception ex)
				{
					error = ex.Message;
				}
				try
				{
					BeginInvoke((MethodInvoker)(() =>
					{
						SetTeachButtonsEnabled(enabled: true);
						UpdateAiStatus();
						if (percent >= 0.0)
						{
							tbModelResult.Text = percent.ToString("F1");
						}
						if (error != null)
						{
							MessageBox.Show(error);
						}
						NewReferenceForm.newReferenceForm?.pBoxProfile.Invalidate();
					}));
				}
				catch
				{
				}
			});
		}

		/// <summary>Öğret: eklenen iyi parça örnekleriyle PatchCore modelini kurar (arka planda).</summary>
		private void btnTrain_Click(object sender, EventArgs e)
		{
			AnomalyDetector ad = formAI.anomalyDetector;
			if (ad == null)
			{
				return;
			}
			if (ad.TeachSampleCount < PatchCoreModel.MinSamples)
			{
				MessageBox.Show("En az " + PatchCoreModel.MinSamples + " iyi parça örneği ekleyin (önerilen 10 ve üzeri).\nHer örnekte farklı bir İYİ parça kullanın.");
				return;
			}
			if (ad.IsTrained && MessageBox.Show("Mevcut model yeni örneklerle değiştirilecek. Devam edilsin mi?", "Öğret", MessageBoxButtons.YesNo) != DialogResult.Yes)
			{
				return;
			}
			SetTeachButtonsEnabled(enabled: false);
			Task.Run(() =>
			{
				string summary = null;
				string error = null;
				try
				{
					summary = ad.Train((string step) =>
					{
						try
						{
							BeginInvoke((MethodInvoker)(() => lblAiStatus.Text = step));
						}
						catch
						{
						}
					});
				}
				catch (Exception ex)
				{
					error = ex.Message;
				}
				try
				{
					BeginInvoke((MethodInvoker)(() =>
					{
						SetTeachButtonsEnabled(enabled: true);
						UpdateAiStatus();
						if (error != null)
						{
							MessageBox.Show("Öğretme başarısız: " + error);
						}
						else
						{
							tbModelResult.Text = "";
							UpdateErrorInfo.ShowOnRunInfo("[Anomali:" + ad.name + "] Öğretildi: " + summary, clearBeforeText: false, isFault: false);
						}
					}));
				}
				catch
				{
				}
			});
		}

		private void btnClearSamples_Click(object sender, EventArgs e)
		{
			AnomalyDetector ad = formAI.anomalyDetector;
			if (ad == null || ad.TeachSampleCount == 0)
			{
				return;
			}
			if (MessageBox.Show("Bekleyen " + ad.TeachSampleCount + " örnek silinecek (öğretilmiş model kalır). Emin misiniz?", "Sıfırla", MessageBoxButtons.YesNo) == DialogResult.Yes)
			{
				ad.ClearTeachSamples();
				UpdateAiStatus();
			}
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
