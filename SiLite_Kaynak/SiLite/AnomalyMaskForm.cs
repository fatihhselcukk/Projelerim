using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;

namespace SiLite
{
	/// <summary>
	/// Anomali ROI'si içinde bakılmayacak alanları çizdirir. Sol tık sürükle: alan ekle; sağ tık: üstündeki alanı sil.
	/// Kırmızı taralı hücreler skora ve eşiğe katılmayan bölgedir (model 32 x 32 hücreyle çalışır; hücrenin en az
	/// %25'i alandaysa bakılmaz). Alttaki eşik bilgisi değişikliğin hassasiyete etkisini gösterir.
	/// Tamam: <see cref="Areas"/> (ROI'ye göre oransal, alan yoksa null).
	/// </summary>
	internal sealed class AnomalyMaskForm : Form
	{
		private const int Pad = 12;

		private const int MaxViewWidth = 900;

		private const int MaxViewHeight = 600;

		private readonly AnomalyDetector detector;

		private readonly Bitmap grayImage;

		private readonly Bitmap heatImage;

		private readonly List<RectangleF> areas = new List<RectangleF>();

		private readonly ImagePanel view;

		private readonly CheckBox cbHeat;

		private readonly Label lblInfo;

		private readonly Button btnOk;

		private bool dragging;

		private Point dragStart;

		private Point dragNow;

		/// <summary>Seçilen alanlar, ROI'ye göre oransal (0-1); alan yoksa null.</summary>
		public List<RectangleF> Areas => (areas.Count == 0) ? null : new List<RectangleF>(areas);

		/// <param name="crop">ROI görüntüsü (çizim arka planı; pencere kopyasını tutar).</param>
		/// <param name="heatmap">Aynı boyutta son ısı haritası (yoksa null; pencere kopyasını tutar).</param>
		public AnomalyMaskForm(AnomalyDetector ad, Image<Gray, byte> crop, Bitmap heatmap)
		{
			detector = ad;
			using (Bitmap gray = crop.ToBitmap())
			{
				grayImage = new Bitmap(gray);
			}
			heatImage = (heatmap != null) ? new Bitmap(heatmap) : null;
			if (ad.ignoreAreas != null)
			{
				areas.AddRange(ad.ignoreAreas);
			}

			Text = "Bakılmayacak Alanlar — " + (ad.name ?? "Anomali");
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			TopMost = true;
			StartPosition = FormStartPosition.CenterScreen;
			BackColor = Theme.Surface;
			ForeColor = Color.White;
			Font = new Font("Segoe UI", 12f);

			Label lblHelp = new Label
			{
				AutoSize = true,
				ForeColor = Theme.MutedText,
				Location = new Point(Pad, Pad),
				Text = "Sol tık sürükle: bakılmayacak alan ekle   ·   Sağ tık: alanı sil   ·   Kırmızı: bakılmayan bölge"
			};
			Controls.Add(lblHelp);

			Size help = lblHelp.PreferredSize;
			double scale = Math.Min(4.0, Math.Min((double)MaxViewWidth / grayImage.Width, (double)MaxViewHeight / grayImage.Height));
			Size viewSize = new Size(Math.Max(1, (int)(grayImage.Width * scale)), Math.Max(1, (int)(grayImage.Height * scale)));
			int width = Math.Max(viewSize.Width, Math.Max(help.Width, 3 * 130 + 2 * 8)) + 2 * Pad;
			view = new ImagePanel
			{
				Location = new Point(Pad, Pad + help.Height + 8),
				Size = viewSize,
				Cursor = Cursors.Cross,
				BackColor = Color.Black
			};
			view.Paint += View_Paint;
			view.MouseDown += View_MouseDown;
			view.MouseMove += View_MouseMove;
			view.MouseUp += View_MouseUp;
			Controls.Add(view);

			cbHeat = new CheckBox
			{
				AutoSize = true,
				Text = "Isı haritası (son kontrol)",
				Enabled = heatImage != null,
				Checked = false,
				Location = new Point(Pad, view.Bottom + 10)
			};
			cbHeat.CheckedChanged += (object s, EventArgs e) => view.Invalidate();
			Controls.Add(cbHeat);

			// Sabit genişlik, 3 satır: uzun eşik/uyarı metni pencereden taşmaz, satır kaydırır
			int lineHeight = TextRenderer.MeasureText("Ag", Font).Height;
			lblInfo = new Label
			{
				AutoSize = false,
				Bounds = new Rectangle(Pad, cbHeat.Top + cbHeat.PreferredSize.Height + 6, width - 2 * Pad, 3 * lineHeight + 4)
			};
			Controls.Add(lblInfo);

			Button btnClear = MakeButton("Hepsini Sil", Theme.Raised);
			btnClear.Click += (object s, EventArgs e) =>
			{
				areas.Clear();
				Changed();
			};
			Button btnCancel = MakeButton("İptal", Theme.Raised);
			btnCancel.DialogResult = DialogResult.Cancel;
			btnOk = MakeButton("Tamam", Theme.Accent);
			btnOk.DialogResult = DialogResult.OK;
			Controls.Add(btnClear);
			Controls.Add(btnCancel);
			Controls.Add(btnOk);
			AcceptButton = btnOk;
			CancelButton = btnCancel;

			int buttonsTop = lblInfo.Bottom + 10;
			btnOk.Location = new Point(width - Pad - btnOk.Width, buttonsTop);
			btnCancel.Location = new Point(btnOk.Left - 8 - btnCancel.Width, buttonsTop);
			btnClear.Location = new Point(Pad, buttonsTop);
			ClientSize = new Size(width, btnOk.Bottom + Pad);
			Changed();
		}

