using System;
using System.Collections.Generic;
using System.Drawing;

namespace SiLite
{
	[Serializable]
	public class Feature : IDisposable
	{
		public string Name = "";

		public FeatureType Type;

		public Position position;

		public CMD cmd;

		public PointsToRegression pntsToRegression;

		public GraphicModel.Intersection intersection;

		public Wait waitValue;

		public Leveling leveling;

		public Plane3d plane3d;

		public GraphicModel.Circle circle;

		public GraphicModel.Segment segment;

		public List<ModelFinder> modelFinder;

		public BlobFinder blobFinder;

		public Scan3D scan3D;

		public PatternMatcher patternMatcher;

		public DataMatrix dataMatrix;

		public PrintOut printOut;

		public TesseractOcr dataOCR;

		public LaserProfiler laserProfiler;

		public AnomalyDetector anomalyDetector;

		public StereoTriangulation stereoTriangulation;

		public DataExport dataExport;

		public TriggerAll triggerAll;

		public SaveImage saveImage;

		public int index;

		public Distance distance;

		public static explicit operator FormPosition(Feature obj)
		{
			return new FormPosition
			{
				Name = obj.Name,
				Type = obj.Type,
				position = obj.position,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblPosX = 
				{
					Text = obj.position.xPosition.ToString()
				},
				lblPosY = 
				{
					Text = obj.position.yPosition.ToString()
				},
				lblPosZ = 
				{
					Text = obj.position.zPosition.ToString()
				}
			};
		}

		public static explicit operator FormModel(Feature obj)
		{
			return new FormModel
			{
				Name = obj.Name,
				Type = obj.Type,
				modelFinder = obj.modelFinder,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.modelFinder[0].result.ToString()
				}
			};
		}

		public static explicit operator FormBlob(Feature obj)
		{
			return new FormBlob
			{
				Name = obj.Name,
				Type = obj.Type,
				blobFinder = obj.blobFinder,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.blobFinder.result.ToString()
				}
			};
		}

		public static explicit operator FormDataMatrix(Feature obj)
		{
			return new FormDataMatrix
			{
				Name = obj.Name,
				Type = obj.Type,
				dataMatrix = obj.dataMatrix,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.dataMatrix.result.ToString()
				},
				pnlGetImageIcon = 
				{
					Visible = obj.dataMatrix.getNewImage,
					BackColor = ((obj.dataMatrix.lightColour == "White") ? Color.White : ((obj.dataMatrix.lightColour == "Green") ? Color.Green : ((obj.dataMatrix.lightColour == "Blue") ? Color.Blue : ((obj.dataMatrix.lightColour == "Red") ? Color.Red : Color.Transparent))))
				}
			};
		}

		public static explicit operator FormPrintOut(Feature obj)
		{
			return new FormPrintOut
			{
				Name = obj.Name,
				Type = obj.Type,
				printOut = obj.printOut,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.printOut.result.ToString()
				}
			};
		}

		public static explicit operator FormTriggerAll(Feature obj)
		{
			return new FormTriggerAll
			{
				Name = obj.Name,
				Type = obj.Type,
				triggerAll = obj.triggerAll,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.triggerAll.result.ToString()
				}
			};
		}

		public static explicit operator FormDataOCR(Feature obj)
		{
			return new FormDataOCR
			{
				Name = obj.Name,
				Type = obj.Type,
				dataOCR = obj.dataOCR,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.dataOCR.result.ToString()
				}
			};
		}

		public static explicit operator FormDataExport(Feature obj)
		{
			return new FormDataExport
			{
				Name = obj.Name,
				Type = obj.Type,
				dataExport = obj.dataExport,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormSaveImage(Feature obj)
		{
			return new FormSaveImage
			{
				Name = obj.Name,
				Type = obj.Type,
				saveImage = obj.saveImage,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormLaserProfiler(Feature obj)
		{
			FormLaserProfiler formLaserProfiler = new FormLaserProfiler
			{
				Name = obj.Name,
				Type = obj.Type,
				laserProfiler = obj.laserProfiler,
				index = obj.index
			};
			formLaserProfiler.lblFeatureName.Text = obj.Name;
			if (obj.laserProfiler.pntsRegression.points != null)
			{
				formLaserProfiler.lblNumPoints.Text = obj.laserProfiler.pntsRegression.points.Length.ToString();
			}
			return formLaserProfiler;
		}

		public static explicit operator FormPattern(Feature obj)
		{
			return new FormPattern
			{
				Name = obj.Name,
				Type = obj.Type,
				patternMatcher = obj.patternMatcher,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.patternMatcher.result.ToString()
				},
				pnlGetImageIcon = 
				{
					Visible = obj.patternMatcher.getNewImage,
					BackColor = ((obj.patternMatcher.lightColour == "White") ? Color.White : ((obj.patternMatcher.lightColour == "Green") ? Color.Green : ((obj.patternMatcher.lightColour == "Blue") ? Color.Blue : ((obj.patternMatcher.lightColour == "Red") ? Color.Red : Color.Transparent))))
				}
			};
		}

		public static explicit operator FormScan3D(Feature obj)
		{
			return new FormScan3D
			{
				Name = obj.Name,
				Type = obj.Type,
				scan3D = obj.scan3D,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.scan3D.result.ToString()
				}
			};
		}

		public static explicit operator FormAnomaly(Feature obj)
		{
			return new FormAnomaly
			{
				Name = obj.Name,
				Type = obj.Type,
				anomalyDetector = obj.anomalyDetector,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblSearchResult = 
				{
					Text = obj.anomalyDetector.result.ToString()
				}
			};
		}

		public static explicit operator FormStereoTriangulation(Feature obj)
		{
			return new FormStereoTriangulation
			{
				Name = obj.Name,
				Type = obj.Type,
				stereoTriangulation = obj.stereoTriangulation,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				},
				lblNumPoints = 
				{
					Text = obj.stereoTriangulation.result.ToString()
				}
			};
		}

		public static explicit operator FormCMD(Feature obj)
		{
			return new FormCMD
			{
				Name = obj.Name,
				Type = obj.Type,
				cmd = obj.cmd,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormCircle(Feature obj)
		{
			return new FormCircle
			{
				Name = obj.Name,
				Type = obj.Type,
				circle = obj.circle,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormPointsToRegression(Feature obj)
		{
			return new FormPointsToRegression
			{
				Name = obj.Name,
				Type = obj.Type,
				pntsToRegression = obj.pntsToRegression,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormIntersection(Feature obj)
		{
			return new FormIntersection
			{
				Name = obj.Name,
				Type = obj.Type,
				intersection = obj.intersection,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormMeas(Feature obj)
		{
			return new FormMeas
			{
				Name = obj.Name,
				Type = obj.Type,
				distance = obj.distance,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormWait(Feature obj)
		{
			return new FormWait
			{
				Name = obj.Name,
				Type = obj.Type,
				waitValue = obj.waitValue,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormPlane(Feature obj)
		{
			return new FormPlane
			{
				Name = obj.Name,
				Type = obj.Type,
				plane3d = obj.plane3d,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormCreateLeveling(Feature obj)
		{
			return new FormCreateLeveling
			{
				Name = obj.Name,
				Type = obj.Type,
				leveling = obj.leveling,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public static explicit operator FormSegment(Feature obj)
		{
			return new FormSegment
			{
				Name = obj.Name,
				Type = obj.Type,
				segment = obj.segment,
				index = obj.index,
				lblFeatureName = 
				{
					Text = obj.Name
				}
			};
		}

		public void Dispose()
		{
		}
	}
}
