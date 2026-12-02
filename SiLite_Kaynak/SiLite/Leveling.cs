using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using g3;

namespace SiLite
{
	[Serializable]
	public class Leveling
	{
		public ROI roi;

		public MPoint[] points;

		public static List<LaserProfileOnRotary> levelingProfiles = new List<LaserProfileOnRotary>();

		public static double rotaryAngle = 440.0;

		public static int rotarySpeed = 3000;

		public g3.Plane3d getPlane => createPlane();

		public MPoint[] getPlanePoints => exportPlaneVectors();

		public void GetProfiles(PointF[] laserPoints, double degree)
		{
			if (roi != null)
			{
				Task.Run(() =>
				{
					getLevelingProfiles(laserPoints, degree);
				});
			}
		}

		private void getLevelingProfiles(PointF[] laserPoints, double degree)
		{
			PointF[] insidePoints = roi.getInsidePoints(laserPoints);
			if (insidePoints != null && insidePoints.Length != 0)
			{
				MPoint[] array = null;
				if (array != null && array.Length != 0)
				{
					LaserProfileOnRotary item = new LaserProfileOnRotary
					{
						points = array,
						rotaryPosInDegre = degree / 200.0
					};
					levelingProfiles.Add(item);
				}
			}
		}

		private g3.Plane3d createPlane()
		{
			MPoint mPoint = points.FirstOrDefault((MPoint x) => x.X == points.Min((MPoint mPoint4) => mPoint4.X));
			MPoint mPoint2 = points.FirstOrDefault((MPoint x) => x.X == points.Max((MPoint mPoint4) => mPoint4.X));
			MPoint mPoint3 = points.FirstOrDefault((MPoint x) => x.Y == points.Max((MPoint mPoint4) => mPoint4.Y));
			Vector3d p = new Vector3d(mPoint.X, mPoint.Y, mPoint.Z);
			Vector3d p2 = new Vector3d(mPoint2.X, mPoint2.Y, mPoint2.Z);
			Vector3d p3 = new Vector3d(mPoint3.X, mPoint3.Y, mPoint3.Z);
			return new g3.Plane3d(p, p2, p3);
		}

		private MPoint[] exportPlaneVectors()
		{
			MPoint[] array = new MPoint[3];
			MPoint mPoint = points.FirstOrDefault((MPoint x) => x.X == points.Min((MPoint p) => p.X));
			MPoint mPoint2 = points.FirstOrDefault((MPoint x) => x.X == points.Max((MPoint p) => p.X));
			MPoint mPoint3 = points.FirstOrDefault((MPoint x) => x.Y == points.Max((MPoint p) => p.Y));
			array[0] = mPoint;
			array[1] = mPoint2;
			array[2] = mPoint3;
			return array;
		}
	}
}