		private Button MakeButton(string text, Color back)
		{
			Button b = new Button
			{
				Text = text,
				Size = new Size(130, 38),
				FlatStyle = FlatStyle.Flat,
				BackColor = back,
				ForeColor = Color.White
			};
			b.FlatAppearance.BorderSize = 0;
			return b;
		}

		/// <summary>Alan listesi değişti: bakılmayan oranı ve eşik etkisini yazar, çizimi yeniler.</summary>
		private void Changed()
		{
			bool[] ignore = PatchCoreModel.IgnoreCells(areas);
			int ignored = 0;
			if (ignore != null)
			{
				foreach (bool b in ignore)
				{
					if (b)
					{
						ignored++;
					}
				}
			}
			int cells = PatchCoreModel.CellCount;
			bool all = ignored >= cells;
			string text = areas.Count + " alan · bakılmayan %" + (100.0 * ignored / cells).ToString("F0");
			if (all)
			{
				text += "\nTüm ROI kapatılamaz: en az bir bölge açık kalmalı.";
			}
			else if (detector.IsTrained)
			{
				text += detector.model.CanRethreshold
					? $"\nEşik (hassasiyet %100): {detector.model.threshold:F3} → {detector.model.ThresholdFor(ignore):F3}  (düştükçe daha hassas)"
					: "\nModel bu özellikten önce öğretildi: alanlar skora katılmaz, ama eşiğin düşmesi için yeniden öğretin.";
			}
			else
			{
				text += "\nModel öğretilmedi: eşik öğretince bu alanlar dışında hesaplanır.";
			}
			lblInfo.Text = text;
			btnOk.Enabled = !all;
			view.Invalidate();
		}

		private RectangleF ToRelative(Rectangle r)
		{
			float x1 = Clamp01((float)r.Left / view.Width);
			float y1 = Clamp01((float)r.Top / view.Height);
			float x2 = Clamp01((float)r.Right / view.Width);
			float y2 = Clamp01((float)r.Bottom / view.Height);
			return RectangleF.FromLTRB(x1, y1, x2, y2);
		}

		private Rectangle ToView(RectangleF r)
		{
			return Rectangle.FromLTRB((int)Math.Round(r.Left * view.Width), (int)Math.Round(r.Top * view.Height), (int)Math.Round(r.Right * view.Width), (int)Math.Round(r.Bottom * view.Height));
		}

		private static float Clamp01(float v)
		{
			return Math.Max(0f, Math.Min(1f, v));
		}

		private static Rectangle Normalize(Point a, Point b)
		{
			return Rectangle.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
		}

		private void View_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				dragging = true;
				dragStart = e.Location;
				dragNow = e.Location;
			}
			else if (e.Button == MouseButtons.Right)
			{
				for (int i = areas.Count - 1; i >= 0; i--)
				{
					if (ToView(areas[i]).Contains(e.Location))
					{
						areas.RemoveAt(i);
						Changed();
						return;
					}
				}
			}
		}

		private void View_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragging)
			{
				dragNow = new Point(Math.Max(0, Math.Min(view.Width, e.X)), Math.Max(0, Math.Min(view.Height, e.Y)));
				view.Invalidate();
			}
		}

		private void View_MouseUp(object sender, MouseEventArgs e)
		{
			if (!dragging || e.Button != MouseButtons.Left)
			{
				return;
			}
			dragging = false;
			Rectangle r = Normalize(dragStart, dragNow);
			if (r.Width >= 4 && r.Height >= 4)
			{
				areas.Add(ToRelative(r));
			}
			Changed();
		}

		private void View_Paint(object sender, PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			g.InterpolationMode = InterpolationMode.NearestNeighbor;
			g.PixelOffsetMode = PixelOffsetMode.Half;
			Bitmap background = (cbHeat.Checked && heatImage != null) ? heatImage : grayImage;
			g.DrawImage(background, new Rectangle(0, 0, view.Width, view.Height));
			g.PixelOffsetMode = PixelOffsetMode.Default;

			// Bakılmayan hücreler: modelin gerçekte yok saydığı bölge
			bool[] ignore = PatchCoreModel.IgnoreCells(areas);
			if (ignore != null)
			{
				int n = PatchCoreModel.MapSize;
				using (HatchBrush hatch = new HatchBrush(HatchStyle.BackwardDiagonal, Color.FromArgb(150, 255, 70, 70), Color.FromArgb(70, 255, 40, 40)))
				{
					for (int y = 0; y < n; y++)
					{
						for (int x = 0; x < n; x++)
						{
							if (ignore[y * n + x])
							{
								int x1 = x * view.Width / n;
								int y1 = y * view.Height / n;
								int x2 = (x + 1) * view.Width / n;
								int y2 = (y + 1) * view.Height / n;
								g.FillRectangle(hatch, x1, y1, x2 - x1, y2 - y1);
							}
						}
					}
				}
			}
			using (Pen pen = new Pen(Color.Orange, 2f))
			{
				foreach (RectangleF a in areas)
				{
					g.DrawRectangle(pen, ToView(a));
				}
			}
			if (dragging)
			{
				using (Pen pen = new Pen(Color.Yellow, 2f) { DashStyle = DashStyle.Dash })
				{
					g.DrawRectangle(pen, Normalize(dragStart, dragNow));
				}
			}
		}

		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				grayImage.Dispose();
				heatImage?.Dispose();
			}
			base.Dispose(disposing);
		}

		/// <summary>Titremesiz çizim yüzeyi.</summary>
		private sealed class ImagePanel : Panel
		{
			public ImagePanel()
			{
				DoubleBuffered = true;
				ResizeRedraw = true;
			}
		}
	}
}
