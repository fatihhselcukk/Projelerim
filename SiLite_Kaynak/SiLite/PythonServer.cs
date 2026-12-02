using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiLite;

public class PythonServer
{
	private Process pythonProcess;

	public async void StartPythonServer()
	{
		try
		{
			if (IsServerRunning("http://localhost:5000/health"))
			{
				StopPythonServer();
				Thread.Sleep(2000);
			}
			StartPatchcoreServer();
			if (!(await WaitForServerReadyAsync("http://localhost:5000/health")))
			{
				MessageBox.Show("Flask sunucusu zamanında başlatılamadı.");
				return;
			}
			Form1.form1.StopBlinkingAndSetGreen();
			UpdateErrorInfo.ShowOnRunInfo("Flask server started.", clearBeforeText: true, isFault: true);
		}
		catch (Exception ex)
		{
			UpdateErrorInfo.ShowOnRunInfo("Error starting Python server: " + ex.Message, clearBeforeText: true, isFault: true);
		}
	}

	private void StartPatchcoreServer()
	{
		try
		{
			string workingDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AI");
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = "/C call venv\\Scripts\\activate.bat && python predict_patchcore.py",
				WorkingDirectory = workingDirectory,
				UseShellExecute = false,
				RedirectStandardOutput = true,
				RedirectStandardError = true,
				CreateNoWindow = true
			};
			Process process = new Process();
			process.StartInfo = startInfo;
			process.EnableRaisingEvents = true;
			process.OutputDataReceived += (object s, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					Console.WriteLine(e.Data);
				}
			};
			process.ErrorDataReceived += (object s, DataReceivedEventArgs e) =>
			{
				if (e.Data != null)
				{
					Console.Error.WriteLine(e.Data);
				}
			};
			process.Start();
			process.BeginOutputReadLine();
			process.BeginErrorReadLine();
		}
		catch (Exception ex)
		{
			UpdateErrorInfo.ShowOnRunInfo("Error starting Python server: " + ex.Message, clearBeforeText: true, isFault: true);
		}
	}

	public async Task<bool> WaitForServerReadyAsync(string url, int timeoutSeconds = 50)
	{
		HttpClient client = new HttpClient();
		DateTime startTime = DateTime.Now;
		while ((DateTime.Now - startTime).TotalSeconds < (double)timeoutSeconds)
		{
			try
			{
				if ((await client.GetStringAsync(url)).Contains("ready"))
				{
					return true;
				}
			}
			catch
			{
			}
			await Task.Delay(1000);
		}
		return false;
	}

	public static bool IsServerRunning(string url)
	{
		try
		{
			return new HttpClient().GetAsync(url).Result.IsSuccessStatusCode;
		}
		catch
		{
			return false;
		}
	}

	public static async Task ShutdownFlaskServerAsync()
	{
		HttpResponseMessage httpResponseMessage = await new HttpClient().PostAsync("http://localhost:5000/shutdown", new StringContent(""));
		if (httpResponseMessage.IsSuccessStatusCode)
		{
			Console.WriteLine("Flask server shut down successfully.");
		}
		else
		{
			Console.WriteLine($"Shutdown failed: {httpResponseMessage.StatusCode}");
		}
	}

	public void StopPythonServer()
	{
		try
		{
			if (pythonProcess != null && !pythonProcess.HasExited)
			{
				pythonProcess.Kill();
				pythonProcess.WaitForExit();
				Console.WriteLine("Python process killed.");
			}
			Process[] processesByName = Process.GetProcessesByName("python");
			foreach (Process process in processesByName)
			{
				if (!process.HasExited)
				{
					process.Kill();
					process.WaitForExit();
					Console.WriteLine("Another Python process killed.");
				}
			}
		}
		catch (Exception ex)
		{
			Console.WriteLine("Error stopping Python server: " + ex.Message);
		}
	}
}
