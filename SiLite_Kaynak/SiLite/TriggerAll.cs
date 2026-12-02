using System;
using System.Collections.Generic;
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
			for (int num = 0; num < list2.Count; num++)
			{
				PiCamera capturedCam = list2[num];
				uint expUs = ((exposureUs != 0) ? exposureUs : ((uint)capturedCam.exposureTime));
				array[num] = Task.Run(() =>
				{
					capturedCam.TriggerCapture("MAIN_CAM", expUs);
				});
			}
			Task.WaitAll(array);
			result = 1.0;
		}
	}
}
