namespace SiLite
{
	public class Angle
	{
		public double angleInDegree;

		public ROI roi1;

		public ROI roi2;

		public int ID;

		private static int idCounter;

		public Angle(ROI r1, ROI r2)
		{
			roi1 = r1;
			roi2 = r2;
			ID = idCounter;
			idCounter++;
		}
	}
}
