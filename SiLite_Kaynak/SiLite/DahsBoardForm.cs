using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using Emgu.CV.Util;
using Matrox.MatroxImagingLibrary;
using SiLite.Properties;

namespace SiLite
{
	public partial class DahsBoardForm : Form
	{
		public delegate void delegeRunOverButton(string str);

		private StartMeasurement startMeas;

		public static DahsBoardForm dashBoardForm;

		public static bool isAllMeasurementPass;

		public delegeRunOverButton runDelege;

		public GraphicModel.ModelInfo modelInfo;

		public static EnumShowResults resultScreen = EnumShowResults.tolerances;

		private PointCloudViewerForm _pointCloudViewer;

		private int scrollOffset;

		public Bitmap bmpROIGraphics;

		public Bitmap bmpAdaptiveAxis;

		public static Reference reff;

		private const int PT_RAD = 2;

		private const int PT_WID = 5;

		public static float scale = 1f;

		public List<PointF> listRoiFirstPoints;

		public List<PointF> listRoiSecondPoints;

		private int measureCount = 1;

		public static bool isReferenceisSelected;

		private bool isCorrectionActive;

		public static bool refreshDashBoardImage = false;

		private IntPtr oldImagePtr;

		public static PointF mouseLoc;

		public static float offsetX = 0f;

		public static float offsetY = 0f;

		public static float panOffsetX = 0f;

		public static float panOffsetY = 0f;

		public static float zoomScale = 1f;

		private const float scale_per_delta = 0.004166667f;

		private Point panStartLocation;

		private bool panOn;

		public formStationCounters formCounters;

		public static Process process;

		private static IPHostEntry ipHost;

		private static IPAddress ipAddr;

		private static IPEndPoint localEndPointCamera;

		private static IPEndPoint localEndPointComm;

		internal static Socket camClient;

		private static string ipAddress = "127.0.0.1";

		private static int cameraPort = 1453;

		private Image<Bgr, byte> openedImage;

		public MilAdjustForm adj;

		public DahsBoardForm()
		{
			InitializeComponent();
			dashBoardForm = this;
			runDelege = RunOverButton;
			AddResetCountersButton();
			LayoutCycleInfo();
			PolishDashboard();
			ApplyRoundedCorners();
		}

		private Button btnResetCounters;

		/// <summary>Sayaç çubuğunun sağ ucuna Toplam / Go / No Go sıfırlama düğmesi.</summary>
		/// <summary>
		/// Ana ekran görünüm düzenlemesi: sonuç çubuğu, sonuç/adım sekmeleri, referans detayları.
		/// Yalnız görünüm; davranış aynı.
		/// </summary>
		private void PolishDashboard()
		{
			pnlResult.BorderStyle = BorderStyle.None;
			ResetResultBar();

			foreach (Button b in new[] { btnShowTolerances, btnShowSteps })
			{
				b.FlatStyle = FlatStyle.Flat;
				b.FlatAppearance.BorderSize = 0;
				b.Font = new Font("Segoe UI", 10.5f, FontStyle.Regular, GraphicsUnit.Point);
				b.Cursor = Cursors.Hand;
			}
			btnShowTolerances.Text = "Ölçüm Sonuçları";
			btnShowSteps.Text = "Program Adımları";
			StyleResultTabs(resultScreen != EnumShowResults.progSteps);

			// Referans detayları: tek yazı boyutu, koyu düğmeler ve listeler
			Font body = new Font("Segoe UI", 12f, FontStyle.Regular, GraphicsUnit.Point);
			foreach (Label l in new[] { label7, label5, lblImageType, label11, label8, label6 })
				l.Font = body;
			// Yazıyı ve yan düğmeyi anahtarın dikey ortasına hizala
			var rows = new[]
			{
				Tuple.Create((Control)pBoxRefPhoto, label7, (Control)null),
				Tuple.Create((Control)btnCamLiveToggle, label5, (Control)btnGetHDR),
				Tuple.Create((Control)btnChangeRawImage, lblImageType, (Control)null),
				Tuple.Create((Control)btnSwitchLaser, label11, (Control)btnLaserAdjust),
				Tuple.Create((Control)btnBackLight, label8, (Control)null),
				Tuple.Create((Control)btnSwitchProjector, label6, (Control)null),
			};
			foreach (var r in rows)
			{
				int cy = r.Item1.Top + r.Item1.Height / 2;
				r.Item2.AutoSize = false;
				r.Item2.TextAlign = ContentAlignment.MiddleLeft;
				r.Item2.SetBounds(r.Item2.Left, cy - 13, TextRenderer.MeasureText(r.Item2.Text, body).Width + 4, 26);
				if (r.Item3 != null)
					r.Item3.Top = cy - r.Item3.Height / 2;
			}
			lblShiftX.Text = "Shift_X :";
			AddShiftZLabel();
			MoveSaveAsToIconRow();
			foreach (Button b in new[] { btnGetHDR, btnLaserAdjust })
			{
				b.UseVisualStyleBackColor = false;
				b.FlatStyle = FlatStyle.Flat;
				b.BackColor = Theme.Raised;
				b.ForeColor = Color.FromArgb(222, 226, 232);
				b.FlatAppearance.BorderColor = Theme.RaisedHigh;
				b.FlatAppearance.MouseOverBackColor = Theme.RaisedHigh;
				b.Font = new Font("Segoe UI", 9.75f, FontStyle.Regular, GraphicsUnit.Point);
				b.Cursor = Cursors.Hand;
			}
			foreach (ComboBox c in new[] { cbSelectReference, cbCameras })
			{
				c.FlatStyle = FlatStyle.Flat;
				c.BackColor = Theme.Sunken;
				c.ForeColor = Color.FromArgb(222, 226, 232);
			}
		}

		private void ApplyRoundedCorners()
		{
			Func<Control, Color?> card = Rounded.Fixed(Theme.Raised);
			Rounded.Apply(pnlCycleInfo, Rounded.Card, card);
			Rounded.Apply(pnlResult, Rounded.Card);
			Rounded.Apply(pnlMeasurements, Rounded.Card, card);
			Rounded.Apply(pnlResults, Rounded.Card, card);
			Rounded.Apply(pBoxCameraImage, Rounded.Card, card);
			Rounded.ApplyGroupBox(gBoxRefDetails, () => Theme.Raised);
			foreach (Control c in new Control[] { lblFPS, lblImageProcessingTime, lblMachineProcessTime, lblTotalGo, lblGo, lblNoGo })
				Rounded.Apply(c, Rounded.Small);
			btnResetCounters.FlatAppearance.BorderSize = 0;
			Rounded.Apply(btnResetCounters, Rounded.Small, card);
			Rounded.Apply(btnShowTolerances, Rounded.Button, null, Rounded.Corners.Left);
			Rounded.Apply(btnShowSteps, Rounded.Button, null, Rounded.Corners.Right);
			foreach (Button b in new[] { btnGetHDR, btnLaserAdjust })
			{
				b.FlatAppearance.BorderSize = 0;
				Rounded.Apply(b, Rounded.Small, Rounded.Fixed(Theme.RaisedHigh));
			}
			// Anahtarlar: çevresindeki kutu kaldırıldı, yalnız anahtar görünür (yuvarlak kutu tırtıklı duruyordu)
			foreach (Button b in new[] { btnCamLiveToggle, btnChangeRawImage, btnSwitchLaser, btnBackLight, btnSwitchProjector })
			{
				b.FlatStyle = FlatStyle.Flat;
				b.FlatAppearance.BorderSize = 0;
				b.BackColor = gBoxRefDetails.BackColor;
				b.FlatAppearance.MouseOverBackColor = Theme.Raised;
				b.FlatAppearance.MouseDownBackColor = Theme.RaisedHigh;
				b.UseVisualStyleBackColor = false;
				b.Cursor = Cursors.Hand;
			}
		}

		/// <summary>
		/// "Save As" (referansı kopyala) yazılı düğme yerine kaydet simgesi; Yenile / Düzenle / Kaydet / Sil sırasıyla
		/// referans listesinin sağına. Liste bir düğme genişliği kısalır.
		/// </summary>
		private void MoveSaveAsToIconRow()
		{
			const int step = 35;
			cbSelectReference.Width -= step;
			btnRefreshReference.Left -= step;
			btnEditReference.Left -= step;
			btnSaveAsReference.Text = "";
			// Simgenin açık mavi dolgusu şeffaf: diğer simgeler gibi düğme zemini görünsün
			Bitmap icon = new Bitmap(Resources.icons8_Save_100px);
			for (int y = 0; y < icon.Height; y++)
				for (int x = 0; x < icon.Width; x++)
				{
					Color c = icon.GetPixel(x, y);
					if (c.A > 0 && Math.Abs(c.R - 0xDF) < 14 && Math.Abs(c.G - 0xF0) < 14 && Math.Abs(c.B - 0xFE) < 14)
						icon.SetPixel(x, y, Color.Transparent);
				}
			btnSaveAsReference.BackgroundImage = icon;
			btnSaveAsReference.BackgroundImageLayout = ImageLayout.Zoom;
			btnSaveAsReference.FlatStyle = btnEditReference.FlatStyle;
			btnSaveAsReference.UseVisualStyleBackColor = btnEditReference.UseVisualStyleBackColor;
			btnSaveAsReference.SetBounds(btnEditReference.Left + step, btnEditReference.Top, btnEditReference.Width, btnEditReference.Height);
			btnSaveAsReference.Cursor = Cursors.Hand;
			// Referans seçili değilken (veya yetki yokken) soluk: Kaydet, Düzenle, Sil. Yenile hep aktif.
			DisabledLook.Attach(btnSaveAsReference);
			DisabledLook.Attach(btnEditReference);
			DisabledLook.Attach(btnDelReference);
			ToolTip tip = new ToolTip(components);
			tip.SetToolTip(btnSaveAsReference, "Farklı kaydet: seçili referansı yeni bir adla kopyalar");
			tip.SetToolTip(btnRefreshReference, "Referans listesini yenile");
			tip.SetToolTip(btnEditReference, "Seçili referansı düzenle");
			tip.SetToolTip(btnDelReference, "Seçili referansı sil");
		}

		public Label lblShiftZ;

		/// <summary>Shift_Z satırı (zValue, PLC'ye zaten gönderiliyordu). Sıra X, Y, Z, RZ; 25 px aralık, sağ kenarlar hizalı.</summary>
		private void AddShiftZLabel()
		{
			lblShiftZ = new Label
			{
				Name = "lblShiftZ",
				AutoSize = true,
				Font = lblShiftY.Font,
				ForeColor = lblShiftY.ForeColor,
				BackColor = lblShiftY.BackColor,
				TextAlign = lblShiftY.TextAlign,
				Text = "Shift_Z :"
			};
			gBoxRefDetails.Controls.Add(lblShiftZ);
			int right = lblShiftY.Right;
			Label[] rows = { lblShiftX, lblShiftY, lblShiftZ, lblShiftRZ };
			for (int i = 0; i < rows.Length; i++)
			{
				rows[i].Top = 152 + i * 25;
				rows[i].Left = right - rows[i].PreferredWidth;
			}
		}

		/// <summary>Sonuç / adım sekmeleri: seçili olan vurgu renginde, diğeri sönük.</summary>
		private void StyleResultTabs(bool tolerancesSelected)
		{
			Button on = tolerancesSelected ? btnShowTolerances : btnShowSteps;
			Button off = tolerancesSelected ? btnShowSteps : btnShowTolerances;
			on.BackColor = Theme.Accent;
			on.ForeColor = Color.White;
			on.FlatAppearance.MouseOverBackColor = Theme.Accent;
			off.BackColor = Theme.Raised;
			off.ForeColor = Theme.MutedText;
			off.FlatAppearance.MouseOverBackColor = Theme.RaisedHigh;
		}

