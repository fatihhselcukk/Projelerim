using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;

namespace SiLite
{
	/// <summary>
	/// Açık kaynak yapay zekâ modelleri için ortak ONNX Runtime katmanı.
	/// Modeller program klasöründe Models\ai\*.onnx (üretimi: tools\ai\export_models.py).
	/// Her model dosyası ilk kullanımda bir kez yüklenir; InferenceSession.Run iş parçacığı güvenlidir.
	/// </summary>
	public static class AiEngine
	{
		private static readonly object sync = new object();

		private static readonly Dictionary<string, InferenceSession> sessions = new Dictionary<string, InferenceSession>(StringComparer.OrdinalIgnoreCase);

		public static string ModelDirectory => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Models", "ai");

		public static bool ModelExists(string fileName)
		{
			return File.Exists(Path.Combine(ModelDirectory, fileName));
		}

		public static InferenceSession GetSession(string fileName)
		{
			lock (sync)
			{
				if (sessions.TryGetValue(fileName, out InferenceSession session))
				{
					return session;
				}
				string path = Path.Combine(ModelDirectory, fileName);
				if (!File.Exists(path))
				{
					throw new FileNotFoundException("Yapay zekâ modeli bulunamadı: Models\\ai\\" + fileName, path);
				}
				SessionOptions options = new SessionOptions
				{
					GraphOptimizationLevel = GraphOptimizationLevel.ORT_ENABLE_ALL,
					IntraOpNumThreads = Math.Max(1, Environment.ProcessorCount / 2)
				};
				session = new InferenceSession(path, options);
				sessions[fileName] = session;
				return session;
			}
		}

		/// <summary>Modeli çalıştırır, istenen çıkışı düz float dizisi olarak döndürür.</summary>
		public static float[] Run(string fileName, string outputName, out int[] outputDims, params AiInput[] inputs)
		{
			InferenceSession session = GetSession(fileName);
			List<NamedOnnxValue> list = new List<NamedOnnxValue>(inputs.Length);
			foreach (AiInput input in inputs)
			{
				list.Add(NamedOnnxValue.CreateFromTensor(input.Name, new DenseTensor<float>(input.Data, input.Dims)));
			}
			using (IDisposableReadOnlyCollection<DisposableNamedOnnxValue> results = session.Run(list, new string[1] { outputName }))
			{
				Tensor<float> tensor = results.First().AsTensor<float>();
				outputDims = tensor.Dimensions.ToArray();
				DenseTensor<float> dense = (tensor as DenseTensor<float>) ?? tensor.ToDenseTensor();
				return dense.Buffer.ToArray();
			}
		}

		/// <summary>Modelin metadata değeri (ör. OCR karakter sözlüğü); yoksa null.</summary>
		public static string GetMetadata(string fileName, string key)
		{
			InferenceSession session = GetSession(fileName);
			Dictionary<string, string> map = session.ModelMetadata.CustomMetadataMap;
			return (map != null && map.TryGetValue(key, out string value)) ? value : null;
		}
	}

	public struct AiInput
	{
		public string Name;

		public float[] Data;

		public int[] Dims;

		public AiInput(string name, float[] data, params int[] dims)
		{
			Name = name;
			Data = data;
			Dims = dims;
		}
	}
}
