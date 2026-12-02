using System;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public struct MPoint
	{
		public double X;

		public double Y;

		public double Z;

		public MPoint(double x, double y, double z)
		{
			X = x;
			Y = y;
			Z = z;
		}

		public PointF toPointF()
		{
			return new PointF((float)X, (float)Y);
		}

		public static PointF[] toPointF(MPoint[] pnts)
		{
			PointF[] array = new PointF[pnts.Length];
			for (int i = 0; i < pnts.Length; i++)
			{
				array[i] = new PointF((float)pnts[i].X, (float)pnts[i].Y);
			}
			return array;
		}
	}
}
