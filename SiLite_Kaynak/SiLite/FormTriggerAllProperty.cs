using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormTriggerAllProperty : Form
	{
		private FormTriggerAll formTriggerAll;

		private static Point lastPosition;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		public FormTriggerAllProperty(FormTriggerAll form)
		{
			Location = lastPosition;
			InitializeComponent();
			formTriggerAll = form;
		}

		private void formDataMatrixProperty_Load(object sender, EventArgs e)
		{
			tbFeatureName.Text = formTriggerAll.lblFeatureName.Text;
			clbCameras.Items.Clear();
			List<PiCamera> list = Devices.dev?.listPiCameras;
			if (list == null || list.Count == 0)
			{
				clbCameras.Items.Add("(Pi kamera tanımlı değil)");
				return;
			}
			List<string> list2 = formTriggerAll.triggerAll?.selectedCameraNames ?? new List<string>();
			foreach (PiCamera item in list)
			{
				bool isChecked = list2.Contains(item.Name);
				clbCameras.Items.Add(item.Name, isChecked);
			}
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formTriggerAll.triggerAll == null)
			{
				formTriggerAll.triggerAll = new TriggerAll();
			}
			List<string> list = new List<string>();
			foreach (object checkedItem in clbCameras.CheckedItems)
			{
				list.Add(checkedItem.ToString());
			}
			formTriggerAll.triggerAll.selectedCameraNames = list;
			formTriggerAll.Name = tbFeatureName.Text;
			formTriggerAll.triggerAll.name = tbFeatureName.Text;
			formTriggerAll.lblFeatureName.Text = formTriggerAll.Name;
			formTriggerAll.lblSearchResult.Text = ((list.Count > 0) ? $"{list.Count} kamera seçili" : "—");
			formTriggerAll.Location = new Point(-50, formTriggerAll.Location.Y);
			Close();
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formTriggerAll.Location = new Point(-50, formTriggerAll.Location.Y);
			Close();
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
	}
}
