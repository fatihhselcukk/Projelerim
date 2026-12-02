using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Runtime.InteropServices;
using System.Security;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;
using OpenCvSharp;
using ZXing;
using ZXing.Common;

namespace SiLite
{
	[Serializable]
	public class DataMatrix : IDisposable
	{
		private sealed class CodeResult
		{
			public string Text;

			public BarcodeFormat Format;
		}

		[Serializable]
		public class GradeResults
		{
			public int CodeType;

			public int Encoding;

			public double OverallGrade;

			public int DecodeGrade;

			public int UnusedErrorCorrectionGrade;

			public int AxialNonUniformityGrade;

			public int GridNonUniformityGrade;

			public int FixedPatternDamageGrade;

			public int FormatInformationGrade;

			public int VersionInformationGrade;

			public int SymbolContrastGrade;

			public int ModulationGrade;

			public int CellModulationGrade;

			public int CellContrastGrade;

			public int MinimumReflectanceGrade;

			public double UnusedErrorCorrection;

			public double PrintGrowth;

			public double AxialNonUniformity;

			public double GridNonUniformity;

			public double SymbolContrast;

			public double CellContrast;

			public double MinimumReflectance;
		}

		public int acceptenceLevel = 80;

		public ROI roi;

		public string tempDataMatrixPath = "";

		public PointF[] edgePoints;

		public PointF centerPoint;

		public double result;

		public string CodeStr;

		public string name;

		private double center_x;

		private double center_y;

		public PointF[] points;

		public bool isMatrixNeedUpdate;

		public bool useHdrImage;

		public CamInfo whichCamera;

		public GradeResults gradeResults;

		public bool export_image_with_code;

		public string illuminationType;

		public string lightColour;

		public bool getNewImage;

		public PiCamera piCam;

		public bool hdrEnable;

		public string searchedStr;

		private const double READ_OK_SCORE = 100.0;

		private static WeChatQRCode _weChat;

		private static bool _weChatInitFailed;

		private static readonly object _weChatLock = new object();

		private static readonly BarcodeReaderGeneric _hybridReader = new BarcodeReaderGeneric
		{
			AutoRotate = true,
			TryInverted = true,
			Options = MakeDecodingOptions()
		};

		private static readonly BarcodeReaderGeneric _globalReader = new BarcodeReaderGeneric(null, (LuminanceSource source) => new GlobalHistogramBinarizer(source), null)
		{
			AutoRotate = true,
			TryInverted = true,
			Options = MakeDecodingOptions()
		};

		private static readonly object _diagLock = new object();

		public DataMatrix()
		{
		}

		public DataMatrix(ROI roi)
		{
			this.roi = roi;
		}

		public void Dispose()
		{
			if (roi != null)
			{
				roi.Dispose();
			}
			GC.SuppressFinalize(this);
		}

		public double DefineDataMatrix(Image<Gray, byte> image)
		{
			if (image == null || roi == null)
			{
				result = 0.0;
				return 0.0;
			}
			try
			{
				Rectangle safeRoiRectangle = GetSafeRoiRectangle(image);
				if (safeRoiRectangle.Width <= 1 || safeRoiRectangle.Height <= 1)
				{
					result = 0.0;
					return 0.0;
				}
				UpdateGeometryFromRoi(safeRoiRectangle);
				CodeResult codeResult = DecodeCode(image, safeRoiRectangle);
				if (codeResult == null)
				{
					MessageBox.Show("Data Matrix / QR kod okunamadı. Lütfen ROI'yi ve aydınlatmayı kontrol edin.");
					result = 0.0;
					return 0.0;
				}
				CodeStr = codeResult.Text;
				if (!Directory.Exists("Database/Temp"))
				{
					Directory.CreateDirectory("Database/Temp");
				}
				tempDataMatrixPath = Path.Combine("Database/Temp", "tempDataMatrix" + name + ".MCO");
				File.WriteAllText(tempDataMatrixPath, CodeStr ?? string.Empty);
				FillGradeResults(codeResult);
				ShowGradeInfo();
				result = 100.0;
				return 100.0;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo("DataMatrix Define Hatası: " + ex.Message, clearBeforeText: true, isFault: true);
				result = 0.0;
				return 0.0;
			}
		}

