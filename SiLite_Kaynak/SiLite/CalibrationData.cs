using System;
using System.Drawing;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Xml;
using Emgu.CV;

namespace SiLite
{
	[Serializable]
	public class CalibrationData
	{
		public static CalibrationData calibrationData;

		public Matrix<float> mapxL;

		public Matrix<float> mapyL;

		public Matrix<float> mapxR;

		public Matrix<float> mapyR;

		public Mat[] rotationVectorL;

		public Mat[] translationVectorL;

		public Mat[] rotationVectorR;

		public Mat[] translationVectorR;

		public Matrix<double> intrinsicMatrixL = new Matrix<double>(3, 3);

		public Matrix<double> distortionCoeffsL = new Matrix<double>(5, 1);

		public Matrix<double> intrinsicMatrixR = new Matrix<double>(3, 3);

		public Matrix<double> distortionCoeffsR = new Matrix<double>(5, 1);

		public Matrix<double> rotationMatrixStereo = new Matrix<double>(3, 3);

		public Matrix<double> translationMatrixStereo = new Matrix<double>(3, 1);

		public Matrix<double> essentialMatrix = new Matrix<double>(3, 3);

		public Matrix<double> fundamentalMatrix = new Matrix<double>(3, 3);

		public Matrix<double> rectificationTransformL = new Matrix<double>(3, 3);

		public Matrix<double> rectificationTransformR = new Matrix<double>(3, 3);

		public Matrix<double> projectionMatrixL = new Matrix<double>(3, 4);

		public Matrix<double> projectionMatrixR = new Matrix<double>(3, 4);

		public Rectangle roiL;

		public Rectangle roiR;

		public static CalibrationData CreateAsSingleton()
		{
			if (calibrationData == null)
			{
				calibrationData = new CalibrationData();
			}
			return calibrationData;
		}

		public void ReadCalibData()
		{
			IFormatter formatter = new BinaryFormatter();
			if (!File.Exists("CAL\\CalData.cdat"))
			{
				return;
			}
			using (Stream stream = new FileStream("CAL\\CalData.cdat", FileMode.Open, FileAccess.ReadWrite))
			{
				try
				{
					if (stream.Length > 0)
					{
						calibrationData = (CalibrationData)formatter.Deserialize(stream);
					}
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				}
			}
		}

