using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.Threading;
using System.Windows.Forms;
using S7.Net;
using S7.Net.Types;
using SiLite.Properties;

namespace SiLite
{
	public partial class SettingOutputsForm : Form
	{
		private string[] ports;

		private string selectedPath4Starting;

		private string selectedPath4MeasInfo;

		public SettingOutputsForm()
		{
			InitializeComponent();
			ReloadConfigData();
		}

		private void SettingOutputsForm_Load(object sender, EventArgs e)
		{
			ports = SerialPort.GetPortNames();
			ComboBox.ObjectCollection items = cbPorts.Items;
			object[] items2 = ports;
			items.AddRange(items2);
			cbAddProfinetObject.Items.Clear();
			if (ProfinetObjectDatabase.db.listProfinetObjects != null)
			{
				foreach (ProfinetObject listProfinetObject in ProfinetObjectDatabase.db.listProfinetObjects)
				{
					cbAddProfinetObject.Items.Add(listProfinetObject.definition);
				}
			}
			cbSelectedMission.Items.Clear();
			cbSelectedMission.DataSource = Enum.GetValues(typeof(profinetMissions));
			tbReadyToSend.Text = Config.conf.profinetReadyToSendWaitTime.ToString();
		}

		private void ReloadConfigData()
		{
			tbServicePort.Text = Config.conf.servicePort.ToString();
			if (!Config.conf.wcfStatus)
			{
				btnWCFOnOff.BackgroundImage = Resources.icons8_Toggle_Off_32px;
			}
			if (Program.serviceStatus)
			{
				tbServiceStatus.Text = "Servis Aktif";
				tbServiceStatus.BackColor = Color.LimeGreen;
				btnWCFServiceStart.Text = "Service Stop";
			}
			else
			{
				tbServiceStatus.Text = "Servis Deaktif";
				tbServiceStatus.BackColor = Color.Red;
				btnWCFServiceStart.Text = "Service Start";
			}
			tbProfinetReadCycleTime.Text = Config.conf.profinetReadCycleTime.ToString();
			cBoxCpuType.SelectedItem = Config.conf.profinetPlcType;
			tbProfiNetIP.Text = Config.conf.profinetIpAdress;
			tbProfiNetRack.Text = Config.conf.profinetRack.ToString();
			tbProfiNetSlot.Text = Config.conf.profinetSlot.ToString();
			cbProfinetEnable.Checked = Config.conf.profinetEnabled;
		}

		private void btnWCFServiceStart_Click(object sender, EventArgs e)
		{
			if (btnWCFServiceStart.Text == "Service Start")
			{
				Uri uri = new Uri("http://localhost:" + Config.conf.servicePort);
				try
				{
					Program.host = new ServiceHost(typeof(EasyRotService), uri);
					ServiceMetadataBehavior serviceMetadataBehavior = new ServiceMetadataBehavior();
					serviceMetadataBehavior.HttpGetEnabled = true;
					serviceMetadataBehavior.MetadataExporter.PolicyVersion = PolicyVersion.Policy15;
					Program.host.Description.Behaviors.Add(serviceMetadataBehavior);
					Program.host.Open();
					Program.serviceStatus = true;
					tbServiceStatus.Text = "Servis Aktif";
					tbServiceStatus.BackColor = Color.LimeGreen;
					btnWCFServiceStart.Text = "Service Stop";
					return;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
					Program.serviceStatus = false;
					tbServiceStatus.Text = "Servis Deaktif";
					tbServiceStatus.BackColor = Color.Red;
					return;
				}
			}
			if (btnWCFServiceStart.Text == "Service Stop")
			{
				try
				{
					Program.host.Close();
					tbServiceStatus.BackColor = Color.Red;
					tbServiceStatus.Text = "Servis Deaktif";
					btnWCFServiceStart.Text = "Service Start";
				}
				catch (Exception ex2)
				{
					MessageBox.Show(ex2.Message);
				}
			}
		}

