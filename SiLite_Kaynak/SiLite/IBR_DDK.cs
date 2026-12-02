using System.Runtime.InteropServices;

namespace SiLite
{
	public class IBR_DDK
	{
		public delegate void CallBackDelegate(short device, short Addr, short typ, uint intval, double dValue);

		private const string dllPath = "IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll";

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Setup(short language, string filename, int parent, string passwort);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll", CharSet = CharSet.Ansi)]
		public static extern short Device_GetName(short language, string filename, short devicenr, short typ, short output, sbyte[] info);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_OpenSetup(string filename);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern void Device_CloseSetup();

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_GetChar(int address, ref byte value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_GetInt(int address, ref short value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_GetFloat(int address, ref float value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_SetChar(int address, byte value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_SetInt(int address, short value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_SetFloat(int address, float value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Init(short language, string filename, int parent, int wh);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_InitEx(short language, string filename, int parent, int wh, CallBackDelegate function);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_DeInit();

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern void Device_PreInit(short InitTimes, short UseValueEx, short Reserve1, short Reserve2, short Reserve3, short Reserve4, short Reserve5);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_CheckInitCall(short devicenr);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern void Device_GetVersion(ref short ver1, ref short ver2);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Trigger(short devicenr, short source, short typ);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Value(short devicenr, short address, ref double value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_ValueEx(short devicenr, short address, short mode, ref double value, ref short status, short fs_addr, ref short fs_flag);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Collect(short devicenr, ref short address, ref double value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Latch(short devicenr);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Read(short devicenr, short address, ref double value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_AdressOnOff(short devicenr, short address, short status);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_AdjInput(short devicenr, short address, short typ, double master, ref float reserve);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_DigFilter(short devicenr, short address, ref double value, short Resolution, short Level);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Inp(short devicenr, short input1, ref short state);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Out(short devicenr, short output, short state);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_SendCommand(short devicenr, short address, short com, int param1, int param2, int param3);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_LimitCheck(short devicenr, short address, short mode, double UpLimit, double LowLimit, short zeit);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Print(short devicenr, string str1);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Input(short devicenr, int anzchr, byte endechr, int TimeOut, ref string str1);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_TriggerIndirect(short devicenr, short source, short typ);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_ValueIndirect(short devicenr, short address);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_CollectIndirect(short devicenr, short address);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_LatchIndirect(short devicenr);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_ReadIndirect(short devicenr, short input1);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_InpIndirect(short devicenr, short input1);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_OutIndirect(short devicenr, short output, short state);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_DefineGage(short gagenr, ref short devicenr, ref short Addr, ref double Koeff);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_UndefineGage(short gagenr);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_GageValue(short gagenr, ref double value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_GageLatch();

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_GageRead(short gagenr, ref double value);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_ZeroAdj(short gagenr, double preset, ref double Offset);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_ResetAdj(short gagenr);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Win_MechAdj(short gagenr, int parent, string password);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Win_ZeroAdj(short gagenr, int parent, string password);

		[DllImport("IBR_DDK_V5_10_Beta_x64\\ibr_ddk.dll")]
		public static extern short Device_Win_Cal(short gagenr, int parent, string password);
	}
}
