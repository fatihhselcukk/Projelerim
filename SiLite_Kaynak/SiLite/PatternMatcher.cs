using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

namespace SiLite
{
	[Serializable]
	public class PatternMatcher
	{
		public int acceptenceLevel = 70;

		public int numberOfPatternFind;

		public ROI roi;

		public string tempPatternMatcherPath = "";

		public PointF[] edgePoints;

		public PointF modelcenterPoint;

		public double modelAngle;

		[NonSerialized]
		public double result;

		public string name;

		private double center_x;

		private double center_y;

		public PointF[] points;

		public bool isPatternNeedUpdate;

		public double DistanceZ;

		public double zResetValue;

		public patternAccuracy selectedAccuracy = patternAccuracy.MEDIUM;

		public PiCamera piCam;

		/// <summary>USB (TIS) kamera adı (Config.cameraInfos). piCam yoksa görüntü bu kameradan alınır.</summary>
		[System.Runtime.Serialization.OptionalField]
		public string usbCamName;

		public bool getNewImage;

		public bool multiple_search;

		public PointF searchedPatternLocation;

		public double searchedPatternAngle;

		public double searchedScore;

		public int index_number;

		public bool searchMode;

		public PatternMatcher refPattern;

		public List<PatternMatcher> subPatterns;

		public double searchAreaLimitX;

		public double searchAreaLimitY;

		public double searchAreaLimitWidth;

		public double searchAreaLimitHeight;

		public bool drawSearchArea;

		public int searchOffset;

		public string illuminationType;

		public string lightColour;

		public double hdrFusionCoverage;

		public PatternMatcher()
		{
			index_number++;
		}

		public double DefinePattern(Image<Gray, byte> image)
		{
			Rectangle rectangle = Rectangle.Intersect(roi.getRect, new Rectangle(0, 0, image.Width, image.Height));
			if (rectangle.IsEmpty)
			{
				MessageBox.Show(lightColour + " ışık altında model tanımlama başarısız oldu ! \n Lütfen farklı bir ışıklandırma altında tekrar deneyiniz.");
				return 0.0;
			}
			Mat mat = new Mat(image.Mat, rectangle);
			string text = "Database/Temp";
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			string filename = text + "/tempPatternMatching" + name + ".png";
			CvInvoke.Imwrite(filename, mat);
			tempPatternMatcherPath = filename;
			double num = RunTemplateMatch(image.Mat, mat, null, out var matchLoc, out var _);
			if (num < (double)acceptenceLevel)
			{
				numberOfPatternFind = 0;
				MessageBox.Show("Eşleşme Bulunamadı ! \n Lütfen ROI alanını unique olarak seçim yapınız.");
				return 0.0;
			}
			numberOfPatternFind = 1;
			if (searchMode && (piCam != null || !string.IsNullOrEmpty(usbCamName)))
			{
				NewReferenceForm.pat_def_search_x = matchLoc.X;
				NewReferenceForm.pat_def_search_y = matchLoc.Y;
				NewReferenceForm.drawPatternDefineCenterPoint = true;
			}
			return num;
		}

		public double RunPatternMatching(Image<Gray, byte> image)
		{
			if (image == null)
			{
				numberOfPatternFind = 0;
				result = 0.0;
				searchedScore = 0.0;
				searchedPatternLocation = default;
				searchedPatternAngle = 0.0;
				return 0.0;
			}
			string text = "Database/" + DahsBoardForm.reff.referenceName + name + ".png";
			if (!File.Exists(text))
			{
				return 0.0;
			}
			Mat mat = CvInvoke.Imread(text, ImreadModes.Grayscale);
			if (mat == null || mat.IsEmpty)
			{
				return 0.0;
			}
			Rectangle? searchRegion = null;
			if (!searchMode)
			{
				Rectangle a = roi.getRect;
				if (searchOffset > 0)
				{
					a = new Rectangle(a.X - searchOffset, a.Y - searchOffset, a.Width + searchOffset * 2, a.Height + searchOffset * 2);
				}
				searchRegion = Rectangle.Intersect(a, new Rectangle(0, 0, image.Width, image.Height));
			}
			else if (refPattern != null && refPattern.searchedScore > 0.0)
			{
				searchAreaLimitX = (double)refPattern.searchedPatternLocation.X - roi.getRectWidth / 2.0 - 50.0;
				searchAreaLimitY = refPattern.searchedPatternLocation.Y - roi.getRectHeight / 2f - 50f;
				searchAreaLimitWidth = roi.getRectWidth + 100.0;
				searchAreaLimitHeight = roi.getRectHeight + 100f;
				drawSearchArea = true;
				searchRegion = Rectangle.Intersect(new Rectangle((int)searchAreaLimitX, (int)searchAreaLimitY, (int)searchAreaLimitWidth, (int)searchAreaLimitHeight), new Rectangle(0, 0, image.Width, image.Height));
			}
			searchedScore = 0.0;
			searchedPatternLocation = default;
			searchedPatternAngle = 0.0;
			double num = RunTemplateMatch(image.Mat, mat, searchRegion, out var matchLoc, out var angle);
			if (num >= (double)acceptenceLevel)
			{
				searchedScore = num;
				searchedPatternLocation = new PointF(matchLoc.X, matchLoc.Y);
				searchedPatternAngle = angle;
				numberOfPatternFind = 1;
				result = num;
				if (searchMode)
				{
					DahsBoardForm.refreshDashBoardImage = true;
				}
				return num;
			}
			ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.part_not_found);
			// PLC bağlı değilse yazma (yoksa S7.Net hata verir ve ölçüm yarıda kalır, bkz. bulgu 4-2)
			if (profinetObject != null && Communication.plc != null && Communication.plc.IsConnected)
			{
				try
				{
					Form1.isPLCDataSending = true;
					Communication.isProfinetReadyToSend();
					Communication.plc.Write(profinetObject.address, true);
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo("[PatternMatch:" + name + "] PLC yazılamadı: " + ex.Message, clearBeforeText: false, isFault: true);
				}
				finally
				{
					Form1.isPLCDataSending = false;
				}
			}
			numberOfPatternFind = 0;
			result = 0.0;
			return 0.0;
		}

