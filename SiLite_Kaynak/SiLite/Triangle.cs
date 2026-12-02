using System;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public class Triangle : Polygon
	{
		public Triangle(PointF p0, PointF p1, PointF p2)
		{
			Points = new PointF[3] { p0, p1, p2 };
		}
	}
}
