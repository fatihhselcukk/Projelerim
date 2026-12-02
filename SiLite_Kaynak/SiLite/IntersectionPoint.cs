using System;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public class IntersectionPoint
	{
		public PointF point;

		public ROI roi1;

		public ROI roi2;

		public object obj1;

		public object obj2;

		public int ID;

		private static int idCounter;

		public IntersectionPoint(PointF interSectionPoint, ROI r1, ROI r2)
		{
			roi1 = r1;
			roi2 = r2;
			point = interSectionPoint;
			ID = idCounter;
			idCounter++;
		}

		public IntersectionPoint(PointF interSectionPoint, object r1, object r2)
		{
			obj1 = r1;
			obj2 = r2;
			point = interSectionPoint;
			ID = idCounter;
			idCounter++;
		}

		public Rectangle getIntersectionRectWithScale(double scale)
		{
			return new Rectangle((int)((double)point.X * scale - 2.0), (int)((double)point.Y * scale - 2.0), 4, 4);
		}
	}
}
