using System;

namespace SiLite
{
	[Serializable]
	public class Tolerance
	{
		public enum enumResults
		{
			GO,
			NOGO,
			NOT_TOLERANCED
		}

		public double upperTol;

		public double lowerTol;

		public double nominal;

		public double deltaX;

		public double deltaY;

		public enumResults result;
	}
}