		public double ReadDataMatrix(Image<Gray, byte> image, out string code_str)
		{
			code_str = null;
			if (image == null || roi == null)
			{
				result = 0.0;
				return 0.0;
			}
			try
			{
				if (!File.Exists(GetReferenceTemplatePath()) && !File.Exists(GetLegacyReferenceTemplatePath()))
				{
					UpdateErrorInfo.ShowOnRunInfo("DataMatrix referansı bulunamadı. Lütfen modeli yeniden öğretiniz.", clearBeforeText: true, isFault: true);
					result = 0.0;
					return 0.0;
				}
				Rectangle safeRoiRectangle = GetSafeRoiRectangle(image);
				if (safeRoiRectangle.Width <= 1 || safeRoiRectangle.Height <= 1)
				{
					result = 0.0;
					return 0.0;
				}
				UpdateGeometryFromRoi(safeRoiRectangle);
				CodeResult codeResult = DecodeCode(image, safeRoiRectangle);
				if (codeResult == null)
				{
					result = 0.0;
					return 0.0;
				}
				CodeStr = codeResult.Text;
				code_str = CodeStr;
				if (Form1.form1.InvokeRequired)
				{
					Form1.form1.lblRunInfo.Invoke((MethodInvoker)(() =>
					{
						Form1.form1.lblRunInfo.Items.Clear();
					}));
				}
				else
				{
					Form1.form1.lblRunInfo.Items.Clear();
				}
				UpdateErrorInfo.ShowOnRunInfo("DataMatrix Code : " + CodeStr, clearBeforeText: true, isFault: true);
				if (!string.IsNullOrEmpty(searchedStr))
				{
					if (string.IsNullOrEmpty(CodeStr) || !CodeStr.Contains(searchedStr))
					{
						UpdateErrorInfo.ShowOnRunInfo("DataMatrix NOK — Aranan: \"" + searchedStr + "\" | Okunan: \"" + CodeStr + "\"", clearBeforeText: true, isFault: true);
						result = 0.0;
						return 0.0;
					}
					UpdateErrorInfo.ShowOnRunInfo("DataMatrix OK — \"" + searchedStr + "\" kodu içinde bulundu.", clearBeforeText: true, isFault: true);
				}
				if (export_image_with_code)
				{
					using (Bitmap image2 = new Bitmap(image.Bitmap.Width, image.Bitmap.Height, PixelFormat.Format24bppRgb))
					{
						using (Graphics graphics = Graphics.FromImage(image2))
						{
							graphics.DrawImage(image.Bitmap, 0, 0);
							graphics.DrawString(CodeStr, new Font("Arial", 50f), Brushes.LimeGreen, new System.Drawing.Point(5, 5));
							if (!SaveImageToPath(image2, code_str))
							{
								result = 0.0;
								UpdateErrorInfo.ShowOnRunInfo("AYNI QR KOD İLE DAHA ÖNCE PARÇA YAZIMI YAPILMIŞ !!!", clearBeforeText: true, isFault: true);
								return 0.0;
							}
						}
					}
				}
				FillGradeResults(codeResult);
				result = 100.0;
				return 100.0;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo("DataMatrix Read Hatası: " + ex.Message, clearBeforeText: true, isFault: true);
				result = 0.0;
				return 0.0;
			}
		}

