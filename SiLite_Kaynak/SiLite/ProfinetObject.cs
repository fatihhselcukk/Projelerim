using System;

namespace SiLite
{
	[Serializable]
	public class ProfinetObject : IDisposable
	{
		public string definition;

		public string address;

		public bool isContiniouslyRead;

		public bool isAlarm;

		public bool isMasterAlarm;

		public profinetDataTypes dataType;

		public profinetMissions mission;

		public string alarmMessage = "";

		public object value;

		public void Dispose()
		{
			Dispose();
		}
	}
}
