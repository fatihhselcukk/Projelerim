using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	[Serializable]
	public class PointsToRegression
	{
		public ROI roi;

		public MPoint[] mPoints;

		public PointF[] points;

		public object objGeometry;

		public Polygon polygon;

		public CircleMarker circleMarker;

		public GraphicModel.ModelInfo modelInfo;

		~PointsToRegression()
		{
			Dispose(disposing: false);
		}

		public void Dispose()
		{
			Dispose(disposing: true);
			GC.SuppressFinalize(this);
		}

		private void Dispose(bool disposing)
		{
			if (disposing)
			{
				roi.Dispose();
				points = null;
				mPoints = null;
				objGeometry = null;
			}
		}

		public void FindEdgePoints(PointF[] laserPoints)
		{
			if (roi != null)
			{
				PointF[] insidePoints = roi.getInsidePoints(laserPoints);
				if (insidePoints != null && insidePoints.Length != 0)
				{
					Math3D.Line line = new Math3D.Line();
					Math3D.createLine(insidePoints.ToList(), out line);
					Segment segment = new Segment(line.getStart, line.getEnd);
					roi.segment = segment;
					TranslatePointsToWorld(insidePoints);
				}
			}
		}

		public void TranslatePointsToWorld(PointF[] pnts, bool isEdit = false)
		{
			double[] array = new double[pnts.Length];
			double[] array2 = new double[pnts.Length];
			double[] array3 = new double[pnts.Length];
			_ = new double[pnts.Length];
			double[] array4 = new double[pnts.Length];
			for (int i = 0; i < pnts.Length; i++)
			{
				array[i] = pnts[i].X;
				array2[i] = pnts[i].Y;
			}
			if (StartMeasurement.SelectedCamera == null)
			{
				return;
			}
			if (StartMeasurement.SelectedCamera.uniformCalibration != 0)
			{
				MIL.McalTransformCoordinateList(StartMeasurement.SelectedCamera.uniformCalibration, 1L, pnts.Length, array, array2, array3, array4);
				mPoints = new MPoint[pnts.Length];
				for (int j = 0; j < pnts.Length; j++)
				{
					mPoints[j].X = array3[j];
					mPoints[j].Y = array4[j];
				}
			}
			else
			{
				UpdateErrorInfo.ShowOnRunInfo("Cam 1 Uniform kalibrasyon Dosyası Bulunamadı !", clearBeforeText: true, isFault: true);
			}
		}

		public void CreateGeometry(string geoType, GraphicModel.Point.PointTypeEnum pointType = GraphicModel.Point.PointTypeEnum.NoPoint)
		{
			if (StartMeasurement.isNewReferenceAdding)
			{
				if (NewReferenceForm.newReferenceForm.reff.modelInfo == null)
				{
					NewReferenceForm.newReferenceForm.reff.modelInfo = new GraphicModel.ModelInfo();
				}
			}
			else if (DahsBoardForm.dashBoardForm.modelInfo == null)
			{
				DahsBoardForm.dashBoardForm.modelInfo = new GraphicModel.ModelInfo();
			}
			switch (geoType)
			{
			case "Point":
				if (StartMeasurement.isNewReferenceAdding)
				{
					if (objGeometry == null)
					{
						GraphicModel.Point item3 = (GraphicModel.Point)(objGeometry = CreatePoint(points, pointType));
						GraphicModel.graphicModel.modelInfo.points.Add(item3);
					}
					else
					{
						GraphicModel.Point point = (GraphicModel.Point)objGeometry;
						EditPoint(ref point, points);
					}
				}
				else
				{
					GraphicModel.Point point2 = (GraphicModel.Point)objGeometry;
					EditPoint(ref point2, points);
				}
				break;
			case "Segment":
				if (StartMeasurement.isNewReferenceAdding)
				{
					if (objGeometry == null)
					{
						GraphicModel.Segment item4 = (GraphicModel.Segment)(objGeometry = CreateSegment(points));
						GraphicModel.graphicModel.modelInfo.segments.Add(item4);
					}
					else
					{
						GraphicModel.Segment sgmnt = (GraphicModel.Segment)objGeometry;
						EditSegment(ref sgmnt, points);
					}
				}
				else
				{
					GraphicModel.Segment sgmnt2 = (GraphicModel.Segment)objGeometry;
					EditSegment(ref sgmnt2, points);
				}
				break;
			case "Circle":
				if (StartMeasurement.isNewReferenceAdding)
				{
					if (objGeometry == null)
					{
						GraphicModel.Circle item2 = (GraphicModel.Circle)(objGeometry = CreateCircle(points));
						GraphicModel.graphicModel.modelInfo.circles.Add(item2);
					}
					else
					{
						GraphicModel.Circle circle = (GraphicModel.Circle)objGeometry;
						EditCircle(ref circle, points);
					}
				}
				else
				{
					GraphicModel.Circle circle2 = (GraphicModel.Circle)objGeometry;
					EditCircle(ref circle2, points);
				}
				break;
			case "Arc":
				if (StartMeasurement.isNewReferenceAdding)
				{
					if (objGeometry == null)
					{
						GraphicModel.Arc item = (GraphicModel.Arc)(objGeometry = CreateArc(points));
						GraphicModel.graphicModel.modelInfo.arcs.Add(item);
					}
					else
					{
						GraphicModel.Arc arc = (GraphicModel.Arc)objGeometry;
						EditArc(ref arc, points);
					}
				}
				else
				{
					GraphicModel.Arc arc2 = (GraphicModel.Arc)objGeometry;
					EditArc(ref arc2, points);
				}
				break;
			}
		}

		private GraphicModel.Point CreatePoint(PointF[] points, GraphicModel.Point.PointTypeEnum type)
		{
			try
			{
				GraphicModel.Point point = new GraphicModel.Point();
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = roi.getInsidePoints(points);
				}
				if (array == null || array.Length == 0)
				{
					return null;
				}
				TranslatePointsToWorld(array);
				if (mPoints == null)
				{
					return null;
				}
				switch (type)
				{
				case GraphicModel.Point.PointTypeEnum.MinPoint:
				{
					PointF pointF2 = mPoints.ToList().FirstOrDefault((MPoint x) => x.X == mPoints.ToList().Min((MPoint pnt) => pnt.X)).toPointF();
					point.x = pointF2.X;
					point.y = pointF2.Y;
					break;
				}
				case GraphicModel.Point.PointTypeEnum.MaxPoint:
				{
					PointF pointF = mPoints.ToList().FirstOrDefault((MPoint x) => x.X == mPoints.ToList().Max((MPoint pnt) => pnt.X)).toPointF();
					point.x = pointF.X;
					point.y = pointF.Y;
					break;
				}
				case GraphicModel.Point.PointTypeEnum.AverageZ:
				{
					double num = 0.0;
					for (int i = 0; i < mPoints.Length; i++)
					{
						num += mPoints[i].Y;
					}
					double y = num / (double)mPoints.Length;
					point.x = mPoints.ToList().FirstOrDefault((MPoint x) => x.Y == mPoints.ToList().Average((MPoint pnt) => pnt.Y)).toPointF()
						.X;
					point.y = y;
					break;
				}
				}
				point.edgePoints = MPoint.toPointF(mPoints);
				point.pointType = type;
				point.pntsToRegression = this;
				return point;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				return null;
			}
		}

		private void EditPoint(ref GraphicModel.Point point, PointF[] points)
		{
			try
			{
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = roi.getInsidePoints(points);
				}
				if (array == null || array.Length == 0)
				{
					return;
				}
				TranslatePointsToWorld(array, isEdit: true);
				if (mPoints == null)
				{
					return;
				}
				switch (point.pointType)
				{
				case GraphicModel.Point.PointTypeEnum.MinPoint:
				{
					PointF pointF3 = mPoints.ToList().FirstOrDefault((MPoint x) => x.X == mPoints.ToList().Min((MPoint pnt) => pnt.X)).toPointF();
					point.x = pointF3.X;
					point.y = pointF3.Y;
					break;
				}
				case GraphicModel.Point.PointTypeEnum.MaxPoint:
				{
					PointF pointF2 = mPoints.ToList().FirstOrDefault((MPoint x) => x.X == mPoints.ToList().Max((MPoint pnt) => pnt.X)).toPointF();
					point.x = pointF2.X;
					point.y = pointF2.Y;
					break;
				}
				case GraphicModel.Point.PointTypeEnum.AverageZ:
				{
					double num = 0.0;
					for (int i = 0; i < mPoints.Length; i++)
					{
						num += mPoints[i].Y;
					}
					double y = num / (double)mPoints.Length;
					PointF pointF = mPoints.ToList().FirstOrDefault((MPoint x) => x.Y == mPoints.ToList().Average((MPoint pnt) => pnt.Y)).toPointF();
					point.x = pointF.X;
					point.y = y;
					break;
				}
				}
				point.edgePoints = MPoint.toPointF(mPoints);
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		private GraphicModel.Segment CreateSegment(PointF[] points)
		{
			try
			{
				GraphicModel.Segment segment = new GraphicModel.Segment();
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = points;
				}
				if (array == null || array.Length == 0)
				{
					return null;
				}
				TranslatePointsToWorld(array);
				if (mPoints == null)
				{
					return null;
				}
				Math3D.Line line = new Math3D.Line();
				Math3D.createLine(mPoints.ToList(), out line);
				segment.start_x = (float)line.Start.X;
				segment.start_y = (float)line.Start.Y;
				segment.end_x = (float)line.End.X;
				segment.end_y = (float)line.End.Y;
				segment.edgePoints = MPoint.toPointF(mPoints);
				segment.segmentType = GraphicModel.Segment.SegmentTypeEnum.From_Regression;
				segment.pntsToRegression = this;
				return segment;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				return null;
			}
		}

		private void EditSegment(ref GraphicModel.Segment sgmnt, PointF[] points)
		{
			try
			{
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = points;
				}
				if (array != null && array.Length != 0)
				{
					TranslatePointsToWorld(array, isEdit: true);
					if (mPoints != null)
					{
						Math3D.Line line = new Math3D.Line();
						Math3D.createLine(mPoints.ToList(), out line);
						sgmnt.start_x = (float)line.Start.X;
						sgmnt.start_y = (float)line.Start.Y;
						sgmnt.end_x = (float)line.End.X;
						sgmnt.end_y = (float)line.End.Y;
						sgmnt.edgePoints = MPoint.toPointF(mPoints);
					}
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		private GraphicModel.Circle CreateCircle(PointF[] points)
		{
			try
			{
				GraphicModel.Circle circle = new GraphicModel.Circle();
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = points;
				}
				if (array == null || array.Length == 0)
				{
					return null;
				}
				TranslatePointsToWorld(array);
				if (mPoints == null)
				{
					return null;
				}
				Math3D.Circle circle2 = new Math3D.Circle();
				List<PointF> pointFs = new List<PointF>();
				mPoints.ToList().ForEach((MPoint mPoint) =>
				{
					pointFs.Add(mPoint.toPointF());
				});
				circle2 = Math3D.createCircle(pointFs);
				circle.radius = circle2.radius;
				circle.center_x = circle2.centerPoint.X;
				circle.center_y = circle2.centerPoint.Y;
				circle.edgePoints = pointFs.ToArray();
				circle.circleType = GraphicModel.Circle.CircleTypeEnum.From_Regression;
				circle.pntsToRegression = this;
				return circle;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				return null;
			}
		}

		private void EditCircle(ref GraphicModel.Circle circle, PointF[] points)
		{
			try
			{
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = points;
				}
				if (array == null || array.Length == 0)
				{
					return;
				}
				TranslatePointsToWorld(array, isEdit: true);
				if (mPoints != null)
				{
					Math3D.Circle circle2 = new Math3D.Circle();
					List<PointF> pointFs = new List<PointF>();
					mPoints.ToList().ForEach((MPoint mPoint) =>
					{
						pointFs.Add(mPoint.toPointF());
					});
					circle2 = Math3D.createCircle(pointFs);
					circle.radius = circle2.radius;
					circle.center_x = circle2.centerPoint.X;
					circle.center_y = circle2.centerPoint.Y;
					circle.edgePoints = pointFs.ToArray();
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}

		private GraphicModel.Arc CreateArc(PointF[] points)
		{
			try
			{
				GraphicModel.Arc arc = new GraphicModel.Arc();
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = points;
				}
				if (array == null || array.Length == 0)
				{
					return null;
				}
				TranslatePointsToWorld(array);
				if (mPoints == null)
				{
					return null;
				}
				Math3D.Arc arc2 = new Math3D.Arc();
				List<PointF> pointFs = new List<PointF>();
				mPoints.ToList().ForEach((MPoint mPoint) =>
				{
					pointFs.Add(mPoint.toPointF());
				});
				arc2 = Math3D.CreateArc(pointFs);
				arc.center_x = arc2.centerPoint.X;
				arc.center_y = arc2.centerPoint.Y;
				arc.radius = arc2.Radius;
				arc.angle_start = arc2.startAngle;
				arc.angle_end = arc2.endAngle;
				arc.edgePoints = pointFs.ToArray();
				arc.pntsToRegression = this;
				return arc;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				return null;
			}
		}

		private void EditArc(ref GraphicModel.Arc arc, PointF[] points)
		{
			try
			{
				PointF[] array = null;
				if (polygon != null)
				{
					array = polygon.getInsidePoints(points);
				}
				else if (roi != null)
				{
					array = points;
				}
				if (array == null || array.Length == 0)
				{
					return;
				}
				TranslatePointsToWorld(array, isEdit: true);
				if (mPoints != null)
				{
					Math3D.Arc arc2 = new Math3D.Arc();
					List<PointF> pointFs = new List<PointF>();
					mPoints.ToList().ForEach((MPoint mPoint) =>
					{
						pointFs.Add(mPoint.toPointF());
					});
					arc2 = Math3D.CreateArc(pointFs);
					arc.center_x = arc2.centerPoint.X;
					arc.center_y = arc2.centerPoint.Y;
					arc.radius = arc2.Radius;
					arc.angle_start = arc2.startAngle;
					arc.angle_end = arc2.endAngle;
					arc.edgePoints = pointFs.ToArray();
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
			}
		}
	}
}
