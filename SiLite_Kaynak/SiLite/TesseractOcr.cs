using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.OCR;
using Emgu.CV.Structure;

namespace SiLite
{
	[Serializable]
	public class TesseractOcr
	{
		public Image<Gray, byte> image;

		public ROI roi;

		public string text;

		public int acceptenceLevel = 70;

		public int numberOfPatternFind;

		public string ocrPath = "";

		public string patternFileName;

		public PointF[] edgePoints;

		public PointF centerPoint;

		public double result;

		public string name;

		private double center_x;

		private double center_y;

		public PointF[] points;

		public bool isPatternNeedUpdate;

		public CamInfo whichCamera;

		public bool useHdrImage;

		public DataMatrix dataMatrix;

		public List<TesseractOcr> listOcrForCombining = new List<TesseractOcr>();

		public string getText => text;

		public TesseractOcr()
		{
		}

		public TesseractOcr(Image<Gray, byte> img, ROI roi)
		{
			image = img;
			this.roi = roi;
		}

		public double DefineOCR(Image<Gray, byte> image)
		{
			double num = 0.0;
			try
			{
				image.ROI = roi.getRect;
				Image<Gray, byte> image2 = image.Clone();
				image2.Save("tesseractImage.bmp");
				Tesseract tesseract = new Tesseract(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata"), "eng", OcrEngineMode.Default);
				tesseract.SetImage(image2);
				tesseract.Recognize();
				string value = (text = Regex.Replace(tesseract.GetUTF8Text(), "\\s+", ""));
				num = ((!string.IsNullOrEmpty(value)) ? 1.0 : 0.0);
				MessageBox.Show(value);
				return num;
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: false, isFault: false);
				});
				return 0.0;
			}
		}

		public double FindOCRText(Image<Gray, byte> image, out string data)
		{
			double num = 0.0;
			data = "";
			try
			{
				image.ROI = roi.getRect;
				Image<Gray, byte> image2 = image.Clone();
				Tesseract tesseract = new Tesseract(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tessdata"), "eng", OcrEngineMode.Default);
				tesseract.SetImage(image2);
				tesseract.Recognize();
				string uTF8Text = tesseract.GetUTF8Text();
				text = Regex.Replace(uTF8Text, "\\s+", "");
				data = text;
				num = ((!string.IsNullOrEmpty(text)) ? 1.0 : 0.0);
				UpdateErrorInfo.ShowOnRunInfo("OCR Text : " + text, clearBeforeText: false, isFault: false);
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: false, isFault: false);
				});
				result = 0.0;
			}
			return num;
		}
	}
}
