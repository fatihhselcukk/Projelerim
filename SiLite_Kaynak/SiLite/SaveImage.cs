using System;
using System.Drawing;
using System.IO;
using System.Linq;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Newtonsoft.Json.Linq;

namespace SiLite
{
	[Serializable]
	public class SaveImage
	{
		public string name;

		public CamInfo whichCamera;

		public bool useHdrImage;

		public int index_number;

		public bool maskImage;

		public string mask_file_path;

		public SaveImage()
		{
			index_number++;
		}

		public Mat MaskImage(Mat img)
		{
			JToken jToken = JObject.Parse(File.ReadAllText(mask_file_path))["shapes"][0]["points"];
			Point[] array = new Point[jToken.Count()];
			for (int i = 0; i < jToken.Count(); i++)
			{
				float num = (float)jToken[i][0];
				float num2 = (float)jToken[i][1];
				array[i] = new Point((int)num, (int)num2);
			}
			VectorOfPoint value = new VectorOfPoint(array);
			VectorOfVectorOfPoint vectorOfVectorOfPoint = new VectorOfVectorOfPoint();
			vectorOfVectorOfPoint.Push(value);
			Mat mat = new Mat(img.Rows, img.Cols, DepthType.Cv8U, 1);
			mat.SetTo(new MCvScalar(0.0));
			CvInvoke.FillPoly(mat, vectorOfVectorOfPoint, new MCvScalar(255.0));
			Mat mat2 = new Mat();
			CvInvoke.BitwiseAnd(img, img, mat2, mat);
			return mat2;
		}

		public void ExportImage(Bitmap img)
		{
			if (maskImage)
			{
				Mat mat = MaskImage(new Image<Gray, byte>(img).Mat);
				new Bitmap(mat.Width, mat.Height);
				mat.ToImage<Gray, byte>().Bitmap.Save(Config.conf.saveImagePath + "\\image_" + Config.conf.image_counter + ".BMP");
			}
			else
			{
				img.Save(Config.conf.saveImagePath + "\\image_" + Config.conf.image_counter + ".BMP");
			}
			Config.conf.image_counter++;
			Config.SaveConfigurations();
			UpdateErrorInfo.ShowOnRunInfo(Config.conf.saveImagePath + "\\image_" + Config.conf.image_counter + ".BMP", clearBeforeText: false, isFault: false);
		}
	}
}
