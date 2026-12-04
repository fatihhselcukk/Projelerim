using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV.CvEnum;
using Matrox.MatroxImagingLibrary;
using SiLite.Properties;

namespace SiLite
{
	public partial class SettingSensorForm : Form
	{
		public bool linearTransform;

		public bool angularTransform;

		public bool addingNewCamera;

		private Scanner3D selectedScanner;

		private PiCamera selectedPiCam;

		private FirmwareUpdateClient updateClient;

		public SettingSensorForm()
		{
			InitializeComponent();
			ReloadConfigData();
			InitDevices();
			cbDeviceType.Items.Clear();
			cbDeviceType.DataSource = Enum.GetValues(typeof(enumDeviceType));
		}

		private void InitDevices()
		{
			cBoxCameras.Items.Clear();
			if (Config.conf.cameraInfos != null)
			{
				for (int i = 0; i < Config.conf.cameraInfos.Count; i++)
				{
					cBoxCameras.Items.Add(Config.conf.cameraInfos[i].name);
				}
			}
			if (Devices.dev.listScanners != null && Devices.dev.listScanners.Count > 0)
			{
				for (int j = 0; j < Devices.dev.listScanners.Count; j++)
				{
					cBoxCameras.Items.Add(Devices.dev.listScanners[j].Name);
				}
			}
			if (Devices.dev.listPiCameras != null && Devices.dev.listPiCameras.Count > 0)
			{
				for (int k = 0; k < Devices.dev.listPiCameras.Count; k++)
				{
					cBoxCameras.Items.Add(Devices.dev.listPiCameras[k].Name);
				}
			}
		}

