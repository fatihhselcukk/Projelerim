using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormPrintOutProperty : Form
	{
		private FormPrintOut formPrintOut;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormPrintOutProperty(FormPrintOut form)
		{
			Location = lastPosition;
			InitializeComponent();
			formPrintOut = form;
		}

		private void formDataMatrixProperty_Load(object sender, EventArgs e)
		{
			tbFeatureName.Text = formPrintOut.lblFeatureName.Text;
			if (formPrintOut.printOut != null)
			{
				tbPrinterIp.Text = formPrintOut.printOut.printerIp;
				if (!string.IsNullOrWhiteSpace(formPrintOut.printOut.templateFileName))
				{
					tbFilePath.Text = formPrintOut.printOut.templateFileName;
				}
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
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formPrintOut.Location = new Point(-50, formPrintOut.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formPrintOut.printOut != null)
			{
				formPrintOut.lblSearchResult.Text = formPrintOut.printOut.result.ToString();
				formPrintOut.printOut.printerIp = tbPrinterIp.Text;
				formPrintOut.printOut.templateFileName = GetTemplateFileNameFromTextBox();
			}
			formPrintOut.Name = tbFeatureName.Text;
			formPrintOut.printOut.name = tbFeatureName.Text;
			formPrintOut.lblFeatureName.Text = formPrintOut.Name;
			formPrintOut.Location = new Point(-50, formPrintOut.Location.Y);
			Close();
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			try
			{
				string templateFileNameFromTextBox = GetTemplateFileNameFromTextBox();
				string text = Path.Combine(Application.StartupPath, templateFileNameFromTextBox);
				tbFilePath.Text = templateFileNameFromTextBox;
				if (formPrintOut.printOut != null)
				{
					formPrintOut.printOut.templateFileName = templateFileNameFromTextBox;
				}
				if (!File.Exists(text))
				{
					File.WriteAllText(text, string.Empty);
				}
				Process.Start("notepad.exe", text);
			}
			catch (Exception ex)
			{
				MessageBox.Show("Template dosyasi acilirken hata olustu: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Hand);
			}
		}

		private string GetTemplateFileNameFromTextBox()
		{
			string text = (tbFilePath.Text ?? string.Empty).Trim();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = "zebra_label_template.txt";
			}
			else if (string.IsNullOrWhiteSpace(Path.GetExtension(text)))
			{
				text += ".txt";
			}
			return Path.GetFileName(text);
		}
	}
}
