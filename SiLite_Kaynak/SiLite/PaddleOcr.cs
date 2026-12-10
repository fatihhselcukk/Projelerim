using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Emgu.CV;
using Emgu.CV.Structure;
using Cv = OpenCvSharp;

namespace SiLite
{
	/// <summary>
	/// PaddleOCR PP-OCRv4 (Apache-2.0) ile yazı okuma, tamamen C# + ONNX Runtime:
	/// DB metin algılama (Models\ai\ocr_det.onnx) satır kutularını bulur, CTC okuyucu (ocr_rec.onnx) her satırı okur.
	/// Karakter sözlüğü ocr_rec.onnx metadata'sında ("character"): tüm ASCII harf/rakam/işaretler + Çince.
	/// Ön işleme RapidOCR ayarlarıyla aynıdır (det: x/127.5-1, en kısa kenar 736; rec: yükseklik 48, genişlik en az 320).
	/// </summary>
	public static class PaddleOcr
	{
		public const string DetFile = "ocr_det.onnx";

		public const string RecFile = "ocr_rec.onnx";

		private const string DetOutput = "sigmoid_0.tmp_0";

		private const string RecOutput = "softmax_11.tmp_0";

		private const int RecHeight = 48;

		private const int RecMinWidth = 320;

		private const int RecMaxWidth = 2400;

		private const int DetLimitMin = 736;

		private const int DetLimitMax = 2000;

		private const float DetThresh = 0.3f;

		private const float BoxThresh = 0.5f;

		private const float UnclipRatio = 1.6f;

		private const int MaxCandidates = 1000;

		private static readonly object charsetLock = new object();

		private static string[] charset;

		public class Line
		{
			public string Text;

			public float Confidence;

			/// <summary>Kırpıntı koordinatlarında dört köşe (sol-üst, sağ-üst, sağ-alt, sol-alt).</summary>
			public System.Drawing.PointF[] Box;
		}

		/// <summary>Kırpıntıdaki tüm satırları yukarıdan aşağıya, soldan sağa okur. Satır bulunamazsa kırpıntıyı tek satır sayar.</summary>
		public static List<Line> Read(Image<Gray, byte> crop)
		{
			List<Line> lines = new List<Line>();
			using (Cv.Mat gray = ToMat(crop))
			{
				foreach (Cv.Point2f[] box in Detect(gray))
				{
					using (Cv.Mat lineImage = CropBox(gray, box))
					{
						string text = Recognize(lineImage, out float confidence);
						if (!string.IsNullOrWhiteSpace(text))
						{
							lines.Add(new Line
							{
								Text = text.Trim(),
								Confidence = confidence,
								Box = box.Select((Cv.Point2f p) => new System.Drawing.PointF(p.X, p.Y)).ToArray()
							});
						}
					}
				}
				if (lines.Count == 0)
				{
					string text = Recognize(gray, out float confidence);
					if (!string.IsNullOrWhiteSpace(text))
					{
						lines.Add(new Line
						{
							Text = text.Trim(),
							Confidence = confidence,
							Box = new System.Drawing.PointF[4]
							{
								new System.Drawing.PointF(0f, 0f),
								new System.Drawing.PointF(gray.Cols, 0f),
								new System.Drawing.PointF(gray.Cols, gray.Rows),
								new System.Drawing.PointF(0f, gray.Rows)
							}
						});
					}
				}
			}
			return lines;
		}

		/// <summary>
		/// Okunan metin beklenene uyuyor mu? Boşluklar yok sayılır. Beklenen boşsa herhangi bir metin uyar.
		/// "?" tek karakter, "*" herhangi bir dizi; "regex:" ile başlarsa düzenli ifade.
		/// </summary>
		public static bool Matches(string read, string expected)
		{
			string r = Regex.Replace(read ?? "", "\\s+", "");
			if (string.IsNullOrWhiteSpace(expected))
			{
				return r.Length > 0;
			}
			string e = expected.Trim();
			if (e.StartsWith("regex:", StringComparison.OrdinalIgnoreCase))
			{
				return Regex.IsMatch(r, e.Substring(6));
			}
			string pattern = "^" + Regex.Escape(Regex.Replace(e, "\\s+", "")).Replace("\\?", ".").Replace("\\*", ".*") + "$";
			return Regex.IsMatch(r, pattern);
		}

