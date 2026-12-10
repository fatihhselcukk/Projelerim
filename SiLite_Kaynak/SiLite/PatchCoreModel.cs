using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;

namespace SiLite
{
	/// <summary>
	/// PatchCore anomali tespiti: yalnız İYİ parça görüntülerinden öğrenir, hatalı örnek gerekmez.
	/// ResNet18 yama özellikleri (Models\ai\patchcore_backbone.onnx) bir hafıza bankasına konur; ölçümde her yamanın
	/// bankaya en yakın uzaklığı anomali haritasıdır, haritanın en büyük değeri ham skordur.
	/// Eşik: her iyi örnek dışarıda bırakılarak (leave-one-out) ölçülen en yüksek ham skor.
	/// Benzerlik % = 100 * eşik / skor (skor eşiğin altındaysa 100).
	/// </summary>
	[Serializable]
	public class PatchCoreModel
	{
		public const string BackboneFile = "patchcore_backbone.onnx";

		public const string KnnFile = "knn_min_dist.onnx";

		public const int InputSize = 256;

		public const int Dim = 384;

		public const int MapSize = InputSize / 8;

		public const int MinSamples = 2;

		public const int MaxSamples = 50;

		private const int PatchesPerImage = MapSize * MapSize;

		private const int MinBank = 1000;

		private const int MaxBank = 3000;

		private const int ProjectionDim = 64;

		public float[] bank;

		public int bankCount;

		public double threshold;

		public int sampleCount;

		public DateTime trainedAt;

		/// <summary>
		/// Öğretmedeki her iyi örneğin dışarıda bırakılarak ölçülen anomali haritası (sampleCount x MapSize²).
		/// Bakılmayacak alan değişince eşik bunlardan yeniden hesaplanır; yeniden öğretmek gerekmez.
		/// Bu alandan önce öğretilmiş modellerde null.
		/// </summary>
		[OptionalField]
		public float[] looMaps;

		[OptionalField]
		public int looCount;

		public bool IsTrained => bank != null && bankCount > 0 && threshold > 0.0;

		/// <summary>Bakılmayacak alan için eşik yeniden hesaplanabilir mi (eski modellerde hayır).</summary>
		public bool CanRethreshold => looMaps != null && looCount > 0 && looMaps.Length >= looCount * PatchesPerImage;

		/// <summary>Harita hücre sayısı (MapSize x MapSize).</summary>
		public static int CellCount => PatchesPerImage;

		public override string ToString()
		{
			return IsTrained ? $"{sampleCount} örnek, {bankCount} yama, eşik {threshold:F3}" : "öğretilmedi";
		}

		/// <summary>İyi parça kırpıntılarından hafıza bankasını ve eşiği kurar.</summary>
		public string Train(IList<Image<Gray, byte>> crops, Action<string> progress)
		{
			int n = crops.Count;
			if (n < MinSamples)
			{
				throw new InvalidOperationException("En az " + MinSamples + " iyi parça örneği gerekir (önerilen 10 ve üzeri).");
			}
			int total = n * PatchesPerImage;
			int imageFloats = PatchesPerImage * Dim;
			float[] all = new float[total * Dim];
			for (int i = 0; i < n; i++)
			{
				progress?.Invoke($"Özellik çıkarılıyor {i + 1}/{n}");
				float[] e = Embed(crops[i]);
				Buffer.BlockCopy(e, 0, all, i * imageFloats * 4, imageFloats * 4);
			}
			int target = Math.Min(total, Math.Max(MinBank, Math.Min(MaxBank, total / 10)));
			progress?.Invoke($"Hafıza bankası seçiliyor ({target} yama)");
			int[] selected = GreedyCoreset(all, total, target);
			double maxScore = 0.0;
			float[] maps = new float[n * PatchesPerImage];
			for (int i = 0; i < n; i++)
			{
				progress?.Invoke($"Eşik ölçülüyor {i + 1}/{n}");
				int image = i;
				int[] others = selected.Where((int r) => r / PatchesPerImage != image).ToArray();
				if (others.Length == 0)
				{
					continue;
				}
				float[] query = new float[imageFloats];
				Buffer.BlockCopy(all, i * imageFloats * 4, query, 0, imageFloats * 4);
				float[] map = Smooth(MinDistances(query, PatchesPerImage, Gather(all, others), others.Length));
				Buffer.BlockCopy(map, 0, maps, i * PatchesPerImage * 4, PatchesPerImage * 4);
				maxScore = Math.Max(maxScore, map.Max());
			}
			if (maxScore <= 0.0)
			{
				throw new InvalidOperationException("Örnekler birbirinin aynısı; farklı iyi parçalardan görüntü ekleyin.");
			}
			bank = Gather(all, selected);
			bankCount = selected.Length;
			threshold = maxScore;
			looMaps = maps;
			looCount = n;
			sampleCount = n;
			trainedAt = DateTime.Now;
			return ToString();
		}

