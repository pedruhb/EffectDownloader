using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;

namespace ClothesUpdater
{
	class Downloader
	{
		public static Form1 _main;
		public Downloader(Form1 main)
		{
			_main = main;
		}

		public static string figuremap_xml, configuration;

		public static async void startDownloaderFlash(string figuremap, string figuredata, string production)
		{

			_main.SendLog("Starting Download...");

			if (!Directory.Exists("downloads"))
			{
				_main.SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}

			if (!Directory.Exists("downloads/swf/"))
			{
				_main.SendLog("Creating \"swf\" folder...");
				Directory.CreateDirectory("downloads/swf/");
			}

			/// Baixa Figuremap.xml e bota em variável
			try
			{
				using (var client = new WebClient())
				{
					_main.SendLog("Downloading \"figuremap.xml\"...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					figuremap_xml = await client.DownloadStringTaskAsync(figuremap);
					File.WriteAllTextAsync("downloads/figuremap.xml", figuremap_xml);
				}
			}
			catch {
				_main.SendLog("Error on \"figuremap.xml\" download!");
				return;
			}

			/// Baixa figuredata.xml e salva em um arquivo
			try
			{
				using (var client = new WebClient())
				{
					_main.SendLog("Downloading \"figuredata.xml\"...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					string figuredata_xml = await client.DownloadStringTaskAsync(figuredata);
					File.WriteAllTextAsync("downloads/figuredata.xml", figuredata_xml);
				}
			}
			catch
			{
				_main.SendLog("Error on \"figuredata.xml\" download!");
				return;
			}

			_main.SendLog("Parsing XML...");

			Regex rgx = new Regex("<lib id=\"(.+)\" ");
			int counter = 0;
			foreach (Match match in rgx.Matches(figuremap_xml))
			{

				if (File.Exists($"downloads/swf/{match.Groups[1].Value}.swf")) continue;

				counter++;

				using (var client = new WebClient())
				{
					try {
						client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
						_main.SendLog($"Downloading {match.Groups[1].Value}.swf");
						client.DownloadFile($"{production}/{match.Groups[1].Value}.swf", $"downloads/swf/{match.Groups[1].Value}.swf");
					} catch {
						_main.SendLog($"Erro downloading file {match.Groups[1].Value}.swf");
					}
				}

			}

			_main.SendLog($"Download finished! {counter} files downloaded.");
			_main.EnableButtons();

		}

		public static async void startDownloaderNitro(string configurationUrl)
		{
			_main.SendLog("Starting Download...");

			if (!Directory.Exists("downloads"))
			{
				_main.SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}

			if (!Directory.Exists("downloads/nitro/"))
			{
				_main.SendLog("Creating \"nitro\" folder...");
				Directory.CreateDirectory("downloads/nitro/");
			}

			try
			{
				using (var client = new WebClient())
				{
					_main.SendLog("Downloading \"configuration.json\"...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					configuration = await client.DownloadStringTaskAsync(configurationUrl);
				}
			}
			catch
			{
				_main.SendLog("Error on \"configuration.json\" download!");
				return;
			}

			_main.SendLog("Parsing configuration.json...");
			dynamic configurationParsed = JObject.Parse(configuration);
			string assetUrl = Convert.ToString(configurationParsed["asset.url"]);
			string gamedataUrl = Convert.ToString(configurationParsed["gamedata.url"]).Replace("${asset.url}", assetUrl);
			string figuremapUrl = Convert.ToString(configurationParsed["avatar.figuremap.url"]).Replace("${asset.url}", assetUrl).Replace("${gamedata.url}", gamedataUrl);
			string avatarAssetUrl = Convert.ToString(configurationParsed["avatar.asset.url"]).Replace("${gamedata.url}", gamedataUrl);

			string figuremap;

			try
			{
				using (var client = new WebClient())
				{
					_main.SendLog("Downloading FigureMap.json...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					figuremap = await client.DownloadStringTaskAsync(figuremapUrl);
				}
			}
			catch
			{
				_main.SendLog("Error on \"FigureMap.json\" download!");
				return;
			}

			_main.SendLog("Parsing FigureMap.json...");
			dynamic figuremapUrlParsed = JObject.Parse(figuremap);

			foreach (var item in figuremapUrlParsed["libraries"])
			{

				if (File.Exists($"downloads/nitro/${item["id"].ToString()}.nitro")) continue;

				using (var client = new WebClient())
				{
					try
					{
						client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
						_main.SendLog($"Downloading {item["id"].ToString()}.nitro");
						client.DownloadFile(avatarAssetUrl.Replace("%libname%", item["id"].ToString()), $"downloads/nitro/{item["id"].ToString()}.nitro");
					}
					catch
					{
						_main.SendLog($"Erro downloading file {item["id"].ToString()}.nitro");
					}
				}

			}

		}

	}
}