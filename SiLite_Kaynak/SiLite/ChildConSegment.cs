using System;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public class ChildConSegment
	{
		public float horOffset;

		public ConstructedSegment conSegFrom;

		public PointF Point1 => SegmentOffset(conSegFrom, horOffset)[0];

		public PointF Point2 => SegmentOffset(conSegFrom, horOffset)[1];

		public ChildConSegment(ConstructedSegment conSeg, float offset)
		{
			horOffset = offset;
			conSegFrom = conSeg;
		}

		private PointF[] SegmentOffset(ConstructedSegment segment, float distance)
		{
			if (segment.interPoint1 != null && segment.interPoint2 != null)
			{
				PointF pointF = new PointF(segment.interPoint1.point.X + distance, segment.interPoint1.point.Y);
				PointF pointF2 = new PointF(segment.interPoint2.point.X + distance, segment.interPoint2.point.Y);
				return new PointF[2] { pointF, pointF2 };
			}
			if (segment.minMaxPoint1 != null && segment.minMaxPoint2 != null)
			{
				PointF pointF3 = new PointF(segment.minMaxPoint1.point.X + distance, segment.minMaxPoint1.point.Y);
				PointF pointF4 = new PointF(segment.minMaxPoint2.point.X + distance, segment.minMaxPoint2.point.Y);
				return new PointF[2] { pointF3, pointF4 };
			}
			return null;
		}
	}
}
