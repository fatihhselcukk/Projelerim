using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormInformation : Form
	{
		private Timer timer;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormInformation()
		{
			Location = lastPosition;
			InitializeComponent();
			timer = new Timer();
			timer.Interval = 3000;
			timer.Tick += Timer_Tick;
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

		protected override void OnShown(EventArgs e)
		{
			base.OnShown(e);
			timer.Start();
		}

		private void Timer_Tick(object sender, EventArgs e)
		{
			timer.Stop();
			Close();
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Close();
		}

		public void Render()
		{
		}

		private void FormCenteringResults_Load(object sender, EventArgs e)
		{
		}

		private void tmrCloseForm_Tick(object sender, EventArgs e)
		{
			Close();
		}

		private void btnOk_Click_1(object sender, EventArgs e)
		{
			Close();
		}

		private void tmr_autoclose_Tick(object sender, EventArgs e)
		{
		}
	}
}
