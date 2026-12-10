using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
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
			// USB kameralar + ağ kameraları (PiCam / Hikrobot)
			foreach (string name in CameraSource.ListNames())
			{
				cbSelectedCam.Items.Add(name);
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
			string camName = CameraSource.StepCameraName(formDataOCR.dataOCR.piCamIp, formDataOCR.dataOCR.whichCamera);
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
			tbModelPathName.Text = formDataOCR.dataOCR.expectedText ?? "";
			tbModelResult.Text = formDataOCR.dataOCR.text ?? "";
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
				formDataOCR.dataOCR.expectedText = tbModelPathName.Text.Trim();
				if (cbUseHdrImage.Checked)
				{
					formDataOCR.dataOCR.useHdrImage = true;
				}
				else
				{
					formDataOCR.dataOCR.useHdrImage = false;
				}
				CameraSource source = CameraSource.FromName(cbSelectedCam.SelectedItem as string);
				if (source != null)
				{
					source.SaveTo(out formDataOCR.dataOCR.piCamIp, out formDataOCR.dataOCR.whichCamera);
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

		/// <summary>Seçili kamera (listeden; yoksa ana ekranda seçili kamera).</summary>
		private CameraSource TeachCamera => CameraSource.FromName(cbSelectedCam.SelectedItem as string) ?? CameraSource.Current();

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
			btnTrig.Enabled = false;
			btnDefineModel.Enabled = false;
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
						btnTrig.Enabled = true;
						btnDefineModel.Enabled = true;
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

		/// <summary>Oku / Tanımla: kameradan yeni görüntü alır, ROI'deki yazıyı PaddleOCR ile okur; Beklenen boşsa okunanla doldurur.</summary>
		private void btnDefineModel_Click(object sender, EventArgs e)
		{
			TesseractOcr ocr = formDataOCR.dataOCR;
			if (ocr == null)
			{
				return;
			}
			if (ocr.roi == null)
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
			cam.SaveTo(out ocr.piCamIp, out ocr.whichCamera);
			cam.MakeCurrent();
			btnDefineModel.Enabled = false;
			btnTrig.Enabled = false;
			btnOK.Enabled = false;
			Task.Run(() =>
			{
				string read = null;
				string error = null;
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
							read = ocr.ReadText(image);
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
						btnDefineModel.Enabled = true;
						btnTrig.Enabled = true;
						btnOK.Enabled = true;
						NewReferenceForm.newReferenceForm?.pBoxProfile.Invalidate();
						if (error != null)
						{
							MessageBox.Show("OCR: " + error);
							return;
						}
						tbModelResult.Text = read;
						if (string.IsNullOrEmpty(read))
						{
							MessageBox.Show("ROI içinde yazı okunamadı. ROI'yi yazıya göre ayarlayın, ışığı/odağı kontrol edin.");
							return;
						}
						ocr.isPatternNeedUpdate = true;
						if (string.IsNullOrWhiteSpace(tbModelPathName.Text))
						{
							tbModelPathName.Text = read;
						}
						MessageBox.Show("Okunan: " + read + "\nGüven: %" + (ocr.lastConfidence * 100f).ToString("F1") + "\n\nBeklenen kutusunda değişken kısımları ? (tek karakter) ya da * (herhangi) ile değiştirebilirsiniz.\nDüzenli ifade için regex: ile başlayın. Boş bırakılırsa her okunan metin kabul edilir.");
					}));
				}
				catch
				{
				}
			});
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