		[HandleProcessCorruptedStateExceptions]
		[SecurityCritical]
		private static CodeResult DecodeCode(Image<Gray, byte> image, Rectangle roiRect)
		{
			if (image == null)
			{
				return null;
			}
			try
			{
				DiagLog("DecodeCode start roi=" + roiRect.Width + "x" + roiRect.Height);
				using (Image<Gray, byte> image2 = image.Copy(roiRect))
				{
					byte[] bytes = image2.Bytes;
					int width = image2.Width;
					int height = image2.Height;
					int num = ((height > 0) ? (bytes.Length / height) : width);
					DiagLog("crop ok w=" + width + " h=" + height + " bytes=" + bytes.Length + " stride=" + num);
					using (OpenCvSharp.Mat mat = new OpenCvSharp.Mat(height, width, MatType.CV_8UC1))
					{
						IntPtr data = mat.Data;
						for (int i = 0; i < height; i++)
						{
							Marshal.Copy(bytes, i * num, IntPtr.Add(data, i * width), width);
						}
						DiagLog("ocv mat filled");
						string text = TryWeChat(mat);
						if (string.IsNullOrEmpty(text))
						{
							DiagLog("wechat(raw) empty -> CLAHE denemesi");
							using (OpenCvSharp.Mat mat2 = new OpenCvSharp.Mat())
							{
								using (CLAHE cLAHE = Cv2.CreateCLAHE(3.0, new OpenCvSharp.Size(8, 8)))
								{
									cLAHE.Apply(mat, mat2);
								}
								text = TryWeChat(mat2);
							}
						}
						if (!string.IsNullOrEmpty(text))
						{
							DiagLog("wechat OK");
							return new CodeResult
							{
								Text = text,
								Format = BarcodeFormat.QR_CODE
							};
						}
						DiagLog("wechat fail -> ZXing yedek");
						string gridText = null;
						try
						{
							gridText = DataMatrixGridDecoder.Decode(mat, DiagLog);
						}
						catch (Exception exGrid)
						{
							DiagLog("grid EXCEPTION: " + exGrid.GetType().FullName + ": " + exGrid.Message);
						}
						if (!string.IsNullOrEmpty(gridText))
						{
							return new CodeResult
							{
								Text = gridText,
								Format = BarcodeFormat.DATA_MATRIX
							};
						}
						List<OpenCvSharp.Mat> list = BuildPreprocessedVariants(mat);
						try
						{
							int num2 = 0;
							foreach (OpenCvSharp.Mat item in list)
							{
								LuminanceSource luminanceSource = GrayMatToLuminance(item);
								BarcodeReaderGeneric[] array = new BarcodeReaderGeneric[2] { _hybridReader, _globalReader };
								for (int j = 0; j < array.Length; j++)
								{
									Result result = array[j].Decode(luminanceSource);
									if (result != null)
									{
										DiagLog("ZXing OK variant=" + num2);
										return new CodeResult
										{
											Text = result.Text,
											Format = result.BarcodeFormat
										};
									}
								}
								num2++;
							}
							DiagLog("ZXing tüm varyantlar başarısız; debug görüntü dökülüyor");
							DumpDebugImages(mat, list);
						}
						finally
						{
							foreach (OpenCvSharp.Mat item2 in list)
							{
								item2.Dispose();
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				DiagLog("DecodeCode EXCEPTION: " + ex.GetType().FullName + ": " + ex.Message);
				try
				{
					UpdateErrorInfo.ShowOnRunInfo("DataMatrix okuma hatası (yakalandı): " + ex.Message, clearBeforeText: true, isFault: true);
				}
				catch
				{
				}
			}
			return null;
		}

		private static void DiagLog(string message)
		{
			try
			{
				lock (_diagLock)
				{
					if (!Directory.Exists("Database/Temp"))
					{
						Directory.CreateDirectory("Database/Temp");
					}
					File.AppendAllText(Path.Combine("Database/Temp", "datamatrix_diag.log"), DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff") + "  " + message + Environment.NewLine);
				}
			}
			catch
			{
			}
		}

		[HandleProcessCorruptedStateExceptions]
		[SecurityCritical]
		private static string TryWeChat(OpenCvSharp.Mat src)
		{
			WeChatQRCode weChat = GetWeChat();
			if (weChat == null)
			{
				return null;
			}
			try
			{
				DiagLog("wechat DetectAndDecode begin " + src.Width + "x" + src.Height);
				weChat.DetectAndDecode(src, out var bbox, out var results);
				DiagLog("wechat DetectAndDecode end count=" + (results?.Length ?? 0));
				if (bbox != null)
				{
					OpenCvSharp.Mat[] array = bbox;
					for (int i = 0; i < array.Length; i++)
					{
						array[i]?.Dispose();
					}
				}
				if (results != null)
				{
					string[] array2 = results;
					foreach (string value in array2)
					{
						if (!string.IsNullOrEmpty(value))
						{
							return value;
						}
					}
				}
			}
			catch (Exception ex)
			{
				DiagLog("wechat EXCEPTION: " + ex.GetType().FullName + ": " + ex.Message);
			}
			return null;
		}

		[HandleProcessCorruptedStateExceptions]
		[SecurityCritical]
		private static WeChatQRCode GetWeChat()
		{
			if (_weChat != null)
			{
				return _weChat;
			}
			if (_weChatInitFailed)
			{
				return null;
			}
			lock (_weChatLock)
			{
				if (_weChat != null)
				{
					return _weChat;
				}
				if (_weChatInitFailed)
				{
					return null;
				}
				try
				{
					string text = ModelPath("detect.prototxt");
					string text2 = ModelPath("detect.caffemodel");
					string text3 = ModelPath("sr.prototxt");
					string text4 = ModelPath("sr.caffemodel");
					if (!File.Exists(text) || !File.Exists(text2) || !File.Exists(text3) || !File.Exists(text4))
					{
						_weChatInitFailed = true;
						DiagLog("wechat model DOSYALARI BULUNAMADI: " + ModelPath(""));
						UpdateErrorInfo.ShowOnRunInfo("WeChat QR model dosyaları bulunamadı (Models\\wechat_qrcode). ZXing'e geçiliyor.", clearBeforeText: true, isFault: true);
						return null;
					}
					DiagLog("wechat Create begin");
					_weChat = WeChatQRCode.Create(text, text2, text3, text4);
					DiagLog("wechat Create ok");
					return _weChat;
				}
				catch (Exception ex)
				{
					_weChatInitFailed = true;
					DiagLog("wechat Create EXCEPTION: " + ex.GetType().FullName + ": " + ex.Message);
					UpdateErrorInfo.ShowOnRunInfo("WeChat QR başlatılamadı: " + ex.Message, clearBeforeText: true, isFault: true);
					return null;
				}
			}
		}

		private static string ModelPath(string fileName)
		{
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "wechat_qrcode", fileName);
		}

		private static List<OpenCvSharp.Mat> BuildPreprocessedVariants(OpenCvSharp.Mat src)
		{
			List<OpenCvSharp.Mat> list = new List<OpenCvSharp.Mat>();
			OpenCvSharp.Mat mat = new OpenCvSharp.Mat();
			Cv2.Resize(src, mat, default, 2.5, 2.5, InterpolationFlags.Cubic);
			list.Add(mat);
			OpenCvSharp.Mat mat2 = new OpenCvSharp.Mat();
			using (CLAHE cLAHE = Cv2.CreateCLAHE(3.0, new OpenCvSharp.Size(8, 8)))
			{
				cLAHE.Apply(mat, mat2);
			}
			list.Add(mat2);
			OpenCvSharp.Mat mat3 = new OpenCvSharp.Mat();
			Cv2.Threshold(mat2, mat3, 0.0, 255.0, ThresholdTypes.Otsu);
			list.Add(mat3);
			OpenCvSharp.Mat mat4 = new OpenCvSharp.Mat();
			Cv2.AdaptiveThreshold(mat2, mat4, 255.0, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 31, 5.0);
			list.Add(mat4);
			using (OpenCvSharp.Mat mat5 = new OpenCvSharp.Mat())
			{
				Cv2.GaussianBlur(mat, mat5, new OpenCvSharp.Size(3, 3), 0.0);
				OpenCvSharp.Mat mat6 = new OpenCvSharp.Mat();
				Cv2.AdaptiveThreshold(mat5, mat6, 255.0, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, 31, 5.0);
				list.Add(mat6);
				return list;
			}
		}

		private static LuminanceSource GrayMatToLuminance(OpenCvSharp.Mat mat)
		{
			OpenCvSharp.Mat mat2 = (mat.IsContinuous() ? mat : mat.Clone());
			try
			{
				int width = mat2.Width;
				int height = mat2.Height;
				byte[] array = new byte[width * height];
				Marshal.Copy(mat2.Data, array, 0, array.Length);
				return new RGBLuminanceSource(array, width, height, RGBLuminanceSource.BitmapFormat.Gray8);
			}
			finally
			{
				if (mat2 != mat)
				{
					mat2.Dispose();
				}
			}
		}

		private static void DumpDebugImages(OpenCvSharp.Mat src, List<OpenCvSharp.Mat> variants)
		{
			try
			{
				string text = Path.Combine("Database/Temp/DataMatrixDebug", DateTime.Now.ToString("yyyyMMdd_HHmmss_fff"));
				Directory.CreateDirectory(text);
				Cv2.ImWrite(Path.Combine(text, "00_raw.png"), src);
				for (int i = 0; i < variants.Count; i++)
				{
					Cv2.ImWrite(Path.Combine(text, "V" + i + ".png"), variants[i]);
				}
			}
			catch
			{
			}
		}

		private static DecodingOptions MakeDecodingOptions()
		{
			return new DecodingOptions
			{
				TryHarder = true,
				PossibleFormats = new List<BarcodeFormat>
				{
					BarcodeFormat.QR_CODE,
					BarcodeFormat.DATA_MATRIX
				}
			};
		}

		private void FillGradeResults(CodeResult decoded)
		{
			if (gradeResults == null)
			{
				gradeResults = new GradeResults();
			}
			gradeResults.CodeType = (int)(decoded?.Format ?? ((BarcodeFormat)0));
			gradeResults.OverallGrade = ((decoded == null) ? 0.0 : 100.0);
		}

		private void ShowGradeInfo()
		{
			MessageBox.Show("Okunan Kod : " + (CodeStr ?? string.Empty));
		}

		private Rectangle GetSafeRoiRectangle(Image<Gray, byte> image)
		{
			Rectangle getRect = roi.getRect;
			int num = Math.Max(0, getRect.X);
			int num2 = Math.Max(0, getRect.Y);
			int num3 = Math.Min(image.Width, getRect.Right);
			int num4 = Math.Min(image.Height, getRect.Bottom);
			if (num3 <= num || num4 <= num2)
			{
				return Rectangle.Empty;
			}
			return Rectangle.FromLTRB(num, num2, num3, num4);
		}

		private void UpdateGeometryFromRoi(Rectangle roiRect)
		{
			PointF pointF = new PointF(roiRect.Left, roiRect.Top);
			PointF pointF2 = new PointF(roiRect.Right, roiRect.Top);
			PointF pointF3 = new PointF(roiRect.Right, roiRect.Bottom);
			PointF pointF4 = new PointF(roiRect.Left, roiRect.Bottom);
			edgePoints = new PointF[4] { pointF, pointF2, pointF3, pointF4 };
			points = new PointF[4] { pointF, pointF2, pointF3, pointF4 };
			centerPoint = new PointF((float)roiRect.Left + (float)roiRect.Width / 2f, (float)roiRect.Top + (float)roiRect.Height / 2f);
			center_x = centerPoint.X;
			center_y = centerPoint.Y;
		}

		private string GetReferenceTemplatePath()
		{
			return Path.Combine("Database", DahsBoardForm.reff.referenceName + name + ".MCO");
		}

		private string GetLegacyReferenceTemplatePath()
		{
			return Path.Combine("Database", DahsBoardForm.reff.referenceName + name + ".QR");
		}

		private string CreateDateDir(string str)
		{
			try
			{
				if (string.IsNullOrEmpty(str))
				{
					return null;
				}
				int num = str.IndexOf("AKM", StringComparison.Ordinal);
				string text = "";
				if (num != -1 && str.Length >= num + 9)
				{
					text = str.Substring(num + 3, 6);
					string path = Path.Combine(Config.conf.saveImagePath, text);
					if (!Directory.Exists(path))
					{
						Directory.CreateDirectory(path);
					}
					return path;
				}
				UpdateErrorInfo.ShowOnRunInfo("Geçerli bir AKM ifadesi bulunamadı veya yeterli uzunlukta değil.", clearBeforeText: true, isFault: true);
				return null;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				return null;
			}
		}

		public bool SaveImageToPath(Bitmap image, string str)
		{
			string text = CreateDateDir(str);
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					string text2 = Path.Combine(text, str + ".BMP");
					if (!File.Exists(text2))
					{
						image.Save(text2);
						return true;
					}
					return false;
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
					return false;
				}
			}
			return false;
		}
	}
}
