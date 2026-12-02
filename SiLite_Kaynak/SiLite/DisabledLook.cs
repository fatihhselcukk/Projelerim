using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace SiLite
{
	/// <summary>
	/// Resmi BackgroundImage olarak verilmiş düğmeler pasifken Windows onları soluk çizmez.
	/// Bu yardımcı pasif (Enabled = false) düğmenin resmini gri ve yarı saydam yapar;
	/// düğme aktif olunca asıl resim geri gelir. Kod resmi sonradan değiştirse de çalışır.
	/// </summary>
	public static class DisabledLook
	{
		private class State
		{
			public Image Original;

			public Image Faded;

			public bool Busy;
		}

		private static readonly Dictionary<Button, State> states = new Dictionary<Button, State>();

		/// <summary>Kontrol ağacındaki, arka plan resmi olan tüm düğmelere uygular.</summary>
		public static void ApplyTree(Control root)
		{
			foreach (Control control in root.Controls)
			{
				Button button = control as Button;
				if (button != null && button.BackgroundImage != null)
				{
					Attach(button);
				}
				if (control.HasChildren)
				{
					ApplyTree(control);
				}
			}
		}

		public static void Attach(Button button)
		{
			if (states.ContainsKey(button))
			{
				return;
			}
			states[button] = new State();
			button.EnabledChanged += OnChanged;
			button.BackgroundImageChanged += OnChanged;
			button.Disposed += OnDisposed;
			Update(button);
		}

		private static void OnChanged(object sender, EventArgs e)
		{
			Update((Button)sender);
		}

		private static void OnDisposed(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			State state;
			if (states.TryGetValue(button, out state))
			{
				if (state.Faded != null)
				{
					state.Faded.Dispose();
				}
				states.Remove(button);
			}
		}

		private static void Update(Button button)
		{
			State state;
			if (!states.TryGetValue(button, out state) || state.Busy)
			{
				return;
			}
			state.Busy = true;
			try
			{
				Image current = button.BackgroundImage;
				if (current != null && current != state.Faded)
				{
					// Kod yeni bir resim verdi: asıl resim artık bu
					state.Original = current;
					if (state.Faded != null)
					{
						state.Faded.Dispose();
						state.Faded = null;
					}
				}
				if (state.Original == null)
				{
					return;
				}
				if (!button.Enabled)
				{
					if (state.Faded == null)
					{
						state.Faded = MakeFaded(state.Original);
					}
					button.BackgroundImage = state.Faded;
				}
				else if (button.BackgroundImage != state.Original)
				{
					button.BackgroundImage = state.Original;
				}
			}
			finally
			{
				state.Busy = false;
			}
		}

		private static Image MakeFaded(Image source)
		{
			Bitmap result = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppArgb);
			using (Graphics g = Graphics.FromImage(result))
			using (ImageAttributes attributes = new ImageAttributes())
			{
				// Gri ton + %30 opaklık
				ColorMatrix matrix = new ColorMatrix(new float[5][]
				{
					new float[5] { 0.3f, 0.3f, 0.3f, 0f, 0f },
					new float[5] { 0.59f, 0.59f, 0.59f, 0f, 0f },
					new float[5] { 0.11f, 0.11f, 0.11f, 0f, 0f },
					new float[5] { 0f, 0f, 0f, 0.3f, 0f },
					new float[5] { 0f, 0f, 0f, 0f, 1f }
				});
				attributes.SetColorMatrix(matrix);
				g.DrawImage(source, new Rectangle(0, 0, source.Width, source.Height), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
			}
			return result;
		}
	}
}
