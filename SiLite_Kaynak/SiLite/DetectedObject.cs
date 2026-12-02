using System;
using System.Windows;

namespace SiLite
{
	[Serializable]
	public class DetectedObject
	{
		public Rect BoundingBox { get; set; }

		public string Class { get; set; }

		public float Confidence { get; set; }
	}
}
