using System;
using System.Linq;

namespace SiLite
{
	[Serializable]
	public struct LaserProfileOnRotary
	{
		public MPoint[] points;

		public double centerX;

		public double rotaryPosInDegre;

		public Segment getSegment()
		{
			Math3D.createLine(points.ToList(), out var line);
			return line.toSegment();
		}

		public Segment getSegmentXZ()
		{
			MPoint[] array = new MPoint[points.Length];
			for (int i = 0; i < points.Length; i++)
			{
				array[i] = new MPoint
				{
					X = points[i].X,
					Y = points[i].Z
				};
			}
			Math3D.createLine(array.ToList(), out var line);
			return line.toSegment();
		}
	}
}
