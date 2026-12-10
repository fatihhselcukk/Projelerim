using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SiLite
{
	/// <summary>
	/// Bağlı olmayan / görüntü vermeyen kamera uyarısı: ana pencerenin ortasında açılır, "Tamam" ile kapanır.
	/// Tek pencere: açıkken gelen uyarılar aynı pencereye eklenir, aynı kameranın satırı güncellenir (hat her
	/// döngüde aynı hatayı verirse pencereler yığılmaz). Modal değildir: ölçüm ve çağıran thread beklemez.
	/// Her thread'den çağrılabilir. Run Info kaydı ayrıca yazılır (bu sınıf yazmaz).
	/// </summary>
	internal static class CameraAlert
	{
		private static AlertForm form;

		/// <param name="camera">Kamera adı; aynı kameranın eski satırı bununla değiştirilir.</param>
		/// <param name="message">Ne oldu ve ne yapılmalı (kısa).</param>
		public static void Show(string camera, string message)
		{
			Form owner = Form1.form1;
			if (owner == null || owner.IsDisposed || !owner.IsHandleCreated)
			{
				return;
			}
			try
			{
				owner.BeginInvoke((MethodInvoker)(() => ShowOnUi(owner, camera ?? "", message ?? "")));
			}
			catch (Exception)
			{
				// Ana pencere kapanıyor: uyarı gösterilmez
			}
		}

		private static void ShowOnUi(Form owner, string camera, string message)
		{
			if (owner.IsDisposed)
			{
				return;
			}
			if (form == null || form.IsDisposed)
			{
				form = new AlertForm();
				form.FormClosed += (object s, FormClosedEventArgs e) => form = null;
				form.SetLine(camera, message);
				form.Show(owner);
			}
			else
			{
				form.SetLine(camera, message);
			}
			form.CenterOn(owner);
			form.BringToFront();
		}

		private sealed class AlertForm : Form
		{
			private const int Pad = 20;

			private const int MaxTextWidth = 620;

			// Kamera adı -> satır; sıra korunur
			private readonly List<KeyValuePair<string, string>> lines = new List<KeyValuePair<string, string>>();

			private readonly Label lblTitle;

			private readonly Label lblText;

			private readonly Button btnOk;

			public AlertForm()
			{
				Text = "Kamera uyarısı";
				FormBorderStyle = FormBorderStyle.FixedDialog;
				ControlBox = false;
				ShowInTaskbar = false;
				StartPosition = FormStartPosition.Manual;
				BackColor = Theme.Surface;
				ForeColor = Color.White;
				Font = new Font("Segoe UI", 12f);

				lblTitle = new Label
				{
					AutoSize = true,
					Font = new Font("Segoe UI", 14.25f, FontStyle.Bold),
					ForeColor = Color.IndianRed,
					Text = "Kamera bağlı değil",
					Location = new Point(Pad, Pad)
				};
				lblText = new Label
				{
					AutoSize = false,
					ForeColor = Color.White
				};
				btnOk = new Button
				{
					Text = "Tamam",
					Size = new Size(120, 40),
					FlatStyle = FlatStyle.Flat,
					BackColor = Theme.Accent,
					ForeColor = Color.White
				};
				btnOk.FlatAppearance.BorderSize = 0;
				btnOk.Click += (object s, EventArgs e) => Close();
				Controls.Add(lblTitle);
				Controls.Add(lblText);
				Controls.Add(btnOk);
				AcceptButton = btnOk;
				CancelButton = btnOk;
			}

			/// <summary>Kameranın satırını ekler ya da günceller (saatle), pencereyi yeni metne göre boyutlar.</summary>
			public void SetLine(string camera, string message)
			{
				string line = DateTime.Now.ToString("HH:mm:ss") + "  " + message;
				int index = lines.FindIndex((KeyValuePair<string, string> x) => x.Key == camera);
				if (index >= 0)
				{
					lines[index] = new KeyValuePair<string, string>(camera, line);
				}
				else
				{
					lines.Add(new KeyValuePair<string, string>(camera, line));
				}
				lblText.Text = string.Join(Environment.NewLine + Environment.NewLine, lines.Select((KeyValuePair<string, string> x) => x.Value));
				lblTitle.Text = (lines.Count > 1) ? (lines.Count + " kamerada sorun var") : "Kamera bağlı değil";
				Arrange();
			}

			/// <summary>Başlık, metin (en çok MaxTextWidth genişlikte, satır kaydırarak) ve sağ altta Tamam.</summary>
			private void Arrange()
			{
				Size title = lblTitle.PreferredSize;
				Size text = lblText.GetPreferredSize(new Size(MaxTextWidth, 0));
				text.Width = Math.Min(text.Width, MaxTextWidth);
				lblText.Bounds = new Rectangle(Pad, Pad + title.Height + 12, text.Width, text.Height);
				int width = Math.Max(Math.Max(title.Width, text.Width), 360) + 2 * Pad;
				btnOk.Location = new Point(width - Pad - btnOk.Width, lblText.Bottom + Pad);
				ClientSize = new Size(width, btnOk.Bottom + Pad);
			}

			/// <summary>Ana pencerenin ortasına (simge durumundaysa ekranın ortasına) yerleşir.</summary>
			public void CenterOn(Form owner)
			{
				Rectangle area = (owner.WindowState == FormWindowState.Minimized || !owner.Visible)
					? Screen.FromControl(owner).WorkingArea
					: owner.Bounds;
				Location = new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2);
			}

			protected override void OnShown(EventArgs e)
			{
				base.OnShown(e);
				btnOk.Focus();
			}
		}
	}
}
