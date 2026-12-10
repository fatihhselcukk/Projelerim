using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;

namespace SiLite
{
	/// <summary>
	/// Anomali ROI'si içinde bakılmayacak alanları çizdirir: dikdörtgen/kare, elips/daire, çokgen ve fırça.
	/// Sağ tık üstündeki şekli siler, Ctrl+Z geri alır. Kırmızı taralı hücreler skora ve eşiğe katılmayan
	/// bölgedir (model 32 x 32 hücreyle çalışır; hücrenin en az %25'i şekillerin içindeyse bakılmaz).
	/// Alttaki eşik bilgisi değişikliğin hassasiyete etkisini gösterir.
	/// Tamam: <see cref="Shapes"/> (ROI'ye göre oransal, şekil yoksa null).
	/// </summary>
	internal sealed class AnomalyMaskForm : Form
	{
		private const int Pad = 12;

		private const int MaxViewWidth = 900;

		private const int MaxViewHeight = 600;

		/// <summary>Çokgende ilk noktaya bu kadar yakın tık çokgeni kapatır (piksel).</summary>
		private const int CloseDistance = 8;

		private static readonly Color ShapeColor = Color.Orange;

		private static readonly string[] HelpTexts = new string[4]
		{
			"Sol tık sürükle: dikdörtgen (Shift basılı: kare)   ·   Sağ tık: şekli sil   ·   Ctrl+Z: geri al",
			"Sol tık sürükle: elips (Shift basılı: daire)   ·   Sağ tık: şekli sil   ·   Ctrl+Z: geri al",
			"Sol tık: köşe ekle   ·   Bitir: ilk noktaya tıkla, çift tık ya da Enter   ·   Son köşeyi sil: sağ tık / Backspace   ·   Esc: vazgeç",
			"Sol tık basılı tutup boyayın (kalınlık: Fırça %, ROI kısa kenarına göre)   ·   Sağ tık: şekli sil   ·   Ctrl+Z: geri al"
		};

		private readonly AnomalyDetector detector;

		private readonly Bitmap grayImage;

		private readonly Bitmap heatImage;

		/// <summary>Düzenlenen şekiller (kopyalar: İptal'de asıl liste değişmez). Eklenen şekil sonradan değişmez.</summary>
		private List<IgnoreShape> shapes = new List<IgnoreShape>();

		private readonly Stack<List<IgnoreShape>> history = new Stack<List<IgnoreShape>>();

		private bool[] ignoreCells;

		private readonly ImagePanel view;

		private readonly RadioButton[] toolButtons;

		private readonly NumericUpDown nudBrush;

		private readonly Label lblHelp;

		private readonly CheckBox cbHeat;

		private readonly Label lblInfo;

		private readonly Button btnUndo;

		private readonly Button btnOk;

		private IgnoreShapeKind tool = IgnoreShapeKind.Rectangle;

		/// <summary>Dikdörtgen/elips sürükleniyor ya da fırçayla boyanıyor.</summary>
		private bool dragging;

		private Point dragStart;

		private Point dragNow;

		/// <summary>Çizilmekte olan çokgenin köşeleri ya da fırça izi (görünüm pikseli).</summary>
		private readonly List<Point> drawPoints = new List<Point>();

		private Point mouse;

		private bool mouseInside;

		/// <summary>Seçilen şekiller, ROI'ye göre oransal; şekil yoksa null.</summary>
		public List<IgnoreShape> Shapes => (shapes.Count == 0) ? null : shapes.Select((IgnoreShape s) => s.Clone()).ToList();

		private bool PolygonActive => tool == IgnoreShapeKind.Polygon && drawPoints.Count > 0;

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
			if (ad.ignoreShapes != null)
			{
				shapes.AddRange(from s in ad.ignoreShapes
					where s != null
					select s.Clone());
			}

			Text = "Bakılmayacak Alanlar — " + (ad.name ?? "Anomali");
			FormBorderStyle = FormBorderStyle.FixedDialog;
			MaximizeBox = false;
			MinimizeBox = false;
			ShowInTaskbar = false;
			TopMost = true;
			KeyPreview = true;
			StartPosition = FormStartPosition.CenterScreen;
			BackColor = Theme.Surface;
			ForeColor = Color.White;
			Font = new Font("Segoe UI", 12f);

