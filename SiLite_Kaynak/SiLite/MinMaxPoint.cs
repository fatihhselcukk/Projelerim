using System;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public class MinMaxPoint
	{
		public PointF point;

		public ROI roi1;

		public ROI roi2;

		public int ID;

		private static int idCounter;

		public float X
		{
			get
			{
				return point.X;
			}
			set
			{
				point.X = value;
			}
		}

		public float Y
		{
			get
			{
				return point.Y;
			}
			set
			{
				point.Y = value;
			}
		}

		public MinMaxPoint(PointF pnt)
		{
			point = pnt;
			ID = idCounter;
			idCounter++;
		}

		public MinMaxPoint(float x, float y)
		{
			point = new PointF(x, y);
			ID = idCounter;
			idCounter++;
		}

		public Rectangle getIntersectionRectWithScale(double scale)
		{
			return new Rectangle((int)((double)point.X * scale - 2.0), (int)((double)point.Y * scale - 2.0), 4, 4);
		}
	}
}
