using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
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
			// Config.cfg, Devices.dev, *.dtb, CAL\ göreli yolla açılıyor: program başka klasörden
			// (kısayol, Başlangıç) açılsa da program klasöründe çalışsın (bulgu 1-4)
			Environment.CurrentDirectory = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
			if (!HandleRunningInstance())
			{
				return;
			}
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(defaultValue: false);
			Theme.Install();
			// Uzun yükleme adımlarında açılış ekranı "Yanıt vermiyor" gölgesine dönmesin
			DisableProcessWindowsGhosting();
			// Ayar, program, cihaz, PLC ve ölçüm yüklemeleri açılış ekranı görünürken
			// FormInitialize_Shown içinde, ilerleme çubuğuyla yapılır.
			Application.Run(new FormInitialize());
		}

		/// <summary>
		/// Program zaten açıksa eskiyi sormadan öldürmez (bulgu 1-2): kullanıcıya sorulur.
		/// Evet: eski kopya kapatılır, bu kopya açılır. Hayır: eski pencere öne getirilir, bu kopya kapanır.
		/// </summary>
		/// <returns>Bu kopya açılmaya devam etsin mi.</returns>
		private static bool HandleRunningInstance()
		{
			Process current = Process.GetCurrentProcess();
			List<Process> others = Process.GetProcessesByName(current.ProcessName).Where((Process p) => p.Id != current.Id).ToList();
			if (others.Count == 0)
			{
				return true;
			}
			DialogResult answer = MessageBox.Show("Akım Vision zaten açık.\n\nAçık olanı kapatıp yeniden açmak ister misiniz?\n(Hayır: açık olan pencereye geçilir.)",
				"Akım Vision", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
			if (answer == DialogResult.Yes)
			{
				foreach (Process p in others)
				{
					try
					{
						p.Kill();
						p.WaitForExit(5000);
					}
					catch (Exception)
					{
						// kapanmış ya da yetki yok: yine de açılmayı dene
					}
				}
				return true;
			}
			foreach (Process p in others)
			{
				IntPtr h = p.MainWindowHandle;
				if (h != IntPtr.Zero)
				{
					ShowWindow(h, 9); // SW_RESTORE
					SetForegroundWindow(h);
					break;
				}
			}
			return false;
		}

		[DllImport("user32.dll")]
		private static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

		[DllImport("user32.dll")]
		private static extern bool SetForegroundWindow(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern void DisableProcessWindowsGhosting();
	}
}