		/// <summary>
		/// Sayaç çubuğu: tüm değer kutuları aynı yazı tipinde (Segoe UI 15.75), başlıklar Segoe UI 14.25.
		/// Toplam / Go / No Go kutuları 999999'u sığdıracak genişlikte. Gruplar arası boşluk panele göre dağıtılır.
		/// </summary>
		private void LayoutCycleInfo()
		{
			Font valueFont = new Font("Segoe UI", 15.75f, FontStyle.Regular, GraphicsUnit.Point);
			Font captionFont = new Font("Segoe UI", 14.25f, FontStyle.Regular, GraphicsUnit.Point);
			Label[] values = { lblFPS, lblImageProcessingTime, lblMachineProcessTime, lblTotalGo, lblGo, lblNoGo };
			foreach (Label v in values)
			{
				v.Font = valueFont;
				v.AutoSize = false;
				v.TextAlign = ContentAlignment.MiddleCenter;
				v.Padding = Padding.Empty;
			}
			Label[] captions = { label4, label12, lblTotal, lblTotalGOghg, label1 };
			foreach (Label c in captions)
			{
				c.Font = captionFont;
				c.AutoSize = false;
				c.TextAlign = ContentAlignment.MiddleRight;
			}

			const int top = 16, h = 34, gap = 4, margin = 8;
			TextFormatFlags flags = TextFormatFlags.NoPadding | TextFormatFlags.SingleLine;
			Func<string, int> valueW = s => TextRenderer.MeasureText(s, valueFont, Size.Empty, flags).Width + 10;
			Func<Label, int> captionW = c => TextRenderer.MeasureText(c.Text, captionFont, Size.Empty, flags).Width
				+ (c.Image != null ? c.Image.Width + 2 : 0) + 2;

			int counterW = valueW("999999");
			// Sırayla: [kontrol, genişlik, ardından boşluk]; -1 = grup arası (kalan alan eşit dağıtılır)
			var items = new List<Tuple<Control, int, int>>
			{
				Tuple.Create((Control)label4, captionW(label4), gap),
				Tuple.Create((Control)lblFPS, valueW("000"), -1),
				Tuple.Create((Control)label12, captionW(label12), gap),
				Tuple.Create((Control)lblImageProcessingTime, valueW("00.00"), 3),
				Tuple.Create((Control)lblMachineProcessTime, valueW("00.00"), 1),
				Tuple.Create((Control)label10, TextRenderer.MeasureText(label10.Text, label10.Font).Width + 2, -1),
				Tuple.Create((Control)lblTotal, captionW(lblTotal), gap),
				Tuple.Create((Control)lblTotalGo, counterW, -1),
				Tuple.Create((Control)lblTotalGOghg, captionW(lblTotalGOghg), gap),
				Tuple.Create((Control)lblGo, counterW, -1),
				Tuple.Create((Control)label1, captionW(label1), gap),
				Tuple.Create((Control)lblNoGo, counterW, gap + 2),
				Tuple.Create((Control)btnResetCounters, 34, 0),
			};
			int fixedW = margin * 2, groups = 0;
			foreach (var it in items)
			{
				fixedW += it.Item2 + Math.Max(0, it.Item3);
				if (it.Item3 < 0) groups++;
			}
			int groupGap = Math.Max(4, (pnlCycleInfo.ClientSize.Width - fixedW) / groups);
			int x = margin;
			foreach (var it in items)
			{
				it.Item1.SetBounds(x, top, it.Item2, h);
				x += it.Item2 + (it.Item3 < 0 ? groupGap : it.Item3);
			}
		}

		private void AddResetCountersButton()
		{
			btnResetCounters = new Button();
			btnResetCounters.Name = "btnResetCounters";
			btnResetCounters.FlatStyle = FlatStyle.Flat;
			btnResetCounters.FlatAppearance.BorderColor = Theme.Raised;
			btnResetCounters.FlatAppearance.MouseOverBackColor = Theme.RaisedHigh;
			btnResetCounters.BackColor = Color.FromArgb(25, 25, 25);
			btnResetCounters.ForeColor = SystemColors.ButtonFace;
			// Simge yazı karakteriyle değil çizimle: her zaman tam ortada
			btnResetCounters.Text = "";
			btnResetCounters.Paint += btnResetCounters_Paint;
			btnResetCounters.Location = new Point(1190, 17);
			btnResetCounters.Size = new Size(34, 34);
			btnResetCounters.TabStop = false;
			btnResetCounters.Cursor = Cursors.Hand;
			btnResetCounters.Click += btnResetCounters_Click;
			new ToolTip(components).SetToolTip(btnResetCounters, "Sayaçları sıfırla (Toplam / Go / No Go)");
			pnlCycleInfo.Controls.Add(btnResetCounters);
			btnResetCounters.BringToFront();
		}

		/// <summary>Düğmenin ortasına saat yönünün tersine dairesel ok (sıfırla) çizer.</summary>
		private void btnResetCounters_Paint(object sender, PaintEventArgs e)
		{
			Button button = (Button)sender;
			Graphics g = e.Graphics;
			g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
			const float r = 8f;
			// Ok ucu sağa taştığı için daire 2 px sola: simge görsel olarak ortada durur
			float cx = button.ClientSize.Width / 2f - 2f;
			float cy = button.ClientSize.Height / 2f;
			Color color = button.Enabled ? SystemColors.ButtonFace : Color.Gray;
			using (Pen pen = new Pen(color, 2.2f))
			using (SolidBrush brush = new SolidBrush(color))
			{
				// Yay: sağ üstte 60 derecelik boşluk; -60°'den saat yönünün tersine 0°'ye (sağ orta) gider
				g.DrawArc(pen, cx - r, cy - r, r * 2f, r * 2f, -60f, -300f);
				// Ok ucu yayın bittiği sağ ortada, yukarı (boşluğa) bakar
				float ex = cx + r;
				float ey = cy;
				PointF[] head = new PointF[3]
				{
					new PointF(ex, ey - 5f),
					new PointF(ex - 4.5f, ey + 1.5f),
					new PointF(ex + 4.5f, ey + 1.5f)
				};
				g.FillPolygon(brush, head);
			}
		}

		private void btnResetCounters_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Toplam, Go ve No Go sayaçları sıfırlansın mı?", "Sayaçları Sıfırla", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
			{
				return;
			}
			StartMeasurement.totalMeasuredReference = 0;
			StartMeasurement.totalGoReference = 0;
			StartMeasurement.totalNoGoReference = 0;
			lblTotalGo.Text = "0";
			lblGo.Text = "0";
			lblNoGo.Text = "0";
			UpdateErrorInfo.ShowOnRunInfo("Sayaçlar sıfırlandı.");
		}

		private void DahsBoardForm_Load(object sender, EventArgs e)
		{
			cbSelectReference.Items.Clear();
			startMeas = new StartMeasurement();
			if (Devices.dev.listPiCameras == null || Devices.dev.listPiCameras.Count == 0)
			{
				pBoxCameraImage.Image = Resources.NoSignal;
			}
			else
			{
				scale = (float)pBoxCameraImage.Width / (float)Devices.dev.listPiCameras[0].width;
			}
			if (RefDatabase.dataBase.listReferences.Count > 0)
			{
				foreach (Reference listReference in RefDatabase.dataBase.listReferences)
				{
					if (listReference.referenceName != null)
					{
						cbSelectReference.Items.Add(listReference.referenceName);
					}
				}
			}
			resultScreen = EnumShowResults.tolerances;
			pnlResults.SendToBack();
			pBoxCameraImage.MouseWheel += PBoxCameraImage_MouseWheel;
			KeyPreview = true;
			if (formCounters == null)
			{
				formCounters = new formStationCounters();
			}
			formCounters.ShowInTaskbar = false;
			formCounters.Location = new Point(lblTotal.Left + (lblTotal.Right - lblTotal.Left) / 2 - formCounters.Width / 2 + Form1.form1.Left, lblTotal.Bottom + 190);
			pnlResults.MouseWheel += PnlResults_MouseWheel;
			pnlMeasurements.MouseWheel += PnlMeasurements_MouseWheel;
			SelectZeroIndexReference();
			RefreshSelectedReference();
			SetCameraSize();
		}

		private void SetCameraSize()
		{
			cbCameras.Items.Clear();
			// USB (The Imaging Source) kameralar
			foreach (Camera cam in StartMeasurement.listCameras)
			{
				cbCameras.Items.Add(cam.camInfo.name);
			}
			// Bağlı ilk USB kamerayı seç (seçim değişince SelectedCamera atanır)
			Camera online = StartMeasurement.listCameras.Find(x => x.isCameraOnline);
			if (online != null && StartMeasurement.SelectedCamera == null)
			{
				cbCameras.SelectedItem = online.camInfo.name;
			}
			if (Devices.dev.listScanners != null)
			{
				for (int i = 0; i < Devices.dev.listScanners.Count; i++)
				{
					cbCameras.Items.Add(Devices.dev.listScanners[i].Name);
				}
			}
			if (Devices.dev.listPiCameras != null)
			{
				for (int j = 0; j < Devices.dev.listPiCameras.Count; j++)
				{
					cbCameras.Items.Add(Devices.dev.listPiCameras[j].Name);
				}
			}
		}

		private void SelectZeroIndexReference()
		{
			if (Config.conf.autoLoadRef && RefDatabase.dataBase != null)
			{
				int num = RefDatabase.dataBase.listReferences.FindIndex((Reference x) => x.indexNumber == "0");
				if (num != -1)
				{
					ChangeReferenceByIndex(num);
				}
				else
				{
					UpdateErrorInfo.ShowOnRunInfo("0 nolu index programı bulunamadı !", clearBeforeText: false, isFault: false);
				}
			}
		}

		private void PnlResults_MouseWheel(object sender, MouseEventArgs e)
		{
			if (StartMeasurement.panelProgVerticalOffset < pnlResults.Height)
			{
				return;
			}
			Point pt = PointToClient(Cursor.Position);
			if (!pnlResults.ClientRectangle.Contains(pt))
			{
				return;
			}
			int num = pnlResults.Height / 45;
			int val = (pnlResults.Controls.Count - num) * 45;
			if (e.Delta > 0)
			{
				scrollOffset = Math.Max(scrollOffset - 45, 0);
			}
			else if (e.Delta < 0)
			{
				scrollOffset = Math.Min(scrollOffset + 45, val);
			}
			foreach (Control control in pnlResults.Controls)
			{
				int top = control.Top - e.Delta / 3;
				control.Top = top;
			}
		}

		private void PnlMeasurements_MouseWheel(object sender, MouseEventArgs e)
		{
			if (StartMeasurement.panelMeasVerticalOffset < pnlMeasurements.Height)
			{
				return;
			}
			Point pt = PointToClient(Cursor.Position);
			if (!pnlMeasurements.ClientRectangle.Contains(pt))
			{
				return;
			}
			int num = pnlMeasurements.Height / 45;
			int val = (pnlMeasurements.Controls.Count - num) * 45;
			if (e.Delta > 0)
			{
				scrollOffset = Math.Max(scrollOffset - 45, 0);
			}
			else if (e.Delta < 0)
			{
				scrollOffset = Math.Min(scrollOffset + 45, val);
			}
			foreach (Control control in pnlMeasurements.Controls)
			{
				int top = control.Top - e.Delta / 3;
				control.Top = top;
			}
		}

		public void UpdateResultBar()
		{
			if (StartMeasurement.partNotFound)
				SetResultBar("PART NOT FOUND", ResultKind.NotFound);
			else if (isAllMeasurementPass)
				SetResultBar("GO", ResultKind.Go);
			else
				SetResultBar("NO GO", ResultKind.NoGo);
		}

		public void ResetResultBar()
		{
			SetResultBar("Ölçüm bekleniyor", ResultKind.Idle);
		}

		public enum ResultKind { Idle, Go, NoGo, NotFound }

		/// <summary>Sonuç çubuğu: bekleme koyu kart + soluk yazı; GO yeşil, NO GO kırmızı, parça yok sarı.</summary>
		public void SetResultBar(string text, ResultKind kind)
		{
			if (pnlResult.InvokeRequired)
			{
				pnlResult.BeginInvoke((MethodInvoker)(() => SetResultBar(text, kind)));
				return;
			}
			Color back, fore;
			float size = 30f;
			FontStyle style = FontStyle.Bold;
			switch (kind)
			{
				case ResultKind.Go: back = Color.FromArgb(38, 160, 90); fore = Color.White; break;
				case ResultKind.NoGo: back = Color.FromArgb(214, 58, 58); fore = Color.White; break;
				case ResultKind.NotFound: back = Color.FromArgb(232, 172, 40); fore = Color.FromArgb(30, 30, 30); break;
				default: back = Theme.Surface; fore = Theme.MutedText; size = 18f; style = FontStyle.Regular; break;
			}
			pnlResult.BackColor = back;
			lblTotalResult.ForeColor = fore;
			if (lblTotalResult.Font.Size != size || lblTotalResult.Font.Style != style)
				lblTotalResult.Font = new Font("Segoe UI", size, style, GraphicsUnit.Point);
			lblTotalResult.Text = text;
		}

		public static MemoryStream SerializeToStream(object o)
		{
			MemoryStream memoryStream = new MemoryStream();
			((IFormatter)new BinaryFormatter()).Serialize((Stream)memoryStream, o);
			return memoryStream;
		}