		/// <summary>
		/// Bakılmayacak hücreler dışındaki en yüksek iyi örnek skoru (eşik). ignore null ya da model eskiyse öğretmedeki eşik.
		/// Değişken bölgeler (yazı, parlama) dışarıda kalınca eşik düşer, model daha küçük farkları yakalar.
		/// </summary>
		public double ThresholdFor(bool[] ignore)
		{
			if (ignore == null || !CanRethreshold)
			{
				return threshold;
			}
			double max = 0.0;
			for (int s = 0; s < looCount; s++)
			{
				int b = s * PatchesPerImage;
				for (int c = 0; c < PatchesPerImage; c++)
				{
					if (!ignore[c] && looMaps[b + c] > max)
					{
						max = looMaps[b + c];
					}
				}
			}
			return (max > 0.0) ? max : threshold;
		}

		/// <summary>
		/// Ham anomali skoru (büyük = iyi parçalardan farklı) ve MapSize x MapSize anomali haritası.
		/// ignore: bakılmayacak hücreler (true) skora katılmaz ve haritada sıfırlanır.
		/// </summary>
		public double Score(Image<Gray, byte> crop, bool[] ignore, out float[] map)
		{
			if (!IsTrained)
			{
				throw new InvalidOperationException("Anomali modeli öğretilmemiş.");
			}
			map = Smooth(MinDistances(Embed(crop), PatchesPerImage, bank, bankCount));
			if (ignore != null)
			{
				for (int c = 0; c < map.Length && c < ignore.Length; c++)
				{
					if (ignore[c])
					{
						map[c] = 0f;
					}
				}
			}
			return map.Max();
		}

		/// <summary>
		/// ROI'ye göre oransal (0-1) dikdörtgenlerden bakılmayacak hücreler; hücrenin en az %25'i alanın içindeyse
		/// bakılmaz. Alan yoksa null.
		/// </summary>
		public static bool[] IgnoreCells(IList<RectangleF> areas)
		{
			if (areas == null || areas.Count == 0)
			{
				return null;
			}
			bool[] ignore = new bool[PatchesPerImage];
			float cell = 1f / MapSize;
			for (int y = 0; y < MapSize; y++)
			{
				for (int x = 0; x < MapSize; x++)
				{
					RectangleF c = new RectangleF(x * cell, y * cell, cell, cell);
					foreach (RectangleF a in areas)
					{
						RectangleF i = RectangleF.Intersect(a, c);
						if (!i.IsEmpty && i.Width * i.Height >= 0.25f * cell * cell)
						{
							ignore[y * MapSize + x] = true;
							break;
						}
					}
				}
			}
			return ignore;
		}

		public static double ToPercent(double raw, double threshold)
		{
			if (raw <= threshold)
			{
				return 100.0;
			}
			return Math.Round(100.0 * threshold / raw, 1);
		}

		/// <summary>Kırpıntı üstüne ısı haritası: eşik (thr) yeşil, 2 x eşik ve üstü kırmızı.</summary>
		public Bitmap CreateHeatmap(Image<Gray, byte> crop, float[] map, double thr)
		{
			using (Image<Gray, byte> small = new Image<Gray, byte>(MapSize, MapSize))
			{
				double scale = 255.0 / (2.0 * ((thr > 0.0) ? thr : threshold));
				for (int y = 0; y < MapSize; y++)
				{
					for (int x = 0; x < MapSize; x++)
					{
						small.Data[y, x, 0] = (byte)Math.Min(255.0, map[y * MapSize + x] * scale);
					}
				}
				using (Image<Gray, byte> big = small.Resize(crop.Width, crop.Height, Inter.Cubic))
				using (Mat color = new Mat())
				using (Image<Bgr, byte> baseImage = crop.Convert<Bgr, byte>())
				{
					CvInvoke.ApplyColorMap(big, color, ColorMapType.Jet);
					using (Image<Bgr, byte> heat = color.ToImage<Bgr, byte>())
					using (Image<Bgr, byte> blend = baseImage.AddWeighted(heat, 0.55, 0.45, 0.0))
					{
						return new Bitmap(blend.Bitmap);
					}
				}
			}
		}

		/// <summary>Gri kırpıntı -> [MapSize*MapSize, Dim] yama özellikleri (yama sırası satır satır).</summary>
		public static float[] Embed(Image<Gray, byte> crop)
		{
			float[] input = new float[InputSize * InputSize];
			Inter inter = (crop.Width >= InputSize && crop.Height >= InputSize) ? Inter.Area : Inter.Linear;
			using (Image<Gray, byte> resized = crop.Resize(InputSize, InputSize, inter))
			{
				byte[,,] data = resized.Data;
				for (int y = 0; y < InputSize; y++)
				{
					int row = y * InputSize;
					for (int x = 0; x < InputSize; x++)
					{
						input[row + x] = data[y, x, 0];
					}
				}
			}
			float[] emb = AiEngine.Run(BackboneFile, "embedding", out int[] dims, new AiInput("image", input, 1, 1, InputSize, InputSize));
			int hw = dims[2] * dims[3];
			float[] patches = new float[hw * Dim];
			for (int c = 0; c < Dim; c++)
			{
				int src = c * hw;
				for (int p = 0; p < hw; p++)
				{
					patches[p * Dim + c] = emb[src + p];
				}
			}
			return patches;
		}

