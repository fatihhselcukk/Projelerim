using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Management;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	/// <summary>
	/// Ana pencere sol üst alanı: logo, "Akım Vision", sürüm ve canlı CPU / GPU / RAM /
	/// Windows kaynak (USER nesnesi) göstergeleri. Her şey OnPaint'te çizilir.
	/// Kaynak sayısı Windows'un program başına sınırına (10000) yaklaşırsa
	/// Run Info'ya uyarı yazılır ve Logs\kaynak_log.txt dosyasına kaydedilir.
	/// </summary>
	public class BrandHeader : Control
	{
		public const int UserObjectLimit = 10000;

		private const int WarnLevel = 7000;

		private const int CriticalLevel = 8500;

		private static readonly Color TitleColor = Color.FromArgb(232, 234, 238);
		private static Color BarBack
		{
			get
			{
				return Theme.Well;
			}
		}
		private static readonly Color BarStart = Color.FromArgb(29, 111, 184);
		private static readonly Color BarEnd = Color.FromArgb(63, 169, 245);
		private static readonly Color WarnColor = Color.FromArgb(232, 160, 40);
		private static readonly Color CriticalColor = Color.FromArgb(224, 64, 64);

		private readonly Image logo = Resources.AkimVision_Ikon;

		private readonly string version;

		private readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();

		private readonly ToolTip toolTip = new ToolTip();

		private PerformanceCounter cpuCounter;

		private int sampling;

		// -1 = okunamadı
		private volatile int cpu = -1;
		private volatile int gpu = -1;
		private volatile int ramPercent = -1;
		private volatile string ramText = "";

		private int userObjects;
		private int gdiObjects;
		private int peakUserObjects;
		private int lastWarnLevel;

		[DllImport("user32.dll")]
		private static extern int GetGuiResources(IntPtr hProcess, int uiFlags);

		public BrandHeader()
		{
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, value: true);
			Version v = Assembly.GetExecutingAssembly().GetName().Version;
			version = "v" + v.Major + "." + v.Minor + "." + v.Build;
			Cursor = Cursors.SizeAll;
			timer.Interval = 1500;
			timer.Tick += Timer_Tick;
		}

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			if (!DesignMode)
			{
				timer.Start();
				Timer_Tick(this, EventArgs.Empty);
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				timer.Stop();
				timer.Dispose();
				toolTip.Dispose();
				if (cpuCounter != null)
				{
					cpuCounter.Dispose();
				}
				logo.Dispose();
			}
			base.Dispose(disposing);
		}

		private void Timer_Tick(object sender, EventArgs e)
		{
			using (Process process = Process.GetCurrentProcess())
			{
				gdiObjects = GetGuiResources(process.Handle, 0);
				userObjects = GetGuiResources(process.Handle, 1);
			}
			peakUserObjects = Math.Max(peakUserObjects, userObjects);
			CheckResourceLevel();
			toolTip.SetToolTip(this, "Windows kaynakları (bu program)\nUSER nesnesi: " + userObjects + " / " + UserObjectLimit + "  (en yüksek: " + peakUserObjects + ")\nGDI nesnesi: " + gdiObjects + " / 10000\n\nSayı ölçümden ölçüme sürekli artıyorsa bir yerde kontrol serbest bırakılmıyordur.");
			// Ölçümler arka planda (WMI/sayaç okumaları UI'ı bekletmesin); önceki bitmediyse atla
			if (Interlocked.CompareExchange(ref sampling, 1, 0) == 0)
			{
				ThreadPool.QueueUserWorkItem(delegate
				{
					try
					{
						Sample();
					}
					finally
					{
						Interlocked.Exchange(ref sampling, 0);
					}
				});
			}
			Invalidate();
		}

		private void Sample()
		{
			try
			{
				if (cpuCounter == null)
				{
					cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
					cpuCounter.NextValue();
				}
				else
				{
					cpu = Clamp((int)Math.Round(cpuCounter.NextValue()));
				}
			}
			catch
			{
				cpu = -1;
			}
			try
			{
				long total = PerformanceInfo.GetTotalMemoryInMiB();
				long free = PerformanceInfo.GetPhysicalAvailableMemoryInMiB();
				if (total > 0)
				{
					long used = total - free;
					ramPercent = Clamp((int)(used * 100 / total));
					ramText = (used / 1024.0).ToString("0.0") + "/" + (total / 1024.0).ToString("0") + " GB";
				}
			}
			catch
			{
				ramPercent = -1;
			}
			gpu = ReadGpuUsage();
		}

		/// <summary>3D motorlarının kullanımı (Görev Yöneticisi'ndeki "GPU" ile aynı kaynak); kart başına toplam, en yüksek kart.</summary>
		private static int ReadGpuUsage()
		{
			try
			{
				using (ManagementObjectSearcher searcher = new ManagementObjectSearcher("root\\CIMV2", "SELECT Name, UtilizationPercentage FROM Win32_PerfFormattedData_GPUPerformanceCounters_GPUEngine WHERE Name LIKE '%engtype_3D%'"))
				using (ManagementObjectCollection results = searcher.Get())
				{
					System.Collections.Generic.Dictionary<string, long> perAdapter = new System.Collections.Generic.Dictionary<string, long>();
					foreach (ManagementBaseObject item in results)
					{
						using (item)
						{
							string name = Convert.ToString(item["Name"]);
							int phys = name.IndexOf("_phys_", StringComparison.Ordinal);
							int luid = name.IndexOf("luid_", StringComparison.Ordinal);
							string adapter = (luid >= 0 && phys > luid) ? name.Substring(luid, phys - luid) : "";
							long value = Convert.ToInt64(item["UtilizationPercentage"]);
							long sum;
							perAdapter.TryGetValue(adapter, out sum);
							perAdapter[adapter] = sum + value;
						}
					}
					long max = 0;
					foreach (long value2 in perAdapter.Values)
					{
						max = Math.Max(max, value2);
					}
					return Clamp((int)max);
				}
			}
			catch
			{
				return -1;
			}
		}

		private void CheckResourceLevel()
		{
			int level = (userObjects >= CriticalLevel || gdiObjects >= CriticalLevel) ? 2 : ((userObjects >= WarnLevel || gdiObjects >= WarnLevel) ? 1 : 0);
			if (level <= lastWarnLevel)
			{
				if (level == 0)
				{
					lastWarnLevel = 0;
				}
				return;
			}
			lastWarnLevel = level;
			string text = ((level == 2) ? "KRİTİK" : "UYARI") + ": Windows kaynak sayısı yüksek (USER " + userObjects + ", GDI " + gdiObjects + " / 10000). Sınıra ulaşılırsa program kapanır; vardiya arasında programı yeniden başlatın.";
			try
			{
				UpdateErrorInfo.ShowOnRunInfo(text, clearBeforeText: false, isFault: true);
			}
			catch
			{
			}
			try
			{
				string dir = Path.Combine(Path.GetDirectoryName(Application.ExecutablePath), "Logs");
				Directory.CreateDirectory(dir);
				File.AppendAllText(Path.Combine(dir, "kaynak_log.txt"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "  " + text + Environment.NewLine);
			}
			catch
			{
			}
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			using (SolidBrush back = new SolidBrush(Parent != null ? Parent.BackColor : Theme.Base))
			{
				g.FillRectangle(back, ClientRectangle);
			}
			Rectangle card = new Rectangle(0, 0, Width - 1, Height - 1);
			using (GraphicsPath path = RoundedRect(card, 10))
			using (SolidBrush fill = new SolidBrush(Theme.Surface))
			using (Pen border = new Pen(Theme.Raised))
			{
				g.FillPath(fill, path);
				g.DrawPath(border, path);
			}

			// Logo + ad + sürüm
			int logoH = 50;
			int logoW = logo.Width * logoH / logo.Height;
			g.DrawImage(logo, new Rectangle(10, 9, logoW, logoH));
			int textX = 10 + logoW + 6;
			// Başlık ve alt yazı, logonun sağındaki sütunda ortalanır
			float centerX = (textX + Width - 6) / 2f;
			using (StringFormat center = new StringFormat { Alignment = StringAlignment.Center })
			{
				using (Font titleFont = new Font("Segoe UI", 14f, FontStyle.Bold))
				using (SolidBrush titleBrush = new SolidBrush(TitleColor))
				{
					g.DrawString("Akım Vision", titleFont, titleBrush, centerX, 13f, center);
				}
				using (Font subFont = new Font("Segoe UI", 7.5f))
				using (SolidBrush subBrush = new SolidBrush(Theme.MutedText))
				{
					g.DrawString("Endüstriyel görüntü işleme", subFont, subBrush, centerX, 38f, center);
					g.DrawString("ve ölçüm sistemleri", subFont, subBrush, centerX, 50f, center);
				}
			}
			using (Font verFont = new Font("Segoe UI", 7f))
			{
				SizeF vs = g.MeasureString(version, verFont);
				// Sürüm etiketi kartın sağ üst köşesinde
				RectangleF pill = new RectangleF(Width - vs.Width - 6f - 7f, 4f, vs.Width + 6f, 13f);
				using (GraphicsPath pillPath = RoundedRect(Rectangle.Round(pill), 6))
				using (SolidBrush pillBrush = new SolidBrush(Theme.Raised))
				using (SolidBrush verBrush = new SolidBrush(Theme.MutedText))
				{
					g.FillPath(pillBrush, pillPath);
					g.DrawString(version, verFont, verBrush, pill.X + 3f, pill.Y);
				}
			}
			using (Pen sep = new Pen(Theme.Raised))
			{
				g.DrawLine(sep, 10, 68, Width - 11, 68);
			}

			// Göstergeler
			int userPercent = Clamp(Math.Max(userObjects, gdiObjects) * 100 / UserObjectLimit);
			DrawMeter(g, 74, "CPU", cpu, (cpu < 0) ? "—" : (cpu + "%"));
			DrawMeter(g, 90, "GPU", gpu, (gpu < 0) ? "—" : (gpu + "%"));
			DrawMeter(g, 106, "RAM", ramPercent, (ramPercent < 0) ? "—" : ramText);
			DrawMeter(g, 122, "KAYNAK", userPercent, userObjects.ToString(), WarnLevel * 100 / UserObjectLimit, CriticalLevel * 100 / UserObjectLimit);
		}

		private void DrawMeter(Graphics g, int y, string label, int percent, string value, int warnAt = 85, int criticalAt = 95)
		{
			using (Font font = new Font("Segoe UI", 7.5f, FontStyle.Bold))
			using (SolidBrush labelBrush = new SolidBrush(Theme.MutedText))
			using (SolidBrush valueBrush = new SolidBrush(TitleColor))
			{
				g.DrawString(label, font, labelBrush, 9f, y - 1);
				SizeF size = g.MeasureString(value, font);
				g.DrawString(value, font, valueBrush, Width - 9 - size.Width, y - 1);
			}
			Rectangle bar = new Rectangle(60, y + 4, Width - 60 - 82, 6);
			using (GraphicsPath track = RoundedRect(bar, 3))
			using (SolidBrush trackBrush = new SolidBrush(BarBack))
			{
				g.FillPath(trackBrush, track);
			}
			if (percent <= 0)
			{
				return;
			}
			int fill = Math.Max(6, bar.Width * Math.Min(100, percent) / 100);
			Rectangle chunk = new Rectangle(bar.X, bar.Y, fill, bar.Height);
			using (GraphicsPath chunkPath = RoundedRect(chunk, 3))
			{
				if (percent >= criticalAt || percent >= warnAt)
				{
					using (SolidBrush brush = new SolidBrush((percent >= criticalAt) ? CriticalColor : WarnColor))
					{
						g.FillPath(brush, chunkPath);
					}
				}
				else
				{
					using (LinearGradientBrush brush2 = new LinearGradientBrush(new Rectangle(bar.X, bar.Y, bar.Width, bar.Height), BarStart, BarEnd, LinearGradientMode.Horizontal))
					{
						g.FillPath(brush2, chunkPath);
					}
				}
			}
		}

		private static int Clamp(int value)
		{
			return Math.Max(0, Math.Min(100, value));
		}

		private static GraphicsPath RoundedRect(Rectangle r, int radius)
		{
			int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
			GraphicsPath path = new GraphicsPath();
			if (d <= 0)
			{
				path.AddRectangle(r);
				return path;
			}
			path.AddArc(r.X, r.Y, d, d, 180f, 90f);
			path.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
			path.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
			path.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
			path.CloseFigure();
			return path;
		}
	}
}