			// Araç satırı: şekil türleri + fırça kalınlığı
			string[] toolNames = new string[4] { "Dikdörtgen", "Elips", "Çokgen", "Fırça" };
			toolButtons = new RadioButton[toolNames.Length];
			int x = Pad;
			const int toolHeight = 36;
			for (int i = 0; i < toolNames.Length; i++)
			{
				RadioButton rb = new RadioButton
				{
					Appearance = Appearance.Button,
					FlatStyle = FlatStyle.Flat,
					TextAlign = ContentAlignment.MiddleCenter,
					BackColor = Theme.Raised,
					ForeColor = Color.White,
					Text = toolNames[i],
					Tag = (IgnoreShapeKind)i,
					Bounds = new Rectangle(x, Pad, 120, toolHeight),
					Checked = i == 0,
					TabStop = false
				};
				rb.FlatAppearance.BorderSize = 0;
				rb.FlatAppearance.CheckedBackColor = Theme.Accent;
				rb.CheckedChanged += Tool_CheckedChanged;
				toolButtons[i] = rb;
				Controls.Add(rb);
				x = rb.Right + 6;
			}
			Label lblBrush = new Label
			{
				AutoSize = true,
				ForeColor = Theme.MutedText,
				Text = "Fırça:"
			};
			Controls.Add(lblBrush);
			lblBrush.Location = new Point(x + 12, Pad + (toolHeight - lblBrush.PreferredSize.Height) / 2);
			nudBrush = new NumericUpDown
			{
				Minimum = 1m,
				Maximum = 30m,
				Value = 5m,
				Width = 64,
				BackColor = Theme.Raised,
				ForeColor = Color.White,
				BorderStyle = BorderStyle.FixedSingle,
				Enabled = false
			};
			Controls.Add(nudBrush);
			nudBrush.Location = new Point(lblBrush.Left + lblBrush.PreferredSize.Width + 4, Pad + (toolHeight - nudBrush.Height) / 2);
			nudBrush.ValueChanged += (object s, EventArgs e) => view.Invalidate();
			Label lblPct = new Label
			{
				AutoSize = true,
				ForeColor = Theme.MutedText,
				Text = "%"
			};
			Controls.Add(lblPct);
			lblPct.Location = new Point(nudBrush.Right + 4, lblBrush.Top);
			int toolRowWidth = lblPct.Left + lblPct.PreferredSize.Width - Pad;

			double scale = Math.Min(4.0, Math.Min((double)MaxViewWidth / grayImage.Width, (double)MaxViewHeight / grayImage.Height));
			Size viewSize = new Size(Math.Max(1, (int)(grayImage.Width * scale)), Math.Max(1, (int)(grayImage.Height * scale)));
			int width = Math.Max(viewSize.Width, Math.Max(toolRowWidth, 4 * 130 + 3 * 8 + 24)) + 2 * Pad;

			// Araç yardımı: en uzun metne göre sabit yükseklik, satır kaydırır
			int helpHeight = HelpTexts.Max((string t) => TextRenderer.MeasureText(t, Font, new Size(width - 2 * Pad, 0), TextFormatFlags.WordBreak).Height);
			lblHelp = new Label
			{
				AutoSize = false,
				ForeColor = Theme.MutedText,
				Bounds = new Rectangle(Pad, Pad + toolHeight + 8, width - 2 * Pad, helpHeight + 2)
			};
			Controls.Add(lblHelp);

			view = new ImagePanel
			{
				Location = new Point((width - viewSize.Width) / 2, lblHelp.Bottom + 8),
				Size = viewSize,
				Cursor = Cursors.Cross,
				BackColor = Color.Black
			};
			view.Paint += View_Paint;
			view.MouseDown += View_MouseDown;
			view.MouseMove += View_MouseMove;
			view.MouseUp += View_MouseUp;
			view.MouseDoubleClick += View_MouseDoubleClick;
			view.MouseLeave += (object s, EventArgs e) =>
			{
				mouseInside = false;
				view.Invalidate();
			};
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

