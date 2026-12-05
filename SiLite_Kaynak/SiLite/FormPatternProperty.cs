using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormPatternProperty : Form
	{
		private FormPattern formPattern;

		public static FormPatternProperty formPatternProperty;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public bool isLightOn;

		public FormPatternProperty(FormPattern form)
		{
			Location = lastPosition;
			InitializeComponent();
			formPattern = form;
			formPatternProperty = this;
			formPattern.patternMatcher.isPatternNeedUpdate = true;
			cbSelectedCam.Items.Clear();
			if (Devices.dev.listScanners != null)
			{
				for (int i = 0; i < Devices.dev.listScanners.Count; i++)
				{
					cbSelectedCam.Items.Add(Devices.dev.listScanners[i].Name);
				}
			}
			if (Devices.dev.listPiCameras != null)
			{
				for (int j = 0; j < Devices.dev.listPiCameras.Count; j++)
				{
					cbSelectedCam.Items.Add(Devices.dev.listPiCameras[j].Name);
				}
			}
			// USB (TIS) kameralar da seçilebilsin
			if (StartMeasurement.listCameras != null)
			{
				foreach (Camera cam in StartMeasurement.listCameras)
				{
					if (cam.camInfo != null && !string.IsNullOrEmpty(cam.camInfo.name) && !cbSelectedCam.Items.Contains(cam.camInfo.name))
					{
						cbSelectedCam.Items.Add(cam.camInfo.name);
					}
				}
			}
			LoadScannerLights();
		}

		/// <summary>Listede seçili olan USB kamera (PiCam ya da tarayıcı seçiliyse null).</summary>
		private Camera SelectedUsbCamera
		{
			get { return StartMeasurement.FindUsbCamera(cbSelectedCam.SelectedItem as string); }
		}

		/// <summary>Adımın kamerasını listede seçili gösterir (PiCam ya da USB).</summary>
		private void ShowPatternCamera()
		{
			PatternMatcher pm = formPattern.patternMatcher;
			if (pm.piCam != null)
			{
				cbSelectedCam.SelectedItem = pm.piCam.Name;
				StartMeasurement.SelectedPiCam = pm.piCam;
				return;
			}
			Camera usb = StartMeasurement.FindUsbCamera(pm.usbCamName);
			if (usb == null && StartMeasurement.SelectedPiCam == null && StartMeasurement.SelectedCamera != null)
			{
				// Kamera seçilmemiş eski/yeni adım: o an seçili USB kamera önerilsin
				usb = StartMeasurement.SelectedCamera;
			}
			if (usb != null && usb.camInfo != null)
			{
				cbSelectedCam.SelectedItem = usb.camInfo.name;
			}
		}

		private void LoadScannerLights()
		{
			cbTypesLights.Items.Clear();
			cbTypesLights.Items.Add("NEO_PIXEL");
			cbTypesLights.Items.Add("PLC_LED");
		}

		private void formPatternProperty_Load(object sender, EventArgs e)
		{
			cbAccuracy.Items.Clear();
			cbAccuracy.DataSource = Enum.GetValues(typeof(patternAccuracy));
			cbModels.Items.Clear();
			cbModels.Items.Add(formPattern.patternMatcher.name);
			if (formPattern.patternMatcher.subPatterns != null)
			{
				for (int i = 0; i < formPattern.patternMatcher.subPatterns.Count; i++)
				{
					cbModels.Items.Add(formPattern.patternMatcher.subPatterns[i].name);
				}
			}
			cbModels.SelectedIndex = 0;
			tbFeatureName.Text = formPattern.lblFeatureName.Text;
			if (formPattern.patternMatcher == null)
			{
				return;
			}
			tbAcceptenceLevel.Text = formPattern.patternMatcher.acceptenceLevel.ToString();
			ShowPatternCamera();
			if (formPattern.patternMatcher.getNewImage)
			{
				cbUseHdrImage.Checked = true;
				tbHdrFusionCoverage.ReadOnly = false;
			}
			else
			{
				cbUseHdrImage.Checked = false;
				tbHdrFusionCoverage.ReadOnly = true;
			}
			if (formPattern.patternMatcher.searchMode)
			{
				cbSearchMode.Checked = true;
			}
			else
			{
				cbSearchMode.Checked = false;
			}
			if (formPattern.patternMatcher.multiple_search)
			{
				cbMultiSearch.Checked = true;
			}
			else
			{
				cbMultiSearch.Checked = false;
			}
			if (formPattern.patternMatcher.roi != null)
			{
				tbRoiID.Text = formPattern.patternMatcher.roi.getRoiID;
			}
			_ = formPattern.patternMatcher.selectedAccuracy;
			cbAccuracy.SelectedItem = formPattern.patternMatcher.selectedAccuracy;
			if (formPattern.patternMatcher.refPattern != null)
			{
				tbRefPattern.Text = formPattern.patternMatcher.refPattern.name;
			}
			if (!string.IsNullOrEmpty(formPattern.patternMatcher.illuminationType))
			{
				cbTypesLights.SelectedItem = formPattern.patternMatcher.illuminationType;
			}
			else
			{
				cbTypesLights.SelectedItem = "NEO_PIXEL";
			}
			if (string.IsNullOrEmpty(formPattern.patternMatcher.lightColour))
			{
				cbLightColour.SelectedIndex = 0;
			}
			else
			{
				cbLightColour.SelectedItem = formPattern.patternMatcher.lightColour;
			}
			tbHdrFusionCoverage.Text = formPattern.patternMatcher.hdrFusionCoverage.ToString();
			tbSearchOffset.Text = formPattern.patternMatcher.searchOffset.ToString();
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
			NewReferenceForm.drawPatternDefineCenterPoint = false;
			formPattern.Location = new Point(-50, formPattern.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formPattern.patternMatcher != null)
			{
				formPattern.lblSearchResult.Text = formPattern.patternMatcher.result.ToString();
				formPattern.patternMatcher.acceptenceLevel = int.Parse(tbAcceptenceLevel.Text);
				if (cbUseHdrImage.Checked)
				{
					formPattern.patternMatcher.getNewImage = true;
					formPattern.pnlGetImageIcon.Visible = true;
				}
				else
				{
					formPattern.patternMatcher.getNewImage = false;
					formPattern.pnlGetImageIcon.Visible = false;
				}
				if (cbSearchMode.Checked)
				{
					formPattern.patternMatcher.searchMode = true;
				}
				else
				{
					formPattern.patternMatcher.searchMode = false;
				}
				if (cbAccuracy.SelectedItem != null)
				{
					formPattern.patternMatcher.selectedAccuracy = (patternAccuracy)cbAccuracy.SelectedItem;
				}
				if (Devices.dev.listScanners != null)
				{
					try
					{
						if (Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cbSelectedCam.SelectedItem) != -1)
						{
							formPattern.patternMatcher.piCam = null;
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
						int num = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Name == (string)cbSelectedCam.SelectedItem);
						if (num != -1)
						{
							formPattern.patternMatcher.piCam = Devices.dev.listPiCameras[num];
							formPattern.patternMatcher.usbCamName = null;
						}
					}
					catch (Exception ex2)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: false, isFault: false);
					}
				}
				Camera usbCam = SelectedUsbCamera;
				if (usbCam != null)
				{
					formPattern.patternMatcher.usbCamName = usbCam.camInfo.name;
					formPattern.patternMatcher.piCam = null;
				}
				if (!string.IsNullOrEmpty(tbRefPattern.Text) && GraphicModel.graphicModel.listSelectedTypes.Count != 0 && GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name == "PatternMatcher")
				{
					PatternMatcher refPattern = (PatternMatcher)GraphicModel.graphicModel.listSelectedTypes[0];
					formPattern.patternMatcher.refPattern = refPattern;
				}
				if (cbTypesLights.SelectedItem != null)
				{
					formPattern.patternMatcher.illuminationType = (string)cbTypesLights.SelectedItem;
				}
				if (!string.IsNullOrEmpty((string)cbLightColour.SelectedItem))
				{
					formPattern.patternMatcher.lightColour = (string)cbLightColour.SelectedItem;
					MarkColourSign((string)cbLightColour.SelectedItem);
				}
				if (!string.IsNullOrEmpty(tbHdrFusionCoverage.Text))
				{
					formPattern.patternMatcher.hdrFusionCoverage = double.Parse(tbHdrFusionCoverage.Text);
				}
				if (int.TryParse(tbSearchOffset.Text, out var result))
				{
					formPattern.patternMatcher.searchOffset = Math.Max(0, result);
				}
			}
			formPattern.Name = tbFeatureName.Text;
			formPattern.patternMatcher.name = tbFeatureName.Text;
			formPattern.lblFeatureName.Text = formPattern.Name;
			formPattern.Location = new Point(-50, formPattern.Location.Y);
			NewReferenceForm.drawPatternDefineCenterPoint = false;
			Close();
		}

		private void MarkColourSign(string color)
		{
			if (!string.IsNullOrEmpty(color) && formPattern != null)
			{
				switch (color)
				{
				case "White":
					formPattern.pnlGetImageIcon.BackColor = Color.White;
					break;
				case "Red":
					formPattern.pnlGetImageIcon.BackColor = Color.Red;
					break;
				case "Green":
					formPattern.pnlGetImageIcon.BackColor = Color.Green;
					break;
				case "Blue":
					formPattern.pnlGetImageIcon.BackColor = Color.Blue;
					break;
				}
			}
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			PointF[] array = null;
			if (NewReferenceForm.newReferenceForm.SelectedRoi == null || !NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				MessageBox.Show("Lütfen Kenar Yakalamak için Roi Seçiniz !!!");
			}
			else if (cbModels.SelectedItem != null)
			{
				formPattern.patternMatcher.roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				if (formPattern.patternMatcher.edgePoints != null)
				{
					array = formPattern.patternMatcher.edgePoints.ToArray();
				}
				if (array == null || array.Length == 0)
				{
					tbRoiID.Text = "0";
				}
				tbRoiID.Text = formPattern.patternMatcher.roi.getRoiID;
				btnGetRoi.BackColor = Color.LimeGreen;
			}
			btnGetRoi.BackColor = Color.LimeGreen;
			NewReferenceForm.newReferenceForm.polygonSelectionEnable = false;
			NewReferenceForm.newReferenceForm.btnCreatePolygon.BackColor = Color.FromKnownColor(KnownColor.Transparent);
		}

		private void btnDefineModel_Click(object sender, EventArgs e)
		{
			if (cbModels.SelectedItem == null)
			{
				return;
			}
			if (formPattern.patternMatcher.roi == null)
			{
				MessageBox.Show("Lütfen önce Roi seçimini yapınız.");
				return;
			}
			double num = 0.0;
			Camera usbCam = SelectedUsbCamera;
			if (usbCam != null)
			{
				// USB kamera: son alınan görüntüden model tanımla
				Image<Gray, byte> image = usbCam.getImage;
				if (image == null)
				{
					MessageBox.Show("Görüntü yok. Önce Trig. ile görüntü alın.");
					return;
				}
				using (image)
				{
					num = formPattern.patternMatcher.DefinePattern(image);
				}
				formPattern.patternMatcher.isPatternNeedUpdate = true;
				formPattern.patternMatcher.usbCamName = usbCam.camInfo.name;
				formPattern.patternMatcher.piCam = null;
				tbModelResult.Text = num.ToString();
				tbNfoundModel.Text = formPattern.patternMatcher.numberOfPatternFind.ToString();
				return;
			}
			if (StartMeasurement.SelectedPiCam != null && StartMeasurement.SelectedPiCam != null)
			{
				if (cbModels.SelectedItem == null)
				{
					MessageBox.Show("Lütfen Tanıtmak istediğiniz modeli seçiniz !!!");
					return;
				}
				num = formPattern.patternMatcher.DefinePattern(StartMeasurement.SelectedPiCam.getImage);
				formPattern.patternMatcher.isPatternNeedUpdate = true;
			}
			formPattern.patternMatcher.piCam = StartMeasurement.SelectedPiCam;
			tbModelResult.Text = num.ToString();
			tbNfoundModel.Text = formPattern.patternMatcher.numberOfPatternFind.ToString();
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

		private void cbMultiSearch_CheckedChanged(object sender, EventArgs e)
		{
			if (formPattern.patternMatcher != null)
			{
				formPattern.patternMatcher.multiple_search = cbMultiSearch.Checked;
			}
		}

		private void btnAddPattern_Click(object sender, EventArgs e)
		{
			if (formPattern.patternMatcher.subPatterns == null)
			{
				formPattern.patternMatcher.subPatterns = new List<PatternMatcher>();
				return;
			}
			formPattern.patternMatcher.subPatterns.Add(new PatternMatcher());
			formPattern.patternMatcher.subPatterns.Last().name = formPattern.patternMatcher.name;
			PatternMatcher patternMatcher = formPattern.patternMatcher.subPatterns.Last();
			patternMatcher.name = patternMatcher.name + "_" + formPattern.patternMatcher.subPatterns.Last().index_number;
			formPattern.patternMatcher.subPatterns.Last().index_number++;
			cbModels.Items.Clear();
			cbModels.Items.Add(formPattern.patternMatcher.name);
			for (int i = 0; i < formPattern.patternMatcher.subPatterns.Count; i++)
			{
				cbModels.Items.Add(formPattern.patternMatcher.subPatterns[i].name);
			}
		}

		private void cbModels_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (formPattern.patternMatcher == null || formPattern.patternMatcher.subPatterns == null)
			{
				return;
			}
			if (formPattern.patternMatcher.subPatterns.FindIndex((PatternMatcher x) => x.name == (string)cbModels.SelectedItem) == -1 && !(formPattern.patternMatcher.name == (string)cbModels.SelectedItem))
			{
				MessageBox.Show("Model bulunamadı !!!");
				return;
			}
			tbAcceptenceLevel.Text = formPattern.patternMatcher.acceptenceLevel.ToString();
			if (formPattern.patternMatcher.getNewImage)
			{
				cbUseHdrImage.Checked = true;
			}
			else
			{
				cbUseHdrImage.Checked = false;
			}
			if (formPattern.patternMatcher.multiple_search)
			{
				cbMultiSearch.Checked = true;
			}
			else
			{
				cbMultiSearch.Checked = false;
			}
			ShowPatternCamera();
			if (formPattern.patternMatcher.roi != null)
			{
				tbRoiID.Text = formPattern.patternMatcher.roi.getRoiID;
			}
			_ = formPattern.patternMatcher.selectedAccuracy;
			cbAccuracy.SelectedItem = formPattern.patternMatcher.selectedAccuracy;
			if (formPattern.patternMatcher != null && formPattern.patternMatcher.roi != null)
			{
				NewReferenceForm.newReferenceForm.SelectedRoi = formPattern.patternMatcher.roi;
			}
		}

		private void cbUseHdrImage_CheckedChanged(object sender, EventArgs e)
		{
			if (cbUseHdrImage.Checked)
			{
				tbHdrFusionCoverage.ReadOnly = false;
			}
			else
			{
				tbHdrFusionCoverage.ReadOnly = true;
			}
		}

		private void btnDelRefPattern_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(tbRefPattern.Text))
			{
				tbRefPattern.Text = "";
				if (formPattern.patternMatcher != null)
				{
					formPattern.patternMatcher.refPattern = null;
				}
			}
		}

		private void cbSearchMode_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void cbTypesLights_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnLightsOn_Click(object sender, EventArgs e)
		{
			try
			{
				if (cbTypesLights.SelectedItem == null || string.IsNullOrEmpty((string)cbLightColour.SelectedItem))
				{
					return;
				}
				int num = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cbTypesLights.SelectedItem);
				if (num == -1)
				{
					return;
				}
				if (!isLightOn)
				{
					switch ((string)cbLightColour.SelectedItem)
					{
					case "White":
						Devices.dev.listScanners[num].ProjectorOnWhite(1000);
						break;
					case "Red":
						Devices.dev.listScanners[num].ProjectorOnRed(1000);
						break;
					case "Green":
						Devices.dev.listScanners[num].ProjectorOnGreen(1000);
						break;
					case "Blue":
						Devices.dev.listScanners[num].ProjectorOnBlue(1000);
						break;
					}
					isLightOn = true;
					btnLightsOn.Text = "Off";
				}
				else
				{
					Devices.dev.listScanners[num].ProjectorOff();
					isLightOn = false;
					btnLightsOn.Text = "On";
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		private void btnGetImage_Click(object sender, EventArgs e)
		{
			Camera usbCam = SelectedUsbCamera;
			if (usbCam != null)
			{
				if (!usbCam.isCameraOnline)
				{
					MessageBox.Show(usbCam.camInfo.name + " bağlı değil.");
					return;
				}
				StartMeasurement.SelectedCamera = usbCam;
				btnGetImage.Enabled = false;
				Task.Run(() =>
				{
					bool ok = false;
					try
					{
						ok = usbCam.CaptureImage();
					}
					catch (Exception ex)
					{
						UpdateErrorInfo.ShowOnRunInfo("Trig hatası: " + ex.Message, clearBeforeText: true, isFault: true);
					}
					try
					{
						BeginInvoke((MethodInvoker)(() =>
						{
							btnGetImage.Enabled = true;
							if (!ok)
							{
								UpdateErrorInfo.ShowOnRunInfo("Görüntü alınamadı (" + usbCam.camInfo.name + ").", clearBeforeText: false, isFault: true);
							}
							NewReferenceForm.newReferenceForm?.pBoxProfile.Invalidate();
						}));
					}
					catch
					{
					}
				});
				return;
			}
			if (StartMeasurement.SelectedScanner != null)
			{
				Task.Run(() =>
				{
					StartMeasurement.SelectedScanner.GetImage("RIGHT", jpeg: false, (uint)StartMeasurement.SelectedScanner.exposureTime);
				});
			}
			else if (formPattern.patternMatcher != null && formPattern.patternMatcher.piCam != null)
			{
				StartMeasurement.SelectedPiCam = formPattern.patternMatcher.piCam;
				if (StartMeasurement.SelectedPiCam != null)
				{
					TriggerViaColor((string)cbLightColour.SelectedItem);
				}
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
				Camera usbCam = SelectedUsbCamera;
				if (usbCam != null)
				{
					StartMeasurement.SelectedCamera = usbCam;
					StartMeasurement.SelectedPiCam = null;
					StartMeasurement.SelectedScanner = null;
					if (formPattern.patternMatcher != null)
					{
						formPattern.patternMatcher.usbCamName = usbCam.camInfo.name;
						formPattern.patternMatcher.piCam = null;
					}
					if (NewReferenceForm.newReferenceForm != null)
					{
						float s = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)Math.Max(1, usbCam.camInfo.width);
						NewReferenceForm.imageScale = s;
						NewReferenceForm.newReferenceForm.scale = s;
					}
					return;
				}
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
							if (formPattern.patternMatcher != null)
							{
								formPattern.patternMatcher.piCam = Devices.dev.listPiCameras[num2];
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
