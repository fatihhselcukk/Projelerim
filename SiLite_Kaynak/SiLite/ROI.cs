using System;
using System.Collections.Generic;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public class ROI : IDisposable
	{
		public static int Counter;

		private Point startPoint;

		private Point endPoint;

		public PointF actualStartPoint;

		public PointF actualEndPoint;

		public double degree;

		private float rectHeight;

		public float scale;

		private string ID;

		public int laneSize = 10;

		private bool SubPixelAccurate;

		public Color roiColor;

		public bool isRoiSelected;

		public bool isRelatedAnotherROI;

		public bool isRelatedSecondROI;

		public double angle;

		private ROI RelatedROI;

		private ROI RelatedSecondROI;

		private Polygon polygon;

		public int subRegionNumber = 50;

		public PointF[] edgePoints;

		public int edgeSmoothness = 50;

		public float edgeValueMin = 2f;

		public Segment segment;

		public Math3D.Circle circle;

		public Math3D.Circle joinedCircle;

		public Segment joinedSegment;

		public Math3D.Arc arc;

		public IntersectionPoint intersectionPoint;

		public IntersectionPoint intersectionPoint2;

		public MinMaxPoint maxPoint;

		public MinMaxPoint minPoint;

		public LeftFallingEdgePoint leftFallingEdgePoint;

		public RightFallingEdgePoint rightFallingEdgePoint;

		public OCR ocr;

		public ModelFinder modFinder;

		public BlobFinder blobFinder;

		internal SearchDirectionEnum SearchDirection;

		internal EdgeDetectAlgorithmEnum EdgeDetectType;

		internal SubPixelSamplingEnum SubPixelSampling;

		internal EdgeDetectTypeEnum EdgeFinderType;

		public float angleInRad => (float)(degree * Math.PI / 180.0);

		public Point getFirstPoint => new Point((int)((float)startPoint.X / scale), (int)((float)startPoint.Y / scale));

		public Point getSecondPoint => new Point((int)((float)endPoint.X / scale), (int)((float)endPoint.Y / scale));

		public float getRectHeight => rectHeight / scale;

		public double getRectWidth => CalculateLineLength(startPoint, endPoint) / (double)scale;

		public Point setStartPoint
		{
			set
			{
				startPoint = value;
			}
		}

		public Point setEndPoint
		{
			set
			{
				endPoint = value;
			}
		}

		public Point getEndPoint => endPoint;

		public Point getStartPoint => startPoint;

		public float setRectHeight
		{
			set
			{
				rectHeight = value;
			}
		}

		public float getRectHeightWithoutScale => rectHeight;

		public double getRectWidthtWithoutScale => CalculateLineLengthWithoutScale(startPoint, endPoint);

		public Rectangle getRect => new Rectangle(getFirstPoint.X, getFirstPoint.Y, (int)getRectWidth, (int)getRectHeight);

		public Rectangle getRectWithoutScale => new Rectangle(startPoint.X, startPoint.Y, (int)CalculateLineLengthWithoutScale(startPoint, endPoint), (int)rectHeight);

		internal Rectangle getTopleftCorner => new Rectangle(startPoint.X - 5, startPoint.Y - 5, 10, 10);

		internal Rectangle getBottomRightCorner => new Rectangle(endPoint.X - 5, endPoint.Y - 5, 10, 10);

		internal Rectangle getMoveCornerBottomLeft => new Rectangle(startPoint.X - 5, (int)((float)startPoint.Y + rectHeight - 5f), 10, 10);

		internal Rectangle getPropertyTopRightCorner => new Rectangle(startPoint.X + (int)CalculateLineLengthWithoutScale(startPoint, endPoint) - 5, startPoint.Y - 5, 10, 10);

		internal string getRoiID => ID;

		internal bool isSubPixelAccurate
		{
			get
			{
				return SubPixelAccurate;
			}
			set
			{
				SubPixelAccurate = value;
			}
		}

		internal Color getRoiColor
		{
			get
			{
				if (isRoiSelected)
				{
					return Color.MediumVioletRed;
				}
				return Color.LimeGreen;
			}
		}

		internal Point getSegmentStartPoint => new Point((int)segment.getStartPoint.X, (int)segment.getStartPoint.Y);

		internal Point getSegmentEndPoint => new Point((int)segment.getEndPoint.X, (int)segment.getEndPoint.Y);

		internal ROI getSetRelatedROI
		{
			get
			{
				return RelatedROI;
			}
			set
			{
				RelatedROI = value;
				isRelatedAnotherROI = true;
			}
		}

		internal ROI getSetRelatedSecondROI
		{
			get
			{
				return RelatedSecondROI;
			}
			set
			{
				RelatedSecondROI = value;
				isRelatedSecondROI = true;
			}
		}

		internal bool hasAConstruction
		{
			get
			{
				if (segment == null && joinedSegment == null && circle == null && joinedCircle == null)
				{
					return arc != null;
				}
				return true;
			}
		}

		public ROI()
		{
		}

		public ROI(Point p1, Point p2, double dgre, float rectangleHeight, float scl)
		{
			startPoint = p1;
			endPoint = p2;
			degree = dgre;
			rectHeight = rectangleHeight;
			scale = scl;
			SearchDirection = SearchDirectionEnum.Horizontal;
			EdgeDetectType = EdgeDetectAlgorithmEnum.Any;
			EdgeFinderType = EdgeDetectTypeEnum.PREWITT;
			ID = Counter.ToString();
			roiColor = Color.LimeGreen;
			subRegionNumber = (int)(CalculateLineLength(startPoint, endPoint) / (double)scale / 2.0);
			edgeValueMin = Config.conf.defaultEdgeStrength;
			Counter++;
		}

		public ROI(Point p1, Point p2, double dgre, float rectangleHeight, float scl, bool isVertical)
		{
			if (!isVertical)
			{
				startPoint = p1;
				endPoint = p2;
				degree = dgre;
				rectHeight = rectangleHeight;
				scale = scl;
				subRegionNumber = (int)(CalculateLineLength(startPoint, endPoint) / (double)scale / 2.0);
				edgeValueMin = Config.conf.defaultEdgeStrength;
			}
			else
			{
				startPoint = new Point((int)((double)p1.X * Math.Sin(dgre) * (double)rectangleHeight), (int)((float)p1.Y + rectangleHeight));
				endPoint = p1;
				degree = dgre;
				rectHeight = Math.Abs(p2.X - p1.X);
				scale = scl;
				subRegionNumber = (int)(getRectHeight / 2f);
				edgeValueMin = Config.conf.defaultEdgeStrength;
			}
		}

		public void SetActualToRealStartPoint()
		{
			int x = (int)Math.Round(actualStartPoint.X * scale, 0);
			int y = (int)Math.Round(actualStartPoint.Y * scale, 0);
			startPoint = new Point(x, y);
		}

		public void SetActualToRealEndPoint()
		{
			int x = (int)Math.Round(actualEndPoint.X * scale, 0);
			int y = (int)Math.Round(actualEndPoint.Y * scale, 0);
			endPoint = new Point(x, y);
		}

		public PointF[] getInsidePoints(PointF[] laserPoints)
		{
			if (polygon == null)
			{
				List<PointF> list = new List<PointF>();
				list.Add(new PointF(getRect.Left, getRect.Top));
				list.Add(new PointF(getRect.Right, getRect.Top));
				list.Add(new PointF(getRect.Right, getRect.Bottom));
				list.Add(new PointF(getRect.Left, getRect.Bottom));
				polygon = new Polygon(list.ToArray());
			}
			List<PointF> list2 = new List<PointF>();
			for (int i = 0; i < laserPoints.Length; i++)
			{
				if (polygon.PointInPolygon(laserPoints[i].X, laserPoints[i].Y))
				{
					list2.Add(laserPoints[i]);
				}
			}
			return list2.ToArray();
		}

		private double CalculateLineLength(Point p1, Point p2)
		{
			if (degree == 0.0)
			{
				return Math.Abs(p1.X - p2.X);
			}
			double x = Math.Abs(p2.X - p1.X);
			double x2 = Math.Abs(p2.Y - p1.Y);
			return Math.Sqrt(Math.Pow(x, 2.0) + Math.Pow(x2, 2.0)) / (double)scale;
		}

		private double CalculateLineLengthWithoutScale(Point p1, Point p2)
		{
			if (degree == 0.0)
			{
				return Math.Abs(p1.X - p2.X);
			}
			double x = Math.Abs(p2.X - p1.X);
			double x2 = Math.Abs(p2.Y - p1.Y);
			return Math.Sqrt(Math.Pow(x, 2.0) + Math.Pow(x2, 2.0));
		}

		public Rectangle getRectOnZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			double num = CalculateLineLengthWithoutScale(startPoint, endPoint);
			return new Rectangle((int)((float)(startPoint.X - pBoxWidth / 2) * zoomScl + panX), (int)((float)(startPoint.Y - pBoxHeight / 2) * zoomScl + panY), (int)(num * (double)zoomScl), (int)(rectHeight * zoomScl));
		}

		public Rectangle getTopLeftCornerOnZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			CalculateLineLengthWithoutScale(startPoint, endPoint);
			return new Rectangle((int)((float)(startPoint.X - pBoxWidth / 2) * zoomScl + panX - 4f), (int)((float)(startPoint.Y - pBoxHeight / 2) * zoomScl + panY - 4f), 8, 8);
		}

		public Rectangle getBottomRightCornerZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			CalculateLineLengthWithoutScale(startPoint, endPoint);
			return new Rectangle((int)((float)(endPoint.X - pBoxWidth / 2) * zoomScl + panX - 4f), (int)((float)(endPoint.Y - pBoxHeight / 2) * zoomScl + panY - 4f), 8, 8);
		}

		public Rectangle getMoveCornerBottomLeftZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			CalculateLineLengthWithoutScale(startPoint, endPoint);
			return new Rectangle((int)((float)(startPoint.X - pBoxWidth / 2) * zoomScl + panX - 4f), (int)(((float)startPoint.Y + rectHeight - (float)(pBoxHeight / 2)) * zoomScl + panY - 4f), 8, 8);
		}

		public Rectangle getPropertyTopRightCornerOnZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			double num = CalculateLineLengthWithoutScale(startPoint, endPoint);
			return new Rectangle((int)(((double)startPoint.X + num - (double)(pBoxWidth / 2)) * (double)zoomScl + (double)panX - 4.0), (int)((float)(startPoint.Y - pBoxHeight / 2) * zoomScl + panY - 4f), 8, 8);
		}

		public PointF getCenterPoint(float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			float num = (float)(CalculateLineLengthWithoutScale(startPoint, endPoint) / 2.0);
			float num2 = ((float)startPoint.Y - (float)endPoint.Y) / 2f;
			return new PointF(((float)startPoint.X + num - (float)(pBoxWidth / 2)) * zoomScl + panX, ((float)startPoint.Y - num2 - (float)(pBoxHeight / 2)) * zoomScl + panY);
		}

		~ROI()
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
				segment = null;
				circle = null;
				joinedCircle = null;
				joinedSegment = null;
				arc = null;
				intersectionPoint = null;
				intersectionPoint2 = null;
				maxPoint = null;
				minPoint = null;
				leftFallingEdgePoint = null;
				rightFallingEdgePoint = null;
				ocr = null;
			}
		}
	}
}
