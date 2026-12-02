using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	[Serializable]
	public class Reference : IDisposable
	{
		public static Reference reff;

		public PointF originPoint;

		public double originMarkerRadius;

		public PointF originMarkerCenterPoint;

		public PointF[] originMarkerPoints;

		public PointF shaftCenterPoint;

		public PointF ShaftStartPoint;

		public float shaftMarkerWidth;

		public float shaftMarkerHeight;

		public string createdDate;

		public string editedDate;

		public int featureCount;

		public string indexNumber = "";

		public string referenceName;

		public string referenceID;

		public int personalID;

		public int operationQue;

		public bool isChildReference;

		public Bitmap referenceBitmap;

		public List<ROI> ListRois = new List<ROI>();

		public List<Feature> listFeatures = new List<Feature>();

		public List<Reference> subReferences = new List<Reference>();

		public List<IntersectionPoint> listIntersectPoints = new List<IntersectionPoint>();

		public List<MinMaxPoint> listMinMaxPoints = new List<MinMaxPoint>();

		public List<ConstructedSegment> listConstructedSegments = new List<ConstructedSegment>();

		public List<Feature> listSphereFeatures = new List<Feature>();

		public List<LeftFallingEdgePoint> listLeftFallingEdgePoints = new List<LeftFallingEdgePoint>();

		public List<RightFallingEdgePoint> listRightFallingEdgePoints = new List<RightFallingEdgePoint>();

		public GraphicModel.ModelInfo modelInfo;

		public bool isSpherePositionChanged;

		~Reference()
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

		public Reference Clone()
		{
			return new Reference
			{
				originPoint = originPoint,
				originMarkerRadius = originMarkerRadius,
				originMarkerCenterPoint = originMarkerCenterPoint,
				originMarkerPoints = originMarkerPoints,
				shaftCenterPoint = shaftCenterPoint,
				ShaftStartPoint = ShaftStartPoint,
				shaftMarkerWidth = shaftMarkerWidth,
				shaftMarkerHeight = shaftMarkerHeight,
				referenceName = referenceName,
				referenceID = referenceID,
				referenceBitmap = new Bitmap(referenceBitmap),
				ListRois = ListRois,
				listFeatures = listFeatures
			};
		}

		public double getAxisAngleOnCameraAxis()
		{
			return Math3D.GetAngleOfLine(originPoint.X, originPoint.Y, shaftCenterPoint.X, shaftCenterPoint.Y);
		}

		public void SaveConfigurations()
		{
			IFormatter formatter = new BinaryFormatter();
			if (NewReferenceForm.newReferenceForm != null && NewReferenceForm.newReferenceForm.reff != null)
			{
				foreach (Feature listFeature in NewReferenceForm.newReferenceForm.reff.listFeatures)
				{
					if (listFeature.modelFinder != null && listFeature.modelFinder[0].roi != null)
					{
						if (File.Exists("Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.modelFinder[0].name + ".MMF"))
						{
							if (listFeature.modelFinder[0].isModelNeedUpdate)
							{
								if (MessageBox.Show(listFeature.Name + "'ı Güncellemek istiyor musunuz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
								{
									listFeature.modelFinder[0].isModelNeedUpdate = false;
									MIL_ID ContextIdPtr = MIL.M_NULL;
									MIL.MmodRestore(listFeature.modelFinder[0].tempModelFinderPath, StartMeasurement.MilSystem, 268435456L, ref ContextIdPtr);
									MIL.MmodSave("Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.modelFinder[0].name + ".MMF", ContextIdPtr, 268435456L);
								}
								else
								{
									listFeature.modelFinder[0].isModelNeedUpdate = false;
								}
							}
						}
						else
						{
							listFeature.modelFinder[0].isModelNeedUpdate = false;
							MIL_ID ContextIdPtr2 = MIL.M_NULL;
							MIL.MmodRestore(listFeature.modelFinder[0].tempModelFinderPath, StartMeasurement.MilSystem, 268435456L, ref ContextIdPtr2);
							MIL.MmodSave("Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.modelFinder[0].name + ".MMF", ContextIdPtr2, 268435456L);
						}
					}
					else if (listFeature.patternMatcher != null && listFeature.patternMatcher.roi != null)
					{
						string text = "Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.patternMatcher.name + ".png";
						if (File.Exists(text))
						{
							if (listFeature.patternMatcher.isPatternNeedUpdate)
							{
								if (MessageBox.Show(listFeature.Name + "'ı Güncellemek istiyor musunuz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
								{
									listFeature.patternMatcher.isPatternNeedUpdate = false;
									PatternMatcher.SaveTemplateFile(listFeature.patternMatcher.tempPatternMatcherPath, text);
								}
								else
								{
									listFeature.patternMatcher.isPatternNeedUpdate = false;
								}
							}
						}
						else
						{
							listFeature.patternMatcher.isPatternNeedUpdate = false;
							PatternMatcher.SaveTemplateFile(listFeature.patternMatcher.tempPatternMatcherPath, text);
						}
					}
					else if (listFeature.dataMatrix != null && listFeature.dataMatrix.roi != null)
					{
						string text2 = "Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.dataMatrix.name + ".MCO";
						string text3 = "Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.dataMatrix.name + ".QR";
						if (File.Exists(text2) || File.Exists(text3))
						{
							if (listFeature.dataMatrix.isMatrixNeedUpdate)
							{
								if (MessageBox.Show(listFeature.Name + "'ı Güncellemek istiyor musunuz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
								{
									listFeature.dataMatrix.isMatrixNeedUpdate = false;
									File.Copy(listFeature.dataMatrix.tempDataMatrixPath, text2, overwrite: true);
									File.Copy(listFeature.dataMatrix.tempDataMatrixPath, text3, overwrite: true);
								}
								else
								{
									listFeature.dataMatrix.isMatrixNeedUpdate = false;
								}
							}
						}
						else
						{
							listFeature.dataMatrix.isMatrixNeedUpdate = false;
							File.Copy(listFeature.dataMatrix.tempDataMatrixPath, text2, overwrite: true);
							File.Copy(listFeature.dataMatrix.tempDataMatrixPath, text3, overwrite: true);
						}
					}
					else
					{
						if (listFeature.blobFinder == null || listFeature.blobFinder.roi == null)
						{
							continue;
						}
						if (File.Exists("Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.blobFinder.name + ".MBLOB"))
						{
							if (listFeature.blobFinder.isBlobNeedUpdate)
							{
								if (MessageBox.Show(listFeature.Name + "'ı Güncellemek istiyor musunuz ?", "UYARI", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
								{
									listFeature.blobFinder.isBlobNeedUpdate = false;
									MIL_ID ContextBlobIdPtr = MIL.M_NULL;
									MIL.MblobRestore(listFeature.blobFinder.tempBlobFinderPath, StartMeasurement.MilSystem, 268435456L, ref ContextBlobIdPtr);
									MIL.MblobSave("Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.blobFinder.name + ".MBLOB", ContextBlobIdPtr, 268435456L);
								}
								else
								{
									listFeature.blobFinder.isBlobNeedUpdate = false;
								}
							}
						}
						else
						{
							listFeature.blobFinder.isBlobNeedUpdate = false;
							MIL_ID ContextBlobIdPtr2 = MIL.M_NULL;
							MIL.MblobRestore(listFeature.blobFinder.tempBlobFinderPath, StartMeasurement.MilSystem, 268435456L, ref ContextBlobIdPtr2);
							MIL.MblobSave("Database/" + NewReferenceForm.newReferenceForm.tbReferenceName.Text + listFeature.blobFinder.name + ".MBLOB", ContextBlobIdPtr2, 268435456L);
						}
					}
				}
			}
			using (Stream serializationStream = new FileStream("Database/" + referenceID + ".ref", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				try
				{
					formatter.Serialize(serializationStream, this);
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
			}
		}
	}
}
