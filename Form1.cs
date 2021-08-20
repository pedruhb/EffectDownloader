using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClothesUpdater
{
	public partial class Form1 : Form
	{
		delegate void SetTextBoxCallback(string texto, TextBox box);
		delegate void EnableButtonCallback();
		delegate void SetTextCallback(string texto);

		public static RichTextBox log;
		string figuredata, figuremap, productionUrl, configurationUrl;

		public Form1()
		{
			InitializeComponent();
			Downloader downloader = new Downloader(this);
			log = richTextBox1;
			log.Text = "Welcome to PHB Clothes Updater!\n";
			Task.Run(ObtemDadosAtualizados);
			button1.Enabled = false;
			button1.Text = "Updating...";
		}

		private void ObtemDadosAtualizados()
		{

				string Production = GetLatestProduction();
				if (Production != null && Production.Contains("PRODUCTION-"))
				{
					Escrever($"https://images.habbo.com/gordon/{Production}/figuremap.xml", textBox1); /// figuremap
					Escrever("https://www.habbo.com/gamedata/figuredata/1", textBox2); /// figuredata
					Escrever($"https://images.habbo.com/gordon/{Production}/", textBox3); /// production
				}
				Invoke(new EnableButtonCallback(EnableDownloadButton));
		}

		private void DefinirTexto(string texto, TextBox box)
		{
			box.Text = texto;
		}

		public void SendLog(string texto)
		{
			SetTextCallback d = new SetTextCallback(Log);
			Invoke(d, new object[] { texto });
		}

		public void EnableButtons()
		{
			Invoke(new EnableButtonCallback(EnableDownloadButton));
		}

		private void Log(string texto)
		{
			log.AppendText($"{texto}\n");
		}

		private void EnableDownloadButton()
		{
			button1.Enabled = true;
			button1.Text = "Start Download";
		}

		private void Escrever(string texto, TextBox box)
		{
			if (box.InvokeRequired)
			{
				SetTextBoxCallback d = new SetTextBoxCallback(DefinirTexto);
				Invoke(d, new object[] { texto, box });
			}
			else
			{
				box.Text = texto;
			}
		}

		private string GetLatestProduction()
		{
			try
			{
				using (var client = new WebClient())
				{
					SetTextCallback d = new SetTextCallback(Log);
					Invoke(d, new object[] { "Getting Habbo's Latest Production..." });
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					string variables = client.DownloadString("https://habbo.com/gamedata/external_variables/1");
					var production = Regex.Match(variables, "/gordon/(.+)/").Groups[1].Value;
					return production;
				}
			}
			catch
			{
				SetTextCallback d = new SetTextCallback(Log);
				Invoke(d, new object[] { "Error getting latest Habbo production!" });
				Invoke(new EnableButtonCallback(EnableDownloadButton));
				return null;
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			button1.Enabled = false;
			figuredata = textBox2.Text;
			figuremap = textBox1.Text;
			productionUrl = textBox3.Text;
			Debug.WriteLine(figuredata);
			Task.Run(StartDownFlash);
		}

		private void StartDownFlash()
		{
			Downloader.startDownloaderFlash(figuremap, figuredata, productionUrl);
		}

		private void richTextBox1_TextChanged(object sender, EventArgs e)
		{
			richTextBox1.ScrollToCaret();
			richTextBox1.SelectionStart = richTextBox1.Text.Length;
		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (!Directory.Exists("downloads"))
			{
				SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}
			if (!Directory.Exists("downloads/swf/"))
			{
				SendLog("Creating \"swf\" folder...");
				Directory.CreateDirectory("downloads/swf/");
			}
			if (!Directory.Exists("downloads/nitro/"))
			{
				SendLog("Creating \"nitro\" folder...");
				Directory.CreateDirectory("downloads/nitro/");
			}
			Process.Start(new ProcessStartInfo()
			{
				FileName = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory.ToString()) + @"\downloads\",
				UseShellExecute = true,
				Verb = "open"
			});
		}

		private void textBox4_TextChanged(object sender, EventArgs e)
		{

		}

		private void button4_Click(object sender, EventArgs e)
		{
			button2.Enabled = false;
			configurationUrl = textBox4.Text;
			Debug.WriteLine(figuredata);
			Task.Run(StartDownNitro);
		}

		private void StartDownNitro()
		{
			Downloader.startDownloaderNitro(configurationUrl);
		}

		private void button3_Click(object sender, EventArgs e)
		{
			if (!Directory.Exists("downloads"))
			{
				SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}
			if (!Directory.Exists("downloads/swf/"))
			{
				SendLog("Creating \"swf\" folder...");
				Directory.CreateDirectory("downloads/swf/");
			}
			if (!Directory.Exists("downloads/nitro/"))
			{
				SendLog("Creating \"nitro\" folder...");
				Directory.CreateDirectory("downloads/nitro/");
			}
			Process.Start(new ProcessStartInfo()
			{
				FileName = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory.ToString()) + @"\downloads\",
				UseShellExecute = true,
				Verb = "open"
			});
		}
	}
}
