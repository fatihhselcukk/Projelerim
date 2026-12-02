using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormBigScreen : Form
	{
		private Image<Bgr, byte> image;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		private bool interruptLoop;

		private List<FormResult> results;

		private static List<FormResult> listNokMeasurements = new List<FormResult>();

		private Task profinetLoopTask;

		public static int counter;

		public FormBigScreen(Bitmap bmpImg, List<FormResult> results)
		{
			Location = lastPosition;
			InitializeComponent();
			if (bmpImg != null)
			{
				image = new Image<Bgr, byte>(bmpImg);
			}
			this.results = results;
		}

		private bool CheckScrapSafe(ProfinetObject obj)
		{
			Communication.ReadProfinetDB(ref obj);
			return (bool)obj.value;
		}

		private void CheckAndDisplayNOKMeasurements()
		{
			if (results == null)
			{
				return;
			}
			try
			{
				listNokMeasurements.Clear();
				foreach (FormResult result in results)
				{
					if (result.distance != null && result.distance.tolerance.result == Tolerance.enumResults.NOGO)
					{
						listNokMeasurements.Add(result);
					}
				}
				if (listNokMeasurements != null && listNokMeasurements.Count > 0)
				{
					lblNokMeasurements.Visible = true;
					lblNokMeasurements.Text = string.Join(Environment.NewLine, listNokMeasurements.Select((FormResult x) => x.Name));
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		private void panel1_MouseDown(object sender, MouseEventArgs e)
		{
			isDraggable = true;
			dragStartPoint = e.Location;
		}

		private void panel1_MouseUp(object sender, MouseEventArgs e)
		{
			isDraggable = false;
		}

		private void panel1_MouseMove(object sender, MouseEventArgs e)
		{
			if (isDraggable)
			{
				actualPoint = new Point(dragStartPoint.X - e.Location.X, dragStartPoint.Y - e.Location.Y);
				Location = new Point(Left - actualPoint.X, Top - actualPoint.Y);
				lastPosition = Location;
			}
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			if (Program.userRightsArg != 1)
			{
				MessageBox.Show("Parçayı NOK kutusuna göndermeden Ekranı Kapatmak için Yönetici Girişi Yapmalısınız !");
				return;
			}
			interruptLoop = true;
			if (profinetLoopTask != null)
			{
				profinetLoopTask.Wait(250);
			}
			else
			{
				Close();
			}
		}

		private void FormBigScreen_Load(object sender, EventArgs e)
		{
			CheckAndDisplayNOKMeasurements();
			if (Communication.plc == null)
			{
				UpdateErrorInfo.ShowOnRunInfo("Profinet Bağlantısı Mevcut Değil !", clearBeforeText: true, isFault: true);
				return;
			}
			if (!Communication.plc.IsConnected)
			{
				UpdateErrorInfo.ShowOnRunInfo("Profinet Bağlantısı Mevcut Değil !", clearBeforeText: true, isFault: true);
				return;
			}
			ProfinetObject hurda_kasa = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.nok_kasa);
			if (hurda_kasa == null)
			{
				UpdateErrorInfo.ShowOnRunInfo("Hurda Kasa Sinyali Tanımlı Değil", clearBeforeText: false, isFault: false);
				return;
			}
			profinetLoopTask = Task.Run(() =>
			{
				loop(hurda_kasa);
			});
			pBoxImage.Invoke((Action)(() =>
			{
				pBoxImage.Refresh();
			}));
			SaveImageToPath();
		}

		private void loop(ProfinetObject obj)
		{
			while (!(bool)obj.value && !interruptLoop)
			{
				Thread.Sleep(200);
			}
			Close();
		}

		private string CreateDateDir()
		{
			try
			{
				string path = DateTime.Now.ToString("yyyy-MM-dd");
				string text = Path.Combine(Config.conf.saveImagePath, path);
				if (!Directory.Exists(text))
				{
					Directory.CreateDirectory(text);
				}
				return text;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				return null;
			}
		}

		public void SaveImageToPath()
		{
			string text = CreateDateDir();
			if (!string.IsNullOrEmpty(text))
			{
				try
				{
					image.Save(text + "\\image_" + counter + ".BMP");
					counter++;
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
				}
			}
		}

		private void pBoxImage_Paint(object sender, PaintEventArgs e)
		{
			if (image != null)
			{
				e.Graphics.DrawImage(image.Resize(pBoxImage.Width, pBoxImage.Height, Inter.Linear).Bitmap, 0, 0);
				DrawNokRois(e.Graphics);
			}
		}

		private void DrawNokRois(Graphics g)
		{
			if (image == null)
			{
				return;
			}
			float scaleX = (float)pBoxImage.Width / (float)image.Width;
			float scaleY = (float)pBoxImage.Height / (float)image.Height;
			foreach (FormResult listNokMeasurement in listNokMeasurements)
			{
				if (TryGetNokRoiInfo(listNokMeasurement, out var roi, out var label, out var color))
				{
					DrawNokRoi(g, roi, label, color, scaleX, scaleY);
				}
			}
		}

		private static bool TryGetNokRoiInfo(FormResult feature, out ROI roi, out string label, out Color color)
		{
			roi = null;
			label = string.Empty;
			color = Color.Red;
			if (feature?.distance == null)
			{
				return false;
			}
			label = feature.Name + " - NOK";
			if (feature.distance.patternMatchers != null && feature.distance.patternMatchers.Length != 0)
			{
				roi = feature.distance.patternMatchers[0]?.roi;
				color = Color.Red;
				return roi != null;
			}
			if (feature.distance.dataMatrixes != null && feature.distance.dataMatrixes.Length != 0)
			{
				roi = feature.distance.dataMatrixes[0]?.roi;
				color = Color.OrangeRed;
				return roi != null;
			}
			if (feature.distance.tesseracts != null && feature.distance.tesseracts.Length != 0)
			{
				roi = feature.distance.tesseracts[0]?.roi;
				color = Color.Gold;
				return roi != null;
			}
			if (feature.distance.anomalyDetectors != null && feature.distance.anomalyDetectors.Length != 0)
			{
				roi = feature.distance.anomalyDetectors[0]?.roi;
				color = Color.DeepPink;
				return roi != null;
			}
			return false;
		}

		private static void DrawNokRoi(Graphics g, ROI roi, string label, Color color, float scaleX, float scaleY)
		{
			float num = (float)roi.getFirstPoint.X * scaleX;
			float num2 = (float)roi.getFirstPoint.Y * scaleY;
			float num3 = (float)roi.getRectWidth * scaleX;
			float num4 = roi.getRectHeight * scaleY;
			if (num3 < 1f || num4 < 1f)
			{
				return;
			}
			using (Pen pen = new Pen(color, 2f))
			{
				g.DrawRectangle(pen, num, num2, num3, num4);
			}
			using (SolidBrush brush = new SolidBrush(color))
			{
				g.DrawString(label, SystemFonts.StatusFont, brush, num, Math.Max(0f, num2 - 14f));
			}
		}
	}
}
