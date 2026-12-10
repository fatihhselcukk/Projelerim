using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;

namespace SiLite
{
	public enum IgnoreShapeKind
	{
		Rectangle,
		Ellipse,
		Polygon,
		Brush
	}

	/// <summary>
	/// Anomali ROI'sinde bakılmayacak bir şekil. Noktalar ROI'ye göre oransaldır (0-1), ROI taşınınca/boyutlanınca birlikte gider.
	/// Dikdörtgen ve elips: iki köşe; çokgen: köşeler; fırça: iz noktaları + kalınlık (ROI'nin kısa kenarına göre oransal).
	/// </summary>
	[Serializable]
	public class IgnoreShape
	{
		public IgnoreShapeKind kind;

		public PointF[] points;

		public float width;

		public static IgnoreShape FromRect(RectangleF r)
		{
			return new IgnoreShape
			{
				kind = IgnoreShapeKind.Rectangle,
				points = new PointF[2]
				{
					new PointF(r.Left, r.Top),
					new PointF(r.Right, r.Bottom)
				}
			};
		}

		public IgnoreShape Clone()
		{
			return new IgnoreShape
			{
				kind = kind,
				points = (points != null) ? (PointF[])points.Clone() : new PointF[0],
				width = width
			};
		}

		/// <summary>
		/// w x h piksellik alana göre yol. penWidth > 0 ise yol o kalınlıkta çizilir (fırça izi), 0 ise içi doldurulur.
		/// Geçersiz şekilde (eksik nokta) boş yol döner.
		/// </summary>
		public GraphicsPath ToPath(float w, float h, out float penWidth)
		{
			GraphicsPath path = new GraphicsPath(FillMode.Winding);
			penWidth = 0f;
			if (points == null || points.Length == 0)
			{
				return path;
			}
			PointF[] p = points.Select((PointF q) => new PointF(q.X * w, q.Y * h)).ToArray();
			switch (kind)
			{
			case IgnoreShapeKind.Rectangle:
				if (p.Length >= 2)
				{
					path.AddRectangle(Box(p[0], p[1]));
				}
				break;
			case IgnoreShapeKind.Ellipse:
				if (p.Length >= 2)
				{
					path.AddEllipse(Box(p[0], p[1]));
				}
				break;
			case IgnoreShapeKind.Polygon:
				if (p.Length >= 3)
				{
					path.AddPolygon(p);
				}
				break;
			case IgnoreShapeKind.Brush:
			{
				float pen = Math.Max(1f, width * Math.Min(w, h));
				if (p.Length == 1)
				{
					path.AddEllipse(p[0].X - pen / 2f, p[0].Y - pen / 2f, pen, pen);
				}
				else
				{
					path.AddLines(p);
					penWidth = pen;
				}
				break;
			}
			}
			return path;
		}

		private static RectangleF Box(PointF a, PointF b)
		{
			return RectangleF.FromLTRB(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Max(a.X, b.X), Math.Max(a.Y, b.Y));
		}

		/// <summary>Şekli verilen fırçayla (dolu) ya da aynı renkte kalınlıklı kalemle (fırça izi) çizer.</summary>
		public void Paint(Graphics g, float w, float h, Color color)
		{
			using (GraphicsPath path = ToPath(w, h, out float penWidth))
			{
				if (penWidth > 0f)
				{
					using (Pen pen = RoundPen(color, penWidth))
					{
						g.DrawPath(pen, path);
					}
				}
				else
				{
					using (SolidBrush brush = new SolidBrush(color))
					{
						g.FillPath(brush, path);
					}
				}
			}
		}

		/// <summary>Nokta (w x h alanında) şeklin üstünde mi.</summary>
		public bool HitTest(PointF pt, float w, float h)
		{
			using (GraphicsPath path = ToPath(w, h, out float penWidth))
			{
				if (penWidth > 0f)
				{
					using (Pen pen = RoundPen(Color.Black, penWidth))
					{
						return path.IsOutlineVisible(pt, pen);
					}
				}
				return path.IsVisible(pt);
			}
		}

		public static Pen RoundPen(Color color, float width)
		{
			return new Pen(color, width)
			{
				StartCap = LineCap.Round,
				EndCap = LineCap.Round,
				LineJoin = LineJoin.Round
			};
		}
	}

	/// <summary>Bakılmayacak şekillerden model hücre maskesi (PatchCore 32 x 32).</summary>
	internal static class IgnoreMask
	{
		/// <summary>Şekiller bu çözünürlükte (uzun kenar, en-boy oranı korunur) piksele dökülür.</summary>
		private const int RasterSize = 256;

		/// <summary>
		/// Bakılmayacak hücreler: hücrenin en az %25'i şekillerin içindeyse true. roiSize: ROI kırpıntısının boyutu
		/// (en-boy oranı için). Şekil yoksa null.
		/// </summary>
		public static bool[] Cells(IList<IgnoreShape> shapes, Size roiSize)
		{
			if (shapes == null || shapes.Count == 0)
			{
				return null;
			}
			int n = PatchCoreModel.MapSize;
			float s = RasterSize / (float)Math.Max(1, Math.Max(roiSize.Width, roiSize.Height));
			int w = Math.Max(n, (int)Math.Round(roiSize.Width * s));
			int h = Math.Max(n, (int)Math.Round(roiSize.Height * s));
			int[] pixels = new int[w * h];
			using (Bitmap bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb))
			{
				using (Graphics g = Graphics.FromImage(bmp))
				{
					g.Clear(Color.Black);
					g.SmoothingMode = SmoothingMode.None;
					foreach (IgnoreShape shape in shapes)
					{
						shape?.Paint(g, w, h, Color.White);
					}
				}
				BitmapData data = bmp.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
				try
				{
					Marshal.Copy(data.Scan0, pixels, 0, pixels.Length);
				}
				finally
				{
					bmp.UnlockBits(data);
				}
			}
			int[] inside = new int[n * n];
			int[] total = new int[n * n];
			for (int y = 0; y < h; y++)
			{
				int row = y * n / h * n;
				for (int x = 0; x < w; x++)
				{
					int c = row + x * n / w;
					total[c]++;
					if ((pixels[y * w + x] & 0xFFFFFF) != 0)
					{
						inside[c]++;
					}
				}
			}
			bool[] ignore = new bool[n * n];
			for (int c = 0; c < ignore.Length; c++)
			{
				ignore[c] = total[c] > 0 && inside[c] * 4 >= total[c];
			}
			return ignore;
		}
	}
}
