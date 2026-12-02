using System;
using System.Linq;

namespace SiLite
{
	[Serializable]
	public class CMD : IDisposable
	{
		public string command;

		public void RunCommand()
		{
			string text = command;
			if (text == null)
			{
				return;
			}
			switch (text.Length)
			{
			case 5:
				switch (text[4])
				{
				case '1':
					if (text == "CAM_1")
					{
						SwitchCam_1();
					}
					break;
				case '2':
					_ = text == "CAM_2";
					break;
				case '3':
					_ = text == "CAM_3";
					break;
				case '4':
					_ = text == "CAM_4";
					break;
				}
				break;
			case 7:
				switch (text[0])
				{
				case 'P':
				{
					if (!(text == "PRJ_OFF"))
					{
						break;
					}
					Form1.isPLCDataSending = true;
					Communication.isProfinetReadyToSend();
					ProfinetObject profinetObject4 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.projector);
					if (Communication.plc != null && profinetObject4 != null)
					{
						Communication.plc.Write(profinetObject4.address, false);
						if (StartMeasurement.SelectedCamera != null)
						{
							StartMeasurement.SelectedCamera.SetCameraExposure(StartMeasurement.SelectedCamera.camInfo.exposureTime);
						}
						StartMeasurement.isProjectorEnable = false;
					}
					Form1.isPLCDataSending = false;
					break;
				}
				case 'R':
					if (text == "RING_ON")
					{
						Form1.isPLCDataSending = true;
						Communication.isProfinetReadyToSend();
						ProfinetObject profinetObject5 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
						if (Communication.plc != null && profinetObject5 != null)
						{
							Communication.plc.Write(profinetObject5.address, true);
							StartMeasurement.isRingLightEnable = true;
						}
						Form1.isPLCDataSending = false;
					}
					break;
				case 'G':
					if (text == "GET_HDR" && StartMeasurement.SelectedCamera != null)
					{
						if (Config.conf.hdrImageEnable)
						{
							StartMeasurement.SelectedCamera.GetHdrImage();
						}
						else if (StartMeasurement.SelectedCamera.deviceTriggerEnable)
						{
							StartMeasurement.SelectedCamera.PushDeviceTrigger();
						}
					}
					break;
				}
				break;
			case 8:
				switch (text[0])
				{
				case 'R':
					if (text == "RING_OFF")
					{
						Form1.isPLCDataSending = true;
						Communication.isProfinetReadyToSend();
						ProfinetObject profinetObject3 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
						if (Communication.plc != null && profinetObject3 != null)
						{
							Communication.plc.Write(profinetObject3.address, false);
							StartMeasurement.isRingLightEnable = false;
						}
						Form1.isPLCDataSending = false;
					}
					break;
				case 'L':
					if (text == "LASER_ON")
					{
						ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.laser);
						if (profinetObject2 != null)
						{
							Form1.isPLCDataSending = true;
							Communication.isProfinetReadyToSend();
							Communication.plc.Write(profinetObject2.address, true);
							Form1.isPLCDataSending = false;
						}
						Form1.isPLCDataSending = false;
					}
					break;
				}
				break;
			case 9:
				switch (text[0])
				{
				case 'L':
				{
					if (!(text == "LASER_OFF"))
					{
						break;
					}
					Form1.isPLCDataSending = true;
					ProfinetObject profinetObject7 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.laser);
					if (profinetObject7 != null)
					{
						Communication.isProfinetReadyToSend();
						Communication.plc.Write(profinetObject7.address, false);
						if (StartMeasurement.SelectedCamera != null)
						{
							if (StartMeasurement.SelectedCamera != null)
							{
								StartMeasurement.SelectedCamera.SetCameraExposure(StartMeasurement.SelectedCamera.camInfo.exposureTime);
							}
							StartMeasurement.SelectedCamera.DeviceTriggerEnable();
							StartMeasurement.isLaserEnable = false;
							StartMeasurement.isRawImage = true;
							StartMeasurement.SelectedCamera.camInfo.profilerEnable = false;
							StartMeasurement.SelectedCamera.camInfo.warpImage = true;
						}
					}
					Form1.isPLCDataSending = false;
					break;
				}
				case 'N':
					if (text == "NEXT_STEP")
					{
						Form1.isPLCDataSending = true;
						Communication.isProfinetReadyToSend();
						ProfinetObject profinetObject6 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.sonraki_adim);
						if (Communication.plc != null && profinetObject6 != null)
						{
							Communication.plc.Write(profinetObject6.address, true);
						}
						Form1.isPLCDataSending = false;
					}
					break;
				}
				break;
			case 6:
			{
				if (!(text == "PRJ_ON"))
				{
					break;
				}
				Form1.isPLCDataSending = true;
				Communication.isProfinetReadyToSend();
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.projector);
				if (Communication.plc != null && profinetObject != null)
				{
					Communication.plc.Write(profinetObject.address, true);
					if (StartMeasurement.SelectedCamera != null)
					{
						StartMeasurement.SelectedCamera.SetCameraExposure(Config.conf.expTimeProjector);
					}
					StartMeasurement.isProjectorEnable = true;
				}
				Form1.isPLCDataSending = false;
				break;
			}
			case 10:
				if (text == "SAVE_IMAGE" && StartMeasurement.SelectedCamera != null)
				{
					if (Config.conf.hdrImageEnable)
					{
						StartMeasurement.SelectedCamera.GetHdrImage();
						StartMeasurement.SelectedCamera.getHdrImage.Save(Config.conf.saveImagePath + "\\image_" + Config.conf.image_counter + ".BMP");
						Config.conf.image_counter++;
						Config.SaveConfigurations();
						UpdateErrorInfo.ShowOnRunInfo(Config.conf.saveImagePath + "\\image_" + Config.conf.image_counter + ".BMP", clearBeforeText: false, isFault: false);
					}
					else if (StartMeasurement.SelectedCamera.deviceTriggerEnable)
					{
						StartMeasurement.SelectedCamera.PushDeviceTrigger();
					}
				}
				break;
			}
		}

		private void SwitchCam_1()
		{
		}

		~CMD()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
		}
	}
}
