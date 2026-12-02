using System;
using System.ComponentModel;
using System.Drawing;
using System.IO.Ports;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using S7.Net;
using S7.Net.Types;

namespace SiLite
{
	public class Communication : Form
	{
		public enum enumMeasFeatures
		{
			Diameter,
			Length,
			Angle
		}

		private delegate void delMeasInProgress();

		public static Communication com;

		public string portName;

		public string baudrate;

		public static SerialPort spScales;

		public static SerialPort spController;

		public static Socket socket_sender;

		private ConnectionWaitingForm waitConnectionForm;

		public static bool socketConnected;

		private System.Windows.Forms.Timer tmrRefreshScale;

		private IContainer components;

		private delMeasInProgress delege;

		private enumMeasFeatures enamMeasChar;

		public static Plc plc;

		public static bool foreverConnectEth = true;

		private string scalesData;

		private string cuData;

		public static int input_1 = 0;

		public static int input_2 = 0;

		public static int input_3 = 0;

		public static int input_4 = 0;

		private static string lastSendPosition = "";

		private static bool serialPortFeedback = false;

		public static bool isPositionDone = false;

		public static bool isHomingDone = false;

		public static bool isGetDtvPos = false;

		public static bool isGetDtvProbePos = false;

		private static string sentCommand;

		public static Communication CreateAsSingleton()
		{
			if (com == null)
			{
				com = new Communication();
			}
			return com;
		}

