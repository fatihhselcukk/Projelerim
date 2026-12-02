using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Management;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormInitialize : Form
	{
		private ManagementObjectCollection mblist;

		private ManagementObjectSearcher mbs = new ManagementObjectSearcher("Select * From Win32_processor");

		public static License lic;

		private Timer progresTimer = new Timer();

		private Form1 mainForm;

		public static Rectangle workingArea;

		public FormInitialize()
		{
			InitializeComponent();
			mblist = mbs.Get();
			string text = "";
			foreach (ManagementObject item in mblist)
			{
				text = item["ProcessorID"].ToString();
			}
			progresTimer.Tick += progresTimer_Tick;
			// Lisans kontrolu kaldirildi.
			progresTimer.Start();
		}

		private void progresTimer_Tick(object sender, EventArgs e)
		{
			if (pBarInitialize.Value == 20)
			{
				progresTimer.Stop();
				Hide();
				mainForm = new Form1();
				mainForm.Show();
			}
			else if (pBarInitialize.Value <= 20)
			{
				pBarInitialize.Value++;
				pBarInitialize.Update();
			}
		}

		private void pBarInitialize_SizeChanged(object sender, EventArgs e)
		{
		}

		private void updateProgressBar()
		{
		}

		private void FormInıtialize_Load(object sender, EventArgs e)
		{
		}

		private void pnlLicense_Paint(object sender, PaintEventArgs e)
		{
			if (lic != null)
			{
				//e.Graphics.DrawString("Lisans :  " + lic.getLicenseType, new Font("Microsoft Sans Serif", 15f), new SolidBrush(Color.Black), new PointF(65f, 0f));
				//e.Graphics.DrawString("Sahibi :   " + lic.getLicenseOwnerID, new Font("Microsoft Sans Serif", 10f), new SolidBrush(Color.Black), new PointF(0f, 30f));
				//e.Graphics.DrawString("Süresi :   " + lic.expirationDate.getDay + " / " + lic.expirationDate.getMonth + " / " + lic.expirationDate.getYear, new Font("Microsoft Sans Serif", 10f), new SolidBrush(Color.Black), new PointF(0f, 60f));
			}
		}
	}
}
