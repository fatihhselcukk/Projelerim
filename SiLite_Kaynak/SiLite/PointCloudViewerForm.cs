using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Newtonsoft.Json.Linq;

namespace SiLite
{
	public partial class PointCloudViewerForm : Form
	{
		private struct PlaneFit
		{
			public double A;

			public double B;

			public double C;

			public double D;

			public double CentroidX;

			public double CentroidY;

			public double CentroidZ;

			public int Count;
		}

		private readonly FlowLayoutPanel _toolbar;

		private readonly Panel _viewport;

		private Scanner3D _scanner;

		private Scanner3D.PointXYZRGBA[] _points = Array.Empty<Scanner3D.PointXYZRGBA>();

		private Scanner3D.PointXYZRGBA[] _renderPoints = Array.Empty<Scanner3D.PointXYZRGBA>();

		private float _minX;

		private float _maxX;

		private float _minY;

		private float _maxY;

		private float _minZ;

		private float _maxZ;

		private float _yawDeg = -25f;

		private float _pitchDeg = 20f;

		private float _zoom = 1f;

		private float _panX;

		private float _panY;

		private bool _dragRotate;

		private bool _dragPan;

		private Point _lastMouse;

		private bool _hasPivot;

		private float _pivotX;

		private float _pivotY;

		private float _pivotZ;

		private bool _roiMode;

		private bool _roiDragging;

		private Point _roiStart;

		private Rectangle _roiRect = Rectangle.Empty;

		private bool _planeBrushMode;

		private int _activePlaneTarget;

		private bool _planeBrushDragging;

		private Point _mousePos;

		private byte[] _planeLabels = Array.Empty<byte>();

		private readonly List<int> _planeAIdx = new List<int>();

		private readonly List<int> _planeBIdx = new List<int>();

		private PlaneFit _planeA;

		private PlaneFit _planeB;

		private bool _planeAReady;

		private bool _planeBReady;

		private double _lastDeltaZ = double.NaN;

		private bool _zCutPickMode;

		private bool _zCutHasPlane;

		private float _zCutPlaneMm;

		private float _zCutOffsetMm = 6f;

		public PointCloudViewerForm()
		{
			Text = "Point Cloud Viewer";
			Width = 1100;
			Height = 780;
			StartPosition = FormStartPosition.CenterScreen;
			_toolbar = new FlowLayoutPanel
			{
				Dock = DockStyle.Top,
				Height = 34,
				FlowDirection = FlowDirection.LeftToRight,
				WrapContents = false,
				BackColor = Color.FromArgb(36, 36, 40),
				Padding = new Padding(6, 4, 6, 4)
			};
			_viewport = new Panel
			{
				Dock = DockStyle.Fill,
				BackColor = Color.FromArgb(22, 22, 26)
			};
			Controls.Add(_viewport);
			Controls.Add(_toolbar);
			AddToolbarButton("ISO", (object s, EventArgs e) =>
			{
				_yawDeg = -25f;
				_pitchDeg = 20f;
				FitToView();
			});
			AddToolbarButton("X+", (object s, EventArgs e) =>
			{
				_yawDeg = -90f;
				_pitchDeg = 0f;
				FitToView();
			});
			AddToolbarButton("X-", (object s, EventArgs e) =>
			{
				_yawDeg = 90f;
				_pitchDeg = 0f;
				FitToView();
			});
			AddToolbarButton("Y+", (object s, EventArgs e) =>
			{
				_yawDeg = 0f;
				_pitchDeg = -90f;
				FitToView();
			});
			AddToolbarButton("Y-", (object s, EventArgs e) =>
			{
				_yawDeg = 0f;
				_pitchDeg = 90f;
				FitToView();
			});
			AddToolbarButton("Z+", (object s, EventArgs e) =>
			{
				_yawDeg = 0f;
				_pitchDeg = 0f;
				FitToView();
			});
			AddToolbarButton("Z-", (object s, EventArgs e) =>
			{
				_yawDeg = 180f;
				_pitchDeg = 0f;
				FitToView();
			});
			AddToolbarButton("Center", (object s, EventArgs e) =>
			{
				_hasPivot = false;
				_viewport.Invalidate();
			});
			AddToolbarButton("ROI On", (object s, EventArgs e) =>
			{
				_roiMode = true;
				_roiRect = Rectangle.Empty;
				_planeBrushMode = false;
				_activePlaneTarget = 0;
				_viewport.Invalidate();
			});
			AddToolbarButton("ROI Set", (object s, EventArgs e) =>
			{
				ApplyRoiToScanner();
			});
			AddToolbarButton("ROI Unset", (object s, EventArgs e) =>
			{
				ClearRoiOnScanner();
			});
			AddToolbarButton("ZP Pick", (object s, EventArgs e) =>
			{
				_zCutPickMode = true;
				_roiMode = false;
				_planeBrushMode = false;
				_activePlaneTarget = 0;
				_viewport.Invalidate();
			});
			AddToolbarButton("ZP Ofs", (object s, EventArgs e) =>
			{
				EditZCutOffset();
			});
			AddToolbarButton("ZP Set", (object s, EventArgs e) =>
			{
				ApplyZCutPlaneToScanner();
			});
			AddToolbarButton("ZP Off", (object s, EventArgs e) =>
			{
				ClearZCutPlaneOnScanner();
			});
			AddToolbarButton("Plane A", (object s, EventArgs e) =>
			{
				_planeBrushMode = true;
				_activePlaneTarget = 1;
				_roiMode = false;
			});
			AddToolbarButton("Plane B", (object s, EventArgs e) =>
			{
				_planeBrushMode = true;
				_activePlaneTarget = 2;
				_roiMode = false;
			});
			AddToolbarButton("Plane Off", (object s, EventArgs e) =>
			{
				_planeBrushMode = false;
				_planeBrushDragging = false;
				_activePlaneTarget = 0;
				_viewport.Invalidate();
			});
			AddToolbarButton("Plane Clr", (object s, EventArgs e) =>
			{
				ClearPlanes();
			});
			AddToolbarButton("Save Planes", (object s, EventArgs e) =>
			{
				SavePlaneTemplatesToScanner();
			});
			AddToolbarButton("dZ", (object s, EventArgs e) =>
			{
				MeasurePlaneDeltaZ();
			});
			AddToolbarButton("Fit", (object s, EventArgs e) =>
			{
				FitToView();
			});
			_viewport.Paint += Viewport_Paint;
			_viewport.MouseDown += Viewport_MouseDown;
			_viewport.MouseUp += Viewport_MouseUp;
			_viewport.MouseMove += Viewport_MouseMove;
			_viewport.MouseWheel += Viewport_MouseWheel;
			_viewport.Focus();
			_viewport.TabStop = true;
			DoubleBuffered = true;
		}