		public static object DeserializeFromStream(MemoryStream stream)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			stream.Seek(0L, SeekOrigin.Begin);
			return ((IFormatter)binaryFormatter).Deserialize((Stream)stream);
		}

		private void cbSelectReference_SelectedIndexChanged(object sender, EventArgs e)
		{
			Form1.form1?.UpdateVerificationButtonEnabled();
			string selectedRefName = cbSelectReference.SelectedItem?.ToString();
			if (!string.IsNullOrEmpty(selectedRefName) && !string.Equals(StartMeasurement.lastReferenceName, selectedRefName, StringComparison.Ordinal))
			{
				StartMeasurement.lastReferenceName = selectedRefName;
				StartMeasurement.ActivateVerification("PROGRAM DEĞİŞTİ (" + selectedRefName + "): DOĞRULAMA AKTİF. ÖNCE HATALI (NOK) PARÇAYI ÖLÇÜN.");
			}
			if (cbSelectReference.SelectedItem == null)
			{
				return;
			}
			reff = RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceName == cbSelectReference.SelectedItem.ToString());
			if (reff != null)
			{
				lblCreatedDate.Text = reff.createdDate;
				lblEditedDate.Text = reff.editedDate;
				lblFeatureCount.Text = reff.featureCount.ToString();
				if (reff.modelInfo != null)
				{
					GraphicModel.graphicModel.modelInfo = reff.modelInfo;
					modelInfo = reff.modelInfo;
				}
				ClearReferenceFeatureUi();
				StartMeasurement.panelProgVerticalOffset = 1;
				StartMeasurement.panelMeasVerticalOffset = 1;
				StartMeasurement.startMeasurement.CreateFormFeatures(reff.listFeatures.ToList());
				// Programın kullandığı kameralardan bağlı olmayan varsa hata bu programın adıyla yazılır
				ReferenceCameraCheck.Run(reff);
				if (reff.referenceBitmap != null)
				{
					pBoxRefPhoto.SizeMode = PictureBoxSizeMode.Zoom;
					pBoxRefPhoto.Image = reff.referenceBitmap;
					pBoxRefPhoto.Refresh();
				}
				isReferenceisSelected = true;
				if (bmpROIGraphics != null)
				{
					bmpROIGraphics.Dispose();
				}
				bmpROIGraphics = new Bitmap(pBoxCameraImage.Width, pBoxCameraImage.Height);
				if (Program.userRightsArg != 0)
				{
					btnEditReference.Enabled = true;
					btnDelReference.Enabled = true;
					btnSaveAsReference.Enabled = true;
				}
			}
		}

		private void ChangeReferenceByIndex(int index)
		{
			ClearReferenceFeatureUi();
			reff = RefDatabase.dataBase.listReferences[index];
			if (reff != null)
			{
				cbSelectReference.SelectedItem = RefDatabase.dataBase.listReferences[index].referenceName;
				lblCreatedDate.Text = reff.createdDate;
				lblEditedDate.Text = reff.editedDate;
				lblFeatureCount.Text = reff.featureCount.ToString();
				if (reff.modelInfo != null)
				{
					GraphicModel.graphicModel.modelInfo = reff.modelInfo;
					modelInfo = reff.modelInfo;
				}
				StartMeasurement.panelProgVerticalOffset = 1;
				StartMeasurement.panelMeasVerticalOffset = 1;
				StartMeasurement.startMeasurement.CreateFormFeatures(reff.listFeatures.ToList());
				if (reff.referenceBitmap != null)
				{
					pBoxRefPhoto.SizeMode = PictureBoxSizeMode.Zoom;
					pBoxRefPhoto.Image = reff.referenceBitmap;
					pBoxRefPhoto.Refresh();
				}
				isReferenceisSelected = true;
				if (bmpROIGraphics != null)
				{
					bmpROIGraphics.Dispose();
				}
				bmpROIGraphics = new Bitmap(pBoxCameraImage.Width, pBoxCameraImage.Height);
				btnEditReference.Enabled = true;
				btnDelReference.Enabled = true;
				btnSaveAsReference.Enabled = true;
			}
		}

		private void copyControl(Control sourceControl, Control targetControl)
		{
			if (sourceControl.GetType() != targetControl.GetType())
			{
				throw new Exception("Incorrect control types");
			}
			PropertyInfo[] properties = sourceControl.GetType().GetProperties();
			foreach (PropertyInfo propertyInfo in properties)
			{
				object value = propertyInfo.GetValue(sourceControl, null);
				if (propertyInfo.GetSetMethod(nonPublic: true) != null)
				{
					propertyInfo.SetValue(targetControl, value, null);
				}
			}
		}

		public void PanelReset(ref Panel panel)
		{
			try
			{
				int num = panel.Width;
				int num2 = panel.Height;
				Point location = panel.Location;
				panel.Dispose();
				panel = new Panel();
				Controls.Add(panel);
				panel.Width = num;
				panel.Height = num2;
				panel.Location = location;
				panel.BorderStyle = BorderStyle.FixedSingle;
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		public void CallMeasProgram(string RefID)
		{
			try
			{
				foreach (FormResult control in pnlResults.Controls)
				{
					control.Close();
				}
				foreach (FormResult control2 in pnlMeasurements.Controls)
				{
					control2.Close();
				}
				if (Form1.form1.pnlMain.Controls.Count > 0)
				{
					foreach (Control cntrl in Form1.form1.pnlMain.Controls)
					{
						cntrl.Invoke((MethodInvoker)(() =>
						{
							cntrl.Visible = false;
						}));
					}
				}
				foreach (Button control3 in Form1.form1.pnlMenu.Controls)
				{
					control3.FlatStyle = FlatStyle.Popup;
				}
				if (Form1.form1.dashBoardForm == null)
				{
					Form1.form1.dashBoardForm = new DahsBoardForm();
					Form1.form1.dashBoardForm.TopLevel = false;
					Form1.form1.pnlMain.Invoke((MethodInvoker)(() =>
					{
						Form1.form1.pnlMain.Controls.Add(dashBoardForm);
					}));
					Form1.form1.dashBoardForm.Location = new Point(0, 0);
					Form1.form1.dashBoardForm.Invoke((MethodInvoker)(() =>
					{
						Form1.form1.dashBoardForm.Show();
					}));
				}
				else
				{
					dashBoardForm.Invoke((MethodInvoker)(() =>
					{
						dashBoardForm.Visible = true;
					}));
				}
				Form1.form1.btnDashBoard.FlatStyle = FlatStyle.Flat;
				StartMeasurement.isNewReferenceAdding = false;
				Form1.isNewReferenceVisible = false;
				Form1.isDashBoardVisible = true;
				RefDatabase.dataBase.ReadReferences();
				ResetResultBar();
				StartMeasurement.totalMeasuredReference = 0;
				StartMeasurement.totalGoReference = 0;
				StartMeasurement.totalNoGoReference = 0;
				lblTotalGo.Text = StartMeasurement.totalMeasuredReference.ToString();
				lblGo.Text = StartMeasurement.totalGoReference.ToString();
				lblNoGo.Text = StartMeasurement.totalNoGoReference.ToString();
				if (StartMeasurement.SelectedCamera != null)
				{
					scale = (float)pBoxCameraImage.Width / (float)StartMeasurement.SelectedCamera.camInfo.width;
				}
				reff = RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceID == RefID);
				if (reff != null)
				{
					cbSelectReference.SelectedItem = reff.referenceName;
					lblCreatedDate.Text = reff.createdDate;
					lblEditedDate.Text = reff.editedDate;
					lblFeatureCount.Text = reff.featureCount.ToString();
					ClearReferenceFeatureUi();
					StartMeasurement.panelProgVerticalOffset = 1;
					StartMeasurement.panelMeasVerticalOffset = 1;
					StartMeasurement.startMeasurement.CreateFormFeatures(reff.listFeatures.ToList());
					if (reff.referenceBitmap != null)
					{
						pBoxRefPhoto.SizeMode = PictureBoxSizeMode.Zoom;
						pBoxRefPhoto.Image = reff.referenceBitmap;
						pBoxRefPhoto.Refresh();
					}
					isReferenceisSelected = true;
					if (bmpROIGraphics != null)
					{
						bmpROIGraphics.Dispose();
					}
					bmpROIGraphics = new Bitmap(pBoxCameraImage.Width, pBoxCameraImage.Height);
				}
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
			}
		}

		public void RunOverButton(string data)
		{
			if (reff == null)
			{
				UpdateErrorInfo.ShowOnRunInfo("Lütfen Referans Program Seçiniz !", clearBeforeText: false, isFault: false);
			}
		}

		private void btnDeleteReference_Click(object sender, EventArgs e)
		{
			if (Program.userRightsArg == 1)
			{
				if (MessageBox.Show("SEÇİLİ REFERANSI SİLMEK İSTEDİĞİNİZDEN EMİNMİSİNİZ ?", "UYARI", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
				{
					return;
				}
				RefDatabase.dataBase.RemoveReference(reff);
				RefDatabase.dataBase.listReferences.Clear();
				cbSelectReference.Items.Clear();
				RefDatabase.dataBase.ReadReferences();
				if (RefDatabase.dataBase.listReferences.Count <= 0)
				{
					return;
				}
				{
					foreach (Reference listReference in RefDatabase.dataBase.listReferences)
					{
						cbSelectReference.Items.Add(listReference.referenceName);
					}
					return;
				}
			}
			MessageBox.Show("Program düzenleyebilmek için Admin Yetkilerine sahip olmalısınız !", "SİSTEM UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		private void btnCorrect_Click(object sender, EventArgs e)
		{
			if (Program.userRightsArg == 1)
			{
				if (cbSelectReference.SelectedItem != null)
				{
					if (dashBoardForm != null)
					{
						dashBoardForm.cbSelectReference.Enabled = true;
					}
					PassToEditRefProgramming();
				}
			}
			else
			{
				MessageBox.Show("Program düzenleyebilmek için Admin Yetkilerine sahip olmalısınız !", "SİSTEM UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		public void PassToNewRefProgramming(string referenceName, int referenceID, int PersonalID)
		{
			try
			{
				if (Form1.form1.pnlMain.Controls.Count > 0)
				{
					foreach (Control cntrl in Form1.form1.pnlMain.Controls)
					{
						cntrl.Invoke((MethodInvoker)(() =>
						{
							cntrl.Visible = false;
						}));
					}
				}
				foreach (Button control in Form1.form1.pnlMenu.Controls)
				{
					control.FlatStyle = FlatStyle.Popup;
				}
				if (Form1.form1.newReferenceForm == null)
				{
					Form1.form1.newReferenceForm = new NewReferenceForm();
					Form1.form1.newReferenceForm.TopLevel = false;
					Form1.form1.pnlMain.Invoke((MethodInvoker)(() =>
					{
						Form1.form1.pnlMain.Controls.Add(Form1.form1.newReferenceForm);
					}));
					Form1.form1.newReferenceForm.Location = new Point(0, 0);
					Form1.form1.newReferenceForm.Invoke((MethodInvoker)(() =>
					{
						Form1.form1.newReferenceForm.Show();
					}));
				}
				else
				{
					Form1.form1.newReferenceForm.Invoke((MethodInvoker)(() =>
					{
						Form1.form1.newReferenceForm.Visible = true;
					}));
				}
				Form1.form1.btnNew.FlatStyle = FlatStyle.Flat;
				StartMeasurement.isNewReferenceAdding = true;
				Form1.isNewReferenceVisible = true;
				Form1.isDashBoardVisible = false;
				NewReferenceForm.newReferenceForm.tbReferenceName.Invoke((MethodInvoker)(() =>
				{
					NewReferenceForm.newReferenceForm.tbReferenceName.Text = referenceName;
				}));
				NewReferenceForm.newReferenceForm.tbRefID.Invoke((MethodInvoker)(() =>
				{
					NewReferenceForm.newReferenceForm.tbRefID.Text = referenceID.ToString();
				}));
				NewReferenceForm.newReferenceForm.tbReferenceName.Invoke((MethodInvoker)(() =>
				{
					NewReferenceForm.newReferenceForm.tbReferenceName.ReadOnly = true;
				}));
				NewReferenceForm.newReferenceForm.tbRefID.Invoke((MethodInvoker)(() =>
				{
					NewReferenceForm.newReferenceForm.tbRefID.ReadOnly = true;
				}));
				NewReferenceForm.newReferenceForm.reff = new Reference();
				NewReferenceForm.newReferenceForm.reff.referenceName = referenceName;
				NewReferenceForm.newReferenceForm.reff.referenceID = referenceID.ToString();
				NewReferenceForm.newReferenceForm.reff.personalID = PersonalID;
				NewReferenceForm.newReferenceForm.pnlMetrology.Enabled = false;
				NewReferenceForm.newReferenceForm.ClearProgramStepForms();
				NewReferenceForm.newReferenceForm.btnSaveReference.Invoke((MethodInvoker)(() =>
				{
					NewReferenceForm.newReferenceForm.btnSaveReference.Text = "<< DataBase'e Ekle >>";
				}));
				Task.Run(() =>
				{
					NewReferenceForm.newReferenceForm.UpdateImage4NewReference();
				});
			}
			catch (Exception)
			{
			}
		}

		public void PassToEditRefProgramming(bool isChild = false)
		{
			if (Form1.form1.pnlMain.Controls.Count > 0)
			{
				foreach (Control control in Form1.form1.pnlMain.Controls)
				{
					control.Visible = false;
				}
			}
			foreach (Button control2 in Form1.form1.pnlMenu.Controls)
			{
				control2.FlatStyle = FlatStyle.Popup;
			}
			if (NewReferenceForm.newReferenceForm == null)
			{
				NewReferenceForm.newReferenceForm = new NewReferenceForm();
				NewReferenceForm.newReferenceForm.TopLevel = false;
				Form1.form1.pnlMain.Controls.Add(NewReferenceForm.newReferenceForm);
				NewReferenceForm.newReferenceForm.Location = new Point(0, 0);
				NewReferenceForm.newReferenceForm.Show();
			}
			else
			{
				NewReferenceForm.newReferenceForm.Visible = true;
			}
			Form1.form1.btnNew.FlatStyle = FlatStyle.Flat;
			StartMeasurement.isNewReferenceAdding = true;
			Form1.isNewReferenceVisible = true;
			Form1.isDashBoardVisible = false;
			if (reff == null)
			{
				return;
			}
			NewReferenceForm.newReferenceForm.tbIndexNumber.Text = reff.indexNumber;
			NewReferenceForm.newReferenceForm.tbReferenceName.Text = reff.referenceName;
			NewReferenceForm.newReferenceForm.tbRefID.Text = reff.referenceID;
			NewReferenceForm.newReferenceForm.cbIsChild.Checked = reff.isChildReference;
			NewReferenceForm.newReferenceForm.tbIndexNumber.Text = reff.indexNumber;
			NewReferenceForm.newReferenceForm.tbReferenceName.ReadOnly = true;
			NewReferenceForm.newReferenceForm.tbRefID.ReadOnly = true;
			NewReferenceForm.newReferenceForm.btnSaveReference.Text = "<< Değişiklikleri Databas'e Kaydet >> ";
			CreateProgrammingFeatures(reff.listFeatures);
			NewReferenceForm.newReferenceForm.pnlProg.VerticalScroll.Value = NewReferenceForm.newReferenceForm.pnlProg.VerticalScroll.Maximum;
			NewReferenceForm.newReferenceForm.pnlMetrology.Enabled = true;
			NewReferenceForm.newReferenceForm.isRectangleMarking = false;
			NewReferenceForm.newReferenceForm.isSphereMarking = false;
			Measure.isCircleMarkerCreated = false;
			int num = 0;
			foreach (ROI listRoi in reff.ListRois)
			{
				if (num < int.Parse(listRoi.getRoiID))
				{
					num = int.Parse(listRoi.getRoiID);
				}
			}
			ROI.Counter = num + 1;
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.position) != null)
			{
				NewReferenceForm.CounterFormPosition = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.position).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.model_finder) != null)
			{
				NewReferenceForm.CounterFormModelFinder = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.model_finder).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.blob_finder) != null)
			{
				NewReferenceForm.CounterFormBlobFinder = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.blob_finder).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.data_matrix) != null)
			{
				NewReferenceForm.CounterFormDataMatrix = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.data_matrix).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.printOut) != null)
			{
				NewReferenceForm.CounterFormPrintOut = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.printOut).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.triggerAll) != null)
			{
				NewReferenceForm.CounterFormTriggerAll = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.triggerAll).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.data_ocr) != null)
			{
				NewReferenceForm.CounterFormDataOCR = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.data_ocr).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.data_export) != null)
			{
				NewReferenceForm.CounterFormDataExport = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.data_export).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.laser_profiler) != null)
			{
				NewReferenceForm.CounterFormLaserProfiler = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.laser_profiler).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.stereo_triangulation) != null)
			{
				NewReferenceForm.CounterFormStereoTriangulation = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.stereo_triangulation).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.anomaly_detector) != null)
			{
				NewReferenceForm.CounterFormAnomaly = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.anomaly_detector).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.pattern_matcher) != null)
			{
				NewReferenceForm.CounterFormPatternMatcher = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.pattern_matcher).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.scan_3d) != null)
			{
				NewReferenceForm.CounterFormScan3D = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.scan_3d).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.cmd) != null)
			{
				NewReferenceForm.CounterFormCMD = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.cmd).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.pnts_segment) != null)
			{
				NewReferenceForm.CounterFormPntsSegment = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.pnts_segment).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.Wait) != null)
			{
				NewReferenceForm.CounterFormWait = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.Wait).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.plane3d) != null)
			{
				NewReferenceForm.CounterFormPlane = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.plane3d).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.leveling) != null)
			{
				NewReferenceForm.CounterFormLeveling = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.leveling).Max((Feature y) => y.index) + 1;
			}
			if (reff.listFeatures.FirstOrDefault((Feature x) => x.Type == FeatureType.Measurement) != null)
			{
				NewReferenceForm.CounterFormMeasurement = reff.listFeatures.FindAll((Feature x) => x.Type == FeatureType.Measurement).Max((Feature y) => y.index) + 1;
			}
		}

		public void PassToEditRefProgrammingOverSQL(int malzemeID, int PersonalID)
		{
			if (Form1.form1.pnlMain.Controls.Count > 0)
			{
				foreach (Control cntrl in Form1.form1.pnlMain.Controls)
				{
					cntrl.Invoke((MethodInvoker)(() =>
					{
						cntrl.Visible = false;
					}));
				}
			}
			foreach (Button control in Form1.form1.pnlMenu.Controls)
			{
				control.FlatStyle = FlatStyle.Popup;
			}
			if (Form1.form1.newReferenceForm == null)
			{
				Form1.form1.newReferenceForm = new NewReferenceForm();
				Form1.form1.newReferenceForm.TopLevel = false;
				Form1.form1.pnlMain.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.pnlMain.Controls.Add(Form1.form1.newReferenceForm);
				}));
				Form1.form1.newReferenceForm.Location = new Point(0, 0);
				Form1.form1.newReferenceForm.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.newReferenceForm.Show();
				}));
			}
			else
			{
				Form1.form1.newReferenceForm.Invoke((MethodInvoker)(() =>
				{
					Form1.form1.newReferenceForm.Visible = true;
				}));
			}
			Form1.form1.btnNew.FlatStyle = FlatStyle.Flat;
			StartMeasurement.isNewReferenceAdding = true;
			Form1.isNewReferenceVisible = true;
			Form1.isDashBoardVisible = false;
			RefDatabase.dataBase.ReadReferences();
			reff = RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceID == malzemeID.ToString());
			if (reff == null)
			{
				return;
			}
			NewReferenceForm.newReferenceForm.tbReferenceName.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.tbReferenceName.Text = reff.referenceName;
			}));
			NewReferenceForm.newReferenceForm.tbRefID.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.tbRefID.Text = reff.referenceID;
			}));
			NewReferenceForm.newReferenceForm.tbReferenceName.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.tbReferenceName.ReadOnly = true;
			}));
			NewReferenceForm.newReferenceForm.tbRefID.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.tbRefID.ReadOnly = true;
			}));
			NewReferenceForm.newReferenceForm.btnSaveReference.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.btnSaveReference.Text = "<< Değişiklikleri Databas'e Kaydet >> ";
			}));
			CreateProgrammingFeatures(reff.listFeatures);
			NewReferenceForm.newReferenceForm.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.pnlMetrology.Enabled = true;
				NewReferenceForm.newReferenceForm.isRectangleMarking = false;
				NewReferenceForm.newReferenceForm.isSphereMarking = false;
			}));
			Measure.isCircleMarkerCreated = false;
			int num = 0;
			foreach (ROI listRoi in reff.ListRois)
			{
				if (num < int.Parse(listRoi.getRoiID))
				{
					num = int.Parse(listRoi.getRoiID);
				}
			}
			ROI.Counter = num + 1;
			Task.Run(() =>
			{
				NewReferenceForm.newReferenceForm.UpdateImage4NewReference();
			});
			try
			{
				NewReferenceForm.dtToleranceTable = funcs._dtDoldur(funcs._queryOlcuKontrolList(malzemeID));
			}
			catch (Exception ex)
			{
				Exception ex2 = ex;
				Exception ex3 = ex2;
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: false, isFault: false);
				});
			}
		}

		public void CreateProgrammingFeatures(List<Feature> listFeatures)
		{
			if (NewReferenceForm.newReferenceForm.pnlProg.InvokeRequired)
			{
				NewReferenceForm.newReferenceForm.pnlProg.Invoke((MethodInvoker)(() =>
				{
					NewReferenceForm.newReferenceForm.ClearProgramStepForms();
				}));
			}
			else
			{
				NewReferenceForm.newReferenceForm.ClearProgramStepForms();
			}
			if (reff != null)
			{
				NewReferenceForm.newReferenceForm.reff = reff;
			}
			foreach (Feature listFeature in listFeatures)
			{
				switch (listFeature.Type)
				{
				case FeatureType.position:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPosition)listFeature);
					break;
				case FeatureType.model_finder:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormModel)listFeature);
					break;
				case FeatureType.blob_finder:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormBlob)listFeature);
					break;
				case FeatureType.data_matrix:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormDataMatrix)listFeature);
					break;
				case FeatureType.printOut:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPrintOut)listFeature);
					break;
				case FeatureType.triggerAll:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormTriggerAll)listFeature);
					break;
				case FeatureType.data_ocr:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormDataOCR)listFeature);
					break;
				case FeatureType.laser_profiler:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormLaserProfiler)listFeature);
					break;
				case FeatureType.stereo_triangulation:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormStereoTriangulation)listFeature);
					break;
				case FeatureType.anomaly_detector:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormAnomaly)listFeature);
					break;
				case FeatureType.pattern_matcher:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPattern)listFeature);
					break;
				case FeatureType.cmd:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormCMD)listFeature);
					break;
				case FeatureType.pnts_segment:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPointsToRegression)listFeature);
					break;
				case FeatureType.intersection:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormIntersection)listFeature);
					break;
				case FeatureType.Measurement:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormMeas)listFeature);
					break;
				case FeatureType.Wait:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormWait)listFeature);
					break;
				case FeatureType.plane3d:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPlane)listFeature);
					break;
				case FeatureType.leveling:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormCreateLeveling)listFeature);
					break;
				case FeatureType.data_export:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormDataExport)listFeature);
					break;
				case FeatureType.save_image:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormSaveImage)listFeature);
					break;
				case FeatureType.scan_3d:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormScan3D)listFeature);
					break;
				}
			}
		}

		private void tmrFrameCounter_Tick(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera == null || !StartMeasurement.SelectedCamera.isCameraOnline)
			{
				return;
			}
			if (lblFPS.InvokeRequired)
			{
				lblFPS.Invoke((MethodInvoker)(() =>
				{
					lblFPS.Text = StartMeasurement.SelectedCamera.getLiveFps.ToString();
				}));
			}
			else
			{
				lblFPS.Text = StartMeasurement.SelectedCamera.getLiveFps.ToString();
			}
		}

		private void tmrFrameCounterOnRAM_Tick(object sender, EventArgs e)
		{
		}

		private int lastLiveFrame = -1;

		private void tmrPBRefresher_Tick(object sender, EventArgs e)
		{
			if (!StartMeasurement.isNewReferenceAdding)
			{
				if (StartMeasurement.SelectedPiCam != null)
				{
					if (!(oldImagePtr == StartMeasurement.SelectedPiCam.getImagePtr))
					{
						pBoxCameraImage.BeginInvoke((MethodInvoker)(() =>
						{
							pBoxCameraImage.Refresh();
						}));
						oldImagePtr = StartMeasurement.SelectedPiCam.getImagePtr;
					}
				}
				else if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline
					&& !StartMeasurement.SelectedCamera.deviceTriggerEnable)
				{
					// USB kamera canlı modda: yeni kare geldikçe ekranı yenile
					int frame = StartMeasurement.SelectedCamera.frameCounter;
					if (frame != lastLiveFrame)
					{
						lastLiveFrame = frame;
						pBoxCameraImage.Invalidate();
					}
				}
				else if (refreshDashBoardImage)
				{
					pBoxCameraImage.BeginInvoke((MethodInvoker)(() =>
					{
						pBoxCameraImage.Refresh();
					}));
					refreshDashBoardImage = false;
				}
			}
			else if (NewReferenceForm.newReferenceForm.InvokeRequired)
			{
				NewReferenceForm.newReferenceForm.pBoxProfile.BeginInvoke((MethodInvoker)(() =>
				{
					NewReferenceForm.newReferenceForm.pBoxProfile.Refresh();
				}));
			}
			else
			{
				NewReferenceForm.newReferenceForm.pBoxProfile.Refresh();
			}
		}

		private void pBoxCameraImage_MouseEnter(object sender, EventArgs e)
		{
		}

		private void PBoxCameraImage_MouseWheel(object sender, MouseEventArgs e)
		{
		}

		private void pBoxCameraImage_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Middle)
			{
				panStartLocation = new Point((int)((float)e.Location.X - panOffsetX - offsetX), (int)((float)e.Location.Y - panOffsetY - offsetY));
				panOn = true;
			}
		}

		private void pBoxCameraImage_MouseMove(object sender, MouseEventArgs e)
		{
			if (panOn)
			{
				panOffsetX = (float)(e.Location.X - panStartLocation.X) - offsetX;
				panOffsetY = (float)(e.Location.Y - panStartLocation.Y) - offsetY;
				if (panOffsetX > offsetX * -1f)
				{
					panOffsetX = offsetX * -1f;
				}
				else if (offsetX > panOffsetX)
				{
					panOffsetX = offsetX;
				}
				if (panOffsetY > offsetY * -1f)
				{
					panOffsetY = offsetY * -1f;
				}
				else if (offsetY > panOffsetY)
				{
					panOffsetY = offsetY;
				}
			}
		}

		private void pBoxCameraImage_MouseUp(object sender, MouseEventArgs e)
		{
			panOn = false;
		}

		private void DahsBoardForm_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Control && e.Alt && e.KeyCode.ToString() == "G" && e.KeyCode.ToString() == "S" && e.KeyCode.ToString() == "V")
			{
				MessageBox.Show("Hello Admisinstrator");
			}
		}

		private void lblTotalPfhfass_MouseEnter(object sender, EventArgs e)
		{
			formCounters.Show();
		}

		private void lblTotalPfhfass_MouseLeave(object sender, EventArgs e)
		{
			formCounters.Hide();
		}

		private void run_cmd(string cmd, string args)
		{
			process = Process.Start(new ProcessStartInfo
			{
				FileName = "cmd.exe",
				Arguments = $"{cmd} {args}",
				UseShellExecute = true,
				CreateNoWindow = true
			});
			Thread.Sleep(2000);
			if (Process.GetProcessesByName("cmd").Length != 0)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Derin Öğrenme Sunucu Bağlantısı : BAŞARILI", clearBeforeText: false, isFault: false);
				});
			}
			else
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Derin Öğrenme Sunucu Bağlantısı : BAŞARISIZ", clearBeforeText: true, isFault: true);
				});
			}
		}

		private void btnTestImage_Click(object sender, EventArgs e)
		{
			SendImageOverSocket(openedImage);
		}

		private void SendImageOverSocket(Image<Bgr, byte> img)
		{
			try
			{
				ipHost = Dns.GetHostEntry(Dns.GetHostName());
				ipAddr = IPAddress.Parse(ipAddress);
				localEndPointCamera = new IPEndPoint(ipAddr, cameraPort);
				camClient = new Socket(ipAddr.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
				camClient.Connect(localEndPointCamera);
				byte[] array = new byte[4096];
				int num = 0;
				VectorOfByte vectorOfByte = new VectorOfByte();
				CvInvoke.Imencode(".jpg", img, vectorOfByte);
				byte[] buffer = vectorOfByte.ToArray();
				camClient.Send(buffer);
				num = camClient.Receive(array);
				byte[] array2 = new byte[num];
				for (int i = 0; i < num; i++)
				{
					array2[i] = array[i];
				}
				MessageBox.Show(Encoding.UTF8.GetString(array2, 0, num));
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void gBoxRefDetails_Enter(object sender, EventArgs e)
		{
		}

		private void btnUartTest_Click(object sender, EventArgs e)
		{
			Communication.SendPosCommand(new Position
			{
				xPosition = 2450.0,
				zPosition = 53.0
			});
		}

		private static bool IsValidDrawRect(float x, float y, float w, float h)
		{
			if (w > 0f && h > 0f && !float.IsNaN(x) && !float.IsInfinity(x) && !float.IsNaN(y) && !float.IsInfinity(y) && !float.IsNaN(w) && !float.IsInfinity(w) && !float.IsNaN(h))
			{
				return !float.IsInfinity(h);
			}
			return false;
		}

		private void pBoxCameraImage_Paint(object sender, PaintEventArgs e)
		{
			try
			{
				if (StartMeasurement.isRawImage)
				{
					int val = pBoxCameraImage.Width;
					if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.camInfo != null && StartMeasurement.SelectedCamera.camInfo.width > 0)
					{
						val = StartMeasurement.SelectedCamera.camInfo.width;
					}
					else if (StartMeasurement.SelectedScanner != null && StartMeasurement.SelectedScanner.width > 0)
					{
						val = StartMeasurement.SelectedScanner.width;
					}
					else if (StartMeasurement.SelectedPiCam != null && StartMeasurement.SelectedPiCam.width > 0)
					{
						val = StartMeasurement.SelectedPiCam.width;
					}
					float num = (float)pBoxCameraImage.Width / (float)Math.Max(1, val);
					Image<Gray, byte> camFrame = (StartMeasurement.SelectedCamera != null) ? StartMeasurement.SelectedCamera.getImage : null;
					if (camFrame != null)
					{
						// Kopyayı ve küçültülmüş görüntüyü çizim bitene kadar elde tut (GC erken serbest bırakmasın)
						using (camFrame)
						using (Image<Gray, byte> scaled = camFrame.Resize(pBoxCameraImage.Width, pBoxCameraImage.Height, Inter.Linear))
						using (Bitmap bmp = scaled.ToBitmap())
						{
							e.Graphics.DrawImage(bmp, 0, 0);
						}
					}
					else if (StartMeasurement.SelectedPiCam != null && StartMeasurement.SelectedPiCam.getImage != null)
					{
						using (Image<Gray, byte> image = StartMeasurement.SelectedPiCam.getImage)
						{
							if (image != null)
							{
								e.Graphics.DrawImage(image.Resize(pBoxCameraImage.Width, pBoxCameraImage.Height, Inter.Linear).Bitmap, 0, 0);
							}
						}
					}
					else if (StartMeasurement.SelectedScanner != null && StartMeasurement.SelectedScanner.LastDepthMapImage != null)
					{
						e.Graphics.DrawImage(StartMeasurement.SelectedScanner.LastDepthMapImage, 0, 0, pBoxCameraImage.Width, pBoxCameraImage.Height);
					}
					else if (StartMeasurement.SelectedScanner != null && StartMeasurement.SelectedScanner.LastDecodePreviewImage != null)
					{
						e.Graphics.DrawImage(StartMeasurement.SelectedScanner.LastDecodePreviewImage, 0, 0, pBoxCameraImage.Width, pBoxCameraImage.Height);
					}
					else if (StartMeasurement.SelectedScanner != null && StartMeasurement.SelectedScanner.LastPointCloudImage != null)
					{
						e.Graphics.DrawImage(StartMeasurement.SelectedScanner.LastPointCloudImage, 0, 0, pBoxCameraImage.Width, pBoxCameraImage.Height);
					}
					else if (StartMeasurement.SelectedScanner != null && StartMeasurement.SelectedScanner.getImage != null)
					{
						e.Graphics.DrawImage(StartMeasurement.SelectedScanner.getImage.Resize(pBoxCameraImage.Width, pBoxCameraImage.Height, Inter.Linear).Bitmap, 0, 0);
					}
					if (reff == null)
					{
						return;
					}
					foreach (Feature listFeature in reff.listFeatures)
					{
						switch (listFeature.Type)
						{
						case FeatureType.pnts_segment:
						{
							List<Feature> list4 = reff.listFeatures.FindAll((Feature x) => x.pntsToRegression != null);
							if (list4 == null || list4.Count <= 0)
							{
								break;
							}
							List<Feature> list5 = list4.FindAll((Feature x) => x.pntsToRegression.roi != null);
							if (list5 == null || list5.Count <= 0)
							{
								break;
							}
							for (int num14 = 0; num14 < list5.Count; num14++)
							{
								e.Graphics.DrawRectangle(Pens.LimeGreen, (float)list5[num14].pntsToRegression.roi.getFirstPoint.X * scale, (float)list5[num14].pntsToRegression.roi.getFirstPoint.Y * scale, (float)list5[num14].pntsToRegression.roi.getRectWidth * scale, list5[num14].pntsToRegression.roi.getRectHeight * scale);
								e.Graphics.TranslateTransform(pBoxCameraImage.Width / 2, pBoxCameraImage.Height / 2);
								for (int num15 = 0; num15 < list5[num14].pntsToRegression.roi.edgePoints.Length; num15++)
								{
									GraphicEngine.graphicEngine.DrawSubEdgesGDI(e.Graphics, list5[num14].pntsToRegression.roi.edgePoints[num15], scale, 1f, 0f, 0f, pBoxCameraImage.Width, pBoxCameraImage.Height);
								}
								e.Graphics.ResetTransform();
							}
							break;
						}
						case FeatureType.pattern_matcher:
						{
							List<Feature> list6 = reff.listFeatures.FindAll((Feature x) => x.patternMatcher != null);
							if (list6 == null || list6.Count <= 0)
							{
								break;
							}
							for (int num16 = 0; num16 < list6.Count; num16++)
							{
								PatternMatcher patternMatcher = list6[num16].patternMatcher;
								if (patternMatcher == null || patternMatcher.roi == null)
								{
									continue;
								}
								float num17 = num;
								float num18 = patternMatcher.searchedPatternLocation.X * num17;
								float num19 = patternMatcher.searchedPatternLocation.Y * num17;
								float num20 = (float)patternMatcher.roi.getRectWidth * num17;
								float num21 = patternMatcher.roi.getRectHeight * num17;
								bool flag = patternMatcher.searchedPatternLocation.X != 0f || patternMatcher.searchedPatternLocation.Y != 0f;
								if (!IsValidDrawRect(0f, 0f, num20, num21))
								{
									continue;
								}
								if (!patternMatcher.searchMode && patternMatcher.searchOffset > 0)
								{
									float num22 = (float)patternMatcher.roi.getFirstPoint.X * num17 - (float)patternMatcher.searchOffset * num17;
									float num23 = (float)patternMatcher.roi.getFirstPoint.Y * num17 - (float)patternMatcher.searchOffset * num17;
									float w = num20 + (float)(patternMatcher.searchOffset * 2) * num17;
									float h = num21 + (float)(patternMatcher.searchOffset * 2) * num17;
									if (IsValidDrawRect(num22, num23, w, h))
									{
										using (Pen pen2 = new Pen(Color.Yellow, 1f)
										{
											DashStyle = DashStyle.Dash
										})
										{
											e.Graphics.DrawRectangle(pen2, num22, num23, w, h);
										}
									}
								}
								if (patternMatcher.searchMode)
								{
									if (flag)
									{
										float num24 = num18 - num20 / 2f;
										float num25 = num19 - num21 / 2f;
										if (IsValidDrawRect(num24, num25, num20, num21))
										{
											e.Graphics.DrawRectangle(Pens.Blue, num24, num25, num20, num21);
										}
										e.Graphics.DrawLine(Pens.Red, (int)num18 - 10, (int)num19, (int)num18 + 10, (int)num19);
										e.Graphics.DrawLine(Pens.Red, (int)num18, (int)num19 - 10, (int)num18, (int)num19 + 10);
										e.Graphics.DrawString(patternMatcher.name + $" [{patternMatcher.searchedScore:F1}%]", SystemFonts.StatusFont, Brushes.Cyan, new PointF(num18 - num20 / 2f, num19 - num21 / 2f - 14f));
										refreshDashBoardImage = false;
									}
									continue;
								}
								float num26 = (float)patternMatcher.roi.getFirstPoint.X * num17;
								float num27 = (float)patternMatcher.roi.getFirstPoint.Y * num17;
								Pen pen3 = (flag ? Pens.Yellow : Pens.DimGray);
								if (IsValidDrawRect(num26, num27, num20, num21))
								{
									e.Graphics.DrawRectangle(pen3, num26, num27, num20, num21);
								}
								if (flag)
								{
									bool flag2 = patternMatcher.searchedScore >= (double)patternMatcher.acceptenceLevel;
									Pen pen4 = (flag2 ? Pens.LimeGreen : Pens.Red);
									float num28 = num18 - num20 / 2f;
									float num29 = num19 - num21 / 2f;
									if (IsValidDrawRect(num28, num29, num20, num21))
									{
										e.Graphics.DrawRectangle(pen4, num28, num29, num20, num21);
									}
									e.Graphics.DrawLine(pen4, (int)num18 - 10, (int)num19, (int)num18 + 10, (int)num19);
									e.Graphics.DrawLine(pen4, (int)num18, (int)num19 - 10, (int)num18, (int)num19 + 10);
									Brush brush = (flag2 ? Brushes.LimeGreen : Brushes.Red);
									e.Graphics.DrawString(patternMatcher.name + $" [{patternMatcher.searchedScore:F1}%]", SystemFonts.StatusFont, brush, new PointF(num18 - num20 / 2f, num19 - num21 / 2f - 14f));
								}
							}
							break;
						}
						case FeatureType.data_matrix:
						{
							List<Feature> list3 = reff.listFeatures.FindAll((Feature x) => x.dataMatrix != null);
							if (list3 == null || list3.Count <= 0)
							{
								break;
							}
							for (int num6 = 0; num6 < list3.Count; num6++)
							{
								DataMatrix dataMatrix = list3[num6].dataMatrix;
								if (dataMatrix == null || dataMatrix.roi == null)
								{
									continue;
								}
								float num7 = num;
								float num8 = (float)dataMatrix.roi.getFirstPoint.X * num7;
								float num9 = (float)dataMatrix.roi.getFirstPoint.Y * num7;
								float num10 = (float)dataMatrix.roi.getRectWidth * num7;
								float num11 = dataMatrix.roi.getRectHeight * num7;
								if (!IsValidDrawRect(num8, num9, num10, num11))
								{
									continue;
								}
								e.Graphics.DrawRectangle(Pens.Yellow, num8, num9, num10, num11);
								if (dataMatrix.result > 0.0)
								{
									float num12 = num8 + num10 / 2f;
									float num13 = num9 + num11 / 2f;
									using (Pen pen = new Pen(Color.LimeGreen, 2f))
									{
										e.Graphics.DrawRectangle(pen, num8, num9, num10, num11);
									}
									e.Graphics.DrawLine(Pens.LimeGreen, (int)num12 - 10, (int)num13, (int)num12 + 10, (int)num13);
									e.Graphics.DrawLine(Pens.LimeGreen, (int)num12, (int)num13 - 10, (int)num12, (int)num13 + 10);
									e.Graphics.DrawString(dataMatrix.CodeStr, SystemFonts.StatusFont, Brushes.LimeGreen, new PointF(num8, num9 - 14f));
								}
								else
								{
									e.Graphics.DrawRectangle(Pens.OrangeRed, num8, num9, num10, num11);
									e.Graphics.DrawString(dataMatrix.name + " — OKUNAMADI", SystemFonts.StatusFont, Brushes.OrangeRed, new PointF(num8, num9 - 14f));
								}
							}
							break;
						}
						case FeatureType.model_finder:
						{
							List<Feature> list2 = reff.listFeatures.FindAll((Feature x) => x.modelFinder != null);
							if (list2 == null || list2.Count <= 0)
							{
								break;
							}
							for (int num3 = 0; num3 < list2.Count; num3++)
							{
								if (list2[num3].modelFinder == null)
								{
									continue;
								}
								for (int num4 = 0; num4 < list2[num3].modelFinder.Count; num4++)
								{
									if (list2[num3].modelFinder[num4].models != null)
									{
										float num5 = num;
										e.Graphics.DrawLine(Pens.Red, (int)(list2[num3].modelFinder[num4].models[0].center_x * (double)num5) - 5, (int)(list2[num3].modelFinder[num4].models[0].center_y * (double)num5), (int)(list2[num3].modelFinder[num4].models[0].center_x * (double)num5) + 5, (int)(list2[num3].modelFinder[num4].models[0].center_y * (double)num5));
										e.Graphics.DrawLine(Pens.Red, (int)(list2[num3].modelFinder[num4].models[0].center_x * (double)num5), (int)(list2[num3].modelFinder[num4].models[0].center_y * (double)num5) - 5, (int)(list2[num3].modelFinder[num4].models[0].center_x * (double)num5), (int)(list2[num3].modelFinder[num4].models[0].center_y * (double)num5) + 5);
										refreshDashBoardImage = false;
									}
								}
							}
							break;
						}
						case FeatureType.data_ocr:
						{
							// PaddleOCR: ROI, bulunan satır kutuları ve okunan metin
							List<Feature> listOcr = reff.listFeatures.FindAll((Feature x) => x.dataOCR != null && x.dataOCR.roi != null);
							foreach (Feature ocrFeature in listOcr)
							{
								TesseractOcr ocr = ocrFeature.dataOCR;
								Rectangle or = (ocr.lastRoiRect.Width > 0) ? ocr.lastRoiRect : ocr.roi.getRect;
								float ox = (float)or.X * num;
								float oy = (float)or.Y * num;
								if (!IsValidDrawRect(ox, oy, (float)or.Width * num, (float)or.Height * num))
								{
									continue;
								}
								bool read = !string.IsNullOrEmpty(ocr.text) && ocr.lastRoiRect.Width > 0;
								bool pass = read && ocr.lastMatch && ocr.result >= (double)ocr.acceptenceLevel;
								Color color = (!read) ? Color.Yellow : (pass ? Color.LimeGreen : Color.OrangeRed);
								using (Pen pen = new Pen(color, 2f))
								{
									e.Graphics.DrawRectangle(pen, ox, oy, (float)or.Width * num, (float)or.Height * num);
									List<PaddleOcr.Line> lines = ocr.lastLines;
									if (lines != null)
									{
										foreach (PaddleOcr.Line line in lines)
										{
											if (line.Box != null && line.Box.Length == 4)
											{
												e.Graphics.DrawPolygon(Pens.DeepSkyBlue, line.Box.Select((PointF p) => new PointF(ox + p.X * num, oy + p.Y * num)).ToArray());
											}
										}
									}
								}
								using (SolidBrush brush = new SolidBrush(color))
								{
									e.Graphics.DrawString(ocr.name + (read ? ("  \"" + ocr.text + "\"") : ""), SystemFonts.StatusFont, brush, new PointF(ox, oy - 14f));
								}
							}
							break;
						}
						case FeatureType.anomaly_detector:
						{
							List<Feature> list = reff.listFeatures.FindAll((Feature x) => x.anomalyDetector != null);
							if (list == null || list.Count <= 0)
							{
								break;
							}
							for (int num2 = 0; num2 < list.Count; num2++)
							{
								AnomalyDetector anomalyDetector = list[num2].anomalyDetector;
								if (anomalyDetector == null)
								{
									continue;
								}
								// Yapay zekâ anomali (PatchCore): ROI üstüne ısı haritası + benzerlik yüzdesi
								Bitmap heatmap = anomalyDetector.heatmap;
								Rectangle hr = anomalyDetector.heatmapRect;
								if (heatmap != null && IsValidDrawRect(hr.X * num, hr.Y * num, hr.Width * num, hr.Height * num))
								{
									RectangleF dst = new RectangleF(hr.X * num, hr.Y * num, hr.Width * num, hr.Height * num);
									bool pass = anomalyDetector.result >= (double)anomalyDetector.acceptenceLevel;
									e.Graphics.DrawImage(heatmap, dst);
									using (Pen pen = new Pen(pass ? Color.LimeGreen : Color.OrangeRed, 2f))
									{
										e.Graphics.DrawRectangle(pen, dst.X, dst.Y, dst.Width, dst.Height);
									}
									e.Graphics.DrawString(anomalyDetector.name + "  %" + anomalyDetector.result.ToString("F1") + (pass ? "" : "  ANOMALİ"), SystemFonts.StatusFont, pass ? Brushes.LimeGreen : Brushes.OrangeRed, new PointF(dst.X, dst.Y - 14f));
								}
								else if (anomalyDetector.roi != null)
								{
									float ax = (float)anomalyDetector.roi.getFirstPoint.X * num;
									float ay = (float)anomalyDetector.roi.getFirstPoint.Y * num;
									float aw = (float)anomalyDetector.roi.getRectWidth * num;
									float ah = anomalyDetector.roi.getRectHeight * num;
									if (IsValidDrawRect(ax, ay, aw, ah))
									{
										e.Graphics.DrawRectangle(Pens.Yellow, ax, ay, aw, ah);
									}
								}
								anomalyDetector.anomalyImage = null;
							}
							break;
						}
						}
					}
					if (StartMeasurement.startMeasurement == null || StartMeasurement.startMeasurement.listFormResults == null)
					{
						return;
					}
					{
						foreach (FormResult listFormResult in StartMeasurement.startMeasurement.listFormResults)
						{
							if (listFormResult.Type == FeatureType.Measurement && listFormResult.distance != null && listFormResult.distance.patternMatchers != null && listFormResult.distance.tolerance.result == Tolerance.enumResults.NOGO)
							{
								e.Graphics.DrawRectangle(Pens.Red, (float)listFormResult.distance.patternMatchers[0].roi.getFirstPoint.X * scale, (float)listFormResult.distance.patternMatchers[0].roi.getFirstPoint.Y * scale, (float)listFormResult.distance.patternMatchers[0].roi.getRectWidth * scale, listFormResult.distance.patternMatchers[0].roi.getRectHeight * scale);
								e.Graphics.DrawString(listFormResult.distance.patternMatchers[0].name, SystemFonts.StatusFont, Brushes.AliceBlue, new PointF((float)listFormResult.distance.patternMatchers[0].roi.getFirstPoint.X * scale, (float)listFormResult.distance.patternMatchers[0].roi.getFirstPoint.Y * scale + 1f));
							}
						}
						return;
					}
				}
				if (StartMeasurement.laserPoints != null && StartMeasurement.laserPoints.Count > 0 && StartMeasurement.startMeasurement.bmpGraphic_laser != null)
				{
					StartMeasurement.isBmpGraphicDrawn.WaitOne(10);
					e.Graphics.DrawImage(StartMeasurement.startMeasurement.bmpGraphic_laser, 0, 0);
				}
				if (StartMeasurement.startMeasurement.bmpGraphic != null)
				{
					StartMeasurement.isBmpGraphicDrawn.WaitOne(10);
					e.Graphics.DrawImage(StartMeasurement.startMeasurement.bmpGraphic, 0, 0);
				}
			}
			catch (Exception)
			{
			}
		}

		private void btnChangeRawImage_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				if (StartMeasurement.SelectedCamera.camInfo.warpImage)
				{
					StartMeasurement.SelectedCamera.camInfo.warpImage = false;
					btnChangeRawImage.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				}
				else
				{
					StartMeasurement.SelectedCamera.camInfo.warpImage = true;
					btnChangeRawImage.BackgroundImage = Resources.icons8_Toggle_On_100px;
				}
			}
		}

		private void lblImageType_Click(object sender, EventArgs e)
		{
		}

		private void btnSwitchProjector_Click(object sender, EventArgs e)
		{
			if (Communication.plc == null || !Communication.plc.IsConnected)
			{
				return;
			}
			if (StartMeasurement.isProjectorEnable)
			{
				Form1.isPLCDataSending = true;
				Thread.Sleep(100);
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.projector);
				if (profinetObject != null)
				{
					Communication.plc.Write(profinetObject.address, false);
					if (StartMeasurement.SelectedCamera != null)
					{
						StartMeasurement.SelectedCamera.SetCameraExposure(StartMeasurement.SelectedCamera.camInfo.exposureTime);
					}
					btnSwitchProjector.BackgroundImage = Resources.icons8_Toggle_Off_32px;
					StartMeasurement.isProjectorEnable = false;
				}
				Form1.isPLCDataSending = false;
				return;
			}
			Form1.isPLCDataSending = true;
			Thread.Sleep(100);
			ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.projector);
			if (profinetObject2 != null)
			{
				Communication.plc.Write(profinetObject2.address, true);
				if (StartMeasurement.SelectedCamera != null)
				{
					StartMeasurement.SelectedCamera.SetCameraExposure(Config.conf.expTimeProjector);
				}
				btnSwitchProjector.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
				StartMeasurement.isProjectorEnable = true;
			}
			Form1.isPLCDataSending = false;
		}

		private void btnLaserAdjust_Click(object sender, EventArgs e)
		{
			if (adj == null)
			{
				adj = new MilAdjustForm();
				adj.ShowDialog();
			}
			else
			{
				adj.ShowDialog();
			}
		}

		private void btnShowTolerances_Click(object sender, EventArgs e)
		{
			if (resultScreen == EnumShowResults.progSteps)
			{
				StyleResultTabs(true);
				resultScreen = EnumShowResults.tolerances;
				pnlResults.SendToBack();
			}
		}

		private void btnShowSteps_Click(object sender, EventArgs e)
		{
			if (resultScreen == EnumShowResults.tolerances)
			{
				StyleResultTabs(false);
				resultScreen = EnumShowResults.progSteps;
				pnlMeasurements.SendToBack();
				if (StartMeasurement.startMeasurement.waitConnectionForm != null)
				{
					StartMeasurement.startMeasurement.waitConnectionForm.Hide();
				}
			}
		}

		private void btnBackLight_Click(object sender, EventArgs e)
		{
			if (Communication.plc == null || !Communication.plc.IsConnected)
			{
				return;
			}
			if (StartMeasurement.isRingLightEnable)
			{
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
				Form1.isPLCDataSending = true;
				Thread.Sleep(100);
				if (profinetObject != null)
				{
					try
					{
						Communication.plc.Write(profinetObject.address, false);
					}
					catch (Exception ex)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
					}
					btnBackLight.BackgroundImage = Resources.icons8_Toggle_Off_32px;
					StartMeasurement.isRingLightEnable = false;
				}
				Form1.isPLCDataSending = false;
				return;
			}
			ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.ring_light);
			Form1.isPLCDataSending = true;
			Thread.Sleep(100);
			if (profinetObject2 != null)
			{
				try
				{
					Communication.plc.Write(profinetObject2.address, true);
				}
				catch (Exception ex2)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: true, isFault: true);
				}
				btnBackLight.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
				StartMeasurement.isRingLightEnable = true;
			}
			Form1.isPLCDataSending = false;
		}

		private void btnCallTest_Click(object sender, EventArgs e)
		{
			dashBoardForm.CallMeasProgram("36");
			StartMeasurement.interruptReset = false;
			if (dashBoardForm.cbSelectReference.SelectedItem != null)
			{
				new Thread(() =>
				{
					StartMeasurement.startMeasurement.RunAll();
				}).Start();
			}
		}

		private void btnRefreshReference_Click(object sender, EventArgs e)
		{
			RefreshSelectedReference();
		}

		public void RefreshSelectedReference()
		{
			if (cbSelectReference.SelectedItem == null)
			{
				return;
			}
			RefDatabase.dataBase.ReadReferences();
			ResetResultBar();
			StartMeasurement.totalMeasuredReference = 0;
			StartMeasurement.totalGoReference = 0;
			StartMeasurement.totalNoGoReference = 0;
			lblTotalGo.Text = StartMeasurement.totalMeasuredReference.ToString();
			lblGo.Text = StartMeasurement.totalGoReference.ToString();
			lblNoGo.Text = StartMeasurement.totalNoGoReference.ToString();
			if (StartMeasurement.SelectedCamera != null)
			{
				scale = (float)pBoxCameraImage.Width / (float)StartMeasurement.SelectedCamera.camInfo.width;
			}
			reff = RefDatabase.dataBase.listReferences.Find((Reference x) => x.referenceName == cbSelectReference.SelectedItem.ToString());
			if (reff != null)
			{
				lblCreatedDate.Text = reff.createdDate;
				lblEditedDate.Text = reff.editedDate;
				lblFeatureCount.Text = reff.featureCount.ToString();
				if (reff.modelInfo != null)
				{
					GraphicModel.graphicModel.modelInfo = reff.modelInfo;
					modelInfo = reff.modelInfo;
				}
				ClearReferenceFeatureUi();
				StartMeasurement.panelProgVerticalOffset = 1;
				StartMeasurement.panelMeasVerticalOffset = 1;
				StartMeasurement.startMeasurement.CreateFormFeatures(reff.listFeatures);
				if (reff.referenceBitmap != null)
				{
					pBoxRefPhoto.SizeMode = PictureBoxSizeMode.Zoom;
					pBoxRefPhoto.Image = reff.referenceBitmap;
					pBoxRefPhoto.Refresh();
				}
				isReferenceisSelected = true;
				if (bmpROIGraphics != null)
				{
					bmpROIGraphics.Dispose();
				}
				bmpROIGraphics = new Bitmap(pBoxCameraImage.Width, pBoxCameraImage.Height);
				btnEditReference.Enabled = true;
				btnDelReference.Enabled = true;
				btnSaveAsReference.Enabled = true;
			}
		}

		private void ClearReferenceFeatureUi()
		{
			if (StartMeasurement.startMeasurement != null)
			{
				StartMeasurement.startMeasurement.DisposeTrackedFormResults();
			}
			DisposeControls(pnlResults);
			DisposeControls(pnlMeasurements);
			pnlResults.Controls.Clear();
			pnlMeasurements.Controls.Clear();
		}

		private void btnSaveAsReference_Click(object sender, EventArgs e)
		{
			if (Program.userRightsArg != 1)
			{
				MessageBox.Show("Program düzenleyebilmek için Admin Yetkilerine sahip olmalısınız !", "SİSTEM UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (reff == null)
			{
				MessageBox.Show("Önce bir referans seçiniz.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			string newName = PromptSaveAsReferenceName(reff.referenceName);
			if (string.IsNullOrWhiteSpace(newName))
			{
				return;
			}
			if (newName.IndexOfAny(Path.GetInvalidFileNameChars()) >= 0)
			{
				MessageBox.Show("Referans isminde geçersiz karakter var.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			if (RefDatabase.dataBase.listReferences.Any((Reference x) => string.Equals(x.referenceName, newName, StringComparison.OrdinalIgnoreCase)))
			{
				MessageBox.Show("Bu isimde bir referans zaten mevcut.", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				return;
			}
			try
			{
				Reference reference = DeepCloneReference(reff);
				reference.referenceName = newName;
				reference.referenceID = GenerateUniqueReferenceId(reff.referenceID);
				reference.createdDate = DateTime.Now.ToLongDateString();
				reference.editedDate = "-";
				reference.featureCount = ((reference.listFeatures != null) ? reference.listFeatures.Count : 0);
				reference.indexNumber = GetNextIndexNumber();
				CopyReferenceDataFiles(reff.referenceName, reference.referenceName, reference.listFeatures);
				SaveReferenceFile(reference);
				RefDatabase.dataBase.listReferences.Add(reference);
				cbSelectReference.Items.Add(reference.referenceName);
				cbSelectReference.SelectedItem = reference.referenceName;
				MessageBox.Show("Referans kopyalandı ve yeni isimle kaydedildi.", "BİLGİ", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Save As sırasında hata oluştu.\n" + ex.Message, "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		private string PromptSaveAsReferenceName(string currentName)
		{
			using (Form form = new Form())
			{
				using (TextBox textBox = new TextBox())
				{
					using (Button button = new Button())
					{
						using (Button button2 = new Button())
						{
							using (Label label = new Label())
							{
								form.Text = "Save As";
								form.FormBorderStyle = FormBorderStyle.FixedDialog;
								form.StartPosition = FormStartPosition.CenterParent;
								form.ClientSize = new Size(420, 120);
								form.MinimizeBox = false;
								form.MaximizeBox = false;
								form.ShowInTaskbar = false;
								label.Text = "Yeni referans adı:";
								label.Location = new Point(12, 15);
								label.Size = new Size(390, 20);
								textBox.Location = new Point(12, 40);
								textBox.Size = new Size(390, 29);
								textBox.Font = new Font("Segoe UI", 11f);
								textBox.Text = (currentName ?? string.Empty) + "_Copy";
								textBox.SelectAll();
								button.Text = "Kaydet";
								button.DialogResult = DialogResult.OK;
								button.Location = new Point(246, 80);
								button.Size = new Size(75, 28);
								button2.Text = "Vazgeç";
								button2.DialogResult = DialogResult.Cancel;
								button2.Location = new Point(327, 80);
								button2.Size = new Size(75, 28);
								form.Controls.Add(label);
								form.Controls.Add(textBox);
								form.Controls.Add(button);
								form.Controls.Add(button2);
								form.AcceptButton = button;
								form.CancelButton = button2;
								return (form.ShowDialog(this) == DialogResult.OK) ? textBox.Text.Trim() : null;
							}
						}
					}
				}
			}
		}

		private static Reference DeepCloneReference(Reference source)
		{
			using (MemoryStream stream = SerializeToStream(source))
			{
				return (Reference)DeserializeFromStream(stream);
			}
		}

		private string GenerateUniqueReferenceId(string sourceId)
		{
			int num = 0;
			int num2 = 0;
			if (int.TryParse(sourceId, out var result))
			{
				num = result;
			}
			foreach (Reference listReference in RefDatabase.dataBase.listReferences)
			{
				if (listReference != null && int.TryParse(listReference.referenceID, out var result2) && result2 > num2)
				{
					num2 = result2;
				}
			}
			int num3 = Math.Max(num + 1, num2 + 1);
			string candidate = num3.ToString();
			while (RefDatabase.dataBase.listReferences.Any((Reference x) => string.Equals(x.referenceID, candidate, StringComparison.OrdinalIgnoreCase)) || File.Exists(Path.Combine("Database", candidate + ".ref")))
			{
				num3++;
				candidate = num3.ToString();
			}
			return candidate;
		}

		private string GetNextIndexNumber()
		{
			int num = -1;
			foreach (Reference listReference in RefDatabase.dataBase.listReferences)
			{
				if (listReference != null && int.TryParse(listReference.indexNumber, out var result) && result > num)
				{
					num = result;
				}
			}
			return (num + 1).ToString();
		}

		private void CopyReferenceDataFiles(string oldName, string newName, List<Feature> features)
		{
			if (string.IsNullOrWhiteSpace(oldName) || string.IsNullOrWhiteSpace(newName) || features == null)
			{
				return;
			}
			foreach (Feature feature in features)
			{
				if (feature.modelFinder != null && feature.modelFinder.Count > 0 && feature.modelFinder[0] != null)
				{
					CopyIfExists(oldName + feature.modelFinder[0].name + ".MMF", newName + feature.modelFinder[0].name + ".MMF");
				}
				if (feature.patternMatcher != null)
				{
					CopyIfExists(oldName + feature.patternMatcher.name + ".png", newName + feature.patternMatcher.name + ".png");
					CopyIfExists(oldName + feature.patternMatcher.name + ".MPAT", newName + feature.patternMatcher.name + ".MPAT");
				}
				if (feature.dataMatrix != null)
				{
					CopyIfExists(oldName + feature.dataMatrix.name + ".MCO", newName + feature.dataMatrix.name + ".MCO");
					CopyIfExists(oldName + feature.dataMatrix.name + ".QR", newName + feature.dataMatrix.name + ".QR");
				}
				if (feature.blobFinder != null)
				{
					CopyIfExists(oldName + feature.blobFinder.name + ".MBLOB", newName + feature.blobFinder.name + ".MBLOB");
				}
				if (feature.dataOCR != null)
				{
					CopyIfExists(oldName + feature.dataOCR.name + ".MFO", newName + feature.dataOCR.name + ".MFO");
				}
			}
		}

		private static void CopyIfExists(string sourceFileName, string targetFileName)
		{
			string text = Path.Combine("Database", sourceFileName);
			string text2 = Path.Combine("Database", targetFileName);
			if (File.Exists(text) && !File.Exists(text2))
			{
				File.Copy(text, text2, overwrite: false);
			}
		}

		private static void SaveReferenceFile(Reference reference)
		{
			IFormatter formatter = new BinaryFormatter();
			using (Stream serializationStream = new FileStream(Path.Combine("Database", reference.referenceID + ".ref"), FileMode.Create, FileAccess.Write, FileShare.ReadWrite))
			{
				formatter.Serialize(serializationStream, reference);
			}
		}

		private static void DisposeControls(Control parent)
		{
			foreach (Control item in parent.Controls.OfType<Control>().ToList())
			{
				item.Dispose();
			}
		}

		private void btnEditReference_Click(object sender, EventArgs e)
		{
			if (Program.userRightsArg == 1)
			{
				if (cbSelectReference.SelectedItem != null)
				{
					if (dashBoardForm != null)
					{
						dashBoardForm.cbSelectReference.Enabled = true;
					}
					PassToEditRefProgramming();
				}
			}
			else
			{
				MessageBox.Show("Program düzenleyebilmek için Admin Yetkilerine sahip olmalısınız !", "SİSTEM UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		private void btnDelReference_Click(object sender, EventArgs e)
		{
			if (Program.userRightsArg == 1)
			{
				if (MessageBox.Show("SEÇİLİ REFERANSI SİLMEK İSTEDİĞİNİZDEN EMİNMİSİNİZ ?", "UYARI", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
				{
					return;
				}
				RefDatabase.dataBase.RemoveReference(reff);
				RefDatabase.dataBase.listReferences.Clear();
				cbSelectReference.Items.Clear();
				RefDatabase.dataBase.ReadReferences();
				if (RefDatabase.dataBase.listReferences.Count <= 0)
				{
					return;
				}
				{
					foreach (Reference listReference in RefDatabase.dataBase.listReferences)
					{
						cbSelectReference.Items.Add(listReference.referenceName);
					}
					return;
				}
			}
			MessageBox.Show("Program düzenleyebilmek için Admin Yetkilerine sahip olmalısınız !", "SİSTEM UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		private void lblCam2_Click(object sender, EventArgs e)
		{
		}

		private void btnHDRTest_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Filter = "Image File |*.BMP| Bitmap File|*.BMP";
			openFileDialog.FilterIndex = 2;
			openFileDialog.Title = "HDR için imaj dosyalarını seçin";
			openFileDialog.Multiselect = true;
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				string[] fileNames = openFileDialog.FileNames;
				string[] safeFileNames = openFileDialog.SafeFileNames;
				Image<Gray, byte>[] array = new Image<Gray, byte>[safeFileNames.Length];
				MIL_ID[] array2 = new MIL_ID[safeFileNames.Length];
				MIL_ID BufIdPtr = MIL.M_NULL;
				for (int i = 0; i < safeFileNames.Length; i++)
				{
					array[i] = new Image<Gray, byte>(fileNames[i]);
					array2[i] = utils.ConvertToMILBuffer(array[i].Bitmap, StartMeasurement.MilSystem);
				}
				MIL_ID ContextIdPtr = MIL.M_NULL;
				MIL_ID ResultIdPtr = MIL.M_NULL;
				MIL.MregAlloc(StartMeasurement.MilSystem, 5L, 268435456L, ref ContextIdPtr);
				MIL.MregAllocResult(StartMeasurement.MilSystem, 5L, ref ResultIdPtr);
				MIL.MregCalculate(ContextIdPtr, array2, ResultIdPtr, array2.Length, 513L);
				MIL.MbufAlloc2d(StartMeasurement.MilSystem, array[0].Width, array[0].Height, 8, 20L, ref BufIdPtr);
				MIL.MregDraw(268435456, ResultIdPtr, BufIdPtr, 15L, 268435456, 268435456L);
				MIL.MbufSave("Hdrmage.BMP", BufIdPtr);
				MessageBox.Show("HDR İşlemi Başarılı");
			}
		}

		private void btnCamLiveToggle_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedPiCam != null)
			{
				PiCamera selectedPiCam = StartMeasurement.SelectedPiCam;
				if (selectedPiCam.IsLiveStreaming)
				{
					selectedPiCam.StopLive();
					btnCamLiveToggle.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				}
				else
				{
					uint exposureUs = ((selectedPiCam.exposureTime > 0.0) ? ((uint)selectedPiCam.exposureTime) : 9000u);
					bool flag = selectedPiCam.StartLive(exposureUs);
					btnCamLiveToggle.BackgroundImage = (flag ? Resources.icons8_Toggle_On_100px : Resources.icons8_Toggle_Off_100px);
				}
			}
			else if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				// Tetik modu açık = canlı kapalı
				if (StartMeasurement.SelectedCamera.deviceTriggerEnable)
					StartMeasurement.SelectedCamera.DeviceTriggerDisable();
				else
					StartMeasurement.SelectedCamera.DeviceTriggerEnable();
				UpdateLiveToggleIcon();
			}
		}

		/// <summary>Cam Live anahtarı kameranın gerçek durumunu gösterir: tetik modu kapalıysa canlı (açık).</summary>
		private void UpdateLiveToggleIcon()
		{
			Camera cam = StartMeasurement.SelectedCamera;
			if (cam == null) return;
			bool live = cam.isCameraOnline && !cam.deviceTriggerEnable;
			btnCamLiveToggle.BackgroundImage = live ? Resources.icons8_Toggle_On_100px : Resources.icons8_Toggle_Off_100px;
			// Live açıkken Trig atılmaz (DirectShow kameraların tetik modu yok, onlarda Trig hep açık)
			btnGetHDR.Enabled = !(live && !cam.camInfo.directShowCam);
		}

		private void btnSoftTrigTest_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera != null)
			{
				StartMeasurement.SelectedCamera.PushDeviceTrigger();
				MessageBox.Show("İmage Düştü !");
			}
		}

		private void label6_Click(object sender, EventArgs e)
		{
		}

		private void label8_Click(object sender, EventArgs e)
		{
		}

		private void btnGetHDR_Click(object sender, EventArgs e)
		{
			// Ekranda ağ kamerası gösteriliyorsa Trig onu tetikler (ekran da önce PiCam'i çizer). PiCam adım penceresinden
			// seçildiğinde USB kamera da seçili kalıyordu; önce USB'ye bakılınca PiCam çekmiyor, ışığı yanmıyordu.
			PiCamera piCam = StartMeasurement.SelectedPiCam;
			if (piCam != null)
			{
				TriggerPiCam(piCam);
				return;
			}
			if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				// Live açıkken Trig atılmaz: önce Cam Live kapatılmalı
				Camera cam = StartMeasurement.SelectedCamera;
				if (!cam.deviceTriggerEnable && !cam.camInfo.directShowCam)
				{
					UpdateErrorInfo.ShowOnRunInfo("Live açıkken Trig atılamaz. Önce Cam Live'ı kapatın.", clearBeforeText: true, isFault: true);
					UpdateLiveToggleIcon();
					return;
				}
				Task.Run(() =>
				{
					try
					{
						if (StartMeasurement.isLaserEnable)
						{
							StartMeasurement.SelectedCamera.PushDeviceTrigger();
						}
						else if (StartMeasurement.SelectedCamera.camInfo.directShowCam)
						{
							StartMeasurement.SelectedCamera.TriggerDirectShow();
						}
						else if (Config.conf.hdrImageEnable)
						{
							StartMeasurement.SelectedCamera.GetHdrImage();
						}
						else
						{
							StartMeasurement.SelectedCamera.PushDeviceTrigger();
						}
					}
					catch (Exception ex)
					{
						UpdateErrorInfo.ShowOnRunInfo("Trig hatası: " + ex.Message, clearBeforeText: true, isFault: true);
					}
					refreshDashBoardImage = true; // çekilen kare ekrana gelsin
					try { pBoxCameraImage.BeginInvoke((MethodInvoker)(() => pBoxCameraImage.Invalidate())); } catch { }
				});
			}
			else if (StartMeasurement.SelectedScanner != null)
			{
				Task.Run(() =>
				{
					StartMeasurement.SelectedScanner.ProjectorOnWhite(1000);
					Thread.Sleep(100);
					StartMeasurement.SelectedScanner.GetImage("RIGHT", jpeg: false, (uint)StartMeasurement.SelectedScanner.exposureTime);
					StartMeasurement.SelectedScanner.ProjectorOff();
					refreshDashBoardImage = true;
				});
			}
		}

		/// <summary>
		/// Ağ kamerası Trig'i: arka planda çeker; Trig çekim bitene kadar kapalı kalır (üst üste basınca kameraya
		/// ikinci komut gitmesin). Alınamazsa nedeni PiCamera Run Info'ya yazar.
		/// </summary>
		private void TriggerPiCam(PiCamera cam)
		{
			btnGetHDR.Enabled = false;
			Task.Run(() =>
			{
				bool ok = false;
				try
				{
					uint exposureUs = ((cam.exposureTime > 0.0) ? ((uint)cam.exposureTime) : 9000u);
					using (Image shot = cam.TriggerCapture("MAIN_CAM", exposureUs))
					{
						ok = shot != null;
					}
				}
				catch (Exception ex)
				{
					UpdateErrorInfo.ShowOnRunInfo("[" + cam.Name + "] Trig hatası: " + ex.Message, clearBeforeText: false, isFault: true);
				}
				refreshDashBoardImage = ok;
				try
				{
					BeginInvoke((MethodInvoker)(() =>
					{
						btnGetHDR.Enabled = true;
						pBoxCameraImage.Invalidate();
					}));
				}
				catch
				{
				}
			});
		}

		private void btnXmlTest_Click(object sender, EventArgs e)
		{
			try
			{
				SaveResults.WriteToXML(string.IsNullOrWhiteSpace(Config.conf.saveImagePath) ? "MeasResults.xml" : Path.Combine(Config.conf.saveImagePath, "MeasResults.xml"), StartMeasurement.startMeasurement.listFormResults, StartMeasurement.totalMeasuredReference, isAllMeasurementPass);
			}
			catch (Exception ex)
			{
				UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
				MessageBox.Show(ex.Message);
			}
		}

		private void btnLaser_Click(object sender, EventArgs e)
		{
			if (Communication.plc == null || !Communication.plc.IsConnected)
			{
				return;
			}
			if (StartMeasurement.isLaserEnable)
			{
				Form1.isPLCDataSending = true;
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.laser);
				if (profinetObject != null)
				{
					if (StartMeasurement.SelectedCamera != null)
					{
						StartMeasurement.SelectedCamera.SetCameraExposure(StartMeasurement.SelectedCamera.camInfo.exposureTime);
					}
					Communication.isProfinetReadyToSend();
					try
					{
						Communication.plc.Write(profinetObject.address, false);
					}
					catch (Exception ex)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: true, isFault: true);
					}
					StartMeasurement.isLaserEnable = false;
					StartMeasurement.isRawImage = true;
					if (StartMeasurement.SelectedCamera != null)
					{
						StartMeasurement.SelectedCamera.camInfo.profilerEnable = false;
						StartMeasurement.SelectedCamera.camInfo.warpImage = true;
					}
					btnSwitchLaser.BackgroundImage = Resources.icons8_Toggle_Off_32px;
				}
				Form1.isPLCDataSending = false;
				return;
			}
			ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.FirstOrDefault((ProfinetObject x) => x.mission == profinetMissions.laser);
			if (profinetObject2 != null)
			{
				if (StartMeasurement.SelectedCamera != null)
				{
					StartMeasurement.SelectedCamera.SetCameraExposure(Config.conf.expTimeLaser);
				}
				Form1.isPLCDataSending = true;
				Communication.isProfinetReadyToSend();
				try
				{
					Communication.plc.Write(profinetObject2.address, true);
				}
				catch (Exception ex2)
				{
					UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: true, isFault: true);
				}
				Form1.isPLCDataSending = false;
				StartMeasurement.isLaserEnable = true;
				StartMeasurement.isRawImage = false;
				if (StartMeasurement.SelectedCamera != null)
				{
					StartMeasurement.SelectedCamera.camInfo.profilerEnable = true;
					StartMeasurement.SelectedCamera.camInfo.warpImage = true;
				}
				btnSwitchLaser.BackgroundImage = Resources.icons8_Toggle_On_32px_1;
			}
			Form1.isPLCDataSending = false;
		}

		private void cbCameras_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedPiCam != null && StartMeasurement.SelectedPiCam.IsLiveStreaming)
			{
				StartMeasurement.SelectedPiCam.StopLive();
				btnCamLiveToggle.BackgroundImage = Resources.icons8_Toggle_On_100px;
			}
			if (cbCameras.SelectedItem != null && !StartMeasurement.isProcessStarted)
			{
				if (StartMeasurement.listCameras != null)
				{
					int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbCameras.SelectedItem);
					if (num != -1)
					{
						try
						{
							if (!StartMeasurement.listCameras[num].isCameraOnline)
							{
								return;
							}
							StartMeasurement.SelectedCamera = StartMeasurement.listCameras[num];
							StartMeasurement.SelectedScanner = null;
							StartMeasurement.SelectedPiCam = null;
							UpdateLiveToggleIcon();
							if (StartMeasurement.isLaserEnable)
							{
								StartMeasurement.SelectedCamera.camInfo.profilerEnable = true;
								StartMeasurement.SelectedCamera.camInfo.warpImage = true;
								StartMeasurement.isRawImage = false;
								StartMeasurement.SelectedCamera.SetCameraExposure(Config.conf.expTimeLaser);
							}
							else
							{
								StartMeasurement.isRawImage = true;
								StartMeasurement.SelectedCamera.camInfo.warpImage = true;
								StartMeasurement.SelectedCamera.camInfo.profilerEnable = false;
								StartMeasurement.SelectedCamera.SetCameraExposure(StartMeasurement.SelectedCamera.camInfo.exposureTime);
							}
							scale = (float)pBoxCameraImage.Width / (float)StartMeasurement.SelectedCamera.camInfo.width;
						}
						catch (Exception ex)
						{
							UpdateErrorInfo.ShowOnRunInfo(ex.Message, clearBeforeText: false, isFault: false);
						}
					}
				}
				if (Devices.dev.listScanners != null)
				{
					try
					{
						int num2 = Devices.dev.listScanners.FindIndex((Scanner3D x) => x.Name == (string)cbCameras.SelectedItem);
						if (num2 != -1)
						{
							StartMeasurement.SelectedScanner = Devices.dev.listScanners[num2];
							StartMeasurement.SelectedCamera = null;
							StartMeasurement.SelectedPiCam = null;
							scale = (float)pBoxCameraImage.Width / (float)Devices.dev.listScanners[num2].width;
						}
					}
					catch (Exception ex2)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex2.Message, clearBeforeText: false, isFault: false);
					}
				}
				if (Devices.dev.listPiCameras != null)
				{
					try
					{
						int num3 = Devices.dev.listPiCameras.FindIndex((PiCamera x) => x.Name == (string)cbCameras.SelectedItem);
						if (num3 != -1)
						{
							StartMeasurement.SelectedPiCam = Devices.dev.listPiCameras[num3];
							StartMeasurement.SelectedCamera = null;
							StartMeasurement.SelectedScanner = null;
							scale = (float)pBoxCameraImage.Width / (float)Math.Max(1, Devices.dev.listPiCameras[num3].width);
						}
					}
					catch (Exception ex3)
					{
						UpdateErrorInfo.ShowOnRunInfo(ex3.Message, clearBeforeText: false, isFault: false);
					}
				}
			}
			if (NewReferenceForm.newReferenceForm != null)
			{
				if (StartMeasurement.SelectedCamera != null)
				{
					NewReferenceForm.imageScale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)StartMeasurement.SelectedCamera.camInfo.width;
					NewReferenceForm.newReferenceForm.scale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)StartMeasurement.SelectedCamera.camInfo.width;
				}
				if (StartMeasurement.SelectedScanner != null)
				{
					NewReferenceForm.imageScale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedScanner.width);
					NewReferenceForm.newReferenceForm.scale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedScanner.width);
				}
				if (StartMeasurement.SelectedPiCam != null)
				{
					NewReferenceForm.imageScale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedPiCam.width);
					NewReferenceForm.newReferenceForm.scale = (float)NewReferenceForm.newReferenceForm.pBoxProfile.Width / (float)Math.Max(1, StartMeasurement.SelectedPiCam.width);
				}
			}
		}

		private void tmrCheckSelectedCamera_Tick(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera != null && !StartMeasurement.isProcessStarted)
			{
				cbCameras.SelectedItem = StartMeasurement.SelectedCamera.camInfo.name;
				if (StartMeasurement.SelectedCamera.deviceTriggerEnable)
				{
					btnCamLiveToggle.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				}
				else
				{
					btnCamLiveToggle.BackgroundImage = Resources.icons8_Toggle_On_100px;
				}
				if (StartMeasurement.SelectedCamera.camInfo.warpImage)
				{
					btnChangeRawImage.BackgroundImage = Resources.icons8_Toggle_On_100px;
				}
				else
				{
					btnChangeRawImage.BackgroundImage = Resources.icons8_Toggle_Off_100px;
				}
			}
		}

		private void label14_Click(object sender, EventArgs e)
		{
		}

		private void btnScannerGetImage_Click(object sender, EventArgs e)
		{
			try
			{
				Scanner3D selectedScanner = StartMeasurement.SelectedScanner;
				if (selectedScanner == null || selectedScanner.LastPointCloud == null || selectedScanner.LastPointCloud.Length == 0)
				{
					MessageBox.Show("Point cloud yok. Önce bir 3D scan çalıştırın.", "Point Cloud", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				if (_pointCloudViewer == null || _pointCloudViewer.IsDisposed)
				{
					_pointCloudViewer = new PointCloudViewerForm();
					_pointCloudViewer.FormClosed += (object s, FormClosedEventArgs args) =>
					{
						_pointCloudViewer = null;
					};
				}
				_pointCloudViewer.AttachScanner(selectedScanner);
				_pointCloudViewer.SetPointCloud(selectedScanner.LastPointCloud);
				if (!_pointCloudViewer.Visible)
				{
					_pointCloudViewer.Show(this);
				}
				_pointCloudViewer.BringToFront();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}
	}
}
