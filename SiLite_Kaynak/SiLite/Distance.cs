using System;

namespace SiLite
{
	[Serializable]
	public class Distance : IDisposable
	{
		public GraphicModel.Intersection[] interSectionPoints;

		public GraphicModel.Segment[] segments;

		public GraphicModel.Circle[] circles;

		public GraphicModel.Arc[] arcs;

		public ConstructedSegment[] constructedSegments;

		public GraphicModel.Point[] points;

		public Plane3d[] planes;

		public StereoTriangulation[] stereoTriangs;

		public ModelFinder[] modFinders;

		public PatternMatcher[] patternMatchers;

		public DataMatrix[] dataMatrixes;

		public TesseractOcr[] tesseracts;

		public AnomalyDetector[] anomalyDetectors;

		public DistanceTypeEnum type;

		public double result;

		public Tolerance tolerance;

		public double pixeltoWorldAddition = 1.0;

		public double pixeltoWorldMultiply = 1.0;

		~Distance()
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
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Circle circle1)
		{
			circles = new GraphicModel.Circle[1];
			circles[0] = circle1;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref PatternMatcher pattern)
		{
			patternMatchers = new PatternMatcher[1];
			patternMatchers[0] = pattern;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref DataMatrix dMatrix)
		{
			dataMatrixes = new DataMatrix[1];
			dataMatrixes[0] = dMatrix;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref TesseractOcr ocr)
		{
			tesseracts = new TesseractOcr[1];
			tesseracts[0] = ocr;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref AnomalyDetector anomaly)
		{
			anomalyDetectors = new AnomalyDetector[1];
			anomalyDetectors[0] = anomaly;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Arc arc1)
		{
			arcs = new GraphicModel.Arc[1];
			arcs[0] = arc1;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Point point1, ref GraphicModel.Point point2)
		{
			points = new GraphicModel.Point[2];
			points[0] = point1;
			points[1] = point2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref StereoTriangulation triang_0, ref StereoTriangulation triang_1)
		{
			stereoTriangs = new StereoTriangulation[2];
			stereoTriangs[0] = triang_0;
			stereoTriangs[1] = triang_1;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Point point1, ref GraphicModel.Point point2, ref GraphicModel.Point point3)
		{
			points = new GraphicModel.Point[3];
			points[0] = point1;
			points[1] = point2;
			points[2] = point3;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Point point1)
		{
			points = new GraphicModel.Point[1];
			points[0] = point1;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Circle circle1, ref GraphicModel.Circle circle2)
		{
			circles = new GraphicModel.Circle[2];
			circles[0] = circle1;
			circles[1] = circle2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Intersection int1, ref GraphicModel.Intersection int2)
		{
			interSectionPoints = new GraphicModel.Intersection[2];
			interSectionPoints[0] = int1;
			interSectionPoints[1] = int2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Segment segment1, ref GraphicModel.Segment segment2)
		{
			segments = new GraphicModel.Segment[2];
			segments[0] = segment1;
			segments[1] = segment2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref ConstructedSegment segment1, ref ConstructedSegment segment2)
		{
			constructedSegments = new ConstructedSegment[2];
			constructedSegments[0] = segment1;
			constructedSegments[1] = segment2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref ConstructedSegment segment1, ref GraphicModel.Segment segment2)
		{
			constructedSegments = new ConstructedSegment[1];
			segments = new GraphicModel.Segment[1];
			constructedSegments[0] = segment1;
			segments[0] = segment2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Segment segment, ref GraphicModel.Circle circle)
		{
			segments = new GraphicModel.Segment[1];
			circles = new GraphicModel.Circle[1];
			segments[0] = segment;
			circles[0] = circle;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref Plane3d plane, ref ModelFinder mf)
		{
			planes = new Plane3d[1];
			modFinders = new ModelFinder[1];
			planes[0] = plane;
			modFinders[0] = mf;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref Plane3d plane1, ref Plane3d plane2)
		{
			planes = new Plane3d[2];
			planes[0] = plane1;
			planes[1] = plane2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref ModelFinder mf)
		{
			modFinders = new ModelFinder[1];
			modFinders[0] = mf;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref ModelFinder mf, ref ModelFinder mf2)
		{
			modFinders = new ModelFinder[2];
			modFinders[0] = mf;
			modFinders[1] = mf2;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref Plane3d plane)
		{
			planes = new Plane3d[1];
			planes[0] = plane;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref Plane3d plane, ref StereoTriangulation stereoTriang)
		{
			planes = new Plane3d[1];
			stereoTriangs = new StereoTriangulation[1];
			planes[0] = plane;
			stereoTriangs[0] = stereoTriang;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref StereoTriangulation stereoTriang)
		{
			stereoTriangs = new StereoTriangulation[1];
			stereoTriangs[0] = stereoTriang;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref ConstructedSegment segment, ref GraphicModel.Circle circle)
		{
			constructedSegments = new ConstructedSegment[1];
			circles = new GraphicModel.Circle[1];
			constructedSegments[0] = segment;
			circles[0] = circle;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Segment segment, ref GraphicModel.Intersection interPoint)
		{
			segments = new GraphicModel.Segment[1];
			interSectionPoints = new GraphicModel.Intersection[1];
			segments[0] = segment;
			interSectionPoints[0] = interPoint;
			type = type_;
			tolerance = new Tolerance();
		}

		public Distance(DistanceTypeEnum type_, ref GraphicModel.Arc arc1, ref GraphicModel.Arc arc2)
		{
			arcs = new GraphicModel.Arc[2];
			arcs[0] = arc1;
			arcs[1] = arc2;
			type = type_;
			tolerance = new Tolerance();
		}
	}
}
