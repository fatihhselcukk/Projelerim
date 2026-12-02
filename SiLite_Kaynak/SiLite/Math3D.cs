using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Media.Media3D;
using Emgu.CV.Structure;
using MathNet.Spatial.Euclidean;
using g3;

namespace SiLite
{
	[Serializable]
	public class Math3D
	{
		[Serializable]
		public class Point3D
		{
			public double X { get; set; }

			public double Y { get; set; }

			public double Z { get; set; }

			public Point3D()
			{
			}

			public Point3D(double x, double y, double z)
			{
				X = x;
				Y = y;
				Z = z;
			}

			public System.Windows.Media.Media3D.Vector3D getVector()
			{
				return new System.Windows.Media.Media3D.Vector3D
				{
					X = X,
					Y = Y,
					Z = Z
				};
			}
		}

		[Serializable]
		public class Circle
		{
			public PointF centerPoint;

			public double radius;

			public Circle()
			{
			}

			public Circle(Circle circle)
			{
				centerPoint = circle.centerPoint;
				radius = circle.radius;
			}
		}

		[Serializable]
		public class Arc
		{
			public PointF centerPoint;

			public double Radius;

			public double startAngle;

			public double endAngle;
		}

		[Serializable]
		public class Line
		{
			public string Name { get; set; }

			public Point3D Start { get; set; }

			public Point3D End { get; set; }

			public PointF getStart => new PointF((float)Start.X, (float)Start.Y);

			public PointF getEnd => new PointF((float)End.X, (float)End.Y);

			public double Length => Math.Sqrt(Math.Pow(End.X - Start.X, 2.0) + Math.Pow(End.Y - Start.Y, 2.0));

			public Line()
			{
			}

			public Line(Point3D st, Point3D nd)
			{
				Start = st;
				End = nd;
			}

			public Line(PointF pt1, PointF pt2)
			{
				Start = new Point3D(pt1.X, pt1.Y, 0.0);
				End = new Point3D(pt2.X, pt2.Y, 0.0);
			}

			public Segment toSegment()
			{
				return new Segment(getStart, getEnd);
			}

			public static PointF getCenterPointOfLine(Line line)
			{
				Point2D point2D = Point2D.Centroid(new Point2D(line.Start.X, line.Start.Y), new Point2D(line.End.X, line.End.Y));
				return new PointF((float)point2D.X, (float)point2D.Y);
			}
		}

		public enum CircleDistanceTypeEnum
		{
			Min,
			Max,
			Average
		}

		private Point3D ptA3D_Start;

		private Point3D ptA3D_End;

		private Point3D ptB3D_Start;

		private Point3D ptB3D_End;

		private Line Ln1;

		private Line Ln2;

		public static PointF RotateAroundPoint(PointF pnt, PointF origin, double angle)
		{
			return new PointF
			{
				X = (float)(Math.Cos(angle) * (double)(pnt.X - origin.X) - Math.Sin(angle) * (double)(pnt.Y - origin.Y) + (double)origin.X),
				Y = (float)(Math.Sin(angle) * (double)(pnt.X - origin.X) + Math.Cos(angle) * (double)(pnt.Y - origin.Y) + (double)origin.Y)
			};
		}

		public static Point RotateAroundPointInt(PointF pnt, PointF origin, double angle)
		{
			return new Point
			{
				X = (int)(Math.Cos(angle) * (double)(pnt.X - origin.X) - Math.Sin(angle) * (double)(pnt.Y - origin.Y) + (double)origin.X),
				Y = (int)(Math.Sin(angle) * (double)(pnt.X - origin.X) + Math.Cos(angle) * (double)(pnt.Y - origin.Y) + (double)origin.Y)
			};
		}

		public static Segment BisectorFromTwoSegments(GraphicModel.Segment sgmnt1, GraphicModel.Segment sgmnt2)
		{
			if (sgmnt1.start_x < sgmnt2.start_x)
			{
				float num = SegmentToPointDistanceIn3D(sgmnt1, new MCvPoint3D32f(sgmnt2.start_x, sgmnt2.start_y, 0f)) / 2f;
				float num2 = SegmentToPointDistanceIn3D(sgmnt1, new MCvPoint3D32f(sgmnt2.end_x, sgmnt2.end_y, 0f)) / 2f;
				return new Segment(new PointF(sgmnt1.start_x + num, sgmnt1.start_y), new PointF(sgmnt1.end_x + num2, sgmnt1.end_y));
			}
			float num3 = SegmentToPointDistanceIn3D(sgmnt2, new MCvPoint3D32f(sgmnt1.start_x, sgmnt1.start_y, 0f)) / 2f;
			float num4 = SegmentToPointDistanceIn3D(sgmnt2, new MCvPoint3D32f(sgmnt1.end_x, sgmnt1.end_y, 0f)) / 2f;
			return new Segment(new PointF(sgmnt2.start_x + num3, sgmnt2.start_y), new PointF(sgmnt2.end_x + num4, sgmnt2.end_y));
		}

		public static double AngleBetweenLines(Segment sgmnt1, Segment sgmnt2)
		{
			float num = sgmnt1.endPoint.Y - sgmnt1.startPoint.Y;
			float num2 = sgmnt1.startPoint.X - sgmnt1.endPoint.X;
			_ = sgmnt1.startPoint.X;
			_ = sgmnt1.startPoint.Y;
			return Math.Round(Math.Abs(Math.Atan2(num, sgmnt1.endPoint.X - sgmnt1.startPoint.X) - Math.Atan2(sgmnt2.endPoint.Y - sgmnt2.startPoint.Y, sgmnt2.endPoint.X - sgmnt2.startPoint.X)) * 180.0 / Math.PI, 2);
		}

		public static double AngleBetweenLines(GraphicModel.Segment sgmnt1, GraphicModel.Segment sgmnt2)
		{
			float num = sgmnt1.end_y - sgmnt1.start_y;
			float num2 = sgmnt1.start_x - sgmnt1.end_x;
			_ = sgmnt1.start_x;
			_ = sgmnt1.start_y;
			return Math.Round(Math.Abs(Math.Atan2(num, sgmnt1.end_x - sgmnt1.start_x) - Math.Atan2(sgmnt2.end_y - sgmnt2.start_y, sgmnt2.end_x - sgmnt2.start_x)) * 180.0 / Math.PI, 2);
		}

		public static double GetAngleOfLine(float x1, float y1, float x2, float y2)
		{
			if (x2 - x1 == 0f)
			{
				if (y2 > y1)
				{
					return 90.0;
				}
				return 270.0;
			}
			return Math.Atan((double)(y2 - y1) / (double)(x2 - x1)) * (180.0 / Math.PI);
		}

		public static double GetAngleOfLineAtan2(float x1, float y1, float x2, float y2)
		{
			if (x2 - x1 == 0f)
			{
				if (y2 > y1)
				{
					return 90.0;
				}
				return 270.0;
			}
			return Math.Atan2(y2 - y1, x2 - x1) * (180.0 / Math.PI);
		}

