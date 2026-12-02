using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Threading.Tasks;
using System.Windows.Forms;
using SharpDX;
using SharpDX.DXGI;
using SharpDX.Direct2D1;
using SharpDX.Mathematics.Interop;

namespace SiLite
{
	internal class GraphicEngine
	{
		public static GraphicEngine graphicEngine;

		private SharpDX.Direct2D1.Device d2dDevice;

		private SharpDX.Direct2D1.Factory d2dFactory;

		public WindowRenderTarget d2dRenderTarget;

		private DebugLevel d2dDebugLevel;

		private RenderTargetProperties renderTargetProperties;

		private HwndRenderTargetProperties hwRenderTargetProperties;

		private SharpDX.Direct2D1.PixelFormat d2dPixelFormat = new SharpDX.Direct2D1.PixelFormat(Format.B8G8R8A8_UNorm, SharpDX.Direct2D1.AlphaMode.Premultiplied);

		private BitmapProperties bmpProps;

		private BitmapData bmpData;

		private float rght;

		private float bttm;

		public static bool renderTargetIsChanging;

		private RawColor4 blackColor;

		private RawRectangleF rectangle;

		private const int PT_RAD = 2;

		private const int PT_WID = 5;

		public static GraphicEngine CreateAsSingleton()
		{
			if (graphicEngine == null)
			{
				graphicEngine = new GraphicEngine();
			}
			return graphicEngine;
		}

		public void InitDirectX(PictureBox pBox)
		{
			d2dDevice = null;
			d2dDebugLevel = DebugLevel.None;
			d2dFactory = new SharpDX.Direct2D1.Factory(FactoryType.MultiThreaded, d2dDebugLevel);
			renderTargetProperties = new RenderTargetProperties(d2dPixelFormat);
			hwRenderTargetProperties = default;
			hwRenderTargetProperties.Hwnd = pBox.Handle;
			hwRenderTargetProperties.PixelSize = new Size2(pBox.Width, pBox.Height);
			hwRenderTargetProperties.PresentOptions = PresentOptions.None;
			d2dRenderTarget = new WindowRenderTarget(d2dFactory, renderTargetProperties, hwRenderTargetProperties);
			SharpDX.Direct2D1.PixelFormat pixelFormat = new SharpDX.Direct2D1.PixelFormat(Format.R8G8B8A8_UNorm, SharpDX.Direct2D1.AlphaMode.Premultiplied);
			bmpProps = new BitmapProperties(pixelFormat);
			rght = pBox.Width;
			bttm = pBox.Height;
			rectangle = new RawRectangleF(0f, 0f, rght, bttm);
			blackColor = new RawColor4((int)SharpDX.Color.Black.R, (int)SharpDX.Color.Black.G, (int)SharpDX.Color.Black.B, (int)SharpDX.Color.Black.A);
		}

		public void UpdateRenderDisplay()
		{
			if (Form1.doNotUpdateRender || Form1.form1.dashBoardForm == null || !Form1.isDashBoardVisible || DahsBoardForm.dashBoardForm == null)
			{
				return;
			}
			if (DahsBoardForm.dashBoardForm.pBoxCameraImage.InvokeRequired)
			{
				DahsBoardForm.dashBoardForm.pBoxCameraImage.Invoke((MethodInvoker)(() =>
				{
					rght = (float)DahsBoardForm.dashBoardForm.pBoxCameraImage.Width * DahsBoardForm.zoomScale + DahsBoardForm.offsetX + DahsBoardForm.panOffsetX;
					bttm = (float)DahsBoardForm.dashBoardForm.pBoxCameraImage.Height * DahsBoardForm.zoomScale + DahsBoardForm.offsetY + DahsBoardForm.panOffsetY;
				}));
			}
			else
			{
				rght = (float)DahsBoardForm.dashBoardForm.pBoxCameraImage.Width * DahsBoardForm.zoomScale + DahsBoardForm.offsetX + DahsBoardForm.panOffsetX;
				bttm = (float)DahsBoardForm.dashBoardForm.pBoxCameraImage.Height * DahsBoardForm.zoomScale + DahsBoardForm.offsetY + DahsBoardForm.panOffsetY;
			}
		}

