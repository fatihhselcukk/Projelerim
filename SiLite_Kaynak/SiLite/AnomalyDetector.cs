using System;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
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

		private static readonly HttpClient client = new HttpClient();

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
