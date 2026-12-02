using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.ServiceModel;
using System.Windows.Forms;

namespace SiLite
{
	internal static class Program
	{
		public static bool serviceStatus;

		public static ServiceHost host;

		public static int userRightsArg = 1;

		public static string exePath;

		[STAThread]
		private static void Main()
		{
			exePath = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location) + "\\SiLite.exe";
			if (Process.GetProcessesByName(Path.GetFileNameWithoutExtension(Assembly.GetEntryAssembly().Location)).Count() > 1)
			{
				Process[] processes = Process.GetProcesses();
				List<Process> list = new List<Process>();
				for (int i = 0; i < processes.Length; i++)
				{
					if (processes[i].ProcessName == "SiLite")
					{
						list.Add(processes[i]);
					}
				}
				list.Sort((Process a, Process b) => a.StartTime.CompareTo(b.StartTime));
				if (list.Count > 1)
				{
					list.First().Kill();
				}
			}
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			Theme.Install();
			Config.CreateAsSingleton();
			Config.ReadConfigurations();
			RefDatabase.CreateAsSingleton();
			RefDatabase.dataBase.ReadReferences();
			Devices.CreateAsSingleton();
			Devices.ReadDevices();
			ProfinetObjectDatabase.CreateAsSingleton();
			ProfinetObjectDatabase.ReadDatabase();
			Measure.CreateAsSingleton();
			GraphicEngine.CreateAsSingleton();
			Interpolation.CreateAsSingleton();
			Interpolation.ReadConfigurations();
			Application.Run(new FormInitialize());
		}
	}
}
