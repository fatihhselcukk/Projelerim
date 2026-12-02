using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using MathNet.Spatial.Euclidean;

namespace SiLite
{
	[Serializable]
	public class GraphicModel
	{
		[Serializable]
		public class ModelInfo
		{
			public List<Point> points = new List<Point>();

			public List<Segment> segments = new List<Segment>();

			public List<Circle> circles = new List<Circle>();

			public List<Arc> arcs = new List<Arc>();

			public List<Intersection> intersections = new List<Intersection>();

			public List<Axis> axises = new List<Axis>();

			public ModelInfo()
			{
				graphicModel.modelInfo = this;
			}
		}

		[Serializable]
		public class Point
		{
			public enum PointTypeEnum
			{
				MinPoint,
				MaxPoint,
				RisingEdge,
				FallingEdge,
				AverageZ,
				NoPoint
			}

			public static int id;

			public double x;

			public double y;

			private double rectSize = 8.0;

			public PointTypeEnum pointType;

			public PointsToRegression pntsToRegression;

			public PointF[] edgePoints;

			public int getId => id;

			public PointF getPoint => new PointF((float)x, (float)y);

			public RectangleF getRect => new RectangleF((float)(x * (double)scale - rectSize), (float)(y * (double)scale - rectSize), (float)rectSize * 2f, (float)rectSize * 2f);

			public Point()
			{
				id++;
			}
		}

		[Serializable]
		public class Axis
		{
			public enum AxisTypeEnum
			{
				Segment,
				Segment_Segment,
				Segment_Circle,
				Segment_Arc,
				Circle_Circle,
				Segment_Intersection,
				Intersection_Intersection,
				Intersection_Circle
			}

			public static int id;

			public float start_x;

			public float start_y;

			public float end_x;

			public float end_y;

			public Intersection[] intersections;

			public Segment[] segments;

			public Arc[] arcs;

			public Circle[] circles;

			public AxisTypeEnum axisType;

			public int getId => id;

			public PointF getStartPoint => new PointF(start_x, start_y);

			public PointF getEndPoint => new PointF(end_x, end_y);

			public double getAngle => Math3D.GetAngleOfLineAtan2(start_x, start_y, end_x, end_y);

			public Axis()
			{
				id++;
			}

			public PointF getCenter()
			{
				Point2D point2D = Point2D.Centroid(new Point2D(start_x, start_y), new Point2D(end_x, end_y));
				return new PointF((float)point2D.X, (float)point2D.Y);
			}

			public void CopyTo(ref Axis axis)
			{
				axis.start_x = start_x;
				axis.start_y = start_y;
				axis.end_x = end_x;
				axis.end_y = end_y;
				axis.axisType = axisType;
				axis.intersections = intersections;
				axis.segments = segments;
				axis.arcs = arcs;
				axis.circles = circles;
			}

			public void FindAxis()
			{
				switch (axisType)
				{
				case AxisTypeEnum.Segment:
				{
					Segment segment2 = segments[0];
					start_x = segment2.start_x;
					start_y = segment2.start_y;
					end_x = segment2.end_x;
					end_y = segment2.end_y;
					break;
				}
				case AxisTypeEnum.Segment_Segment:
				{
					Segment obj = segments[0];
					PointF[] source = Enumerable.Concat(second: segments[1].edgePoints, first: obj.edgePoints).ToArray();
					Math3D.Line line = new Math3D.Line();
					Math3D.createLine(source.ToList(), out line);
					start_x = (float)line.Start.X;
					start_y = (float)line.Start.Y;
					end_x = (float)line.End.X;
					end_y = (float)line.End.Y;
					break;
				}
				case AxisTypeEnum.Segment_Circle:
				{
					Segment segment = segments[0];
					Circle circle = circles[0];
					start_x = (float)circle.center_x;
					start_y = (float)circle.center_y;
					end_x = segment.getCenter().X;
					end_y = segment.getCenter().Y;
					break;
				}
				case AxisTypeEnum.Intersection_Intersection:
				{
					Intersection intersection = intersections[0];
					Intersection intersection2 = intersections[1];
					start_x = (float)intersection.x;
					start_y = (float)intersection.y;
					end_x = (float)intersection2.x;
					end_y = (float)intersection2.y;
					break;
				}
				case AxisTypeEnum.Segment_Arc:
				case AxisTypeEnum.Circle_Circle:
				case AxisTypeEnum.Segment_Intersection:
				case AxisTypeEnum.Intersection_Circle:
					break;
				}
			}
		}

		[Serializable]
		public class Segment
		{
			public enum SegmentTypeEnum
			{
				Intersection_Intersection,
				PointToPoint,
				PointToCircle,
				PointToArc,
				Intersection_Circle,
				Intersection_Arc,
				Circle_Circle,
				Circle_Arc,
				Arc_Arc,
				Segment_Segment,
				From_Regression,
				BisectorFromSegments
			}

			public static int id;

			public float start_x;

			public float start_y;

			public float end_x;

			public float end_y;

			public PointF[] edgePoints;

			public Intersection[] intersections;

			public Segment[] segments;

			public Arc[] arcs;

			public Circle[] circles;

			public Point[] points;

			public SegmentTypeEnum segmentType;

			public PointsToRegression pntsToRegression;

			public int getId => id;

			public PointF getStartPoint => new PointF(start_x, start_y);

			public PointF getEndPoint => new PointF(end_x, end_y);

			public Segment()
			{
				id++;
			}

			public PointF getCenter()
			{
				Point2D point2D = Point2D.Centroid(new Point2D(start_x, start_y), new Point2D(end_x, end_y));
				return new PointF((float)point2D.X, (float)point2D.Y);
			}

			public void CopyTo(Segment segment)
			{
				start_x = segment.start_x;
				start_y = segment.start_y;
				end_x = segment.end_x;
				end_y = segment.end_y;
			}

			public void FindSegment()
			{
				if (segmentType == SegmentTypeEnum.Intersection_Intersection)
				{
					Intersection intersection = intersections[0];
					Intersection intersection2 = intersections[1];
					start_x = (float)intersection.x;
					start_y = (float)intersection.y;
					end_x = (float)intersection2.x;
					end_y = (float)intersection2.y;
				}
				else if (segmentType == SegmentTypeEnum.Segment_Segment)
				{
					Segment obj = segments[0];
					PointF[] source = Enumerable.Concat(second: segments[1].edgePoints, first: obj.edgePoints).ToArray();
					Math3D.Line line = new Math3D.Line();
					Math3D.createLine(source.ToList(), out line);
					start_x = (float)line.Start.X;
					start_y = (float)line.Start.Y;
					end_x = (float)line.End.X;
					end_y = (float)line.End.Y;
					edgePoints = source;
				}
				else if (segmentType == SegmentTypeEnum.BisectorFromSegments)
				{
					Segment sgmnt = segments[0];
					Segment sgmnt2 = segments[1];
					Segment segment = Math3D.BisectorFromTwoSegments(sgmnt, sgmnt2).toGraphicSegment();
					start_x = segment.start_x;
					start_y = segment.start_y;
					end_x = segment.end_x;
					end_y = segment.end_y;
				}
				else if (segmentType == SegmentTypeEnum.PointToPoint)
				{
					Point point = points[0];
					Point point2 = points[1];
					start_x = (float)point.x;
					start_y = (float)point.y;
					end_x = (float)point2.x;
					end_y = (float)point2.y;
				}
			}
		}

		[Serializable]
		public class Circle
		{
			public enum CircleTypeEnum
			{
				Arc,
				Arc_Arc,
				Quad_Arc,
				From_Regression,
				TangentFromTwoLines
			}

			public static int id;

			public double center_x;

			public double center_y;

			public double radius;

			public Arc[] arcs;

			public Segment[] segments;

			public Segment tangentSegment;

			public PointF[] edgePoints;

			public CircleTypeEnum circleType;

			public PointsToRegression pntsToRegression;

			public int getId => id;

