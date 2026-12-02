using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SiLite
{
	public partial class MeasStartForm : Form
	{
		public static MeasStartForm measStartForm;

		private double timeInterval = 5.0;

		public MeasStartForm()
		{
			InitializeComponent();
			measStartForm = this;
		}

		private void CameraConnectionIssueForm_Load(object sender, EventArgs e)
		{
		}

		private void lblMessage_Click(object sender, EventArgs e)
		{
		}

		private void btnExitSleepMode_Click(object sender, EventArgs e)
		{
			Hide();
		}

		public void CloseInfo()
		{
			Hide();
		}

		private void CamSleepForm_FormClosed(object sender, FormClosedEventArgs e)
		{
		}

		private void btnLoadPart_Click(object sender, EventArgs e)
		{
			if (Config.conf.loadPartPos != 0)
			{
				Communication.SendYAxisCommand(Config.conf.loadPartPos);
			}
			else
			{
				UpdateErrorInfo.ShowOnRunInfo("Load Part Pos  = 0 !!!", clearBeforeText: true, isFault: true);
			}
			Hide();
		}

		private void btnStartMeas_Click(object sender, EventArgs e)
		{
			StartMeasurement.interruptReset = false;
			_ = DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem;
			Hide();
		}
	}
}
