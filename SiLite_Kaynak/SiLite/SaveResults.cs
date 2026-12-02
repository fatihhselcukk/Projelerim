using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;

namespace SiLite
{
	public static class SaveResults
	{
		public static void WriteToXML(string fileName, List<FormResult> results, int nmbr, bool result)
		{
			DateTime now = DateTime.Now;
			string text = Path.GetDirectoryName(fileName);
			if (string.IsNullOrWhiteSpace(text))
			{
				text = Directory.GetCurrentDirectory();
			}
			string text2 = Path.Combine(text, now.ToString("yyyy-MM-dd"));
			Directory.CreateDirectory(text2);
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(fileName);
			string text3 = Path.GetExtension(fileName);
			if (string.IsNullOrWhiteSpace(text3))
			{
				text3 = ".xml";
			}
			string text4 = Path.Combine(text2, fileNameWithoutExtension + "_" + now.ToString("yyyy-MM-dd") + text3);
			XmlDocument xmlDocument = new XmlDocument();
			XmlNode xmlNode;
			if (File.Exists(text4) && new FileInfo(text4).Length > 0)
			{
				try
				{
					xmlDocument.Load(text4);
					xmlNode = xmlDocument.DocumentElement;
				}
				catch (XmlException)
				{
					xmlDocument = new XmlDocument();
					XmlNode newChild = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
					xmlDocument.AppendChild(newChild);
					xmlNode = xmlDocument.CreateElement("Measurements");
					xmlDocument.AppendChild(xmlNode);
				}
			}
			else
			{
				XmlNode newChild2 = xmlDocument.CreateXmlDeclaration("1.0", "UTF-8", null);
				xmlDocument.AppendChild(newChild2);
				xmlNode = xmlDocument.CreateElement("Measurements");
				xmlDocument.AppendChild(xmlNode);
			}
			XmlNode xmlNode2 = xmlDocument.CreateElement("Measurement");
			XmlAttribute xmlAttribute = xmlDocument.CreateAttribute("id");
			xmlAttribute.Value = nmbr.ToString();
			xmlNode2.Attributes.Append(xmlAttribute);
			XmlNode xmlNode3 = xmlDocument.CreateElement("Result");
			xmlNode3.AppendChild(xmlDocument.CreateTextNode(result ? "OK" : "NOK"));
			xmlNode2.AppendChild(xmlNode3);
			for (int i = 0; i < results.Count; i++)
			{
				if (results[i].distance != null && results[i].Type == FeatureType.Measurement && results[i].distance.patternMatchers == null)
				{
					string name = results[i].Name.Replace(' ', '_');
					XmlNode xmlNode4 = xmlDocument.CreateElement(name);
					xmlNode4.AppendChild(xmlDocument.CreateTextNode(results[i].distance.result.ToString()));
					xmlNode2.AppendChild(xmlNode4);
				}
			}
			xmlNode.AppendChild(xmlNode2);
			string text5 = text4 + ".tmp";
			xmlDocument.Save(text5);
			if (File.Exists(text4))
			{
				File.Replace(text5, text4, null);
			}
			else
			{
				File.Move(text5, text4);
			}
		}
	}
}
