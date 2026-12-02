using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class MilAdjustForm : Form
	{
		private Reference reference;

		private LaserFilter laserFilter;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		public MilAdjustForm()
		{
			InitializeComponent();
			SetGlobalValues();
		}

		public MilAdjustForm(Reference refer)
		{
			reference = refer;
		}

		public MilAdjustForm(LaserFilter fltr)
		{
			InitializeComponent();
			SetGlobalValues();
			SetFilterValues(fltr);
			laserFilter = fltr;
		}

		private void SetFilterValues(LaserFilter filter)
		{
			if (filter.minContrast == 0)
			{
				trackBarMinContrast.Value = Config.conf.milMinContrast;
				lblMinContrast.Text = trackBarMinContrast.Value.ToString();
			}
			else
			{
				trackBarMinContrast.Value = filter.minContrast;
				lblMinContrast.Text = trackBarMinContrast.Value.ToString();
			}
			if (filter.peakWidthDelta == 0)
			{
				trackBarPeakWidthDelta.Value = Config.conf.milPeakWidthDelta;
				lblPeakWidthDelta.Text = trackBarPeakWidthDelta.Value.ToString();
			}
			else
			{
				trackBarPeakWidthDelta.Value = filter.peakWidthDelta;
				lblPeakWidthDelta.Text = trackBarPeakWidthDelta.Value.ToString();
			}
			if (filter.peakWidthNominal == 0)
			{
				trackBarPeakWidthNominal.Value = Config.conf.milPeakWidthNominal;
				lblPeakWidthNominal.Text = trackBarPeakWidthNominal.Value.ToString();
			}
			else
			{
				trackBarPeakWidthNominal.Value = filter.peakWidthNominal;
				lblPeakWidthNominal.Text = trackBarPeakWidthNominal.Value.ToString();
			}
		}

		private void SetGlobalValues()
		{
			if (!StartMeasurement.isLaserFineAdjusted)
			{
				trackBarPeakWidthNominal.Value = Config.conf.milPeakWidthNominal;
				trackBarPeakWidthDelta.Value = Config.conf.milPeakWidthDelta;
				trackBarMinContrast.Value = Config.conf.milMinContrast;
				lblMinContrast.Text = trackBarMinContrast.Value.ToString();
				lblPeakWidthDelta.Text = trackBarPeakWidthDelta.Value.ToString();
				lblPeakWidthNominal.Text = trackBarPeakWidthNominal.Value.ToString();
				StartMeasurement.adjustedMilpeakWidthNominal = Config.conf.milPeakWidthNominal;
				StartMeasurement.adjustedMilpeakWidthDelta = Config.conf.milPeakWidthDelta;
				StartMeasurement.adjustedMilMinContrast = Config.conf.milMinContrast;
			}
			else
			{
				trackBarPeakWidthNominal.Value = StartMeasurement.adjustedMilpeakWidthNominal;
				trackBarPeakWidthDelta.Value = StartMeasurement.adjustedMilpeakWidthDelta;
				trackBarMinContrast.Value = StartMeasurement.adjustedMilMinContrast;
				lblMinContrast.Text = trackBarMinContrast.Value.ToString();
				lblPeakWidthDelta.Text = trackBarPeakWidthDelta.Value.ToString();
				lblPeakWidthNominal.Text = trackBarPeakWidthNominal.Value.ToString();
			}
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			Hide();
		}

		private void ApplyAllFilters()
		{
			if (laserFilter != null)
			{
				laserFilter.peakWidthNominal = trackBarPeakWidthNominal.Value;
			}
			StartMeasurement.adjustedMilpeakWidthNominal = trackBarPeakWidthNominal.Value;
			StartMeasurement.isLaserFineAdjusted = true;
		}

		private void trackBarPeakWidthNominal_Scroll(object sender, EventArgs e)
		{
			lblPeakWidthNominal.Text = trackBarPeakWidthNominal.Value.ToString();
			if (laserFilter != null)
			{
				laserFilter.peakWidthNominal = trackBarPeakWidthNominal.Value;
			}
			StartMeasurement.adjustedMilpeakWidthNominal = trackBarPeakWidthNominal.Value;
			StartMeasurement.isLaserFineAdjusted = true;
		}

		private void btnUpdate_Click(object sender, EventArgs e)
		{
			ApplyAllFilters();
			Hide();
		}

		private void trackBarPeakWidthDelta_Scroll(object sender, EventArgs e)
		{
			lblPeakWidthDelta.Text = trackBarPeakWidthDelta.Value.ToString();
			if (laserFilter != null)
			{
				laserFilter.peakWidthDelta = trackBarPeakWidthDelta.Value;
			}
			StartMeasurement.adjustedMilpeakWidthDelta = trackBarPeakWidthDelta.Value;
			StartMeasurement.isLaserFineAdjusted = true;
		}

		private void trackBarMinContrast_Scroll(object sender, EventArgs e)
		{
			lblMinContrast.Text = trackBarMinContrast.Value.ToString();
			if (laserFilter != null)
			{
				laserFilter.minContrast = trackBarMinContrast.Value;
			}
			StartMeasurement.adjustedMilMinContrast = trackBarMinContrast.Value;
			StartMeasurement.isLaserFineAdjusted = true;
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
			}
		}
	}
}
