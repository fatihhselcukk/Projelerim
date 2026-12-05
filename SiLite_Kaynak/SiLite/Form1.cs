using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using S7.Net;
using S7.Net.Types;
using SiLite.Properties;

namespace SiLite
{
	public partial class Form1 : Form
	{
		public delegate void dlgUpdateRamaAndCpu();

		private dlgUpdateRamaAndCpu dlgFreeRam;

		private dlgUpdateRamaAndCpu dlgUsageCPU;

		private PerformanceCounter cpuCounter;

		private BackgroundWorker updateFreeRam;

		public DahsBoardForm dashBoardForm;

		private PreferencesForm preferencesForm;

		public NewReferenceForm newReferenceForm;

		public static Form1 form1;

		public static LaserEnums laserAngle = LaserEnums.zero;

		public List<MasterValue> ListMasterValues = new List<MasterValue>();

		public static bool isPLCDataSending;

		public static bool doNotUpdateRender = false;

		public static bool loopRestart = false;

		public static bool connectionLoopEnded = false;

		private static List<IntPtr> m_handles = new List<IntPtr>();

		private bool verification_old_val = true;

		private bool? lastVerificationWritten;

		private int verificationWriteCounter;

		private string lastVerificationWriteError;

		public static ManualResetEvent isProfinetReadyToSend = new ManualResetEvent(initialState: false);

		private bool profinetAsyncLamp;

		private Process runProcess;

		public static bool isDashBoardVisible = true;

		public static bool isNewReferenceVisible;

		private Thread thGoHome;

		private bool passG;

		private bool passS;

		private System.Windows.Forms.Timer tmrResetKeyCombinationPasses;

		public static bool isIOFormVisible;

		public static bool isProfinetOnline;

		private bool out_1;

		private bool out_2;

		private bool out_3;

		private bool out_4;

		private LaserAngleForm laserAngleForm;

		private bool isBlinkOn;

		public Form1()
		{
			InitializeComponent();
			form1 = this;
			// Sol üst: eski logo resmi ve "0" (USER nesne sayısı) yerine marka + sistem göstergeleri
			// Görev çubuğu / Alt+Tab simgesi: exe'ye gömülü Akım Vision simgesi
			try
			{
				Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
			}
			catch (Exception)
			{
			}
			pBoxLogo.Visible = false;
			lblObjectCount.Visible = false;
			brandHeader = new BrandHeader();
			brandHeader.Bounds = pBoxLogo.Bounds;
			Controls.Add(brandHeader);
			brandHeader.BringToFront();
			// Pencerenin başlık çubuğu yok: sol üst panelden ve boş zeminden tutup sürüklenebilsin
			brandHeader.MouseDown += DragWindow_MouseDown;
			MouseDown += DragWindow_MouseDown;
			pnlInfo.MouseDown += DragWindow_MouseDown;
			panel1.MouseDown += DragWindow_MouseDown;
		}

		[DllImport("user32.dll")]
		private static extern bool ReleaseCapture();

		[DllImport("user32.dll")]
		private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

