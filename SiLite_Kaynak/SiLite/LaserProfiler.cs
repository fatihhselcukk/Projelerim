using System;
using System.Linq;
using System.Threading;

namespace SiLite
{
	[Serializable]
	public class LaserProfiler
	{
		public string name;

		public CamInfo whichCamera;

		public LaserFilter laserFilter;

		public PointsToRegression pntsRegression;

		public bool LaserON()
		{
			bool result = false;
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.laser);
			if (profinetObject != null)
			{
				if (!ChangeCamera())
				{
					UpdateErrorInfo.ShowOnRunInfo("Seçili Kameraya Geçiş Yapılamadı !!!", clearBeforeText: true, isFault: true);
					return false;
				}
				Form1.isPLCDataSending = true;
				Communication.isProfinetReadyToSend();
				Communication.plc.Write(profinetObject.address, true);
				if (StartMeasurement.SelectedCamera != null)
				{
					StartMeasurement.SelectedCamera.SetCameraExposure(Config.conf.expTimeLaser);
					StartMeasurement.isLaserEnable = true;
					StartMeasurement.isRawImage = false;
					StartMeasurement.SelectedCamera.camInfo.profilerEnable = true;
					StartMeasurement.SelectedCamera.camInfo.warpImage = true;
					Thread.Sleep(Config.conf.laserWarmingTime);
					StartMeasurement.SelectedCamera.PushDeviceTrigger();
					result = true;
				}
				Form1.isPLCDataSending = false;
			}
			Form1.isPLCDataSending = false;
			return result;
		}

		public bool LaserOFF()
		{
			bool result = false;
			Form1.isPLCDataSending = true;
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.laser);
			if (profinetObject != null)
			{
				Communication.isProfinetReadyToSend();
				Communication.plc.Write(profinetObject.address, false);
				if (StartMeasurement.SelectedCamera != null)
				{
					StartMeasurement.SelectedCamera.SetCameraExposure(whichCamera.exposureTime);
					StartMeasurement.SelectedCamera.camInfo.profilerEnable = false;
					StartMeasurement.SelectedCamera.camInfo.warpImage = true;
					StartMeasurement.isLaserEnable = false;
					StartMeasurement.isRawImage = true;
					result = true;
				}
			}
			Form1.isPLCDataSending = false;
			return result;
		}

		public bool ChangeCamera()
		{
			bool result = false;
			int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.serial == whichCamera.serial);
			if (num != -1 && StartMeasurement.listCameras[num] != null && StartMeasurement.listCameras[num].isCameraOnline)
			{
				StartMeasurement.SelectedCamera = StartMeasurement.listCameras[num];
				result = true;
			}
			return result;
		}
	}
}