		private static float[] MinDistances(float[] query, int queryCount, float[] bankRows, int bankRowCount)
		{
			return AiEngine.Run(KnnFile, "min_dist", out int[] _, new AiInput("query", query, queryCount, Dim), new AiInput("bank", bankRows, bankRowCount, Dim));
		}

		private static float[] Gather(float[] data, int[] rows)
		{
			float[] result = new float[rows.Length * Dim];
			for (int i = 0; i < rows.Length; i++)
			{
				Buffer.BlockCopy(data, rows[i] * Dim * 4, result, i * Dim * 4, Dim * 4);
			}
			return result;
		}

		/// <summary>3x3 Gauss (1-2-1) yumuşatma; tek yamalık gürültüyü bastırır.</summary>
		private static float[] Smooth(float[] map)
		{
			float[] tmp = new float[map.Length];
			float[] result = new float[map.Length];
			for (int y = 0; y < MapSize; y++)
			{
				for (int x = 0; x < MapSize; x++)
				{
					int l = Math.Max(x - 1, 0);
					int r = Math.Min(x + 1, MapSize - 1);
					tmp[y * MapSize + x] = (map[y * MapSize + l] + 2f * map[y * MapSize + x] + map[y * MapSize + r]) * 0.25f;
				}
			}
			for (int y = 0; y < MapSize; y++)
			{
				int u = Math.Max(y - 1, 0);
				int d = Math.Min(y + 1, MapSize - 1);
				for (int x = 0; x < MapSize; x++)
				{
					result[y * MapSize + x] = (tmp[u * MapSize + x] + 2f * tmp[y * MapSize + x] + tmp[d * MapSize + x]) * 0.25f;
				}
			}
			return result;
		}

		/// <summary>Açgözlü k-merkez çekirdek küme (PatchCore): bankayı tüm yamaları en iyi kapsayan alt kümeye indirir.</summary>
		private static int[] GreedyCoreset(float[] data, int count, int target)
		{
			if (target >= count)
			{
				return Enumerable.Range(0, count).ToArray();
			}
			Random rnd = new Random(20261210);
			float[] proj = new float[Dim * ProjectionDim];
			for (int i = 0; i < proj.Length; i++)
			{
				double u1 = 1.0 - rnd.NextDouble();
				double u2 = rnd.NextDouble();
				proj[i] = (float)(Math.Sqrt(-2.0 * Math.Log(u1)) * Math.Cos(2.0 * Math.PI * u2) / Math.Sqrt(ProjectionDim));
			}
			float[] z = new float[count * ProjectionDim];
			Parallel.For(0, count, (int i) =>
			{
				int src = i * Dim;
				int dst = i * ProjectionDim;
				for (int c = 0; c < Dim; c++)
				{
					float v = data[src + c];
					int pc = c * ProjectionDim;
					for (int k = 0; k < ProjectionDim; k++)
					{
						z[dst + k] += v * proj[pc + k];
					}
				}
			});
			float[] minDist = new float[count];
			for (int i = 0; i < count; i++)
			{
				minDist[i] = float.MaxValue;
			}
			List<int> selected = new List<int>(target);
			int current = rnd.Next(count);
			OrderablePartitioner<Tuple<int, int>> ranges = Partitioner.Create(0, count, Math.Max(1024, count / (Environment.ProcessorCount * 4)));
			object gate = new object();
			while (selected.Count < target)
			{
				selected.Add(current);
				int cBase = current * ProjectionDim;
				int bestIndex = -1;
				float bestValue = -1f;
				Parallel.ForEach(ranges, () => new KeyValuePair<int, float>(-1, -1f), (Tuple<int, int> range, ParallelLoopState state, KeyValuePair<int, float> local) =>
				{
					int li = local.Key;
					float lv = local.Value;
					for (int i = range.Item1; i < range.Item2; i++)
					{
						int b = i * ProjectionDim;
						float s = 0f;
						for (int k = 0; k < ProjectionDim; k++)
						{
							float d = z[b + k] - z[cBase + k];
							s += d * d;
						}
						if (s < minDist[i])
						{
							minDist[i] = s;
						}
						if (minDist[i] > lv)
						{
							lv = minDist[i];
							li = i;
						}
					}
					return new KeyValuePair<int, float>(li, lv);
				}, (KeyValuePair<int, float> local) =>
				{
					lock (gate)
					{
						if (local.Value > bestValue)
						{
							bestValue = local.Value;
							bestIndex = local.Key;
						}
					}
				});
				if (bestIndex < 0 || bestValue <= 0f)
				{
					break;
				}
				current = bestIndex;
			}
			return selected.ToArray();
		}
	}
}