		public static Point3D ClampPointToLine(Point3D pointToClamp, Line lineToClampTo)
		{
			Point3D point3D = new Point3D();
			double x;
			double x2;
			if (lineToClampTo.Start.X <= lineToClampTo.End.X)
			{
				x = lineToClampTo.Start.X;
				x2 = lineToClampTo.End.X;
			}
			else
			{
				x = lineToClampTo.End.X;
				x2 = lineToClampTo.Start.X;
			}
			double y;
			double y2;
			if (lineToClampTo.Start.Y <= lineToClampTo.End.Y)
			{
				y = lineToClampTo.Start.Y;
				y2 = lineToClampTo.End.Y;
			}
			else
			{
				y = lineToClampTo.End.Y;
				y2 = lineToClampTo.Start.Y;
			}
			double z;
			double z2;
			if (lineToClampTo.Start.Z <= lineToClampTo.End.Z)
			{
				z = lineToClampTo.Start.Z;
				z2 = lineToClampTo.End.Z;
			}
			else
			{
				z = lineToClampTo.End.Z;
				z2 = lineToClampTo.Start.Z;
			}
			Point3D point3D2 = point3D;
			double x3;
			if (pointToClamp.X < x)
			{
				x3 = x;
			}
			else
			{
				x3 = ((pointToClamp.X > x2) ? x2 : pointToClamp.X);
			}
			point3D2.X = x3;
			Point3D point3D3 = point3D;
			double y3;
			if (pointToClamp.Y < y)
			{
				y3 = y;
			}
			else
			{
				y3 = ((pointToClamp.Y > y2) ? y2 : pointToClamp.Y);
			}
			point3D3.Y = y3;
			Point3D point3D4 = point3D;
			double z3;
			if (pointToClamp.Z < z)
			{
				z3 = z;
			}
			else
			{
				z3 = ((pointToClamp.Z > z2) ? z2 : pointToClamp.Z);
			}
			point3D4.Z = z3;
			return point3D;
		}

		private Line CreateParallelLine(Line target, double offset)
		{
			Line line = new Line();
			float num = target.getStart.X - target.getEnd.X;
			float num2 = target.getStart.Y - target.getEnd.Y;
			double num3 = Math.Sqrt(Math.Pow(num, 2.0) + Math.Pow(num2, 2.0));
			line.Start.X = (float)(target.Start.X - offset * (double)num2 / num3);
			line.End.X = (float)(target.End.X - offset * (double)num2 / num3);
			line.Start.Y = (float)(target.Start.Y + offset * (double)num / num3);
			line.End.Y = (float)(target.End.Y + offset * (double)num / num3);
			return line;
		}

		public PointF getTangentCircleOfTwoLines(Segment sgmnt1, Segment sgmnt2, double radius)
		{
			CreateParallelLine(sgmnt1.toLine(), radius);
			CreateParallelLine(sgmnt2.toLine(), 0.0 - radius);
			FindIntersection(sgmnt1.getStartPoint, sgmnt1.getEndPoint, sgmnt2.getStartPoint, sgmnt2.getEndPoint, out var _, out var _, out var _, out var _, out var _);
			return default;
		}

		public static Line distBetweenLines(Line l1, Line l2)
		{
			System.Windows.Media.Media3D.Vector3D vector = l1.Start.getVector();
			System.Windows.Media.Media3D.Vector3D vector2 = l1.End.getVector();
			System.Windows.Media.Media3D.Vector3D vector3 = l2.Start.getVector();
			System.Windows.Media.Media3D.Vector3D vector4 = l2.End.getVector();
			System.Windows.Media.Media3D.Vector3D vector3D = vector2 - vector;
			System.Windows.Media.Media3D.Vector3D vector3D2 = vector4 - vector3;
			double num = vector3D.X * vector3D2.X + vector3D.Y * vector3D2.Y + vector3D.Z * vector3D2.Z;
			double num2 = 0.0 - Math.Pow(vector3D.X, 2.0) - Math.Pow(vector3D.Y, 2.0) - Math.Pow(vector3D.Z, 2.0);
			double num3 = vector3D.X * vector3.X - vector3D.X * vector.X + vector3D.Y * vector3.Y - vector3D.Y * vector.Y + vector3D.Z * vector3.Z - vector3D.Z * vector.Z;
			double num4 = Math.Pow(vector3D2.X, 2.0) + Math.Pow(vector3D2.Y, 2.0) + Math.Pow(vector3D2.Z, 2.0);
			double num5 = 0.0 - vector3D.X * vector3D2.X - vector3D.Y * vector3D2.Y - vector3D.Z * vector3D2.Z;
			double num6 = vector3D2.X * vector3.X - vector3D2.X * vector.X + vector3D2.Y * vector3.Y - vector3D2.Y * vector2.Y + vector3D2.Z * vector3.Z - vector3D2.Z * vector.Z;
			double[,] array = new double[2, 3]
			{
				{
					num,
					num2,
					0.0 - num3
				},
				{
					num4,
					num5,
					0.0 - num6
				}
			};
			int num7 = array.GetUpperBound(0) + 1;
			for (int i = 0; i + 1 < num7; i++)
			{
				if (array[i, i] == 0.0)
				{
					int j;
					for (j = i + 1; j < num7 && array[j, i] == 0.0; j++)
					{
					}
					if (array[j, i] == 0.0)
					{
						return null;
					}
					double[] array2 = new double[num7 + 1];
					for (int k = 0; k < num7 + 1; k++)
					{
						array2[k] = array[j, k];
						array[j, k] = array[i, k];
						array[i, k] = array2[k];
					}
				}
			}
			for (int m = 0; m + 1 < num7; m++)
			{
				for (int n = m + 1; n < num7; n++)
				{
					double num8 = array[m, m];
					double num9 = array[n, m];
					for (int num10 = 0; num10 < num7 + 1; num10++)
					{
						array[n, num10] = array[n, num10] * num8 - array[m, num10] * num9;
					}
				}
			}
			for (int num11 = num7 - 1; num11 >= 0; num11--)
			{
				double num12 = array[num11, num11];
				if (num12 == 0.0)
				{
					return null;
				}
				for (int num13 = 0; num13 < num7 + 1; num13++)
				{
					array[num11, num13] /= num12;
				}
				for (int num14 = 0; num14 < num11; num14++)
				{
					array[num14, num7] -= array[num14, num11] * array[num11, num7];
					array[num14, num11] = 0.0;
				}
			}
			double num15 = array[0, 2];
			double num16 = array[1, 2];
			Point3D pointToClamp = new Point3D
			{
				X = vector.X + num16 * vector3D.X,
				Y = vector.Y + num16 * vector3D.Y,
				Z = vector.Z + num16 * vector3D.Z
			};
			Point3D pointToClamp2 = new Point3D
			{
				X = vector3.X + num15 * vector3D2.X,
				Y = vector3.Y + num15 * vector3D2.Y,
				Z = vector3.Z + num15 * vector3D2.Z
			};
			Point3D start = ClampPointToLine(pointToClamp, l1);
			Point3D end = ClampPointToLine(pointToClamp2, l2);
			return new Line
			{
				Start = start,
				End = end
			};
		}

		public static void FindCircle(PointF a, PointF b, PointF c, out PointF center, out float radius)
		{
			float num = (b.X + a.X) / 2f;
			float num2 = (b.Y + a.Y) / 2f;
			float num3 = b.X - a.X;
			float num4 = 0f - (b.Y - a.Y);
			float num5 = (c.X + b.X) / 2f;
			float num6 = (c.Y + b.Y) / 2f;
			float num7 = c.X - b.X;
			float num8 = 0f - (c.Y - b.Y);
			FindIntersection(new PointF(num, num2), new PointF(num + num4, num2 + num3), new PointF(num5, num6), new PointF(num5 + num8, num6 + num7), out var lines_intersect, out var _, out var intersection, out var _, out var _);
			if (!lines_intersect)
			{
				MessageBox.Show("The points are colinear");
				center = new PointF(0f, 0f);
				radius = 0f;
			}
			else
			{
				center = intersection;
				float num9 = center.X - a.X;
				float num10 = center.Y - a.Y;
				radius = (float)Math.Sqrt(num9 * num9 + num10 * num10);
			}
		}

