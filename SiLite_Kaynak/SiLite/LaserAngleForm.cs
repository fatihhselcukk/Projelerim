using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class LaserAngleForm : Form
	{
		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public LaserAngleForm()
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

		private void btn45_Click(object sender, EventArgs e)
		{
		}

		private void btn45_Click_1(object sender, EventArgs e)
		{
		}

		private void btn0_Click(object sender, EventArgs e)
		{
		}

		private void btn90Minus_Click(object sender, EventArgs e)
		{
		}

		private void btn90_Click(object sender, EventArgs e)
		{
		}

		private void btn135Minus_Click(object sender, EventArgs e)
		{
		}

		private void btn135_Click(object sender, EventArgs e)
		{
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Close();
		}
	}
}
