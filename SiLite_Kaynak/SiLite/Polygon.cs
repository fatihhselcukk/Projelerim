using System;
using System.Collections.Generic;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public class Polygon
	{
		public PointF[] Points;

		private float scale_;

		private int NumPoints;

		private bool[] m_EdgeChecked;

		private int[] ControlPoints = new int[4];

		private int m_CurrentControlPoint = -1;

		private float CurrentArea = float.MaxValue;

		private PointF[] CurrentRectangle;

		private float BestArea = float.MaxValue;

		private PointF[] BestRectangle;

		public Polygon()
		{
		}

		public Polygon(PointF[] points)
		{
			Points = points;
		}

		public Polygon(PointF[] points, float scale)
		{
			Points = points;
			scale_ = scale;
		}

		public PointF FindCentroid()
		{
			int num = Points.Length;
			PointF[] array = new PointF[num + 1];
			Points.CopyTo(array, 0);
			array[num] = Points[0];
			float num2 = 0f;
			float num3 = 0f;
			for (int i = 0; i < num; i++)
			{
				float num4 = array[i].X * array[i + 1].Y - array[i + 1].X * array[i].Y;
				num2 += (array[i].X + array[i + 1].X) * num4;
				num3 += (array[i].Y + array[i + 1].Y) * num4;
			}
			float num5 = PolygonArea();
			num2 /= 6f * num5;
			num3 /= 6f * num5;
			if (num2 < 0f)
			{
				num2 = 0f - num2;
				num3 = 0f - num3;
			}
			return new PointF(num2, num3);
		}

		public bool PointInPolygon(float X, float Y)
		{
			int num = Points.Length - 1;
			float num2 = GetAngle(Points[num].X, Points[num].Y, X, Y, Points[0].X, Points[0].Y);
			for (int i = 0; i < num; i++)
			{
				num2 += GetAngle(Points[i].X, Points[i].Y, X, Y, Points[i + 1].X, Points[i + 1].Y);
			}
			return Math.Abs(num2) > 1f;
		}

		public bool PolygonIsOrientedClockwise()
		{
			return SignedPolygonArea() < 0f;
		}

		private void OrientPolygonClockwise()
		{
			if (!PolygonIsOrientedClockwise())
			{
				Array.Reverse(Points);
			}
		}

		public float PolygonArea()
		{
			return Math.Abs(SignedPolygonArea());
		}

		private float SignedPolygonArea()
		{
			int num = Points.Length;
			PointF[] array = new PointF[num + 1];
			Points.CopyTo(array, 0);
			array[num] = Points[0];
			float num2 = 0f;
			for (int i = 0; i < num; i++)
			{
				num2 += (array[i + 1].X - array[i].X) * (array[i + 1].Y + array[i].Y) / 2f;
			}
			return num2;
		}

		public bool PolygonIsConvex()
		{
			bool flag = false;
			bool flag2 = false;
			int num = Points.Length;
			for (int i = 0; i < num; i++)
			{
				int num2 = (i + 1) % num;
				int num3 = (num2 + 1) % num;
				float num4 = CrossProductLength(Points[i].X, Points[i].Y, Points[num2].X, Points[num2].Y, Points[num3].X, Points[num3].Y);
				if (num4 < 0f)
				{
					flag = true;
				}
				else if (num4 > 0f)
				{
					flag2 = true;
				}
				if (flag & flag2)
				{
					return false;
				}
			}
			return true;
		}

		public static float CrossProductLength(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			float num = Ax - Bx;
			float num2 = Ay - By;
			float num3 = Cx - Bx;
			float num4 = Cy - By;
			return num * num4 - num2 * num3;
		}

		private static float DotProduct(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			float num = Ax - Bx;
			float num2 = Ay - By;
			float num3 = Cx - Bx;
			float num4 = Cy - By;
			return num * num3 + num2 * num4;
		}

		public static float GetAngle(float Ax, float Ay, float Bx, float By, float Cx, float Cy)
		{
			float num = DotProduct(Ax, Ay, Bx, By, Cx, Cy);
			return (float)Math.Atan2(CrossProductLength(Ax, Ay, Bx, By, Cx, Cy), num);
		}

		private void FindEar(ref int A, ref int B, ref int C)
		{
			int num = Points.Length;
			for (A = 0; A < num; A++)
			{
				B = (A + 1) % num;
				C = (B + 1) % num;
				if (FormsEar(Points, A, B, C))
				{
					break;
				}
			}
		}

		private static bool FormsEar(PointF[] points, int A, int B, int C)
		{
			if (GetAngle(points[A].X, points[A].Y, points[B].X, points[B].Y, points[C].X, points[C].Y) > 0f)
			{
				return false;
			}
			Triangle triangle = new Triangle(points[A], points[B], points[C]);
			for (int i = 0; i < points.Length; i++)
			{
				if (i != A && i != B && i != C && triangle.PointInPolygon(points[i].X, points[i].Y))
				{
					return false;
				}
			}
			return true;
		}

		private void RemoveEar(List<Triangle> triangles)
		{
			int A = 0;
			int B = 0;
			int C = 0;
			FindEar(ref A, ref B, ref C);
			triangles.Add(new Triangle(Points[A], Points[B], Points[C]));
			RemovePointFromArray(B);
		}

		private void RemovePointFromArray(int target)
		{
			PointF[] array = new PointF[Points.Length - 1];
			Array.Copy(Points, 0, array, 0, target);
			Array.Copy(Points, target + 1, array, target, Points.Length - target - 1);
			Points = array;
		}

		public List<Triangle> Triangulate()
		{
			PointF[] array = new PointF[Points.Length];
			Array.Copy(Points, array, Points.Length);
			Polygon polygon = new Polygon(array);
			polygon.OrientPolygonClockwise();
			List<Triangle> list = new List<Triangle>();
			while (polygon.Points.Length > 3)
			{
				polygon.RemoveEar(list);
			}
			list.Add(new Triangle(polygon.Points[0], polygon.Points[1], polygon.Points[2]));
			return list;
		}

		private void ResetBoundingRect()
		{
			NumPoints = Points.Length;
			FindInitialControlPoints();
			m_EdgeChecked = new bool[NumPoints];
			m_CurrentControlPoint = 1;
			BestArea = float.MaxValue;
			FindBoundingRectangle();
			m_EdgeChecked[ControlPoints[m_CurrentControlPoint]] = true;
		}

		private void FindInitialControlPoints()
		{
			for (int i = 0; i < NumPoints && !CheckInitialControlPoints(i); i++)
			{
			}
		}

		private bool CheckInitialControlPoints(int i)
		{
			int num = (i + 1) % NumPoints;
			float num2 = Points[num].X - Points[i].X;
			float num3 = Points[num].Y - Points[i].Y;
			for (int j = 0; j < 4; j++)
			{
				ControlPoints[j] = i;
			}
			for (int k = 1; k < NumPoints; k++)
			{
				int num4 = (i - k + NumPoints) % NumPoints;
				int num5 = (num4 + 1) % NumPoints;
				float num6 = Points[num5].X - Points[num4].X;
				float num7 = Points[num5].Y - Points[num4].Y;
				if (num2 * num6 + num3 * num7 < 0f)
				{
					ControlPoints[0] = num5;
					break;
				}
			}
			if (ControlPoints[0] == i)
			{
				return false;
			}
			for (int l = 1; l < NumPoints; l++)
			{
				int num8 = (i + l) % NumPoints;
				int num9 = (num8 + 1) % NumPoints;
				float num10 = Points[num9].X - Points[num8].X;
				float num11 = Points[num9].Y - Points[num8].Y;
				if (num2 * num10 + num3 * num11 <= 0f)
				{
					ControlPoints[2] = num8;
					break;
				}
			}
			if (ControlPoints[2] == i)
			{
				return false;
			}
			i = ControlPoints[2] - 1;
			float num12 = num2;
			num2 = num3;
			num3 = 0f - num12;
			for (int m = 1; m < NumPoints; m++)
			{
				int num13 = (i + m) % NumPoints;
				int num14 = (num13 + 1) % NumPoints;
				float num15 = Points[num14].X - Points[num13].X;
				float num16 = Points[num14].Y - Points[num13].Y;
				if (num2 * num15 + num3 * num16 <= 0f)
				{
					ControlPoints[3] = num13;
					break;
				}
			}
			if (ControlPoints[0] == i)
			{
				return false;
			}
			return true;
		}

		private void CheckNextRectangle()
		{
			if (m_CurrentControlPoint >= 0)
			{
				ControlPoints[m_CurrentControlPoint] = (ControlPoints[m_CurrentControlPoint] + 1) % NumPoints;
			}
			FindDxDy(out var dx, out var dy, ControlPoints[0]);
			FindDxDy(out var dx2, out var dy2, ControlPoints[1]);
			FindDxDy(out var dx3, out var dy3, ControlPoints[2]);
			FindDxDy(out var dx4, out var dy4, ControlPoints[3]);
			float num = dx;
			float num2 = dy;
			float num3 = 0f - dy2;
			float num4 = dx2;
			float num5 = 0f - dx3;
			float num6 = 0f - dy3;
			float num7 = dy4;
			float num8 = 0f - dx4;
			float num9 = num;
			float num10 = num2;
			int currentControlPoint = 0;
			if (num3 * num10 < num9 * num4)
			{
				num9 = num3;
				num10 = num4;
				currentControlPoint = 1;
			}
			if (num5 * num10 < num9 * num6)
			{
				num9 = num5;
				num10 = num6;
				currentControlPoint = 2;
			}
			if (num7 * num10 < num9 * num8)
			{
				num9 = num7;
				num10 = num8;
				currentControlPoint = 3;
			}
			m_CurrentControlPoint = currentControlPoint;
			m_EdgeChecked[ControlPoints[m_CurrentControlPoint]] = true;
			FindBoundingRectangle();
		}

		private void FindBoundingRectangle()
		{
			int num = ControlPoints[m_CurrentControlPoint];
			int num2 = (num + 1) % NumPoints;
			float num3 = Points[num2].X - Points[num].X;
			float num4 = Points[num2].Y - Points[num].Y;
			switch (m_CurrentControlPoint)
			{
			case 1:
			{
				float num6 = num3;
				num3 = 0f - num4;
				num4 = num6;
				break;
			}
			case 2:
				num3 = 0f - num3;
				num4 = 0f - num4;
				break;
			case 3:
			{
				float num5 = num3;
				num3 = num4;
				num4 = 0f - num5;
				break;
			}
			}
			float x = Points[ControlPoints[0]].X;
			float y = Points[ControlPoints[0]].Y;
			float num7 = num3;
			float num8 = num4;
			float x2 = Points[ControlPoints[1]].X;
			float y2 = Points[ControlPoints[1]].Y;
			float num9 = num4;
			float num10 = 0f - num3;
			float x3 = Points[ControlPoints[2]].X;
			float y3 = Points[ControlPoints[2]].Y;
			float num11 = 0f - num3;
			float num12 = 0f - num4;
			float x4 = Points[ControlPoints[3]].X;
			float y4 = Points[ControlPoints[3]].Y;
			float num13 = 0f - num4;
			float num14 = num3;
			CurrentRectangle = new PointF[4];
			FindIntersection(x, y, x + num7, y + num8, x2, y2, x2 + num9, y2 + num10, ref CurrentRectangle[0]);
			FindIntersection(x2, y2, x2 + num9, y2 + num10, x3, y3, x3 + num11, y3 + num12, ref CurrentRectangle[1]);
			FindIntersection(x3, y3, x3 + num11, y3 + num12, x4, y4, x4 + num13, y4 + num14, ref CurrentRectangle[2]);
			FindIntersection(x4, y4, x4 + num13, y4 + num14, x, y, x + num7, y + num8, ref CurrentRectangle[3]);
			float num15 = CurrentRectangle[0].X - CurrentRectangle[1].X;
			float num16 = CurrentRectangle[0].Y - CurrentRectangle[1].Y;
			float num17 = (float)Math.Sqrt(num15 * num15 + num16 * num16);
			float num18 = CurrentRectangle[1].X - CurrentRectangle[2].X;
			float num19 = CurrentRectangle[1].Y - CurrentRectangle[2].Y;
			float num20 = (float)Math.Sqrt(num18 * num18 + num19 * num19);
			CurrentArea = num17 * num20;
			if (CurrentArea < BestArea)
			{
				BestArea = CurrentArea;
				BestRectangle = CurrentRectangle;
			}
		}

		private void FindDxDy(out float dx, out float dy, int i)
		{
			int num = (i + 1) % NumPoints;
			dx = Points[num].X - Points[i].X;
			dy = Points[num].Y - Points[i].Y;
		}

		private bool FindIntersection(float X1, float Y1, float X2, float Y2, float A1, float B1, float A2, float B2, ref PointF intersect)
		{
			float num = X2 - X1;
			float num2 = Y2 - Y1;
			float num3 = A2 - A1;
			float num4 = B2 - B1;
			if ((double)Math.Abs(num3 * num2 - num4 * num) < 0.001)
			{
				return false;
			}
			_ = (num * (B1 - Y1) + num2 * (X1 - A1)) / (num3 * num2 - num4 * num);
			float num5 = (num3 * (Y1 - B1) + num4 * (A1 - X1)) / (num4 * num - num3 * num2);
			intersect = new PointF(X1 + num5 * num, Y1 + num5 * num2);
			return true;
		}

		public PointF[] FindSmallestBoundingRectangle()
		{
			ResetBoundingRect();
			for (int i = 0; i < Points.Length; i++)
			{
				CheckNextRectangle();
			}
			return BestRectangle;
		}

		public PointF[] getPointsOnCustomScale(float scale)
		{
			if (Points == null)
			{
				return new PointF[0];
			}
			PointF[] array = new PointF[Points.Length];
			for (int i = 0; i < Points.Length; i++)
			{
				array[i] = new PointF(Points[i].X * scale, Points[i].Y * scale);
			}
			return array;
		}

		public PointF[] getPointsOnCustomScale(float scale, Rectangle imageROI)
		{
			if (Points == null)
			{
				return new PointF[0];
			}
			PointF[] array = new PointF[Points.Length];
			float num = (float)imageROI.X * scale;
			float num2 = (float)imageROI.Y * scale;
			for (int i = 0; i < Points.Length; i++)
			{
				array[i] = new PointF(Points[i].X * scale - num, Points[i].Y * scale - num2);
			}
			return array;
		}

		public PointF[] getInsidePoints(PointF[] points)
		{
			List<PointF> list = new List<PointF>();
			for (int i = 0; i < points.Length; i++)
			{
				if (PointInPolygon(points[i].X * scale_, points[i].Y * scale_))
				{
					list.Add(points[i]);
				}
			}
			return list.ToArray();
		}
	}
}
