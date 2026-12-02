using System;
using System.Collections.Generic;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.LinearAlgebra.Double;

namespace SiLite
{
	[Serializable]
	public class Plane3d
	{
		public Plane fittedPlane;

		public string name;

		public List<StereoTriangulation> stereoTriangulations = new List<StereoTriangulation>();

		public static double CalculateFlatness(List<Point3D> points, Plane plane)
		{
			double a = plane.a;
			double b = plane.b;
			double c = plane.c;
			double d = plane.d;
			double num = 0.0;
			int count = points.Count;
			foreach (Point3D point in points)
			{
				double x = point.x;
				double y = point.y;
				double z = point.z;
				double num2 = Math.Abs(a * x + b * y + c * z + d) / Math.Sqrt(a * a + b * b + c * c);
				num += num2 * num2;
			}
			return Math.Sqrt(num / (double)count);
		}

		public static Plane FitPlane(List<Point3D> points)
		{
			int count = points.Count;
			if (count < 3)
			{
				throw new Exception("En az 3 nokta gereklidir!");
			}
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			foreach (Point3D point in points)
			{
				num += point.x;
				num2 += point.y;
				num3 += point.z;
			}
			num /= (double)count;
			num2 /= (double)count;
			num3 /= (double)count;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			double num9 = 0.0;
			foreach (Point3D point2 in points)
			{
				double num10 = point2.x - num;
				double num11 = point2.y - num2;
				double num12 = point2.z - num3;
				num4 += num10 * num10;
				num5 += num10 * num11;
				num6 += num10 * num12;
				num7 += num11 * num11;
				num8 += num11 * num12;
				num9 += num12 * num12;
			}
			Vector<double> vector = DenseMatrix.OfArray(new double[3, 3]
			{
				{ num4, num5, num6 },
				{ num5, num7, num8 },
				{ num6, num8, num9 }
			}).Svd().U.Column(2);
			double num13 = vector[0];
			double num14 = vector[1];
			double num15 = vector[2];
			double d = 0.0 - (num13 * num + num14 * num2 + num15 * num3);
			return new Plane(num13, num14, num15, d);
		}

		public void Update()
		{
			if (stereoTriangulations.Count != 0)
			{
				List<Point3D> list = new List<Point3D>();
				for (int i = 0; i < stereoTriangulations.Count; i++)
				{
					list.AddRange(stereoTriangulations[i].points3D);
				}
				if (list != null && list.Count != 0)
				{
					fittedPlane = FitPlane(list);
				}
			}
		}
	}
}