		public static int FindLineCircleIntersections(float cx, float cy, float radius, PointF point1, PointF point2, out PointF intersection1, out PointF intersection2)
		{
			float num = point2.X - point1.X;
			float num2 = point2.Y - point1.Y;
			float num3 = num * num + num2 * num2;
			float num4 = 2f * (num * (point1.X - cx) + num2 * (point1.Y - cy));
			float num5 = (point1.X - cx) * (point1.X - cx) + (point1.Y - cy) * (point1.Y - cy) - radius * radius;
			float num6 = num4 * num4 - 4f * num3 * num5;
			if ((double)num3 <= 1E-07 || num6 < 0f)
			{
				intersection1 = default;
				intersection2 = default;
				return 0;
			}
			float num7;
			if (num6 == 0f)
			{
				num7 = (0f - num4) / (2f * num3);
				intersection1 = new PointF(point1.X + num7 * num, point1.Y + num7 * num2);
				intersection2 = new PointF(float.NaN, float.NaN);
				return 1;
			}
			num7 = (float)(((double)(0f - num4) + Math.Sqrt(num6)) / (double)(2f * num3));
			intersection2 = new PointF((float)Math.Round(point1.X + num7 * num, 3), (float)Math.Round(point1.Y + num7 * num2, 3));
			num7 = (float)(((double)(0f - num4) - Math.Sqrt(num6)) / (double)(2f * num3));
			intersection1 = new PointF((float)Math.Round(point1.X + num7 * num, 3), (float)Math.Round(point1.Y + num7 * num2, 3));
			return 2;
		}

		public static void FindIntersection(PointF p1, PointF p2, PointF p3, PointF p4, out bool lines_intersect, out bool segments_intersect, out PointF intersection, out PointF close_p1, out PointF close_p2)
		{
			float num = p2.X - p1.X;
			float num2 = p2.Y - p1.Y;
			float num3 = p4.X - p3.X;
			float num4 = p4.Y - p3.Y;
			float num5 = num2 * num3 - num * num4;
			float num6 = ((p1.X - p3.X) * num4 + (p3.Y - p1.Y) * num3) / num5;
			if (float.IsInfinity(num6))
			{
				lines_intersect = false;
				segments_intersect = false;
				intersection = new PointF(float.NaN, float.NaN);
				close_p1 = new PointF(float.NaN, float.NaN);
				close_p2 = new PointF(float.NaN, float.NaN);
				return;
			}
			lines_intersect = true;
			float num7 = ((p3.X - p1.X) * num2 + (p1.Y - p3.Y) * num) / (0f - num5);
			intersection = new PointF(p1.X + num * num6, p1.Y + num2 * num6);
			segments_intersect = num6 >= 0f && num6 <= 1f && num7 >= 0f && num7 <= 1f;
			if (num6 < 0f)
			{
				num6 = 0f;
			}
			else if (num6 > 1f)
			{
				num6 = 1f;
			}
			if (num7 < 0f)
			{
				num7 = 0f;
			}
			else if (num7 > 1f)
			{
				num7 = 1f;
			}
			close_p1 = new PointF(p1.X + num * num6, p1.Y + num2 * num6);
			close_p2 = new PointF(p3.X + num3 * num7, p3.Y + num4 * num7);
		}

		public static void createLine(List<PointF> listLinePts, out Line line, bool changeAngleDirection = false)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			for (int i = 0; i <= listLinePts.Count - 1; i++)
			{
				double num6 = listLinePts[i].X;
				num += num6;
				double num7 = listLinePts[i].Y;
				num2 += num7;
				double num8 = listLinePts[i].X * listLinePts[i].Y;
				num3 += num8;
				double num9 = Math.Pow(listLinePts[i].X, 2.0);
				num4 += num9;
				double num10 = Math.Pow(listLinePts[i].Y, 2.0);
				num5 += num10;
			}
			List<float> list = new List<float>();
			List<float> list2 = new List<float>();
			int num11 = 0;
			int num12 = 0;
			foreach (PointF listLinePt in listLinePts)
			{
				list.Add(listLinePt.X);
				list2.Add(listLinePt.Y);
			}
			double num13 = listLinePts.Count;
			double num14 = num * num2 - (double)listLinePts.Count * num3;
			double num15 = num13 * num5 - num13 * num4 - Math.Pow(num2, 2.0) + Math.Pow(num, 2.0);
			double num16;
			double value;
			if (!changeAngleDirection)
			{
				num16 = (0.0 - num15 - Math.Sqrt(Math.Pow(num15, 2.0) - 4.0 * num14 * (0.0 - num14))) / (2.0 * num14);
				value = Math.Atan(num16) * 180.0 / Math.PI;
				value = Math.Round(value, 3);
			}
			else
			{
				num16 = (0.0 - num15 + Math.Sqrt(Math.Pow(num15, 2.0) - 4.0 * num14 * (0.0 - num14))) / (2.0 * num14);
				value = Math.Atan(num16) * 180.0 / Math.PI;
				value = Math.Round(180.0 + value, 3);
			}
			double num17 = num2 / num13 - num16 * (num / num13);
			PointF pointF;
			PointF pointF2;
			if ((-45.0 < value && value <= 45.0) || (135.0 < value && value <= 225.0))
			{
				float item = list.Max();
				float item2 = list.Min();
				num11 = list.IndexOf(item);
				num12 = list.IndexOf(item2);
				double num18 = (double)listLinePts[num12].Y + (double)listLinePts[num12].X / num16;
				double num19 = num16 * (num18 - num17) / (Math.Pow(num16, 2.0) + 1.0);
				double num20 = num16 * num19 + num17;
				pointF = new PointF((float)num19, (float)num20);
				double num21 = (double)listLinePts[num11].Y + (double)listLinePts[num11].X / num16;
				double num22 = num16 * (num21 - num17) / (Math.Pow(num16, 2.0) + 1.0);
				double num23 = num16 * num22 + num17;
				pointF2 = new PointF((float)num22, (float)num23);
			}
			else
			{
				float item3 = list2.Max();
				float item4 = list2.Min();
				int index = list2.IndexOf(item3);
				int index2 = list2.IndexOf(item4);
				double num24 = (double)listLinePts[index2].Y + (double)listLinePts[index2].X / num16;
				double num25 = num16 * (num24 - num17) / (Math.Pow(num16, 2.0) + 1.0);
				double num26 = num16 * num25 + num17;
				pointF = new PointF((float)num25, (float)num26);
				double num27 = (double)listLinePts[index].Y + (double)listLinePts[index].X / num16;
				double num28 = num16 * (num27 - num17) / (Math.Pow(num16, 2.0) + 1.0);
				double num29 = num16 * num28 + num17;
				pointF2 = new PointF((float)num28, (float)num29);
				if (double.IsNaN(value))
				{
					float item = list.Max();
					float item2 = list.Min();
					num11 = list.IndexOf(item);
					num12 = list.IndexOf(item2);
					value = 0.0;
					pointF = new PointF(list[num12], list2[num12]);
					pointF2 = new PointF(list[num11], list2[num11]);
				}
				if (double.IsNaN(pointF.X) || double.IsNaN(pointF.Y))
				{
					item3 = list2.Max();
					item4 = list2.Min();
					index = list2.IndexOf(item3);
					index2 = list2.IndexOf(item4);
					value = 90.0;
					pointF = new PointF(list[index2], list2[index2]);
					pointF2 = new PointF(list[index], list2[index]);
				}
			}
			line = new Line();
			line.Start = new Point3D(pointF.X, pointF.Y, 0.0);
			line.End = new Point3D(pointF2.X, pointF2.Y, 0.0);
		}