			public PointF getCenterPoint => new PointF((float)center_x, (float)center_y);

			public Circle()
			{
				id++;
			}

			public void FindCircle()
			{
				if (circleType == CircleTypeEnum.Arc_Arc)
				{
					Arc obj = arcs[0];
					Math3D.Circle circle = Math3D.createCircle(Enumerable.Concat(second: arcs[1].edgePoints, first: obj.edgePoints).ToArray().ToList());
					center_x = circle.centerPoint.X;
					center_y = circle.centerPoint.Y;
					radius = circle.radius;
				}
				else if (circleType == CircleTypeEnum.Arc)
				{
					Math3D.Circle circle2 = Math3D.createCircle(arcs[0].edgePoints.ToList());
					center_x = circle2.centerPoint.X;
					center_y = circle2.centerPoint.Y;
					radius = circle2.radius;
				}
				else if (circleType == CircleTypeEnum.Quad_Arc)
				{
					Arc obj2 = arcs[0];
					Arc arc = arcs[1];
					Arc arc2 = arcs[2];
					Math3D.Circle circle3 = Math3D.createCircle(Enumerable.Concat(second: arcs[3].edgePoints, first: obj2.edgePoints.Concat(arc.edgePoints).Concat(arc2.edgePoints)).ToArray().ToList());
					center_x = circle3.centerPoint.X;
					center_y = circle3.centerPoint.Y;
					radius = circle3.radius;
				}
				else if (circleType == CircleTypeEnum.TangentFromTwoLines)
				{
					Segment sgmnt_ = segments[0];
					Segment sgmnt_2 = segments[1];
					Math3D.Circle circle4 = Math3D.CreateTangentCircleOverTwoLines(sgmnt_, sgmnt_2, out var tanSegment);
					center_x = circle4.centerPoint.X;
					center_y = circle4.centerPoint.Y;
					radius = circle4.radius;
					tangentSegment.start_x = tanSegment.start_x;
					tangentSegment.start_y = tanSegment.start_y;
					tangentSegment.end_x = tanSegment.end_x;
					tangentSegment.end_y = tanSegment.end_y;
				}
			}
		}

		[Serializable]
		public class Arc
		{
			public static int id;

			public double center_x;

			public double center_y;

			public double radius;

			public double angle_start;

			public double angle_end;

			public PointF[] edgePoints;

			public PointsToRegression pntsToRegression;

			public int getId => id;

			public PointF GetCenterPoint => new PointF((float)center_x, (float)center_y);

			public Arc()
			{
				id++;
			}
		}

		[Serializable]
		public class Intersection
		{
			public enum IntersectionTypeEnum
			{
				Segment_Segment,
				Segment_Circle,
				Circle_Segment,
				Segment_Arc,
				Circle_Circle,
				Arc_Arc
			}

			public static int id;

			public double x;

			public double y;

			private double rectSize = 8.0;

			public IntersectionTypeEnum intersectionType;

			public Segment[] segments;

			public Circle[] circles;

			public Arc[] arcs;

			public PointF getPoint => new PointF((float)x, (float)y);

			public RectangleF getRect => new RectangleF((float)(x * (double)scale - rectSize), (float)(y * (double)scale - rectSize), (float)rectSize * 2f, (float)rectSize * 2f);

			public int getId => id;

			public Intersection()
			{
				id++;
			}

			public bool FindIntersection()
			{
				bool result = false;
				if (intersectionType == IntersectionTypeEnum.Segment_Segment)
				{
					Segment segment = segments[0];
					Segment segment2 = segments[1];
					PointF intersection = default;
					Math3D.FindIntersection(segment.getStartPoint, segment.getEndPoint, segment2.getStartPoint, segment2.getEndPoint, out var lines_intersect, out var segments_intersect, out intersection, out var _, out var _);
					if (lines_intersect | segments_intersect)
					{
						result = true;
						x = intersection.X;
						y = intersection.Y;
					}
					else
					{
						result = false;
					}
					return result;
				}
				if (intersectionType == IntersectionTypeEnum.Segment_Circle)
				{
					Circle circle = circles[0];
					Segment segment3 = segments[0];
					Math3D.FindLineCircleIntersections((float)circle.center_x, (float)circle.center_y, (float)circle.radius, segment3.getStartPoint, segment3.getEndPoint, out var intersection2, out var _);
					result = true;
					x = intersection2.X;
					y = intersection2.Y;
					return result;
				}
				if (intersectionType == IntersectionTypeEnum.Circle_Segment)
				{
					Circle circle2 = circles[0];
					Segment segment4 = segments[0];
					Math3D.FindLineCircleIntersections((float)circle2.center_x, (float)circle2.center_y, (float)circle2.radius, segment4.getStartPoint, segment4.getEndPoint, out var _, out var intersection5);
					result = true;
					x = intersection5.X;
					y = intersection5.Y;
					return result;
				}
				if (intersectionType == IntersectionTypeEnum.Segment_Arc)
				{
					Segment segment5 = segments[0];
					Arc arc = arcs[0];
					Math3D.FindLineCircleIntersections((float)arc.center_x, (float)arc.center_y, (float)arc.radius, segment5.getStartPoint, segment5.getEndPoint, out var intersection6, out var _);
					result = true;
					x = intersection6.X;
					y = intersection6.Y;
					return result;
				}
				return result;
			}
		}

		public static GraphicModel graphicModel;

		public ModelInfo modelInfo;

		private int pBoxWidth;

		private int pBoxHeight;

		private int imgWidth;

		private int imgHeight;

		private static float scale;

		public static float offsetX = 0f;

		public static float offsetY = 0f;

		public static float panOffsetX = 0f;

		public static float panOffsetY = 0f;

		public static float zoomScale = 1f;

		private System.Drawing.Point panStartLocation;

		public static bool panOn;

		private Graphics graphics;

		private Bitmap bmpModel;

		public List<object> listSelectedTypes = new List<object>();

		private List<object> onGeometry = new List<object>();

		public object selectedGeometry;

		public static bool isCntrlPressed;

		public enumSelectionFilter selectionFilter;

		private bool notOnGeomtry = true;

		public Bitmap getBitmap => bmpModel;

		public GraphicModel()
		{
			imgWidth = 3072;
			imgHeight = 2048;
			pBoxWidth = 702;
			pBoxHeight = 468;
			Config.SaveConfigurations();
			bmpModel = new Bitmap(pBoxWidth, pBoxHeight);
			graphics = Graphics.FromImage(bmpModel);
			scale = (float)bmpModel.Width / (float)Config.conf.maxXValueInWorld;
		}

		public static GraphicModel CreateAsSingleton()
		{
			if (graphicModel == null)
			{
				graphicModel = new GraphicModel();
			}
			return graphicModel;
		}