		private static Cv.Mat ToMat(Image<Gray, byte> image)
		{
			byte[] bytes = image.Bytes;
			int width = image.Width;
			int height = image.Height;
			int stride = (height > 0) ? (bytes.Length / height) : width;
			Cv.Mat mat = new Cv.Mat(height, width, Cv.MatType.CV_8UC1);
			IntPtr data = mat.Data;
			for (int y = 0; y < height; y++)
			{
				Marshal.Copy(bytes, y * stride, IntPtr.Add(data, y * width), width);
			}
			return mat;
		}

		private static List<Cv.Point2f[]> Detect(Cv.Mat gray)
		{
			int pad = Math.Max(8, Math.Min(gray.Cols, gray.Rows) / 10);
			List<Cv.Point2f[]> boxes = new List<Cv.Point2f[]>();
			using (Cv.Mat padded = new Cv.Mat())
			{
				Cv.Cv2.CopyMakeBorder(gray, padded, pad, pad, pad, pad, Cv.BorderTypes.Replicate);
				int h = padded.Rows;
				int w = padded.Cols;
				double ratio = 1.0;
				if (Math.Min(h, w) < DetLimitMin)
				{
					ratio = (double)DetLimitMin / (double)Math.Min(h, w);
				}
				if ((double)Math.Max(h, w) * ratio > (double)DetLimitMax)
				{
					ratio = (double)DetLimitMax / (double)Math.Max(h, w);
				}
				int rh = Math.Max(32, (int)Math.Round((double)h * ratio / 32.0) * 32);
				int rw = Math.Max(32, (int)Math.Round((double)w * ratio / 32.0) * 32);
				float[] input = new float[3 * rh * rw];
				using (Cv.Mat resized = new Cv.Mat())
				{
					Cv.Cv2.Resize(padded, resized, new Cv.Size(rw, rh));
					byte[] pixels = new byte[rh * rw];
					Marshal.Copy(resized.Data, pixels, 0, pixels.Length);
					int plane = rh * rw;
					for (int i = 0; i < plane; i++)
					{
						float v = (float)pixels[i] / 127.5f - 1f;
						input[i] = v;
						input[plane + i] = v;
						input[2 * plane + i] = v;
					}
				}
				float[] prob = AiEngine.Run(DetFile, DetOutput, out int[] _, new AiInput("x", input, 1, 3, rh, rw));
				float sx = (float)w / (float)rw;
				float sy = (float)h / (float)rh;
				using (Cv.Mat probMat = new Cv.Mat(rh, rw, Cv.MatType.CV_32FC1))
				using (Cv.Mat binary = new Cv.Mat())
				using (Cv.Mat binary8 = new Cv.Mat())
				using (Cv.Mat kernel = Cv.Cv2.GetStructuringElement(Cv.MorphShapes.Rect, new Cv.Size(2, 2)))
				{
					Marshal.Copy(prob, 0, probMat.Data, rh * rw);
					Cv.Cv2.Threshold(probMat, binary, DetThresh, 255.0, Cv.ThresholdTypes.Binary);
					binary.ConvertTo(binary8, Cv.MatType.CV_8UC1);
					Cv.Cv2.Dilate(binary8, binary8, kernel);
					Cv.Cv2.FindContours(binary8, out Cv.Point[][] contours, out Cv.HierarchyIndex[] _, Cv.RetrievalModes.List, Cv.ContourApproximationModes.ApproxSimple);
					foreach (Cv.Point[] contour in contours.Take(MaxCandidates))
					{
						Cv.RotatedRect rect = Cv.Cv2.MinAreaRect(contour);
						if (Math.Min(rect.Size.Width, rect.Size.Height) < 3f)
						{
							continue;
						}
						if (BoxScore(probMat, rect.Points()) < BoxThresh)
						{
							continue;
						}
						float area = rect.Size.Width * rect.Size.Height;
						float perimeter = 2f * (rect.Size.Width + rect.Size.Height);
						float d = area * UnclipRatio / perimeter;
						Cv.RotatedRect expanded = new Cv.RotatedRect(rect.Center, new Cv.Size2f(rect.Size.Width + 2f * d, rect.Size.Height + 2f * d), rect.Angle);
						if (Math.Min(expanded.Size.Width, expanded.Size.Height) < 5f)
						{
							continue;
						}
						Cv.Point2f[] pts = expanded.Points().Select((Cv.Point2f p) => new Cv.Point2f(Clamp(p.X * sx - (float)pad, 0f, gray.Cols - 1), Clamp(p.Y * sy - (float)pad, 0f, gray.Rows - 1))).ToArray();
						boxes.Add(OrderPoints(pts));
					}
				}
			}
			boxes.Sort((Cv.Point2f[] a, Cv.Point2f[] b) => (a[0].Y != b[0].Y) ? a[0].Y.CompareTo(b[0].Y) : a[0].X.CompareTo(b[0].X));
			for (int i = 0; i < boxes.Count - 1; i++)
			{
				for (int j = i; j >= 0 && Math.Abs(boxes[j + 1][0].Y - boxes[j][0].Y) < 10f && boxes[j + 1][0].X < boxes[j][0].X; j--)
				{
					Cv.Point2f[] tmp = boxes[j];
					boxes[j] = boxes[j + 1];
					boxes[j + 1] = tmp;
				}
			}
			return boxes;
		}

