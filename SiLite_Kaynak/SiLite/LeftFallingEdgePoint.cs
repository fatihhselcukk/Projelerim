using System;
using System.Drawing;
using Emgu.CV.Structure;

namespace SiLite
{
	[Serializable]
	public class LeftFallingEdgePoint
	{
		public PointF point;

		public ROI roi1;

		public ROI roi2;

		public int ID;

		private static int idCounter;

		public float maxEdgeDistance = 0.1f;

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

		public LeftFallingEdgePoint(PointF pnt)
		{
			point = pnt;
			ID = idCounter;
			idCounter++;
		}

		public LeftFallingEdgePoint(ROI roi, ROI roiRefer)
		{
			roi1 = roi;
			roi2 = roiRefer;
			ID = idCounter;
			idCounter++;
		}

		public LeftFallingEdgePoint(float x, float y)
		{
			point = new PointF(x, y);
			ID = idCounter;
			idCounter++;
		}

		public Rectangle getIntersectionRectWithScale(double scale)
		{
			return new Rectangle((int)((double)point.X * scale - 2.0), (int)((double)point.Y * scale - 2.0), 4, 4);
		}

		public void CalculateFallingEdge()
		{
			if (roi1.edgePoints == null || roi2.segment == null || roi1.edgePoints.Length <= 3)
			{
				return;
			}
			int num = 0;
			for (int num2 = roi1.edgePoints.Length - 1; num2 > 0; num2--)
			{
				if ((float)((double)Math3D.SegmentToPointDistanceIn3D(roi2.segment, new MCvPoint3D32f(roi1.edgePoints[num2].X, roi1.edgePoints[num2].Y, 0f)) * Config.conf.pixelToWorldCoeffficient) > maxEdgeDistance)
				{
					num = num2;
					break;
				}
			}
			point = roi1.edgePoints[num];
		}
	}
}
