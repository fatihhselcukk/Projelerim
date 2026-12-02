using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SiLite
{
	/// <summary>
	/// Kontrollere yuvarlak köşe verir: Region ile köşeler kırpılır, Paint'te kenar yumuşak çizgiyle çizilir.
	/// Ölçüler: büyük kart 8, düğme 6, küçük değer kutusu 4.
	/// </summary>
	internal static class Rounded
	{
		public const int Card = 8, Button = 6, Small = 4;

		[Flags]
		public enum Corners { None = 0, TopLeft = 1, TopRight = 2, BottomRight = 4, BottomLeft = 8, Left = 9, Right = 6, All = 15 }

		/// <param name="border">Kenar rengi; null ise kenar çizilmez. Her çizimde yeniden sorulur (seçili durum vb.).</param>
		public static void Apply(Control c, int radius, Func<Control, Color?> border = null, Corners corners = Corners.All, float width = 1f)
		{
			Panel panel = c as Panel;
			if (panel != null) panel.BorderStyle = BorderStyle.None;
			PictureBox pb = c as PictureBox;
			if (pb != null) pb.BorderStyle = BorderStyle.None;
			Label lbl = c as Label;
			if (lbl != null) lbl.BorderStyle = BorderStyle.None;

			EventHandler setRegion = (s, e) =>
			{
				if (c.Width <= 0 || c.Height <= 0) return;
				using (GraphicsPath p = Path(new RectangleF(0, 0, c.Width, c.Height), radius, corners))
				{
					Region old = c.Region;
					c.Region = new Region(p);
					if (old != null) old.Dispose();
				}
			};
			setRegion(null, EventArgs.Empty);
			c.SizeChanged += setRegion;

			if (border != null)
			{
				c.Paint += (s, e) =>
				{
					Color? col = border(c);
					if (col == null) return;
					e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
					float h = width / 2f;
					using (GraphicsPath p = Path(new RectangleF(h, h, c.Width - width - 0.5f, c.Height - width - 0.5f), radius, corners))
					using (Pen pen = new Pen(col.Value, width))
						e.Graphics.DrawPath(pen, p);
				};
			}
		}

		public static Func<Control, Color?> Fixed(Color c)
		{
			return x => c;
		}

		/// <summary>GroupBox: sistem çerçevesi yerine yuvarlak kart + başlık.</summary>
		public static void ApplyGroupBox(GroupBox g, Func<Color> border)
		{
			g.Paint += (s, e) =>
			{
				Graphics gr = e.Graphics;
				Color back = g.Parent != null ? g.Parent.BackColor : g.BackColor;
				gr.Clear(back);
				gr.SmoothingMode = SmoothingMode.AntiAlias;
				Size ts = TextRenderer.MeasureText(g.Text, g.Font);
				int top = ts.Height / 2;
				RectangleF r = new RectangleF(0.5f, top + 0.5f, g.Width - 1.5f, g.Height - top - 1.5f);
				using (GraphicsPath p = Path(r, Card, Corners.All))
				using (Pen pen = new Pen(border(), 1f))
					gr.DrawPath(pen, p);
				Rectangle tr = new Rectangle(12, 0, ts.Width, ts.Height);
				using (SolidBrush b = new SolidBrush(back))
					gr.FillRectangle(b, tr);
				TextRenderer.DrawText(gr, g.Text, g.Font, tr, g.ForeColor, TextFormatFlags.NoPadding | TextFormatFlags.Left);
			};
			g.Invalidate();
		}

		public static GraphicsPath Path(RectangleF r, float radius, Corners corners)
		{
			float d = radius * 2f;
			GraphicsPath p = new GraphicsPath();
			if ((corners & Corners.TopLeft) != 0) p.AddArc(r.X, r.Y, d, d, 180, 90); else p.AddLine(r.X, r.Y, r.X, r.Y);
			if ((corners & Corners.TopRight) != 0) p.AddArc(r.Right - d, r.Y, d, d, 270, 90); else p.AddLine(r.Right, r.Y, r.Right, r.Y);
			if ((corners & Corners.BottomRight) != 0) p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); else p.AddLine(r.Right, r.Bottom, r.Right, r.Bottom);
			if ((corners & Corners.BottomLeft) != 0) p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); else p.AddLine(r.X, r.Bottom, r.X, r.Bottom);
			p.CloseFigure();
			return p;
		}
	}
}
