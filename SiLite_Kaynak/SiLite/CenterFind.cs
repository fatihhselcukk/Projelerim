using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	[Serializable]
	public class CenterFind : IDisposable
	{
		public ROI roi;

		public double targetPosition;

		public List<laserPositions> laserPoses;

		private MPoint[] mPoints;

		~CenterFind()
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
				laserPoses = null;
				mPoints = null;
			}
		}

		public void checkEdgePoints(PointF[] laserPoints)
		{
			if (roi == null)
			{
				return;
			}
			PointF[] insidePoints = roi.getInsidePoints(laserPoints);
			if (insidePoints != null && insidePoints.Length != 0)
			{
				TranslatePointsToWorld(insidePoints);
				Math3D.createLine(mPoints.ToList(), out var line);
				Segment segment = new Segment(line.getStart, line.getEnd);
				laserPositions item = new laserPositions
				{
					segment = segment,
					scaleValue = StartMeasurement.yScaleValue
				};
				if (laserPoses == null)
				{
					laserPoses = new List<laserPositions>();
				}
				laserPoses.Add(item);
			}
		}

		public double GetMaxEdge()
		{
			if (laserPoses != null && laserPoses.Count > 0)
			{
				List<PointF> list = new List<PointF>();
				for (int i = 0; i < laserPoses.Count; i++)
				{
					list.Add(laserPoses[i].segment.getCenterPoint);
				}
				float maxX = list.Max((PointF val) => val.X);
				PointF maxCenterPoint = list.FirstOrDefault((PointF value) => value.X == maxX);
				return laserPoses.FirstOrDefault((laserPositions x) => x.segment.getCenterPoint == maxCenterPoint).scaleValue;
			}
			return 0.0;
		}

		public void checkEdgePointsOnSphere(PointF[] laserPoints)
		{
			if (laserPoints == null || laserPoints.Length == 0)
			{
				return;
			}
			PointF[] array = new PointF[laserPoints.Length];
			laserPoints.CopyTo(array, 0);
			if (array != null && array.Length != 0)
			{
				TranslatePointsToWorld(array);
				Math3D.Circle circle = Math3D.createCircle(MPoint.toPointF(mPoints).ToList());
				laserPositions item = new laserPositions
				{
					circle = circle,
					scaleValue = StartMeasurement.yScaleValue
				};
				if (laserPoses == null)
				{
					laserPoses = new List<laserPositions>();
				}
				laserPoses.Add(item);
			}
		}

		public double GetMaxCenterOnSphere()
		{
			if (laserPoses != null && laserPoses.Count > 0)
			{
				List<PointF> list = new List<PointF>();
				for (int i = 0; i < laserPoses.Count; i++)
				{
					list.Add(laserPoses[i].circle.centerPoint);
				}
				float maxX = 0f;
				PointF maxCenterPoint = default;
				if (StartMeasurement.laserAngleValue == 1.0)
				{
					float maxY = list.Min((PointF val) => val.Y);
					maxCenterPoint = list.FirstOrDefault((PointF value) => value.Y == maxY);
				}
				else
				{
					if (StartMeasurement.laserAngleValue == -90.0)
					{
						maxX = list.Max((PointF val) => val.X);
					}
					else if (StartMeasurement.laserAngleValue == 90.0)
					{
						maxX = list.Min((PointF val) => val.X);
					}
					else if (StartMeasurement.laserAngleValue == -45.0)
					{
						maxX = list.Max((PointF val) => val.X);
					}
					else if (StartMeasurement.laserAngleValue == 45.0)
					{
						maxX = list.Min((PointF val) => val.X);
					}
					maxCenterPoint = list.FirstOrDefault((PointF value) => value.X == maxX);
				}
				return laserPoses.FirstOrDefault((laserPositions x) => x.circle.centerPoint == maxCenterPoint).scaleValue;
			}
			return 0.0;
		}

		public void TranslatePointsToWorld(PointF[] pnts, bool isEdit = false)
		{
			double[] array = new double[pnts.Length];
			double[] array2 = new double[pnts.Length];
			double[] array3 = new double[pnts.Length];
			double[] array4 = new double[pnts.Length];
			for (int i = 0; i < pnts.Length; i++)
			{
				array[i] = pnts[i].X;
				array2[i] = pnts[i].Y;
			}
			double laserAngleValue = StartMeasurement.laserAngleValue;
			MIL.McalTransformCoordinateList(StartMeasurement.SelectedCamera.uniformCalibration, 1L, pnts.Length, array, array2, array3, array4);
			mPoints = new MPoint[pnts.Length];
			for (int j = 0; j < pnts.Length; j++)
			{
				if (laserAngleValue == -90.0)
				{
					mPoints[j].X = (float)(StartMeasurement.xScaleValue * 0.001 - (array3[j] + Config.conf.laserOffsetVal));
					mPoints[j].Y = (float)(StartMeasurement.zScaleValue * 0.001 + array4[j]);
				}
				else if (laserAngleValue == 90.0)
				{
					mPoints[j].X = (float)(StartMeasurement.xScaleValue * 0.001 + (array3[j] + Config.conf.laserOffsetVal));
					mPoints[j].Y = (float)(StartMeasurement.zScaleValue * 0.001 - array4[j]);
				}
				else if (laserAngleValue == 45.0)
				{
					mPoints[j].X = (float)(StartMeasurement.xScaleValue * 0.001 + (0.0 - array3[j] + Config.conf.laserOffsetX45));
					mPoints[j].Y = (float)(StartMeasurement.zScaleValue * 0.001 + (array4[j] + Config.conf.laserOffsetY45));
				}
				else if (laserAngleValue == -45.0)
				{
					mPoints[j].X = (float)(StartMeasurement.xScaleValue * 0.001 - (array3[j] - Config.conf.laserOffsetXMinus45));
					mPoints[j].Y = (float)(StartMeasurement.zScaleValue * 0.001 + (array4[j] + Config.conf.laserOffsetYMinus45));
				}
				else if (laserAngleValue == 1.0)
				{
					mPoints[j].X = (float)(StartMeasurement.xScaleValue * 0.001 + array3[j]);
					mPoints[j].Y = (float)(StartMeasurement.zScaleValue * 0.001 + (array4[j] + Config.conf.laserOffsetVal));
				}
				else if (laserAngleValue == 135.0)
				{
					mPoints[j].X = (float)(StartMeasurement.xScaleValue * 0.001 + (array3[j] + Math.Cos(45.0) * Config.conf.laserOffsetVal));
					mPoints[j].Y = (float)(StartMeasurement.zScaleValue * 0.001 - (array4[j] + Math.Cos(45.0) * Config.conf.laserOffsetVal));
				}
			}
		}
	}
}
