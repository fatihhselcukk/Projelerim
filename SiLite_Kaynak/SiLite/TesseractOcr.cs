using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.Structure;

namespace SiLite
{
	/// <summary>
	/// OCR adımı. Sınıf adı kayıt uyumluluğu için korunur (BinaryFormatter); okuma artık Tesseract değil,
	/// açık kaynak PaddleOCR (PP-OCRv4, ONNX) ile yapılır: <see cref="PaddleOcr"/>.
	/// </summary>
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

		/// <summary>Beklenen metin: boş = herhangi bir metin; "?" tek karakter, "*" herhangi dizi; "regex:" ile düzenli ifade.</summary>
		[OptionalField]
		public string expectedText;

		/// <summary>Son okumanın ortalama karakter güveni (0-1).</summary>
		[OptionalField]
		public float lastConfidence;

		/// <summary>Ağ kamerası (PiCam / Hikrobot) IP'si; doluysa görüntü whichCamera yerine bundan alınır.</summary>
		[OptionalField]
		public string piCamIp;

		[NonSerialized]
		public bool lastMatch;

		[NonSerialized]
		public List<PaddleOcr.Line> lastLines;

		[NonSerialized]
		public Rectangle lastRoiRect;

		public string getText => text;

		public TesseractOcr()
		{
		}

		public TesseractOcr(Image<Gray, byte> img, ROI roi)
		{
			image = img;
			this.roi = roi;
		}

		/// <summary>ROI'deki yazıyı okur (text, lastConfidence, lastLines); okunan metni (boşluksuz) döndürür.</summary>
		public string ReadText(Image<Gray, byte> source)
		{
			if (roi == null)
			{
				throw new InvalidOperationException("ROI seçilmemiş.");
			}
			Rectangle rect = Rectangle.Intersect(roi.getRect, new Rectangle(0, 0, source.Width, source.Height));
			if (rect.Width < 8 || rect.Height < 8)
			{
				throw new InvalidOperationException("ROI görüntünün dışında ya da çok küçük.");
			}
			List<PaddleOcr.Line> lines;
			using (Image<Gray, byte> crop = source.Copy(rect))
			{
				lines = PaddleOcr.Read(crop);
			}
			lastRoiRect = rect;
			lastLines = lines;
			text = string.Concat(lines.Select((PaddleOcr.Line l) => Regex.Replace(l.Text, "\\s+", "")));
			lastConfidence = (lines.Count > 0) ? lines.Average((PaddleOcr.Line l) => l.Confidence) : 0f;
			return text;
		}

		/// <summary>Tanımla: ROI'deki yazıyı okur. 1 = okundu, 0 = okunamadı.</summary>
		public double DefineOCR(Image<Gray, byte> source)
		{
			try
			{
				return string.IsNullOrEmpty(ReadText(source)) ? 0.0 : 1.0;
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("[OCR:" + name + "] " + ex2.Message, clearBeforeText: false, isFault: true);
				});
				return 0.0;
			}
		}

		/// <summary>
		/// Ölçüm: okur, beklenen metinle (ve bağlıysa Data Matrix koduyla) karşılaştırır.
		/// result = uyuyorsa okuma güveni yüzdesi (0-100), uymuyorsa ya da okunamadıysa 0.
		/// </summary>
		public double FindOCRText(Image<Gray, byte> source, out string data)
		{
			data = ReadText(source);
			bool match = PaddleOcr.Matches(data, expectedText);
			if (match && dataMatrix != null && !string.IsNullOrEmpty(dataMatrix.CodeStr))
			{
				string code = Regex.Replace(dataMatrix.CodeStr, "\\s+", "");
				match = data.Length > 0 && (code.Contains(data) || data.Contains(code));
			}
			lastMatch = match;
			result = match ? Math.Round((double)lastConfidence * 100.0, 1) : 0.0;
			return result;
		}
	}
}
