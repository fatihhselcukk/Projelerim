using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SiLite
{
	[Serializable]
	public class AnomalyDetector
	{
		public double result;

		public string name;

		public int acceptenceLevel = 70;

		public ROI roi;

		public CamInfo whichCamera;

		public bool useHdrImage;

		public Bitmap anomalyImage;

		public string mask_file_path;

		/// <summary>Öğretilmiş PatchCore modeli (hafıza bankası + eşik); referansla birlikte kaydedilir.</summary>
		[OptionalField]
		public PatchCoreModel model;

		/// <summary>true: adım kendi görüntüsünü alır; false: kameranın son görüntüsü (yoksa yeni alır).</summary>
		[OptionalField]
		public bool getNewImage;

		/// <summary>Ağ kamerası (PiCam / Hikrobot) IP'si; doluysa görüntü whichCamera yerine bundan alınır.</summary>
		[OptionalField]
		public string piCamIp;

		/// <summary>Eski kayıt (yalnız dikdörtgen); yüklenince ignoreShapes'e taşınır.</summary>
		[OptionalField]
		public List<RectangleF> ignoreAreas;

		/// <summary>
		/// ROI içinde bakılmayacak şekiller (dikdörtgen, elips, çokgen, fırça), ROI'ye göre oransal
		/// (ROI taşınınca/boyutlanınca birlikte gider). Bu alanlar skora ve eşiğe katılmaz.
		/// </summary>
		[OptionalField]
		public List<IgnoreShape> ignoreShapes;

		/// <summary>
		/// Hassasiyet %: 100 = öğretmedeki eşik; büyüdükçe eşik düşer, küçük farklar da anomali sayılır
		/// (ör. 150: eşik / 1.5). 0 (eski kayıt) = 100.
		/// </summary>
		[OptionalField]
		public int sensitivity;

		[NonSerialized]
		private List<Image<Gray, byte>> teachSamples;

		/// <summary>Son kontrolde kullanılan eşik (bakılmayacak alan ve hassasiyet uygulanmış).</summary>
		[NonSerialized]
		public double lastThreshold;

		[NonSerialized]
		public Bitmap heatmap;

		[NonSerialized]
		public Rectangle heatmapRect;

		[NonSerialized]
		public double lastRawScore;

		private static readonly HttpClient client = new HttpClient();

		public int TeachSampleCount => (teachSamples != null) ? teachSamples.Count : 0;

		public bool IsTrained => model != null && model.IsTrained;

		public const int MinSensitivity = 50;

		public const int MaxSensitivity = 300;

		/// <summary>Geçerli hassasiyet % (kayıtta yoksa 100).</summary>
		public int SensitivityPercent => (sensitivity <= 0) ? 100 : Math.Max(MinSensitivity, Math.Min(MaxSensitivity, sensitivity));

		public int IgnoreShapeCount => (ignoreShapes != null) ? ignoreShapes.Count : 0;

		/// <summary>Bakılmayacak harita hücreleri; roiSize ROI kırpıntısının boyutu (şekil yoksa null).</summary>
		public bool[] IgnoreCells(Size roiSize)
		{
			return IgnoreMask.Cells(ignoreShapes, roiSize);
		}

		[OnDeserialized]
		private void MigrateIgnoreAreas(StreamingContext context)
		{
			if (ignoreAreas != null && ignoreAreas.Count > 0 && ignoreShapes == null)
			{
				ignoreShapes = ignoreAreas.Select(IgnoreShape.FromRect).ToList();
			}
			ignoreAreas = null;
		}

		/// <summary>Kontrolde kullanılacak eşik: bakılmayacak alanlar dışındaki iyi örnek skoru / (hassasiyet / 100).</summary>
		public double EffectiveThreshold(bool[] ignore)
		{
			return model.ThresholdFor(ignore) * 100.0 / SensitivityPercent;
		}

		/// <summary>ROI'yi görüntü sınırına kırpıp kopyalar.</summary>
		public Image<Gray, byte> CropRoi(Image<Gray, byte> image)
		{
			if (roi == null)
			{
				throw new InvalidOperationException("ROI seçilmemiş.");
			}
			Rectangle rect = Rectangle.Intersect(roi.getRect, new Rectangle(0, 0, image.Width, image.Height));
			if (rect.Width < 16 || rect.Height < 16)
			{
				throw new InvalidOperationException("ROI görüntünün dışında ya da çok küçük.");
			}
			return image.Copy(rect);
		}

		/// <summary>İyi parça görüntüsünün ROI'sini öğretme listesine ekler; listedeki örnek sayısını döndürür.</summary>
		public int AddTeachSample(Image<Gray, byte> image)
		{
			if (teachSamples == null)
			{
				teachSamples = new List<Image<Gray, byte>>();
			}
			if (teachSamples.Count >= PatchCoreModel.MaxSamples)
			{
				throw new InvalidOperationException("En fazla " + PatchCoreModel.MaxSamples + " örnek eklenebilir.");
			}
			teachSamples.Add(CropRoi(image));
			return teachSamples.Count;
		}

		/// <summary>Son eklenen öğretme örneğinin (ROI kırpıntısı) kopyası; yoksa null.</summary>
		public Image<Gray, byte> LastTeachSampleCopy()
		{
			return (teachSamples != null && teachSamples.Count > 0) ? teachSamples[teachSamples.Count - 1].Clone() : null;
		}

		public void ClearTeachSamples()
		{
			if (teachSamples != null)
			{
				foreach (Image<Gray, byte> sample in teachSamples)
				{
					sample.Dispose();
				}
				teachSamples.Clear();
			}
		}

		/// <summary>Eklenen iyi parça örnekleriyle modeli öğretir (uzun sürebilir, arka planda çağırın).</summary>
		public string Train(Action<string> progress)
		{
			if (TeachSampleCount < PatchCoreModel.MinSamples)
			{
				throw new InvalidOperationException("En az " + PatchCoreModel.MinSamples + " iyi parça örneği ekleyin (önerilen 10 ve üzeri).");
			}
			PatchCoreModel trained = new PatchCoreModel();
			string summary = trained.Train(teachSamples, progress);
			model = trained;
			return summary;
		}

		/// <summary>Görüntüyü öğretilmiş iyi parçalarla karşılaştırır; benzerlik yüzdesini (0-100) result'a yazar.</summary>
		public double Check(Image<Gray, byte> image)
		{
			if (!IsTrained)
			{
				throw new InvalidOperationException("Model öğretilmemiş.");
			}
			using (Image<Gray, byte> crop = CropRoi(image))
			{
				bool[] ignore = IgnoreCells(crop.Size);
				lastRawScore = model.Score(crop, ignore, out float[] map);
				lastThreshold = EffectiveThreshold(ignore);
				result = PatchCoreModel.ToPercent(lastRawScore, lastThreshold);
				// Eski bitmap burada Dispose edilmez: ekran çizimi o an onu kullanıyor olabilir (GC toplar).
				heatmapRect = Rectangle.Intersect(roi.getRect, new Rectangle(0, 0, image.Width, image.Height));
				heatmap = model.CreateHeatmap(crop, map, lastThreshold);
			}
			return result;
		}

		public static async Task<string> SendImageForPredictionAsync(string imagePath)
		{
			_ = 1;
			try
			{
				MultipartFormDataContent multipartFormDataContent = new MultipartFormDataContent();
				StreamContent streamContent = new StreamContent(new FileStream(imagePath, FileMode.Open));
				streamContent.Headers.Add("Content-Type", "image/jpeg");
				multipartFormDataContent.Add(streamContent, "image", "image.jpg");
				return await (await client.PostAsync("http://localhost:5000/predict", multipartFormDataContent)).Content.ReadAsStringAsync();
			}
			catch (Exception ex)
			{
				return "Error: " + ex.Message;
			}
		}

		public async Task<AnomalyResult> GetAnomalyResultAsync()
		{
			HttpResponseMessage httpResponseMessage = await client.GetAsync("http://localhost:5000/predict");
			if (httpResponseMessage.IsSuccessStatusCode)
			{
				string value = await httpResponseMessage.Content.ReadAsStringAsync();
				result = JsonConvert.DeserializeObject<AnomalyResult>(value).PredScore;
				return JsonConvert.DeserializeObject<AnomalyResult>(value);
			}
			throw new HttpRequestException($"Error: {httpResponseMessage.StatusCode}");
		}

		public Mat MaskAndCropImage(Mat img)
		{
			JToken jToken = JObject.Parse(File.ReadAllText(mask_file_path))["shapes"][0]["points"];
			Point[] array = new Point[jToken.Count()];
			for (int i = 0; i < jToken.Count(); i++)
			{
				float num = (float)jToken[i][0];
				float num2 = (float)jToken[i][1];
				array[i] = new Point((int)num, (int)num2);
			}
			VectorOfPoint vectorOfPoint = new VectorOfPoint(array);
			VectorOfVectorOfPoint vectorOfVectorOfPoint = new VectorOfVectorOfPoint();
			vectorOfVectorOfPoint.Push(vectorOfPoint);
			Mat mat = new Mat(img.Rows, img.Cols, DepthType.Cv8U, 1);
			mat.SetTo(new MCvScalar(0.0));
			CvInvoke.FillPoly(mat, vectorOfVectorOfPoint, new MCvScalar(255.0));
			Mat mat2 = new Mat();
			CvInvoke.BitwiseAnd(img, img, mat2, mat);
			Rectangle rectangle = CvInvoke.BoundingRectangle(vectorOfPoint);
			return new Mat(mat2, rectangle);
		}

		public double RunPythonPrediction(string imagePath)
		{
			double num = 0.0;
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "AI\\venv\\Scripts\\python.exe",
				Arguments = "predict_patchcore.py",
				WorkingDirectory = "AI",
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				UseShellExecute = false,
				CreateNoWindow = true
			};
			Process process = new Process
			{
				StartInfo = startInfo
			};
			StringBuilder outputBuilder = new StringBuilder();
			StringBuilder errorBuilder = new StringBuilder();
			process.OutputDataReceived += (object sender, DataReceivedEventArgs args) =>
			{
				if (args.Data != null)
				{
					outputBuilder.AppendLine(args.Data);
				}
			};
			process.ErrorDataReceived += (object sender, DataReceivedEventArgs args) =>
			{
				if (args.Data != null)
				{
					errorBuilder.AppendLine(args.Data);
				}
			};
			process.Start();
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
			process.WaitForExit();
			process.WaitForExit();
			string text = outputBuilder.ToString();
			string contents = errorBuilder.ToString();
			File.WriteAllText("python_output.txt", text);
			File.WriteAllText("python_error.txt", contents);
			Match match = Regex.Match(text, "Score:\\s*([\\d.]+)\\s*—\\s*Label:\\s*(\\w+)");
			if (match.Success)
			{
				string value = match.Groups[1].Value;
				string value2 = match.Groups[2].Value;
				num = double.Parse(value, CultureInfo.InvariantCulture);
				value2.Equals("Anomaly", StringComparison.OrdinalIgnoreCase);
			}
			result = num;
			return num;
		}
	}
}