		private void ReloadConfigData()
		{
			tbPeakWidthNominal.Text = Config.conf.milPeakWidthNominal.ToString();
			tbPeakWidthDelta.Text = Config.conf.milPeakWidthDelta.ToString();
			tbMinContrast.Text = Config.conf.milMinContrast.ToString();
			tbNoiseFilterLimit.Text = Config.conf.noiseFilterLimit.ToString();
			tbLaserOffsetVal.Text = Config.conf.laserOffsetVal.ToString();
			if (!Config.conf.offlineMode)
			{
				btnOfflineMode.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			if (Config.conf.debugMode)
			{
				btnDebugMode.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			cbScanDirection.SelectedItem = Config.conf.scanDirection;
			tbPeakLocatorEdgeSize.Text = Config.conf.peakLocatorEdgeSize.ToString();
			if (Config.conf.CameraCalibrations != null)
			{
				tbCam1CalFileName.Text = Config.conf.CameraCalibrations[0];
			}
			tbDisparityCoeeff.Text = Config.conf.disparityCoeff.ToString();
			tbModelSearchOffset.Text = Config.conf.modelSearchOffset.ToString();
			if (Config.conf.hdrImageEnable)
			{
				btnHdrImageEnable.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
				grpBoxHdrImage.Enabled = true;
			}
			else
			{
				btnHdrImageEnable.BackgroundImage = Resources.icons8_Toggle_Off_32px;
				grpBoxHdrImage.Enabled = false;
			}
			tbHdrLowExposure.Text = Config.conf.hdrLowExposure.ToString();
			tbHdrHighExposure.Text = Config.conf.hdrHighExposure.ToString();
			tbHdrExpSize.Text = Config.conf.hdrImageSize.ToString();
			tbExpTimeProjector.Text = Config.conf.expTimeProjector.ToString();
			if (Config.conf.autoLoadRef)
			{
				btnAutoLoadRef.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			else
			{
				btnAutoLoadRef.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			tbExpTimeLaser.Text = Config.conf.expTimeLaser.ToString();
			tbLaserWarming.Text = Config.conf.laserWarmingTime.ToString();
			if (Config.conf.eliminateFilters)
			{
				btnEliminateFilters.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			else
			{
				btnEliminateFilters.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			tbFusionCoverage.Text = Config.conf.hdrFusionCoverage.ToString();
		}

		private void btnApplyChanges_Click(object sender, EventArgs e)
		{
			if (cBoxCameras.SelectedItem != null)
			{
				if (StartMeasurement.listCameras != null)
				{
					int index = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cBoxCameras.SelectedItem);
					if (StartMeasurement.listCameras.Count > 0 && index != -1 && StartMeasurement.listCameras[index].isCameraOnline)
					{
						if (StartMeasurement.listCameras[index].camInfo.directShowCam)
						{
							StartMeasurement.listCameras[index].vidCapDirectShow.SetCaptureProperty(CapProp.AutoExposure, 1.0);
							StartMeasurement.listCameras[index].vidCapDirectShow.SetCaptureProperty(CapProp.Gain, 0.0);
						}
						else
						{
							Task.Run(() =>
							{
								StartMeasurement.listCameras[index].SetCameraExposure(double.Parse(tbCamExpTime.Text));
								StartMeasurement.listCameras[index].SetFrameRate(float.Parse(tbCamFPS.Text));
							});
						}
					}
				}
				if (Devices.dev.listScanners != null)
				{
					try
					{
						int num = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cBoxCameras.SelectedItem);
						if (num != -1)
						{
							StartMeasurement.SelectedScanner = Devices.dev.listScanners[num];
							StartMeasurement.SelectedScanner.exposureTime = double.Parse(tbCamExpTime.Text);
							Devices.SaveDevices();
							return;
						}
					}
					catch (Exception ex)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
					}
				}
				if (Devices.dev.listPiCameras == null)
				{
					return;
				}
				try
				{
					int num2 = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Name == (string)cBoxCameras.SelectedItem);
					if (num2 != -1)
					{
						StartMeasurement.SelectedPiCam = Devices.dev.listPiCameras[num2];
						StartMeasurement.SelectedPiCam.exposureTime = double.Parse(tbCamExpTime.Text);
						if (float.TryParse(tbHdrBrightness.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
						{
							StartMeasurement.SelectedPiCam.HdrBrightness = result;
						}
						if (float.TryParse(tbHdrContrast.Text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result2))
						{
							StartMeasurement.SelectedPiCam.HdrContrast = result2;
						}
						StartMeasurement.SelectedPiCam.HdrEnable = cbHdrEnable.Checked;
						Task.Run(() =>
						{
							StartMeasurement.SelectedPiCam.SetCapture((uint)StartMeasurement.SelectedPiCam.exposureTime, StartMeasurement.SelectedPiCam.HdrEnable, StartMeasurement.SelectedPiCam.HdrBrightness, StartMeasurement.SelectedPiCam.HdrContrast);
						});
						Devices.SaveDevices();
					}
					return;
				}
				catch (Exception ex2)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: false, isFault: false);
					return;
				}
			}
			UpdateErrorInfo.ShowOnRunInfo("Seçili Kamera index Bulunamadı !", clearBeforeText: true, isFault: true);
		}

		private void btnEliminateFilters_Click(object sender, EventArgs e)
		{
			if (Config.conf.eliminateFilters)
			{
				Config.conf.eliminateFilters = false;
				btnEliminateFilters.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			else
			{
				Config.conf.eliminateFilters = true;
				btnEliminateFilters.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			Config.SaveConfigurations();
		}

		private void label45_Click(object sender, EventArgs e)
		{
		}

		private void btnOfflineMode_Click(object sender, EventArgs e)
		{
			if (Config.conf.offlineMode)
			{
				Config.conf.offlineMode = false;
				btnOfflineMode.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			else
			{
				Config.conf.offlineMode = true;
				btnOfflineMode.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			Config.SaveConfigurations();
		}

		private void btnDebugMode_Click(object sender, EventArgs e)
		{
			if (Config.conf.debugMode)
			{
				Config.conf.debugMode = false;
				btnDebugMode.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			else
			{
				Config.conf.debugMode = true;
				btnDebugMode.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			Config.SaveConfigurations();
		}

		private void cbPorts_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (!(StartMeasurement.ImageContext != 0))
			{
				return;
			}
			string text = (string)cbScanDirection.SelectedItem;
			if (!(text == "HORIZONTAL"))
			{
				if (text == "VERTICAL")
				{
					MIL.MimControl(StartMeasurement.ImageContext, 1L, 1);
				}
			}
			else
			{
				MIL.MimControl(StartMeasurement.ImageContext, 1L, 2);
			}
			Config.SaveConfigurations();
		}

		private void btnLoadCam1CalFile_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.InitialDirectory = Path.Combine(Path.GetDirectoryName(Application.StartupPath), "CAL");
			openFileDialog.Filter = "Camera Calibration File |*.MCAL| MCAL File|*.MCAL";
			openFileDialog.FilterIndex = 2;
			openFileDialog.Title = "1. Kamera Kalibrasyon Dosyasını Seçiniz..";
			openFileDialog.Multiselect = false;
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			string fileName = openFileDialog.FileName;
			string safeFileName = openFileDialog.SafeFileName;
			if (Config.conf.CameraCalibrations == null)
			{
				Config.conf.CameraCalibrations = new string[2];
			}
			Config.conf.CameraCalibrations[0] = safeFileName;
			try
			{
				if (!Directory.Exists("CAL"))
				{
					Directory.CreateDirectory("CAL");
				}
				File.Copy(fileName, "CAL\\" + safeFileName, overwrite: true);
				tbCam1CalFileName.Text = safeFileName;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnHdrImageEnable_Click(object sender, EventArgs e)
		{
			if (Config.conf.hdrImageEnable)
			{
				Config.conf.hdrImageEnable = false;
				btnHdrImageEnable.BackgroundImage = Resources.icons8_Toggle_Off_32px;
				grpBoxHdrImage.Enabled = false;
			}
			else
			{
				Config.conf.hdrImageEnable = true;
				btnHdrImageEnable.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
				grpBoxHdrImage.Enabled = true;
			}
			Config.SaveConfigurations();
		}

		private void btnCam1DevProperties_Click(object sender, EventArgs e)
		{
			if (cBoxCameras.SelectedItem == null)
			{
				return;
			}
			int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cBoxCameras.SelectedItem);
			if (num == -1)
			{
				return;
			}
			CamInfo camInfo = StartMeasurement.listCameras[num].camInfo;
			if (StartMeasurement.listCameras.Count > 0)
			{
				int num2 = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.serial == camInfo.serial);
				if (num2 != -1 && StartMeasurement.listCameras[num2].isCameraOnline)
				{
					Camera cam = StartMeasurement.listCameras[num2];
					cam.OpenDeviceProperties();
					// Pencerede değiştirilen pozlama programa da geçsin (yoksa HDR/Trig eski pozlamaya döner)
					double exp = cam.ReadCameraExposure();
					if (!double.IsNaN(exp) && exp > 0.0 && Math.Abs(exp - cam.camInfo.exposureTime) > 1e-9)
					{
						cam.camInfo.exposureTime = exp;
						tbCamExpTime.Text = exp.ToString();
						Config.SaveConfigurations();
					}
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Kamera bağlı değil, Device Properties açılamadı.", clearBeforeText: true, isFault: true);
				}
			}
			else
			{
				UpdateErrorInfo.ShowOnRunInfo("Seçili Kamera index Bulunamadı !", clearBeforeText: true, isFault: true);
			}
		}

		private void btnAutoLoadRef_Click(object sender, EventArgs e)
		{
			if (Config.conf.autoLoadRef)
			{
				Config.conf.autoLoadRef = false;
				btnAutoLoadRef.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			else
			{
				Config.conf.autoLoadRef = true;
				btnAutoLoadRef.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			Config.SaveConfigurations();
		}

		private void cBoxCameras_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (cBoxCameras.SelectedItem != null)
			{
				tbCameraName.ReadOnly = false;
				tbCamSerialNumber.ReadOnly = false;
				// Normal kamera (TIS USB / DirectShow): bilgileri doldur, Device Properties'i aç
				CamInfo ci = (Config.conf.cameraInfos != null) ? Config.conf.cameraInfos.Find((CamInfo x) => x.name == (string)cBoxCameras.SelectedItem) : null;
				if (ci != null)
				{
					label4.Text = "Serial Number:";
					tbCameraName.Text = ci.name;
					tbCamSerialNumber.Text = ci.serial;
					tbCamExpTime.Text = ci.exposureTime.ToString();
					tbCamFPS.Text = ci.fps.ToString();
					tbCamWidth.Text = ci.width.ToString();
					tbCamHeight.Text = ci.height.ToString();
					tbStereoPairYShift.Text = ci.stereoYShiftValue.ToString();
					cbDirectShow.Checked = ci.directShowCam;
					cbFlipVertical.Checked = ci.flipVertical;
					cbFlipHorizontal.Checked = ci.flipHorizontal;
					Camera cam = (StartMeasurement.listCameras != null) ? StartMeasurement.listCameras.Find((Camera x) => x.camInfo != null && x.camInfo.name == ci.name) : null;
					bool online = cam != null && cam.isCameraOnline;
					btnCam1DevProperties.Enabled = online && !ci.directShowCam;
					btnApplyChanges.Enabled = true;
					btnDelCamera.Enabled = true;
					btnFirmwareUpdate.Enabled = false;
					btnRestartPiCam.Enabled = false;
					cbHdrEnable.Enabled = false;
					tbHdrBrightness.Enabled = false;
					tbHdrContrast.Enabled = false;
					return;
				}
				btnCam1DevProperties.Enabled = false;
				if (Devices.dev.listScanners != null)
				{
					int num = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cBoxCameras.SelectedItem);
					if (num != -1)
					{
						tbCameraName.Text = Devices.dev.listScanners[num].Name;
						tbCamSerialNumber.Text = Devices.dev.listScanners[num].Ip;
						tbCamExpTime.Text = Devices.dev.listScanners[num].exposureTime.ToString();
						tbCamWidth.Text = Devices.dev.listScanners[num].width.ToString();
						tbCamHeight.Text = Devices.dev.listScanners[num].height.ToString();
						btnDelCamera.Enabled = true;
						btnFirmwareUpdate.Enabled = true;
						selectedScanner = Devices.dev.listScanners[num];
						InitializeFirmwareUpdate(selectedScanner.Ip);
						btnApplyChanges.Enabled = true;
						btnDelCamera.Enabled = true;
						return;
					}
				}
				else
				{
					btnDelCamera.Enabled = false;
				}
				if (Devices.dev.listPiCameras != null)
				{
					int num2 = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Name == (string)cBoxCameras.SelectedItem);
					if (num2 != -1)
					{
						tbCameraName.Text = Devices.dev.listPiCameras[num2].Name;
						tbCamSerialNumber.Text = Devices.dev.listPiCameras[num2].Ip;
						tbCamExpTime.Text = Devices.dev.listPiCameras[num2].exposureTime.ToString();
						tbCamWidth.Text = Devices.dev.listPiCameras[num2].width.ToString();
						tbCamHeight.Text = Devices.dev.listPiCameras[num2].height.ToString();
						btnDelCamera.Enabled = true;
						btnFirmwareUpdate.Enabled = true;
						selectedPiCam = Devices.dev.listPiCameras[num2];
						cbHdrEnable.Checked = selectedPiCam.HdrEnable;
						tbHdrBrightness.Text = selectedPiCam.HdrBrightness.ToString("0.##");
						tbHdrContrast.Text = selectedPiCam.HdrContrast.ToString("0.##");
						cbHdrEnable.Enabled = true;
						tbHdrBrightness.Enabled = true;
						tbHdrContrast.Enabled = true;
						InitializeFirmwareUpdate(selectedPiCam.Ip);
						btnApplyChanges.Enabled = true;
						btnDelCamera.Enabled = true;
						btnRestartPiCam.Enabled = true;
					}
				}
				else
				{
					btnDelCamera.Enabled = false;
				}
			}
			else
			{
				btnApplyChanges.Enabled = false;
				btnCam1DevProperties.Enabled = false;
				btnRestartPiCam.Enabled = false;
				cbHdrEnable.Enabled = false;
				tbHdrBrightness.Enabled = false;
				tbHdrContrast.Enabled = false;
				UpdateErrorInfo.ShowOnRunInfo("Seçili Kamera index Bulunamadı !", clearBeforeText: true, isFault: true);
			}
		}

		private void btnAddCamera_Click(object sender, EventArgs e)
		{
			switch ((enumDeviceType)cbDeviceType.SelectedItem)
			{
			case enumDeviceType.CAMERA:
				tbCameraName.Text = "Yeni Kamera";
				tbCamSerialNumber.Text = "0000000";
				tbCamExpTime.Text = "0.01";
				tbCamFPS.Text = "25";
				tbCamWidth.Text = "3072";
				tbCamHeight.Text = "2048";
				addingNewCamera = true;
				tbCameraName.ReadOnly = false;
				tbCamSerialNumber.ReadOnly = false;
				label4.Text = "Serial Number:";
				break;
			case enumDeviceType.SCANNER3D:
				label4.Text = "IP Number:";
				tbCameraName.Text = "Yeni 3D Tarayıcı";
				tbCamSerialNumber.Text = "192.168.0.200";
				tbCamExpTime.Text = "0.01";
				tbCamFPS.Text = "0";
				tbCamWidth.Text = "0";
				tbCamHeight.Text = "0";
				addingNewCamera = true;
				tbCameraName.ReadOnly = false;
				tbCamSerialNumber.ReadOnly = false;
				break;
			case enumDeviceType.HIKCAMERA:
				label4.Text = "IP Number:";
				tbCameraName.Text = "Yeni Hikrobot Kamera";
				tbCamSerialNumber.Text = "192.168.0.150";
				tbCamExpTime.Text = "20000";
				tbCamFPS.Text = "10";
				tbCamWidth.Text = "3072";
				tbCamHeight.Text = "2048";
				addingNewCamera = true;
				tbCameraName.ReadOnly = false;
				tbCamSerialNumber.ReadOnly = false;
				break;
			case enumDeviceType.PiCAMERA:
				label4.Text = "IP Number:";
				tbCameraName.Text = "Yeni Pi Kamera";
				tbCamSerialNumber.Text = "192.168.0.101";
				tbCamExpTime.Text = "9565";
				tbCamFPS.Text = "15";
				tbCamWidth.Text = "4056";
				tbCamHeight.Text = "3040";
				addingNewCamera = true;
				tbCameraName.ReadOnly = false;
				tbCamSerialNumber.ReadOnly = false;
				break;
			}
		}

		private void btnDelCamera_Click(object sender, EventArgs e)
		{
			if (cBoxCameras.SelectedItem == null)
			{
				return;
			}
			if (Devices.dev.listPiCameras != null)
			{
				int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cBoxCameras.SelectedItem);
				if (num != -1 && MessageBox.Show("Seçili olan kamerayı silmek istediğinizden emin misiniz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
				{
					CamInfo camInfo = StartMeasurement.listCameras[num].camInfo;
					Config.conf.cameraInfos.Remove(camInfo);
					MessageBox.Show(camInfo.name + "isimli kamera donanımı silindi !");
					Config.SaveConfigurations();
				}
			}
			if (Devices.dev.listScanners != null)
			{
				int num2 = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cBoxCameras.SelectedItem);
				if (num2 != -1 && MessageBox.Show("Seçili olan 3D Tarayıcıyı silmek istediğinizden emin misiniz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
				{
					Devices.dev.listScanners.RemoveAt(num2);
					cBoxCameras.Items.Remove(cBoxCameras.SelectedItem);
					MessageBox.Show("isimli 3D Trayıcı donanımı silindi !");
					Devices.SaveDevices();
				}
			}
			else if (Devices.dev.listPiCameras != null)
			{
				int num3 = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Name == (string)cBoxCameras.SelectedItem);
				if (num3 != -1 && MessageBox.Show("Seçili olan Pi Kamerayı silmek istediğinizden emin misiniz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) == DialogResult.Yes)
				{
					Devices.dev.listPiCameras.RemoveAt(num3);
					cBoxCameras.Items.Remove(cBoxCameras.SelectedItem);
					MessageBox.Show("isimli Pi Kamera donanımı silindi !");
					Devices.SaveDevices();
				}
			}
		}

		private void cbDirectShow_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void gBoxSensor_Enter(object sender, EventArgs e)
		{
		}

		private void cbDeviceType_SelectedIndexChanged(object sender, EventArgs e)
		{
			if ((enumDeviceType)cbDeviceType.SelectedItem == enumDeviceType.CAMERA)
			{
				pBoxTIS_Cam.BackgroundImage = Resources.TIS_Camera;
			}
			else if ((enumDeviceType)cbDeviceType.SelectedItem == enumDeviceType.SCANNER3D)
			{
				pBoxTIS_Cam.BackgroundImage = Resources.DLP_3D_Scanner_2;
			}
			else if ((enumDeviceType)cbDeviceType.SelectedItem == enumDeviceType.PiCAMERA)
			{
				pBoxTIS_Cam.BackgroundImage = Resources.PiCamera;
			}
			else if ((enumDeviceType)cbDeviceType.SelectedItem == enumDeviceType.HIKCAMERA)
			{
				pBoxTIS_Cam.BackgroundImage = Resources.TIS_Camera;
			}
		}

		private void InitializeFirmwareUpdate(string ip)
		{
			updateClient = new FirmwareUpdateClient(ip);
			updateClient.StatusChanged += UpdateClient_StatusChanged;
			updateClient.ProgressChanged += UpdateClient_ProgressChanged;
		}

		private void UpdateClient_StatusChanged(object sender, string message)
		{
			if (InvokeRequired)
			{
				Invoke((Action)(() =>
				{
					UpdateClient_StatusChanged(sender, message);
				}));
			}
			else
			{
				Console.WriteLine(message);
			}
		}

		private void UpdateClient_ProgressChanged(object sender, int percentage)
		{
			if (InvokeRequired)
			{
				Invoke((Action)(() =>
				{
					UpdateClient_ProgressChanged(sender, percentage);
				}));
			}
			else
			{
				Console.WriteLine($"Progress: {percentage}%");
			}
		}

		private async void btnFirmwareUpdate_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Title = "Select Firmware File",
				Filter = "Executable Files (*.elf;*)|*.elf;*|All Files (*.*)|*.*",
				FilterIndex = 1
			};
			if (openFileDialog.ShowDialog() != DialogResult.OK)
			{
				return;
			}
			btnFirmwareUpdate.Enabled = false;
			try
			{
				if (await updateClient.UpdateFirmwareAsync(openFileDialog.FileName))
				{
					MessageBox.Show("Firmware update completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
				else
				{
					MessageBox.Show("Firmware update failed. Check the log for details.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
			finally
			{
				btnFirmwareUpdate.Enabled = true;
			}
		}

		private void btnRestartPiCam_Click(object sender, EventArgs e)
		{
			PiCamera cam = selectedPiCam ?? StartMeasurement.SelectedPiCam;
			if (cam == null)
			{
				MessageBox.Show("Yeniden başlatılacak bir Pi kamera seçili değil.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			btnRestartPiCam.Enabled = false;
			btnRestartPiCam.Text = "Yeniden Başlatılıyor...";
			Task.Run(() =>
			{
				bool ok = cam.RestartService();
				Invoke((MethodInvoker)(() =>
				{
					btnRestartPiCam.Enabled = true;
					btnRestartPiCam.Text = "Pi-Cam Restart";
					if (ok)
					{
						MessageBox.Show("'" + cam.Name + "' servisi başarıyla yeniden başlatıldı.", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					}
					else
					{
						MessageBox.Show("'" + cam.Name + "' servisi yeniden başlatılamadı.\nSSH bilgilerini kontrol ediniz.", "HATA", MessageBoxButtons.OK, MessageBoxIcon.Hand);
					}
				}));
			});
		}
	}
}
