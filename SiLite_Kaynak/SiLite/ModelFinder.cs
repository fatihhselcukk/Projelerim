using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	[Serializable]
	public class ModelFinder : IDisposable
	{
		[Serializable]
		public struct ModelInfo
		{
			public double center_x;

			public double center_y;

			public double radius;

			public double[] chain_x;

			public double[] chain_y;

			public double angle;

			public PointF getPointF => new PointF((float)center_x, (float)center_y);
		}

		public int acceptenceLevel = 80;

		public int numberOfModelFind;

		public ROI roi;

		public CircleMarker circleMarker;

		public string tempModelFinderPath = "";

		public string modelFileName;

		public double result;

		public string name;

		public bool isModelNeedUpdate;

		public patternAccuracy selectedAccuracy = patternAccuracy.MEDIUM;

		public int index_number;

		[NonSerialized]
		public ModelInfo[] models;

		[NonSerialized]
		public ModelInfo[] bestModels;

		public bool useHdrImage;

		public CamInfo whichCamera;

		public ModelFinder modelFinder2;

		public enumModelSearchShape searchType = enumModelSearchShape.Default;

		public double targetRadius;

		public double smoothness = 50.0;

		public double sagitta_tolerance = 25.0;

		public double seperationXY;

		public double targetNmodelSearch;

		public double refLocationX;

		public double refLocationY;

		public double maxScaleFactor = 2.0;

		public bool executeCircleMarker;

		public double modelDefineAngle;

		public string illuminationType;

		public ModelFinder()
		{
			index_number++;
		}

		public ModelFinder(ROI roi)
		{
			this.roi = roi;
		}

		public void Dispose()
		{
			roi.Dispose();
			GC.SuppressFinalize(this);
		}

		public double DefineModelFinder(Image<Gray, byte> image)
		{
			int ResultArrayPtr = 0;
			double ResultArrayPtr2 = 0.0;
			MIL_ID ContextIdPtr = MIL.M_NULL;
			MIL_ID ModResultIdPtr = MIL.M_NULL;
			if (searchType == enumModelSearchShape.Default)
			{
				MIL.MmodAlloc(StartMeasurement.MilSystem, 8192L, 268435456L, ref ContextIdPtr);
				MIL.MmodAllocResult(StartMeasurement.MilSystem, 268435456L, ref ModResultIdPtr);
			}
			else if (searchType == enumModelSearchShape.Circle)
			{
				MIL.MmodAlloc(StartMeasurement.MilSystem, 65536L, 268435456L, ref ContextIdPtr);
				MIL.MmodAllocResult(StartMeasurement.MilSystem, 65536L, ref ModResultIdPtr);
			}
			MIL_ID mIL_ID = utils.ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
			if (searchType == enumModelSearchShape.Default)
			{
				MIL.MmodDefine(ContextIdPtr, 4L, mIL_ID, roi.getRect.X, roi.getRect.Y, roi.getRect.Width, roi.getRect.Height);
				MIL.MmodControl(ContextIdPtr, 134217728, 121L, -9997);
				MIL.MmodControl(ContextIdPtr, 134217728, 106L, 1);
				MIL.MmodControl(ContextIdPtr, 1073741824, 1009L, 1073741824);
				MIL.MmodControl(ContextIdPtr, 268435456, 16384L, 285212672);
			}
			else if (searchType == enumModelSearchShape.Circle)
			{
				double param = targetRadius / whichCamera.pixelSizeX;
				MIL.MmodDefine(ContextIdPtr, 8L, 268435456, param, 268435456.0, 268435456.0, 268435456.0);
				MIL.MmodControl(ContextIdPtr, 0, 35L, seperationXY);
				MIL.MmodControl(ContextIdPtr, 0, 36L, seperationXY);
				MIL.MmodControl(ContextIdPtr, 0, 211L, maxScaleFactor);
				MIL.MmodControl(ContextIdPtr, 0, 210L, 1);
				MIL.MmodControl(ContextIdPtr, 268435456, 16384L, -1);
				MIL.MmodControl(ContextIdPtr, 268435456, 1969L, sagitta_tolerance);
				MIL.MmodControl(ContextIdPtr, 268435456, 1009L, targetNmodelSearch);
				MIL.MmodControl(ContextIdPtr, 268435456, 13312L, roi.getRect.X);
				MIL.MmodControl(ContextIdPtr, 268435456, 17408L, roi.getRect.Y);
				MIL.MmodControl(ContextIdPtr, 268435456, 128L, roi.getRect.Width);
				MIL.MmodControl(ContextIdPtr, 268435456, 130L, roi.getRect.Height);
			}
			MIL.MmodControl(ContextIdPtr, 1073741824, 200L, acceptenceLevel);
			MIL.MmodControl(ContextIdPtr, 134217728, 111L, 2);
			MIL.MmodControl(ContextIdPtr, 134217728, 5021L, 4);
			MIL.MmodControl(ContextIdPtr, 134217728, 108L, smoothness);
			MIL.MmodPreprocess(ContextIdPtr, 268435456L);
			MIL.MmodFind(ContextIdPtr, mIL_ID, ModResultIdPtr);
			MIL.MmodGetResult(ModResultIdPtr, 268435456, 549755814897L, ref ResultArrayPtr);
			if (!Directory.Exists("Database/Temp"))
			{
				Directory.CreateDirectory("Database/Temp");
			}
			MIL.MmodSave("Database/Temp/tempModelFinder" + name + ".MMF", ContextIdPtr, 268435456L);
			tempModelFinderPath = "Database/Temp/tempModelFinder" + name + ".MMF";
			numberOfModelFind = ResultArrayPtr;
			if (numberOfModelFind > 0)
			{
				models = new ModelInfo[numberOfModelFind];
				if (executeCircleMarker)
				{
					bestModels = new ModelInfo[numberOfModelFind];
				}
				for (int i = 0; i < numberOfModelFind; i++)
				{
					MIL.MmodGetResult(ModResultIdPtr, i, 5120L, ref ResultArrayPtr2);
					double ResultArrayPtr3 = 0.0;
					if (searchType == enumModelSearchShape.Default)
					{
						MIL.MmodGetResult(ModResultIdPtr, i, 56L, ref ResultArrayPtr3);
						if (models[i].chain_x == null)
						{
							models[i].chain_x = new double[(int)ResultArrayPtr3];
						}
						if (models[i].chain_y == null)
						{
							models[i].chain_y = new double[(int)ResultArrayPtr3];
						}
						MIL.MmodGetResult(ModResultIdPtr, i, 65L, models[i].chain_x);
						MIL.MmodGetResult(ModResultIdPtr, i, 144L, models[i].chain_y);
						MIL.MmodGetResult(ModResultIdPtr, i, 2048L, ref models[i].angle);
						MIL.MmodGetResult(ModResultIdPtr, i, 13312L, ref models[i].center_x);
						MIL.MmodGetResult(ModResultIdPtr, i, 17408L, ref models[i].center_y);
						modelDefineAngle = models[0].angle;
					}
					else if (searchType == enumModelSearchShape.Circle)
					{
						MIL.MmodGetResult(ModResultIdPtr, i, 4L, ref models[i].center_x);
						MIL.MmodGetResult(ModResultIdPtr, i, 5L, ref models[i].center_y);
						MIL.MmodGetResult(ModResultIdPtr, i, 64L, ref models[i].radius);
						if (executeCircleMarker)
						{
							var (pointF, radius) = ExecuteBestCircleMarker(mIL_ID, models[i].center_x, models[i].center_y, models[i].radius, 5.0, 5.0);
							bestModels[i].center_x = pointF.X;
							bestModels[i].center_y = pointF.Y;
							bestModels[i].radius = radius;
						}
					}
				}
				result = ResultArrayPtr2;
			}
			else
			{
				MessageBox.Show("Hiç bir eşleşme bulunamadı.");
			}
			MIL.MbufFree(mIL_ID);
			MIL.MmodFree(ContextIdPtr);
			MIL.MmodFree(ModResultIdPtr);
			return ResultArrayPtr2;
		}

		public double RunModelFinder(Image<Gray, byte> image, bool returnX = false)
		{
			double ResultArrayPtr = 0.0;
			MIL_ID ContextIdPtr = MIL.M_NULL;
			MIL_ID ModResultIdPtr = MIL.M_NULL;
			MIL_ID mIL_ID = MIL.M_NULL;
			if (File.Exists("Database/" + DahsBoardForm.reff.referenceName + name + ".MMF"))
			{
				int ResultArrayPtr2 = 0;
				MIL.MmodRestore("Database/" + DahsBoardForm.reff.referenceName + name + ".MMF", StartMeasurement.MilSystem, 268435456L, ref ContextIdPtr);
				if (searchType == enumModelSearchShape.Default)
				{
					MIL.MmodAllocResult(StartMeasurement.MilSystem, 268435456L, ref ModResultIdPtr);
				}
				else if (searchType == enumModelSearchShape.Circle)
				{
					MIL.MmodAllocResult(StartMeasurement.MilSystem, 65536L, ref ModResultIdPtr);
				}
				mIL_ID = utils.ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
				MIL.MmodControl(ContextIdPtr, 1073741824, 200L, acceptenceLevel);
				MIL.MmodControl(ContextIdPtr, 134217728, 108L, smoothness);
				if (searchType == enumModelSearchShape.Default)
				{
					MIL.MmodControl(ContextIdPtr, 1073741824, 2048L, 360);
					MIL.MmodControl(ContextIdPtr, 1073741824, 211L, maxScaleFactor);
					MIL.MmodControl(ContextIdPtr, 1073741824, 210L, 0.5);
					MIL.MmodControl(ContextIdPtr, 1073741824, 1009L, 1073741824);
				}
				else if (searchType == enumModelSearchShape.Circle)
				{
					MIL.MmodControl(ContextIdPtr, 0, 35L, seperationXY);
					MIL.MmodControl(ContextIdPtr, 0, 36L, seperationXY);
					MIL.MmodControl(ContextIdPtr, 0, 211L, maxScaleFactor);
					MIL.MmodControl(ContextIdPtr, 0, 210L, 1);
					MIL.MmodControl(ContextIdPtr, 268435456, 16384L, -1);
					MIL.MmodControl(ContextIdPtr, 268435456, 1969L, sagitta_tolerance);
					MIL.MmodControl(ContextIdPtr, 268435456, 1009L, targetNmodelSearch);
					MIL.MmodControl(ContextIdPtr, 268435456, 13312L, roi.getRect.X);
					MIL.MmodControl(ContextIdPtr, 268435456, 17408L, roi.getRect.Y);
					MIL.MmodControl(ContextIdPtr, 268435456, 128L, roi.getRect.Width);
					MIL.MmodControl(ContextIdPtr, 268435456, 130L, roi.getRect.Height);
				}
				MIL.MmodPreprocess(ContextIdPtr, 268435456L);
				MIL.MmodFind(ContextIdPtr, mIL_ID, ModResultIdPtr);
				MIL.MmodGetResult(ModResultIdPtr, 268435456, 549755814897L, ref ResultArrayPtr2);
				if (ResultArrayPtr2 > 0)
				{
					models = new ModelInfo[ResultArrayPtr2];
					if (executeCircleMarker)
					{
						bestModels = new ModelInfo[ResultArrayPtr2];
					}
					double ResultArrayPtr3 = 0.0;
					for (int i = 0; i < ResultArrayPtr2; i++)
					{
						MIL.MmodGetResult(ModResultIdPtr, i, 5120L, ref ResultArrayPtr);
						if (searchType == enumModelSearchShape.Default)
						{
							MIL.MmodGetResult(ModResultIdPtr, i, 56L, ref ResultArrayPtr3);
							if (models[i].chain_x == null)
							{
								models[i].chain_x = new double[(int)ResultArrayPtr3];
							}
							if (models[i].chain_y == null)
							{
								models[i].chain_y = new double[(int)ResultArrayPtr3];
							}
							MIL.MmodGetResult(ModResultIdPtr, i, 65L, models[i].chain_x);
							MIL.MmodGetResult(ModResultIdPtr, i, 144L, models[i].chain_y);
							MIL.MmodGetResult(ModResultIdPtr, i, 13312L, ref models[i].center_x);
							MIL.MmodGetResult(ModResultIdPtr, i, 17408L, ref models[i].center_y);
							MIL.MmodGetResult(ModResultIdPtr, i, 2048L, ref models[i].angle);
						}
						else if (searchType == enumModelSearchShape.Circle)
						{
							MIL.MmodGetResult(ModResultIdPtr, i, 4L, ref models[i].center_x);
							MIL.MmodGetResult(ModResultIdPtr, i, 5L, ref models[i].center_y);
							MIL.MmodGetResult(ModResultIdPtr, i, 64L, ref models[i].radius);
							if (executeCircleMarker)
							{
								var (pointF, radius) = ExecuteBestCircleMarker(mIL_ID, models[i].center_x, models[i].center_y, models[i].radius, 5.0, 5.0);
								bestModels[i].center_x = pointF.X;
								bestModels[i].center_y = pointF.Y;
								bestModels[i].radius = radius;
							}
						}
					}
					numberOfModelFind = ResultArrayPtr2;
					result = ResultArrayPtr;
					models = models.OrderBy((ModelInfo y) => y.center_y).ToArray();
				}
			}
			MIL.MbufFree(mIL_ID);
			MIL.MmodFree(ContextIdPtr);
			MIL.MmodFree(ModResultIdPtr);
			return ResultArrayPtr;
		}

		public double ExecuteCircleMarker(Image<Gray, byte> image, bool definition = false)
		{
			MIL_ID MarkerIdPtr = MIL.M_NULL;
			MIL_ID ContextIdPtr = MIL.M_NULL;
			MIL_ID m_NULL = MIL.M_NULL;
			m_NULL = utils.ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
			float circleMarkerInnerOuterOffset = Config.conf.circleMarkerInnerOuterOffset;
			MIL.MmeasAllocContext(StartMeasurement.MilSystem, 268435456L, ref ContextIdPtr);
			MIL.MmeasAllocMarker(StartMeasurement.MilSystem, 8L, 268435456L, ref MarkerIdPtr);
			MIL.MmeasSetMarker(MarkerIdPtr, 46080L, circleMarker.getCenterPoint.X, circleMarker.getCenterPoint.Y);
			MIL.MmeasSetMarker(MarkerIdPtr, 193536L, circleMarker.getRadius - (double)circleMarkerInnerOuterOffset, circleMarker.getRadius + (double)circleMarkerInnerOuterOffset);
			MIL.MmeasSetMarker(MarkerIdPtr, 218L, 360, MIL.M_NULL);
			MIL.MmeasFindMarker(ContextIdPtr, m_NULL, MarkerIdPtr, 1090L);
			double FirstResultArrayPtr = 0.0;
			double SecondResultArrayPtr = 0.0;
			double FirstResultArrayPtr2 = 0.0;
			double FirstResultArrayPtr3 = 0.0;
			MIL.MmeasGetResult(MarkerIdPtr, 1026L, ref FirstResultArrayPtr, ref SecondResultArrayPtr);
			MIL.MmeasGetResult(MarkerIdPtr, 64L, ref FirstResultArrayPtr2, MIL.M_NULL);
			MIL.MmeasGetResult(MarkerIdPtr, 185344L, ref FirstResultArrayPtr3, MIL.M_NULL);
			if (FirstResultArrayPtr3 > 0.0)
			{
				double[] array = new double[(int)FirstResultArrayPtr3];
				double[] array2 = new double[(int)FirstResultArrayPtr3];
				circleMarker.subEdgePoints = new PointF[(int)FirstResultArrayPtr3];
				MIL.MmeasGetResult(MarkerIdPtr, 220L, array, array2);
				for (int i = 0; (double)i < FirstResultArrayPtr3; i++)
				{
					circleMarker.subEdgePoints[i] = new PointF((float)array[i], (float)array2[i]);
				}
			}
			MIL.MbufFree(m_NULL);
			MIL.MmeasFree(MarkerIdPtr);
			MIL.MmeasFree(ContextIdPtr);
			return circleMarker.subEdgePoints.Length;
		}

		public (PointF, double) ExecuteBestCircleMarker(MIL_ID milImage, double x, double y, double radius, double inner_offset, double outer_offset)
		{
			MIL_ID MarkerIdPtr = MIL.M_NULL;
			MIL_ID ContextIdPtr = MIL.M_NULL;
			MIL.MmeasAllocContext(StartMeasurement.MilSystem, 268435456L, ref ContextIdPtr);
			MIL.MmeasAllocMarker(StartMeasurement.MilSystem, 8L, 268435456L, ref MarkerIdPtr);
			MIL.MmeasSetMarker(MarkerIdPtr, 46080L, x, y);
			MIL.MmeasSetMarker(MarkerIdPtr, 193536L, radius - inner_offset, radius + outer_offset);
			MIL.MmeasSetMarker(MarkerIdPtr, 218L, 360, MIL.M_NULL);
			MIL.MmeasFindMarker(ContextIdPtr, milImage, MarkerIdPtr, 1090L);
			double FirstResultArrayPtr = 0.0;
			double SecondResultArrayPtr = 0.0;
			double FirstResultArrayPtr2 = 0.0;
			MIL.MmeasGetResult(MarkerIdPtr, 1026L, ref FirstResultArrayPtr, ref SecondResultArrayPtr);
			MIL.MmeasGetResult(MarkerIdPtr, 64L, ref FirstResultArrayPtr2, MIL.M_NULL);
			MIL.MmeasFree(MarkerIdPtr);
			MIL.MmeasFree(ContextIdPtr);
			return (new PointF((float)FirstResultArrayPtr, (float)SecondResultArrayPtr), FirstResultArrayPtr2);
		}

		public Point3D GetPoint3D()
		{
			double x = 0.0;
			double y = 0.0;
			double z = 0.0;
			return new Point3D
			{
				x = x,
				y = y,
				z = z
			};
		}
	}
}
