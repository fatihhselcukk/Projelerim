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
	public class BlobFinder : IDisposable
	{
		[Serializable]
		public struct BlobInfo
		{
			public double center_x;

			public double center_y;

			public double score;

			public double area;

			public double diameter;
		}

		public int acceptenceLevel = 80;

		public ROI roi;

		public CircleMarker circleMarker;

		public string tempBlobFinderPath = "";

		public double result;

		public string name;

		public BlobInfo[] blobs;

		public bool isBlobNeedUpdate;

		public bool useHdrImage;

		public CamInfo whichCamera;

		public BlobFinder blobFinder2;

		public enumBlobSelectType selectType;

		public double binarizeThresholdValue = 150.0;

		public double minBlobArea;

		public double targetRadius;

		public int numberOfBlobsFound
		{
			get
			{
				if (blobs != null)
				{
					return blobs.Length;
				}
				return 0;
			}
		}

		public BlobFinder()
		{
		}

		public BlobFinder(ROI roi)
		{
			this.roi = roi;
		}

		public void Dispose()
		{
			roi.Dispose();
			GC.SuppressFinalize(this);
		}

		public double ExecuteBlobFinder(Image<Gray, byte> image)
		{
			int ResultArrayPtr = 0;
			double num = 0.0;
			MIL_ID m_NULL = MIL.M_NULL;
			MIL_ID m_NULL2 = MIL.M_NULL;
			MIL_ID m_NULL3 = MIL.M_NULL;
			MIL_ID ContextBlobIdPtr = MIL.M_NULL;
			MIL_ID ResultBlobIdPtr = MIL.M_NULL;
			MIL.MblobAlloc(StartMeasurement.MilSystem, 268435456L, 268435456L, ref ContextBlobIdPtr);
			MIL.MblobAllocResult(StartMeasurement.MilSystem, 268435456L, 268435456L, ref ResultBlobIdPtr);
			m_NULL = utils.ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
			m_NULL2 = BinarizeMilBuffer(m_NULL, StartMeasurement.MilSystem, binarizeThresholdValue);
			MIL.MblobControl(ContextBlobIdPtr, 4355L, -9997);
			MIL.MblobControl(ContextBlobIdPtr, 257L, -9997);
			MIL.MblobControl(ContextBlobIdPtr, 2476L, -9997);
			MIL.MblobControl(ContextBlobIdPtr, 4L, 256);
			MIL.MblobCalculate(ContextBlobIdPtr, m_NULL2, MIL.M_NULL, m_NULL3);
			MIL.MblobSelect(m_NULL3, 2L, 2L, 7L, minBlobArea, (long)MIL.M_NULL);
			MIL.MblobSelect(m_NULL3, 2L, 2L, 8L, minBlobArea, (long)MIL.M_NULL);
			MIL.MblobGetResult(m_NULL3, 268435456, 549755814897L, ref ResultArrayPtr);
			if (!Directory.Exists("Database/Temp"))
			{
				Directory.CreateDirectory("Database/Temp");
			}
			MIL.MblobSave("Database/Temp/tempBlobFinder" + name + ".MBLOB", ContextBlobIdPtr, 268435456L);
			tempBlobFinderPath = "Database/Temp/tempBlobFinder" + name + ".MBLOB";
			if (ResultArrayPtr > 0)
			{
				blobs = new BlobInfo[ResultArrayPtr];
				for (int i = 0; i < ResultArrayPtr; i++)
				{
					MIL.MblobGetResult(ResultArrayPtr, i, 5120L, ref blobs[i].score);
					MIL.MblobGetResult(m_NULL3, 268435456, 4130L, ref blobs[i].center_x);
					MIL.MblobGetResult(m_NULL3, 268435456, 4131L, ref blobs[i].center_y);
					MIL.MblobGetResult(m_NULL3, 268435456, 4110L, ref blobs[i].diameter);
					MIL.MblobGetResult(m_NULL3, 268435456, 2L, ref blobs[i].area);
				}
				result = blobs.Last().score;
			}
			else
			{
				MessageBox.Show("Hiç bir Blob bulunamadı.");
			}
			MIL.MbufFree(m_NULL);
			MIL.MbufFree(m_NULL2);
			MIL.MblobFree(ContextBlobIdPtr);
			MIL.MblobFree(ResultBlobIdPtr);
			return num;
		}

		public double RunBlobFinder(Image<Gray, byte> image)
		{
			double num = 0.0;
			int ResultArrayPtr = 0;
			MIL_ID m_NULL = MIL.M_NULL;
			MIL_ID m_NULL2 = MIL.M_NULL;
			MIL_ID m_NULL3 = MIL.M_NULL;
			MIL_ID ContextBlobIdPtr = MIL.M_NULL;
			MIL_ID ResultBlobIdPtr = MIL.M_NULL;
			if (File.Exists("Database/" + DahsBoardForm.reff.referenceName + name + ".MMF"))
			{
				MIL.MblobAllocResult(StartMeasurement.MilSystem, 268435456L, 268435456L, ref ResultBlobIdPtr);
				MIL.MblobRestore("Database/" + DahsBoardForm.reff.referenceName + name + ".MBLOB", StartMeasurement.MilSystem, 268435456L, ref ContextBlobIdPtr);
				m_NULL = utils.ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
				m_NULL2 = BinarizeMilBuffer(m_NULL, StartMeasurement.MilSystem, binarizeThresholdValue);
				MIL.MblobControl(ContextBlobIdPtr, 4355L, -9997);
				MIL.MblobControl(ContextBlobIdPtr, 257L, -9997);
				MIL.MblobControl(ContextBlobIdPtr, 2476L, -9997);
				MIL.MblobControl(ContextBlobIdPtr, 4L, 256);
				MIL.MblobCalculate(ContextBlobIdPtr, m_NULL2, MIL.M_NULL, m_NULL3);
				MIL.MblobSelect(m_NULL3, 2L, 2L, 7L, minBlobArea, (long)MIL.M_NULL);
				MIL.MblobSelect(m_NULL3, 2L, 2L, 8L, minBlobArea, (long)MIL.M_NULL);
				MIL.MblobGetResult(m_NULL3, 268435456, 549755814897L, ref ResultArrayPtr);
				if (!Directory.Exists("Database/Temp"))
				{
					Directory.CreateDirectory("Database/Temp");
				}
				MIL.MblobSave("Database/Temp/tempBlobFinder" + name + ".MBLOB", ContextBlobIdPtr, 268435456L);
				tempBlobFinderPath = "Database/Temp/tempBlobFinder" + name + ".MBLOB";
				if (ResultArrayPtr > 0)
				{
					blobs = new BlobInfo[ResultArrayPtr];
					for (int i = 0; i < ResultArrayPtr; i++)
					{
						MIL.MblobGetResult(ResultArrayPtr, i, 5120L, ref blobs[i].score);
						MIL.MblobGetResult(m_NULL3, 268435456, 4130L, ref blobs[i].center_x);
						MIL.MblobGetResult(m_NULL3, 268435456, 4131L, ref blobs[i].center_y);
						MIL.MblobGetResult(m_NULL3, 268435456, 4110L, ref blobs[i].diameter);
						MIL.MblobGetResult(m_NULL3, 268435456, 2L, ref blobs[i].area);
					}
					result = blobs.Last().score;
				}
				else
				{
					MessageBox.Show("Hiç bir Blob bulunamadı.");
				}
				MIL.MbufFree(m_NULL);
				MIL.MbufFree(m_NULL2);
				MIL.MblobFree(ContextBlobIdPtr);
				MIL.MblobFree(ResultBlobIdPtr);
			}
			return num;
		}

		private MIL_ID BinarizeMilBuffer(MIL_ID milBuffer, MIL_ID MilSystem, double thresholdValue)
		{
			MIL_ID BufIdPtr = MIL.M_NULL;
			MIL_INT UserVarPtr = MIL.M_NULL;
			MIL_INT UserVarPtr2 = MIL.M_NULL;
			MIL.MbufInquire(milBuffer, 1536L, ref UserVarPtr);
			MIL.MbufInquire(milBuffer, 1537L, ref UserVarPtr2);
			MIL.MbufAlloc2d(MilSystem, UserVarPtr, UserVarPtr2, 1, 20L, ref BufIdPtr);
			MIL.MimBinarize(milBuffer, BufIdPtr, 87L, thresholdValue, (long)MIL.M_NULL);
			return BufIdPtr;
		}

		public double ExecuteCircleMarker(Image<Gray, byte> image)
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
	}
}
