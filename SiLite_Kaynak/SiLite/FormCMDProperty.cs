using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormCMDProperty : Form
	{
		private FormCMD formCMD;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormCMDProperty(FormCMD form)
		{
			Location = lastPosition;
			InitializeComponent();
			formCMD = form;
			tbFeatureName.Text = form.lblFeatureName.Text;
		}

		private void FormCMDProperty_Load(object sender, EventArgs e)
		{
			if (!string.IsNullOrEmpty(formCMD.cmd.command))
			{
				cbCommands.SelectedItem = formCMD.cmd.command;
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
			formCMD.Location = new Point(-50, formCMD.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formCMD.lblFeatureName.Text);
			if (cbCommands.SelectedItem.ToString() == "")
			{
				MessageBox.Show("Lütfen Bir Komut Seçiniz !!!");
				return;
			}
			feature.cmd.command = (string)cbCommands.SelectedItem;
			formCMD.Name = tbFeatureName.Text;
			formCMD.lblFeatureName.Text = formCMD.Name;
			if (feature != null)
			{
				feature.Name = formCMD.Name;
			}
			formCMD.Location = new Point(-50, formCMD.Location.Y);
			Close();
		}

		private void cbCommands_SelectedIndexChanged(object sender, EventArgs e)
		{
		}
	}
}