		public void Render(SharpDX.Direct2D1.Bitmap d2dBitmap, float left, float top)
		{
			if (d2dBitmap == null)
			{
				return;
			}
			try
			{
				d2dRenderTarget.BeginDraw();
				d2dRenderTarget.Clear(blackColor);
				rectangle.Left = left;
				rectangle.Top = top;
				rectangle.Right = rght;
				rectangle.Bottom = bttm;
				d2dRenderTarget.DrawBitmap(d2dBitmap, rectangle, 1f, BitmapInterpolationMode.NearestNeighbor);
				if (DahsBoardForm.isReferenceisSelected)
				{
					float scale = DahsBoardForm.scale;
					if (DahsBoardForm.reff != null)
					{
						using (SharpDX.Direct2D1.Brush brush = new SolidColorBrush(d2dRenderTarget, new RawColor4(0.48f, 0.98f, 0f, 1f)))
						{
							foreach (ROI listRoi in DahsBoardForm.reff.ListRois)
							{
								d2dRenderTarget.DrawRectangle(new RawRectangleF((float)listRoi.getFirstPoint.X * scale, (float)listRoi.getFirstPoint.Y * scale, (float)listRoi.getSecondPoint.X * scale, (float)listRoi.getSecondPoint.Y * scale), brush);
								using (SharpDX.Direct2D1.Brush brush2 = new SolidColorBrush(d2dRenderTarget, new RawColor4(1f, 0.64f, 0f, 1f)))
								{
									if (listRoi.edgePoints != null && listRoi.edgePoints.Length != 0)
									{
										int num = 3;
										for (int i = 0; i < listRoi.edgePoints.Length; i++)
										{
											d2dRenderTarget.DrawLine(new RawVector2(listRoi.edgePoints[i].X * scale - (float)(num / 2), listRoi.edgePoints[i].Y * scale), new RawVector2(listRoi.edgePoints[i].X * scale + (float)(num / 2), listRoi.edgePoints[i].Y * scale), brush2);
											d2dRenderTarget.DrawLine(new RawVector2(listRoi.edgePoints[i].X * scale, listRoi.edgePoints[i].Y * scale - (float)(num / 2)), new RawVector2(listRoi.edgePoints[i].X * scale, listRoi.edgePoints[i].Y * scale + (float)(num / 2)), brush2);
										}
									}
								}
							}
						}
					}
				}
				d2dRenderTarget.EndDraw();
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: false, isFault: false);
				});
			}
		}

		public void RenderCalibrationPattern(SharpDX.Direct2D1.Bitmap d2dBitmap, int width, int height)
		{
			if (d2dBitmap != null)
			{
				d2dRenderTarget.BeginDraw();
				d2dRenderTarget.Clear(new RawColor4((int)SharpDX.Color.Black.R, (int)SharpDX.Color.Black.G, (int)SharpDX.Color.Black.B, (int)SharpDX.Color.Black.A));
				d2dRenderTarget.DrawBitmap(d2dBitmap, new RawRectangleF(0f, 0f, width, height), 1f, BitmapInterpolationMode.NearestNeighbor);
				d2dRenderTarget.EndDraw();
			}
		}

		public SharpDX.Direct2D1.Bitmap ConvertD2DBitmap(System.Drawing.Bitmap bmp, WindowRenderTarget renderTarget)
		{
			bmpData = bmp.LockBits(new System.Drawing.Rectangle(0, 0, bmp.Width, bmp.Height), ImageLockMode.ReadOnly, System.Drawing.Imaging.PixelFormat.Format32bppRgb);
			SharpDX.Direct2D1.Bitmap result;
			using (DataStream dataStream = new DataStream(bmpData.Scan0, bmpData.Stride * bmpData.Height, canRead: true, canWrite: false))
			{
				result = new SharpDX.Direct2D1.Bitmap(renderTarget, new Size2(bmp.Width, bmp.Height), dataStream, bmpData.Stride, bmpProps);
			}
			bmp.UnlockBits(bmpData);
			bmp.Dispose();
			return result;
		}

		public void DrawCrossGDI(Graphics gr, int crossSize, PointF point)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Red, 1.5f))
			{
				gr.DrawLine(pen, point.X - (float)(crossSize / 2), point.Y, point.X + (float)(crossSize / 2), point.Y);
				gr.DrawLine(pen, point.X, point.Y - (float)(crossSize / 2), point.X, point.Y + (float)(crossSize / 2));
			}
		}

		public void DrawCircleMarkerGDI(Graphics gr, PointF centerPoint, float radius, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 1.5f))
			{
				gr.DrawEllipse(pen, (int)((centerPoint.X - radius - (float)(pBoxWidth / 2)) * zoomScl + panX), (int)((centerPoint.Y - radius - (float)(pBoxHeight / 2)) * zoomScl + panY), radius * 2f * zoomScl, radius * 2f * zoomScl);
			}
		}

		public void DrawMeasuredSphereGDI(Graphics gr, PointF centerPoint, float radius, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.LimeGreen, 1.5f))
			{
				float num = 30f;
				gr.DrawEllipse(pen, ((centerPoint.X - radius) * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, ((centerPoint.Y - radius) * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, radius * 2f * scale * zoomScl, radius * 2f * scale * zoomScl);
				gr.DrawLine(pen, (centerPoint.X * scale - num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale + num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale + num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawCrossGDI(Graphics gr, PointF centerPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.LimeGreen, 1f))
			{
				float num = 30f;
				gr.DrawLine(pen, (centerPoint.X * scale - num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale + num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale + num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawCrossGDI(Graphics gr, PointF centerPoint, int crossSize, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Yellow, 1.5f))
			{
				gr.DrawLine(pen, (centerPoint.X * scale - (float)(crossSize / 2) - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale + (float)(crossSize / 2) - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(crossSize / 2) - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale + (float)(crossSize / 2) - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawCrossGDI(Graphics gr, PointF centerPoint, int crossSize, System.Drawing.Color color, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(color, 2f))
			{
				gr.DrawLine(pen, (centerPoint.X * scale - (float)(crossSize / 2) - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale + (float)(crossSize / 2) - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(crossSize / 2) - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale + (float)(crossSize / 2) - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawSubEdgesGDI(Graphics gr, PointF centerPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Orange))
			{
				float num = 3f;
				gr.DrawLine(pen, (centerPoint.X * scale - num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale + num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale - num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY, (centerPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (centerPoint.Y * scale + num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawLaserPointsGDI(Graphics gr, PointF laPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight, System.Drawing.Color color)
		{
			using (System.Drawing.Brush brush = new SolidBrush(color))
			{
				gr.FillEllipse(brush, (laPoint.X * scale - 1f - (float)(pBoxWidth / 2)) * zoomScl + panX, (laPoint.Y * scale - 1f - (float)(pBoxHeight / 2)) * zoomScl + panY, 2f, 2f);
			}
		}

		public void DrawPolygonGDI(Graphics gr, PointF[] PolyPoints, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			PointF[] array = new PointF[PolyPoints.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new PointF((PolyPoints[i].X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (PolyPoints[i].Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
			if (PolyPoints.Length >= 3)
			{
				gr.DrawPolygon(Pens.Blue, array);
			}
			else if (PolyPoints.Length == 2)
			{
				gr.DrawLines(Pens.Blue, array);
			}
			if (PolyPoints.Length != 0)
			{
				PointF[] array2 = array;
				for (int j = 0; j < array2.Length; j++)
				{
					PointF pointF = array2[j];
					gr.FillRectangle(Brushes.White, pointF.X - 2f, pointF.Y - 2f, 5f, 5f);
					gr.DrawRectangle(Pens.Black, pointF.X - 2f, pointF.Y - 2f, 5f, 5f);
				}
			}
		}

		public void DrawRectangleGDI(Graphics gr, PointF startPoint, float width, float height, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 1.5f))
			{
				gr.DrawRectangle(pen, new System.Drawing.Rectangle((int)((startPoint.X - (float)(pBoxWidth / 2)) * zoomScl + panX), (int)((startPoint.Y - (float)(pBoxHeight / 2)) * zoomScl + panY), (int)(width * zoomScl), (int)(height * zoomScl)));
			}
		}

		public void DrawAlignAxisGDI(Graphics gr, PointF origin, PointF shaftPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.MediumTurquoise, 1f))
			{
				double num = Math3D.GetAngleOfLine(origin.X, origin.Y, shaftPoint.X, shaftPoint.Y) * 0.0174532925;
				double num2 = (double)(origin.X * scale) / Math.Cos(num);
				float num3 = (float)(Math.Sin(num) * num2);
				double num4 = (double)((float)pBoxWidth - shaftPoint.X * scale) / Math.Cos(num);
				float num5 = (float)(Math.Sin(num) * num4);
				gr.DrawLine(pen, 0f * (zoomScl + panX) - (float)(pBoxWidth / 2), (origin.Y * scale - num3 - (float)(pBoxHeight / 2)) * zoomScl + panY, (float)(pBoxWidth - pBoxWidth / 2) * zoomScl + panX, (shaftPoint.Y * scale + num5 - (float)(pBoxHeight / 2)) * zoomScl + panY);
				double num6 = (double)(origin.Y * scale) / Math.Cos(num);
				float num7 = (float)(Math.Sin(num) * num6);
				double num8 = (double)((float)pBoxHeight - origin.Y * scale) / Math.Cos(num);
				float num9 = (float)(Math.Sin(num) * num8);
				gr.DrawLine(pen, (origin.X * scale + num7 - (float)(pBoxWidth / 2)) * zoomScl + panX, 0f * zoomScl + panY - (float)(pBoxHeight / 2), (origin.X * scale - num9 - (float)(pBoxWidth / 2)) * zoomScl + panX, (float)(pBoxWidth - pBoxHeight / 2) * zoomScl + panY);
			}
		}

		public void DrawSegmentGDI(Graphics gr, PointF startPoint, PointF endPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 1.5f))
			{
				gr.DrawLine(pen, (startPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (startPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (endPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (endPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawSegmentGDI_Pen(Graphics gr, Pen pen, PointF startPoint, PointF endPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			gr.DrawLine(pen, (startPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (startPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (endPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (endPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
		}

		public void DrawCircleGDI(Graphics gr, PointF centerPoint, int radius, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 1.5f))
			{
				gr.DrawEllipse(pen, (int)(((centerPoint.X - (float)radius) * scale - (float)(pBoxWidth / 2)) * zoomScl + panX), (int)(((centerPoint.Y - (float)radius) * scale - (float)(pBoxHeight / 2)) * zoomScl + panY), (float)(radius * 2) * scale * zoomScl, (float)(radius * 2) * scale * zoomScl);
			}
		}

		public void DrawCircleGDI_Pen(Graphics gr, Pen pen, PointF centerPoint, int radius, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			gr.DrawEllipse(pen, (int)(((centerPoint.X - (float)radius) * scale - (float)(pBoxWidth / 2)) * zoomScl + panX), (int)(((centerPoint.Y - (float)radius) * scale - (float)(pBoxHeight / 2)) * zoomScl + panY), (float)(radius * 2) * scale * zoomScl, (float)(radius * 2) * scale * zoomScl);
		}

		public void DrawArcGDI(Graphics gr, PointF centerPoint, float radius, float startAngle, float sweepAngle, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 1.5f))
			{
				gr.DrawArc(pen, (int)(((centerPoint.X - radius) * scale - (float)(pBoxWidth / 2)) * zoomScl + panX), (int)(((centerPoint.Y - radius) * scale - (float)(pBoxHeight / 2)) * zoomScl + panY), radius * 2f * scale * zoomScl, radius * 2f * scale * zoomScl, startAngle, sweepAngle - startAngle);
			}
		}

		public void DrawArcGDI_Pen(Graphics gr, Pen pen, PointF centerPoint, float radius, float startAngle, float sweepAngle, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			gr.DrawArc(pen, (int)(((centerPoint.X - radius) * scale - (float)(pBoxWidth / 2)) * zoomScl + panX), (int)(((centerPoint.Y - radius) * scale - (float)(pBoxHeight / 2)) * zoomScl + panY), radius * 2f * scale * zoomScl, radius * 2f * scale * zoomScl, startAngle, sweepAngle - startAngle);
		}

		public void DrawIntersectPointGDI(Graphics gr, PointF intersectPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 1f))
			{
				float num = 2f;
				gr.DrawLine(pen, (intersectPoint.X * scale - num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scale + num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (intersectPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale + num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawIntersectPointGDI_(Graphics gr, PointF intersectPoint, float scaleX, float scaleY, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 1.5f))
			{
				float num = 4f;
				gr.DrawLine(pen, (intersectPoint.X * scaleX - num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scaleY - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scaleX + num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scaleY - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (intersectPoint.X * scaleX - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scaleY - num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scaleX - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scaleY + num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}

		public void DrawIntersectPointGDI_Pen(Graphics gr, Pen pen, PointF intersectPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			float num = 8f;
			gr.DrawLine(pen, (intersectPoint.X * scale - num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scale + num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
			gr.DrawLine(pen, (intersectPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale + num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY);
		}

		public void DrawModelPointsGDI(Graphics gr, PointF intersectPoint, float scale, float zoomScl, float panX, float panY, int pBoxWidth, int pBoxHeight)
		{
			using (Pen pen = new Pen(System.Drawing.Color.Blue, 0.5f))
			{
				float num = 1f;
				gr.DrawLine(pen, (intersectPoint.X * scale - num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scale + num / 2f - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - (float)(pBoxHeight / 2)) * zoomScl + panY);
				gr.DrawLine(pen, (intersectPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale - num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY, (intersectPoint.X * scale - (float)(pBoxWidth / 2)) * zoomScl + panX, (intersectPoint.Y * scale + num / 2f - (float)(pBoxHeight / 2)) * zoomScl + panY);
			}
		}
	}
}
