using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using Matrox.MatroxImagingLibrary;

namespace SiLite
{
	[Serializable]
	public class CircleMarker
	{
		public PointF centerPoint;

		public double radius_result;

		public double radius;

		public double scale;

		public float innerOffset;

		public float outerOffset;

		public bool isMarkerSelected;

		public PointF[] subEdgePoints;

		public double getWidth => Math.Abs(radius * 2.0);

		public double getHeight => Math.Abs(radius * 2.0);

		public Point setCenterPoint
		{
			set
			{
				centerPoint = value;
			}
		}

		public double getRadius => radius / scale;

		public PointF getCenterPoint => new PointF((float)((double)centerPoint.X / scale), (float)((double)centerPoint.Y / scale));

		internal Color getColor
		{
			get
			{
				if (isMarkerSelected)
				{
					return Color.MediumVioletRed;
				}
				return Color.LimeGreen;
			}
		}

		internal Rectangle getBoundaryRect => new Rectangle((int)((double)centerPoint.X - radius), (int)((double)centerPoint.Y - radius), (int)(radius * 2.0), (int)(radius * 2.0));

		internal Rectangle getTopleftCorner => new Rectangle((int)((double)centerPoint.X - radius) - 5, (int)((double)centerPoint.Y - radius) - 5, 10, 10);

		internal Rectangle getBottomRightCorner => new Rectangle((int)((double)centerPoint.X + radius) - 5, (int)((double)centerPoint.Y + radius) - 5, 10, 10);

		internal Rectangle getMoveCornerBottomLeft => new Rectangle((int)((double)centerPoint.X - radius) - 5, (int)((double)centerPoint.Y + radius) - 5, 10, 10);

		internal Rectangle getPropertyTopRightCorner => new Rectangle((int)((double)centerPoint.X + radius) - 5, (int)((double)centerPoint.Y - radius) - 5, 10, 10);

		public CircleMarker(PointF cp, float radi, float scl)
		{
			centerPoint = cp;
			radius = radi;
			scale = scl;
		}

		public void ExecuteCircleMarker()
		{
			MIL_ID MarkerIdPtr = MIL.M_NULL;
			MIL_ID ContextIdPtr = MIL.M_NULL;
			MIL_ID mIL_ID = MIL.M_NULL;
			if (StartMeasurement.SelectedCamera != null)
			{
				using (Image<Gray, byte> image = new Image<Gray, byte>(StartMeasurement.SelectedCamera.getImage.Data))
				{
					if (image == null || image.Bitmap == null)
					{
						UpdateErrorInfo.ShowOnRunInfo("Kamera Image NULL !!!", clearBeforeText: false, isFault: false);
						Thread.Sleep(1000);
						return;
					}
					mIL_ID = ConvertToMILBuffer(image.Bitmap, StartMeasurement.MilSystem);
				}
			}
			MIL.MmeasAllocContext(StartMeasurement.MilSystem, 268435456L, ref ContextIdPtr);
			MIL.MmeasAllocMarker(StartMeasurement.MilSystem, 8L, 268435456L, ref MarkerIdPtr);
			MIL.MmeasSetMarker(MarkerIdPtr, 46080L, centerPoint.X, centerPoint.Y);
			MIL.MmeasSetMarker(MarkerIdPtr, 193536L, radius - (double)innerOffset, radius + (double)outerOffset);
			MIL.MmeasSetMarker(MarkerIdPtr, 218L, 360, MIL.M_NULL);
			MIL.MmeasFindMarker(ContextIdPtr, mIL_ID, MarkerIdPtr, 1090L);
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
				subEdgePoints = new PointF[(int)FirstResultArrayPtr3];
				MIL.MmeasGetResult(MarkerIdPtr, 220L, array, array2);
				for (int i = 0; (double)i < FirstResultArrayPtr3; i++)
				{
					subEdgePoints[i] = new PointF((float)array[i], (float)array2[i]);
				}
				centerPoint = new PointF((float)FirstResultArrayPtr, (float)SecondResultArrayPtr);
				radius_result = FirstResultArrayPtr2;
			}
			MIL.MbufFree(mIL_ID);
			MIL.MmeasFree(MarkerIdPtr);
			MIL.MmeasFree(ContextIdPtr);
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

		public Rectangle getTopLeftCornerOnZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			return new Rectangle((int)(((double)centerPoint.X - radius - (double)(pBoxWidth / 2)) * (double)zoomScl + (double)panX - 4.0), (int)(((double)centerPoint.Y - radius - (double)(pBoxHeight / 2)) * (double)zoomScl + (double)panY - 4.0), 8, 8);
		}

		public Rectangle getBottomRightCornerZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			return new Rectangle((int)(((double)centerPoint.X + radius - (double)(pBoxWidth / 2)) * (double)zoomScl + (double)panX - 4.0), (int)(((double)centerPoint.Y + radius - (double)(pBoxHeight / 2)) * (double)zoomScl + (double)panY - 4.0), 8, 8);
		}

		public Rectangle getMoveCornerBottomLeftZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			return new Rectangle((int)(((double)centerPoint.X - radius - (double)(pBoxWidth / 2)) * (double)zoomScl + (double)panX - 4.0), (int)(((double)centerPoint.Y + radius - (double)(pBoxHeight / 2)) * (double)zoomScl + (double)panY - 4.0), 8, 8);
		}

		public Rectangle getPropertyTopRightCornerOnZoomPan(float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			return new Rectangle((int)(((double)centerPoint.X + radius - (double)(pBoxWidth / 2)) * (double)zoomScl + (double)panX - 4.0), (int)(((double)centerPoint.Y - radius - (double)(pBoxHeight / 2)) * (double)zoomScl + (double)panY - 4.0), 8, 8);
		}
	}
}
