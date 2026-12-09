using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SiLite
{
	public static class UpdateErrorInfo
	{
		public static bool debugMode;

		public static async void ShowOnRunInfo(string errorText, bool clearBeforeText = false, bool isFault = false, [CallerLineNumber] int lineNumber = 0, [CallerMemberName] string caller = null)
		{
			if (Form1.form1 == null)
			{
				return;
			}
			await Task.Run(() => Form1.form1.lblRunInfo.Invoke((MethodInvoker)(() =>
			{
				if (!isFault)
				{
					Form1.form1.lblRunInfo.BackColor = Color.LightYellow;
				}
				else
				{
					Form1.form1.lblRunInfo.BackColor = Color.IndianRed;
				}
				ListBox list = Form1.form1.lblRunInfo;
				if (clearBeforeText)
				{
					list.Items.Clear();
				}
				string line = debugMode
					? $"{DateTime.Now:T} - {errorText} (satır {lineNumber}, {caller})"
					: $"{DateTime.Now:T} - {errorText}";
				list.Items.Add(line);
				// Liste gün boyu sınırsız büyümesin
				while (list.Items.Count > MaxLines)
				{
					list.Items.RemoveAt(0);
				}
				list.TopIndex = list.Items.Count - 1;
			})));
		}

		/// <summary>Run Info'da tutulan en fazla satır.</summary>
		private const int MaxLines = 200;

		public static void Clear()
		{
			if (Form1.form1 == null)
			{
				return;
			}
			MethodInvoker clear = () =>
			{
				Form1.form1.lblRunInfo.BackColor = Color.LightYellow;
				// ListBox'ta Text = "" satırları silmiyordu (bulgu 5-1)
				Form1.form1.lblRunInfo.Items.Clear();
			};
			if (Form1.form1.lblRunInfo.InvokeRequired)
			{
				Form1.form1.lblRunInfo.Invoke(clear);
			}
			else
			{
				clear();
			}
		}
	}
}
