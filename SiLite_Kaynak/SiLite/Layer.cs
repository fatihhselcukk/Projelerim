using System;
using Emgu.CV;
using Emgu.CV.Structure;

namespace SiLite
{
	[Serializable]
	public struct Layer
	{
		public Image<Gray, byte> img4Z;

		public Image<Gray, byte> img4XY;

		public double zValue;
	}
}
