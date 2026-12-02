using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace SiLite
{
	public class FirmwareUpdateClient
	{
		private const int UPDATE_PORT = 9999;

		private const int BUFFER_SIZE = 8192;

		private string raspberryPiAddress;

		public event EventHandler<string> StatusChanged;

		public event EventHandler<int> ProgressChanged;

		public FirmwareUpdateClient(string piAddress)
		{
			raspberryPiAddress = piAddress;
		}

		private void UpdateStatus(string message)
		{
			StatusChanged?.Invoke(this, message);
		}

		private void UpdateProgress(int percentage)
		{
			ProgressChanged?.Invoke(this, percentage);
		}

		public async Task<bool> UpdateFirmwareAsync(string firmwareFilePath)
		{
			TcpClient client = null;
			NetworkStream stream = null;
			try
			{
				if (!File.Exists(firmwareFilePath))
				{
					UpdateStatus("Error: Firmware file not found!");
					return false;
				}
				FileInfo fileInfo = new FileInfo(firmwareFilePath);
				UpdateStatus($"Firmware file: {fileInfo.Name} ({fileInfo.Length / 1024} KB)");
				UpdateStatus("Connecting to Raspberry Pi...");
				client = new TcpClient();
				await client.ConnectAsync(raspberryPiAddress, 9999);
				stream = client.GetStream();
				UpdateStatus("Connected successfully");
				string text = await ReceiveResponseAsync(stream);
				if (!text.StartsWith("SUCCESS"))
				{
					UpdateStatus("Error: " + text);
					return false;
				}
				UpdateStatus(text.Substring(8));
				byte[] bytes = BitConverter.GetBytes(fileInfo.Length);
				await stream.WriteAsync(bytes, 0, bytes.Length);
				UpdateStatus("Uploading firmware...");
				await SendFileAsync(stream, firmwareFilePath, fileInfo.Length);
				while (true)
				{
					text = await ReceiveResponseAsync(stream);
					if (string.IsNullOrEmpty(text))
					{
						break;
					}
					bool flag = text.StartsWith("SUCCESS:");
					string text2 = text.Substring(flag ? 8 : 6);
					UpdateStatus(text2);
					if (text2.Contains("completed successfully"))
					{
						UpdateProgress(100);
						return true;
					}
					if (!flag)
					{
						return false;
					}
				}
				return false;
			}
			catch (SocketException ex)
			{
				UpdateStatus("Connection error: " + ex.Message);
				return false;
			}
			catch (Exception ex2)
			{
				UpdateStatus("Error: " + ex2.Message);
				return false;
			}
			finally
			{
				stream?.Close();
				client?.Close();
			}
		}

		private async Task SendFileAsync(NetworkStream stream, string filePath, long fileSize)
		{
			using (FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
			{
				byte[] buffer = new byte[8192];
				long totalSent = 0L;
				while (true)
				{
					int num;
					int bytesRead = (num = await fileStream.ReadAsync(buffer, 0, buffer.Length));
					if (num <= 0)
					{
						break;
					}
					await stream.WriteAsync(buffer, 0, bytesRead);
					totalSent += bytesRead;
					int percentage = (int)(totalSent * 100 / fileSize);
					UpdateProgress(percentage);
					if (totalSent % 1048576 == 0L || totalSent == fileSize)
					{
						UpdateStatus($"Uploaded: {totalSent / 1024} KB / {fileSize / 1024} KB");
					}
				}
			}
			UpdateStatus("File upload completed");
		}

		private async Task<string> ReceiveResponseAsync(NetworkStream stream)
		{
			byte[] buffer = new byte[1024];
			int num = await stream.ReadAsync(buffer, 0, buffer.Length);
			if (num == 0)
			{
				return string.Empty;
			}
			return Encoding.ASCII.GetString(buffer, 0, num);
		}
	}
}
