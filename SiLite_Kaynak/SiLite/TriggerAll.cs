using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;

namespace SiLite
{
	[Serializable]
	public class TriggerAll
	{
		public string name;

		public double result;

		public List<string> selectedCameraNames = new List<string>();

		public uint exposureUs;

		public void TriggerAllAndWait()
		{
			if (selectedCameraNames == null || selectedCameraNames.Count == 0)
			{
				return;
			}
			List<PiCamera> list = Devices.dev?.listPiCameras;
			if (list == null || list.Count == 0)
			{
				return;
			}
			List<PiCamera> list2 = list.Where((PiCamera c) => selectedCameraNames.Contains(c.Name)).ToList();
			if (list2.Count == 0)
			{
				return;
			}
			Task[] array = new Task[list2.Count];
			string[] failed = new string[list2.Count];
			for (int num = 0; num < list2.Count; num++)
			{
				int index = num;
				PiCamera capturedCam = list2[num];
				uint expUs = ((exposureUs != 0) ? exposureUs : ((uint)capturedCam.exposureTime));
				array[num] = Task.Run(() =>
				{
					bool ok = false;
					try
					{
						using (Image shot = capturedCam.TriggerCapture("MAIN_CAM", expUs))
						{
							ok = shot != null;
						}
					}
					catch (Exception ex)
					{
						capturedCam.ClearCachedImage();
						failed[index] = capturedCam.Name + " (" + ex.Message + ")";
						return;
					}
					if (!ok)
					{
						// Önceki parçanın görüntüsü kalmasın: sonraki adımlar onunla karar vermesin
						capturedCam.ClearCachedImage();
						failed[index] = capturedCam.Name + (string.IsNullOrEmpty(capturedCam.LastCaptureError) ? "" : (" (" + capturedCam.LastCaptureError + ")"));
					}
				});
			}
			Task.WaitAll(array);
			List<string> failedNames = failed.Where((string x) => x != null).ToList();
			result = (failedNames.Count == 0) ? 1.0 : 0.0;
			if (failedNames.Count > 0)
			{
				UpdateErrorInfo.ShowOnRunInfo("[TriggerAll:" + name + "] Çekim yapılamadı: " + string.Join(", ", failedNames), clearBeforeText: false, isFault: true);
			}
		}
	}
}