		private void btnWCFOnOff_Click(object sender, EventArgs e)
		{
			if (Config.conf.wcfStatus)
			{
				btnWCFOnOff.BackgroundImage = Resources.icons8_Toggle_Off_32px;
				Config.conf.wcfStatus = false;
				tbServiceStatus.BackColor = Color.Red;
				tbServiceStatus.Text = "Servis Deaktif";
			}
			else
			{
				btnWCFOnOff.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
				Config.conf.wcfStatus = true;
				tbServiceStatus.BackColor = Color.LimeGreen;
				tbServiceStatus.Text = "Servis Aktif";
			}
			Config.SaveConfigurations();
		}

		private void btnServiceRestart_Click(object sender, EventArgs e)
		{
			try
			{
				Program.host.Close();
				tbServiceStatus.BackColor = Color.Red;
				tbServiceStatus.Text = "Servis Deaktif";
				Thread.Sleep(500);
				Uri uri = new Uri("http://localhost:" + Config.conf.servicePort);
				Program.host = new ServiceHost(typeof(EasyRotService), uri);
				ServiceMetadataBehavior serviceMetadataBehavior = new ServiceMetadataBehavior();
				serviceMetadataBehavior.HttpGetEnabled = true;
				serviceMetadataBehavior.MetadataExporter.PolicyVersion = PolicyVersion.Policy15;
				Program.host.Description.Behaviors.Add(serviceMetadataBehavior);
				Program.host.Open();
				tbServiceStatus.BackColor = Color.LimeGreen;
				tbServiceStatus.Text = "Servis Aktif";
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnWCFClientTest_Click(object sender, EventArgs e)
		{
			try
			{
				if (string.IsNullOrEmpty(TbWCFClientParam.Text) || string.IsNullOrWhiteSpace(TbWCFClientParam.Text))
				{
					MessageBox.Show("Lütfen Parametre Giriniz !", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnAddProfinetDB_Click(object sender, EventArgs e)
		{
			new AddProfinetDbForm(cbAddProfinetObject).Show();
			btnEdit.Enabled = false;
		}

		private void btnDelProfinetDB_Click(object sender, EventArgs e)
		{
			if (cbAddProfinetObject.SelectedItem == null || MessageBox.Show((string)cbAddProfinetObject.SelectedItem + " İsimli DB yi Silmek İstediğinizden Emin misiniz ?", "UYARI", MessageBoxButtons.YesNo) != DialogResult.Yes || ProfinetObjectDatabase.db.listProfinetObjects.RemoveAll((ProfinetObject x) => x.definition == (string)cbAddProfinetObject.SelectedItem) <= 0)
			{
				return;
			}
			ProfinetObjectDatabase.SaveConfigurations();
			cbAddProfinetObject.Items.Clear();
			cbAddProfinetObject.Text = "";
			tbSelectedDBAdress.Text = "";
			tbSelectedDBDefinition.Text = "";
			cbSelectedDBContiniousReading.Checked = false;
			cbSelectedDataType.Text = "";
			foreach (ProfinetObject listProfinetObject in ProfinetObjectDatabase.db.listProfinetObjects)
			{
				cbAddProfinetObject.Items.Add(listProfinetObject.definition);
			}
			btnEdit.Enabled = false;
			btnSaveChangesSelectedItem.Visible = false;
			tbSelectedDBAdress.ReadOnly = true;
			tbSelectedDBDefinition.ReadOnly = true;
			cbSelectedDataType.Enabled = false;
			cbSelectedDBContiniousReading.Enabled = false;
			cbSelectedMission.Enabled = false;
		}

		private void cbAddProfinetObject_SelectedIndexChanged(object sender, EventArgs e)
		{
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.Find((ProfinetObject x) => x.definition == (string)cbAddProfinetObject.SelectedItem);
			if (!string.IsNullOrEmpty(profinetObject.definition))
			{
				tbSelectedDBDefinition.Text = profinetObject.definition;
				tbSelectedDBAdress.Text = profinetObject.address;
				cbSelectedDataType.Text = profinetObject.dataType.ToString();
				cbSelectedDBContiniousReading.Checked = profinetObject.isContiniouslyRead;
				cbSelectedMission.SelectedItem = profinetObject.mission;
				cbAlarm.Checked = profinetObject.isAlarm;
				cbMasterAlarm.Checked = profinetObject.isMasterAlarm;
				rtbAlarmMessage.Text = profinetObject.alarmMessage;
				btnEdit.Enabled = true;
			}
			cbSelectedDataType.Items.Clear();
			cbSelectedDataType.Items.AddRange(Enum.GetValues(typeof(profinetDataTypes)).Cast<object>().ToArray());
			btnSaveChangesSelectedItem.Visible = false;
			tbSelectedDBAdress.ReadOnly = true;
			tbSelectedDBDefinition.ReadOnly = true;
			cbSelectedDataType.Enabled = false;
			cbSelectedDBContiniousReading.Enabled = false;
			cbSelectedMission.Enabled = false;
			rtbAlarmMessage.Enabled = false;
		}

		private void btnEdit_Click(object sender, EventArgs e)
		{
			if (cbAddProfinetObject.SelectedItem == null)
			{
				return;
			}
			btnSaveChangesSelectedItem.Visible = true;
			tbSelectedDBAdress.ReadOnly = false;
			tbSelectedDBDefinition.ReadOnly = false;
			cbSelectedDataType.Enabled = true;
			cbSelectedDBContiniousReading.Enabled = true;
			cbSelectedMission.Enabled = true;
			cbAlarm.Enabled = true;
			cbMasterAlarm.Enabled = true;
			int num = ProfinetObjectDatabase.db.listProfinetObjects.FindIndex((ProfinetObject x) => x.definition == (string)cbAddProfinetObject.SelectedItem);
			if (num != -1)
			{
				if (ProfinetObjectDatabase.db.listProfinetObjects[num].mission == profinetMissions.alarm)
				{
					rtbAlarmMessage.Enabled = true;
				}
				else
				{
					rtbAlarmMessage.Enabled = false;
				}
			}
			else
			{
				rtbAlarmMessage.Enabled = false;
			}
		}

		private void btnSaveChangesSelectedItem_Click(object sender, EventArgs e)
		{
			btnSaveChangesSelectedItem.Visible = false;
			tbSelectedDBAdress.ReadOnly = true;
			tbSelectedDBDefinition.ReadOnly = true;
			cbSelectedDataType.Enabled = false;
			cbSelectedDBContiniousReading.Enabled = false;
			cbSelectedMission.Enabled = false;
			cbAlarm.Enabled = false;
			cbMasterAlarm.Enabled = false;
			rtbAlarmMessage.Enabled = false;
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.Find((ProfinetObject x) => x.definition == (string)cbAddProfinetObject.SelectedItem);
			profinetObject.address = tbSelectedDBAdress.Text;
			profinetObject.definition = tbSelectedDBDefinition.Text;
			if (cbSelectedDataType.SelectedItem != null)
			{
				profinetObject.dataType = (profinetDataTypes)cbSelectedDataType.SelectedItem;
			}
			if (cbSelectedMission.SelectedItem != null)
			{
				profinetObject.mission = (profinetMissions)cbSelectedMission.SelectedItem;
			}
			profinetObject.isContiniouslyRead = cbSelectedDBContiniousReading.Checked;
			profinetObject.isAlarm = cbAlarm.Checked;
			profinetObject.isMasterAlarm = cbMasterAlarm.Checked;
			profinetObject.alarmMessage = rtbAlarmMessage.Text;
			int index = ProfinetObjectDatabase.db.listProfinetObjects.FindIndex((ProfinetObject x) => x.definition == (string)cbAddProfinetObject.SelectedItem);
			ProfinetObjectDatabase.db.listProfinetObjects[index] = profinetObject;
			ProfinetObjectDatabase.SaveConfigurations();
			cbAddProfinetObject.Items.Clear();
			foreach (ProfinetObject listProfinetObject in ProfinetObjectDatabase.db.listProfinetObjects)
			{
				cbAddProfinetObject.Items.Add(listProfinetObject.definition);
			}
		}

		private void btnConnect_Click(object sender, EventArgs e)
		{
			try
			{
				if (Communication.plc != null)
				{
					if (!Communication.plc.IsConnected)
					{
						Communication.com.InitProfiNet();
						Thread.Sleep(100);
					}
				}
				else
				{
					Communication.com.InitProfiNet();
					Thread.Sleep(100);
				}
				if (Communication.plc.IsConnected)
				{
					btnConnect.Enabled = false;
					btnDisConnect.Enabled = true;
					grpBoxProfiNetTest.Enabled = true;
				}
				else
				{
					btnConnect.Enabled = true;
					btnDisConnect.Enabled = false;
					grpBoxProfiNetTest.Enabled = false;
				}
			}
			catch (Exception ex)
			{
				btnConnect.Enabled = true;
				btnDisConnect.Enabled = false;
				grpBoxProfiNetTest.Enabled = false;
				MessageBox.Show(ex.Message);
			}
		}

		private void btnDisConnect_Click(object sender, EventArgs e)
		{
			try
			{
				if (Communication.plc.IsConnected)
				{
					Communication.plc.Close();
				}
				if (!Communication.plc.IsConnected)
				{
					btnConnect.Enabled = true;
					btnDisConnect.Enabled = false;
					grpBoxProfiNetTest.Enabled = false;
				}
				else
				{
					btnConnect.Enabled = false;
					btnDisConnect.Enabled = true;
					grpBoxProfiNetTest.Enabled = true;
				}
			}
			catch (Exception ex)
			{
				btnConnect.Enabled = false;
				btnDisConnect.Enabled = true;
				grpBoxProfiNetTest.Enabled = true;
				MessageBox.Show(ex.Message);
			}
		}

		private void btnSendProfiNet_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(tbProfinedDBAdress.Text))
			{
				MessageBox.Show("Lütfen Database Adres Giriniz !");
				return;
			}
			try
			{
				if (Communication.plc != null)
				{
					if (Communication.plc.IsConnected)
					{
						string text = (string)cbType1.SelectedItem;
						if (text == null)
						{
							return;
						}
						switch (text.Length)
						{
						case 5:
							switch (text[0])
							{
							case 'F':
								if (text == "Float")
								{
									Communication.plc.Write(tbProfinedDBAdress.Text, float.Parse(tbWriteData.Text));
								}
								break;
							case 'S':
								if (text == "Short")
								{
									Communication.plc.Write(tbProfinedDBAdress.Text, short.Parse(tbWriteData.Text));
								}
								break;
							case 'D':
								if (text == "DWord")
								{
									Communication.plc.Write(tbProfinedDBAdress.Text, long.Parse(tbWriteData.Text));
								}
								break;
							}
							break;
						case 4:
							switch (text[0])
							{
							case 'W':
								if (text == "Word")
								{
									Communication.plc.Write(tbProfinedDBAdress.Text, double.Parse(tbWriteData.Text));
								}
								break;
							case 'R':
								if (text == "Real")
								{
									Communication.plc.Write(tbProfinedDBAdress.Text, float.Parse(tbWriteData.Text));
								}
								break;
							case 'B':
								if (text == "Bool")
								{
									if (tbWriteData.Text == "1")
									{
										Communication.plc.Write(tbProfinedDBAdress.Text, true);
									}
									else if (tbWriteData.Text == "0")
									{
										Communication.plc.Write(tbProfinedDBAdress.Text, false);
									}
								}
								break;
							}
							break;
						case 6:
							if (text == "String")
							{
								string text2 = tbWriteData.Text;
								byte[] collection = S7.Net.Types.String.ToByteArray(text2, text2.Length);
								List<byte> list = new List<byte>();
								byte item = (byte)text2.Length;
								byte item2 = (byte)text2.Length;
								list.Add(item);
								list.Add(item2);
								list.AddRange(collection);
								Communication.plc.WriteBytes(DataType.DataBlock, int.Parse(tbProfinedDBAdress.Text), int.Parse(tbByteCount.Text), list.ToArray());
							}
							break;
						case 3:
							if (text == "int")
							{
								Communication.plc.Write(tbProfinedDBAdress.Text, short.Parse(tbWriteData.Text).ConvertToUshort());
							}
							break;
						}
					}
					else
					{
						MessageBox.Show("PLC Bağlantısı Mevcut Değil. Lütfen Önce Bağlantıyı Kurunuz !");
					}
				}
				else
				{
					MessageBox.Show("PLC Bağlantısı Mevcut Değil. Lütfen Önce Bağlantıyı Kurunuz !");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnReadProfiNet_Click(object sender, EventArgs e)
		{
			if (string.IsNullOrEmpty(tbProfinedDBAdress.Text))
			{
				MessageBox.Show("Lütfen Database Adres Giriniz !");
				return;
			}
			ServicePointManager.Expect100Continue = false;
			try
			{
				if (Communication.plc != null)
				{
					if (Communication.plc.IsConnected)
					{
						string text = (string)cbType2.SelectedItem;
						if (text == null)
						{
							return;
						}
						switch (text.Length)
						{
						case 5:
							switch (text[0])
							{
							case 'F':
								if (text == "Float")
								{
									tbReadData.Text = ((float)Communication.plc.Read(tbProfinedDBAdress.Text)).ToString();
								}
								break;
							case 'S':
								if (text == "Short")
								{
									tbReadData.Text = ((ushort)Communication.plc.Read(tbProfinedDBAdress.Text)).ConvertToShort().ToString();
								}
								break;
							case 'D':
								if (text == "DWord")
								{
									tbReadData.Text = ((long)Communication.plc.Read(tbProfinedDBAdress.Text)).ToString();
								}
								break;
							}
							break;
						case 4:
							switch (text[0])
							{
							case 'W':
								if (text == "Word")
								{
									tbReadData.Text = ((double)Communication.plc.Read(tbProfinedDBAdress.Text)).ToString();
								}
								break;
							case 'R':
								if (text == "Real")
								{
									tbReadData.Text = ((ushort)Communication.plc.Read(tbProfinedDBAdress.Text)).ToString();
								}
								break;
							case 'B':
								if (text == "Bool")
								{
									if ((bool)Communication.plc.Read(tbProfinedDBAdress.Text))
									{
										tbReadData.Text = "1";
									}
									else
									{
										tbReadData.Text = "0";
									}
								}
								break;
							}
							break;
						case 6:
							if (text == "String")
							{
								char[] array2 = S7.Net.Types.String.FromByteArray(Communication.plc.ReadBytes(DataType.DataBlock, int.Parse(tbProfinedDBAdress.Text), int.Parse(tbByteCount.Text), 100)).ToCharArray();
								array2[0] = ' ';
								tbReadData.Text = new string(array2);
							}
							break;
						case 3:
							if (text == "int")
							{
								tbReadData.Text = ((ushort)Communication.plc.Read(tbProfinedDBAdress.Text)).ConvertToShort().ToString();
							}
							break;
						case 9:
							if (text == "DataBlock")
							{
								byte[] array = Communication.plc.ReadBytes(DataType.DataBlock, int.Parse(tbProfinedDBAdress.Text), 0, int.Parse(tbByteCount.Text));
								for (int i = 0; i < array.Length; i++)
								{
									MessageBox.Show(array[0].SelectBit(i).ToString());
								}
							}
							break;
						case 7:
						case 8:
							break;
						}
					}
					else
					{
						MessageBox.Show("PLC Bağlantısı Mevcut Değil. Lütfen Önce Bağlantıyı Kurunuz !");
					}
				}
				else
				{
					MessageBox.Show("PLC Bağlantısı Mevcut Değil. Lütfen Önce Bağlantıyı Kurunuz !");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void cbProfinetEnable_CheckedChanged(object sender, EventArgs e)
		{
			Config.conf.profinetEnabled = cbProfinetEnable.Checked;
			Config.SaveConfigurations();
		}

		private void cbSelectedMission_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cbPorts_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void cbSelectedDBContiniousReading_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void cbMasterAlarm_Click(object sender, EventArgs e)
		{
			if (cbMasterAlarm.Checked && ProfinetObjectDatabase.db != null && ProfinetObjectDatabase.db.listProfinetObjects.Count > 0 && ProfinetObjectDatabase.db.listProfinetObjects.FindIndex((ProfinetObject x) => x.isMasterAlarm) != -1)
			{
				MessageBox.Show("Master Alarm Daha Önce Kayıt Edilmiş, \n Önceki kayıtı silmeden tekrar ekleyemezsiniz !!!");
				cbMasterAlarm.Checked = false;
			}
		}

		private void groupBox3_Enter(object sender, EventArgs e)
		{
		}
	}
}
