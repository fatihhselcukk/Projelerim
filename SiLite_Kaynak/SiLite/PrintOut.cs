using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Sockets;
using System.Text;

namespace SiLite
{
	[Serializable]
	public class PrintOut
	{
		public string name;

		public double result;

		public string templateFileName = "zebra_label_template.txt";

		public string printerIp = "192.168.1.100";

		public int printerPort = 9100;

		public int tcpTimeoutMs = 3000;

		public bool appendNewLine;

		public string GetTemplatePath(string customTemplateFileName = "")
		{
			string path = (string.IsNullOrWhiteSpace(customTemplateFileName) ? templateFileName : customTemplateFileName);
			return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, path);
		}

		public bool TryReadTemplate(out string templateText, out string error, string customTemplateFileName = "")
		{
			templateText = string.Empty;
			error = string.Empty;
			try
			{
				string templatePath = GetTemplatePath(customTemplateFileName);
				if (!File.Exists(templatePath))
				{
					error = "Template file not found: " + templatePath;
					return false;
				}
				templateText = File.ReadAllText(templatePath, Encoding.ASCII);
				return true;
			}
			catch (Exception ex)
			{
				error = ex.Message;
				return false;
			}
		}

		public string BuildPrintCommand(string templateText, string qrCodeData, Dictionary<string, string> replacements = null, bool escapeQrForZpl = true)
		{
			if (templateText == null)
			{
				templateText = string.Empty;
			}
			if (qrCodeData == null)
			{
				qrCodeData = string.Empty;
			}
			string text = templateText;
			string newValue = (escapeQrForZpl ? EscapeZplFieldData(qrCodeData) : qrCodeData);
			text = text.Replace("{{QRCODE}}", newValue).Replace("{QRCODE}", newValue).Replace("[QRCODE]", newValue)
				.Replace("__QRCODE__", newValue);
			if (replacements != null)
			{
				foreach (KeyValuePair<string, string> replacement in replacements)
				{
					string newValue2 = replacement.Value ?? string.Empty;
					text = text.Replace("{{" + replacement.Key + "}}", newValue2).Replace("{" + replacement.Key + "}", newValue2).Replace("[" + replacement.Key + "]", newValue2)
						.Replace("__" + replacement.Key + "__", newValue2);
				}
			}
			return text;
		}

		public bool TryPrintFromTemplate(out string error, string customTemplateFileName = "")
		{
			error = string.Empty;
			if (!TryReadTemplate(out var templateText, out error, customTemplateFileName))
			{
				result = 0.0;
				return false;
			}
			bool flag = TryPrintRaw(templateText, out error);
			result = (flag ? 1 : 0);
			return flag;
		}

		public bool TryPrintQr(string qrCodeData, out string error, Dictionary<string, string> replacements = null, string customTemplateFileName = "")
		{
			error = string.Empty;
			if (!TryReadTemplate(out var templateText, out error, customTemplateFileName))
			{
				result = 0.0;
				return false;
			}
			string payload = BuildPrintCommand(templateText, qrCodeData, replacements);
			bool flag = TryPrintRaw(payload, out error);
			result = (flag ? 1 : 0);
			return flag;
		}

		public bool TryPrintQr(out string error, string customTemplateFileName = "")
		{
			return TryPrintQr(string.Empty, out error, null, customTemplateFileName);
		}

		public bool TryPrintRaw(string payload, out string error)
		{
			error = string.Empty;
			if (string.IsNullOrWhiteSpace(printerIp))
			{
				error = "printerIp is empty.";
				return false;
			}
			if (printerPort <= 0)
			{
				error = "printerPort is invalid.";
				return false;
			}
			try
			{
				using (TcpClient tcpClient = new TcpClient())
				{
					IAsyncResult asyncResult = tcpClient.BeginConnect(printerIp, printerPort, null, null);
					if (!asyncResult.AsyncWaitHandle.WaitOne(tcpTimeoutMs) || !tcpClient.Connected)
					{
						error = "Printer connection timeout. IP: " + printerIp + ", Port: " + printerPort;
						return false;
					}
					tcpClient.EndConnect(asyncResult);
					tcpClient.SendTimeout = tcpTimeoutMs;
					tcpClient.ReceiveTimeout = tcpTimeoutMs;
					byte[] bytes = Encoding.ASCII.GetBytes(appendNewLine ? (payload + "\n") : payload);
					using (NetworkStream networkStream = tcpClient.GetStream())
					{
						networkStream.Write(bytes, 0, bytes.Length);
						networkStream.Flush();
					}
				}
				return true;
			}
			catch (Exception ex)
			{
				error = ex.Message;
				return false;
			}
		}

		public static string EscapeZplFieldData(string data)
		{
			if (string.IsNullOrEmpty(data))
			{
				return string.Empty;
			}
			return data.Replace("\\", "\\\\").Replace("^", "\\^").Replace("~", "\\~");
		}

		public bool EnsureTemplateFile(string sampleContent = "")
		{
			try
			{
				string templatePath = GetTemplatePath();
				if (File.Exists(templatePath))
				{
					return true;
				}
				if (string.IsNullOrWhiteSpace(sampleContent))
				{
					sampleContent = "^XA\n^FO40,40^A0N,35,35^FDQR:^FS\n^FO40,90^BQN,2,8^FDLA,{QRCODE}^FS\n^XZ";
				}
				File.WriteAllText(templatePath, sampleContent, Encoding.ASCII);
				return true;
			}
			catch
			{
				return false;
			}
		}
	}
}
