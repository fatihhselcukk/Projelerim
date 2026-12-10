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
			// USB kameralar + ağ kameraları (PiCam / Hikrobot)
			foreach (string name in CameraSource.ListNames())
			{
				cbSelectedCam.Items.Add(name);
			}
			ToolTip tips = new ToolTip();
			tips.SetToolTip(nudSensitivity, "100 = öğretilen eşik. Büyüttükçe daha küçük farklar da anomali sayılır\n(çok büyütülürse iyi parçalar da hatalı çıkabilir). Kabul % ile birlikte çalışır.");
			tips.SetToolTip(btnIgnoreAreas, "ROI içinde bakılmayacak alanları fareyle çizin (yazı, parlama, değişken bölgeler).\nBu alanlar skora ve eşiğe katılmaz; eşik düşer, model daha hassas olur.");
		}

		private void formAIProperty_Load(object sender, EventArgs e)
		{
			cbAccuracy.Items.Clear();
			cbAccuracy.DataSource = Enum.GetValues(typeof(patternAccuracy));
			tbFeatureName.Text = formAI.lblFeatureName.Text;
			if (formAI.anomalyDetector != null)
			{
				tbAcceptenceLevel.Text = formAI.anomalyDetector.acceptenceLevel.ToString();
				string camName = CameraSource.StepCameraName(formAI.anomalyDetector.piCamIp, formAI.anomalyDetector.whichCamera);
				if (string.IsNullOrEmpty(camName))
				{
					// Adımın kamerası yoksa ana ekranda seçili kamera gelsin (liste boş görünmesin)
					camName = CameraSource.Current()?.Name;
				}
				if (!string.IsNullOrEmpty(camName) && cbSelectedCam.Items.Contains(camName))
				{
					cbSelectedCam.SelectedItem = camName;
				}
				else if (cbSelectedCam.Items.Count == 1)
				{
					cbSelectedCam.SelectedIndex = 0;
				}
				tbMaskFileName.Text = formAI.anomalyDetector.mask_file_path;
				cbGetNewImage.Checked = formAI.anomalyDetector.getNewImage;
				nudSensitivity.Value = formAI.anomalyDetector.SensitivityPercent;
				UpdateIgnoreText();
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
				formAI.anomalyDetector.sensitivity = (int)nudSensitivity.Value;
				CameraSource source = CameraSource.FromName(cbSelectedCam.SelectedItem as string);
				if (source != null)
				{
					source.SaveTo(out formAI.anomalyDetector.piCamIp, out formAI.anomalyDetector.whichCamera);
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

		/// <summary>Seçili kamera (listeden; yoksa ana ekranda seçili kamera).</summary>
		private CameraSource TeachCamera => CameraSource.FromName(cbSelectedCam.SelectedItem as string) ?? CameraSource.Current();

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

		/// <summary>Trig: Cam'da seçili kameradan yeni görüntü alır; ana ekranda ve Yeni Referans'ta görünür (ROI çizmek için).</summary>
		private void btnTrig_Click(object sender, EventArgs e)
		{
			CameraSource cam = TeachCamera;
			if (cam == null)
			{
				MessageBox.Show("Kamera seçilmemiş. Cam listesinden kamerayı seçin.");
				return;
			}
			cam.ShowOnScreen();
			SetTeachButtonsEnabled(enabled: false);
			lblAiStatus.Text = "Görüntü alınıyor (" + cam.Name + ")...";
			Task.Run(() =>
			{
				string error = null;
				Image<Gray, byte> image = null;
				try
				{
					image = cam.Grab(newImage: true, out error);
				}
				catch (Exception ex)
				{
					error = ex.Message;
				}
				bool ok = image != null;
				image?.Dispose();
				try
				{
					BeginInvoke((MethodInvoker)(() =>
					{
						SetTeachButtonsEnabled(enabled: true);
						UpdateAiStatus();
						if (!ok)
						{
							MessageBox.Show("Görüntü alınamadı: " + error + ".");
						}
						DahsBoardForm.refreshDashBoardImage = true;
						NewReferenceForm.newReferenceForm?.pBoxProfile.Invalidate();
					}));
				}
				catch
				{
				}
			});
		}

		private void SetTeachButtonsEnabled(bool enabled)
		{
			btnTrig.Enabled = enabled;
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
			CameraSource cam = TeachCamera;
			if (cam == null)
			{
				MessageBox.Show("Kamera seçilmemiş. Cam listesinden kamerayı seçin.");
				return;
			}
			if (cam.Usb != null && !cam.Usb.isCameraOnline)
			{
				MessageBox.Show(cam.Name + " bağlı değil.");
				return;
			}
			cam.SaveTo(out ad.piCamIp, out ad.whichCamera);
			cam.MakeCurrent();
			SetTeachButtonsEnabled(enabled: false);
			lblAiStatus.Text = "Görüntü alınıyor (" + cam.Name + ")...";
			Task.Run(() =>
			{
				string error = null;
				double percent = -1.0;
				try
				{
					Image<Gray, byte> image = cam.Grab(newImage: true, out string grabError);
					if (image == null)
					{
						error = "Görüntü alınamadı: " + grabError + ".";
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

		private void UpdateIgnoreText()
		{
			int count = formAI.anomalyDetector?.IgnoreShapeCount ?? 0;
			tbIgnoreAreas.Text = (count == 0) ? "Yok" : (count + " alan");
		}

		/// <summary>Kamera listesinde seçili kameranın son görüntüsü (yeni çekim yapmaz); yoksa null. Kopyadır.</summary>
		private Image<Gray, byte> LastCameraImage()
		{
			CameraSource cam = TeachCamera;
			if (cam == null)
			{
				return null;
			}
			if (cam.Pi != null)
			{
				return cam.Pi.getImage;
			}
			return (cam.Usb != null && cam.Usb.isCameraOnline) ? cam.Usb.getImage : null;
		}

		/// <summary>Bakma Alanı > Düzenle: ROI görüntüsü üstünde bakılmayacak alanları çizdirir.</summary>
		private void btnIgnoreAreas_Click(object sender, EventArgs e)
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
			Image<Gray, byte> crop = null;
			try
			{
				using (Image<Gray, byte> image = LastCameraImage())
				{
					if (image != null)
					{
						crop = ad.CropRoi(image);
					}
				}
			}
			catch (Exception)
			{
				crop = null;
			}
			if (crop == null)
			{
				crop = ad.LastTeachSampleCopy();
			}
			if (crop == null)
			{
				MessageBox.Show("Önce Trig ile görüntü alın: bakılmayacak alanlar ROI görüntüsünün üstüne çizilir.");
				return;
			}
			Bitmap heat = null;
			try
			{
				Bitmap last = ad.heatmap;
				if (last != null && ad.heatmapRect.Size == crop.Size)
				{
					heat = new Bitmap(last);
				}
			}
			catch (Exception)
			{
				heat = null;
			}
			using (crop)
			using (heat)
			using (AnomalyMaskForm form = new AnomalyMaskForm(ad, crop, heat))
			{
				if (form.ShowDialog(this) != DialogResult.OK)
				{
					return;
				}
				ad.ignoreShapes = form.Shapes;
				ad.ignoreAreas = null;
				UpdateIgnoreText();
				string text = "[Anomali:" + ad.name + "] Bakılmayacak alan: " + ((ad.IgnoreShapeCount == 0) ? "yok" : (ad.IgnoreShapeCount + " alan"));
				if (ad.IsTrained)
				{
					text += ad.model.CanRethreshold
						? $", eşik {ad.model.threshold:F3} → {ad.model.ThresholdFor(ad.IgnoreCells(crop.Size)):F3}"
						: " (model bu özellikten önce öğretildi: eşiğin düşmesi için örnekleri ekleyip yeniden öğretin)";
				}
				UpdateErrorInfo.ShowOnRunInfo(text, clearBeforeText: false, isFault: false);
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
