using System;
using System.Drawing;
using Emgu.CV;

namespace SiLite
{
	[Serializable]
	public class CamInfo
	{
		public string name;

		public string serial;

		public double exposureTime = 0.01;

		public double fps = 30.0;

		public int width = 3072;

		public int height = 2048;

		public double pixelWorldPosX;

		public double pixelWorldPosY;

		public double pixelSizeX;

		public double pixelSizeY;

		public double pixelRotation;

		public PointF calibOriginPoint;

		public bool warpImage = true;

		public bool profilerEnable;

		public bool flipVertical;

		public bool flipHorizontal;

		public Mat cvCameraMatrix;

		public Mat cvCameraDistCoeffs;

		public Mat cvRotationMatrix;

		public Mat cvTranslationMatrix;

		public double averageYAxisValue;

		public double stereoYShiftValue;

		public bool directShowCam;

		public double GetFx
		{
			get
			{
				if (cvCameraMatrix != null)
				{
					return (cvCameraMatrix.GetData() as double[,])[0, 0];
				}
				return 0.0;
			}
		}

		public double GetFy
		{
			get
			{
				if (cvCameraMatrix != null)
				{
					return (cvCameraMatrix.GetData() as double[,])[1, 1];
				}
				return 0.0;
			}
		}

		public double GetCx
		{
			get
			{
				if (cvCameraMatrix != null)
				{
					return (cvCameraMatrix.GetData() as double[,])[0, 2];
				}
				return 0.0;
			}
		}

		public double GetCy
		{
			get
			{
				if (cvCameraMatrix != null)
				{
					return (cvCameraMatrix.GetData() as double[,])[1, 2];
				}
				return 0.0;
			}
		}
	}
}