		public static void SaveTemplateFile(string srcPath, string dstPath)
		{
			try
			{
				string directoryName = Path.GetDirectoryName(dstPath);
				if (!string.IsNullOrEmpty(directoryName) && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				if (!string.IsNullOrEmpty(srcPath) && File.Exists(srcPath))
				{
					File.Copy(srcPath, dstPath, overwrite: true);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("PatternMatcher kayıt hatası: " + ex.Message, "HATA", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private double RunTemplateMatch(Mat image, Mat template, Rectangle? searchRegion, out Point matchLoc, out double angle)
		{
			matchLoc = Point.Empty;
			angle = 0.0;
			Mat image2 = image;
			Point offset = Point.Empty;
			if (searchRegion.HasValue && !searchRegion.Value.IsEmpty)
			{
				image2 = new Mat(image, searchRegion.Value);
				offset = searchRegion.Value.Location;
			}
			if (searchMode)
			{
				return RotationInvariantMatch(image2, template, offset, out matchLoc, out angle);
			}
			return StandardTemplateMatch(image2, template, offset, out matchLoc);
		}

		private double StandardTemplateMatch(Mat image, Mat template, Point offset, out Point matchLoc)
		{
			matchLoc = Point.Empty;
			if (image.Width < template.Width || image.Height < template.Height)
			{
				return 0.0;
			}
			double minVal = 0.0;
			double maxVal = 0.0;
			Point minLoc = Point.Empty;
			Point maxLoc = Point.Empty;
			using (Mat arr = new Mat())
			{
				CvInvoke.MatchTemplate(image, template, arr, TemplateMatchingType.CcoeffNormed);
				CvInvoke.MinMaxLoc(arr, ref minVal, ref maxVal, ref minLoc, ref maxLoc);
			}
			matchLoc = new Point(maxLoc.X + offset.X + template.Width / 2, maxLoc.Y + offset.Y + template.Height / 2);
			return Math.Max(0.0, maxVal) * 100.0;
		}

		private double RotationInvariantMatch(Mat image, Mat template, Point offset, out Point matchLoc, out double bestAngle)
		{
			matchLoc = Point.Empty;
			bestAngle = 0.0;
			double num;
			switch (selectedAccuracy)
			{
			case patternAccuracy.HIGH:
				num = 1.0;
				break;
			case patternAccuracy.MEDIUM:
				num = 2.0;
				break;
			default:
				num = 5.0;
				break;
			}
			double num2 = 0.0;
			Point point = Point.Empty;
			PointF center = new PointF((float)template.Width / 2f, (float)template.Height / 2f);
			for (double num3 = 0.0; num3 < 360.0; num3 += num)
			{
				using (Mat mapMatrix = new Mat())
				{
					using (Mat mat = new Mat())
					{
						CvInvoke.GetRotationMatrix2D(center, num3, 1.0, mapMatrix);
						CvInvoke.WarpAffine(template, mat, mapMatrix, template.Size, Inter.Linear, Warp.Default, BorderType.Replicate);
						if (image.Width >= mat.Width && image.Height >= mat.Height)
						{
							double minVal = 0.0;
							double maxVal = 0.0;
							Point minLoc = Point.Empty;
							Point maxLoc = Point.Empty;
							using (Mat arr = new Mat())
							{
								CvInvoke.MatchTemplate(image, mat, arr, TemplateMatchingType.CcoeffNormed);
								CvInvoke.MinMaxLoc(arr, ref minVal, ref maxVal, ref minLoc, ref maxLoc);
							}
							if (maxVal > num2)
							{
								num2 = maxVal;
								point = maxLoc;
								bestAngle = num3;
							}
						}
					}
				}
			}
			matchLoc = new Point(point.X + offset.X + template.Width / 2, point.Y + offset.Y + template.Height / 2);
			return Math.Max(0.0, num2) * 100.0;
		}
	}
}