		private void DragWindow_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button != MouseButtons.Left || WindowState == FormWindowState.Maximized)
			{
				return;
			}
			// Windows'a "başlık çubuğundan tutuldu" mesajı: sürükleme Windows'un kendi mekanizmasıyla
			ReleaseCapture();
			SendMessage(Handle, 0xA1 /* WM_NCLBUTTONDOWN */, (IntPtr)2 /* HTCAPTION */, IntPtr.Zero);
		}

		private BrandHeader brandHeader;

		private void HideOldCpuRamIndicators()
		{
			foreach (Control control in new Control[8] { label12, pBarUsageCpu, lblCpuUsage, label11, label9, pBarFreeRam, lblFreeRam, label10 })
			{
				control.Visible = false;
			}
			// Run Info listesi boşalan yere kadar uzar
			lblRunInfo.Width = pnlInfo.ClientSize.Width - lblRunInfo.Left - 12;
		}

		/// <summary>
		/// Sağ üst durum paneli: eski etiket + ışık kutucukları gizlenir, panel üstüne çizilir.
		/// Satır: renkli nokta, ad, sağda durum yazısı. Işık panelleri (BackColor) durum kaynağı olarak kalır.
		/// "Profinet Async" -> "Haberleşme" (ileride Profinet dışı haberleşme de olacak); "Home Yap" kaldırıldı.
		/// </summary>
		private void StyleStatusPanel()
		{
			statusRows = new[]
			{
				new StatusRow { Name = "Haberleşme", Led = pnlProfinetAsync, Kind = 0,
					Tip = "Haberleşme: cihazla (PLC) veri alışverişi. Son 2 sn içinde veri geldiyse Bağlı." },
				new StatusRow { Name = "Ölçüme Başla", Led = pnlProfinetStartMeas, Kind = 1,
					Tip = "Ölçüme Başla: cihazdan ölçüm başlat sinyali geldiğinde Aktif." },
				new StatusRow { Name = "Cihaz Hazır", Led = pnlProfinetDeviceReady, Kind = 1,
					Tip = "Cihaz Hazır: cihaz (PLC) hazır sinyali verdiğinde Aktif." },
				new StatusRow { Name = "DL Server", Led = pnlDlServerReady, Kind = 2,
					Tip = "DL Server: derin öğrenme (anomali) sunucusu. Çift tıklayınca deneme sonucu gösterir." },
			};
			foreach (Control c in new Control[] { label2, label3, label4, label5, label6,
				pnlProfinetAsync, pnlProfinetStartMeas, pnlProfinetMakeHome, pnlProfinetDeviceReady, pnlDlServerReady })
			{
				IntPtr h = c.Handle; // gizli olsa da Invoke çalışsın
				c.Visible = false;
			}
			foreach (StatusRow r in statusRows)
			{
				StatusRow row = r;
				row.Led.BackColorChanged += (s, e) =>
				{
					if (row.Kind == 0 && IsLit(row.Led.BackColor)) row.LastLit = System.DateTime.Now;
					panel1.Invalidate();
				};
			}
			typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
				.SetValue(panel1, true, null);
			panel1.Paint += panel1_PaintStatus;

			ToolTip tip = new ToolTip(components);
			int lastRow = -2;
			panel1.MouseMove += (s, e) =>
			{
				int i = StatusRowAt(e.Location);
				if (i == lastRow) return;
				lastRow = i;
				tip.SetToolTip(panel1, i >= 0 ? statusRows[i].Tip : null);
			};
			panel1.DoubleClick += (s, e) =>
			{
				if (StatusRowAt(panel1.PointToClient(Cursor.Position)) == 3) pnlDlServerReady_DoubleClick(s, e);
			};
			// "Bağlı" süresi dolunca yazı güncellensin
			System.Windows.Forms.Timer t = new System.Windows.Forms.Timer(components) { Interval = 500 };
			t.Tick += (s, e) => panel1.Invalidate();
			t.Start();
		}

		/// <summary>Üst bölüm ve alt bilgi çubuğu: yuvarlak köşeler (Rounded.cs ölçüleri).</summary>
		private void ApplyRoundedCorners()
		{
			Func<Control, Color?> card = Rounded.Fixed(Theme.Raised);
			Rounded.Apply(pnlMenu, Rounded.Card, card);
			Rounded.Apply(panel1, Rounded.Card, card);
			Rounded.Apply(pnlInfo, Rounded.Card, card);
			Rounded.Apply(lblRunInfo, Rounded.Small);
			pnlMain.BorderStyle = BorderStyle.None;
			foreach (Control c in pnlMenu.Controls)
			{
				Button b = c as Button;
				if (b == null) continue;
				b.FlatAppearance.BorderSize = 0;
				// Seçili menü düğmesi FlatStyle.Flat, diğerleri Popup (mevcut kod böyle işaretliyor)
				Rounded.Apply(b, Rounded.Card, x => ((Button)x).FlatStyle == FlatStyle.Flat ? Theme.Accent : Theme.Raised,
					Rounded.Corners.All, 2f);
			}
			foreach (Button b in new[] { btnExitApplication, btnInterruptCycle, btnRun })
			{
				b.FlatAppearance.BorderSize = 0;
				Rounded.Apply(b, Rounded.Button);
			}
		}

		private class StatusRow
		{
			public string Name, Tip;
			public Control Led;
			public int Kind; // 0 = haberleşme (nabız), 1 = sinyal, 2 = sunucu
			public System.DateTime LastLit = System.DateTime.MinValue;
		}

		private StatusRow[] statusRows;
		private const int StatusTop = 30, StatusRowH = 25, StatusGap = 2;

		private int StatusRowAt(Point p)
		{
			if (p.Y < StatusTop) return -1;
			int i = (p.Y - StatusTop) / (StatusRowH + StatusGap);
			return i < statusRows.Length ? i : -1;
		}

		private static bool IsLit(Color c)
		{
			return (c.G > 150 && c.G > c.R) || (c.R > 200 && c.G < 120);
		}

		private void panel1_PaintStatus(object sender, PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
			g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
			int w = panel1.ClientSize.Width;
			Color bg = panel1.BackColor;
			Color rowBg = Color.FromArgb(Math.Min(255, bg.R + 9), Math.Min(255, bg.G + 10), Math.Min(255, bg.B + 12));
			Color text = Color.FromArgb(222, 226, 232);
			Color muted = Theme.MutedText;
			Color green = Color.FromArgb(70, 205, 125);
			Color red = Color.FromArgb(235, 90, 90);

			using (Font head = new Font("Segoe UI", 8.25f, FontStyle.Bold))
			using (Font name = new Font("Segoe UI", 10.5f))
			using (Font state = new Font("Segoe UI", 9f, FontStyle.Bold))
			{
				TextRenderer.DrawText(g, "DURUM", head, new Point(12, 9), muted);
				using (Pen line = new Pen(rowBg))
					g.DrawLine(line, 60, 17, w - 12, 17);

				for (int i = 0; i < statusRows.Length; i++)
				{
					StatusRow r = statusRows[i];
					Color c = r.Led.BackColor;
					bool lit = IsLit(c);
					string word; Color col;
					if (r.Kind == 0)
					{
						bool ok = lit || (System.DateTime.Now - r.LastLit).TotalSeconds < 2;
						word = ok ? "Bağlı" : "Yok"; col = ok ? green : muted;
					}
					else if (r.Kind == 2)
					{
						bool ok = c.G > 150 && c.G > c.R;
						word = ok ? "Hazır" : "Kapalı"; col = ok ? green : red;
					}
					else
					{
						word = lit ? "Aktif" : "Bekliyor"; col = lit ? green : muted;
					}

					Rectangle rr = new Rectangle(8, StatusTop + i * (StatusRowH + StatusGap), w - 16, StatusRowH);
					using (var path = RoundRect(rr, 6))
					using (var b = new SolidBrush(rowBg))
						g.FillPath(b, path);

					int cx = rr.X + 14, cy = rr.Y + rr.Height / 2;
					bool on = col != muted;
					if (on)
						using (var glow = new SolidBrush(Color.FromArgb(55, col)))
							g.FillEllipse(glow, cx - 8, cy - 8, 16, 16);
					using (var dot = new SolidBrush(on ? col : Color.FromArgb(80, 88, 100)))
						g.FillEllipse(dot, cx - 4.5f, cy - 4.5f, 9, 9);

					TextRenderer.DrawText(g, r.Name, name, new Rectangle(rr.X + 28, rr.Y, rr.Width - 100, rr.Height), text,
						TextFormatFlags.VerticalCenter | TextFormatFlags.Left | TextFormatFlags.NoPadding);
					TextRenderer.DrawText(g, word, state, new Rectangle(rr.Right - 80, rr.Y, 72, rr.Height), col,
						TextFormatFlags.VerticalCenter | TextFormatFlags.Right | TextFormatFlags.NoPadding);
				}
			}
		}

		private static System.Drawing.Drawing2D.GraphicsPath RoundRect(Rectangle r, int radius)
		{
			int d = radius * 2;
			var p = new System.Drawing.Drawing2D.GraphicsPath();
			p.AddArc(r.X, r.Y, d, d, 180, 90);
			p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
			p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
			p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
			p.CloseFigure();
			return p;
		}

		private void Form1_Load(object sender, EventArgs e)
		{
			FormInitialize.Report(68, "Kameralar bağlanıyor…");
			// Run Info hazır olduktan sonra, kontrol ekranı kamera listesini doldurmadan önce
			FormInitialize.InitTisCameras();
			FormInitialize.Report(70, "Kontrol ekranı ve kameralar hazırlanıyor…");
			dashBoardForm = new DahsBoardForm();
			dashBoardForm.TopLevel = false;
			pnlMain.Controls.Add(dashBoardForm);
			dashBoardForm.Location = new Point(0, 0);
			dashBoardForm.Show();
			btnDashBoard.FlatStyle = FlatStyle.Flat;
			// Eski alt çubuk CPU/RAM göstergeleri kaldırıldı (sol üstteki BrandHeader gösteriyor);
			// onları güncelleyen updateFreeRam döngüsü artık başlatılmıyor.
			HideOldCpuRamIndicators();
			StyleStatusPanel();
			ApplyRoundedCorners();
			FormInitialize.Report(88, "İletişim başlatılıyor (PLC arka planda bağlanır)…");
			Communication.CreateAsSingleton();
			Task.Run(() =>
			{
				CheckProfinetAsync();
			});
			btnNew.DoubleClick += BtnNew_DoubleClick;
			FormInitialize.Report(95, "Son ayarlar yükleniyor…");
			SetUserRights(Program.userRightsArg);
			KeyPreview = true;
			SetHotkeyTimer();
			LoadLastSavedCounts();
			LoadXMLFile();
			StartBlinking();
			UpdateVerificationButtonEnabled();
			SetVerificationIndicator(StartMeasurement.verificationMode);
		}

		private void LoadXMLFile()
		{
			if (File.Exists("verification.xml"))
			{
				string xmlFilePath = "verification.xml";
				ListMasterValues = ReadXmlToList(xmlFilePath);
			}
		}

		private List<MasterValue> ReadXmlToList(string xmlFilePath)
		{
			List<MasterValue> list = new List<MasterValue>();
			XmlDocument xmlDocument = new XmlDocument();
			xmlDocument.Load(xmlFilePath);
			foreach (XmlNode childNode in xmlDocument.DocumentElement.ChildNodes)
			{
				if (double.TryParse(childNode.InnerText, out var result))
				{
					list.Add(new MasterValue
					{
						Name = childNode.Name,
						Value = result
					});
				}
			}
			return list;
		}

		private void LoadLastSavedCounts()
		{
			if (StartMeasurement.startMeasurement != null)
			{
				StartMeasurement.startMeasurement.UpdateCounters();
			}
		}

		public void ReInitDashboard()
		{
			doNotUpdateRender = true;
			dashBoardForm.Close();
			dashBoardForm = null;
			dashBoardForm = new DahsBoardForm();
			dashBoardForm.TopLevel = false;
			pnlMain.Controls.Add(dashBoardForm);
			dashBoardForm.Location = new Point(0, 0);
			dashBoardForm.Show();
			btnDashBoard.FlatStyle = FlatStyle.Flat;
			doNotUpdateRender = false;
		}

		private void tmrCheckStartTriger_Tick(object sender, EventArgs e)
		{
		}

		[DllImport("User32")]
		private static extern int GetGuiResources(IntPtr hProcess, int uiFlags);

		public static IntPtr[] GetGuiResources()
		{
			using (Process process = Process.GetCurrentProcess())
			{
				int guiResources = GetGuiResources(process.Handle, 0);
				m_handles.Add((IntPtr)guiResources);
				int guiResources2 = GetGuiResources(process.Handle, 1);
				m_handles.Add((IntPtr)guiResources2);
			}
			return new IntPtr[2]
			{
				m_handles[m_handles.Count - 2],
				m_handles[m_handles.Count - 1]
			};
		}

		public new static void Close()
		{
			int num = m_handles.Count - 1;
			while (-1 < num)
			{
				_ = m_handles[num];
				num--;
			}
		}

		public static int GetGuiResourcesUserCount()
		{
			return GetGuiResources(Process.GetCurrentProcess().Handle, 1);
		}

		public void UpdateObjectCount()
		{
			int val = GetGuiResourcesUserCount();
			if (lblObjectCount.InvokeRequired)
			{
				lblObjectCount.Invoke((MethodInvoker)(() =>
				{
					lblObjectCount.Text = val.ToString();
				}));
			}
			else
			{
				lblObjectCount.Text = val.ToString();
			}
		}

		private void ResetAllIOs()
		{
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.laser);
			ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
			ProfinetObject profinetObject3 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.receipt_index);
			isPLCDataSending = true;
			Communication.isProfinetReadyToSend();
			if (profinetObject != null)
			{
				Communication.plc.Write(profinetObject.address, false);
			}
			if (profinetObject2 != null)
			{
				Communication.plc.Write(profinetObject2.address, false);
			}
			if (profinetObject3 != null)
			{
				Communication.plc.Write(profinetObject3.address, 0);
			}
			isPLCDataSending = false;
		}

		private void CheckProfinetAsync()
		{
			if (!Config.conf.profinetEnabled)
			{
				return;
			}
			if (Communication.plc == null)
			{
				Communication.com.InitProfiNet();
				if (Communication.plc == null)
				{
					UpdateErrorInfo.ShowOnRunInfo("Profinet Bağlantısı Kurulamıyor \n \n Lütfen Profinet Bağlantısını Yapılandırın !", clearBeforeText: true, isFault: true);
					return;
				}
				if (!Communication.plc.IsConnected)
				{
					UpdateErrorInfo.ShowOnRunInfo("Profinet Bağlantısı Kurulamıyor \n \n Lütfen Profinet Bağlantısını Yapılandırın !", clearBeforeText: true, isFault: true);
					return;
				}
			}
			ResetAllIOs();
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.device_ready);
			ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.parca_hazir);
			ProfinetObject profinetObject3 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.interrupt);
			ProfinetObject profinetObject4 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.dogrulama);
			ProfinetObject profinetObject5 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.master_alarm);
			List<ProfinetObject> list = ProfinetObjectDatabase.db.listProfinetObjects.FindAll((ProfinetObject x) => x.mission == profinetMissions.alarm);
			ProfinetObject profinetObject6 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.teach_mode);
			ProfinetObject send_receipt_index = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.receipt_index);
			ProfinetObject machine_time = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.machine_cycle);
			while (Config.conf.profinetEnabled)
			{
				try
				{
					if (Communication.plc != null && !Communication.plc.IsConnected && Communication.com != null)
					{
						Communication.com.InitProfiNet();
						Thread.Sleep(100);
					}
					if (!isPLCDataSending)
					{
						isProfinetReadyToSend.Reset();
						if (ProfinetObjectDatabase.db != null && ProfinetObjectDatabase.db.listProfinetObjects != null)
						{
							foreach (ProfinetObject listProfinetObject in ProfinetObjectDatabase.db.listProfinetObjects)
							{
								if (listProfinetObject.isContiniouslyRead)
								{
									ReadProfinetDB(listProfinetObject);
								}
							}
							if (profinetObject != null)
							{
								Communication.plc.Write(profinetObject.address, true);
								Task.Run(() =>
								{
									IndicatePanel(pnlProfinetDeviceReady, on_off: true);
								});
							}
							if (profinetObject2 != null && profinetObject2.value != null)
							{
								if ((bool)profinetObject2.value && !StartMeasurement.isProcessStarted)
								{
									Task.Run(() =>
									{
										IndicatePanel(pnlProfinetStartMeas, on_off: true);
									});
									StartMeasurement.interruptReset = false;
									DahsBoardForm.dashBoardForm.cbSelectReference.Invoke((MethodInvoker)(() =>
									{
										if (DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem != null)
										{
											new Thread(() =>
											{
												StartMeasurement.startMeasurement.RunAll();
											}).Start();
										}
									}));
								}
								else
								{
									Task.Run(() =>
									{
										IndicatePanel(pnlProfinetStartMeas, on_off: false);
									});
								}
							}
							if (profinetObject3 != null && profinetObject3.value != null && (bool)profinetObject3.value && StartMeasurement.isProcessStarted)
							{
								StartMeasurement.interruptReset = true;
								Thread.Sleep(100);
								Communication.plc.Write(profinetObject3.address, false);
							}
							if (send_receipt_index != null)
							{
								DahsBoardForm.dashBoardForm.cbSelectReference.Invoke((MethodInvoker)(() =>
								{
									if (DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem != null && DahsBoardForm.reff != null)
									{
										Communication.plc.Write(send_receipt_index.address, ushort.Parse(DahsBoardForm.reff.indexNumber));
									}
								}));
							}
							if (machine_time != null && machine_time.value != null)
							{
								DahsBoardForm.dashBoardForm.lblMachineProcessTime.Invoke((MethodInvoker)(() =>
								{
									DahsBoardForm.dashBoardForm.lblMachineProcessTime.Text = (double.Parse((string)machine_time.value) / 1000.0).ToString();
								}));
							}
							if (profinetObject6 != null && profinetObject6.value != null)
							{
								if ((bool)profinetObject6.value)
								{
									if (DahsBoardForm.dashBoardForm != null)
									{
										DahsBoardForm.dashBoardForm.Invoke((MethodInvoker)(() =>
										{
											DahsBoardForm.dashBoardForm.gBoxRefDetails.Enabled = true;
										}));
									}
								}
								else if (DahsBoardForm.dashBoardForm != null)
								{
									DahsBoardForm.dashBoardForm.Invoke((MethodInvoker)(() =>
									{
										DahsBoardForm.dashBoardForm.gBoxRefDetails.Enabled = false;
									}));
								}
							}
							if (profinetObject4 != null && !string.IsNullOrEmpty(profinetObject4.address))
						{
							// SiLite -> PLC: TRUE while verification is active (button red), FALSE otherwise.
							// Written on every change and refreshed about every 5 s (25 cycles) in case the PLC restarted.
							bool verifWanted = StartMeasurement.verificationMode;
							verificationWriteCounter++;
							if (!lastVerificationWritten.HasValue || lastVerificationWritten.Value != verifWanted || verificationWriteCounter >= 25)
							{
								verificationWriteCounter = 0;
								try
								{
									Communication.plc.Write(profinetObject4.address, verifWanted);
									lastVerificationWritten = verifWanted;
									lastVerificationWriteError = null;
								}
								catch (Exception exVerif)
								{
									lastVerificationWritten = null;
									string msg = "Doğrulama sinyali PLC'ye yazılamadı (" + profinetObject4.address + "): " + exVerif.Message;
									if (msg != lastVerificationWriteError)
									{
										lastVerificationWriteError = msg;
										UpdateErrorInfo.ShowOnRunInfo(msg, clearBeforeText: true, isFault: true);
									}
								}
							}
						}
						bool verifOn = StartMeasurement.verificationMode;
						Task.Run(() =>
						{
							IndicateButton(btnHome, verifOn);
						});
							if (profinetObject5 != null && profinetObject5.value != null && (bool)profinetObject5.value)
							{
								if (list != null && list.Count > 0)
								{
									foreach (ProfinetObject item in list)
									{
										if ((bool)item.value)
										{
											UpdateErrorInfo.ShowOnRunInfo(item.alarmMessage, clearBeforeText: true, isFault: true);
											Thread.Sleep(Config.conf.profinetReadCycleTime);
										}
									}
								}
								else
								{
									UpdateErrorInfo.ShowOnRunInfo("UYARI : Henüz Hiç Alarm Tanımlanmamış !!!", clearBeforeText: true, isFault: true);
								}
							}
						}
					}
					isProfinetReadyToSend.Set();
					Task.Run(() =>
					{
						IndicateProfinetAsyncContRead(ref profinetAsyncLamp);
					});
					Thread.Sleep(Config.conf.profinetReadCycleTime);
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
			}
		}

		private void IndicateProfinetAsyncContRead(ref bool FlashOrNot)
		{
			if (!FlashOrNot)
			{
				FlashOrNot = true;
				pnlProfinetAsync.Invoke((MethodInvoker)(() =>
				{
					pnlProfinetAsync.BackColor = Color.LightGreen;
				}));
			}
			else
			{
				FlashOrNot = false;
				pnlProfinetAsync.Invoke((MethodInvoker)(() =>
				{
					pnlProfinetAsync.BackColor = Color.FromArgb(36, 36, 49);
				}));
			}
		}

		private void IndicatePanel(Panel pnl, bool on_off)
		{
			if (on_off)
			{
				pnl.Invoke((MethodInvoker)(() =>
				{
					pnl.BackColor = Color.LightGreen;
				}));
			}
			else
			{
				pnl.Invoke((MethodInvoker)(() =>
				{
					pnl.BackColor = Color.FromArgb(36, 36, 49);
				}));
			}
		}

		public void SetVerificationIndicator(bool on_off)
		{
			if (btnHome.IsHandleCreated)
			{
				IndicateButton(btnHome, on_off);
			}
			else
			{
				btnHome.UseVisualStyleBackColor = false;
				btnHome.BackColor = (on_off ? Color.Red : Color.FromArgb(36, 36, 49));
			}
		}

		public void UpdateVerificationButtonEnabled()
		{
			bool enabled = DahsBoardForm.dashBoardForm != null && DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem != null;
			if (btnHome.InvokeRequired)
			{
				btnHome.Invoke((MethodInvoker)(() => { btnHome.Enabled = enabled; }));
			}
			else
			{
				btnHome.Enabled = enabled;
			}
		}

		private void IndicateButton(Button btn, bool on_off)
		{
			if (on_off)
			{
				btn.Invoke((MethodInvoker)(() =>
				{
					btn.UseVisualStyleBackColor = false;
					btn.BackColor = Color.Red;
				}));
			}
			else
			{
				btn.Invoke((MethodInvoker)(() =>
				{
					btn.BackColor = Color.FromArgb(36, 36, 49);
				}));
			}
		}

		private void ReadProfinetDB(ProfinetObject profinetObject)
		{
			try
			{
				if (Communication.plc != null)
				{
					if (Communication.plc.IsConnected)
					{
						try
						{
							switch (profinetObject.dataType)
							{
							case profinetDataTypes.string_:
							{
								char[] array = S7.Net.Types.String.FromByteArray(Communication.plc.ReadBytes(DataType.DataBlock, int.Parse(profinetObject.address), 0, 100)).ToCharArray();
								array[0] = ' ';
								profinetObject.value = new string(array);
								break;
							}
							case profinetDataTypes.float_:
								profinetObject.value = ((float)Communication.plc.Read(profinetObject.address)).ToString();
								break;
							case profinetDataTypes.integer_:
								profinetObject.value = ((ushort)Communication.plc.Read(profinetObject.address)).ConvertToShort().ToString();
								break;
							case profinetDataTypes.bool_:
								profinetObject.value = (bool)Communication.plc.Read(profinetObject.address);
								break;
							case profinetDataTypes.short_:
								profinetObject.value = ((ushort)Communication.plc.Read(profinetObject.address)).ConvertToShort().ToString();
								break;
							case profinetDataTypes.real:
								profinetObject.value = ((ushort)Communication.plc.Read(profinetObject.address)).ToString();
								break;
							case profinetDataTypes.word_:
								profinetObject.value = ((double)Communication.plc.Read(profinetObject.address)).ToString();
								break;
							case profinetDataTypes.dword_:
								profinetObject.value = ((uint)Communication.plc.Read(profinetObject.address)).ToString();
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
				MessageBox.Show(ex2.Message);
			}
		}

		public void UpdateStationCounters(string id)
		{
			if (!string.IsNullOrEmpty(id) && !id.StartsWith("1") && !id.StartsWith("2"))
			{
				id.StartsWith("3");
			}
		}

		private void SetHotkeyTimer()
		{
			tmrResetKeyCombinationPasses = new System.Windows.Forms.Timer();
			tmrResetKeyCombinationPasses.Interval = 1000;
			tmrResetKeyCombinationPasses.Tick += TmrResetKeyCombinationPasses_Tick;
		}

		private void TmrResetKeyCombinationPasses_Tick(object sender, EventArgs e)
		{
			passG = false;
			passS = false;
		}

		private void BtnNew_DoubleClick(object sender, EventArgs e)
		{
		}

		private void OpenExternalExe(string path)
		{
			try
			{
				runProcess = new Process();
				runProcess.StartInfo.FileName = path;
				runProcess.Start();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void updateFreeRam_DoWork(object sender, DoWorkEventArgs e)
		{
			cpuCounter = new PerformanceCounter();
			cpuCounter.CategoryName = "Processor";
			cpuCounter.CounterName = "% Processor Time";
			cpuCounter.InstanceName = "_Total";
			while (true)
			{
				try
				{
					if (pBarFreeRam.InvokeRequired)
					{
						pBarFreeRam.Invoke(dlgFreeRam);
					}
					if (pBarUsageCpu.InvokeRequired)
					{
						pBarUsageCpu.Invoke(dlgUsageCPU);
					}
					Thread.Sleep(500);
				}
				catch (Exception)
				{
				}
			}
		}

		public void UpdateRamSize()
		{
			pBarFreeRam.Value = int.Parse((pBarFreeRam.Maximum - PerformanceInfo.GetPhysicalAvailableMemoryInMiB()).ToString());
			lblFreeRam.Text = pBarFreeRam.Value.ToString();
		}

		public void UpdateCpuUsage()
		{
			pBarUsageCpu.Value = (int)cpuCounter.NextValue();
			lblCpuUsage.Text = pBarUsageCpu.Value.ToString();
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.pythonServer != null)
			{
				StartMeasurement.pythonServer.StopPythonServer();
			}
			Application.Exit();
		}

		private void btnPreferences_Click(object sender, EventArgs e)
		{
			if (pnlMain.Controls.Count > 0)
			{
				foreach (Control control in pnlMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in pnlMenu.Controls)
			{
				control2.FlatStyle = FlatStyle.Popup;
			}
			if (preferencesForm == null)
			{
				preferencesForm = new PreferencesForm();
				preferencesForm.TopLevel = false;
				pnlMain.Controls.Add(preferencesForm);
				preferencesForm.Location = new Point(0, 0);
				preferencesForm.Show();
			}
			else
			{
				preferencesForm.Visible = true;
			}
			btnPreferences.FlatStyle = FlatStyle.Flat;
		}

		private void btnDashBoard_Click(object sender, EventArgs e)
		{
			if (pnlMain.Controls.Count > 0)
			{
				foreach (Control control in pnlMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in pnlMenu.Controls)
			{
				control2.FlatStyle = FlatStyle.Popup;
			}
			if (dashBoardForm == null)
			{
				dashBoardForm = new DahsBoardForm();
				dashBoardForm.TopLevel = false;
				pnlMain.Controls.Add(dashBoardForm);
				dashBoardForm.Location = new Point(0, 0);
				dashBoardForm.Show();
			}
			else
			{
				dashBoardForm.Visible = true;
			}
			btnDashBoard.FlatStyle = FlatStyle.Flat;
			StartMeasurement.isNewReferenceAdding = false;
			isNewReferenceVisible = false;
			isDashBoardVisible = true;
			isIOFormVisible = false;
		}

		private void btnNew_Click(object sender, EventArgs e)
		{
			if (pnlMain.Controls.Count > 0)
			{
				foreach (Control control in pnlMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in pnlMenu.Controls)
			{
				control2.FlatStyle = FlatStyle.Popup;
			}
			if (newReferenceForm == null)
			{
				newReferenceForm = new NewReferenceForm();
				newReferenceForm.TopLevel = false;
				pnlMain.Controls.Add(newReferenceForm);
				newReferenceForm.Location = new Point(0, 0);
				newReferenceForm.Show();
			}
			else
			{
				newReferenceForm.Visible = true;
			}
			btnNew.FlatStyle = FlatStyle.Flat;
			StartMeasurement.isNewReferenceAdding = true;
			isNewReferenceVisible = true;
			isDashBoardVisible = false;
			isIOFormVisible = false;
			if (StartMeasurement.SelectedPiCam != null)
			{
				DahsBoardForm.scale = (float)dashBoardForm.pBoxCameraImage.Width / (float)StartMeasurement.SelectedPiCam.width;
				if (newReferenceForm != null)
				{
					NewReferenceForm.imageScale = (float)newReferenceForm.pBoxProfile.Width / (float)StartMeasurement.SelectedPiCam.width;
				}
			}
			else if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.camInfo != null && newReferenceForm != null)
			{
				// USB kamera: Yeni Referans görüntü ölçeği
				float s = (float)newReferenceForm.pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedCamera.camInfo.width);
				NewReferenceForm.imageScale = s;
				newReferenceForm.scale = s;
			}
		}

		public void goHome()
		{
			try
			{
				if (Communication.socket_sender != null && Communication.socket_sender.Connected)
				{
					Communication.SendCommand("go_home");
					StartMeasurement.cScaleValue = 0.0;
					StartMeasurement.cScaleValue_old = true;
				}
				btnCalibrate.Invoke((MethodInvoker)(() =>
				{
					btnCalibrate.Enabled = true;
				}));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				btnCalibrate.Enabled = true;
			}
		}

		private void btnGoHome_Click(object sender, EventArgs e)
		{
			if (dashBoardForm != null)
			{
				dashBoardForm.tmrPBRefresher.Enabled = false;
			}
			CalibrationForm calibrationForm = new CalibrationForm();
			calibrationForm.TopLevel = true;
			calibrationForm.Show();
			Hide();
		}

		public void SetUserRights(int value)
		{
			switch (value)
			{
			case 0:
				if (form1.pnlMain.Controls.Count > 0)
				{
					foreach (Control cntrl in form1.pnlMain.Controls)
					{
						cntrl.Invoke((MethodInvoker)(() =>
						{
							cntrl.Visible = false;
						}));
					}
				}
				foreach (Button control in form1.pnlMenu.Controls)
				{
					control.FlatStyle = FlatStyle.Popup;
				}
				if (form1.dashBoardForm == null)
				{
					form1.dashBoardForm = new DahsBoardForm();
					form1.dashBoardForm.TopLevel = false;
					form1.pnlMain.Invoke((MethodInvoker)(() =>
					{
						form1.pnlMain.Controls.Add(dashBoardForm);
					}));
					form1.dashBoardForm.Location = new Point(0, 0);
					form1.dashBoardForm.Invoke((MethodInvoker)(() =>
					{
						form1.dashBoardForm.Show();
					}));
				}
				else
				{
					dashBoardForm.Invoke((MethodInvoker)(() =>
					{
						dashBoardForm.Visible = true;
					}));
				}
				form1.btnDashBoard.FlatStyle = FlatStyle.Flat;
				StartMeasurement.isNewReferenceAdding = false;
				isNewReferenceVisible = false;
				isDashBoardVisible = true;
				btnCalibrate.Enabled = false;
				btnPreferences.Enabled = false;
				btnNew.Enabled = false;
				UpdateVerificationButtonEnabled();
				if (DahsBoardForm.dashBoardForm != null && DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem != null)
				{
					DahsBoardForm.dashBoardForm.btnDelReference.Enabled = false;
					DahsBoardForm.dashBoardForm.btnEditReference.Enabled = false; DahsBoardForm.dashBoardForm.btnSaveAsReference.Enabled = false;
				}
				break;
			case 1:
				btnCalibrate.Enabled = true;
				btnPreferences.Enabled = true;
				btnNew.Enabled = true;
				UpdateVerificationButtonEnabled();
				if (DahsBoardForm.dashBoardForm != null && DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem != null)
				{
					DahsBoardForm.dashBoardForm.btnDelReference.Enabled = true;
					DahsBoardForm.dashBoardForm.btnEditReference.Enabled = true; DahsBoardForm.dashBoardForm.btnSaveAsReference.Enabled = true;
				}
				break;
			case 2:
				btnCalibrate.Enabled = true;
				btnPreferences.Enabled = true;
				btnNew.Enabled = true;
				UpdateVerificationButtonEnabled();
				if (DahsBoardForm.dashBoardForm != null && DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem != null)
				{
					DahsBoardForm.dashBoardForm.btnDelReference.Enabled = true;
					DahsBoardForm.dashBoardForm.btnEditReference.Enabled = true; DahsBoardForm.dashBoardForm.btnSaveAsReference.Enabled = true;
				}
				break;
			}
		}

		private void btnRun_Click(object sender, EventArgs e)
		{
			StartMeasurement.interruptReset = false;
			if (DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem != null)
			{
				new Thread(() =>
				{
					StartMeasurement.startMeasurement.RunAll();
				}).Start();
			}
		}

		private void btnStop_Click(object sender, EventArgs e)
		{
		}

		private void lblRunInfo_DoubleClick(object sender, EventArgs e)
		{
			lblRunInfo.Text = "";
			lblRunInfo.BackColor = Color.FromArgb(36, 36, 36);
		}

		private void Form1_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control)
			{
				GraphicModel.isCntrlPressed = true;
			}
			if ((!e.Control || !e.Alt || e.KeyCode != Keys.G) && !passG)
			{
				return;
			}
			passG = true;
			tmrResetKeyCombinationPasses.Enabled = true;
			if ((e.Control && e.Alt && e.KeyCode == Keys.S) || passS)
			{
				passS = true;
				if (e.Control && e.Alt && e.KeyCode == Keys.V)
				{
					tmrResetKeyCombinationPasses.Enabled = false;
					Program.userRightsArg = 1;
					SetUserRights(Program.userRightsArg);
					MessageBox.Show("HOŞGELDİN ÜSTAD !", "YÖNETİCİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					btnLogOut.Visible = true;
				}
			}
		}

		private void btnMeasureByTurn_Click(object sender, EventArgs e)
		{
			StartMeasurement.interruptReset = true;
			if (StartMeasurement.startMeasurement.waitConnectionForm != null)
			{
				StartMeasurement.startMeasurement.waitConnectionForm.Hide();
			}
		}

		private void tmrStopButton_Tick(object sender, EventArgs e)
		{
			ZeroAllCounters();
		}

		private void btnInterruptCycle_MouseDown(object sender, MouseEventArgs e)
		{
			tmrStopButton.Enabled = true;
		}

		private void btnInterruptCycle_MouseUp(object sender, MouseEventArgs e)
		{
			tmrStopButton.Enabled = false;
		}

		private void ZeroAllCounters()
		{
			tmrStopButton.Enabled = false;
			if (MessageBox.Show("TÜM SAYAÇLARI SIFIRLAMAK İSTEDİĞİNİZE EMİN MİSİNİZ ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation) != DialogResult.Yes)
			{
				return;
			}
			DahsBoardForm.dashBoardForm.ResetResultBar();
			StartMeasurement.totalMeasuredReference = 0;
			StartMeasurement.totalGoReference = 0;
			StartMeasurement.totalNoGoReference = 0;
			StartMeasurement.startMeasurement.UpdateCounters();
			if (dashBoardForm.formCounters != null)
			{
				dashBoardForm.formCounters.lblLs1Total.Invoke((MethodInvoker)(() =>
				{
					dashBoardForm.formCounters.lblLs1Total.Text = "0";
				}));
			}
			if (dashBoardForm.formCounters != null)
			{
				dashBoardForm.formCounters.lblLs2Total.Invoke((MethodInvoker)(() =>
				{
					dashBoardForm.formCounters.lblLs2Total.Text = "0";
				}));
			}
			if (dashBoardForm.formCounters != null)
			{
				dashBoardForm.formCounters.lblLs3Total.Invoke((MethodInvoker)(() =>
				{
					dashBoardForm.formCounters.lblLs3Total.Text = "0";
				}));
			}
		}

		private void tmrCheckLoopRestart_Tick(object sender, EventArgs e)
		{
		}

		private void tmrCheckProfinetCon_Tick(object sender, EventArgs e)
		{
			_ = isProfinetOnline;
		}

		private void btnHome_Click(object sender, EventArgs e)
		{
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.dogrulama);
			if (DahsBoardForm.dashBoardForm == null || DahsBoardForm.dashBoardForm.cbSelectReference.SelectedItem == null)
			{
				MessageBox.Show("Önce bir program (referans) seçiniz.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (StartMeasurement.verificationMode)
			{
				if (MessageBox.Show("Doğrulama iptal edilsin mi?", "DOĞRULAMA", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
				{
					return;
				}
				StartMeasurement.verificationMode = false;
				StartMeasurement.startMeasurement.secondVerification = false;
				StartMeasurement.MasterVerification = false;
				SetVerificationIndicator(on_off: false);
				UpdateErrorInfo.ShowOnRunInfo("DOĞRULAMA İPTAL EDİLDİ.", clearBeforeText: true, isFault: false);
				return;
			}
			StartMeasurement.ActivateVerification("DOĞRULAMA AKTİF: ÖNCE HATALI (NOK) PARÇAYI ÖLÇÜN.");
		}

		public void UpdateAngleValue(double value)
		{
			StartMeasurement.laserAngleValue = value;
		}

		private void lblAngle_DoubleClick(object sender, EventArgs e)
		{
			laserAngleForm = new LaserAngleForm();
			laserAngleForm.Show();
		}

		private void lblAngle_Click(object sender, EventArgs e)
		{
		}

		private void Form1_KeyUp(object sender, KeyEventArgs e)
		{
			if (!e.Control)
			{
				GraphicModel.isCntrlPressed = false;
			}
		}

		public void StartBlinking()
		{
			blinkTimer.Enabled = true;
			blinkTimer.Start();
		}

		private void BlinkTimer_Tick(object sender, EventArgs e)
		{
			form1.pnlDlServerReady.BackColor = (isBlinkOn ? Color.Red : Color.DarkRed);
			isBlinkOn = !isBlinkOn;
		}

		public void StopBlinkingAndSetGreen()
		{
			blinkTimer.Enabled = false;
			form1.pnlDlServerReady.BackColor = Color.LimeGreen;
			blinkTimer.Stop();
		}

		private void btnJoY_Click(object sender, EventArgs e)
		{
			new SoftwareJoystick().ShowDialog();
		}

		private void btnLogOut_Click(object sender, EventArgs e)
		{
			Program.userRightsArg = 0;
			SetUserRights(Program.userRightsArg);
			btnLogOut.Visible = false;
		}

		private async void lblRunInfo_DoubleClick_1(object sender, EventArgs e)
		{
			lblRunInfo.Items.Clear();
		}

		private async void pnlDlServerReady_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				AnomalyResult anomalyResult = await new AnomalyDetector().GetAnomalyResultAsync();
				MessageBox.Show("Path: " + anomalyResult.ImagePath + "\n" + $"Score: {anomalyResult.PredScore}\n" + "Label: " + anomalyResult.PredLabel);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Hata oluştu:\n" + ex.Message);
			}
		}
	}
}
