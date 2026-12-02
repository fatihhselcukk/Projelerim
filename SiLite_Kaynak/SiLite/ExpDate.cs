using System;

namespace SiLite
{
	[Serializable]
	public struct ExpDate
	{
		private int day;

		private int month;

		private int year;

		public int getDay => day;

		public int getMonth => month;

		public int getYear => year;

		public ExpDate(int day, int month, int year)
		{
			this.day = day;
			this.month = month;
			this.year = year;
		}
	}
}