			btnUndo = MakeButton("Geri Al", Theme.Raised);
			btnUndo.Click += (object s, EventArgs e) => Undo();
			Button btnClear = MakeButton("Hepsini Sil", Theme.Raised);
			btnClear.Click += (object s, EventArgs e) =>
			{
				drawPoints.Clear();
				if (shapes.Count > 0)
				{
					SaveUndo();
					shapes.Clear();
				}
				Changed();
			};
			Button btnCancel = MakeButton("İptal", Theme.Raised);
			btnCancel.DialogResult = DialogResult.Cancel;
			btnOk = MakeButton("Tamam", Theme.Accent);
			btnOk.DialogResult = DialogResult.OK;
			Controls.Add(btnUndo);
			Controls.Add(btnClear);
			Controls.Add(btnCancel);
			Controls.Add(btnOk);
			AcceptButton = btnOk;
			CancelButton = btnCancel;

			int buttonsTop = lblInfo.Bottom + 10;
			btnOk.Location = new Point(width - Pad - btnOk.Width, buttonsTop);
			btnCancel.Location = new Point(btnOk.Left - 8 - btnCancel.Width, buttonsTop);
			btnUndo.Location = new Point(Pad, buttonsTop);
			btnClear.Location = new Point(btnUndo.Right + 8, buttonsTop);
			ClientSize = new Size(width, btnOk.Bottom + Pad);
			SetTool(IgnoreShapeKind.Rectangle);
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
				ForeColor = Color.White,
				TabStop = false
			};
			b.FlatAppearance.BorderSize = 0;
			return b;
		}

		private void Tool_CheckedChanged(object sender, EventArgs e)
		{
			if (sender is RadioButton rb && rb.Checked)
			{
				SetTool((IgnoreShapeKind)rb.Tag);
			}
		}

		private void SetTool(IgnoreShapeKind kind)
		{
			// Yarım kalan çokgen geçerliyse eklenir, değilse bırakılır
			FinishPolygon();
			drawPoints.Clear();
			dragging = false;
			tool = kind;
			nudBrush.Enabled = kind == IgnoreShapeKind.Brush;
			lblHelp.Text = HelpTexts[(int)kind];
			Changed();
		}

		private void SaveUndo()
		{
			history.Push(new List<IgnoreShape>(shapes));
		}

		private void AddShape(IgnoreShape shape)
		{
			SaveUndo();
			shapes.Add(shape);
			Changed();
		}

		private void Undo()
		{
			if (PolygonActive)
			{
				drawPoints.RemoveAt(drawPoints.Count - 1);
			}
			else if (history.Count > 0)
			{
				shapes = history.Pop();
			}
			Changed();
		}

		/// <summary>Şekil listesi değişti: bakılmayan oranı ve eşik etkisini yazar, çizimi yeniler.</summary>
		private void Changed()
		{
			ignoreCells = IgnoreMask.Cells(shapes, grayImage.Size);
			int ignored = (ignoreCells != null) ? ignoreCells.Count((bool b) => b) : 0;
			int cells = PatchCoreModel.CellCount;
			bool all = ignored >= cells;
			string text = shapes.Count + " alan · bakılmayan %" + (100.0 * ignored / cells).ToString("F0") + " (kırmızı taralı)";
			if (all)
			{
				text += "\nTüm ROI kapatılamaz: en az bir bölge açık kalmalı.";
			}
			else if (detector.IsTrained)
			{
				text += detector.model.CanRethreshold
					? $"\nEşik (hassasiyet %100): {detector.model.threshold:F3} → {detector.model.ThresholdFor(ignoreCells):F3}  (düştükçe daha hassas)"
					: "\nModel bu özellikten önce öğretildi: alanlar skora katılmaz, ama eşiğin düşmesi için yeniden öğretin.";
			}
			else
			{
				text += "\nModel öğretilmedi: eşik öğretince bu alanlar dışında hesaplanır.";
			}
			lblInfo.Text = text;
			btnOk.Enabled = !all;
			btnUndo.Enabled = history.Count > 0 || PolygonActive;
			view.Invalidate();
		}

		private Point ClampToView(Point p)
		{
			return new Point(Math.Max(0, Math.Min(view.Width, p.X)), Math.Max(0, Math.Min(view.Height, p.Y)));
		}

		private PointF ToRelative(Point p)
		{
			return new PointF((float)p.X / view.Width, (float)p.Y / view.Height);
		}

		private static int Distance2(Point a, Point b)
		{
			int dx = a.X - b.X;
			int dy = a.Y - b.Y;
			return dx * dx + dy * dy;
		}

		/// <summary>Sürükleme bitiş noktası; Shift basılıysa kare/daire için eşit kenar (görünüm içinde kalarak).</summary>
		private Point DragEnd()
		{
			if ((ModifierKeys & Keys.Shift) == 0)
			{
				return dragNow;
			}
			int dx = dragNow.X - dragStart.X;
			int dy = dragNow.Y - dragStart.Y;
			int side = Math.Max(Math.Abs(dx), Math.Abs(dy));
			int roomX = (dx >= 0) ? (view.Width - dragStart.X) : dragStart.X;
			int roomY = (dy >= 0) ? (view.Height - dragStart.Y) : dragStart.Y;
			side = Math.Min(side, Math.Min(roomX, roomY));
			return new Point(dragStart.X + ((dx >= 0) ? side : (-side)), dragStart.Y + ((dy >= 0) ? side : (-side)));
		}

		/// <summary>Çizilen çokgen en az 3 köşeliyse ekler; her durumda çizimi bitirir.</summary>
		private void FinishPolygon()
		{
			if (tool == IgnoreShapeKind.Polygon && drawPoints.Count >= 3)
			{
				IgnoreShape shape = new IgnoreShape
				{
					kind = IgnoreShapeKind.Polygon,
					points = drawPoints.Select(ToRelative).ToArray()
				};
				drawPoints.Clear();
				AddShape(shape);
			}
			else if (tool == IgnoreShapeKind.Polygon)
			{
				drawPoints.Clear();
			}
		}

		private float BrushWidth => (float)nudBrush.Value / 100f;

		private float BrushPixels => Math.Max(1f, BrushWidth * Math.Min(view.Width, view.Height));

		private void View_MouseDown(object sender, MouseEventArgs e)
		{
			Point p = ClampToView(e.Location);
			if (e.Button == MouseButtons.Right)
			{
				if (PolygonActive)
				{
					drawPoints.RemoveAt(drawPoints.Count - 1);
					Changed();
					return;
				}
				for (int i = shapes.Count - 1; i >= 0; i--)
				{
					if (shapes[i].HitTest(e.Location, view.Width, view.Height))
					{
						SaveUndo();
						shapes.RemoveAt(i);
						Changed();
						return;
					}
				}
			}
			else if (e.Button == MouseButtons.Left)
			{
				switch (tool)
				{
				case IgnoreShapeKind.Rectangle:
				case IgnoreShapeKind.Ellipse:
					dragging = true;
					dragStart = p;
					dragNow = p;
					break;
				case IgnoreShapeKind.Polygon:
					if (drawPoints.Count >= 3 && Distance2(p, drawPoints[0]) <= CloseDistance * CloseDistance)
					{
						FinishPolygon();
					}
					else
					{
						drawPoints.Add(p);
						Changed();
					}
					break;
				case IgnoreShapeKind.Brush:
					dragging = true;
					drawPoints.Clear();
					drawPoints.Add(p);
					view.Invalidate();
					break;
				}
			}
		}

		private void View_MouseDoubleClick(object sender, MouseEventArgs e)
		{
			if (tool != IgnoreShapeKind.Polygon || e.Button != MouseButtons.Left)
			{
				return;
			}
			// Çift tıkın iki tıkı da köşe ekledi: üst üste binenleri at, sonra bitir
			int near = Math.Max(4, SystemInformation.DoubleClickSize.Width);
			for (int i = drawPoints.Count - 1; i > 0; i--)
			{
				if (Distance2(drawPoints[i], drawPoints[i - 1]) <= near * near)
				{
					drawPoints.RemoveAt(i);
				}
			}
			if (drawPoints.Count >= 3)
			{
				FinishPolygon();
			}
			else if (drawPoints.Count <= 1)
			{
				// Çokgeni ilk noktaya tıklayıp kapattıktan sonra çift tıkın ikinci tıkı: yeni çizim başlatmasın
				drawPoints.Clear();
				Changed();
			}
		}

		private void View_MouseMove(object sender, MouseEventArgs e)
		{
			mouse = ClampToView(e.Location);
			mouseInside = true;
			if (dragging && tool == IgnoreShapeKind.Brush)
			{
				if (Distance2(mouse, drawPoints[drawPoints.Count - 1]) >= 9)
				{
					drawPoints.Add(mouse);
				}
			}
			else if (dragging)
			{
				dragNow = mouse;
			}
			view.Invalidate();
		}

		private void View_MouseUp(object sender, MouseEventArgs e)
		{
			if (!dragging || e.Button != MouseButtons.Left)
			{
				return;
			}
			dragging = false;
			if (tool == IgnoreShapeKind.Brush)
			{
				IgnoreShape stroke = new IgnoreShape
				{
					kind = IgnoreShapeKind.Brush,
					points = drawPoints.Select(ToRelative).ToArray(),
					width = BrushWidth
				};
				drawPoints.Clear();
				AddShape(stroke);
				return;
			}
			Point end = DragEnd();
			if (Math.Abs(end.X - dragStart.X) >= 4 && Math.Abs(end.Y - dragStart.Y) >= 4)
			{
				AddShape(new IgnoreShape
				{
					kind = tool,
					points = new PointF[2]
					{
						ToRelative(dragStart),
						ToRelative(end)
					}
				});
			}
			else
			{
				Changed();
			}
		}

		protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
		{
			if (keyData == (Keys.Control | Keys.Z))
			{
				Undo();
				return true;
			}
			if (PolygonActive)
			{
				switch (keyData)
				{
				case Keys.Return:
					FinishPolygon();
					Changed();
					return true;
				case Keys.Escape:
					drawPoints.Clear();
					Changed();
					return true;
				case Keys.Back:
					Undo();
					return true;
				}
			}
			if (dragging && keyData == Keys.Escape)
			{
				dragging = false;
				drawPoints.Clear();
				Changed();
				return true;
			}
			return base.ProcessCmdKey(ref msg, keyData);
		}

		protected override void OnFormClosing(FormClosingEventArgs e)
		{
			if (DialogResult == DialogResult.OK)
			{
				// Tamam'a basılınca yarım çokgen geçerliyse eklenir; tüm ROI kapandıysa kapanmaz
				FinishPolygon();
				if (ignoreCells != null && ignoreCells.All((bool b) => b))
				{
					Changed();
					e.Cancel = true;
				}
			}
			base.OnFormClosing(e);
		}

		private void View_Paint(object sender, PaintEventArgs e)
		{
			Graphics g = e.Graphics;
			int w = view.Width;
			int h = view.Height;
			g.InterpolationMode = InterpolationMode.NearestNeighbor;
			g.PixelOffsetMode = PixelOffsetMode.Half;
			Bitmap background = (cbHeat.Checked && heatImage != null) ? heatImage : grayImage;
			g.DrawImage(background, new Rectangle(0, 0, w, h));
			g.PixelOffsetMode = PixelOffsetMode.Default;

			// Bakılmayan hücreler: modelin gerçekte yok saydığı bölge
			if (ignoreCells != null)
			{
				int n = PatchCoreModel.MapSize;
				using (HatchBrush hatch = new HatchBrush(HatchStyle.BackwardDiagonal, Color.FromArgb(150, 255, 70, 70), Color.FromArgb(70, 255, 40, 40)))
				{
					for (int y = 0; y < n; y++)
					{
						for (int x = 0; x < n; x++)
						{
							if (ignoreCells[y * n + x])
							{
								int x1 = x * w / n;
								int y1 = y * h / n;
								int x2 = (x + 1) * w / n;
								int y2 = (y + 1) * h / n;
								g.FillRectangle(hatch, x1, y1, x2 - x1, y2 - y1);
							}
						}
					}
				}
			}

			g.SmoothingMode = SmoothingMode.AntiAlias;
			foreach (IgnoreShape shape in shapes)
			{
				DrawShape(g, shape, w, h);
			}

			// Çizilmekte olan şekil
			using (Pen preview = new Pen(Color.Yellow, 2f) { DashStyle = DashStyle.Dash })
			{
				if (dragging && (tool == IgnoreShapeKind.Rectangle || tool == IgnoreShapeKind.Ellipse))
				{
					Point end = DragEnd();
					Rectangle r = Rectangle.FromLTRB(Math.Min(dragStart.X, end.X), Math.Min(dragStart.Y, end.Y), Math.Max(dragStart.X, end.X), Math.Max(dragStart.Y, end.Y));
					if (tool == IgnoreShapeKind.Ellipse)
					{
						g.DrawEllipse(preview, r);
					}
					else
					{
						g.DrawRectangle(preview, r);
					}
				}
				else if (PolygonActive)
				{
					if (drawPoints.Count > 1)
					{
						g.DrawLines(preview, drawPoints.ToArray());
					}
					bool closing = drawPoints.Count >= 3 && Distance2(mouse, drawPoints[0]) <= CloseDistance * CloseDistance;
					if (mouseInside)
					{
						g.DrawLine(preview, drawPoints[drawPoints.Count - 1], closing ? drawPoints[0] : mouse);
					}
					using (SolidBrush dot = new SolidBrush(Color.Yellow))
					{
						foreach (Point p in drawPoints)
						{
							g.FillRectangle(dot, p.X - 3, p.Y - 3, 6, 6);
						}
					}
					using (Pen first = new Pen(closing ? Color.LimeGreen : Color.Yellow, 2f))
					{
						g.DrawEllipse(first, drawPoints[0].X - CloseDistance, drawPoints[0].Y - CloseDistance, 2 * CloseDistance, 2 * CloseDistance);
					}
				}
				else if (dragging && tool == IgnoreShapeKind.Brush)
				{
					using (Pen stroke = IgnoreShape.RoundPen(Color.FromArgb(140, ShapeColor), BrushPixels))
					{
						if (drawPoints.Count > 1)
						{
							g.DrawLines(stroke, drawPoints.ToArray());
						}
						else
						{
							float d = BrushPixels;
							using (SolidBrush dot = new SolidBrush(stroke.Color))
							{
								g.FillEllipse(dot, drawPoints[0].X - d / 2f, drawPoints[0].Y - d / 2f, d, d);
							}
						}
					}
				}
			}
			// Fırça imleci: kalınlık önizlemesi
			if (tool == IgnoreShapeKind.Brush && mouseInside)
			{
				float d = BrushPixels;
				using (Pen cursor = new Pen(Color.White, 1.5f))
				{
					g.DrawEllipse(cursor, mouse.X - d / 2f, mouse.Y - d / 2f, d, d);
				}
			}
		}

		/// <summary>Kayıtlı şekil: yarı saydam turuncu dolgu + kenar çizgisi (fırça: yarı saydam iz).</summary>
		private static void DrawShape(Graphics g, IgnoreShape shape, int w, int h)
		{
			using (GraphicsPath path = shape.ToPath(w, h, out float penWidth))
			{
				if (penWidth > 0f)
				{
					using (Pen stroke = IgnoreShape.RoundPen(Color.FromArgb(110, ShapeColor), penWidth))
					{
						g.DrawPath(stroke, path);
					}
					return;
				}
				using (SolidBrush fill = new SolidBrush(Color.FromArgb(55, ShapeColor)))
				{
					g.FillPath(fill, path);
				}
				using (Pen pen = new Pen(ShapeColor, 2f))
				{
					g.DrawPath(pen, path);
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
