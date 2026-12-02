using System;

namespace SiLite
{
	public class DtvProbeFunc
	{
		public static DtvProbeFunc dtvProbeFunc;

		public const string filename = "IMB_Test.ddk";

		private static short[] NumOfMeaInp = new short[9];

		private static short[] DataCollectMode = new short[9];

		private static short[] CurrentMeaInp = new short[9];

		private static double[,] MeaValues = new double[9, 65];

		private static int[,] MeaInpError = new int[9, 65];

		private static short[] NewDataSet = new short[9];

		private static int StartTime;

		private static uint Counter;

		private double probVal_1;

		private double probVal_2;

		public double setval;

		public bool zeroize;

		public static DtvProbeFunc CreateAsSingleton()
		{
			if (dtvProbeFunc == null)
			{
				dtvProbeFunc = new DtvProbeFunc();
			}
			return dtvProbeFunc;
		}

		public void GetSetup()
		{
			sbyte[] info = new sbyte[1000];
			for (short num = 1; num <= 8; num++)
			{
				NumOfMeaInp[num] = 0;
				for (short num2 = 1; num2 <= 64; num2++)
				{
					if (IBR_DDK.Device_GetName(1, "IMB_Test.ddk", num, 2, num2, info) == 0)
					{
						NumOfMeaInp[num]++;
					}
				}
			}
		}

		public void DeviceSetup()
		{
			try
			{
				IBR_DDK.Device_Setup(1, "IMB_Test.ddk", 0, "");
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		public double GetMeasValue()
		{
			short address = 1;
			short address2 = 2;
			IBR_DDK.Device_Collect(1, ref address, ref probVal_1);
			IBR_DDK.Device_Collect(1, ref address2, ref probVal_2);
			double num = probVal_1 + probVal_2;
			if (zeroize)
			{
				setval = num;
				zeroize = !zeroize;
			}
			return num - setval;
		}

		public void Init()
		{
			try
			{
				if (IBR_DDK.Device_Init(1, "IMB_Test.ddk", 0, 0) != 0)
				{
					UpdateErrorInfo.ShowOnRunInfo("The device could not be opened. Please check settings behind SETUP button.", clearBeforeText: true, isFault: true);
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		public void DeInit()
		{
			try
			{
				IBR_DDK.Device_DeInit();
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		private string OutMeasPlus(int channel1, int channel2)
		{
			string result = "";
			if (MeaInpError[1, channel1] == 0 || MeaInpError[1, channel2] == 0)
			{
				double num = Convert.ToDouble(MeaValues[1, channel1]) + Convert.ToDouble(MeaValues[1, channel2]);
				if (zeroize)
				{
					setval = num;
					zeroize = !zeroize;
				}
				result = (num - setval).ToString("0.000") ?? "";
			}
			if (MeaInpError[1, channel1] == -1 || MeaInpError[1, channel2] == -1)
			{
				result = "Timeout";
			}
			if (MeaInpError[1, channel1] > 0 || MeaInpError[1, channel2] > 0)
			{
				result = "Error " + MeaInpError[1, channel1] + MeaInpError[1, channel2];
			}
			return result;
		}
	}
}
