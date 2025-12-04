using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

public static class API
{
	private static bool AutoInject;

	public static void Attach()
	{
		try
		{
			ProcessStartInfo startInfo = new ProcessStartInfo
			{
				FileName = "ArcadiaLauncher.exe",
				WindowStyle = ProcessWindowStyle.Hidden,
				CreateNoWindow = true
			};
			Process.Start(startInfo);
		}
		catch (Exception ex)
		{
			MessageBox.Show("Failed to launch the injector executable: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public static async Task SendScript(string script)
	{
		await Execute(script);
	}

	private static async Task Execute(string script)
	{
		using NamedPipeClientStream pipeClient = new NamedPipeClientStream(".", "SkibidiToiletSaidAUWAndNowSkibidiToiletSad", PipeDirection.Out);
		try
		{
			await pipeClient.ConnectAsync();
			byte[] scriptBytes = Encoding.UTF8.GetBytes(string_0);
			await pipeClient.WriteAsync(scriptBytes, 0, scriptBytes.Length);
			pipeClient.Close();
		}
		catch (Exception ex)
		{
			Exception ex2 = ex;
			MessageBox.Show("Error sending script: " + ex2.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand);
		}
	}

	public static bool IsRobloxOpen()
	{
		return Process.GetProcessesByName("RobloxPlayerBeta").Length != 0;
	}

	public static void KillRoblox()
	{
		Process[] processesByName = Process.GetProcessesByName("RobloxPlayerBeta");
		if (processesByName.Length != 0)
		{
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				process.Kill();
			}
		}
		else
		{
			MessageBox.Show("Roblox is not running.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}

	public static string GetCurrentDirectory()
	{
		return AppDomain.CurrentDomain.BaseDirectory;
	}

	public static void SetConfig(string name, string version, string injectionMessage)
	{
		string text = Path.Combine(GetCurrentDirectory(), "workspace");
		if (!Directory.Exists(text))
		{
			Directory.CreateDirectory(text);
		}
		Path.Combine(text, "config.yaml");
	}

	public static void SetAutoInject(bool value)
	{
		AutoInject = value;
		if (AutoInject)
		{
			Attach();
		}
	}

	public static void KillInjector()
	{
		Process[] processesByName = Process.GetProcessesByName("ArcadiaLauncher");
		if (processesByName.Length != 0)
		{
			Process[] array = processesByName;
			foreach (Process process in array)
			{
				process.Kill();
			}
			MessageBox.Show("Injector closed.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
		else
		{
			MessageBox.Show("Injector is not running.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
		}
	}
}