		public void SaveCalibData()
		{
			IFormatter formatter = new BinaryFormatter();
			if (!Directory.Exists("CAL"))
			{
				Directory.CreateDirectory("CAL");
			}
			using (Stream serializationStream = new FileStream("CAL\\CalData.cdat", FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				try
				{
					formatter.Serialize(serializationStream, calibrationData);
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				}
			}
		}

		public void SaveDataToXML(string defaultName)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlWriterSettings xmlWriterSettings = new XmlWriterSettings();
			xmlWriterSettings.Encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
			xmlWriterSettings.Indent = true;
			XmlWriter xmlWriter = XmlWriter.Create(defaultName, xmlWriterSettings);
			xmlWriter.WriteStartElement("opencv_storage");
			xmlWriter.WriteStartElement("intrinsic_left");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int i = 0; i < intrinsicMatrixL.Width * intrinsicMatrixL.Height; i++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(intrinsicMatrixL[i / 3, i % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("distortion_left");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int j = 0; j < distortionCoeffsL.Rows; j++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(distortionCoeffsL[j, 0]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("intrinsic_right");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int k = 0; k < intrinsicMatrixR.Width * intrinsicMatrixR.Height; k++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(intrinsicMatrixR[k / 3, k % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("distortion_right");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int l = 0; l < distortionCoeffsR.Rows; l++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(distortionCoeffsR[l, 0]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("rotation_matrix_stereo");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int m = 0; m < rotationMatrixStereo.Width * rotationMatrixStereo.Height; m++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(rotationMatrixStereo[m / 3, m % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("translation_matrix_stereo");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int n = 0; n < translationMatrixStereo.Rows; n++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(translationMatrixStereo[n, 0]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("essential_matrix");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int num = 0; num < essentialMatrix.Width * essentialMatrix.Height; num++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(essentialMatrix[num / 3, num % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("fundamental_matrix");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int num2 = 0; num2 < fundamentalMatrix.Width * fundamentalMatrix.Height; num2++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(fundamentalMatrix[num2 / 3, num2 % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("rectification_transformL");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int num3 = 0; num3 < rectificationTransformL.Width * rectificationTransformL.Height; num3++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(rectificationTransformL[num3 / 3, num3 % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("rectification_transformR");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int num4 = 0; num4 < rectificationTransformR.Width * rectificationTransformR.Height; num4++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(rectificationTransformR[num4 / 3, num4 % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("projection_matrixL");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int num5 = 0; num5 < projectionMatrixL.Width * projectionMatrixL.Height; num5++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(projectionMatrixL[num5 / 4, num5 % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlWriter.WriteStartElement("projection_matrixR");
			xmlWriter.WriteStartAttribute("type_id");
			xmlWriter.WriteValue("opencv-matrix");
			xmlWriter.WriteEndAttribute();
			for (int num6 = 0; num6 < projectionMatrixR.Width * projectionMatrixR.Height; num6++)
			{
				xmlWriter.WriteStartElement("data");
				xmlWriter.WriteValue(projectionMatrixR[num6 / 4, num6 % 3]);
				xmlWriter.WriteEndElement();
			}
			xmlWriter.WriteEndElement();
			xmlWriter.Flush();
			xmlDocument.Save(xmlWriter);
			xmlWriter.Close();
		}

		public void ReadCalDataFromXML(string fileName)
		{
			XmlDocument xmlDocument = new XmlDocument();
			XmlReader reader = XmlReader.Create(fileName, new XmlReaderSettings
			{
				IgnoreComments = true
			});
			xmlDocument.Load(reader);
			foreach (XmlNode childNode in xmlDocument.SelectSingleNode("opencv_storage").ChildNodes)
			{
				XmlNodeList childNodes = childNode.ChildNodes;
				if ("intrinsic_left" == childNode.Name)
				{
					for (int i = 0; i < 9; i++)
					{
						intrinsicMatrixL[i / 3, i % 3] = Convert.ToDouble(childNodes.Item(i).InnerText);
					}
				}
				else if ("distortion_left" == childNode.Name)
				{
					for (int j = 0; j < 5; j++)
					{
						distortionCoeffsL[j, 0] = Convert.ToDouble(childNodes.Item(j).InnerText);
					}
				}
				else if ("intrinsic_right" == childNode.Name)
				{
					for (int k = 0; k < 9; k++)
					{
						intrinsicMatrixR[k / 3, k % 3] = Convert.ToDouble(childNodes.Item(k).InnerText);
					}
				}
				else if ("distortion_right" == childNode.Name)
				{
					for (int l = 0; l < 5; l++)
					{
						distortionCoeffsR[l, 0] = Convert.ToDouble(childNodes.Item(l).InnerText);
					}
				}
				else if ("rotation_matrix_stereo" == childNode.Name)
				{
					for (int m = 0; m < 9; m++)
					{
						rotationMatrixStereo[m / 3, m % 3] = Convert.ToDouble(childNodes.Item(m).InnerText);
					}
				}
				else if ("translation_matrix_stereo" == childNode.Name)
				{
					for (int n = 0; n < 3; n++)
					{
						translationMatrixStereo[n, 0] = Convert.ToDouble(childNodes.Item(n).InnerText);
					}
				}
				else if ("essential_matrix" == childNode.Name)
				{
					for (int num = 0; num < 9; num++)
					{
						essentialMatrix[num / 3, num % 3] = Convert.ToDouble(childNodes.Item(num).InnerText);
					}
				}
				else if ("fundamental_matrix" == childNode.Name)
				{
					for (int num2 = 0; num2 < 9; num2++)
					{
						fundamentalMatrix[num2 / 3, num2 % 3] = Convert.ToDouble(childNodes.Item(num2).InnerText);
					}
				}
				else if ("rectification_transformL" == childNode.Name)
				{
					for (int num3 = 0; num3 < 9; num3++)
					{
						rectificationTransformL[num3 / 3, num3 % 3] = Convert.ToDouble(childNodes.Item(num3).InnerText);
					}
				}
				else if ("rectification_transformR" == childNode.Name)
				{
					for (int num4 = 0; num4 < 9; num4++)
					{
						rectificationTransformR[num4 / 3, num4 % 3] = Convert.ToDouble(childNodes.Item(num4).InnerText);
					}
				}
				else if ("projection_matrixL" == childNode.Name)
				{
					for (int num5 = 0; num5 < 12; num5++)
					{
						projectionMatrixL[num5 / 4, num5 % 3] = Convert.ToDouble(childNodes.Item(num5).InnerText);
					}
				}
				else if ("projection_matrixR" == childNode.Name)
				{
					for (int num6 = 0; num6 < 12; num6++)
					{
						projectionMatrixR[num6 / 4, num6 % 3] = Convert.ToDouble(childNodes.Item(num6).InnerText);
					}
				}
			}
		}
	}
}
