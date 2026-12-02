using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class ConnectionWaitingForm : Form
	{
		public static ConnectionWaitingForm camSleepForm;

		public static bool isFinished;

		private double timeInterval = 5.0;

		public ConnectionWaitingForm()
		{
			InitializeComponent();
			camSleepForm = this;
		}

		private void AnimateLabel()
		{
			isFinished = false;
			while (this != null)
			{
				try
				{
					lblMessage.Invoke((MethodInvoker)(() =>
					{
						lblMessage.Visible = !lblMessage.Visible;
					}));
					Thread.Sleep(350);
					if (isFinished)
					{
						break;
					}
				}
				catch (Exception)
				{
				}
			}
			Invoke((MethodInvoker)(() =>
			{
				Hide();
			}));
		}

		public void Animate()
		{
			Task.Run(() =>
			{
				AnimateLabel();
			});
		}

		private void CameraConnectionIssueForm_Load(object sender, EventArgs e)
		{
			Task.Run(() =>
			{
				AnimateLabel();
			});
		}

		private void lblMessage_Click(object sender, EventArgs e)
		{
		}

		private void btnExitSleepMode_Click(object sender, EventArgs e)
		{
			Hide();
		}

		public void UpdateStepInfo(string stepText)
		{
			if (lblStepInfo.InvokeRequired)
			{
				lblStepInfo.Invoke((MethodInvoker)(() =>
				{
					lblStepInfo.Text = stepText;
				}));
			}
			else
			{
				lblStepInfo.Text = stepText;
			}
		}

		public void CloseInfo()
		{
			Hide();
		}

		private void CamSleepForm_FormClosed(object sender, FormClosedEventArgs e)
		{
			camSleepForm = null;
		}
	}
}