		/// <summary>Kutu içindeki ortalama metin olasılığı (Paddle "fast" kutu skoru).</summary>
		private static float BoxScore(Cv.Mat prob, Cv.Point2f[] pts)
		{
			int xmin = (int)Clamp((float)Math.Floor(pts.Min((Cv.Point2f p) => p.X)), 0f, prob.Cols - 1);
			int xmax = (int)Clamp((float)Math.Ceiling(pts.Max((Cv.Point2f p) => p.X)), 0f, prob.Cols - 1);
			int ymin = (int)Clamp((float)Math.Floor(pts.Min((Cv.Point2f p) => p.Y)), 0f, prob.Rows - 1);
			int ymax = (int)Clamp((float)Math.Ceiling(pts.Max((Cv.Point2f p) => p.Y)), 0f, prob.Rows - 1);
			using (Cv.Mat mask = new Cv.Mat(ymax - ymin + 1, xmax - xmin + 1, Cv.MatType.CV_8UC1, Cv.Scalar.All(0.0)))
			using (Cv.Mat roi = new Cv.Mat(prob, new Cv.Rect(xmin, ymin, xmax - xmin + 1, ymax - ymin + 1)))
			{
				Cv.Point[] poly = pts.Select((Cv.Point2f p) => new Cv.Point((int)Math.Round(p.X - (float)xmin), (int)Math.Round(p.Y - (float)ymin))).ToArray();
				Cv.Cv2.FillPoly(mask, new Cv.Point[1][] { poly }, Cv.Scalar.All(1.0));
				return (float)Cv.Cv2.Mean(roi, mask).Val0;
			}
		}

		/// <summary>Sol-üst, sağ-üst, sağ-alt, sol-alt sırası.</summary>
		private static Cv.Point2f[] OrderPoints(Cv.Point2f[] pts)
		{
			Cv.Point2f tl = pts.OrderBy((Cv.Point2f p) => p.X + p.Y).First();
			Cv.Point2f br = pts.OrderBy((Cv.Point2f p) => p.X + p.Y).Last();
			Cv.Point2f tr = pts.OrderBy((Cv.Point2f p) => p.Y - p.X).First();
			Cv.Point2f bl = pts.OrderBy((Cv.Point2f p) => p.Y - p.X).Last();
			return new Cv.Point2f[4] { tl, tr, br, bl };
		}

