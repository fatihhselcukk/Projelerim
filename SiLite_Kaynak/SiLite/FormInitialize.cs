using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Reflection;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	/// <summary>
	/// Açılış ekranı: logo, program adı, yükleme çubuğu ve o an yüklenen adım.
	/// Tasarım AKM Vision açılış ekranından uyarlandı. Her şey OnPaint'te çizilir;
	/// Theme bu formun renklerini değiştirmez (alt kontrol yok).
	/// </summary>
	public partial class FormInitialize : Form
	{
		public static License lic;

		public static Rectangle workingArea;

		private const int Radius = 14;

		private static readonly Color BackTop = Color.FromArgb(34, 37, 43);      // #22252b
		private static readonly Color BackBottom = Color.FromArgb(21, 23, 27);   // #15171b
		private static readonly Color BorderColor = Color.FromArgb(58, 61, 67);  // #3a3d43
		private static readonly Color TitleColor = Color.FromArgb(232, 234, 238); // #e8eaee
		private static readonly Color SubColor = Color.FromArgb(138, 144, 153);  // #8a9099
		private static readonly Color StatusColor = Color.FromArgb(154, 160, 168); // #9aa0a8
		private static readonly Color VersionColor = Color.FromArgb(92, 98, 107); // #5c626b
		private static readonly Color BarBack = Color.FromArgb(42, 45, 51);      // #2a2d33
		private static readonly Color BarStart = Color.FromArgb(29, 111, 184);   // #1d6fb8
		private static readonly Color BarEnd = Color.FromArgb(63, 169, 245);     // #3fa9f5

		private readonly Image logo = Resources.AkimVision_Ikon;

		private readonly string version;

		private int percent;

		private string status = "Başlatılıyor…";

		private Form1 mainForm;

		private static FormInitialize current;

		/// <summary>Açılış ekranı açıksa ilerlemeyi gösterir (ör. Form1_Load adımları); değilse bir şey yapmaz.</summary>
		public static void Report(int value, string text)
		{
			if (current != null && current.Visible && !current.IsDisposed)
			{
				current.Step(value, text);
			}
		}

		public FormInitialize()
		{
			current = this;
			InitializeComponent();
			SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, value: true);
			Version v = Assembly.GetExecutingAssembly().GetName().Version;
			version = "v" + v.Major + "." + v.Minor + "." + v.Build;
		}

		[System.Runtime.InteropServices.DllImport("dwmapi.dll")]
		private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attribute, ref int value, int size);

		private bool dwmCorners;

		protected override void OnHandleCreated(EventArgs e)
		{
			base.OnHandleCreated(e);
			// Windows 11: yumuşak (kenar yumuşatmalı) yuvarlak köşe + ince kenarlık DWM'den.
			// Desteklenmezse (Windows 10) eski Region yöntemi.
			try
			{
				int round = 2; // DWMWCP_ROUND
				int border = BorderColor.R | (BorderColor.G << 8) | (BorderColor.B << 16); // COLORREF
				dwmCorners = DwmSetWindowAttribute(Handle, 33 /* DWMWA_WINDOW_CORNER_PREFERENCE */, ref round, 4) == 0;
				if (dwmCorners)
				{
					DwmSetWindowAttribute(Handle, 34 /* DWMWA_BORDER_COLOR */, ref border, 4);
				}
			}
			catch (Exception)
			{
				dwmCorners = false;
			}
			if (!dwmCorners)
			{
				using (GraphicsPath path = RoundedRect(new Rectangle(0, 0, Width, Height), Radius))
				{
					Region = new Region(path);
				}
			}
		}

		/// <summary>Yükleme çubuğunu ilerletir ve ekranı hemen yeniler.</summary>
		public void Step(int value, string text)
		{
			percent = Math.Max(percent, Math.Min(100, value));
			if (!string.IsNullOrEmpty(text))
			{
				status = text;
			}
			// Refresh hemen çizer; DoEvents kullanılmaz (Form1_Load sırasında araya olay girmesin)
			Refresh();
		}

		/// <summary>
		/// Ayarlarda kayıtlı (Config.conf.cameraInfos) The Imaging Source USB kameralarını başlatır ve
		/// StartMeasurement.listCameras'a ekler. Orijinal kodda Camera.Init hiç çağrılmıyordu: kamera
		/// ayarlardan eklenebiliyor ama açılışta bağlanmıyordu. Takılı olmayan kamera listeye çevrimdışı girer.
		/// </summary>
		internal static void InitTisCameras()
		{
			if (Config.conf.cameraInfos == null) return;
			foreach (CamInfo ci in Config.conf.cameraInfos)
			{
				if (ci == null || ci.directShowCam) continue;
				if (StartMeasurement.listCameras.Exists(x => x.camInfo.serial == ci.serial)) continue;
				Camera cam = new Camera(ci);
				try
				{
					// Açılışta kamera yok/açılamadı hatası verilmez: program seçilince o programın kameraları
					// denetlenir ve hata orada yazılır (ReferenceCameraCheck)
					string format = string.Format("Y800 ({0}x{1})", ci.width, ci.height);
					cam.Init(isCropping: false, deviceTrigger: true, flipVertical: ci.flipVertical, format: format, quiet: true);
				}
				catch (Exception ex)
				{
					cam.lastInitError = ex.Message;
				}
				StartMeasurement.listCameras.Add(cam);
			}
		}

		private void FormInitialize_Shown(object sender, EventArgs e)
		{
			Step(3, "Ayarlar okunuyor…");
			Config.CreateAsSingleton();
			Config.ReadConfigurations();
			Step(15, "Programlar (referanslar) okunuyor…");
			RefDatabase.CreateAsSingleton();
			RefDatabase.dataBase.ReadReferences();
			Step(30, "Cihazlar (kamera, ışık) hazırlanıyor…");
			Devices.CreateAsSingleton();
			Devices.ReadDevices();
			Step(50, "PLC sinyal tablosu okunuyor…");
			ProfinetObjectDatabase.CreateAsSingleton();
			ProfinetObjectDatabase.ReadDatabase();
			Step(60, "Ölçüm altyapısı hazırlanıyor…");
			Measure.CreateAsSingleton();
			GraphicEngine.CreateAsSingleton();
			Interpolation.CreateAsSingleton();
			Interpolation.ReadConfigurations();
			Step(65, "Ana ekran hazırlanıyor…");
			mainForm = new Form1();
			// Show, Form1_Load'u çalıştırır; Load adımları Report ile çubuğu ilerletir
			mainForm.Show();
			Step(100, "Hazır");
			Hide();
			current = null;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.SmoothingMode = SmoothingMode.AntiAlias;
			g.InterpolationMode = InterpolationMode.HighQualityBicubic;
			g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
			Rectangle box = new Rectangle(0, 0, Width - 1, Height - 1);

			using (LinearGradientBrush back = new LinearGradientBrush(box, BackTop, BackBottom, LinearGradientMode.Vertical))
			{
				g.FillRectangle(back, ClientRectangle);
			}
			if (!dwmCorners)
			{
				using (GraphicsPath border = RoundedRect(box, Radius))
				using (Pen pen = new Pen(BorderColor))
				{
					g.DrawPath(pen, border);
				}
			}

			// Logo 150 px yükseklikte, en-boy oranı korunarak ortalanır
			int logoH = 150;
			int logoW = logo.Width * logoH / logo.Height;
			g.DrawImage(logo, new Rectangle((Width - logoW) / 2, 34, logoW, logoH));

			using (Font titleFont = new Font("Segoe UI", 24f, FontStyle.Bold))
			using (Brush titleBrush = new SolidBrush(TitleColor))
			{
				DrawCentered(g, "Akım Vision", titleFont, titleBrush, 192);
			}
			using (Font subFont = new Font("Segoe UI", 10f))
			using (Brush subBrush = new SolidBrush(SubColor))
			{
				DrawCentered(g, "Endüstriyel görüntü işleme ve ölçüm sistemleri", subFont, subBrush, 240);
			}
			using (Font verFont = new Font("Segoe UI", 8f))
			using (Brush verBrush = new SolidBrush(VersionColor))
			{
				SizeF size = g.MeasureString(version, verFont);
				g.DrawString(version, verFont, verBrush, Width - 20 - size.Width, 12f);
			}

			Rectangle bar = new Rectangle(40, 314, Width - 80, 8);
			using (GraphicsPath track = RoundedRect(bar, 4))
			using (Brush trackBrush = new SolidBrush(BarBack))
			{
				g.FillPath(trackBrush, track);
			}
			int fill = bar.Width * percent / 100;
			if (fill >= 8)
			{
				Rectangle chunk = new Rectangle(bar.X, bar.Y, fill, bar.Height);
				using (GraphicsPath chunkPath = RoundedRect(chunk, 4))
				using (LinearGradientBrush chunkBrush = new LinearGradientBrush(new Rectangle(bar.X, bar.Y, bar.Width, bar.Height), BarStart, BarEnd, LinearGradientMode.Horizontal))
				{
					g.FillPath(chunkBrush, chunkPath);
				}
			}

			using (Font statusFont = new Font("Segoe UI", 9f))
			using (Brush statusBrush = new SolidBrush(StatusColor))
			{
				g.DrawString(status, statusFont, statusBrush, 38f, 332f);
			}
		}

		private void DrawCentered(Graphics g, string text, Font font, Brush brush, float y)
		{
			SizeF size = g.MeasureString(text, font);
			g.DrawString(text, font, brush, (Width - size.Width) / 2f, y);
		}

		private static GraphicsPath RoundedRect(Rectangle r, int radius)
		{
			int d = radius * 2;
			GraphicsPath path = new GraphicsPath();
			path.AddArc(r.X, r.Y, d, d, 180f, 90f);
			path.AddArc(r.Right - d, r.Y, d, d, 270f, 90f);
			path.AddArc(r.Right - d, r.Bottom - d, d, d, 0f, 90f);
			path.AddArc(r.X, r.Bottom - d, d, d, 90f, 90f);
			path.CloseFigure();
			return path;
		}
	}
}
