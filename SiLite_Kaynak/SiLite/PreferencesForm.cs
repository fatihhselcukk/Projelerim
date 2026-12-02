using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class PreferencesForm : Form
	{
		private SettingSensorForm settingSensorForm;

		private SettingDriverForm settingDriverForm;

		private SettingOutputsForm settingOutputsForm;

		private SettingMeasurementForm settingMeasurementForm;

		private BackgroundWorker bgWorkerButtonSaveAnimate;

		public PreferencesForm()
		{
			InitializeComponent();
			settingSensorForm = new SettingSensorForm();
			settingSensorForm.TopLevel = false;
			pnlSetMain.Controls.Add(settingSensorForm);
			settingSensorForm.Location = new Point(0, 0);
			settingSensorForm.Show();
			bgWorkerButtonSaveAnimate = new BackgroundWorker();
			bgWorkerButtonSaveAnimate.DoWork += BgWorkerButtonSaveAnimate_DoWork;
		}

		private void BgWorkerButtonSaveAnimate_DoWork(object sender, DoWorkEventArgs e)
		{
			btnSaveData.Image = Resources.icons8_Save_Close_100px;
			Thread.Sleep(1000);
			btnSaveData.Image = Resources.icons8_Save_100px;
		}

		private void btnSensorSetting_Click(object sender, EventArgs e)
		{
			if (pnlSetMain.Controls.Count > 0)
			{
				foreach (Control control in pnlSetMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in pnlMenuBar.Controls)
			{
				control2.BackColor = Color.FromArgb(36, 36, 49);
			}
			if (settingSensorForm == null)
			{
				settingSensorForm = new SettingSensorForm();
				settingSensorForm.TopLevel = false;
				pnlSetMain.Controls.Add(settingSensorForm);
				settingSensorForm.Location = new Point(0, 0);
				settingSensorForm.Show();
			}
			else
			{
				settingSensorForm.Visible = true;
			}
			btnSensorSetting.BackColor = Color.FromArgb(36, 36, 40);
		}

		private void btnDriverSetting_Click(object sender, EventArgs e)
		{
			if (pnlSetMain.Controls.Count > 0)
			{
				foreach (Control control in pnlSetMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in pnlMenuBar.Controls)
			{
				control2.BackColor = Color.FromArgb(36, 36, 49);
			}
			if (settingDriverForm == null)
			{
				settingDriverForm = new SettingDriverForm();
				settingDriverForm.TopLevel = false;
				pnlSetMain.Controls.Add(settingDriverForm);
				settingDriverForm.Location = new Point(0, 0);
				settingDriverForm.Show();
			}
			else
			{
				settingDriverForm.Visible = true;
			}
			btnDriverSetting.BackColor = Color.FromArgb(36, 36, 40);
		}

		private void btnOutputsSetting_Click(object sender, EventArgs e)
		{
			if (pnlSetMain.Controls.Count > 0)
			{
				foreach (Control control in pnlSetMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in pnlMenuBar.Controls)
			{
				control2.BackColor = Color.FromArgb(36, 36, 49);
			}
			if (settingOutputsForm == null)
			{
				settingOutputsForm = new SettingOutputsForm();
				settingOutputsForm.TopLevel = false;
				pnlSetMain.Controls.Add(settingOutputsForm);
				settingOutputsForm.Location = new Point(0, 0);
				settingOutputsForm.Show();
			}
			else
			{
				settingOutputsForm.Visible = true;
			}
			btnOutputsSetting.BackColor = Color.FromArgb(36, 36, 40);
		}

		private void btnSaveData_Click(object sender, EventArgs e)
		{
			SavetoConfig();
			bgWorkerButtonSaveAnimate.RunWorkerAsync();
		}

		private void SavetoConfig()
		{
			if (settingSensorForm != null)
			{
				Config.conf.milPeakWidthNominal = int.Parse(settingSensorForm.tbPeakWidthNominal.Text);
				Config.conf.milPeakWidthDelta = int.Parse(settingSensorForm.tbPeakWidthDelta.Text);
				Config.conf.milMinContrast = int.Parse(settingSensorForm.tbMinContrast.Text);
				Config.conf.linearPositioning = settingSensorForm.linearTransform;
				Config.conf.angularPositioning = settingSensorForm.angularTransform;
				Config.conf.noiseFilterLimit = int.Parse(settingSensorForm.tbNoiseFilterLimit.Text);
				Config.conf.laserOffsetVal = double.Parse(settingSensorForm.tbLaserOffsetVal.Text);
				Config.conf.peakLocatorEdgeSize = int.Parse(settingSensorForm.tbPeakLocatorEdgeSize.Text);
				Config.conf.scanDirection = (string)settingSensorForm.cbScanDirection.SelectedItem;
				Config.conf.disparityCoeff = double.Parse(settingSensorForm.tbDisparityCoeeff.Text);
				Config.conf.modelSearchOffset = int.Parse(settingSensorForm.tbModelSearchOffset.Text);
				Config.conf.hdrImageSize = int.Parse(settingSensorForm.tbHdrExpSize.Text);
				Config.conf.hdrLowExposure = double.Parse(settingSensorForm.tbHdrLowExposure.Text);
				Config.conf.hdrHighExposure = double.Parse(settingSensorForm.tbHdrHighExposure.Text);
				Config.conf.expTimeProjector = float.Parse(settingSensorForm.tbExpTimeProjector.Text);
				Config.conf.expTimeLaser = float.Parse(settingSensorForm.tbExpTimeLaser.Text);
				Config.conf.laserWarmingTime = int.Parse(settingSensorForm.tbLaserWarming.Text);
				Config.conf.hdrFusionCoverage = double.Parse(settingSensorForm.tbFusionCoverage.Text);
				SaveCameraParameters(settingSensorForm);
			}
			if (settingDriverForm != null)
			{
				Config.conf.cuPortName = (string)settingDriverForm.cbContrulUnitPort.SelectedItem;
				Config.conf.cuBaudRate = settingDriverForm.tbCuBaudrate.Text;
				Config.conf.scalePortName = (string)settingDriverForm.cbScalesPort.SelectedItem;
				Config.conf.scaleBaudrate = settingDriverForm.tbBaudrate.Text;
				Config.conf.softLimNeg = int.Parse(settingDriverForm.tbSoftLimitNeg.Text);
				Config.conf.softLimPos = int.Parse(settingDriverForm.tbSoftLimitPos.Text);
				Config.conf.measurementSpeed = uint.Parse(settingDriverForm.tbMeasSpeed.Text);
				Config.conf.rotaryPulseDeg = double.Parse(settingDriverForm.tbRotaryPulseDeg.Text);
				Config.conf.loadPartPos = int.Parse(settingDriverForm.tbLoadPartPos.Text);
			}
			if (settingOutputsForm != null)
			{
				Config.conf.servicePort = int.Parse(settingOutputsForm.tbServicePort.Text);
				Config.conf.profinetReadCycleTime = int.Parse(settingOutputsForm.tbProfinetReadCycleTime.Text);
				Config.conf.profinetPlcType = (string)settingOutputsForm.cBoxCpuType.SelectedItem;
				Config.conf.profinetIpAdress = settingOutputsForm.tbProfiNetIP.Text;
				Config.conf.profinetRack = int.Parse(settingOutputsForm.tbProfiNetRack.Text);
				Config.conf.profinetSlot = int.Parse(settingOutputsForm.tbProfiNetSlot.Text);
				Config.conf.profinetEnabled = settingOutputsForm.cbProfinetEnable.Checked;
				Config.conf.profinetReadyToSendWaitTime = int.Parse(settingOutputsForm.tbReadyToSend.Text);
			}
			if (settingMeasurementForm != null)
			{
				Config.conf.circleMarkerInnerOuterOffset = int.Parse(settingMeasurementForm.tbCircleMarkerOffset.Text);
				Config.conf.pixelToWorldCoeffficient = double.Parse(settingMeasurementForm.tbCalibCoeff.Text);
				Config.conf.measResolution = (string)settingMeasurementForm.cbMeasResolutions.SelectedItem;
				Config.conf.measRound = int.Parse((string)settingMeasurementForm.cbMeasRounds.SelectedItem);
				Config.conf.defaultEdgeStrength = float.Parse(settingMeasurementForm.tbEdgeStrength.Text);
				Config.conf.sphereTolerance = float.Parse(settingMeasurementForm.tbSphereTolerance.Text);
				Config.conf.angleCoefficient = double.Parse(settingMeasurementForm.tbAngleCoeff.Text);
				Config.conf.diaCoefficient = double.Parse(settingMeasurementForm.tbDiameterCoeff.Text);
				Config.conf.lengthCoefficient = double.Parse(settingMeasurementForm.tbLengthCoeff.Text);
				Config.conf.hdrPixelCoeff = double.Parse(settingMeasurementForm.tbHdrPixelCoeff.Text);
				Config.conf.nokCounter = int.Parse(settingMeasurementForm.tbNokCounter.Text);
				Config.conf.saveResultsToXML = settingMeasurementForm.cbSaveMeasResults.Checked;
				Config.conf.image_counter = int.Parse(settingMeasurementForm.tbImageCounter.Text);
				Config.conf.exitWhenNOK = settingMeasurementForm.cbNokExit.Checked;
			}
			Config.SaveConfigurations();
		}

		private void SaveCameraParameters(SettingSensorForm sForm)
		{
			if (sForm.addingNewCamera && (enumDeviceType)sForm.cbDeviceType.SelectedItem == enumDeviceType.CAMERA)
			{
				long result = 0L;
				bool flag = long.TryParse(sForm.tbCamSerialNumber.Text, out result);
				if (!sForm.cbDirectShow.Checked && (!flag || result == 0L))
				{
					MessageBox.Show("Lütfen Kamera Seri Numarasını Doğru Giriniz !!!");
					return;
				}
				if (Config.conf.cameraInfos == null)
				{
					Config.conf.cameraInfos = new List<CamInfo>();
				}
				CamInfo camInfo = new CamInfo();
				camInfo.name = sForm.tbCameraName.Text;
				camInfo.serial = sForm.tbCamSerialNumber.Text;
				camInfo.exposureTime = double.Parse(sForm.tbCamExpTime.Text);
				camInfo.fps = double.Parse(sForm.tbCamFPS.Text);
				camInfo.width = int.Parse(sForm.tbCamWidth.Text);
				camInfo.height = int.Parse(sForm.tbCamHeight.Text);
				camInfo.stereoYShiftValue = double.Parse(sForm.tbStereoPairYShift.Text);
				camInfo.directShowCam = sForm.cbDirectShow.Checked;
				camInfo.flipHorizontal = sForm.cbFlipHorizontal.Checked;
				camInfo.flipVertical = sForm.cbFlipVertical.Checked;
				if (Config.conf.cameraInfos.Count == 0)
				{
					Config.conf.cameraInfos.Add(camInfo);
					sForm.addingNewCamera = false;
					return;
				}
				int num = Config.conf.cameraInfos.FindIndex((CamInfo x) => x.serial == camInfo.serial);
				int num2 = Config.conf.cameraInfos.FindIndex((CamInfo x) => x.name == camInfo.name);
				if (num != -1)
				{
					MessageBox.Show("Daha Önce Aynı Seri Numara ile Başka Kamera Kayıt Edilmiş !!!");
					return;
				}
				if (num2 != -1)
				{
					MessageBox.Show("Daha Önce Aynı İsim ile Başka Kamera Kayıt Edilmiş !!!");
					return;
				}
				Config.conf.cameraInfos.Add(camInfo);
				sForm.addingNewCamera = false;
			}
			else if ((enumDeviceType)sForm.cbDeviceType.SelectedItem == enumDeviceType.SCANNER3D && sForm.addingNewCamera)
			{
				if (!IsValidIPv4(sForm.tbCamSerialNumber.Text))
				{
					MessageBox.Show("Geçerli bir IP Adresi giriniz !...");
					return;
				}
				if (string.IsNullOrEmpty(sForm.tbCameraName.Text))
				{
					MessageBox.Show("Geçerli bir Aygıt İsmi Giriniz !...");
					return;
				}
				Scanner3D scanner3D = new Scanner3D(sForm.tbCameraName.Text, sForm.tbCamSerialNumber.Text);
				scanner3D.width = int.Parse(sForm.tbCamWidth.Text);
				scanner3D.height = int.Parse(sForm.tbCamHeight.Text);
				scanner3D.exposureTime = double.Parse(sForm.tbCamExpTime.Text);
				Devices.dev.AddScanner3D(scanner3D);
				Devices.SaveDevices();
			}
			else if ((enumDeviceType)sForm.cbDeviceType.SelectedItem == enumDeviceType.HIKCAMERA && sForm.addingNewCamera)
			{
				if (!IsValidIPv4(sForm.tbCamSerialNumber.Text))
				{
					MessageBox.Show("Geçerli bir IP Adresi giriniz !...");
					return;
				}
				if (string.IsNullOrEmpty(sForm.tbCameraName.Text))
				{
					MessageBox.Show("Geçerli bir Aygıt İsmi Giriniz !...");
					return;
				}
				HikCamera hikCamera = new HikCamera(sForm.tbCameraName.Text, sForm.tbCamSerialNumber.Text);
				hikCamera.width = int.Parse(sForm.tbCamWidth.Text);
				hikCamera.height = int.Parse(sForm.tbCamHeight.Text);
				hikCamera.exposureTime = double.Parse(sForm.tbCamExpTime.Text);
				Devices.dev.AddPiCamera(hikCamera);
				Devices.SaveDevices();
			}
			else if ((enumDeviceType)sForm.cbDeviceType.SelectedItem == enumDeviceType.PiCAMERA && sForm.addingNewCamera)
			{
				if (!IsValidIPv4(sForm.tbCamSerialNumber.Text))
				{
					MessageBox.Show("Geçerli bir IP Adresi giriniz !...");
					return;
				}
				if (string.IsNullOrEmpty(sForm.tbCameraName.Text))
				{
					MessageBox.Show("Geçerli bir Aygıt İsmi Giriniz !...");
					return;
				}
				PiCamera piCamera = new PiCamera(sForm.tbCameraName.Text, sForm.tbCamSerialNumber.Text);
				piCamera.width = int.Parse(sForm.tbCamWidth.Text);
				piCamera.height = int.Parse(sForm.tbCamHeight.Text);
				piCamera.exposureTime = double.Parse(sForm.tbCamExpTime.Text);
				Devices.dev.AddPiCamera(piCamera);
				Devices.SaveDevices();
			}
			else
			{
				if (sForm.cBoxCameras.SelectedItem == null)
				{
					return;
				}
				int num3 = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)sForm.cBoxCameras.SelectedItem);
				if (num3 != -1)
				{
					StartMeasurement.listCameras[num3].camInfo.exposureTime = double.Parse(sForm.tbCamExpTime.Text);
					StartMeasurement.listCameras[num3].camInfo.fps = double.Parse(sForm.tbCamFPS.Text);
					StartMeasurement.listCameras[num3].camInfo.width = int.Parse(sForm.tbCamWidth.Text);
					StartMeasurement.listCameras[num3].camInfo.height = int.Parse(sForm.tbCamHeight.Text);
					StartMeasurement.listCameras[num3].camInfo.stereoYShiftValue = double.Parse(sForm.tbStereoPairYShift.Text);
					StartMeasurement.listCameras[num3].camInfo.directShowCam = sForm.cbDirectShow.Checked;
					StartMeasurement.listCameras[num3].camInfo.flipHorizontal = sForm.cbFlipHorizontal.Checked;
					StartMeasurement.listCameras[num3].camInfo.flipVertical = sForm.cbFlipVertical.Checked;
				}
				else if (Devices.dev.listScanners != null)
				{
					int num4 = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)sForm.cBoxCameras.SelectedItem);
					if (num4 != -1)
					{
						Devices.dev.listScanners[num4].exposureTime = double.Parse(sForm.tbCamExpTime.Text);
						Devices.SaveDevices();
					}
				}
			}
		}

		private bool IsValidIPv4(string ip)
		{
			if (IPAddress.TryParse(ip, out var address))
			{
				return address.AddressFamily == AddressFamily.InterNetwork;
			}
			return false;
		}

		private void btnMeasSetting_Click(object sender, EventArgs e)
		{
			if (pnlSetMain.Controls.Count > 0)
			{
				foreach (Control control in pnlSetMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in pnlMenuBar.Controls)
			{
				control2.BackColor = Color.FromArgb(36, 36, 49);
			}
			if (settingMeasurementForm == null)
			{
				settingMeasurementForm = new SettingMeasurementForm();
				settingMeasurementForm.TopLevel = false;
				pnlSetMain.Controls.Add(settingMeasurementForm);
				settingMeasurementForm.Location = new Point(0, 0);
				settingMeasurementForm.Show();
			}
			else
			{
				settingMeasurementForm.Visible = true;
				settingMeasurementForm.tbCalibCoeff.Text = Config.conf.pixelToWorldCoeffficient.ToString();
				settingMeasurementForm.ReloadConfigData();
			}
			btnMeasSetting.BackColor = Color.FromArgb(36, 36, 40);
		}
	}
}