		public static void createLine(List<MPoint> listLinePts, out Line line, bool changeAngleDirection = false)
		{
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			for (int i = 0; i <= listLinePts.Count - 1; i++)
			{
				double x = listLinePts[i].X;
				num += x;
				double y = listLinePts[i].Y;
				num2 += y;
				double num6 = listLinePts[i].X * listLinePts[i].Y;
				num3 += num6;
				double num7 = Math.Pow(listLinePts[i].X, 2.0);
				num4 += num7;
				double num8 = Math.Pow(listLinePts[i].Y, 2.0);
				num5 += num8;
			}
			List<float> list = new List<float>();
			List<float> list2 = new List<float>();
			int num9 = 0;
			int num10 = 0;
			foreach (MPoint listLinePt in listLinePts)
			{
				list.Add((float)listLinePt.X);
				list2.Add((float)listLinePt.Y);
			}
			double num11 = listLinePts.Count;
			double num12 = num * num2 - (double)listLinePts.Count * num3;
			double num13 = num11 * num5 - num11 * num4 - Math.Pow(num2, 2.0) + Math.Pow(num, 2.0);
			double num14;
			double value;
			if (!changeAngleDirection)
			{
				num14 = (0.0 - num13 - Math.Sqrt(Math.Pow(num13, 2.0) - 4.0 * num12 * (0.0 - num12))) / (2.0 * num12);
				value = Math.Atan(num14) * 180.0 / Math.PI;
				value = Math.Round(value, 3);
			}
			else
			{
				num14 = (0.0 - num13 + Math.Sqrt(Math.Pow(num13, 2.0) - 4.0 * num12 * (0.0 - num12))) / (2.0 * num12);
				value = Math.Atan(num14) * 180.0 / Math.PI;
				value = Math.Round(180.0 + value, 3);
			}
			double num15 = num2 / num11 - num14 * (num / num11);
			PointF pointF;
			PointF pointF2;
			if ((-45.0 < value && value <= 45.0) || (135.0 < value && value <= 225.0))
			{
				float item = list.Max();
				float item2 = list.Min();
				num9 = list.IndexOf(item);
				num10 = list.IndexOf(item2);
				double num16 = listLinePts[num10].Y + listLinePts[num10].X / num14;
				double num17 = num14 * (num16 - num15) / (Math.Pow(num14, 2.0) + 1.0);
				double num18 = num14 * num17 + num15;
				pointF = new PointF((float)num17, (float)num18);
				double num19 = listLinePts[num9].Y + listLinePts[num9].X / num14;
				double num20 = num14 * (num19 - num15) / (Math.Pow(num14, 2.0) + 1.0);
				double num21 = num14 * num20 + num15;
				pointF2 = new PointF((float)num20, (float)num21);
			}
			else
			{
				float item3 = list2.Max();
				float item4 = list2.Min();
				int index = list2.IndexOf(item3);
				int index2 = list2.IndexOf(item4);
				double num22 = listLinePts[index2].Y + listLinePts[index2].X / num14;
				double num23 = num14 * (num22 - num15) / (Math.Pow(num14, 2.0) + 1.0);
				double num24 = num14 * num23 + num15;
				pointF = new PointF((float)num23, (float)num24);
				double num25 = listLinePts[index].Y + listLinePts[index].X / num14;
				double num26 = num14 * (num25 - num15) / (Math.Pow(num14, 2.0) + 1.0);
				double num27 = num14 * num26 + num15;
				pointF2 = new PointF((float)num26, (float)num27);
				if (double.IsNaN(value))
				{
					float item = list.Max();
					float item2 = list.Min();
					num9 = list.IndexOf(item);
					num10 = list.IndexOf(item2);
					value = 0.0;
					pointF = new PointF(list[num10], list2[num10]);
					pointF2 = new PointF(list[num9], list2[num9]);
				}
				if (double.IsNaN(pointF.X) || double.IsNaN(pointF.Y))
				{
					item3 = list2.Max();
					item4 = list2.Min();
					index = list2.IndexOf(item3);
					index2 = list2.IndexOf(item4);
					value = 90.0;
					pointF = new PointF(list[index2], list2[index2]);
					pointF2 = new PointF(list[index], list2[index]);
				}
			}
			line = new Line();
			line.Start = new Point3D(pointF.X, pointF.Y, 0.0);
			line.End = new Point3D(pointF2.X, pointF2.Y, 0.0);
		}

		private static PointF Project(PointF linePoint1_, PointF linePoint2_, PointF toProject)
		{
			float x = linePoint1_.X;
			float y = linePoint1_.Y;
			float x2 = linePoint2_.X;
			float y2 = linePoint2_.Y;
			List<float> list = new List<float>();
			List<float> list2 = new List<float>();
			List<PointF> list3 = new List<PointF>();
			List<PointF> list4 = new List<PointF>();
			float num;
			float y3;
			if (x2 == x)
			{
				num = x;
				y3 = toProject.Y;
				list.Add(num);
				list2.Add(y3);
				list3.Add(new PointF(num, y3));
				list4.AddRange(list3);
				return new PointF(num, y3);
			}
			float num2 = (y2 - y) / (x2 - x);
			float num3 = y - num2 * x;
			num = (num2 * toProject.Y + toProject.X - num2 * num3) / (num2 * num2 + 1f);
			y3 = (num2 * num2 * toProject.Y + num2 * toProject.X + num3) / (num2 * num2 + 1f);
			list.Add(num);
			list2.Add(y3);
			list3.Add(new PointF(num, y3));
			return new PointF(num, y3);
		}

		public static float LineToPointDistanceIn3D(Line line, MCvPoint3D32f pt3D)
		{
			Vector3d v = new Vector3d(line.End.X - line.Start.X, line.End.Y - line.Start.Y, line.End.Z - line.Start.Z);
			return (float)(Vector3d.Cross(new Vector3d((double)pt3D.X - line.Start.X, (double)pt3D.Y - line.Start.Y, (double)pt3D.Z - line.Start.Z), v).Length / v.Length);
		}

		public static float SegmentToPointDistanceIn3D(Segment line, MCvPoint3D32f pt3D)
		{
			Vector3d v = new Vector3d(line.getEndPoint.X - line.getStartPoint.X, line.getEndPoint.Y - line.getStartPoint.Y, 0.0);
			return (float)(Vector3d.Cross(new Vector3d(pt3D.X - line.getStartPoint.X, pt3D.Y - line.getStartPoint.Y, pt3D.Z - 0f), v).Length / v.Length);
		}

		public static float SegmentToPointDistanceIn3D(GraphicModel.Segment line, MCvPoint3D32f pt3D)
		{
			Vector3d v = new Vector3d(line.getEndPoint.X - line.getStartPoint.X, line.getEndPoint.Y - line.getStartPoint.Y, 0.0);
			return (float)(Vector3d.Cross(new Vector3d(pt3D.X - line.getStartPoint.X, pt3D.Y - line.getStartPoint.Y, pt3D.Z - 0f), v).Length / v.Length);
		}

