using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace SiLite
{
	[Serializable]
	public class StereoTriangulation
	{
		public double result;

		public string name;

		public int acceptenceLevel = 70;

		public LaserProfiler profiler_1;

		public LaserProfiler profiler_2;

		public Point3D[] points3D;

		public void CreatePoint3D()
		{
			try
			{
				points3D = StereoTriangulateMIL();
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		private Point3D[] StereoTriangulateFromPoints()
		{
			if (profiler_1 == null || profiler_2 == null)
			{
				return null;
			}
			if (profiler_1.pntsRegression == null || profiler_2.pntsRegression == null)
			{
				return null;
			}
			PointF[] points = profiler_1.pntsRegression.points;
			PointF[] points2 = profiler_2.pntsRegression.points;
			if (points == null || points2 == null)
			{
				return null;
			}
			if (points.Length == 0 || points2.Length == 0)
			{
				return null;
			}
			List<PointF> list = new List<PointF>();
			List<PointF> list2 = new List<PointF>();
			(list, list2) = MatchPointsByY(points, points2);
			if (list.Count == 0 || list2.Count == 0)
			{
				return null;
			}
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0 - num;
			double num7 = num4 - num2;
			double num8 = num5 - num3;
			double num9 = Math.Sqrt(num6 * num6 + num7 * num7 + num8 * num8);
			UpdateErrorInfo.ShowOnRunInfo($"Çeviri Vektörü (T): [{num6}, {num7}, {num8}]", clearBeforeText: false, isFault: false);
			UpdateErrorInfo.ShowOnRunInfo($"Baseline (B): {num9:F6} metre", clearBeforeText: false, isFault: false);
			List<Point3D> list3 = new List<Point3D>();
			for (int i = 0; i < list.Count; i++)
			{
				double num10 = list[i].X;
				double num11 = list2[i].X;
				_ = list[i].Y;
				double x = 0.0;
				double y = 0.0;
				double z = 0.0;
				if (Math.Abs(num10 - num11) > 0.0)
				{
					list3.Add(new Point3D
					{
						x = x,
						y = y,
						z = z
					});
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("Geçersiz disparity değeri!", clearBeforeText: false, isFault: false);
				}
			}
			return list3.ToArray();
		}

		private (List<PointF>, List<PointF>) MatchPointsByY(PointF[] leftPoints, PointF[] rightPoints)
		{
			List<PointF> list = leftPoints.OrderBy((PointF p) => p.Y).ToList();
			List<PointF> list2 = rightPoints.OrderBy((PointF p) => p.Y).ToList();
			List<PointF> list3 = new List<PointF>();
			List<PointF> list4 = new List<PointF>();
			int num = 0;
			int num2 = 0;
			while (num < list.Count && num2 < list2.Count)
			{
				if (Math.Abs(list[num].Y - list2[num2].Y) < 1f)
				{
					list3.Add(list[num]);
					list4.Add(list2[num2]);
					num++;
					num2++;
				}
				else if (list[num].Y < list2[num2].Y)
				{
					num++;
				}
				else
				{
					num2++;
				}
			}
			return (list3, list4);
		}

		private Point3D[] StereoTriangulateMIL()
		{
			PointF[] points = profiler_1.pntsRegression.points;
			PointF[] points2 = profiler_2.pntsRegression.points;
			if (points == null || points2 == null)
			{
				return null;
			}
			List<PointF> list = new List<PointF>();
			List<PointF> list2 = new List<PointF>();
			(list, list2) = MatchPointsByY(points, points2);
			if (list.Count == 0 || list2.Count == 0)
			{
				return null;
			}
			int count = list.Count;
			int num = 2;
			double[] array = new double[num * count];
			double[] array2 = new double[num * count];
			double[] array3 = new double[count];
			double[] array4 = new double[count];
			double[] array5 = new double[count];
			_ = new double[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = list[i].X;
			}
			for (int j = count; j < count * num; j++)
			{
				array[j] = list2[j - count].X;
			}
			for (int k = 0; k < count; k++)
			{
				array2[k] = list[k].Y;
			}
			for (int l = count; l < count * num; l++)
			{
				array2[l] = list2[l - count].Y;
			}
			Point3D[] array6 = new Point3D[count];
			for (int m = 0; m < count; m++)
			{
				array6[m].x = array3[m];
				array6[m].y = array4[m];
				array6[m].z = array5[m];
			}
			return array6;
		}
	}
}
