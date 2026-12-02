using System;

namespace SiLite
{
	[Serializable]
	public struct Plane
	{
		public double a;

		public double b;

		public double c;

		public double d;

		public Plane(double a, double b, double c, double d)
		{
			this.a = a;
			this.b = b;
			this.c = c;
			this.d = d;
		}
	}
}
