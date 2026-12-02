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
				if (clearBeforeText)
				{
					Clear();
				}
				if (debugMode)
				{
					ListBox lblRunInfo = Form1.form1.lblRunInfo;
					lblRunInfo.Text = lblRunInfo.Text + errorText + " at line " + lineNumber + " (" + caller + ") - " + DateTime.Now.ToShortTimeString() + "\n";
				}
				else
				{
					Form1.form1.lblRunInfo.Items.Add($"{DateTime.Now:T} - {errorText}");
					Form1.form1.lblRunInfo.TopIndex = Form1.form1.lblRunInfo.Items.Count - 1;
				}
			})));
		}

		public static void Clear()
		{
			if (Form1.form1 != null)
			{
				Form1.form1.lblRunInfo.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.lblRunInfo.BackColor = Color.LightYellow;
					Form1.form1.lblRunInfo.Text = "";
				}));
			}
		}
	}
}
