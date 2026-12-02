using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class SettingMeasurementForm : Form
	{
		public SettingMeasurementForm()
		{
			InitializeComponent();
			ReloadConfigData();
		}

		public void ReloadConfigData()
		{
			tbCircleMarkerOffset.Text = Config.conf.circleMarkerInnerOuterOffset.ToString();
			tbCalibCoeff.Text = Config.conf.pixelToWorldCoeffficient.ToString();
			cbMeasResolutions.SelectedItem = Config.conf.measResolution;
			cbMeasRounds.SelectedItem = Config.conf.measRound.ToString();
			tbEdgeStrength.Text = Config.conf.defaultEdgeStrength.ToString();
			tbSphereTolerance.Text = Config.conf.sphereTolerance.ToString();
			tbAngleCoeff.Text = Config.conf.angleCoefficient.ToString();
			tbDiameterCoeff.Text = Config.conf.diaCoefficient.ToString();
			tbLengthCoeff.Text = Config.conf.lengthCoefficient.ToString();
			tbHdrPixelCoeff.Text = Config.conf.hdrPixelCoeff.ToString();
			tbSaveImagePath.Text = Config.conf.saveImagePath;
			tbNokCounter.Text = Config.conf.nokCounter.ToString();
			cbSaveMeasResults.Checked = Config.conf.saveResultsToXML;
			tbImageCounter.Text = Config.conf.image_counter.ToString();
			cbNokExit.Checked = Config.conf.exitWhenNOK;
			cbNokShowImage.Checked = Config.conf.whenMeasFinishedShowImage;
			cbDlServer.Checked = Config.conf.dlServerEnabled;
		}

		private void btnRefresh_Click(object sender, EventArgs e)
		{
			tbCalibCoeff.Text = Config.conf.pixelToWorldCoeffficient.ToString();
			cbMeasResolutions.SelectedItem = Config.conf.measResolution;
			cbMeasRounds.SelectedItem = Config.conf.measRound.ToString();
			tbEdgeStrength.Text = Config.conf.defaultEdgeStrength.ToString();
			tbSphereTolerance.Text = Config.conf.sphereTolerance.ToString();
		}

		private void btnSelectFolder_Click(object sender, EventArgs e)
		{
			using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
			{
				if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
				{
					tbDataSetFilePath.Text = folderBrowserDialog.SelectedPath;
				}
			}
		}

		private void tbOcrAngle_TextChanged(object sender, EventArgs e)
		{
			string.IsNullOrEmpty(tbOcrBinarizePercentage.Text);
		}

		private void groupBox1_Enter(object sender, EventArgs e)
		{
		}

		private void tbOcrAngle_TextChanged_1(object sender, EventArgs e)
		{
		}

		private void btnDLServerOnOff_Click(object sender, EventArgs e)
		{
		}

		private void tbCalibCoeff_TextChanged(object sender, EventArgs e)
		{
		}

		private void btnSelectImagePath_Click(object sender, EventArgs e)
		{
			using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
			{
				if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
				{
					tbSaveImagePath.Text = folderBrowserDialog.SelectedPath;
					Config.conf.saveImagePath = folderBrowserDialog.SelectedPath;
					Config.SaveConfigurations();
				}
			}
		}

		private void cbSaveMeasResults_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void btnResetXML_Click(object sender, EventArgs e)
		{
			if (File.Exists("MeasResults.xml"))
			{
				try
				{
					File.Delete("MeasResults.xml");
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
				MessageBox.Show("Ölçüm Sonuçları XML Dosyası Sıfırlandı !");
			}
		}

		private void btnResetImageCounter_Click(object sender, EventArgs e)
		{
			Config.conf.image_counter = 0;
			Config.SaveConfigurations();
		}

		private void cbNokExit_CheckedChanged(object sender, EventArgs e)
		{
			Config.conf.exitWhenNOK = cbNokExit.Checked;
			Config.SaveConfigurations();
		}

		private void cbNokShowImage_CheckedChanged(object sender, EventArgs e)
		{
			Config.conf.whenMeasFinishedShowImage = cbNokShowImage.Checked;
			Config.SaveConfigurations();
		}

		private void cbDlServer_CheckedChanged(object sender, EventArgs e)
		{
			Config.conf.dlServerEnabled = cbDlServer.Checked;
			Config.SaveConfigurations();
		}
	}
}
