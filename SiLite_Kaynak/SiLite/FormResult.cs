using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ColorProgressBar;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormResult : Form, IDisposable
	{
		public static List<bool> listPassOrFails = new List<bool>();

		public new string Name = "";

		public FeatureType Type;

		public string subFeature = "";

		public Distance distance;

		public ROI measurementROI;

		public string ocrResult;

		public bool drawSelected;

		public Position position;

		public CMD cmd;

		public List<ModelFinder> modelFinder;

		public BlobFinder blobFinder;

		public Scan3D scan3D;

		public DataMatrix dataMatrix;

		public PrintOut printOut;

		public TriggerAll triggerAll;

		public DataExport dataExport;

		public TesseractOcr dataOCR;

		public SaveImage saveImage;

		public AnomalyDetector anomalyDetector;

		public PatternMatcher patternMatcher;

		public LaserProfiler laserProfiler;

		public StereoTriangulation stereoTriangulation;

		public Plane3d plane3d;

		public CenterFind centerFind;

		public PointsToRegression pntsToRegression;

		public Wait waitValue;

		public GraphicModel.Circle circle;

		public GraphicModel.Segment segment;

		public global::ColorProgressBar.ColorProgressBar colorProgressBar;

		public FormResult()
		{
			InitializeComponent();
		}

		public void ShowToleranceBar(Distance distance, double actualVal)
		{
			if (distance.tolerance.nominal == 0.0)
			{
				_ = distance.result;
			}
			else
			{
				_ = distance.tolerance.nominal;
			}
			if (distance.tolerance.upperTol == 0.0 && distance.tolerance.lowerTol == 0.0)
			{
				colorProgressBar.BarColor = Color.Gray;
				distance.tolerance.result = Tolerance.enumResults.NOT_TOLERANCED;
				return;
			}
			double upperTol = distance.tolerance.upperTol;
			double lowerTol = distance.tolerance.lowerTol;
			DahsBoardForm.isAllMeasurementPass = true;
			double num = (upperTol - lowerTol) / 8.0;
			double num2 = num * 10.0;
			int num3 = (int)((actualVal - (lowerTol - num)) * 1000.0 / num2);
			if (num3 > 950 && num3 <= 1000)
			{
				colorProgressBar.BarColor = Color.Red;
				colorProgressBar.Value = num3;
				lblResult.ForeColor = Color.Red;
				DahsBoardForm.isAllMeasurementPass = false;
				distance.tolerance.result = Tolerance.enumResults.NOGO;
			}
			else if (num3 <= 950 && num3 >= 50)
			{
				colorProgressBar.BarColor = Color.Lime;
				colorProgressBar.Value = num3;
				lblResult.ForeColor = Color.Lime;
				DahsBoardForm.isAllMeasurementPass = true;
				distance.tolerance.result = Tolerance.enumResults.GO;
			}
			else if (num3 < 50 && num3 >= 0)
			{
				colorProgressBar.BarColor = Color.Red;
				colorProgressBar.Value = num3;
				lblResult.ForeColor = Color.Red;
				DahsBoardForm.isAllMeasurementPass = false;
				distance.tolerance.result = Tolerance.enumResults.NOGO;
			}
			else if (num3 < 0)
			{
				colorProgressBar.BarColor = Color.Red;
				colorProgressBar.Value = 0;
				lblResult.ForeColor = Color.Red;
				DahsBoardForm.isAllMeasurementPass = false;
				distance.tolerance.result = Tolerance.enumResults.NOGO;
			}
			else
			{
				colorProgressBar.BarColor = Color.Red;
				colorProgressBar.Value = 1000;
				lblResult.ForeColor = Color.Red;
				DahsBoardForm.isAllMeasurementPass = false;
				distance.tolerance.result = Tolerance.enumResults.NOGO;
			}
			if (StartMeasurement.partNotFound)
			{
				listPassOrFails.Add(item: false);
			}
			else
			{
				listPassOrFails.Add(DahsBoardForm.isAllMeasurementPass);
			}
			BeginInvoke((MethodInvoker)(() =>
			{
				Refresh();
			}));
		}

		private void FormResult_Paint(object sender, PaintEventArgs e)
		{
			e.Graphics.DrawLine(new Pen(Color.Gray, 1f), new Point(colorProgressBar.Location.X + colorProgressBar.Size.Width / 10, colorProgressBar.Location.Y - 10), new Point(colorProgressBar.Location.X + colorProgressBar.Size.Width / 10, colorProgressBar.Location.Y + colorProgressBar.Size.Height + 10));
			e.Graphics.DrawLine(new Pen(Color.Gray, 1f), new Point(colorProgressBar.Location.X + 9 * colorProgressBar.Size.Width / 10, colorProgressBar.Location.Y - 10), new Point(colorProgressBar.Location.X + 9 * colorProgressBar.Size.Width / 10, colorProgressBar.Location.Y + colorProgressBar.Size.Height + 10));
			if (drawSelected)
			{
				e.Graphics.DrawRectangle(Pens.LimeGreen, 1, 1, Width - 5, Height - 2);
			}
		}
	}
}
