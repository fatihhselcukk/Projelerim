using System;
using System.Drawing;
using MathNet.Spatial.Euclidean;

namespace SiLite
{
	[Serializable]
	public class Segment
	{
		public PointF startPoint;

		public PointF endPoint;

		public PointF getStartPoint => startPoint;

		public PointF getEndPoint => endPoint;

		public PointF getCenterPoint => getCenter();

		public Segment(PointF Point1, PointF Point2)
		{
			startPoint = Point1;
			endPoint = Point2;
		}

		private PointF getCenter()
		{
			Point2D point2D = Point2D.Centroid(new Point2D(startPoint.X, startPoint.Y), new Point2D(endPoint.X, endPoint.Y));
			return new PointF((float)point2D.X, (float)point2D.Y);
		}

		public GraphicModel.Segment toGraphicSegment()
		{
			return new GraphicModel.Segment
			{
				start_x = startPoint.X,
				start_y = startPoint.Y,
				end_x = endPoint.X,
				end_y = endPoint.Y
			};
		}

		public Math3D.Line toLine()
		{
			return new Math3D.Line(startPoint, endPoint);
		}
	}
}