		public void AttachScanner(Scanner3D scanner)
		{
			_scanner = scanner;
			_zCutPickMode = false;
			if (_scanner != null && _scanner.ReconDepthEnabled)
			{
				_zCutHasPlane = true;
				_zCutPlaneMm = _scanner.ReconDepthMinMm;
				_zCutOffsetMm = 0f;
			}
		}

		public void SetPointCloud(Scanner3D.PointXYZRGBA[] points)
		{
			_points = points ?? Array.Empty<Scanner3D.PointXYZRGBA>();
			ClearPlanes();
			BuildRenderCache();
			if (_scanner != null && _scanner.PlaneAutoEnabled)
			{
				if (_scanner.TryComputeAutoPlaneDzFromLastPointCloud(out var dzMm, out var _))
				{
					_lastDeltaZ = dzMm;
				}
				else
				{
					_lastDeltaZ = double.NaN;
				}
			}
			FitToView();
			_viewport.Invalidate();
		}

		private void Viewport_MouseDown(object sender, MouseEventArgs e)
		{
			_viewport.Focus();
			_lastMouse = e.Location;
			_mousePos = e.Location;
			if (e.Button == MouseButtons.Left)
			{
				if (_zCutPickMode)
				{
					if (TryPickPivot(e.Location, out var _, out var _, out var pz))
					{
						_zCutPlaneMm = pz;
						_zCutHasPlane = true;
						_zCutPickMode = false;
						MessageBox.Show("Z referans plane secildi: " + pz.ToString("F3") + " mm\nOffset girip ZP Set ile uygula.");
						_viewport.Invalidate();
					}
					return;
				}
				if (_planeBrushMode && _activePlaneTarget != 0)
				{
					_planeBrushDragging = true;
					AddBrushStroke(e.Location);
					return;
				}
				if (_roiMode)
				{
					_roiDragging = true;
					_roiStart = e.Location;
					_roiRect = Rectangle.Empty;
					return;
				}
				if (TryPickPivot(e.Location, out var px2, out var py2, out var pz2))
				{
					_pivotX = px2;
					_pivotY = py2;
					_pivotZ = pz2;
					_hasPivot = true;
				}
				_dragRotate = true;
			}
			if (e.Button == MouseButtons.Right || e.Button == MouseButtons.Middle)
			{
				_dragPan = true;
			}
		}

		private void Viewport_MouseUp(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				_dragRotate = false;
				_planeBrushDragging = false;
				if (_roiMode && _roiDragging)
				{
					_roiDragging = false;
					_roiRect = NormalizeRect(_roiStart, e.Location);
					_viewport.Invalidate();
				}
			}
			if (e.Button == MouseButtons.Right || e.Button == MouseButtons.Middle)
			{
				_dragPan = false;
			}
		}

		private void Viewport_MouseMove(object sender, MouseEventArgs e)
		{
			int num = e.X - _lastMouse.X;
			int num2 = e.Y - _lastMouse.Y;
			_lastMouse = e.Location;
			_mousePos = e.Location;
			if (_planeBrushMode && _planeBrushDragging && _activePlaneTarget != 0)
			{
				AddBrushStroke(e.Location);
			}
			if (_roiMode && _roiDragging)
			{
				_roiRect = NormalizeRect(_roiStart, e.Location);
				_viewport.Invalidate();
			}
			else if (_dragRotate)
			{
				_yawDeg += (float)num * 0.35f;
				_pitchDeg += (float)num2 * 0.35f;
				if (_pitchDeg > 89f)
				{
					_pitchDeg = 89f;
				}
				if (_pitchDeg < -89f)
				{
					_pitchDeg = -89f;
				}
				_viewport.Invalidate();
			}
			else if (_dragPan)
			{
				_panX += num;
				_panY += num2;
				_viewport.Invalidate();
			}
		}

		private void Viewport_MouseWheel(object sender, MouseEventArgs e)
		{
			float num = ((e.Delta > 0) ? 1.1f : 0.9f);
			_zoom *= num;
			if (_zoom < 0.1f)
			{
				_zoom = 0.1f;
			}
			if (_zoom > 20f)
			{
				_zoom = 20f;
			}
			_viewport.Invalidate();
		}

