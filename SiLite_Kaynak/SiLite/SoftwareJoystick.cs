using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class SoftwareJoystick : Form
	{
		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		private int slowSpeed = 2048;

		private int medSpeed = 3200;

		private int maxSpeed = 4095;

		private int speed = 3200;

		public SoftwareJoystick()
		{
			InitializeComponent();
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
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void btnUpZ_MouseDown(object sender, MouseEventArgs e)
		{
			Communication.SendCommand("up_go");
		}

		private void btnDownZ_MouseDown(object sender, MouseEventArgs e)
		{
			Communication.SendCommand("down_go");
		}

		private void btnUpZ_MouseUp(object sender, MouseEventArgs e)
		{
			Communication.SendCommand("up_stop");
		}

		private void btnDownZ_MouseUp(object sender, MouseEventArgs e)
		{
			Communication.SendCommand("down_stop");
		}

		private void btn_Pid_Go_Click(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(tbPosition.Text))
			{
				Communication.SendPIDCommand(double.Parse(tbPosition.Text));
			}
		}

		private void btnSpeed_Click(object sender, EventArgs e)
		{
			if (speed == medSpeed)
			{
				speed = maxSpeed;
				btnSpeed.BackgroundImage = Resources.rabbit;
			}
			else if (speed == maxSpeed)
			{
				speed = medSpeed;
				btnSpeed.BackgroundImage = Resources.snail;
			}
			Communication.SendSpeedCommand(speed);
		}
	}
}
