using EposCmd.Net;

namespace SiLite
{
	public class MaxonMotorControl
	{
		public DeviceManager connector;

		public Device ePos;

		public static bool isDriverHomed;

		public static bool homeError;

		private string[] ports;
	}
}
