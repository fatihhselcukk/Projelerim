using Newtonsoft.Json;

namespace SiLite
{
	public class AnomalyResult
	{
		[JsonProperty("image_path")]
		public string ImagePath { get; set; }

		[JsonProperty("pred_score")]
		public double PredScore { get; set; }

		[JsonProperty("pred_label")]
		public string PredLabel { get; set; }
	}
}