		public Communication()
		{
			try
			{
				if (Config.conf.cuPortName != null)
				{
					spController = new SerialPort();
					spController.PortName = Config.conf.cuPortName;
					spController.BaudRate = int.Parse(Config.conf.cuBaudRate);
					spController.StopBits = StopBits.One;
					spController.DataBits = 8;
					spController.Parity = Parity.None;
					spController.DtrEnable = true;
					spController.RtsEnable = true;
					spController.Open();
					Thread.Sleep(1000);
				}
				if (Config.conf.profinetEnabled)
				{
					// PLC bağlantısı arka planda: PLC'ye ulaşılamazsa program ~20 sn beklemeden açılır.
					// Bağlantı gelene kadar okuma/yazma "PLC Bağlantısı Mevcut Değil" diyerek atlanır.
					Task.Run(() =>
					{
						InitProfiNet();
					});
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: true, isFault: true);
				});
			}
			_ = Config.conf.offlineMode;
		}

		private static int profinetConnecting;

		public void InitProfiNet()
		{
			// Aynı anda tek bağlantı denemesi (açılıştaki arka plan bağlantısı ile
			// Form1'deki yeniden bağlanma döngüsü çakışmasın)
			if (Interlocked.CompareExchange(ref profinetConnecting, 1, 0) != 0)
			{
				return;
			}
			try
			{
				InitProfiNetCore();
			}
			finally
			{
				Interlocked.Exchange(ref profinetConnecting, 0);
			}
		}

		private void InitProfiNetCore()
		{
			try
			{
				CpuType cpu = CpuType.S71200;
				switch (Config.conf.profinetPlcType)
				{
				case "S7-200":
					cpu = CpuType.S7200;
					break;
				case "S7-300":
					cpu = CpuType.S7300;
					break;
				case "S7-400":
					cpu = CpuType.S7400;
					break;
				case "S7-1200":
					cpu = CpuType.S71200;
					break;
				case "S7-1500":
					cpu = CpuType.S71500;
					break;
				}
				plc = new Plc(cpu, Config.conf.profinetIpAdress, (short)Config.conf.profinetRack, (short)Config.conf.profinetSlot);
				plc.Open();
				Thread.Sleep(100);
			}
			catch (Exception)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("ProfiNet Bağlantı Hatası !", clearBeforeText: false, isFault: false);
				});
			}
		}

		public static void isProfinetReadyToSend()
		{
			Form1.isProfinetReadyToSend.WaitOne(Config.conf.profinetReadyToSendWaitTime);
		}

		public static void ReadProfinetDB(ref ProfinetObject profinetObject)
		{
			try
			{
				if (plc != null)
				{
					if (plc.IsConnected)
					{
						try
						{
							switch (profinetObject.dataType)
							{
							case profinetDataTypes.string_:
							{
								char[] array = S7.Net.Types.String.FromByteArray(plc.ReadBytes(DataType.DataBlock, int.Parse(profinetObject.address), 0, 100)).ToCharArray();
								array[0] = ' ';
								profinetObject.value = new string(array);
								break;
							}
							case profinetDataTypes.float_:
								profinetObject.value = ((float)plc.Read(profinetObject.address)).ToString();
								break;
							case profinetDataTypes.integer_:
								profinetObject.value = ((ushort)plc.Read(profinetObject.address)).ConvertToShort().ToString();
								break;
							case profinetDataTypes.bool_:
								profinetObject.value = (bool)plc.Read(profinetObject.address);
								break;
							case profinetDataTypes.short_:
								profinetObject.value = ((ushort)plc.Read(profinetObject.address)).ConvertToShort().ToString();
								break;
							case profinetDataTypes.real:
								profinetObject.value = ((ushort)plc.Read(profinetObject.address)).ToString();
								break;
							case profinetDataTypes.word_:
								profinetObject.value = ((double)plc.Read(profinetObject.address)).ToString();
								break;
							case profinetDataTypes.dword_:
								profinetObject.value = ((long)plc.Read(profinetObject.address)).ToString();
								break;
							}
							return;
						}
						catch (Exception)
						{
							UpdateErrorInfo.ShowOnRunInfo(profinetObject.definition + " OKUMA HATASI !!!", clearBeforeText: true, isFault: true);
							return;
						}
					}
					UpdateErrorInfo.ShowOnRunInfo("PLC Bağlantısı Mevcut Değil. Lütfen Önce Bağlantıyı Kurunuz !", clearBeforeText: false, isFault: false);
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("PLC Bağlantısı Mevcut Değil. Lütfen Önce Bağlantıyı Kurunuz !", clearBeforeText: false, isFault: false);
				}
			}
			catch (Exception ex2)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: true, isFault: true);
			}
		}

		private void MeasurementIsProcessing()
		{
			if (waitConnectionForm == null)
			{
				waitConnectionForm = new ConnectionWaitingForm();
				waitConnectionForm.TopLevel = false;
				Form1.form1.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.Controls.Add(waitConnectionForm);
				}));
				waitConnectionForm.BringToFront();
			}
			waitConnectionForm.Invoke((MethodInvoker)(() =>
			{
				waitConnectionForm.Location = new Point(Form1.form1.Width / 2 - waitConnectionForm.Width / 2, Form1.form1.Height / 2 - waitConnectionForm.Height / 2);
				waitConnectionForm.Show();
			}));
		}

		private void ConnectServer()
		{
			delege = MeasurementIsProcessing;
			while (foreverConnectEth)
			{
				try
				{
					delege();
					new IPEndPoint(Dns.GetHostEntry(Dns.GetHostName()).AddressList[0], 11111);
					socket_sender = new Socket(SocketType.Stream, ProtocolType.Tcp);
					socket_sender.Connect("192.168.100.10", 7);
					DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow.Add(TimeSpan.FromMilliseconds(2000.0));
					while (!socket_sender.Connected)
					{
						if (!(DateTimeOffset.UtcNow < dateTimeOffset))
						{
							UpdateErrorInfo.ShowOnRunInfo("Bağlantı Zaman Aşımına Uğradı !!!", clearBeforeText: false, isFault: false);
							break;
						}
						Thread.Sleep(5);
					}
					if (socket_sender.Connected)
					{
						socketConnected = true;
						foreverConnectEth = false;
						Task.Run(() =>
						{
							listenServer();
						});
						Thread.Sleep(1000);
						SendCommand("get_scales");
					}
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				}
			}
		}

		private void listenServer()
		{
			byte[] array = new byte[100];
			int num = 0;
			while (socket_sender.Connected)
			{
				try
				{
					num = socket_sender.Receive(array, 0, 100, SocketFlags.None);
					if (num > 0)
					{
						string text = Encoding.ASCII.GetString(array, 0, num);
						switch (text)
						{
						case "pos_done":
							isPositionDone = true;
							break;
						case "homing_done":
							isHomingDone = true;
							UpdateErrorInfo.ShowOnRunInfo(" Homing Başarılı !!!", clearBeforeText: true, isFault: true);
							break;
						case "pos_error":
							UpdateErrorInfo.ShowOnRunInfo(" Pozisyonlama Hesap Hatası, Restart Ediliyor", clearBeforeText: true, isFault: true);
							break;
						default:
							if (text.StartsWith("error"))
							{
								text = text.Remove(0, 5);
								UpdateErrorInfo.ShowOnRunInfo(text, clearBeforeText: true, isFault: true);
								break;
							}
							if (text.StartsWith("dtv_pos"))
							{
								text = text.Remove(0, 7);
								StartMeasurement.dtvPosValue = double.Parse(text);
								isGetDtvPos = true;
								break;
							}
							if (text.StartsWith("dtv_probe_pos"))
							{
								text = text.Remove(0, 13);
								StartMeasurement.dtvProbePosValue = double.Parse(text);
								isGetDtvProbePos = true;
								break;
							}
							switch (text)
							{
							case "green_pushed":
								ShowMeasStartForm();
								UpdateErrorInfo.ShowOnRunInfo("Yeşil Buton Basıldı !!!", clearBeforeText: true, isFault: true);
								break;
							case "red_pushed":
								UpdateErrorInfo.ShowOnRunInfo("Kırmızı Buton Basıldı !!!", clearBeforeText: true, isFault: true);
								break;
							case "twin_pushed":
								ShowLoadPartForm();
								UpdateErrorInfo.ShowOnRunInfo("Twin Buton Basıldı !!!", clearBeforeText: true, isFault: true);
								break;
							}
							break;
						}
						num = 0;
						array = new byte[100];
					}
					Thread.Sleep(1);
				}
				catch (Exception)
				{
					foreverConnectEth = true;
					Task.Run(() =>
					{
						ConnectServer();
					});
				}
			}
		}

		private void SpScales_DataReceived(object sender, SerialDataReceivedEventArgs e)
		{
			scalesData = spScales.ReadLine();
			spScales.DiscardInBuffer();
			if (!string.IsNullOrEmpty(scalesData))
			{
				if (scalesData.StartsWith("X"))
				{
					scalesData = scalesData.Remove(0, 1);
					double.TryParse(scalesData, out StartMeasurement.xScaleValue);
					_ = StartMeasurement.xScaleValue;
					StartMeasurement.xScaleValue_old = true;
				}
				else if (scalesData.StartsWith("Y"))
				{
					scalesData = scalesData.Remove(0, 1);
					double.TryParse(scalesData, out StartMeasurement.yScaleValue);
					StartMeasurement.yScaleValue_old = true;
				}
				else if (scalesData.StartsWith("ZL"))
				{
					scalesData = scalesData.Remove(0, 2);
					double.TryParse(scalesData, out StartMeasurement.zlScaleValue);
					StartMeasurement.zlScaleValue_old = true;
				}
				else if (scalesData.StartsWith("ZR"))
				{
					scalesData = scalesData.Remove(0, 2);
					double.TryParse(scalesData, out StartMeasurement.zrScaleValue);
					StartMeasurement.zrScaleValue_old = true;
				}
				else if (scalesData.StartsWith("C"))
				{
					scalesData = scalesData.Remove(0, 1);
					double.TryParse(scalesData, out StartMeasurement.cScaleValue);
					StartMeasurement.cScaleValue_old = true;
				}
			}
			scalesData = "";
		}

		public void ShowMeasStartForm()
		{
			if (MeasStartForm.measStartForm == null)
			{
				MeasStartForm.measStartForm = new MeasStartForm();
				MeasStartForm.measStartForm.TopLevel = false;
				Form1.form1.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.Controls.Add(MeasStartForm.measStartForm);
				}));
				MeasStartForm.measStartForm.BringToFront();
			}
			MeasStartForm.measStartForm.Invoke((MethodInvoker)(() =>
			{
				MeasStartForm.measStartForm.btnLoadPart.Visible = false;
				MeasStartForm.measStartForm.btnStartMeas.Visible = true;
			}));
			MeasStartForm.measStartForm.Invoke((MethodInvoker)(() =>
			{
				MeasStartForm.measStartForm.Location = new Point(Form1.form1.Width / 2 - MeasStartForm.measStartForm.Width / 2, Form1.form1.Height / 2 - MeasStartForm.measStartForm.Height / 2);
				MeasStartForm.measStartForm.Show();
			}));
		}

		public void ShowLoadPartForm()
		{
			if (MeasStartForm.measStartForm == null)
			{
				MeasStartForm.measStartForm = new MeasStartForm();
				MeasStartForm.measStartForm.TopLevel = false;
				Form1.form1.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.Controls.Add(MeasStartForm.measStartForm);
				}));
				MeasStartForm.measStartForm.BringToFront();
			}
			MeasStartForm.measStartForm.Invoke((MethodInvoker)(() =>
			{
				MeasStartForm.measStartForm.btnLoadPart.Visible = true;
				MeasStartForm.measStartForm.btnStartMeas.Visible = false;
			}));
			MeasStartForm.measStartForm.Invoke((MethodInvoker)(() =>
			{
				MeasStartForm.measStartForm.Location = new Point(Form1.form1.Width / 2 - MeasStartForm.measStartForm.Width / 2, Form1.form1.Height / 2 - MeasStartForm.measStartForm.Height / 2);
				MeasStartForm.measStartForm.Show();
			}));
		}

		public static void SendCommand(string cmd)
		{
			if (spController != null)
			{
				if (!spController.IsOpen)
				{
					UpdateErrorInfo.ShowOnRunInfo("Serial Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
					return;
				}
				string text = cmd + "#";
				spController.Write(text);
			}
		}

		public static void SendRotaryCommand(double posAngle, int speed)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
				return;
			}
			isPositionDone = false;
			string s = "SROT" + $"{posAngle * Config.conf.rotaryPulseDeg:000000}" + $"{speed:000000}";
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			socket_sender.Send(bytes);
		}

		public static void SendPIDCommand(double pos)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
			}
			else
			{
				string s = "PID" + $"{pos:000000}";
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				socket_sender.Send(bytes);
			}
		}

		public static void SendSpeedCommand(int speed)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
			}
			else
			{
				string s = "spd" + $"{speed:0000}";
				byte[] bytes = Encoding.ASCII.GetBytes(s);
				socket_sender.Send(bytes);
			}
		}

		public static double GetDtvPos()
		{
			if (socket_sender != null && socket_sender.Connected)
			{
				SendCommand("get_dtv");
				isGetDtvPos = false;
				DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow.Add(TimeSpan.FromMilliseconds(2000.0));
				while (!isGetDtvPos)
				{
					if (!(DateTimeOffset.UtcNow < dateTimeOffset))
					{
						MessageBox.Show("Kontrol Ünitesinden DTV_POS Alınamadı !!!");
						StartMeasurement.dtvPosValue = 0.0;
						break;
					}
					Thread.Sleep(5);
				}
			}
			return StartMeasurement.dtvPosValue;
		}

		public static double GetDtvProbePos()
		{
			if (socket_sender != null && socket_sender.Connected)
			{
				SendCommand("probe_get_dtv");
				isGetDtvProbePos = false;
				DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow.Add(TimeSpan.FromMilliseconds(2000.0));
				while (!isGetDtvProbePos)
				{
					if (!(DateTimeOffset.UtcNow < dateTimeOffset))
					{
						MessageBox.Show("Kontrol Ünitesinden DTV_PROBE_POS Alınamadı !!!");
						StartMeasurement.dtvProbePosValue = 0.0;
						break;
					}
					Thread.Sleep(5);
				}
			}
			return StartMeasurement.dtvProbePosValue;
		}

		public static void SendYAxisCommand(CenterFind pos)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
				return;
			}
			isPositionDone = false;
			string s = "Y" + $"{pos.targetPosition:000000}";
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			socket_sender.Send(bytes);
		}

		public static void SendYAxisCommand(CenterFind pos, int speed)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
				return;
			}
			isPositionDone = false;
			string s = "YS" + $"{pos.targetPosition:000000}" + $"{speed.ToString():000000}";
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			socket_sender.Send(bytes);
		}

		public static void SendYAxisCommand(double pos, int speed)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
				return;
			}
			isPositionDone = false;
			string s = "YS" + $"{pos:000000}" + $"{speed.ToString():000000}";
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			socket_sender.Send(bytes);
		}

		public static void SendYAxisCommand(double value)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
				return;
			}
			isPositionDone = false;
			string s = "Y" + $"{value:000000}";
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			socket_sender.Send(bytes);
		}

		public static void SendPosCommand(Position pos)
		{
			if (socket_sender == null)
			{
				return;
			}
			if (!socket_sender.Connected)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Ethernet Bağlantısı Yok !!!", clearBeforeText: false, isFault: false);
				});
				return;
			}
			isPositionDone = false;
			string text = "X" + $"{pos.xPosition:000000}";
			string text2 = "Z" + $"{pos.zPosition:000000}";
			string s = text + text2;
			byte[] bytes = Encoding.ASCII.GetBytes(s);
			socket_sender.Send(bytes);
		}
	}
}