		public static double SegmentToSegmentDistance(Segment sgmnt1, Segment sgmnt2)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			PointF pointF = Project(sgmnt1.getStartPoint, sgmnt1.getEndPoint, sgmnt2.getCenterPoint);
			double num = Math.Pow(pointF.X - sgmnt2.getCenterPoint.X, 2.0);
			double num2 = Math.Pow(pointF.Y - sgmnt2.getCenterPoint.Y, 2.0);
			return (float)Math.Round(Math.Sqrt(num + num2), 3);
		}

		public static double SegmentToSegmentDistance(GraphicModel.Segment sgmnt1, GraphicModel.Segment sgmnt2)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			PointF pointF = Project(sgmnt1.getStartPoint, sgmnt1.getEndPoint, sgmnt2.getCenter());
			double num = Math.Pow(pointF.X - sgmnt2.getCenter().X, 2.0);
			double num2 = Math.Pow(pointF.Y - sgmnt2.getCenter().Y, 2.0);
			return (float)Math.Round(Math.Sqrt(num + num2), 3);
		}

		public static double SegmentToSegmentMaxDistance(Segment sgmnt1, Segment sgmnt2)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			double item = Math.Abs(sgmnt1.startPoint.Y - sgmnt2.startPoint.Y);
			double item2 = Math.Abs(sgmnt1.startPoint.Y - sgmnt2.endPoint.Y);
			double item3 = Math.Abs(sgmnt1.endPoint.Y - sgmnt2.startPoint.Y);
			double item4 = Math.Abs(sgmnt1.endPoint.Y - sgmnt2.endPoint.Y);
			return new List<double> { item, item2, item3, item4 }.Max();
		}

		public static double SegmentToSegmentMinDistance(Segment sgmnt1, Segment sgmnt2)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			double item = Math.Abs(sgmnt1.startPoint.Y - sgmnt2.startPoint.Y);
			double item2 = Math.Abs(sgmnt1.startPoint.Y - sgmnt2.endPoint.Y);
			double item3 = Math.Abs(sgmnt1.endPoint.Y - sgmnt2.startPoint.Y);
			double item4 = Math.Abs(sgmnt1.endPoint.Y - sgmnt2.endPoint.Y);
			return new List<double> { item, item2, item3, item4 }.Min();
		}

		public static double SegmentToSegmentFullAngle(Segment sgmnt1, Segment sgmnt2)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			return AngleBetweenLines(sgmnt1, sgmnt2);
		}

		public static double SegmentToSegmentFullAngle(GraphicModel.Segment sgmnt1, GraphicModel.Segment sgmnt2)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			return AngleBetweenLines(sgmnt1, sgmnt2);
		}

		public static double ConSegmentToConSegmentDistance(ConstructedSegment sgmnt1, ConstructedSegment sgmnt2, bool isChild = false)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			if (isChild && sgmnt1.listChildConSegments.Count > 0 && sgmnt2.listChildConSegments.Count > 0)
			{
				PointF pointF = Project(sgmnt1.listChildConSegments[0].Point1, sgmnt1.listChildConSegments[0].Point2, sgmnt2.getCenterPointOfChild());
				double num = Math.Pow(pointF.X - sgmnt2.getCenterPointOfChild().X, 2.0);
				double num2 = Math.Pow(pointF.Y - sgmnt2.getCenterPointOfChild().Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num + num2), 3);
			}
			if (sgmnt1.interPoint1 != null && sgmnt1.interPoint2 != null && sgmnt2.interPoint1 != null && sgmnt2.interPoint2 != null)
			{
				PointF pointF2 = Project(sgmnt1.interPoint1.point, sgmnt1.interPoint2.point, sgmnt2.getCenterPoint);
				double num3 = Math.Pow(pointF2.X - sgmnt2.getCenterPoint.X, 2.0);
				double num4 = Math.Pow(pointF2.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num3 + num4), 3);
			}
			if (sgmnt1.minMaxPoint1 != null && sgmnt1.minMaxPoint2 != null && sgmnt2.minMaxPoint1 != null && sgmnt2.minMaxPoint2 != null)
			{
				PointF pointF3 = Project(sgmnt1.minMaxPoint1.point, sgmnt1.minMaxPoint2.point, sgmnt2.getCenterPoint);
				double num5 = Math.Pow(pointF3.X - sgmnt2.getCenterPoint.X, 2.0);
				double num6 = Math.Pow(pointF3.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num5 + num6), 3);
			}
			if (sgmnt1.leftFallingEdgePoint1 != null && sgmnt1.leftFallingEdgePoint2 != null && sgmnt2.leftFallingEdgePoint1 != null && sgmnt2.leftFallingEdgePoint2 != null)
			{
				PointF pointF4 = Project(sgmnt1.leftFallingEdgePoint1.point, sgmnt1.leftFallingEdgePoint2.point, sgmnt2.getCenterPoint);
				double num7 = Math.Pow(pointF4.X - sgmnt2.getCenterPoint.X, 2.0);
				double num8 = Math.Pow(pointF4.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num7 + num8), 3);
			}
			if (sgmnt1.rightFallingEdgePoint1 != null && sgmnt1.rightFallingEdgePoint2 != null && sgmnt2.rightFallingEdgePoint1 != null && sgmnt2.rightFallingEdgePoint2 != null)
			{
				PointF pointF5 = Project(sgmnt1.rightFallingEdgePoint1.point, sgmnt1.rightFallingEdgePoint2.point, sgmnt2.getCenterPoint);
				double num9 = Math.Pow(pointF5.X - sgmnt2.getCenterPoint.X, 2.0);
				double num10 = Math.Pow(pointF5.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num9 + num10), 3);
			}
			if (sgmnt1.leftFallingEdgePoint1 != null && sgmnt1.leftFallingEdgePoint2 != null && sgmnt2.rightFallingEdgePoint1 != null && sgmnt2.rightFallingEdgePoint2 != null)
			{
				PointF pointF6 = Project(sgmnt1.leftFallingEdgePoint1.point, sgmnt1.leftFallingEdgePoint2.point, sgmnt2.getCenterPoint);
				double num11 = Math.Pow(pointF6.X - sgmnt2.getCenterPoint.X, 2.0);
				double num12 = Math.Pow(pointF6.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num11 + num12), 3);
			}
			if (sgmnt1.rightFallingEdgePoint1 != null && sgmnt1.rightFallingEdgePoint2 != null && sgmnt2.leftFallingEdgePoint1 != null && sgmnt2.leftFallingEdgePoint2 != null)
			{
				PointF pointF7 = Project(sgmnt1.rightFallingEdgePoint1.point, sgmnt1.rightFallingEdgePoint2.point, sgmnt2.getCenterPoint);
				double num13 = Math.Pow(pointF7.X - sgmnt2.getCenterPoint.X, 2.0);
				double num14 = Math.Pow(pointF7.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num13 + num14), 3);
			}
			if (sgmnt1.minMaxPoint1 != null && sgmnt1.minMaxPoint2 != null && sgmnt2.interPoint1 != null && sgmnt2.interPoint2 != null)
			{
				PointF pointF8 = Project(sgmnt1.minMaxPoint1.point, sgmnt1.minMaxPoint2.point, sgmnt2.getCenterPoint);
				double num15 = Math.Pow(pointF8.X - sgmnt2.getCenterPoint.X, 2.0);
				double num16 = Math.Pow(pointF8.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num15 + num16), 3);
			}
			if (sgmnt1.minMaxPoint1 != null && sgmnt1.minMaxPoint2 != null && sgmnt2.leftFallingEdgePoint1 != null && sgmnt2.leftFallingEdgePoint2 != null)
			{
				PointF pointF9 = Project(sgmnt1.minMaxPoint1.point, sgmnt1.minMaxPoint2.point, sgmnt2.getCenterPoint);
				double num17 = Math.Pow(pointF9.X - sgmnt2.getCenterPoint.X, 2.0);
				double num18 = Math.Pow(pointF9.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num17 + num18), 3);
			}
			if (sgmnt1.minMaxPoint1 != null && sgmnt1.minMaxPoint2 != null && sgmnt2.rightFallingEdgePoint1 != null && sgmnt2.rightFallingEdgePoint2 != null)
			{
				PointF pointF10 = Project(sgmnt1.minMaxPoint1.point, sgmnt1.minMaxPoint2.point, sgmnt2.getCenterPoint);
				double num19 = Math.Pow(pointF10.X - sgmnt2.getCenterPoint.X, 2.0);
				double num20 = Math.Pow(pointF10.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num19 + num20), 3);
			}
			if (sgmnt1.interPoint1 != null && sgmnt1.interPoint2 != null && sgmnt2.rightFallingEdgePoint1 != null && sgmnt2.rightFallingEdgePoint2 != null)
			{
				PointF pointF11 = Project(sgmnt1.interPoint1.point, sgmnt1.interPoint2.point, sgmnt2.getCenterPoint);
				double num21 = Math.Pow(pointF11.X - sgmnt2.getCenterPoint.X, 2.0);
				double num22 = Math.Pow(pointF11.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num21 + num22), 3);
			}
			if (sgmnt2.interPoint1 != null && sgmnt2.interPoint2 != null && sgmnt1.rightFallingEdgePoint1 != null && sgmnt1.rightFallingEdgePoint2 != null)
			{
				PointF pointF12 = Project(sgmnt1.rightFallingEdgePoint1.point, sgmnt1.rightFallingEdgePoint2.point, sgmnt2.getCenterPoint);
				double num23 = Math.Pow(pointF12.X - sgmnt2.getCenterPoint.X, 2.0);
				double num24 = Math.Pow(pointF12.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num23 + num24), 3);
			}
			if (sgmnt2.minMaxPoint1 != null && sgmnt2.minMaxPoint2 != null && sgmnt1.interPoint1 != null && sgmnt1.interPoint2 != null)
			{
				PointF pointF13 = Project(sgmnt1.interPoint1.point, sgmnt1.interPoint2.point, sgmnt2.getCenterPoint);
				double num25 = Math.Pow(pointF13.X - sgmnt2.getCenterPoint.X, 2.0);
				double num26 = Math.Pow(pointF13.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num25 + num26), 3);
			}
			if (sgmnt2.listChildConSegments.Count > 0 && sgmnt1.interPoint1 != null && sgmnt1.interPoint2 != null)
			{
				PointF pointF14 = Project(sgmnt1.interPoint1.point, sgmnt1.interPoint2.point, sgmnt2.getCenterPointOfChild());
				double num27 = Math.Pow(pointF14.X - sgmnt2.getCenterPoint.X, 2.0);
				double num28 = Math.Pow(pointF14.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num27 + num28), 3);
			}
			if (sgmnt2.listChildConSegments.Count > 0 && sgmnt1.leftFallingEdgePoint1 != null && sgmnt1.leftFallingEdgePoint2 != null)
			{
				PointF pointF15 = Project(sgmnt1.interPoint1.point, sgmnt1.interPoint2.point, sgmnt2.getCenterPointOfChild());
				double num29 = Math.Pow(pointF15.X - sgmnt2.getCenterPoint.X, 2.0);
				double num30 = Math.Pow(pointF15.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num29 + num30), 3);
			}
			if (sgmnt2.listChildConSegments.Count > 0 && sgmnt1.rightFallingEdgePoint1 != null && sgmnt1.rightFallingEdgePoint2 != null)
			{
				PointF pointF16 = Project(sgmnt1.interPoint1.point, sgmnt1.interPoint2.point, sgmnt2.getCenterPointOfChild());
				double num31 = Math.Pow(pointF16.X - sgmnt2.getCenterPoint.X, 2.0);
				double num32 = Math.Pow(pointF16.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num31 + num32), 3);
			}
			if (sgmnt2.interPoint1 != null && sgmnt2.interPoint2 != null && sgmnt1.listChildConSegments.Count > 0)
			{
				PointF pointF17 = Project(sgmnt1.listChildConSegments[0].Point1, sgmnt1.listChildConSegments[0].Point2, sgmnt2.getCenterPoint);
				double num33 = Math.Pow(pointF17.X - sgmnt2.getCenterPoint.X, 2.0);
				double num34 = Math.Pow(pointF17.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num33 + num34), 3);
			}
			if (sgmnt2.leftFallingEdgePoint1 != null && sgmnt2.leftFallingEdgePoint2 != null && sgmnt1.listChildConSegments.Count > 0)
			{
				PointF pointF18 = Project(sgmnt1.listChildConSegments[0].Point1, sgmnt1.listChildConSegments[0].Point2, sgmnt2.getCenterPoint);
				double num35 = Math.Pow(pointF18.X - sgmnt2.getCenterPoint.X, 2.0);
				double num36 = Math.Pow(pointF18.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num35 + num36), 3);
			}
			if (sgmnt2.rightFallingEdgePoint1 != null && sgmnt2.rightFallingEdgePoint2 != null && sgmnt1.listChildConSegments.Count > 0)
			{
				PointF pointF19 = Project(sgmnt1.listChildConSegments[0].Point1, sgmnt1.listChildConSegments[0].Point2, sgmnt2.getCenterPoint);
				double num37 = Math.Pow(pointF19.X - sgmnt2.getCenterPoint.X, 2.0);
				double num38 = Math.Pow(pointF19.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num37 + num38), 3);
			}
			if (sgmnt1.listChildConSegments.Count > 0 && sgmnt2.minMaxPoint1 != null && sgmnt2.minMaxPoint2 != null)
			{
				PointF pointF20 = Project(sgmnt1.listChildConSegments[0].Point1, sgmnt1.listChildConSegments[0].Point2, sgmnt2.getCenterPoint);
				double num39 = Math.Pow(pointF20.X - sgmnt2.getCenterPoint.X, 2.0);
				double num40 = Math.Pow(pointF20.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num39 + num40), 3);
			}
			if (sgmnt1.minMaxPoint1 != null && sgmnt1.minMaxPoint2 != null && sgmnt2.listChildConSegments.Count > 0)
			{
				PointF pointF21 = Project(sgmnt2.listChildConSegments[0].Point1, sgmnt2.listChildConSegments[0].Point2, sgmnt1.getCenterPoint);
				double num41 = Math.Pow(pointF21.X - sgmnt2.getCenterPoint.X, 2.0);
				double num42 = Math.Pow(pointF21.Y - sgmnt2.getCenterPoint.Y, 2.0);
				return (float)Math.Round(Math.Sqrt(num41 + num42), 3);
			}
			return 0.0;
		}

		public static double ConSegmentToSegmentDistance(ConstructedSegment sgmnt1, Segment sgmnt2, bool isChild = false)
		{
			if (sgmnt1 == null)
			{
				return 0.0;
			}
			if (sgmnt2 == null)
			{
				return 0.0;
			}
			double num = 0.0;
			double num2 = 0.0;
			if (isChild)
			{
				if (sgmnt1.listChildConSegments.Count > 0)
				{
					PointF pointF = Project(sgmnt1.listChildConSegments[0].Point1, sgmnt1.listChildConSegments[0].Point2, sgmnt2.getCenterPoint);
					num = Math.Pow(pointF.X - sgmnt2.getCenterPoint.X, 2.0);
					num2 = Math.Pow(pointF.Y - sgmnt2.getCenterPoint.Y, 2.0);
				}
			}
			else if (sgmnt1.interPoint1 != null && sgmnt1.interPoint2 != null)
			{
				PointF pointF2 = Project(sgmnt1.interPoint1.point, sgmnt1.interPoint2.point, sgmnt2.getCenterPoint);
				num = Math.Pow(pointF2.X - sgmnt2.getCenterPoint.X, 2.0);
				num2 = Math.Pow(pointF2.Y - sgmnt2.getCenterPoint.Y, 2.0);
			}
			else if (sgmnt1.minMaxPoint1 != null && sgmnt1.minMaxPoint2 != null)
			{
				PointF pointF3 = Project(sgmnt1.minMaxPoint1.point, sgmnt1.minMaxPoint2.point, sgmnt2.getCenterPoint);
				num = Math.Pow(pointF3.X - sgmnt2.getCenterPoint.X, 2.0);
				num2 = Math.Pow(pointF3.Y - sgmnt2.getCenterPoint.Y, 2.0);
			}
			else if (sgmnt1.leftFallingEdgePoint1 != null && sgmnt1.leftFallingEdgePoint2 != null)
			{
				PointF pointF4 = Project(sgmnt1.leftFallingEdgePoint1.point, sgmnt1.leftFallingEdgePoint2.point, sgmnt2.getCenterPoint);
				num = Math.Pow(pointF4.X - sgmnt2.getCenterPoint.X, 2.0);
				num2 = Math.Pow(pointF4.Y - sgmnt2.getCenterPoint.Y, 2.0);
			}
			else if (sgmnt1.rightFallingEdgePoint1 != null && sgmnt1.rightFallingEdgePoint2 != null)
			{
				PointF pointF5 = Project(sgmnt1.rightFallingEdgePoint1.point, sgmnt1.rightFallingEdgePoint2.point, sgmnt2.getCenterPoint);
				num = Math.Pow(pointF5.X - sgmnt2.getCenterPoint.X, 2.0);
				num2 = Math.Pow(pointF5.Y - sgmnt2.getCenterPoint.Y, 2.0);
			}
			return (float)Math.Round(Math.Sqrt(num + num2), 3);
		}

		public static double SegmentToCircleDistance(ConstructedSegment sgmnt, Circle circle, bool isChild = false)
		{
			double result = 0.0;
			if (isChild && sgmnt.listChildConSegments.Count > 0)
			{
				return SegmentToPointDistanceIn3D(new Segment(sgmnt.listChildConSegments[0].Point1, sgmnt.listChildConSegments[0].Point2), new MCvPoint3D32f(circle.centerPoint.X, circle.centerPoint.Y, 0f));
			}
			if (sgmnt.interPoint1 != null && sgmnt.interPoint2 != null)
			{
				return SegmentToPointDistanceIn3D(new Segment(sgmnt.interPoint1.point, sgmnt.interPoint2.point), new MCvPoint3D32f(circle.centerPoint.X, circle.centerPoint.Y, 0f));
			}
			if (sgmnt.minMaxPoint1 != null && sgmnt.minMaxPoint2 != null)
			{
				return SegmentToPointDistanceIn3D(new Segment(sgmnt.minMaxPoint1.point, sgmnt.minMaxPoint2.point), new MCvPoint3D32f(circle.centerPoint.X, circle.centerPoint.Y, 0f));
			}
			if (sgmnt.leftFallingEdgePoint1 != null && sgmnt.leftFallingEdgePoint2 != null)
			{
				return SegmentToPointDistanceIn3D(new Segment(sgmnt.leftFallingEdgePoint1.point, sgmnt.leftFallingEdgePoint2.point), new MCvPoint3D32f(circle.centerPoint.X, circle.centerPoint.Y, 0f));
			}
			if (sgmnt.rightFallingEdgePoint1 != null && sgmnt.rightFallingEdgePoint2 != null)
			{
				return SegmentToPointDistanceIn3D(new Segment(sgmnt.rightFallingEdgePoint1.point, sgmnt.rightFallingEdgePoint2.point), new MCvPoint3D32f(circle.centerPoint.X, circle.centerPoint.Y, 0f));
			}
			return result;
		}

		public static double SegmentToCircleDistance(Segment sgmnt, Circle circle)
		{
			return SegmentToPointDistanceIn3D(sgmnt, new MCvPoint3D32f(circle.centerPoint.X, circle.centerPoint.Y, 0f));
		}

		public static double CircleToCircleDistance(Circle circle1, Circle circle2)
		{
			return Math.Abs(circle1.centerPoint.X - circle2.centerPoint.X);
		}

		public static double SegmentToIntersectionPoint(Segment sgmnt, IntersectionPoint intPoint)
		{
			return SegmentToPointDistanceIn3D(sgmnt, new MCvPoint3D32f(intPoint.point.X, intPoint.point.Y, 0f));
		}

		public static double SegmentToIntersectionPoint(GraphicModel.Segment sgmnt, GraphicModel.Intersection intPoint)
		{
			return SegmentToPointDistanceIn3D(sgmnt, new MCvPoint3D32f((float)intPoint.x, (float)intPoint.y, 0f));
		}

		public static Circle createCircle(List<PointF> listCirclePts)
		{
			float num = 0f;
			PointF pointF = default;
			for (int i = 0; i < listCirclePts.Count; i++)
			{
				if (listCirclePts[i].X == 0f || listCirclePts[i].Y == 0f)
				{
					listCirclePts.RemoveAt(i);
					i = -1;
				}
			}
			if (listCirclePts.Count > 2)
			{
				double num2 = 0.0;
				double num3 = 0.0;
				double num4 = 0.0;
				double num5 = 0.0;
				double num6 = 0.0;
				double num7 = 0.0;
				double num8 = 0.0;
				double num9 = 0.0;
				double num10 = 0.0;
				double num11 = 0.0;
				double num12 = 0.0;
				double num13 = 0.0;
				for (int j = 0; j <= listCirclePts.Count - 1; j++)
				{
					double num14 = Math.Pow(listCirclePts[j].X, 2.0);
					num2 += num14;
					double num15 = listCirclePts[j].X * listCirclePts[j].Y;
					num3 += num15;
					double num16 = listCirclePts[j].X;
					num4 += num16;
					num5 = num3;
					double num17 = Math.Pow(listCirclePts[j].Y, 2.0);
					num6 += num17;
					double num18 = listCirclePts[j].Y;
					num7 += num18;
					num8 = num4;
					num9 = num7;
					num10 = listCirclePts.Count;
					double num19 = (double)listCirclePts[j].X * (Math.Pow(listCirclePts[j].X, 2.0) + Math.Pow(listCirclePts[j].Y, 2.0));
					num11 += num19;
					double num20 = (double)listCirclePts[j].Y * (Math.Pow(listCirclePts[j].X, 2.0) + Math.Pow(listCirclePts[j].Y, 2.0));
					num12 += num20;
					double num21 = Math.Pow(listCirclePts[j].X, 2.0) + Math.Pow(listCirclePts[j].Y, 2.0);
					num13 += num21;
				}
				double num22 = 1.0 / (num2 * (num6 * num10 - num7 * num9) - num3 * (num5 * num10 - num7 * num8) + num4 * (num5 * num9 - num6 * num8));
				double num23 = (num6 * num10 - num7 * num9) * num22;
				double num24 = (num4 * num9 - num3 * num10) * num22;
				double num25 = (num3 * num7 - num4 * num6) * num22;
				double num26 = (num7 * num8 - num5 * num10) * num22;
				double num27 = (num2 * num10 - num4 * num8) * num22;
				double num28 = (num4 * num5 - num2 * num7) * num22;
				double num29 = (num5 * num9 - num6 * num8) * num22;
				double num30 = (num3 * num8 - num2 * num9) * num22;
				double num31 = (num2 * num6 - num3 * num5) * num22;
				double num32 = num23 * num11 + num24 * num12 + num25 * num13;
				double num33 = num26 * num11 + num27 * num12 + num28 * num13;
				double num34 = num29 * num11 + num30 * num12 + num31 * num13;
				double num35 = Math.Round(num32 / 2.0, 3);
				double num36 = Math.Round(num33 / 2.0, 3);
				double value = Math.Sqrt(4.0 * num34 + num32 * num32 + num33 * num33) / 2.0;
				pointF = new PointF((float)num35, (float)num36);
				num = (float)Math.Round(value, 3);
			}
			_ = pointF.X;
			_ = pointF.Y;
			_ = pointF.X;
			_ = pointF.Y;
			_ = pointF.X;
			_ = pointF.Y;
			_ = pointF.X;
			_ = pointF.Y;
			return new Circle
			{
				centerPoint = 
				{
					X = pointF.X,
					Y = pointF.Y
				},
				radius = num
			};
		}

		public static Circle CreateTangentCircleOverTwoLines(GraphicModel.Segment sgmnt_1, GraphicModel.Segment sgmnt_2, out GraphicModel.Segment tanSegment)
		{
			tanSegment = new GraphicModel.Segment();
			FindIntersection(sgmnt_1.getStartPoint, sgmnt_1.getEndPoint, sgmnt_2.getStartPoint, sgmnt_2.getEndPoint, out var lines_intersect, out var segments_intersect, out var intersection, out var _, out var _);
			if (lines_intersect | segments_intersect)
			{
				double num = AngleBetweenLines(sgmnt_1, sgmnt_2) / 2.0;
				double num2 = Math.Cos(num * 0.0174532925) * 5.405;
				double num3 = num2 / Math.Tan(num * 0.0174532925);
				double num4 = Math.Sin(num * 0.0174532925) * 5.405;
				Circle result = new Circle
				{
					radius = 5.405,
					centerPoint = new PointF(intersection.X, (float)((double)intersection.Y - num3 - num4))
				};
				tanSegment.start_x = (float)((double)intersection.X + num2);
				tanSegment.start_y = (float)((double)intersection.Y - num3);
				tanSegment.end_x = (float)((double)intersection.X - num2);
				tanSegment.end_y = (float)((double)intersection.Y - num3);
				return result;
			}
			return null;
		}

		public static Arc CreateArc(List<PointF> listPoints)
		{
			Arc arc = new Arc();
			Circle circle = createCircle(listPoints);
			List<double> list = new List<double>();
			foreach (PointF listPoint in listPoints)
			{
				double num = Math.Atan2(listPoint.Y - circle.centerPoint.Y, listPoint.X - circle.centerPoint.X);
				num = ((num >= 0.0) ? num : (Math.PI * 2.0 + num));
				list.Add(num);
			}
			float num2 = Convert.ToSingle(list.Min() * 180.0 / Math.PI);
			float num3 = Convert.ToSingle(list.Max() * 180.0 / Math.PI);
			if (num3 < 360f && num3 > 270f && num2 > 0f && num2 < 90f)
			{
				list.Clear();
				foreach (PointF listPoint2 in listPoints)
				{
					double item = Math.Atan2(listPoint2.Y - circle.centerPoint.Y, listPoint2.X - circle.centerPoint.X);
					list.Add(item);
				}
				num2 = Convert.ToSingle(list.Min() * 180.0 / Math.PI);
				num3 = Convert.ToSingle(list.Max() * 180.0 / Math.PI);
			}
			arc.startAngle = num2;
			arc.endAngle = num3;
			arc.centerPoint = circle.centerPoint;
			arc.Radius = circle.radius;
			return arc;
		}

		public static double PointToPointDistance3D(SiLite.Point3D pnt1, SiLite.Point3D pnt2)
		{
			double x = pnt1.x;
			double y = pnt1.y;
			double z = pnt1.z;
			double x2 = pnt2.x;
			double y2 = pnt2.y;
			double z2 = pnt2.z;
			return Math.Sqrt(Math.Pow(x2 - x, 2.0) + Math.Pow(y2 - y, 2.0) + Math.Pow(z2 - z, 2.0));
		}

		public static double PointToPointDistance(PointF pnt1, PointF pnt2)
		{
			return Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
		}

		public static double PointToPointDistance(MinMaxPoint pnt1, MinMaxPoint pnt2)
		{
			return Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
		}

		public static double PointToPointDistance(LeftFallingEdgePoint pnt1, LeftFallingEdgePoint pnt2)
		{
			return Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
		}

		public static double PointToPointDistance(RightFallingEdgePoint pnt1, RightFallingEdgePoint pnt2)
		{
			return Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
		}

		public static double PointToPointDistanceOnAxis(MinMaxPoint pnt1, MinMaxPoint pnt2, double refAngle = 0.0)
		{
			double result = Math.Abs(pnt1.Y - pnt2.Y);
			Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
			return result;
		}

		public static double PointToPointDistanceOnAxis(LeftFallingEdgePoint pnt1, LeftFallingEdgePoint pnt2, double refAngle = 0.0)
		{
			double result = Math.Abs(pnt1.Y - pnt2.Y);
			Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
			return result;
		}

		public static double PointToPointDistanceOnAxis(RightFallingEdgePoint pnt1, RightFallingEdgePoint pnt2, double refAngle = 0.0)
		{
			double result = Math.Abs(pnt1.Y - pnt2.Y);
			Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
			return result;
		}

		public static double PointToPointDistanceOnAxis(PointF pnt1, PointF pnt2, double refAngle = 0.0)
		{
			double result = Math.Abs(pnt1.Y - pnt2.Y);
			Math.Sqrt(Math.Pow(pnt2.X - pnt1.X, 2.0) + Math.Pow(pnt2.Y - pnt1.Y, 2.0));
			return result;
		}

		public static double DistanceCircleToCircle(Circle c1, Circle c2, CircleDistanceTypeEnum type)
		{
			double result = 0.0;
			switch (type)
			{
			case CircleDistanceTypeEnum.Min:
				result = PointToPointDistanceOnAxis(c1.centerPoint, c2.centerPoint) - c1.radius - c2.radius;
				break;
			case CircleDistanceTypeEnum.Max:
				result = PointToPointDistanceOnAxis(c1.centerPoint, c2.centerPoint) + c1.radius + c2.radius;
				break;
			case CircleDistanceTypeEnum.Average:
				result = PointToPointDistanceOnAxis(c1.centerPoint, c2.centerPoint);
				break;
			}
			return result;
		}

		public static double SegmentToCircleAverageDistance(Segment sgmnt, Circle circle)
		{
			return SegmentToPointDistanceIn3D(sgmnt, new MCvPoint3D32f(circle.centerPoint.X, circle.centerPoint.Y, 0f));
		}

		public static double DistanceArcToArc(Arc c1, Arc c2, CircleDistanceTypeEnum type)
		{
			double result = 0.0;
			switch (type)
			{
			case CircleDistanceTypeEnum.Min:
				result = PointToPointDistance(c1.centerPoint, c2.centerPoint) - c1.Radius - c2.Radius;
				break;
			case CircleDistanceTypeEnum.Max:
				result = PointToPointDistance(c1.centerPoint, c2.centerPoint) + c1.Radius + c2.Radius;
				break;
			case CircleDistanceTypeEnum.Average:
				result = PointToPointDistance(c1.centerPoint, c2.centerPoint);
				break;
			}
			return result;
		}
	}
}