		private void Viewport_Paint(object sender, PaintEventArgs e)
		{
			int num = _viewport.ClientSize.Width;
			int num2 = _viewport.ClientSize.Height;
			if (num <= 2 || num2 <= 2)
			{
				return;
			}
			if (_renderPoints == null || _renderPoints.Length == 0)
			{
				using (SolidBrush brush = new SolidBrush(Color.LightGray))
				{
					e.Graphics.DrawString("Point cloud is empty.", Font, brush, 16f, 16f);
					e.Graphics.DrawString("Left drag: rotate | Right drag: pan | Wheel: zoom", Font, brush, 16f, 38f);
					return;
				}
			}
			float num3 = (_minX + _maxX) * 0.5f;
			float num4 = (_minY + _maxY) * 0.5f;
			float num5 = (_minZ + _maxZ) * 0.5f;
			float val = _maxX - _minX;
			float val2 = _maxY - _minY;
			float val3 = _maxZ - _minZ;
			float num6 = Math.Max(1E-06f, Math.Max(val, Math.Max(val2, val3)));
			float num7 = (float)Math.Min(num, num2) * 0.82f / num6 * _zoom;
			float num8 = _yawDeg * (float)Math.PI / 180f;
			float num9 = _pitchDeg * (float)Math.PI / 180f;
			float num10 = (float)Math.Cos(num8);
			float num11 = (float)Math.Sin(num8);
			float num12 = (float)Math.Cos(num9);
			float num13 = (float)Math.Sin(num9);
			Bitmap bitmap = new Bitmap(num, num2, PixelFormat.Format24bppRgb);
			BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, num, num2), ImageLockMode.WriteOnly, PixelFormat.Format24bppRgb);
			int stride = bitmapData.Stride;
			byte[] array = new byte[stride * num2];
			float[] array2 = new float[num * num2];
			for (int i = 0; i < array2.Length; i++)
			{
				array2[i] = float.NegativeInfinity;
			}
			float num14 = 2f / num6;
			float num15 = (float)num * 0.5f + _panX;
			float num16 = (float)num2 * 0.5f + _panY;
			float num17 = (_hasPivot ? _pivotX : num3);
			float num18 = (_hasPivot ? _pivotY : num4);
			float num19 = (_hasPivot ? _pivotZ : num5);
			for (int j = 0; j < _renderPoints.Length; j++)
			{
				Scanner3D.PointXYZRGBA pointXYZRGBA = _renderPoints[j];
				float num20 = pointXYZRGBA.X - num17;
				float num21 = pointXYZRGBA.Y - num18;
				float num22 = pointXYZRGBA.Z - num19;
				float num23 = num10 * num20 + num11 * num22;
				float num24 = (0f - num11) * num20 + num10 * num22;
				float num25 = num12 * num21 - num13 * num24;
				float num26 = num13 * num21 + num12 * num24;
				float num27 = 1f / (1f + Math.Max(-0.85f, num26 * num14));
				int num28 = (int)(num15 + num23 * num7 * num27);
				int num29 = (int)(num16 - num25 * num7 * num27);
				if ((uint)num28 >= (uint)num || (uint)num29 >= (uint)num2)
				{
					continue;
				}
				int num30 = num29 * num + num28;
				if (!(num26 <= array2[num30]))
				{
					array2[num30] = num26;
					int num31 = num29 * stride + num28 * 3;
					switch ((byte)((j < _planeLabels.Length) ? _planeLabels[j] : 0))
					{
					case 1:
						array[num31] = 20;
						array[num31 + 1] = 230;
						array[num31 + 2] = 20;
						break;
					case 2:
						array[num31] = 20;
						array[num31 + 1] = 20;
						array[num31 + 2] = 230;
						break;
					case 3:
						array[num31] = 20;
						array[num31 + 1] = 230;
						array[num31 + 2] = 230;
						break;
					default:
						array[num31] = pointXYZRGBA.B;
						array[num31 + 1] = pointXYZRGBA.G;
						array[num31 + 2] = pointXYZRGBA.R;
						break;
					}
				}
			}
			Marshal.Copy(array, 0, bitmapData.Scan0, array.Length);
			bitmap.UnlockBits(bitmapData);
			e.Graphics.DrawImageUnscaled(bitmap, 0, 0);
			bitmap.Dispose();
			using (SolidBrush brush2 = new SolidBrush(Color.Gainsboro))
			{
				e.Graphics.DrawString("Left drag: rotate | Right drag: pan | Wheel: zoom | Points: " + _renderPoints.Length + "/" + _points.Length, Font, brush2, 10f, 10f);
				string text = "PlaneA: " + _planeAIdx.Count + (_planeAReady ? " (fit)" : "") + " | PlaneB: " + _planeBIdx.Count + (_planeBReady ? " (fit)" : "");
				if (!double.IsNaN(_lastDeltaZ))
				{
					text = text + " | DeltaZ: " + _lastDeltaZ.ToString("F3") + " mm";
				}
				if (_scanner != null && _scanner.PlaneAutoEnabled)
				{
					text += " | Auto dZ: ON";
				}
				if (_planeBrushMode && _activePlaneTarget != 0)
				{
					text = text + " | Brush: Plane " + ((_activePlaneTarget == 1) ? "A" : "B");
				}
				if (_zCutHasPlane)
				{
					float num32 = _zCutPlaneMm - _zCutOffsetMm;
					text = text + " | ZPlane: " + _zCutPlaneMm.ToString("F2") + " mm";
					text = text + " | Ofs: " + _zCutOffsetMm.ToString("F2") + " mm";
					text = text + " | Keep z>=" + num32.ToString("F2");
				}
				if (_zCutPickMode)
				{
					text += " | ZP Pick: ON";
				}
				e.Graphics.DrawString(text, Font, brush2, 10f, 28f);
			}
			if (_hasPivot && ProjectToScreen(_pivotX, _pivotY, _pivotZ, num17, num18, num19, num10, num11, num12, num13, num7, num14, num15, num16, out var px, out var py))
			{
				using (Pen pen = new Pen(Color.Orange, 1.5f))
				{
					e.Graphics.DrawEllipse(pen, px - 5, py - 5, 10, 10);
					e.Graphics.DrawLine(pen, px - 8, py, px + 8, py);
					e.Graphics.DrawLine(pen, px, py - 8, px, py + 8);
				}
			}
			if (!_roiRect.IsEmpty)
			{
				using (Pen pen2 = new Pen(Color.Lime, 1.6f))
				{
					e.Graphics.DrawRectangle(pen2, _roiRect);
				}
			}
			if (!_planeBrushMode || _activePlaneTarget == 0)
			{
				return;
			}
			int num33 = 14;
			using (Pen pen3 = new Pen((_activePlaneTarget == 1) ? Color.Lime : Color.CornflowerBlue, 1.5f))
			{
				e.Graphics.DrawEllipse(pen3, _mousePos.X - num33, _mousePos.Y - num33, 2 * num33, 2 * num33);
			}
		}

		private void AddToolbarButton(string text, EventHandler onClick)
		{
			Button button = new Button
			{
				Text = text,
				Width = 56,
				Height = 24,
				Margin = new Padding(2, 1, 2, 1),
				FlatStyle = FlatStyle.Flat,
				ForeColor = Color.White,
				BackColor = Color.FromArgb(58, 58, 66)
			};
			button.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 100);
			button.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 74, 84);
			button.FlatAppearance.MouseDownBackColor = Color.FromArgb(90, 90, 102);
			button.Click += onClick;
			_toolbar.Controls.Add(button);
		}

		private void FitToView()
		{
			_zoom = 1f;
			_panX = 0f;
			_panY = 0f;
			_viewport.Invalidate();
		}

		private void ClearPlanes()
		{
			_planeAIdx.Clear();
			_planeBIdx.Clear();
			_planeAReady = false;
			_planeBReady = false;
			_lastDeltaZ = double.NaN;
			if (_planeLabels != null && _planeLabels.Length != 0)
			{
				Array.Clear(_planeLabels, 0, _planeLabels.Length);
			}
			_viewport.Invalidate();
		}

		private void AddBrushStroke(Point mouse)
		{
			if (_renderPoints == null || _renderPoints.Length == 0 || _activePlaneTarget == 0)
			{
				return;
			}
			int num = _viewport.ClientSize.Width;
			int num2 = _viewport.ClientSize.Height;
			if (num <= 2 || num2 <= 2)
			{
				return;
			}
			GetProjectionParams(num, num2, out var rcx, out var rcy, out var rcz, out var cyaw, out var syaw, out var cpit, out var spit, out var scale, out var persp, out var ox, out var oy, out var scene);
			int num3 = 196;
			float num4 = float.NegativeInfinity;
			List<(int, float)> list = new List<(int, float)>(256);
			for (int i = 0; i < _renderPoints.Length; i++)
			{
				Scanner3D.PointXYZRGBA pointXYZRGBA = _renderPoints[i];
				if (!ProjectToScreen(pointXYZRGBA.X, pointXYZRGBA.Y, pointXYZRGBA.Z, rcx, rcy, rcz, cyaw, syaw, cpit, spit, scale, persp, ox, oy, out var px, out var py, out var depth))
				{
					continue;
				}
				int num5 = px - mouse.X;
				int num6 = py - mouse.Y;
				if (num5 * num5 + num6 * num6 <= num3)
				{
					if (depth > num4)
					{
						num4 = depth;
					}
					list.Add((i, depth));
				}
			}
			if (list.Count == 0)
			{
				return;
			}
			float num7 = Math.Max(0.5f, scene * 0.01f);
			foreach (var item in list)
			{
				if (item.Item2 < num4 - num7)
				{
					continue;
				}
				if (_activePlaneTarget == 1)
				{
					if ((_planeLabels[item.Item1] & 1) == 0)
					{
						_planeAIdx.Add(item.Item1);
					}
					_planeLabels[item.Item1] = (byte)(_planeLabels[item.Item1] | 1);
				}
				else
				{
					if ((_planeLabels[item.Item1] & 2) == 0)
					{
						_planeBIdx.Add(item.Item1);
					}
					_planeLabels[item.Item1] = (byte)(_planeLabels[item.Item1] | 2);
				}
			}
			_viewport.Invalidate();
		}

		private void MeasurePlaneDeltaZ()
		{
			_planeAReady = FitPlaneFromIndices(_planeAIdx, out _planeA);
			_planeBReady = FitPlaneFromIndices(_planeBIdx, out _planeB);
			if (!_planeAReady || !_planeBReady)
			{
				MessageBox.Show("Ölçüm için iki plane de yeterli noktaya sahip olmalı (en az ~30).");
				return;
			}
			double num = (_planeA.CentroidX + _planeB.CentroidX) * 0.5;
			double num2 = (_planeA.CentroidY + _planeB.CentroidY) * 0.5;
			if (Math.Abs(_planeA.B) < 1E-08 || Math.Abs(_planeB.B) < 1E-08)
			{
				MessageBox.Show("Plane Z denklemi kararsız (B ~= 0). Farklı yüzey seçin.");
				return;
			}
			double num3 = (_planeA.D - _planeA.A * num - _planeA.C * num2) / _planeA.B;
			double num4 = (_planeB.D - _planeB.A * num - _planeB.C * num2) / _planeB.B;
			_lastDeltaZ = Math.Abs(num3 - num4);
			_viewport.Invalidate();
			MessageBox.Show("Plane Delta Z = " + _lastDeltaZ.ToString("F3") + " mm");
		}

		private void SavePlaneTemplatesToScanner()
		{
			if (_scanner == null)
			{
				MessageBox.Show("Scanner bagli degil.");
				return;
			}
			if (_renderPoints == null || _renderPoints.Length == 0)
			{
				MessageBox.Show("Point cloud bos.");
				return;
			}
			if (!ComputeUvBoundsForPlaneLabel(1, out var roi, out var count) || !ComputeUvBoundsForPlaneLabel(2, out var roi2, out var count2))
			{
				MessageBox.Show("Plane A ve Plane B icin yeterli UV noktasi yok.\nPi tarafinda UV destekli point cloud aktif olmali.");
				return;
			}
			roi = ExpandRect(roi, 12);
			roi2 = ExpandRect(roi2, 12);
			_scanner.PlaneARoi = roi;
			_scanner.PlaneBRoi = roi2;
			_scanner.PlaneAutoEnabled = true;
			try
			{
				Devices.SaveDevices();
			}
			catch
			{
			}
			MessageBox.Show("Plane ROI kaydedildi.\nPlaneA: " + roi.ToString() + " (" + count + " pts)\nPlaneB: " + roi2.ToString() + " (" + count2 + " pts)\nBundan sonraki scanlerde dZ otomatik hesaplanir.");
		}

		private bool ComputeUvBoundsForPlaneLabel(int labelBit, out Rectangle roi, out int count)
		{
			roi = Rectangle.Empty;
			count = 0;
			int num = int.MaxValue;
			int num2 = int.MaxValue;
			int num3 = int.MinValue;
			int num4 = int.MinValue;
			for (int i = 0; i < _renderPoints.Length; i++)
			{
				if ((_planeLabels[i] & labelBit) == 0)
				{
					continue;
				}
				Scanner3D.PointXYZRGBA pointXYZRGBA = _renderPoints[i];
				if (pointXYZRGBA.U != 0 || pointXYZRGBA.V != 0)
				{
					int u = pointXYZRGBA.U;
					int v = pointXYZRGBA.V;
					if (u < num)
					{
						num = u;
					}
					if (u > num3)
					{
						num3 = u;
					}
					if (v < num2)
					{
						num2 = v;
					}
					if (v > num4)
					{
						num4 = v;
					}
					count++;
				}
			}
			if (count < 30 || num >= num3 || num2 >= num4)
			{
				return false;
			}
			roi = new Rectangle(num, num2, num3 - num + 1, num4 - num2 + 1);
			return true;
		}

		private static Rectangle ExpandRect(Rectangle r, int pad)
		{
			return new Rectangle(Math.Max(0, r.X - pad), Math.Max(0, r.Y - pad), r.Width + pad * 2, r.Height + pad * 2);
		}

		private bool FitPlaneFromIndices(List<int> idxList, out PlaneFit fit)
		{
			fit = default;
			if (idxList == null || idxList.Count < 30)
			{
				return false;
			}
			double num = 0.0;
			double num2 = 0.0;
			double num3 = 0.0;
			double num4 = 0.0;
			double num5 = 0.0;
			double num6 = 0.0;
			double num7 = 0.0;
			double num8 = 0.0;
			int num9 = 0;
			for (int i = 0; i < idxList.Count; i++)
			{
				int num10 = idxList[i];
				if (num10 >= 0 && num10 < _renderPoints.Length)
				{
					Scanner3D.PointXYZRGBA pointXYZRGBA = _renderPoints[num10];
					if (IsFinite(pointXYZRGBA.X) && IsFinite(pointXYZRGBA.Y) && IsFinite(pointXYZRGBA.Z))
					{
						double num11 = pointXYZRGBA.X;
						double num12 = pointXYZRGBA.Y;
						double num13 = pointXYZRGBA.Z;
						num += num11;
						num2 += num12;
						num3 += num13;
						num4 += num11 * num11;
						num5 += num12 * num12;
						num6 += num11 * num12;
						num7 += num11 * num13;
						num8 += num12 * num13;
						num9++;
					}
				}
			}
			if (num9 < 30)
			{
				return false;
			}
			if (!Solve3x3(new double[3, 4]
			{
				{ num4, num6, num, num7 },
				{ num6, num5, num2, num8 },
				{ num, num2, num9, num3 }
			}, out var num14, out var num15, out var z))
			{
				return false;
			}
			fit.A = 0.0 - num14;
			fit.B = 1.0;
			fit.C = 0.0 - num15;
			fit.D = z;
			fit.CentroidX = num / (double)num9;
			fit.CentroidY = num2 / (double)num9;
			fit.CentroidZ = num3 / (double)num9;
			fit.Count = num9;
			return true;
		}

		private static bool Solve3x3(double[,] m, out double x, out double y, out double z)
		{
			x = (y = (z = 0.0));
			for (int i = 0; i < 3; i++)
			{
				int num = i;
				double num2 = Math.Abs(m[i, i]);
				for (int j = i + 1; j < 3; j++)
				{
					double num3 = Math.Abs(m[j, i]);
					if (num3 > num2)
					{
						num2 = num3;
						num = j;
					}
				}
				if (num2 < 1E-12)
				{
					return false;
				}
				if (num != i)
				{
					for (int k = i; k < 4; k++)
					{
						double num4 = m[i, k];
						m[i, k] = m[num, k];
						m[num, k] = num4;
					}
				}
				double num5 = m[i, i];
				for (int l = i; l < 4; l++)
				{
					m[i, l] /= num5;
				}
				for (int n = 0; n < 3; n++)
				{
					if (n != i)
					{
						double num6 = m[n, i];
						for (int num7 = i; num7 < 4; num7++)
						{
							m[n, num7] -= num6 * m[i, num7];
						}
					}
				}
			}
			x = m[0, 3];
			y = m[1, 3];
			z = m[2, 3];
			return true;
		}

		private void GetProjectionParams(int width, int height, out float rcx, out float rcy, out float rcz, out float cyaw, out float syaw, out float cpit, out float spit, out float scale, out float persp, out float ox, out float oy, out float scene)
		{
			float num = (_minX + _maxX) * 0.5f;
			float num2 = (_minY + _maxY) * 0.5f;
			float num3 = (_minZ + _maxZ) * 0.5f;
			float val = _maxX - _minX;
			float val2 = _maxY - _minY;
			float val3 = _maxZ - _minZ;
			scene = Math.Max(1E-06f, Math.Max(val, Math.Max(val2, val3)));
			float num4 = (float)Math.Min(width, height) * 0.82f / scene;
			scale = num4 * _zoom;
			float num5 = _yawDeg * (float)Math.PI / 180f;
			float num6 = _pitchDeg * (float)Math.PI / 180f;
			cyaw = (float)Math.Cos(num5);
			syaw = (float)Math.Sin(num5);
			cpit = (float)Math.Cos(num6);
			spit = (float)Math.Sin(num6);
			persp = 2f / scene;
			ox = (float)width * 0.5f + _panX;
			oy = (float)height * 0.5f + _panY;
			rcx = (_hasPivot ? _pivotX : num);
			rcy = (_hasPivot ? _pivotY : num2);
			rcz = (_hasPivot ? _pivotZ : num3);
		}

		private void ApplyRoiToScanner()
		{
			if (_scanner == null)
			{
				MessageBox.Show("Scanner bagli degil.");
				return;
			}
			if (_roiRect.Width < 6 || _roiRect.Height < 6)
			{
				MessageBox.Show("Önce ROI cizin (ROI On -> surukle).");
				return;
			}
			if (_renderPoints == null || _renderPoints.Length == 0)
			{
				MessageBox.Show("Point cloud bos.");
				return;
			}
			int num = _viewport.ClientSize.Width;
			int num2 = _viewport.ClientSize.Height;
			float num3 = (_minX + _maxX) * 0.5f;
			float num4 = (_minY + _maxY) * 0.5f;
			float num5 = (_minZ + _maxZ) * 0.5f;
			float val = _maxX - _minX;
			float val2 = _maxY - _minY;
			float val3 = _maxZ - _minZ;
			float num6 = Math.Max(1E-06f, Math.Max(val, Math.Max(val2, val3)));
			float scale = (float)Math.Min(num, num2) * 0.82f / num6 * _zoom;
			float num7 = _yawDeg * (float)Math.PI / 180f;
			float num8 = _pitchDeg * (float)Math.PI / 180f;
			float cyaw = (float)Math.Cos(num7);
			float syaw = (float)Math.Sin(num7);
			float cpit = (float)Math.Cos(num8);
			float spit = (float)Math.Sin(num8);
			float persp = 2f / num6;
			float ox = (float)num * 0.5f + _panX;
			float oy = (float)num2 * 0.5f + _panY;
			float cx = (_hasPivot ? _pivotX : num3);
			float cy = (_hasPivot ? _pivotY : num4);
			float cz = (_hasPivot ? _pivotZ : num5);
			int num9 = int.MaxValue;
			int num10 = int.MaxValue;
			int num11 = int.MinValue;
			int num12 = int.MinValue;
			int num13 = 0;
			int num14 = 0;
			Scanner3D.PointXYZRGBA[] array = ((_points != null && _points.Length != 0) ? _points : _renderPoints);
			for (int i = 0; i < array.Length; i++)
			{
				Scanner3D.PointXYZRGBA pointXYZRGBA = array[i];
				if (!IsFinite(pointXYZRGBA.X) || !IsFinite(pointXYZRGBA.Y) || !IsFinite(pointXYZRGBA.Z) || Math.Abs(pointXYZRGBA.X) > 1000000f || Math.Abs(pointXYZRGBA.Y) > 1000000f || Math.Abs(pointXYZRGBA.Z) > 1000000f || !ProjectToScreen(pointXYZRGBA.X, pointXYZRGBA.Y, pointXYZRGBA.Z, cx, cy, cz, cyaw, syaw, cpit, spit, scale, persp, ox, oy, out var px, out var py) || !_roiRect.Contains(px, py))
				{
					continue;
				}
				num13++;
				if (pointXYZRGBA.U != 0 || pointXYZRGBA.V != 0)
				{
					if (pointXYZRGBA.U < num9)
					{
						num9 = pointXYZRGBA.U;
					}
					if (pointXYZRGBA.U > num11)
					{
						num11 = pointXYZRGBA.U;
					}
					if (pointXYZRGBA.V < num10)
					{
						num10 = pointXYZRGBA.V;
					}
					if (pointXYZRGBA.V > num12)
					{
						num12 = pointXYZRGBA.V;
					}
					num14++;
				}
			}
			if (num13 < 50)
			{
				MessageBox.Show("ROI icinde yeterli nokta yok. Z+ bakista ROI cizmeyi deneyin.");
			}
			else if (num14 < 20 || num9 >= num11 || num10 >= num12)
			{
				int num15 = ((_scanner.width > 0) ? _scanner.width : 1456);
				int num16 = ((_scanner.height > 0) ? _scanner.height : 1088);
				try
				{
					JObject status = _scanner.GetStatus();
					if (status != null)
					{
						int valueOrDefault = status.Value<int?>("raw_frame_width").GetValueOrDefault();
						int valueOrDefault2 = status.Value<int?>("raw_frame_height").GetValueOrDefault();
						if (valueOrDefault > 0 && valueOrDefault2 > 0)
						{
							num15 = valueOrDefault;
							num16 = valueOrDefault2;
						}
					}
				}
				catch
				{
				}
				int num17 = int.MaxValue;
				int num18 = int.MaxValue;
				int num19 = int.MinValue;
				int num20 = int.MinValue;
				Scanner3D.PointXYZRGBA[] array2 = ((_points != null && _points.Length != 0) ? _points : _renderPoints);
				for (int j = 0; j < array2.Length; j++)
				{
					Scanner3D.PointXYZRGBA pointXYZRGBA2 = array2[j];
					if (IsFinite(pointXYZRGBA2.X) && IsFinite(pointXYZRGBA2.Y) && IsFinite(pointXYZRGBA2.Z) && !(Math.Abs(pointXYZRGBA2.X) > 1000000f) && !(Math.Abs(pointXYZRGBA2.Y) > 1000000f) && !(Math.Abs(pointXYZRGBA2.Z) > 1000000f) && ProjectToScreen(pointXYZRGBA2.X, pointXYZRGBA2.Y, pointXYZRGBA2.Z, cx, cy, cz, cyaw, syaw, cpit, spit, scale, persp, ox, oy, out var px2, out var py2))
					{
						if (px2 < num17)
						{
							num17 = px2;
						}
						if (px2 > num19)
						{
							num19 = px2;
						}
						if (py2 < num18)
						{
							num18 = py2;
						}
						if (py2 > num20)
						{
							num20 = py2;
						}
					}
				}
				if (num17 == int.MaxValue || num18 == int.MaxValue || num19 <= num17 || num20 <= num18)
				{
					num17 = 0;
					num18 = 0;
					num19 = Math.Max(1, num - 1);
					num20 = Math.Max(1, num2 - 1);
				}
				Rectangle rectangle = Rectangle.Intersect(_roiRect, new Rectangle(num17, num18, Math.Max(1, num19 - num17), Math.Max(1, num20 - num18)));
				if (rectangle.Width <= 1 || rectangle.Height <= 1)
				{
					rectangle = _roiRect;
				}
				double num21 = (double)(rectangle.Left - num17) / (double)Math.Max(1, num19 - num17);
				double num22 = (double)(rectangle.Top - num18) / (double)Math.Max(1, num20 - num18);
				double num23 = (double)(rectangle.Right - num17) / (double)Math.Max(1, num19 - num17);
				double num24 = (double)(rectangle.Bottom - num18) / (double)Math.Max(1, num20 - num18);
				if (num21 < 0.0)
				{
					num21 = 0.0;
				}
				if (num22 < 0.0)
				{
					num22 = 0.0;
				}
				if (num23 > 1.0)
				{
					num23 = 1.0;
				}
				if (num24 > 1.0)
				{
					num24 = 1.0;
				}
				int num25 = (int)Math.Round(num21 * (double)num15);
				int num26 = (int)Math.Round(num22 * (double)num16);
				int num27 = (int)Math.Round((num23 - num21) * (double)num15);
				int num28 = (int)Math.Round((num24 - num22) * (double)num16);
				int num29 = num25 + num27 / 2;
				int num30 = num26 + num28 / 2;
				num27 = (int)Math.Round((double)num27 * 1.35);
				num28 = (int)Math.Round((double)num28 * 1.35);
				num25 = num29 - num27 / 2;
				num26 = num30 - num28 / 2;
				if (num27 < 4)
				{
					num27 = 4;
				}
				if (num28 < 4)
				{
					num28 = 4;
				}
				if (num25 < 0)
				{
					num25 = 0;
				}
				if (num26 < 0)
				{
					num26 = 0;
				}
				if (num25 + num27 > num15)
				{
					num27 = Math.Max(1, num15 - num25);
				}
				if (num26 + num28 > num16)
				{
					num28 = Math.Max(1, num16 - num26);
				}
				_scanner.ReconRoiEnabled = true;
				_scanner.ReconRoi = new Rectangle(num25, num26, num27, num28);
				try
				{
					Devices.SaveDevices();
				}
				catch
				{
				}
				_roiMode = false;
				string text = (_scanner.LastPointCloudHasUv ? "" : "\nNot: Pi point cloud paketi UV icermiyor. Pi servisini son binary ile yeniden deploy/restart et.");
				MessageBox.Show("UV metadata bulunamadi, ROI yaklasik olarak set edildi: " + _scanner.ReconRoi.ToString() + text);
			}
			else
			{
				_scanner.ReconRoiEnabled = true;
				_scanner.ReconRoi = new Rectangle(num9, num10, num11 - num9 + 1, num12 - num10 + 1);
				try
				{
					Devices.SaveDevices();
				}
				catch
				{
				}
				_roiMode = false;
				MessageBox.Show("ROI set edildi: " + _scanner.ReconRoi.ToString() + "\nSonraki scan'lerde kullanilacak.");
			}
		}

		private void ClearRoiOnScanner()
		{
			if (_scanner != null)
			{
				_scanner.ReconRoiEnabled = false;
				_scanner.ReconRoi = Rectangle.Empty;
				try
				{
					Devices.SaveDevices();
				}
				catch
				{
				}
			}
			_roiMode = false;
			_roiDragging = false;
			_roiRect = Rectangle.Empty;
			_viewport.Invalidate();
			MessageBox.Show("ROI kapatildi. Sonraki scan full olacak.");
		}

		private void EditZCutOffset()
		{
			string text = ShowInputDialog("Offset (mm)", "ZPlane offset", _zCutOffsetMm.ToString("F2"));
			if (!string.IsNullOrWhiteSpace(text))
			{
				if (!float.TryParse(text.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					MessageBox.Show("Offset sayisal olmali.");
					return;
				}
				if (result < 0f || result > 2000f)
				{
					MessageBox.Show("Offset 0..2000 mm araliginda olmali.");
					return;
				}
				_zCutOffsetMm = result;
				_viewport.Invalidate();
			}
		}

		private void ApplyZCutPlaneToScanner()
		{
			if (_scanner == null)
			{
				MessageBox.Show("Scanner bagli degil.");
				return;
			}
			if (!_zCutHasPlane)
			{
				MessageBox.Show("Z+ bakista bir referans nokta sec (ZP Pick).");
				return;
			}
			float num = _zCutPlaneMm - _zCutOffsetMm;
			if (float.IsNaN(num) || float.IsInfinity(num))
			{
				MessageBox.Show("Gecersiz kesme degeri.");
				return;
			}
			_scanner.ReconDepthEnabled = true;
			_scanner.ReconDepthMinMm = num;
			_scanner.ReconDepthMaxMm = 1000000f;
			try
			{
				Devices.SaveDevices();
			}
			catch
			{
			}
			_viewport.Invalidate();
			MessageBox.Show("Z-plane filtresi set edildi. Keep z >= " + num.ToString("F3") + " mm");
		}

		private void ClearZCutPlaneOnScanner()
		{
			if (_scanner != null)
			{
				_scanner.ReconDepthEnabled = false;
				_scanner.ReconDepthMinMm = -1f;
				_scanner.ReconDepthMaxMm = -1f;
				try
				{
					Devices.SaveDevices();
				}
				catch
				{
				}
			}
			_zCutPickMode = false;
			_zCutHasPlane = false;
			_viewport.Invalidate();
			MessageBox.Show("Z-plane filtre kapatildi.");
		}

		private static string ShowInputDialog(string title, string label, string defaultValue)
		{
			using (Form form = new Form())
			{
				using (Label label2 = new Label())
				{
					using (TextBox textBox = new TextBox())
					{
						using (Button button = new Button())
						{
							using (Button button2 = new Button())
							{
								form.Text = title;
								form.Width = 320;
								form.Height = 150;
								form.FormBorderStyle = FormBorderStyle.FixedDialog;
								form.StartPosition = FormStartPosition.CenterParent;
								form.MinimizeBox = false;
								form.MaximizeBox = false;
								label2.Left = 12;
								label2.Top = 12;
								label2.Width = 280;
								label2.Text = label;
								textBox.Left = 12;
								textBox.Top = 34;
								textBox.Width = 280;
								textBox.Text = defaultValue;
								button.Text = "OK";
								button.Left = 136;
								button.Top = 70;
								button.Width = 75;
								button.DialogResult = DialogResult.OK;
								button2.Text = "Cancel";
								button2.Left = 217;
								button2.Top = 70;
								button2.Width = 75;
								button2.DialogResult = DialogResult.Cancel;
								form.Controls.Add(label2);
								form.Controls.Add(textBox);
								form.Controls.Add(button);
								form.Controls.Add(button2);
								form.AcceptButton = button;
								form.CancelButton = button2;
								return (form.ShowDialog() == DialogResult.OK) ? textBox.Text : string.Empty;
							}
						}
					}
				}
			}
		}

		private static Rectangle NormalizeRect(Point a, Point b)
		{
			int num = Math.Min(a.X, b.X);
			int num2 = Math.Min(a.Y, b.Y);
			int num3 = Math.Abs(a.X - b.X);
			int num4 = Math.Abs(a.Y - b.Y);
			return new Rectangle(num, num2, num3, num4);
		}

		private bool TryPickPivot(Point mouse, out float px, out float py, out float pz)
		{
			px = (py = (pz = 0f));
			if (_renderPoints == null || _renderPoints.Length == 0)
			{
				return false;
			}
			int num = _viewport.ClientSize.Width;
			int num2 = _viewport.ClientSize.Height;
			if (num <= 2 || num2 <= 2)
			{
				return false;
			}
			float num3 = (_minX + _maxX) * 0.5f;
			float num4 = (_minY + _maxY) * 0.5f;
			float num5 = (_minZ + _maxZ) * 0.5f;
			float val = _maxX - _minX;
			float val2 = _maxY - _minY;
			float val3 = _maxZ - _minZ;
			float num6 = Math.Max(1E-06f, Math.Max(val, Math.Max(val2, val3)));
			float scale = (float)Math.Min(num, num2) * 0.82f / num6 * _zoom;
			float num7 = _yawDeg * (float)Math.PI / 180f;
			float num8 = _pitchDeg * (float)Math.PI / 180f;
			float cyaw = (float)Math.Cos(num7);
			float syaw = (float)Math.Sin(num7);
			float cpit = (float)Math.Cos(num8);
			float spit = (float)Math.Sin(num8);
			float persp = 2f / num6;
			float ox = (float)num * 0.5f + _panX;
			float oy = (float)num2 * 0.5f + _panY;
			float cx = (_hasPivot ? _pivotX : num3);
			float cy = (_hasPivot ? _pivotY : num4);
			float cz = (_hasPivot ? _pivotZ : num5);
			int num9 = int.MaxValue;
			float num10 = float.NegativeInfinity;
			int num11 = 14 * 14;
			for (int i = 0; i < _renderPoints.Length; i++)
			{
				Scanner3D.PointXYZRGBA pointXYZRGBA = _renderPoints[i];
				if (ProjectToScreen(pointXYZRGBA.X, pointXYZRGBA.Y, pointXYZRGBA.Z, cx, cy, cz, cyaw, syaw, cpit, spit, scale, persp, ox, oy, out var px2, out var py2, out var depth))
				{
					int num12 = px2 - mouse.X;
					int num13 = py2 - mouse.Y;
					int num14 = num12 * num12 + num13 * num13;
					if (num14 <= num11 && (num14 < num9 || (num14 == num9 && depth > num10)))
					{
						num9 = num14;
						num10 = depth;
						px = pointXYZRGBA.X;
						py = pointXYZRGBA.Y;
						pz = pointXYZRGBA.Z;
					}
				}
			}
			return num9 != int.MaxValue;
		}

		private static bool ProjectToScreen(float wx, float wy, float wz, float cx, float cy, float cz, float cyaw, float syaw, float cpit, float spit, float scale, float persp, float ox, float oy, out int px, out int py)
		{
			float depth;
			return ProjectToScreen(wx, wy, wz, cx, cy, cz, cyaw, syaw, cpit, spit, scale, persp, ox, oy, out px, out py, out depth);
		}

		private static bool ProjectToScreen(float wx, float wy, float wz, float cx, float cy, float cz, float cyaw, float syaw, float cpit, float spit, float scale, float persp, float ox, float oy, out int px, out int py, out float depth)
		{
			float num = wx - cx;
			float num2 = wy - cy;
			float num3 = wz - cz;
			float num4 = cyaw * num + syaw * num3;
			float num5 = (0f - syaw) * num + cyaw * num3;
			float num6 = cpit * num2 - spit * num5;
			float num7 = spit * num2 + cpit * num5;
			float num8 = 1f / (1f + Math.Max(-0.85f, num7 * persp));
			px = (int)(ox + num4 * scale * num8);
			py = (int)(oy - num6 * scale * num8);
			depth = num7;
			return true;
		}

		private void BuildRenderCache()
		{
			if (_points == null || _points.Length == 0)
			{
				_renderPoints = Array.Empty<Scanner3D.PointXYZRGBA>();
				return;
			}
			List<Scanner3D.PointXYZRGBA> list = new List<Scanner3D.PointXYZRGBA>(_points.Length);
			Scanner3D.PointXYZRGBA[] points = _points;
			for (int i = 0; i < points.Length; i++)
			{
				Scanner3D.PointXYZRGBA item = points[i];
				if (IsFinite(item.X) && IsFinite(item.Y) && IsFinite(item.Z) && !(Math.Abs(item.X) > 1000000f) && !(Math.Abs(item.Y) > 1000000f) && !(Math.Abs(item.Z) > 1000000f))
				{
					list.Add(item);
				}
			}
			if (list.Count == 0)
			{
				_renderPoints = Array.Empty<Scanner3D.PointXYZRGBA>();
				return;
			}
			float[] array = new float[list.Count];
			float[] array2 = new float[list.Count];
			float[] array3 = new float[list.Count];
			for (int j = 0; j < list.Count; j++)
			{
				array[j] = list[j].X;
				array2[j] = list[j].Y;
				array3[j] = list[j].Z;
			}
			float num = Percentile(array, 1f);
			float num2 = Percentile(array, 99f);
			float num3 = Percentile(array2, 1f);
			float num4 = Percentile(array2, 99f);
			float num5 = Percentile(array3, 1f);
			float num6 = Percentile(array3, 99f);
			List<Scanner3D.PointXYZRGBA> list2 = new List<Scanner3D.PointXYZRGBA>(list.Count);
			for (int k = 0; k < list.Count; k++)
			{
				Scanner3D.PointXYZRGBA item2 = list[k];
				if (!(item2.X < num) && !(item2.X > num2) && !(item2.Y < num3) && !(item2.Y > num4) && !(item2.Z < num5) && !(item2.Z > num6))
				{
					list2.Add(item2);
				}
			}
			if (list2.Count < Math.Max(2000, list.Count / 20))
			{
				list2 = list;
			}
			_renderPoints = list2.ToArray();
			_planeLabels = new byte[_renderPoints.Length];
			_planeAIdx.Clear();
			_planeBIdx.Clear();
			_planeAReady = false;
			_planeBReady = false;
			_lastDeltaZ = double.NaN;
			_minX = float.PositiveInfinity;
			_maxX = float.NegativeInfinity;
			_minY = float.PositiveInfinity;
			_maxY = float.NegativeInfinity;
			_minZ = float.PositiveInfinity;
			_maxZ = float.NegativeInfinity;
			for (int l = 0; l < _renderPoints.Length; l++)
			{
				Scanner3D.PointXYZRGBA pointXYZRGBA = _renderPoints[l];
				if (pointXYZRGBA.X < _minX)
				{
					_minX = pointXYZRGBA.X;
				}
				if (pointXYZRGBA.X > _maxX)
				{
					_maxX = pointXYZRGBA.X;
				}
				if (pointXYZRGBA.Y < _minY)
				{
					_minY = pointXYZRGBA.Y;
				}
				if (pointXYZRGBA.Y > _maxY)
				{
					_maxY = pointXYZRGBA.Y;
				}
				if (pointXYZRGBA.Z < _minZ)
				{
					_minZ = pointXYZRGBA.Z;
				}
				if (pointXYZRGBA.Z > _maxZ)
				{
					_maxZ = pointXYZRGBA.Z;
				}
			}
		}

		private static float Percentile(float[] arr, float p)
		{
			if (arr == null || arr.Length == 0)
			{
				return 0f;
			}
			float[] array = (float[])arr.Clone();
			Array.Sort(array);
			if (p <= 0f)
			{
				return array[0];
			}
			if (p >= 100f)
			{
				return array[array.Length - 1];
			}
			float num = (float)(array.Length - 1) * (p / 100f);
			int num2 = (int)Math.Floor(num);
			int num3 = Math.Min(array.Length - 1, num2 + 1);
			float num4 = num - (float)num2;
			return array[num2] * (1f - num4) + array[num3] * num4;
		}

		private static bool IsFinite(float v)
		{
			if (!float.IsNaN(v))
			{
				return !float.IsInfinity(v);
			}
			return false;
		}
	}
}
