using System;

namespace SiLite
{
	[Serializable]
	public struct laserPositions
	{
		public Segment segment;

		public double scaleValue;

		public Math3D.Circle circle;
	}
}
