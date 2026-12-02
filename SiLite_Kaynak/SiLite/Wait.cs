using System;
using System.Linq;
using System.Threading;

namespace SiLite
{
	[Serializable]
	public class Wait
	{
		public enum enumWaitType
		{
			constTimer,
			waitSelectedSignal,
			waitUntil
		}

		public int waitInMs;

		public enumWaitType waitType;

		public ProfinetObject signal;

		public void WaitOperate(ref bool interrupt)
		{
			switch (waitType)
			{
			case enumWaitType.constTimer:
				Thread.Sleep(waitInMs);
				break;
			case enumWaitType.waitSelectedSignal:
				UpdateErrorInfo.ShowOnRunInfo(signal.definition + " sinyali bekleniyor !!!", clearBeforeText: true, isFault: true);
				if (signal.value != null)
				{
					Form1.isPLCDataSending = true;
					Communication.isProfinetReadyToSend();
					ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == signal.mission);
					ProfinetObject profinetObject3 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.interrupt);
					while (!(bool)profinetObject2.value && !interrupt)
					{
						if (profinetObject3 != null)
						{
							Communication.ReadProfinetDB(ref profinetObject3);
							interrupt = (bool)profinetObject3.value;
						}
						Communication.ReadProfinetDB(ref profinetObject2);
						Thread.Sleep(100);
					}
					Communication.plc.Write(profinetObject2.address, false);
					while (!interrupt)
					{
						Communication.ReadProfinetDB(ref profinetObject2);
						if (!(bool)profinetObject2.value)
						{
							break;
						}
						Communication.plc.Write(profinetObject2.address, false);
						Thread.Sleep(10);
					}
					Form1.isPLCDataSending = false;
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo(signal.definition + " sinyal okuması yapılamadı !!!", clearBeforeText: true, isFault: true);
				}
				UpdateErrorInfo.ShowOnRunInfo(signal.definition + " sinyal tamamlandı !!!", clearBeforeText: true, isFault: true);
				break;
			case enumWaitType.waitUntil:
				UpdateErrorInfo.ShowOnRunInfo(signal.definition + " sinyali Okunuyor !!!", clearBeforeText: true, isFault: true);
				if (signal.value != null)
				{
					Form1.isPLCDataSending = true;
					Communication.isProfinetReadyToSend();
					ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == signal.mission);
					Communication.ReadProfinetDB(ref profinetObject);
					if ((bool)profinetObject.value)
					{
						StartMeasurement.interruptReset = true;
					}
					Thread.Sleep(100);
					Form1.isPLCDataSending = false;
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo(signal.definition + " sinyal okuması yapılamadı !!!", clearBeforeText: true, isFault: true);
				}
				UpdateErrorInfo.ShowOnRunInfo(signal.definition + " sinyal tamamlandı !!!", clearBeforeText: true, isFault: true);
				break;
			}
		}
	}
}