		public void Render(ModelInfo mInfo = null)
		{
			if (mInfo == null)
			{
				mInfo = modelInfo;
			}
			if (mInfo == null)
			{
				return;
			}
			graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
			graphics.SmoothingMode = SmoothingMode.HighQuality;
			graphics.Clear(Color.Black);
			graphics.TranslateTransform(pBoxWidth / 2, pBoxHeight / 2);
			graphics.RotateTransform(180f);
			for (int i = 0; i < mInfo.segments.Count; i++)
			{
				if (mInfo.segments[i] != null)
				{
					GraphicEngine.graphicEngine.DrawSegmentGDI(graphics, mInfo.segments[i].getStartPoint, mInfo.segments[i].getEndPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
				}
			}
			for (int j = 0; j < mInfo.circles.Count; j++)
			{
				if (mInfo.circles[j] != null)
				{
					GraphicEngine.graphicEngine.DrawCircleGDI(graphics, mInfo.circles[j].getCenterPoint, (int)mInfo.circles[j].radius, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
				}
			}
			for (int k = 0; k < mInfo.arcs.Count; k++)
			{
				GraphicEngine.graphicEngine.DrawArcGDI(graphics, mInfo.arcs[k].GetCenterPoint, (float)mInfo.arcs[k].radius, (float)mInfo.arcs[k].angle_start, (float)mInfo.arcs[k].angle_end, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
			}
			for (int l = 0; l < mInfo.intersections.Count; l++)
			{
				if (mInfo.intersections[l] != null)
				{
					GraphicEngine.graphicEngine.DrawIntersectPointGDI(graphics, mInfo.intersections[l].getPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
				}
			}
			for (int m = 0; m < mInfo.points.Count; m++)
			{
				if (mInfo.points[m] != null)
				{
					GraphicEngine.graphicEngine.DrawIntersectPointGDI(graphics, mInfo.points[m].getPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
				}
			}
			SignSelectedGeometries();
			graphics.ResetTransform();
		}

		private void DeletePoint()
		{
			Point point = modelInfo.points.FirstOrDefault((Point p) => p.x == ((Point)selectedGeometry).x && p.y == ((Point)selectedGeometry).y);
			if (point == null)
			{
				return;
			}
			bool flag = false;
			List<Feature> list = new List<Feature>();
			if (NewReferenceForm.newReferenceForm.reff != null)
			{
				foreach (Feature listFeature in NewReferenceForm.newReferenceForm.reff.listFeatures)
				{
					if (listFeature.Type == FeatureType.Measurement)
					{
						_ = listFeature.distance;
					}
				}
			}
			if (!flag)
			{
				if (MessageBox.Show($"Seçmiş Olduğunuz Noktayı Silmek İstediğinizden Emin misiniz ?", "UYARI !!!", MessageBoxButtons.YesNo) != DialogResult.Yes)
				{
					return;
				}
				{
					foreach (Feature listFeature2 in NewReferenceForm.newReferenceForm.reff.listFeatures)
					{
						if (listFeature2.Type == FeatureType.pnts_segment && listFeature2.pntsToRegression != null && listFeature2.pntsToRegression != null && listFeature2.pntsToRegression.objGeometry != null && listFeature2.pntsToRegression.objGeometry.GetType().Name == "Point" && listFeature2.pntsToRegression.objGeometry == point)
						{
							NewReferenceForm.newReferenceForm.reff.listFeatures.Remove(listFeature2);
							NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
							NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
							DahsBoardForm.dashBoardForm.CreateProgrammingFeatures(NewReferenceForm.newReferenceForm.reff.listFeatures);
							modelInfo.points.Remove(point);
						}
					}
					return;
				}
			}
			string text = "";
			text = "Silmek İstediğiniz Nokta Aşağıdaki Ölçümler de kullanılmıştır. Onaylarsanız Tamamı Silinecektir !!! \nKullanılan Geometriler : \n";
			text += "Kullanılan Ölçümler : \n";
			for (int num = 0; num < list.Count; num++)
			{
				text = text + "  * " + list[num].Name + "\n";
			}
			MessageBox.Show(string.Format(text), "UYARI !!!", MessageBoxButtons.YesNo);
			_ = 6;
		}

		private void DeleteArc()
		{
			Arc arc = modelInfo.arcs.FirstOrDefault((Arc x) => x.center_x == ((Arc)selectedGeometry).center_x && x.center_y == ((Arc)selectedGeometry).center_y && x.radius == ((Arc)selectedGeometry).radius);
			if (arc == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			List<Feature> list = new List<Feature>();
			List<object> list2 = new List<object>();
			foreach (Intersection intersection in modelInfo.intersections)
			{
				if ((intersection.intersectionType == Intersection.IntersectionTypeEnum.Arc_Arc || intersection.intersectionType == Intersection.IntersectionTypeEnum.Segment_Arc) && intersection.arcs.Contains(arc))
				{
					flag = true;
					list2.Add(intersection);
				}
			}
			foreach (Circle circle in modelInfo.circles)
			{
				if ((circle.circleType == Circle.CircleTypeEnum.Arc_Arc || circle.circleType == Circle.CircleTypeEnum.Arc) && circle.arcs.Contains(arc))
				{
					flag = true;
					list2.Add(circle);
				}
			}
			if (NewReferenceForm.newReferenceForm.reff != null)
			{
				foreach (Feature listFeature in NewReferenceForm.newReferenceForm.reff.listFeatures)
				{
					if (listFeature.Type == FeatureType.Measurement)
					{
						_ = listFeature.distance;
					}
				}
			}
			if (!flag && !flag2)
			{
				if (MessageBox.Show($"Seçmiş Olduğunuz Daireyi Silmek İstediğinizden Emin misiniz ?", "UYARI !!!", MessageBoxButtons.YesNo) != DialogResult.Yes)
				{
					return;
				}
				{
					foreach (Feature listFeature2 in NewReferenceForm.newReferenceForm.reff.listFeatures)
					{
						if (listFeature2.Type == FeatureType.pnts_segment && listFeature2.pntsToRegression != null && listFeature2.pntsToRegression != null && listFeature2.pntsToRegression.objGeometry != null && listFeature2.pntsToRegression.objGeometry.GetType().Name == "Arc" && listFeature2.pntsToRegression.objGeometry == arc)
						{
							NewReferenceForm.newReferenceForm.reff.listFeatures.Remove(listFeature2);
							NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
							NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
							DahsBoardForm.dashBoardForm.CreateProgrammingFeatures(NewReferenceForm.newReferenceForm.reff.listFeatures);
							modelInfo.arcs.Remove(arc);
						}
					}
					return;
				}
			}
			string text = "";
			text = "Silmek İstediğiniz Daire Aşağıdaki Geometriler ve Ölçümler de kullanılmıştır. Onaylarsanız Tamamı Silinecektir !!! \nKullanılan Geometriler : \n";
			for (int num = 0; num < list2.Count; num++)
			{
				text = text + "  * " + list2[num].GetType().Name + "\n";
			}
			text += "Kullanılan Ölçümler : \n";
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				text = text + "  * " + list[num2].Name + "\n";
			}
			MessageBox.Show(string.Format(text), "UYARI !!!", MessageBoxButtons.YesNo);
			_ = 6;
		}

		private void DeleteIntersection()
		{
			Intersection intersection = modelInfo.intersections.FirstOrDefault((Intersection p) => p.x == ((Intersection)selectedGeometry).x && p.y == ((Intersection)selectedGeometry).y);
			if (intersection == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			List<Feature> list = new List<Feature>();
			List<object> list2 = new List<object>();
			if (NewReferenceForm.newReferenceForm.reff != null)
			{
				foreach (Feature listFeature in NewReferenceForm.newReferenceForm.reff.listFeatures)
				{
					if (listFeature.Type == FeatureType.Measurement)
					{
						_ = listFeature.distance;
					}
				}
			}
			if (!flag && !flag2)
			{
				if (MessageBox.Show($"Seçmiş Olduğunuz Kesişim Noktasını Silmek İstediğinizden Emin misiniz ?", "UYARI !!!", MessageBoxButtons.YesNo) != DialogResult.Yes)
				{
					return;
				}
				{
					foreach (Feature listFeature2 in NewReferenceForm.newReferenceForm.reff.listFeatures)
					{
						if (listFeature2.Type == FeatureType.intersection && listFeature2.intersection != null && listFeature2.intersection == intersection)
						{
							NewReferenceForm.newReferenceForm.reff.listFeatures.Remove(listFeature2);
							NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
							NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
							DahsBoardForm.dashBoardForm.CreateProgrammingFeatures(NewReferenceForm.newReferenceForm.reff.listFeatures);
							modelInfo.intersections.Remove(intersection);
						}
					}
					return;
				}
			}
			string text = "";
			text = "Silmek İstediğiniz Daire Aşağıdaki Geometriler ve Ölçümler de kullanılmıştır. Onaylarsanız Tamamı Silinecektir !!! \nKullanılan Geometriler : \n";
			for (int num = 0; num < list2.Count; num++)
			{
				text = text + "  * " + list2[num].GetType().Name + "\n";
			}
			text += "Kullanılan Ölçümler : \n";
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				text = text + "  * " + list[num2].Name + "\n";
			}
			MessageBox.Show(string.Format(text), "UYARI !!!", MessageBoxButtons.YesNo);
			_ = 6;
		}

		private void DeleteCircle()
		{
			Circle circle = modelInfo.circles.FirstOrDefault((Circle x) => x.getCenterPoint == ((Circle)selectedGeometry).getCenterPoint && x.getCenterPoint == ((Circle)selectedGeometry).getCenterPoint);
			if (circle == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			List<Feature> list = new List<Feature>();
			List<object> list2 = new List<object>();
			foreach (Intersection intersection in modelInfo.intersections)
			{
				if ((intersection.intersectionType == Intersection.IntersectionTypeEnum.Circle_Circle || intersection.intersectionType == Intersection.IntersectionTypeEnum.Segment_Circle || intersection.intersectionType == Intersection.IntersectionTypeEnum.Circle_Segment) && intersection.circles.Contains(circle))
				{
					flag = true;
					list2.Add(intersection);
				}
			}
			if (NewReferenceForm.newReferenceForm.reff != null)
			{
				foreach (Feature listFeature in NewReferenceForm.newReferenceForm.reff.listFeatures)
				{
					if (listFeature.Type == FeatureType.Measurement)
					{
						_ = listFeature.distance;
					}
				}
			}
			if (!flag && !flag2)
			{
				if (MessageBox.Show($"Seçmiş Olduğunuz Daireyi Silmek İstediğinizden Emin misiniz ?", "UYARI !!!", MessageBoxButtons.YesNo) != DialogResult.Yes)
				{
					return;
				}
				{
					foreach (Feature listFeature2 in NewReferenceForm.newReferenceForm.reff.listFeatures)
					{
						_ = listFeature2;
					}
					return;
				}
			}
			string text = "";
			text = "Silmek İstediğiniz Daire Aşağıdaki Geometriler ve Ölçümler de kullanılmıştır. Onaylarsanız Tamamı Silinecektir !!! \nKullanılan Geometriler : \n";
			for (int num = 0; num < list2.Count; num++)
			{
				text = text + "  * " + list2[num].GetType().Name + "\n";
			}
			text += "Kullanılan Ölçümler : \n";
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				text = text + "  * " + list[num2].Name + "\n";
			}
			MessageBox.Show(string.Format(text), "UYARI !!!", MessageBoxButtons.YesNo);
			_ = 6;
		}

		private void DeleteSegment()
		{
			Segment segment = modelInfo.segments.FirstOrDefault((Segment x) => x.getStartPoint == ((Segment)selectedGeometry).getStartPoint && x.getEndPoint == ((Segment)selectedGeometry).getEndPoint);
			if (segment == null)
			{
				return;
			}
			bool flag = false;
			bool flag2 = false;
			List<Feature> list = new List<Feature>();
			List<object> list2 = new List<object>();
			foreach (Segment segment2 in modelInfo.segments)
			{
				if (segment2.segmentType == Segment.SegmentTypeEnum.Segment_Segment && segment2.segments.Contains(segment))
				{
					flag = true;
					list2.Add(segment2);
				}
			}
			foreach (Intersection intersection in modelInfo.intersections)
			{
				if ((intersection.intersectionType == Intersection.IntersectionTypeEnum.Segment_Segment || intersection.intersectionType == Intersection.IntersectionTypeEnum.Segment_Arc || intersection.intersectionType == Intersection.IntersectionTypeEnum.Segment_Circle) && intersection.segments.Contains(segment))
				{
					flag = true;
					list2.Add(intersection);
				}
			}
			if (NewReferenceForm.newReferenceForm.reff != null)
			{
				foreach (Feature listFeature in NewReferenceForm.newReferenceForm.reff.listFeatures)
				{
					if (listFeature.Type == FeatureType.Measurement && listFeature.distance != null && (listFeature.distance.type == DistanceTypeEnum.SegmentToCircle || listFeature.distance.type == DistanceTypeEnum.SegmentToSegment || listFeature.distance.type == DistanceTypeEnum.SegmentToIntersectionPoint) && listFeature.distance.segments.Contains(segment))
					{
						flag2 = true;
						list.Add(listFeature);
					}
				}
			}
			if (!flag && !flag2)
			{
				if (MessageBox.Show($"Seçmiş Olduğunuz Segmenti Silmek İstediğinizden Emin misiniz ?", "UYARI !!!", MessageBoxButtons.YesNo) != DialogResult.Yes)
				{
					return;
				}
				{
					foreach (Feature listFeature2 in NewReferenceForm.newReferenceForm.reff.listFeatures)
					{
						if (listFeature2.Type == FeatureType.pnts_segment && listFeature2.pntsToRegression != null && listFeature2.pntsToRegression.objGeometry != null && listFeature2.pntsToRegression.objGeometry.GetType().Name == "Segment" && listFeature2.pntsToRegression.objGeometry == segment)
						{
							NewReferenceForm.newReferenceForm.reff.listFeatures.Remove(listFeature2);
							NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
							NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
							DahsBoardForm.dashBoardForm.CreateProgrammingFeatures(NewReferenceForm.newReferenceForm.reff.listFeatures);
							modelInfo.segments.Remove(segment);
						}
					}
					return;
				}
			}
			string text = "";
			text = "Silmek İstediğiniz Segment Aşağıdaki Geometriler ve Ölçümler de kullanılmıştır. Onaylarsanız Tamamı Silinecektir !!! \nKullanılan Geometriler : \n";
			for (int num = 0; num < list2.Count; num++)
			{
				text = text + "  * " + list2[num].GetType().Name + "\n";
			}
			text += "Kullanılan Ölçümler : \n";
			for (int num2 = 0; num2 < list.Count; num2++)
			{
				text = text + "  * " + list[num2].Name + "\n";
			}
			MessageBox.Show(string.Format(text), "UYARI !!!", MessageBoxButtons.YesNo);
			_ = 6;
		}

		public void Graphic_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Delete && selectedGeometry != null)
			{
				string name = selectedGeometry.GetType().Name;
				switch (name)
				{
				default:
					_ = name == "Axis";
					break;
				case "Point":
					DeletePoint();
					break;
				case "Segment":
					DeleteSegment();
					break;
				case "Arc":
					DeleteArc();
					break;
				case "Circle":
					DeleteCircle();
					break;
				case "Intersection":
					DeleteIntersection();
					break;
				}
			}
		}

		public void pBox_MouseMove(object sender, MouseEventArgs e)
		{
			try
			{
				if (panOn)
				{
					panOffsetX = (float)(e.Location.X - panStartLocation.X) - offsetX;
					panOffsetY = (float)(e.Location.Y - panStartLocation.Y) - offsetY;
					if (panOffsetX > offsetX * -1f)
					{
						panOffsetX = offsetX * -1f;
					}
					else if (offsetX > panOffsetX)
					{
						panOffsetX = offsetX;
					}
					if (panOffsetY > offsetY * -1f)
					{
						panOffsetY = offsetY * -1f;
					}
					else if (offsetY > panOffsetY)
					{
						panOffsetY = offsetY;
					}
				}
				if (modelInfo == null)
				{
					return;
				}
				notOnGeomtry = true;
				foreach (Intersection intersection in modelInfo.intersections)
				{
					if (intersection == null)
					{
						continue;
					}
					PointF loc = new PointF(((float)e.Location.X - offsetX) / zoomScale + panOffsetX / zoomScale, ((float)e.Location.Y - offsetY) / zoomScale + panOffsetY / zoomScale);
					RectangleF rect = new RectangleF((float)pBoxWidth - intersection.getRect.X - intersection.getRect.Width, (float)pBoxHeight - intersection.getRect.Y - intersection.getRect.Height, intersection.getRect.Width, intersection.getRect.Height);
					if (CheckMouseInRoiPosition(rect, loc))
					{
						if (!onGeometry.Contains(intersection))
						{
							onGeometry.Add(intersection);
						}
						notOnGeomtry = false;
						using (Pen pen = new Pen(Color.Green, 4f))
						{
							graphics.TranslateTransform(pBoxWidth / 2, pBoxHeight / 2);
							graphics.RotateTransform(180f);
							GraphicEngine.graphicEngine.DrawIntersectPointGDI_Pen(graphics, pen, intersection.getPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
							graphics.ResetTransform();
						}
					}
					else if (onGeometry.Contains(intersection))
					{
						onGeometry.Remove(intersection);
					}
				}
				foreach (Point point4 in modelInfo.points)
				{
					if (point4 == null)
					{
						continue;
					}
					PointF loc2 = new PointF(((float)e.Location.X - offsetX) / zoomScale + panOffsetX / zoomScale, ((float)e.Location.Y - offsetY) / zoomScale + panOffsetY / zoomScale);
					RectangleF rect2 = new RectangleF((float)pBoxWidth - point4.getRect.X - point4.getRect.Width, (float)pBoxHeight - point4.getRect.Y - point4.getRect.Height, point4.getRect.Width, point4.getRect.Height);
					if (CheckMouseInRoiPosition(rect2, loc2))
					{
						if (!onGeometry.Contains(point4))
						{
							onGeometry.Add(point4);
						}
						notOnGeomtry = false;
						using (Pen pen2 = new Pen(Color.Green, 4f))
						{
							graphics.TranslateTransform(pBoxWidth / 2, pBoxHeight / 2);
							graphics.RotateTransform(180f);
							GraphicEngine.graphicEngine.DrawIntersectPointGDI_Pen(graphics, pen2, point4.getPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
							graphics.ResetTransform();
						}
					}
					else if (onGeometry.Contains(point4))
					{
						onGeometry.Remove(point4);
					}
				}
				foreach (Segment segment in modelInfo.segments)
				{
					if (segment == null)
					{
						continue;
					}
					using (GraphicsPath graphicsPath = new GraphicsPath())
					{
						using (Pen pen3 = new Pen(Color.Blue, 10f))
						{
							float x = (float)pBoxWidth - segment.start_x * scale;
							float y = (float)pBoxHeight - segment.start_y * scale;
							float x2 = (float)pBoxWidth - segment.end_x * scale;
							float y2 = (float)pBoxHeight - segment.end_y * scale;
							graphicsPath.AddLine(x, y, x2, y2);
							PointF point = new PointF(((float)e.Location.X - offsetX) / zoomScale + panOffsetX / zoomScale, ((float)e.Location.Y - offsetY) / zoomScale + panOffsetY / zoomScale);
							if (graphicsPath.IsOutlineVisible(point, pen3))
							{
								if (!onGeometry.Contains(segment))
								{
									onGeometry.Add(segment);
								}
								notOnGeomtry = false;
								using (Pen pen4 = new Pen(Color.Blue, 3f))
								{
									graphics.TranslateTransform(pBoxWidth / 2, pBoxHeight / 2);
									graphics.RotateTransform(180f);
									GraphicEngine.graphicEngine.DrawSegmentGDI_Pen(graphics, pen4, segment.getStartPoint, segment.getEndPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
									graphics.ResetTransform();
								}
							}
							else if (onGeometry.Contains(segment))
							{
								onGeometry.Remove(segment);
							}
						}
					}
				}
				foreach (Arc arc in modelInfo.arcs)
				{
					if (arc == null)
					{
						continue;
					}
					using (GraphicsPath graphicsPath2 = new GraphicsPath())
					{
						using (Pen pen5 = new Pen(Color.Blue, 10f))
						{
							float num = (float)pBoxWidth - (float)(arc.center_x * (double)scale);
							float num2 = (float)pBoxHeight - (float)(arc.center_y * (double)scale);
							float num3 = (float)(arc.radius * (double)scale);
							float num4 = (float)(arc.radius * (double)scale);
							float startAngle = (float)(360.0 - arc.angle_start);
							float sweepAngle = (float)(360.0 - arc.angle_end);
							graphicsPath2.AddArc(num - num3, num2 - num4, num3 * 2f, num4 * 2f, startAngle, sweepAngle);
							PointF point2 = new PointF(((float)e.Location.X - offsetX) / zoomScale + panOffsetX / zoomScale, ((float)e.Location.Y - offsetY) / zoomScale + panOffsetY / zoomScale);
							if (graphicsPath2.IsOutlineVisible(point2, pen5))
							{
								if (!onGeometry.Contains(arc))
								{
									onGeometry.Add(arc);
								}
								notOnGeomtry = false;
								using (Pen pen6 = new Pen(Color.Blue, 3f))
								{
									graphics.TranslateTransform(pBoxWidth / 2, pBoxHeight / 2);
									graphics.RotateTransform(180f);
									GraphicEngine.graphicEngine.DrawArcGDI_Pen(graphics, pen6, arc.GetCenterPoint, (float)arc.radius, (float)arc.angle_start, (float)arc.angle_end, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
									graphics.ResetTransform();
								}
							}
							else if (onGeometry.Contains(arc))
							{
								onGeometry.Remove(arc);
							}
						}
					}
				}
				foreach (Circle circle in modelInfo.circles)
				{
					if (circle == null)
					{
						continue;
					}
					using (GraphicsPath graphicsPath3 = new GraphicsPath())
					{
						using (Pen pen7 = new Pen(Color.Blue, 10f))
						{
							float num5 = (float)pBoxWidth - (float)(circle.center_x * (double)scale);
							float num6 = (float)pBoxHeight - (float)(circle.center_y * (double)scale);
							float num7 = (float)(circle.radius * (double)scale);
							float num8 = (float)(circle.radius * (double)scale);
							graphicsPath3.AddEllipse(num5 - num7, num6 - num8, num7 * 2f, num8 * 2f);
							PointF point3 = new PointF(((float)e.Location.X - offsetX) / zoomScale + panOffsetX / zoomScale, ((float)e.Location.Y - offsetY) / zoomScale + panOffsetY / zoomScale);
							if (graphicsPath3.IsOutlineVisible(point3, pen7))
							{
								if (!onGeometry.Contains(circle))
								{
									onGeometry.Add(circle);
								}
								notOnGeomtry = false;
								using (Pen pen8 = new Pen(Color.Blue, 3f))
								{
									graphics.TranslateTransform(pBoxWidth / 2, pBoxHeight / 2);
									graphics.RotateTransform(180f);
									GraphicEngine.graphicEngine.DrawCircleGDI_Pen(graphics, pen8, circle.getCenterPoint, (int)circle.radius, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
									graphics.ResetTransform();
								}
							}
							else if (onGeometry.Contains(circle))
							{
								onGeometry.Remove(circle);
							}
						}
					}
				}
				if (notOnGeomtry)
				{
					Render();
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		public void pBox_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Middle)
			{
				panStartLocation = new System.Drawing.Point((int)((float)e.Location.X - panOffsetX - offsetX), (int)((float)e.Location.Y - panOffsetY - offsetY));
				panOn = true;
				return;
			}
			if (onGeometry.Count == 1)
			{
				selectedGeometry = onGeometry[0];
			}
			else if (onGeometry.Count <= 1 && onGeometry.Count == 0)
			{
				selectedGeometry = null;
			}
			UpdateMultiSelection();
		}

		public void UpdateMultiSelection()
		{
			if (selectedGeometry != null)
			{
				if (isCntrlPressed)
				{
					listSelectedTypes.Clear();
				}
				if (listSelectedTypes.Count > 0)
				{
					foreach (object listSelectedType in listSelectedTypes)
					{
						if (Compare(listSelectedType, selectedGeometry))
						{
							return;
						}
					}
					listSelectedTypes.Add(selectedGeometry);
				}
				else
				{
					listSelectedTypes.Add(selectedGeometry);
				}
				Render();
			}
			else if (!isCntrlPressed)
			{
				listSelectedTypes.Clear();
			}
			SendToMeasForm();
		}

		private void SendToMeasForm()
		{
			if (MeasurementForm.measurementForm != null)
			{
				if (listSelectedTypes.Count == 0)
				{
					MeasurementForm.measurementForm.tbSelectedItem1.Text = "";
					MeasurementForm.measurementForm.tbSelectedItem2.Text = "";
				}
				else if (listSelectedTypes.Count == 1)
				{
					MeasurementForm.measurementForm.tbSelectedItem1.Text = listSelectedTypes[0].GetType().Name;
				}
				else if (listSelectedTypes.Count == 2)
				{
					MeasurementForm.measurementForm.tbSelectedItem2.Text = listSelectedTypes[1].GetType().Name;
				}
				else if (listSelectedTypes.Count == 3)
				{
					MeasurementForm.measurementForm.tbSelectedItem3.Text = listSelectedTypes[2].GetType().Name;
				}
			}
			else if (FormDataExportProperty.formDataExportProperty != null)
			{
				if (listSelectedTypes.Count == 0)
				{
					FormDataExportProperty.formDataExportProperty.tbSelectedItem1.Text = "";
				}
				else if (listSelectedTypes.Count == 1)
				{
					FormDataExportProperty.formDataExportProperty.tbSelectedItem1.Text = listSelectedTypes[0].GetType().Name;
				}
			}
			else if (FormPatternProperty.formPatternProperty != null)
			{
				if (listSelectedTypes.Count == 0)
				{
					FormPatternProperty.formPatternProperty.tbRefPattern.Text = "";
				}
				else if (listSelectedTypes.Count == 1)
				{
					FormPatternProperty.formPatternProperty.tbRefPattern.Text = listSelectedTypes[0].GetType().Name;
				}
			}
			else if (FormDataOCRProperty.formDataOcrProperty != null)
			{
				if (listSelectedTypes.Count == 0)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Clear();
				}
				else if (listSelectedTypes.Count == 1)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[0]).name);
				}
				else if (listSelectedTypes.Count == 2)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[1]).name);
				}
				else if (listSelectedTypes.Count == 3)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[2]).name);
				}
				else if (listSelectedTypes.Count == 4)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[3]).name);
				}
				else if (listSelectedTypes.Count == 5)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[4]).name);
				}
				else if (listSelectedTypes.Count == 6)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[5]).name);
				}
				else if (listSelectedTypes.Count == 7)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[6]).name);
				}
				else if (listSelectedTypes.Count == 8)
				{
					FormDataOCRProperty.formDataOcrProperty.lbOcrFeatures.Items.Add(((TesseractOcr)listSelectedTypes[7]).name);
				}
			}
		}

		public bool Compare(object t1, object t2)
		{
			if (t1.GetType().Name != t2.GetType().Name)
			{
				return false;
			}
			switch (t1.GetType().Name)
			{
			case "Point":
				if (((Point)t1).x == ((Point)t2).x && ((Point)t1).y == ((Point)t2).y)
				{
					return true;
				}
				return false;
			case "Segment":
				if (((Segment)t1).start_x == ((Segment)t2).start_x && ((Segment)t1).start_y == ((Segment)t2).start_y && ((Segment)t1).end_x == ((Segment)t2).end_x && ((Segment)t1).end_y == ((Segment)t2).end_y)
				{
					return true;
				}
				return false;
			case "Intersection":
				if (((Intersection)t1).x == ((Intersection)t2).x && ((Intersection)t1).y == ((Intersection)t2).y)
				{
					return true;
				}
				return false;
			case "Arc":
				if (((Arc)t1).center_x == ((Arc)t2).center_x && ((Arc)t1).center_y == ((Arc)t2).center_y)
				{
					return true;
				}
				return false;
			case "Circle":
				if (((Circle)t1).center_x == ((Circle)t2).center_x && ((Circle)t1).center_y == ((Circle)t2).center_y)
				{
					return true;
				}
				return false;
			case "Axis":
				if (((Axis)t1).start_x == ((Axis)t2).start_x && ((Axis)t1).start_y == ((Axis)t2).start_y && ((Axis)t1).end_x == ((Axis)t2).end_x && ((Axis)t1).end_y == ((Axis)t2).end_y)
				{
					return true;
				}
				return false;
			case "TesseractOcr":
				if (((TesseractOcr)t1).name == ((TesseractOcr)t2).name && ((TesseractOcr)t1).roi == ((TesseractOcr)t2).roi)
				{
					return true;
				}
				return false;
			case "ModelFinder":
				if (((ModelFinder)t1).name == ((ModelFinder)t2).name && ((ModelFinder)t1).roi == ((ModelFinder)t2).roi)
				{
					return true;
				}
				return false;
			default:
				return false;
			}
		}

		public void SignSelectedGeometries()
		{
			if (listSelectedTypes == null)
			{
				return;
			}
			for (int i = 0; i < listSelectedTypes.Count; i++)
			{
				switch (listSelectedTypes[i].GetType().Name)
				{
				case "Point":
				{
					using (Pen pen5 = new Pen(Color.Red, 2f))
					{
						GraphicEngine.graphicEngine.DrawIntersectPointGDI_Pen(graphics, pen5, ((Point)listSelectedTypes[i]).getPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
					}
					break;
				}
				case "Segment":
				{
					using (Pen pen4 = new Pen(Color.Red, 2f))
					{
						GraphicEngine.graphicEngine.DrawSegmentGDI_Pen(graphics, pen4, ((Segment)listSelectedTypes[i]).getStartPoint, ((Segment)listSelectedTypes[i]).getEndPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
					}
					break;
				}
				case "Intersection":
				{
					using (Pen pen3 = new Pen(Color.Red, 2f))
					{
						GraphicEngine.graphicEngine.DrawIntersectPointGDI_Pen(graphics, pen3, ((Intersection)listSelectedTypes[i]).getPoint, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
					}
					break;
				}
				case "Circle":
				{
					using (Pen pen2 = new Pen(Color.Red, 2f))
					{
						GraphicEngine.graphicEngine.DrawCircleGDI_Pen(graphics, pen2, ((Circle)listSelectedTypes[i]).getCenterPoint, (int)((Circle)listSelectedTypes[i]).radius, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
					}
					break;
				}
				case "Arc":
				{
					using (Pen pen = new Pen(Color.Red, 2f))
					{
						GraphicEngine.graphicEngine.DrawArcGDI_Pen(graphics, pen, ((Arc)listSelectedTypes[i]).GetCenterPoint, (float)((Arc)listSelectedTypes[i]).radius, (float)((Arc)listSelectedTypes[i]).angle_start, (float)((Arc)listSelectedTypes[i]).angle_end, scale, zoomScale, panOffsetX, panOffsetY, pBoxWidth, pBoxHeight);
					}
					break;
				}
				case "Axis":
					using (new Pen(Color.Red, 2f))
					{
					}
					break;
				}
			}
		}

		public Axis CreateAxis()
		{
			if (listSelectedTypes == null)
			{
				return null;
			}
			if (listSelectedTypes.Count == 0)
			{
				return null;
			}
			if (listSelectedTypes.Count > 2)
			{
				MessageBox.Show("Lütfen Referans Eksen için En Fazla 2 Geometri Seçiniz. !");
				return null;
			}
			Axis axis = null;
			try
			{
				if (listSelectedTypes[0].GetType().Name == "Intersection" && listSelectedTypes[1].GetType().Name == "Intersection")
				{
					Intersection intersection = (Intersection)listSelectedTypes[0];
					Intersection intersection2 = (Intersection)listSelectedTypes[1];
					axis = new Axis();
					axis.start_x = (float)intersection.x;
					axis.start_y = (float)intersection.y;
					axis.end_x = (float)intersection2.x;
					axis.end_y = (float)intersection2.y;
					axis.intersections = new Intersection[2];
					axis.intersections[0] = intersection;
					axis.intersections[1] = intersection2;
					axis.axisType = Axis.AxisTypeEnum.Intersection_Intersection;
					modelInfo.axises.Add(axis);
				}
				else if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes.Count == 1)
				{
					Segment segment = (Segment)listSelectedTypes[0];
					axis = new Axis();
					axis.start_x = segment.start_x;
					axis.start_y = segment.start_y;
					axis.end_x = segment.end_x;
					axis.end_y = segment.end_y;
					axis.segments = new Segment[1];
					axis.segments[0] = segment;
					axis.axisType = Axis.AxisTypeEnum.Segment;
					modelInfo.axises.Add(axis);
				}
				else if (listSelectedTypes[0].GetType().Name == "Circle" && listSelectedTypes[1].GetType().Name == "Segment")
				{
					Circle circle = (Circle)listSelectedTypes[0];
					Segment segment2 = (Segment)listSelectedTypes[1];
					axis = new Axis();
					axis.start_x = (float)circle.center_x;
					axis.start_y = (float)circle.center_y;
					axis.end_x = segment2.getCenter().X;
					axis.end_y = segment2.getCenter().Y;
					axis.circles = new Circle[1];
					axis.segments = new Segment[1];
					axis.circles[0] = circle;
					axis.segments[0] = segment2;
					axis.axisType = Axis.AxisTypeEnum.Segment_Circle;
					modelInfo.axises.Add(axis);
				}
				else if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes[1].GetType().Name == "Circle")
				{
					Circle circle2 = (Circle)listSelectedTypes[1];
					Segment segment3 = (Segment)listSelectedTypes[0];
					axis = new Axis();
					axis.start_x = (float)circle2.center_x;
					axis.start_y = (float)circle2.center_y;
					axis.end_x = segment3.getCenter().X;
					axis.end_y = segment3.getCenter().Y;
					axis.circles = new Circle[1];
					axis.segments = new Segment[1];
					axis.circles[0] = circle2;
					axis.segments[0] = segment3;
					axis.axisType = Axis.AxisTypeEnum.Segment_Circle;
					modelInfo.axises.Add(axis);
				}
				else if (listSelectedTypes[0].GetType().Name == "Intersection" && listSelectedTypes[1].GetType().Name == "Segment")
				{
					Intersection intersection3 = (Intersection)listSelectedTypes[0];
					Segment segment4 = (Segment)listSelectedTypes[1];
					axis = new Axis();
					axis.start_x = (float)intersection3.x;
					axis.start_y = (float)intersection3.y;
					axis.end_x = segment4.getCenter().X;
					axis.end_y = segment4.getCenter().Y;
					axis.intersections = new Intersection[1];
					axis.segments = new Segment[1];
					axis.intersections[0] = intersection3;
					axis.segments[0] = segment4;
					axis.axisType = Axis.AxisTypeEnum.Segment_Intersection;
					modelInfo.axises.Add(axis);
				}
				else if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes[1].GetType().Name == "Intersection")
				{
					Intersection intersection4 = (Intersection)listSelectedTypes[1];
					Segment segment5 = (Segment)listSelectedTypes[0];
					axis = new Axis();
					axis.start_x = (float)intersection4.x;
					axis.start_y = (float)intersection4.y;
					axis.end_x = segment5.getCenter().X;
					axis.end_y = segment5.getCenter().Y;
					axis.intersections = new Intersection[1];
					axis.segments = new Segment[1];
					axis.intersections[0] = intersection4;
					axis.segments[0] = segment5;
					axis.axisType = Axis.AxisTypeEnum.Segment_Intersection;
					modelInfo.axises.Add(axis);
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
			return axis;
		}

		public Segment CreateSegment()
		{
			if (listSelectedTypes == null)
			{
				return null;
			}
			if (listSelectedTypes.Count == 0)
			{
				return null;
			}
			if (listSelectedTypes.Count > 2)
			{
				MessageBox.Show("Lütfen Segment için En Fazla 2 Geometri Seçiniz. !");
				return null;
			}
			if (listSelectedTypes.Count == 1)
			{
				MessageBox.Show("Lütfen Segment için En az 2 Geomtri Seçiniz. !");
				return null;
			}
			Segment segment = null;
			try
			{
				if (listSelectedTypes[0].GetType().Name == "Intersection" && listSelectedTypes[1].GetType().Name == "Intersection")
				{
					Intersection intersection = (Intersection)listSelectedTypes[0];
					Intersection intersection2 = (Intersection)listSelectedTypes[1];
					segment = new Segment();
					segment.start_x = (float)intersection.x;
					segment.start_y = (float)intersection.y;
					segment.end_x = (float)intersection2.x;
					segment.end_y = (float)intersection2.y;
					segment.intersections = new Intersection[2];
					segment.intersections[0] = intersection;
					segment.intersections[1] = intersection2;
					segment.segmentType = Segment.SegmentTypeEnum.Intersection_Intersection;
					modelInfo.segments.Add(segment);
				}
				else if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes[1].GetType().Name == "Segment")
				{
					Segment segment2 = (Segment)listSelectedTypes[0];
					Segment segment3 = (Segment)listSelectedTypes[1];
					segment = new Segment();
					PointF[] array = segment2.edgePoints.Concat(segment3.edgePoints).ToArray();
					Math3D.Line line = new Math3D.Line();
					Math3D.createLine(array.ToList(), out line);
					segment.start_x = (float)line.Start.X;
					segment.start_y = (float)line.Start.Y;
					segment.end_x = (float)line.End.X;
					segment.end_y = (float)line.End.Y;
					segment.edgePoints = array;
					segment.segments = new Segment[2];
					segment.segments[0] = segment2;
					segment.segments[1] = segment3;
					segment.segmentType = Segment.SegmentTypeEnum.Segment_Segment;
					modelInfo.segments.Add(segment);
				}
				else if (listSelectedTypes[0].GetType().Name == "Circle" && listSelectedTypes[1].GetType().Name == "Circle")
				{
					Circle circle = (Circle)listSelectedTypes[0];
					Circle circle2 = (Circle)listSelectedTypes[1];
					segment = new Segment();
					segment.start_x = (float)circle.center_x;
					segment.start_y = (float)circle.center_y;
					segment.end_x = (float)circle2.center_x;
					segment.end_y = (float)circle2.center_y;
					segment.circles = new Circle[2];
					segment.circles[0] = circle;
					segment.circles[1] = circle2;
					segment.segmentType = Segment.SegmentTypeEnum.Circle_Circle;
					modelInfo.segments.Add(segment);
				}
				else if (listSelectedTypes[0].GetType().Name == "Point" && listSelectedTypes[1].GetType().Name == "Point")
				{
					Point point = (Point)listSelectedTypes[0];
					Point point2 = (Point)listSelectedTypes[1];
					segment = new Segment();
					segment.start_x = (float)point.x;
					segment.start_y = (float)point.y;
					segment.end_x = (float)point2.x;
					segment.end_y = (float)point2.y;
					segment.points = new Point[2];
					segment.points[0] = point;
					segment.points[1] = point2;
					segment.segmentType = Segment.SegmentTypeEnum.PointToPoint;
					modelInfo.segments.Add(segment);
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
			return segment;
		}

		public Circle CreateCircle()
		{
			if (listSelectedTypes == null)
			{
				return null;
			}
			if (listSelectedTypes.Count == 0)
			{
				return null;
			}
			if (listSelectedTypes.Count == 1)
			{
				MessageBox.Show("Lütfen Daire için En az 2 Geomtri Seçiniz. !");
				return null;
			}
			Circle circle = null;
			try
			{
				if (listSelectedTypes[0].GetType().Name == "Arc" && listSelectedTypes[1].GetType().Name == "Arc")
				{
					Arc arc = (Arc)listSelectedTypes[0];
					Arc arc2 = (Arc)listSelectedTypes[1];
					Math3D.Circle circle2 = Math3D.createCircle(arc.edgePoints.Concat(arc2.edgePoints).ToArray().ToList());
					circle = new Circle();
					circle.center_x = circle2.centerPoint.X;
					circle.center_y = circle2.centerPoint.Y;
					circle.radius = circle2.radius;
					circle.arcs = new Arc[2];
					circle.arcs[0] = arc;
					circle.arcs[1] = arc2;
					circle.circleType = Circle.CircleTypeEnum.Arc_Arc;
					modelInfo.circles.Add(circle);
				}
				else if (listSelectedTypes.Count == 4 && listSelectedTypes[0].GetType().Name == "Arc" && listSelectedTypes[1].GetType().Name == "Arc" && listSelectedTypes[2].GetType().Name == "Arc" && listSelectedTypes[3].GetType().Name == "Arc")
				{
					Arc arc3 = (Arc)listSelectedTypes[0];
					Arc arc4 = (Arc)listSelectedTypes[1];
					Arc arc5 = (Arc)listSelectedTypes[2];
					Arc arc6 = (Arc)listSelectedTypes[3];
					Math3D.Circle circle3 = Math3D.createCircle(arc3.edgePoints.Concat(arc4.edgePoints).Concat(arc5.edgePoints).Concat(arc6.edgePoints)
						.ToArray()
						.ToList());
					circle = new Circle();
					circle.center_x = circle3.centerPoint.X;
					circle.center_y = circle3.centerPoint.Y;
					circle.radius = circle3.radius;
					circle.arcs = new Arc[4];
					circle.arcs[0] = arc3;
					circle.arcs[1] = arc4;
					circle.arcs[3] = arc5;
					circle.arcs[4] = arc6;
					circle.circleType = Circle.CircleTypeEnum.Quad_Arc;
					modelInfo.circles.Add(circle);
				}
				else if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes[1].GetType().Name == "Segment")
				{
					Segment segment = (Segment)listSelectedTypes[0];
					Segment segment2 = (Segment)listSelectedTypes[1];
					Math3D.Circle circle4 = Math3D.CreateTangentCircleOverTwoLines(segment, segment2, out var tanSegment);
					circle = new Circle();
					circle.center_x = circle4.centerPoint.X;
					circle.center_y = circle4.centerPoint.Y;
					circle.radius = circle4.radius;
					circle.segments = new Segment[2];
					circle.segments[0] = segment;
					circle.segments[1] = segment2;
					circle.tangentSegment = new Segment();
					circle.tangentSegment.start_x = tanSegment.start_x;
					circle.tangentSegment.start_y = tanSegment.start_y;
					circle.tangentSegment.end_x = tanSegment.end_x;
					circle.tangentSegment.end_y = tanSegment.end_y;
					circle.circleType = Circle.CircleTypeEnum.TangentFromTwoLines;
					modelInfo.circles.Add(circle);
					modelInfo.segments.Add(tanSegment);
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
			return circle;
		}

		public Intersection CreateIntersection()
		{
			if (listSelectedTypes == null)
			{
				return null;
			}
			if (listSelectedTypes.Count == 0)
			{
				return null;
			}
			if (listSelectedTypes.Count > 2)
			{
				MessageBox.Show("Lütfen Kesişim için En Fazla 2 Geometri Seçiniz. !");
				return null;
			}
			if (listSelectedTypes.Count == 1)
			{
				MessageBox.Show("Lütfen Kesişim için En az 2 Geomtri Seçiniz. !");
				return null;
			}
			Intersection intersection = null;
			try
			{
				if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes[1].GetType().Name == "Segment")
				{
					Segment segment = (Segment)listSelectedTypes[0];
					Segment segment2 = (Segment)listSelectedTypes[1];
					PointF intersection2 = default;
					Math3D.FindIntersection(segment.getStartPoint, segment.getEndPoint, segment2.getStartPoint, segment2.getEndPoint, out var lines_intersect, out var segments_intersect, out intersection2, out var _, out var _);
					if (lines_intersect | segments_intersect)
					{
						intersection = new Intersection
						{
							x = intersection2.X,
							y = intersection2.Y
						};
						intersection.intersectionType = Intersection.IntersectionTypeEnum.Segment_Segment;
						intersection.segments = new Segment[2];
						intersection.segments[0] = segment;
						intersection.segments[1] = segment2;
						modelInfo.intersections.Add(intersection);
						Render();
					}
				}
				else if (listSelectedTypes[0].GetType().Name == "Circle" && listSelectedTypes[1].GetType().Name == "Segment")
				{
					Circle circle = (Circle)listSelectedTypes[0];
					Segment segment3 = (Segment)listSelectedTypes[1];
					Math3D.FindLineCircleIntersections((float)circle.center_x, (float)circle.center_y, (float)circle.radius, segment3.getStartPoint, segment3.getEndPoint, out var _, out var intersection4);
					intersection = new Intersection
					{
						x = intersection4.X,
						y = intersection4.Y
					};
					intersection.intersectionType = Intersection.IntersectionTypeEnum.Circle_Segment;
					intersection.segments = new Segment[1];
					intersection.circles = new Circle[1];
					intersection.segments[0] = segment3;
					intersection.circles[0] = circle;
					modelInfo.intersections.Add(intersection);
					Render();
				}
				else if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes[1].GetType().Name == "Circle")
				{
					Segment segment4 = (Segment)listSelectedTypes[0];
					Circle circle2 = (Circle)listSelectedTypes[1];
					Math3D.FindLineCircleIntersections((float)circle2.center_x, (float)circle2.center_y, (float)circle2.radius, segment4.getStartPoint, segment4.getEndPoint, out var intersection5, out var _);
					intersection = new Intersection
					{
						x = intersection5.X,
						y = intersection5.Y
					};
					intersection.intersectionType = Intersection.IntersectionTypeEnum.Segment_Circle;
					intersection.segments = new Segment[1];
					intersection.circles = new Circle[1];
					intersection.segments[0] = segment4;
					intersection.circles[0] = circle2;
					modelInfo.intersections.Add(intersection);
					Render();
				}
				else if (listSelectedTypes[0].GetType().Name == "Arc" && listSelectedTypes[1].GetType().Name == "Segment")
				{
					Arc arc = (Arc)listSelectedTypes[0];
					Segment segment5 = (Segment)listSelectedTypes[1];
					Math3D.FindLineCircleIntersections((float)arc.center_x, (float)arc.center_y, (float)arc.radius, segment5.getStartPoint, segment5.getEndPoint, out var _, out var intersection8);
					intersection = new Intersection
					{
						x = intersection8.X,
						y = intersection8.Y
					};
					intersection.intersectionType = Intersection.IntersectionTypeEnum.Segment_Arc;
					intersection.segments = new Segment[1];
					intersection.arcs = new Arc[1];
					intersection.segments[0] = segment5;
					intersection.arcs[0] = arc;
					modelInfo.intersections.Add(intersection);
					Render();
				}
				else if (listSelectedTypes[0].GetType().Name == "Segment" && listSelectedTypes[1].GetType().Name == "Arc")
				{
					Segment segment6 = (Segment)listSelectedTypes[0];
					Arc arc2 = (Arc)listSelectedTypes[1];
					Math3D.FindLineCircleIntersections((float)arc2.center_x, (float)arc2.center_y, (float)arc2.radius, segment6.getStartPoint, segment6.getEndPoint, out var intersection9, out var _);
					intersection = new Intersection
					{
						x = intersection9.X,
						y = intersection9.Y
					};
					intersection.intersectionType = Intersection.IntersectionTypeEnum.Segment_Arc;
					intersection.segments = new Segment[1];
					intersection.arcs = new Arc[1];
					intersection.segments[0] = segment6;
					intersection.arcs[0] = arc2;
					modelInfo.intersections.Add(intersection);
					Render();
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
			return intersection;
		}

		private bool CheckMouseInRoiPosition(RectangleF rect, PointF loc)
		{
			if (rect.Contains(loc))
			{
				return true;
			}
			return false;
		}
	}
}
