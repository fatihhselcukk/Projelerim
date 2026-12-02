using System;
using System.Collections.Generic;
using System.Drawing;
using MathNet.Spatial.Euclidean;

namespace SiLite
{
	[Serializable]
	public class ConstructedSegment
	{
		public IntersectionPoint interPoint1;

		public IntersectionPoint interPoint2;

		public MinMaxPoint minMaxPoint1;

		public MinMaxPoint minMaxPoint2;

		public LeftFallingEdgePoint leftFallingEdgePoint1;

		public LeftFallingEdgePoint leftFallingEdgePoint2;

		public RightFallingEdgePoint rightFallingEdgePoint1;

		public RightFallingEdgePoint rightFallingEdgePoint2;

		public List<ChildConSegment> listChildConSegments = new List<ChildConSegment>();

		public int ID;

		private static int idCounter;

		public PointF getCenterPoint => getCenterPointOfLine();

		public void AddChildConSegment(float distance)
		{
			listChildConSegments.Add(new ChildConSegment(this, distance));
		}

		public ConstructedSegment(ref IntersectionPoint Point1, ref IntersectionPoint Point2)
		{
			interPoint1 = Point1;
			interPoint2 = Point2;
			getCenterPointOfLine();
			ID = idCounter;
			idCounter++;
		}

		public ConstructedSegment(ref MinMaxPoint Point1, ref MinMaxPoint Point2)
		{
			minMaxPoint1 = Point1;
			minMaxPoint2 = Point2;
			getCenterPointOfLine();
			ID = idCounter;
			idCounter++;
		}

		public ConstructedSegment(ref LeftFallingEdgePoint Point1, ref LeftFallingEdgePoint Point2)
		{
			leftFallingEdgePoint1 = Point1;
			leftFallingEdgePoint2 = Point2;
			getCenterPointOfLine();
			ID = idCounter;
			idCounter++;
		}

		public ConstructedSegment(ref RightFallingEdgePoint Point1, ref RightFallingEdgePoint Point2)
		{
			rightFallingEdgePoint1 = Point1;
			rightFallingEdgePoint2 = Point2;
			getCenterPointOfLine();
			ID = idCounter;
			idCounter++;
		}

		private PointF getCenterPointOfLine()
		{
			if (minMaxPoint1 != null && minMaxPoint2 != null)
			{
				Point2D point2D = Point2D.Centroid(new Point2D(minMaxPoint1.point.X, minMaxPoint1.point.Y), new Point2D(minMaxPoint2.point.X, minMaxPoint2.point.Y));
				return new PointF((float)point2D.X, (float)point2D.Y);
			}
			if (leftFallingEdgePoint1 != null && leftFallingEdgePoint2 != null)
			{
				Point2D point2D2 = Point2D.Centroid(new Point2D(leftFallingEdgePoint1.point.X, leftFallingEdgePoint1.point.Y), new Point2D(leftFallingEdgePoint2.point.X, leftFallingEdgePoint2.point.Y));
				return new PointF((float)point2D2.X, (float)point2D2.Y);
			}
			if (rightFallingEdgePoint1 != null && rightFallingEdgePoint2 != null)
			{
				Point2D point2D3 = Point2D.Centroid(new Point2D(rightFallingEdgePoint1.point.X, rightFallingEdgePoint1.point.Y), new Point2D(rightFallingEdgePoint2.point.X, rightFallingEdgePoint2.point.Y));
				return new PointF((float)point2D3.X, (float)point2D3.Y);
			}
			Point2D point2D4 = Point2D.Centroid(new Point2D(interPoint1.point.X, interPoint1.point.Y), new Point2D(interPoint2.point.X, interPoint2.point.Y));
			return new PointF((float)point2D4.X, (float)point2D4.Y);
		}

		public PointF getCenterPointOfChild()
		{
			if (listChildConSegments.Count > 0)
			{
				Point2D point2D = Point2D.Centroid(new Point2D(listChildConSegments[0].Point1.X, listChildConSegments[0].Point1.Y), new Point2D(listChildConSegments[0].Point2.X, listChildConSegments[0].Point2.Y));
				return new PointF((float)point2D.X, (float)point2D.Y);
			}
			return new PointF(0f, 0f);
		}

		public Rectangle getCenterRectWithScale(double scale)
		{
			return new Rectangle((int)((double)getCenterPointOfLine().X * scale - 2.0), (int)((double)getCenterPointOfLine().Y * scale - 2.0), 4, 4);
		}

		public Rectangle getCenterRectWithScaleChild(double scale)
		{
			return new Rectangle((int)((double)getCenterPointOfChild().X * scale - 2.0), (int)((double)getCenterPointOfChild().Y * scale - 2.0), 4, 4);
		}
	}
}