		private static Cv.Mat CropBox(Cv.Mat gray, Cv.Point2f[] box)
		{
			float w = Math.Max(Distance(box[0], box[1]), Distance(box[3], box[2]));
			float h = Math.Max(Distance(box[0], box[3]), Distance(box[1], box[2]));
			int iw = Math.Max(1, (int)Math.Round(w));
			int ih = Math.Max(1, (int)Math.Round(h));
			Cv.Point2f[] dst = new Cv.Point2f[4]
			{
				new Cv.Point2f(0f, 0f),
				new Cv.Point2f(iw, 0f),
				new Cv.Point2f(iw, ih),
				new Cv.Point2f(0f, ih)
			};
			Cv.Mat result = new Cv.Mat();
			using (Cv.Mat m = Cv.Cv2.GetPerspectiveTransform(box, dst))
			{
				Cv.Cv2.WarpPerspective(gray, result, m, new Cv.Size(iw, ih), Cv.InterpolationFlags.Cubic, Cv.BorderTypes.Replicate);
			}
			if ((float)ih / (float)iw >= 1.5f)
			{
				// Dikey kutu: 90 derece çevir (yerinde rotate kare olmayan görüntüde güvenli değil)
				Cv.Mat rotated = new Cv.Mat();
				Cv.Cv2.Rotate(result, rotated, Cv.RotateFlags.Rotate90Counterclockwise);
				result.Dispose();
				return rotated;
			}
			return result;
		}

		private static string Recognize(Cv.Mat line, out float confidence)
		{
			confidence = 0f;
			if (line.Rows < 2 || line.Cols < 2)
			{
				return "";
			}
			int resizedWidth = Math.Min(RecMaxWidth, Math.Max(1, (int)Math.Ceiling((double)RecHeight * (double)line.Cols / (double)line.Rows)));
			int width = Math.Max(RecMinWidth, resizedWidth);
			float[] input = new float[3 * RecHeight * width];
			using (Cv.Mat resized = new Cv.Mat())
			{
				Cv.Cv2.Resize(line, resized, new Cv.Size(resizedWidth, RecHeight));
				byte[] pixels = new byte[RecHeight * resizedWidth];
				Marshal.Copy(resized.Data, pixels, 0, pixels.Length);
				int plane = RecHeight * width;
				for (int y = 0; y < RecHeight; y++)
				{
					for (int x = 0; x < resizedWidth; x++)
					{
						float v = (float)pixels[y * resizedWidth + x] / 127.5f - 1f;
						int i = y * width + x;
						input[i] = v;
						input[plane + i] = v;
						input[2 * plane + i] = v;
					}
				}
			}
			float[] output = AiEngine.Run(RecFile, RecOutput, out int[] dims, new AiInput("x", input, 1, 3, RecHeight, width));
			string[] chars = GetCharset(dims[2]);
			int steps = dims[1];
			int classes = dims[2];
			StringBuilder sb = new StringBuilder();
			float sum = 0f;
			int count = 0;
			int previous = 0;
			for (int t = 0; t < steps; t++)
			{
				int offset = t * classes;
				int best = 0;
				float bestValue = output[offset];
				for (int c = 1; c < classes; c++)
				{
					if (output[offset + c] > bestValue)
					{
						bestValue = output[offset + c];
						best = c;
					}
				}
				if (best != 0 && best != previous && best < chars.Length)
				{
					sb.Append(chars[best]);
					sum += bestValue;
					count++;
				}
				previous = best;
			}
			confidence = (count > 0) ? (sum / (float)count) : 0f;
			return sb.ToString();
		}

		/// <summary>CTC sınıf listesi: 0 = boş (blank), 1..N = sözlük, son = boşluk.</summary>
		private static string[] GetCharset(int classes)
		{
			lock (charsetLock)
			{
				if (charset != null && charset.Length == classes)
				{
					return charset;
				}
				string meta = AiEngine.GetMetadata(RecFile, "character") ?? "";
				string[] dict = meta.Split('\n').Select((string s) => s.TrimEnd('\r')).ToArray();
				string[] result = new string[classes];
				result[0] = "";
				for (int i = 1; i < classes; i++)
				{
					result[i] = (i - 1 < dict.Length) ? dict[i - 1] : " ";
				}
				charset = result;
				return charset;
			}
		}

		private static float Distance(Cv.Point2f a, Cv.Point2f b)
		{
			float dx = a.X - b.X;
			float dy = a.Y - b.Y;
			return (float)Math.Sqrt(dx * dx + dy * dy);
		}

		private static float Clamp(float v, float min, float max)
		{
			return (v < min) ? min : ((v > max) ? max : v);
		}
	}
}
