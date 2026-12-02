using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Windows.Forms;
using EposCmd.Net;

namespace SiLite
{
	public partial class SettingDriverForm : Form
	{
		public bool isProbeAirEnabled;

		public const string filename = "IMB_Test.ddk";

		private bool out_1;

		private bool out_2;

		private bool out_3;

		private bool out_4;

		public SettingDriverForm()
		{
			InitializeComponent();
			ComboBox.ObjectCollection items = cbScalesPort.Items;
			object[] portNames = SerialPort.GetPortNames();
			items.AddRange(portNames);
			ComboBox.ObjectCollection items2 = cbContrulUnitPort.Items;
			portNames = SerialPort.GetPortNames();
			items2.AddRange(portNames);
			ReloadConfigData();
		}

		private void btnTest_Click(object sender, EventArgs e)
		{
			try
			{
				new DeviceManager();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void ReloadConfigData()
		{
			tbCuBaudrate.Text = Config.conf.cuBaudRate;
			cbContrulUnitPort.SelectedItem = Config.conf.cuPortName;
			tbSoftLimitNeg.Text = Config.conf.softLimNeg.ToString();
			tbSoftLimitPos.Text = Config.conf.softLimPos.ToString();
			tbMeasSpeed.Text = Config.conf.measurementSpeed.ToString();
			tbBaudrate.Text = Config.conf.scaleBaudrate;
			cbScalesPort.SelectedItem = Config.conf.scalePortName;
			tbRotaryPulseDeg.Text = Config.conf.rotaryPulseDeg.ToString();
			tbLoadPartPos.Text = Config.conf.loadPartPos.ToString();
		}

		private void cbPorts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cbContrulUnitPort_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnProbeAir_Click(object sender, EventArgs e)
		{
		}

		private void btnDtvProbSetup_Click(object sender, EventArgs e)
		{
			int num = IBR_DDK.Device_Setup(1, "IMB_Test.ddk", Handle.ToInt32(), "");
			if (num != 0)
			{
				MessageBox.Show("Error message of Device_Setup = Err." + Convert.ToString(num), "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1);
			}
		}

		private void btn_out1_Click(object sender, EventArgs e)
		{
			if (out_1)
			{
				Communication.SendCommand("output_1_Off");
				btn_out1.BackColor = Color.LimeGreen;
				out_1 = false;
			}
			else
			{
				Communication.SendCommand("output_1_On");
				btn_out1.BackColor = Color.FromKnownColor(KnownColor.Control);
				out_1 = true;
			}
		}

		private void btn_out2_Click(object sender, EventArgs e)
		{
			if (out_2)
			{
				Communication.SendCommand("output_2_Off");
				btn_out2.BackColor = Color.LimeGreen;
				out_2 = false;
			}
			else
			{
				Communication.SendCommand("output_2_On");
				btn_out2.BackColor = Color.FromKnownColor(KnownColor.Control);
				out_2 = true;
			}
		}

		private void btn_out3_Click(object sender, EventArgs e)
		{
			if (out_3)
			{
				Communication.SendCommand("output_3_Off");
				btn_out3.BackColor = Color.LimeGreen;
				out_3 = false;
			}
			else
			{
				Communication.SendCommand("output_3_On");
				btn_out3.BackColor = Color.FromKnownColor(KnownColor.Control);
				out_3 = true;
			}
		}

		private void btn_out4_Click(object sender, EventArgs e)
		{
			if (out_4)
			{
				Communication.SendCommand("output_4_Off");
				btn_out4.BackColor = Color.LimeGreen;
				out_4 = false;
			}
			else
			{
				Communication.SendCommand("output_4_On");
				btn_out4.BackColor = Color.FromKnownColor(KnownColor.Control);
				out_4 = true;
			}
		}
	}
}
