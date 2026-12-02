using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormModeLInterpolate : Form
	{
		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		private Image<Gray, byte> imgProjector;

		private Image<Gray, byte> imgCheckerBoard;

		public FormModeLInterpolate()
		{
			Location = lastPosition;
			InitializeComponent();
		}

		private void FormModelProperty_Load(object sender, EventArgs e)
		{
			UpdateLayers();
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
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			if (imgProjector == null || imgCheckerBoard == null)
			{
				MessageBox.Show("Lütfen Her iki Imajı da Set Edin !!");
				return;
			}
			if (string.IsNullOrEmpty(tbZValue.Text))
			{
				MessageBox.Show("Lütfen Mevcut Z Yükseliğini Giriniz !!!");
				return;
			}
			Layer item = default;
			item.img4Z = imgProjector.Clone();
			item.img4XY = imgCheckerBoard.Clone();
			item.zValue = double.Parse(tbZValue.Text);
			Interpolation.inter.layers.Add(item);
			Interpolation.SaveConfigurations();
			UpdateLayers();
			MessageBox.Show("Layer Başarılı bir Şekilde Eklendi ");
		}

		private void UpdateLayers()
		{
			cbInterpolateData.Items.Clear();
			for (int i = 0; i < Interpolation.inter.layers.Count; i++)
			{
				cbInterpolateData.Items.Add(Interpolation.inter.layers[i].zValue);
			}
		}

		private void btnSwitchLaser_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.isLaserEnable)
			{
				Form1.isPLCDataSending = true;
				Thread.Sleep(100);
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.projector);
				if (profinetObject != null)
				{
					Communication.plc.Write(profinetObject.address, false);
					if (StartMeasurement.SelectedCamera != null)
					{
						StartMeasurement.SelectedCamera.SetCameraExposure(StartMeasurement.SelectedCamera.camInfo.exposureTime);
					}
					btnSwitchLaser.BackgroundImage = Resources.icons8_Toggle_Off_32px;
					StartMeasurement.isLaserEnable = false;
				}
				Form1.isPLCDataSending = false;
				return;
			}
			Form1.isPLCDataSending = true;
			Thread.Sleep(100);
			ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.projector);
			if (profinetObject2 != null)
			{
				Communication.plc.Write(profinetObject2.address, true);
				if (StartMeasurement.SelectedCamera != null)
				{
					StartMeasurement.SelectedCamera.SetCameraExposure(Config.conf.expTimeProjector);
				}
				btnSwitchLaser.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
				StartMeasurement.isLaserEnable = true;
			}
			Form1.isPLCDataSending = false;
		}

		private void btnBackLight_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.isbackLightEnable)
			{
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
				Form1.isPLCDataSending = true;
				Thread.Sleep(100);
				if (profinetObject != null)
				{
					Communication.plc.Write(profinetObject.address, false);
					btnBackLight.BackgroundImage = Resources.icons8_Toggle_Off_32px;
					StartMeasurement.isbackLightEnable = false;
				}
				Form1.isPLCDataSending = false;
			}
			else
			{
				ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
				Form1.isPLCDataSending = true;
				Thread.Sleep(100);
				if (profinetObject2 != null)
				{
					Communication.plc.Write(profinetObject2.address, true);
					btnBackLight.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
					StartMeasurement.isbackLightEnable = true;
				}
				Form1.isPLCDataSending = false;
			}
		}

		private void btnGetPrjImage_Click(object sender, EventArgs e)
		{
			if (Config.conf.hdrImageEnable)
			{
				if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
				{
					StartMeasurement.SelectedCamera.camInfo.warpImage = true;
					StartMeasurement.SelectedCamera.GetHdrImage();
					imgProjector = StartMeasurement.SelectedCamera.getImage.Clone();
					pBoxProjectorImage.Image = imgProjector.Resize(pBoxProjectorImage.Width, pBoxProjectorImage.Height, Inter.Linear).Bitmap;
					StartMeasurement.SelectedCamera.camInfo.warpImage = false;
				}
			}
			else if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				StartMeasurement.SelectedCamera.camInfo.warpImage = true;
				StartMeasurement.SelectedCamera.PushDeviceTrigger();
				imgProjector = StartMeasurement.SelectedCamera.getImage;
				pBoxProjectorImage.Image = imgProjector.Resize(pBoxProjectorImage.Width, pBoxProjectorImage.Height, Inter.Linear).Bitmap;
				StartMeasurement.SelectedCamera.camInfo.warpImage = false;
			}
			pBoxProjectorImage.Refresh();
		}

		private void btnGetCamImage_Click(object sender, EventArgs e)
		{
			if (Config.conf.hdrImageEnable)
			{
				if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
				{
					StartMeasurement.SelectedCamera.camInfo.warpImage = true;
					StartMeasurement.SelectedCamera.GetHdrImage();
					imgCheckerBoard = StartMeasurement.SelectedCamera.getImage;
					pBoxCamImage.Image = imgCheckerBoard.Resize(pBoxCamImage.Width, pBoxCamImage.Height, Inter.Linear).Bitmap;
					StartMeasurement.SelectedCamera.camInfo.warpImage = false;
				}
			}
			else if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				StartMeasurement.SelectedCamera.camInfo.warpImage = true;
				StartMeasurement.SelectedCamera.PushDeviceTrigger();
				imgCheckerBoard = StartMeasurement.SelectedCamera.getImage;
				pBoxCamImage.Image = imgCheckerBoard.Resize(pBoxCamImage.Width, pBoxCamImage.Height, Inter.Linear).Bitmap;
				StartMeasurement.SelectedCamera.camInfo.warpImage = false;
			}
			pBoxCamImage.Refresh();
		}

		private void btnCameraProperties_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				StartMeasurement.SelectedCamera.OpenDeviceProperties();
			}
		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		private void cbInterpolateData_SelectedIndexChanged(object sender, EventArgs e)
		{
			int num = Interpolation.inter.layers.FindIndex((Layer x) => x.zValue == (double)cbInterpolateData.SelectedItem);
			if (num != -1)
			{
				pBoxProjectorImage.Image = Interpolation.inter.layers[num].img4Z.Resize(pBoxProjectorImage.Width, pBoxProjectorImage.Height, Inter.Cubic).Bitmap;
				pBoxCamImage.Image = Interpolation.inter.layers[num].img4XY.Resize(pBoxProjectorImage.Width, pBoxProjectorImage.Height, Inter.Cubic).Bitmap;
				tbZValue.Text = Interpolation.inter.layers[num].zValue.ToString();
			}
		}
	}
}
