using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	internal class Measure
	{
		public static Measure meas;

		public static bool isCircleMarkerCreated;

		public static Measure CreateAsSingleton()
		{
			if (meas == null)
			{
				meas = new Measure();
			}
			return meas;
		}

		private MIL_ID ConvertToMILBuffer(Bitmap Bmp, MIL_ID MilSystem)
		{
			MIL_ID BufIdPtr = MIL.M_NULL;
			_ = (MIL_INT)0;
			try
			{
				IntPtr scan = Bmp.LockBits(new Rectangle(0, 0, Bmp.Width, Bmp.Height), ImageLockMode.ReadWrite, PixelFormat.Format8bppIndexed).Scan0;
				MIL.MbufCreate2d(MilSystem, Bmp.Width, Bmp.Height, 8, 20L, 65536L, 268435456, (ulong)(long)scan, ref BufIdPtr);
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return BufIdPtr;
		}

		public bool ExecuteRoi(ref ROI roi)
		{
			bool result = false;
			MIL_ID MarkerIdPtr = MIL.M_NULL;
			MIL_ID imageBufId = MIL.M_NULL;
			if (StartMeasurement.SelectedCamera != null)
			{
				// Önce null kontrolü, sonra kullanım (bulgu 2-2); getImage zaten kopya döner
				Image<Gray, byte> image = StartMeasurement.SelectedCamera.getImage;
				if (image == null || image.Bitmap == null)
				{
					image?.Dispose();
					UpdateErrorInfo.ShowOnRunInfo("Kamera Image NULL !!!", clearBeforeText: false, isFault: false);
					Thread.Sleep(1000);
					return false;
				}
				using (image)
				{
					imageBufId = ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
				}
			}
			MIL.MmeasAllocMarker(StartMeasurement.MilSystem, 2L, 268435456L, ref MarkerIdPtr);
			MIL.MmeasSetMarker(MarkerIdPtr, 37888L, roi.getFirstPoint.X, roi.getFirstPoint.Y);
			MIL.MmeasSetMarker(MarkerIdPtr, 41984L, roi.getRectWidth, roi.getRectHeight);
			MIL.MmeasSetMarker(MarkerIdPtr, 16384L, (int)roi.EdgeDetectType, MIL.M_NULL);
			MIL.MmeasSetMarker(MarkerIdPtr, 9216L, (int)roi.SearchDirection, MIL.M_NULL);
			MIL.MmeasSetMarker(MarkerIdPtr, 62464L, 180.0 - roi.angle, (long)MIL.M_NULL);
			if (roi.EdgeFinderType == 0)
			{
				MIL.MmeasSetMarker(MarkerIdPtr, 1046L, 9437192, MIL.M_NULL);
			}
			else
			{
				MIL.MmeasSetMarker(MarkerIdPtr, 1046L, (double)roi.EdgeFinderType, (long)MIL.M_NULL);
			}
			MIL.MmeasSetMarker(MarkerIdPtr, 218L, roi.subRegionNumber, MIL.M_NULL);
			MIL.MmeasSetMarker(MarkerIdPtr, 87040L, roi.edgeValueMin, (long)MIL.M_NULL);
			MIL.MmeasSetMarker(MarkerIdPtr, 108L, roi.edgeSmoothness, MIL.M_NULL);
			MIL.MmeasFindMarker(268435456, imageBufId, MarkerIdPtr, 268435456L);
			double FirstResultArrayPtr = 0.0;
			MIL.MmeasGetResult(MarkerIdPtr, 185344L, ref FirstResultArrayPtr);
			roi.edgePoints = new PointF[(int)FirstResultArrayPtr];
			double[] array = new double[(int)FirstResultArrayPtr];
			double[] array2 = new double[(int)FirstResultArrayPtr];
			MIL.MmeasGetResult(MarkerIdPtr, 220L, array, array2);
			for (int i = 0; i < roi.edgePoints.Length; i++)
			{
				roi.edgePoints[i] = new PointF((float)array[i], (float)array2[i]);
			}
			return result;
		}

		public bool CreateSegment(ROI roi)
		{
			bool flag = false;
			if (roi == null)
			{
				return false;
			}
			if (roi.edgePoints == null)
			{
				return false;
			}
			if (roi.edgePoints.Length == 0)
			{
				return false;
			}
			try
			{
				Math3D.Line line = new Math3D.Line();
				if (roi.segment == null)
				{
					Math3D.createLine(roi.edgePoints.ToList(), out line);
					roi.segment = new Segment(new PointF((float)line.Start.X, (float)line.Start.Y), new PointF((float)line.End.X, (float)line.End.Y));
				}
				else
				{
					Math3D.createLine(roi.edgePoints.ToList(), out line);
					roi.segment.startPoint = new PointF((float)line.Start.X, (float)line.Start.Y);
					roi.segment.endPoint = new PointF((float)line.End.X, (float)line.End.Y);
				}
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				MessageBox.Show(ex.Message);
			}
			return flag;
		}

		public ConstructedSegment CreateConstructedSegmentTwoPoints(IntersectionPoint pnt1, IntersectionPoint pnt2)
		{
			return new ConstructedSegment(ref pnt1, ref pnt2);
		}

		public bool CreateSegmentMulti(ROI roi1, ROI roi2)
		{
			bool flag = false;
			if (roi1 == null)
			{
				return false;
			}
			if (roi2 == null)
			{
				return false;
			}
			if (roi1.edgePoints == null)
			{
				return false;
			}
			if (roi1.edgePoints.Length == 0)
			{
				return false;
			}
			if (roi2.edgePoints == null)
			{
				return false;
			}
			if (roi2.edgePoints.Length == 0)
			{
				return false;
			}
			Math3D.Line line = new Math3D.Line();
			PointF[] array = new PointF[roi1.edgePoints.Length + roi2.edgePoints.Length];
			try
			{
				roi1.edgePoints.CopyTo(array, 0);
				roi2.edgePoints.CopyTo(array, roi1.edgePoints.Length);
				Math3D.createLine(array.ToList(), out line);
				if (roi1.joinedSegment == null)
				{
					roi1.joinedSegment = new Segment(new PointF((float)line.Start.X, (float)line.Start.Y), new PointF((float)line.End.X, (float)line.End.Y));
					roi2.joinedSegment = new Segment(new PointF((float)line.Start.X, (float)line.Start.Y), new PointF((float)line.End.X, (float)line.End.Y));
					roi1.segment = null;
					roi2.segment = null;
					roi1.getSetRelatedROI = roi2;
					roi2.getSetRelatedROI = roi1;
				}
				else
				{
					Segment segment = new Segment(new PointF((float)line.Start.X, (float)line.Start.Y), new PointF((float)line.End.X, (float)line.End.Y));
					roi1.joinedSegment.startPoint = segment.startPoint;
					roi1.joinedSegment.endPoint = segment.endPoint;
					roi2.joinedSegment.startPoint = segment.startPoint;
					roi2.joinedSegment.endPoint = segment.endPoint;
					roi1.segment = null;
					roi2.segment = null;
					roi1.getSetRelatedROI = roi2;
					roi2.getSetRelatedROI = roi1;
				}
				flag = true;
			}
			catch (Exception ex)
			{
				flag = false;
				MessageBox.Show(ex.Message);
			}
			return flag;
		}

		public bool CreateCircle(ROI roi)
		{
			bool result = false;
			try
			{
				if (roi.circle == null)
				{
					roi.circle = new Math3D.Circle(Math3D.createCircle(roi.edgePoints.ToList()));
					roi.arc = null;
				}
				else
				{
					Math3D.Circle circle = Math3D.createCircle(roi.edgePoints.ToList());
					roi.circle.centerPoint = circle.centerPoint;
					roi.circle.radius = circle.radius;
					roi.arc = null;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return result;
		}

		public bool CreateCircleFromMultiArc(ROI roi1, ROI roi2, ROI roi3 = null)
		{
			bool result = false;
			if (roi1.edgePoints == null)
			{
				return false;
			}
			if (roi2.edgePoints == null)
			{
				return false;
			}
			PointF[] array = new PointF[roi1.edgePoints.Length + roi2.edgePoints.Length];
			if (roi1.edgePoints == null)
			{
				return false;
			}
			if (roi2.edgePoints == null)
			{
				return false;
			}
			try
			{
				roi1.edgePoints.CopyTo(array, 0);
				roi2.edgePoints.CopyTo(array, roi1.edgePoints.Length);
				roi1.joinedCircle = new Math3D.Circle(Math3D.createCircle(array.ToList()));
				roi2.joinedCircle = new Math3D.Circle(Math3D.createCircle(array.ToList()));
				roi1.getSetRelatedROI = roi2;
				roi2.getSetRelatedROI = roi1;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return result;
		}

		public bool CreateArc(ROI roi)
		{
			bool flag = false;
			try
			{
				if (roi.arc == null)
				{
					roi.arc = Math3D.CreateArc(roi.edgePoints.ToList());
					roi.circle = null;
				}
				else
				{
					Math3D.Arc arc = Math3D.CreateArc(roi.edgePoints.ToList());
					roi.arc.centerPoint = arc.centerPoint;
					roi.arc.endAngle = arc.endAngle;
					roi.arc.Radius = arc.Radius;
					roi.arc.startAngle = arc.startAngle;
					roi.circle = null;
				}
				return true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				return false;
			}
		}

		public bool CreateSegToSegIntersection(ROI roi1, ROI roi2)
		{
			bool result = false;
			if (roi1.segment == null)
			{
				return false;
			}
			if (roi2.segment == null)
			{
				return false;
			}
			PointF intersection = default;
			try
			{
				bool lines_intersect;
				bool segments_intersect;
				PointF close_p;
				PointF close_p2;
				if (roi1.segment != null && roi2.segment != null)
				{
					Math3D.FindIntersection(roi1.segment.getStartPoint, roi1.segment.getEndPoint, roi2.segment.getStartPoint, roi2.segment.getEndPoint, out lines_intersect, out segments_intersect, out intersection, out close_p, out close_p2);
				}
				else if (roi1.joinedSegment != null && roi2.joinedSegment != null)
				{
					Math3D.FindIntersection(roi1.joinedSegment.getStartPoint, roi1.joinedSegment.getEndPoint, roi2.joinedSegment.getStartPoint, roi2.joinedSegment.getEndPoint, out lines_intersect, out segments_intersect, out intersection, out close_p, out close_p2);
				}
				if (roi1.intersectionPoint == null && roi2.intersectionPoint == null)
				{
					roi1.intersectionPoint = new IntersectionPoint(intersection, roi1, roi2);
					roi2.intersectionPoint = roi1.intersectionPoint;
					roi1.getSetRelatedROI = roi2;
					roi2.getSetRelatedROI = roi1;
				}
				else if (roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI && !roi2.isRelatedSecondROI && !roi1.isRelatedSecondROI)
				{
					roi1.intersectionPoint.point = intersection;
					roi2.intersectionPoint.point = intersection;
				}
				else if (roi1.isRelatedSecondROI)
				{
					roi1.intersectionPoint2.point = intersection;
					roi2.intersectionPoint.point = intersection;
				}
				else if (roi2.isRelatedSecondROI)
				{
					roi1.intersectionPoint.point = intersection;
					roi2.intersectionPoint2.point = intersection;
				}
				if (roi1.isRelatedAnotherROI && !roi2.isRelatedAnotherROI)
				{
					if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
					{
						roi1.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
						roi2.intersectionPoint = roi1.intersectionPoint2;
						roi1.getSetRelatedSecondROI = roi2;
						roi2.getSetRelatedROI = roi1;
					}
					else
					{
						roi1.intersectionPoint2.point = intersection;
						roi2.intersectionPoint.point = intersection;
					}
				}
				else if (!roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI)
				{
					if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
					{
						roi2.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
						roi1.intersectionPoint = roi2.intersectionPoint2;
						roi2.getSetRelatedSecondROI = roi1;
						roi1.getSetRelatedROI = roi2;
					}
					else
					{
						roi2.intersectionPoint2.point = intersection;
						roi1.intersectionPoint.point = intersection;
					}
				}
				result = true;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			return result;
		}

		public bool CreateCircleToSegmentIntersection(ROI roi1, ROI roi2)
		{
			bool result = false;
			try
			{
				PointF intersection;
				PointF intersection2;
				if (roi1.arc != null && roi2.segment != null)
				{
					Math3D.FindLineCircleIntersections(roi1.arc.centerPoint.X, roi1.arc.centerPoint.Y, (float)roi1.arc.Radius, roi2.segment.getStartPoint, roi2.segment.getEndPoint, out intersection, out intersection2);
					if (roi1.intersectionPoint == null && roi2.intersectionPoint == null)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection2, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						else
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						roi1.getSetRelatedROI = roi2;
						roi2.getSetRelatedROI = roi1;
					}
					else if (roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI && !roi2.isRelatedSecondROI && !roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
						else
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
					}
					else if (roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
					}
					else if (roi2.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint2.point = intersection;
						}
						else
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint2.point = intersection2;
						}
					}
					if (roi1.isRelatedAnotherROI && !roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							else
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							roi1.getSetRelatedSecondROI = roi2;
							roi2.getSetRelatedROI = roi1;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
					}
					else if (!roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							else
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							roi2.getSetRelatedSecondROI = roi1;
							roi1.getSetRelatedROI = roi2;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi2.intersectionPoint2.point = intersection2;
							roi1.intersectionPoint.point = intersection2;
						}
						else
						{
							roi2.intersectionPoint2.point = intersection;
							roi1.intersectionPoint.point = intersection;
						}
					}
				}
				else if (roi1.segment != null && roi2.arc != null)
				{
					Math3D.FindLineCircleIntersections(roi2.arc.centerPoint.X, roi2.arc.centerPoint.Y, (float)roi2.arc.Radius, roi1.segment.getStartPoint, roi1.segment.getEndPoint, out intersection, out intersection2);
					if (roi1.intersectionPoint == null && roi2.intersectionPoint == null)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						else
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection2, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						roi1.getSetRelatedROI = roi2;
						roi2.getSetRelatedROI = roi1;
					}
					else if (roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI && !roi2.isRelatedSecondROI && !roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
						else
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
					}
					else if (roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
					}
					else if (roi2.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint2.point = intersection;
						}
						else
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint2.point = intersection2;
						}
					}
					if (roi1.isRelatedAnotherROI && !roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							else
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							roi1.getSetRelatedSecondROI = roi2;
							roi2.getSetRelatedROI = roi1;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
					}
					else if (!roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							else
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							roi2.getSetRelatedSecondROI = roi1;
							roi1.getSetRelatedROI = roi2;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi2.intersectionPoint2.point = intersection;
							roi1.intersectionPoint.point = intersection;
						}
						else
						{
							roi2.intersectionPoint2.point = intersection2;
							roi1.intersectionPoint.point = intersection2;
						}
					}
				}
				else if (roi1.segment != null && roi2.circle != null)
				{
					Math3D.FindLineCircleIntersections(roi2.circle.centerPoint.X, roi2.circle.centerPoint.Y, (float)roi2.circle.radius, roi1.segment.getStartPoint, roi1.segment.getEndPoint, out intersection, out intersection2);
					if (roi1.intersectionPoint == null && roi2.intersectionPoint == null)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						else
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection2, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						roi1.getSetRelatedROI = roi2;
						roi2.getSetRelatedROI = roi1;
					}
					else if (roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI && !roi2.isRelatedSecondROI && !roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
						else
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
					}
					else if (roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
					}
					else if (roi2.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint2.point = intersection;
						}
						else
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint2.point = intersection2;
						}
					}
					if (roi1.isRelatedAnotherROI && !roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							else
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							roi1.getSetRelatedSecondROI = roi2;
							roi2.getSetRelatedROI = roi1;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
					}
					else if (!roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							else
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							roi2.getSetRelatedSecondROI = roi1;
							roi1.getSetRelatedROI = roi2;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi2.intersectionPoint2.point = intersection;
							roi1.intersectionPoint.point = intersection;
						}
						else
						{
							roi2.intersectionPoint2.point = intersection2;
							roi1.intersectionPoint.point = intersection2;
						}
					}
				}
				else if (roi1.circle != null && roi2.segment != null)
				{
					Math3D.FindLineCircleIntersections(roi1.circle.centerPoint.X, roi1.circle.centerPoint.Y, (float)roi1.circle.radius, roi2.segment.getStartPoint, roi2.segment.getEndPoint, out intersection, out intersection2);
					if (roi1.intersectionPoint == null && roi2.intersectionPoint == null)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection2, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						else
						{
							roi1.intersectionPoint = new IntersectionPoint(intersection, roi1, roi2);
							roi2.intersectionPoint = roi1.intersectionPoint;
						}
						roi1.getSetRelatedROI = roi2;
						roi2.getSetRelatedROI = roi1;
					}
					else if (roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI && !roi2.isRelatedSecondROI && !roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
						else
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
					}
					else if (roi1.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
					}
					else if (roi2.isRelatedSecondROI)
					{
						if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint.point = intersection;
							roi2.intersectionPoint2.point = intersection;
						}
						else
						{
							roi1.intersectionPoint.point = intersection2;
							roi2.intersectionPoint2.point = intersection2;
						}
					}
					if (roi1.isRelatedAnotherROI && !roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							else
							{
								roi1.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi2.intersectionPoint = roi1.intersectionPoint2;
							}
							roi1.getSetRelatedSecondROI = roi2;
							roi2.getSetRelatedROI = roi1;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi1.intersectionPoint2.point = intersection2;
							roi2.intersectionPoint.point = intersection2;
						}
						else
						{
							roi1.intersectionPoint2.point = intersection;
							roi2.intersectionPoint.point = intersection;
						}
					}
					else if (!roi1.isRelatedAnotherROI && roi2.isRelatedAnotherROI)
					{
						if (roi1.intersectionPoint2 == null && roi2.intersectionPoint2 == null)
						{
							if (roi1.getStartPoint.X < roi2.getStartPoint.X)
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection2, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							else
							{
								roi2.intersectionPoint2 = new IntersectionPoint(intersection, roi1, roi2);
								roi1.intersectionPoint = roi2.intersectionPoint2;
							}
							roi2.getSetRelatedSecondROI = roi1;
							roi1.getSetRelatedROI = roi2;
						}
						else if (roi1.getStartPoint.X < roi2.getStartPoint.X)
						{
							roi2.intersectionPoint2.point = intersection2;
							roi1.intersectionPoint.point = intersection2;
						}
						else
						{
							roi2.intersectionPoint2.point = intersection;
							roi1.intersectionPoint.point = intersection;
						}
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				result = false;
			}
			return result;
		}
	}
}
