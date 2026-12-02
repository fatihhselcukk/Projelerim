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
	public partial class FormDataMatrixProperty : Form
	{
		private FormDataMatrix formDataMatrix;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormDataMatrixProperty(FormDataMatrix form)
		{
			Location = lastPosition;
			InitializeComponent();
			formDataMatrix = form;
			for (int i = 0; i < Devices.dev.listPiCameras.Count; i++)
			{
				cbSelectedCam.Items.Add(Devices.dev.listPiCameras[i].Name);
			}
			LoadScannerLights();
		}

		private void LoadScannerLights()
		{
			cbTypesLights.Items.Clear();
			cbTypesLights.Items.Add("NEO_PIXEL");
			cbTypesLights.Items.Add("PLC_LED");
		}

		private void formDataMatrixProperty_Load(object sender, EventArgs e)
		{
			tbFeatureName.Text = formDataMatrix.lblFeatureName.Text;
			if (formDataMatrix.dataMatrix != null)
			{
				tbAcceptenceLevel.Text = formDataMatrix.dataMatrix.acceptenceLevel.ToString();
				if (formDataMatrix.dataMatrix.piCam != null)
				{
					cbSelectedCam.SelectedItem = formDataMatrix.dataMatrix.piCam.Name;
				}
				if (formDataMatrix.dataMatrix.roi != null)
				{
					tbRoiID.Text = formDataMatrix.dataMatrix.roi.getRoiID;
				}
				if (formDataMatrix.dataMatrix.getNewImage)
				{
					cbUseHdrImage.Checked = true;
				}
				else
				{
					cbUseHdrImage.Checked = false;
				}
				if (formDataMatrix.dataMatrix.piCam != null)
				{
					StartMeasurement.SelectedPiCam = formDataMatrix.dataMatrix.piCam;
					StartMeasurement.isRawImage = true;
				}
				cbSaveExportedImage.Checked = formDataMatrix.dataMatrix.export_image_with_code;
				cbHdrEnable.Checked = formDataMatrix.dataMatrix.hdrEnable;
				if (!string.IsNullOrEmpty(formDataMatrix.dataMatrix.searchedStr))
				{
					cbSearchText.Checked = true;
					tbSearchedText.Text = formDataMatrix.dataMatrix.searchedStr;
					tbSearchedText.ReadOnly = false;
				}
				if (!string.IsNullOrEmpty(formDataMatrix.dataMatrix.illuminationType))
				{
					cbTypesLights.SelectedItem = formDataMatrix.dataMatrix.illuminationType;
				}
				else
				{
					cbTypesLights.SelectedItem = "NEO_PIXEL";
				}
				if (string.IsNullOrEmpty(formDataMatrix.dataMatrix.lightColour))
				{
					cbLightColour.SelectedIndex = 0;
				}
				else
				{
					cbLightColour.SelectedItem = formDataMatrix.dataMatrix.lightColour;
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
			formDataMatrix.Location = new Point(-50, formDataMatrix.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formDataMatrix.dataMatrix != null)
			{
				formDataMatrix.lblSearchResult.Text = formDataMatrix.dataMatrix.result.ToString();
				formDataMatrix.dataMatrix.acceptenceLevel = int.Parse(tbAcceptenceLevel.Text);
				if (cbUseHdrImage.Checked)
				{
					formDataMatrix.dataMatrix.getNewImage = true;
				}
				else
				{
					formDataMatrix.dataMatrix.getNewImage = false;
				}
				int num = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Name == (string)cbSelectedCam.SelectedItem);
				if (num != -1)
				{
					formDataMatrix.dataMatrix.piCam = Devices.dev.listPiCameras[num];
				}
				formDataMatrix.dataMatrix.export_image_with_code = cbSaveExportedImage.Checked;
				formDataMatrix.dataMatrix.hdrEnable = cbHdrEnable.Checked;
				if (cbUseHdrImage.Checked)
				{
					formDataMatrix.dataMatrix.getNewImage = true;
					formDataMatrix.pnlGetImageIcon.Visible = true;
				}
				else
				{
					formDataMatrix.dataMatrix.getNewImage = false;
					formDataMatrix.pnlGetImageIcon.Visible = false;
				}
				if (cbSearchText.Enabled)
				{
					formDataMatrix.dataMatrix.searchedStr = tbSearchedText.Text;
				}
				if (cbTypesLights.SelectedItem != null)
				{
					formDataMatrix.dataMatrix.illuminationType = (string)cbTypesLights.SelectedItem;
				}
				if (!string.IsNullOrEmpty((string)cbLightColour.SelectedItem))
				{
					formDataMatrix.dataMatrix.lightColour = (string)cbLightColour.SelectedItem;
					MarkColourSign((string)cbLightColour.SelectedItem);
				}
			}
			formDataMatrix.Name = tbFeatureName.Text;
			formDataMatrix.dataMatrix.name = tbFeatureName.Text;
			formDataMatrix.lblFeatureName.Text = formDataMatrix.Name;
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formDataMatrix.Location = new Point(-50, formDataMatrix.Location.Y);
			Close();
		}

		private int ParseIntOrDefault(string text, int defaultValue)
		{
			if (int.TryParse(text, out var result))
			{
				return result;
			}
			return defaultValue;
		}

		private int Clamp(int value, int min, int max)
		{
			if (value < min)
			{
				return min;
			}
			if (value > max)
			{
				return max;
			}
			return value;
		}

		private void MarkColourSign(string color)
		{
			if (!string.IsNullOrEmpty(color) && formDataMatrix != null)
			{
				switch (color)
				{
				case "White":
					formDataMatrix.pnlGetImageIcon.BackColor = Color.White;
					break;
				case "Red":
					formDataMatrix.pnlGetImageIcon.BackColor = Color.Red;
					break;
				case "Green":
					formDataMatrix.pnlGetImageIcon.BackColor = Color.Green;
					break;
				case "Blue":
					formDataMatrix.pnlGetImageIcon.BackColor = Color.Blue;
					break;
				}
			}
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			if (NewReferenceForm.newReferenceForm.SelectedRoi != null && NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				formDataMatrix.dataMatrix.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				tbRoiID.Text = formDataMatrix.dataMatrix.roi.getRoiID;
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
			if (formDataMatrix.dataMatrix == null)
			{
				return;
			}
			double num = 0.0;
			if (formDataMatrix.dataMatrix.roi == null)
			{
				return;
			}
			if (StartMeasurement.SelectedPiCam != null)
			{
				Image<Gray, byte> getImage = StartMeasurement.SelectedPiCam.getImage;
				if (getImage != null)
				{
					num = formDataMatrix.dataMatrix.DefineDataMatrix(getImage);
					if (num != 0.0)
					{
						formDataMatrix.dataMatrix.isMatrixNeedUpdate = true;
					}
				}
			}
			formDataMatrix.dataMatrix.piCam = StartMeasurement.SelectedPiCam;
			tbModelResult.Text = num.ToString();
		}

		private void btnLoadModel_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.InitialDirectory = Path.Combine(Path.GetDirectoryName(Application.StartupPath), "Database");
			openFileDialog.Filter = "Data Matrix Model Dosyası |*.MCO|Tüm Desteklenen Model Dosyaları|*.MCO;*.QR|Legacy QR Model Dosyası|*.QR";
			openFileDialog.FilterIndex = 2;
			openFileDialog.Title = "Data Matrix Dosyası Seçiniz..";
			openFileDialog.Multiselect = false;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				_ = openFileDialog.FileName;
				_ = openFileDialog.SafeFileName;
			}
		}

		private void cbUseHdrImage_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void cbSearchText_CheckedChanged(object sender, EventArgs e)
		{
			if (cbSearchText.Checked)
			{
				tbSearchedText.Enabled = true;
				tbSearchedText.ReadOnly = false;
			}
			else
			{
				tbSearchedText.Enabled = false;
				tbSearchedText.ReadOnly = true;
			}
		}

		private void btnGetImage_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedScanner != null)
			{
				Task.Run(() =>
				{
					StartMeasurement.SelectedScanner.GetImage("RIGHT", jpeg: false, (uint)StartMeasurement.SelectedScanner.exposureTime);
				});
			}
			else if (formDataMatrix.dataMatrix != null && formDataMatrix.dataMatrix.piCam != null)
			{
				formDataMatrix.dataMatrix.piCam = Devices.dev.listPiCameras.Find((PiCamera x) => x.Name == (string)cbSelectedCam.SelectedItem);
				StartMeasurement.SelectedPiCam = formDataMatrix.dataMatrix.piCam;
				TriggerViaColor((string)cbLightColour.SelectedItem);
			}
		}

		private void TriggerViaColor(string color)
		{
			switch (color)
			{
			case "White":
				StartMeasurement.SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)StartMeasurement.SelectedPiCam.exposureTime);
				break;
			case "Red":
				StartMeasurement.SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)StartMeasurement.SelectedPiCam.exposureTime, jpeg: true, 90, 255, 0, 0);
				break;
			case "Green":
				StartMeasurement.SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)StartMeasurement.SelectedPiCam.exposureTime, jpeg: true, 90, 0, 255, 0);
				break;
			case "Blue":
				StartMeasurement.SelectedPiCam.TriggerCapture("MAIN_CAM", (uint)StartMeasurement.SelectedPiCam.exposureTime, jpeg: true, 90, 0, 0);
				break;
			}
		}

		private void cbSelectedCam_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cbSelectedCam.SelectedItem != null && !StartMeasurement.isProcessStarted)
			{
				if (Devices.dev.listScanners != null)
				{
					try
					{
						int num = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cbSelectedCam.SelectedItem);
						if (num != -1)
						{
							StartMeasurement.SelectedScanner = Devices.dev.listScanners[num];
							StartMeasurement.SelectedPiCam = null;
							return;
						}
					}
					catch (Exception ex)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
					}
				}
				if (Devices.dev.listPiCameras != null)
				{
					try
					{
						int num2 = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Name == (string)cbSelectedCam.SelectedItem);
						if (num2 != -1)
						{
							if (formDataMatrix.dataMatrix != null)
							{
								formDataMatrix.dataMatrix.piCam = Devices.dev.listPiCameras[num2];
							}
							StartMeasurement.SelectedPiCam = Devices.dev.listPiCameras[num2];
							StartMeasurement.SelectedScanner = null;
							return;
						}
					}
					catch (Exception ex2)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: false, isFault: false);
					}
				}
			}
			if (NewReferenceForm.newReferenceForm != null && StartMeasurement.SelectedPiCam != null)
			{
				NewReferenceForm.imageScale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)StartMeasurement.SelectedPiCam.width;
				NewReferenceForm.newReferenceForm.scale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)StartMeasurement.SelectedPiCam.width;
			}
		}
	}
}
