using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace EffectDownloader
{
	class Downloader
	{
		public static Form1 _main;
		public Downloader(Form1 main)
		{
			_main = main;
		}

		public static string effectmap_xml, configuration;

		public static async void startDownloaderFlash(string production)
		{

			_main.SendLog("Starting Download...");

			if (!Directory.Exists("downloads"))
			{
				_main.SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}

			/// Baixa effectmap.xml e bota em variável
			try
			{
				using (var client = new WebClient())
				{
					_main.SendLog("Downloading \"effectmap.xml\"...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					effectmap_xml = await client.DownloadStringTaskAsync(production+"/effectmap.xml");
					File.WriteAllTextAsync("downloads/effectmap.xml", effectmap_xml);
				}
			}
			catch {
				_main.SendLog("Error on \"effectmap.xml\" download!");
				return;
			}

			_main.SendLog("Parsing XML...");

			Regex rgx = new Regex("lib=\"(.*)\" type=\"fx\"");
			int counter = 0;
			foreach (Match match in rgx.Matches(effectmap_xml))
			{

				if (File.Exists($"downloads/{match.Groups[1].Value}.swf")) continue;

				counter++;

				using (var client = new WebClient())
				{
					try {
						client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
						_main.SendLog($"Downloading {match.Groups[1].Value}.swf");
						client.DownloadFile($"{production}/{match.Groups[1].Value}.swf", $"downloads/{match.Groups[1].Value}.swf");
					} catch {
						_main.SendLog($"Erro downloading file {match.Groups[1].Value}.swf");
					}
				}

			}

			_main.SendLog($"Download finished! {counter} files downloaded.");
			_main.EnableButtons();

		}
	}
}