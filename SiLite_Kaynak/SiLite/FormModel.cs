using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	[Serializable]
	public partial class FormModel : Form
	{
		public new string Name = "";

		public FeatureType Type;

		public string subFeature = "";

		public Distance distance;

		private bool selectedDraw;

		private bool dragIsActive;

		private Point MouseFirstDownPoint;

		public List<ModelFinder> modelFinder;

		public int index;

		public bool selected
		{
			get
			{
				return selectedDraw;
			}
			set
			{
				selectedDraw = value;
				if (InvokeRequired)
				{
					Invoke((MethodInvoker)(() =>
					{
						Refresh();
					}));
				}
				else
				{
					Refresh();
				}
			}
		}

		public Feature getFeature => new Feature
		{
			modelFinder = modelFinder,
			Name = Name,
			Type = Type,
			index = index
		};

		public FormModel()
		{
			InitializeComponent();
		}

		private void FormFeature_MouseDown(object sender, MouseEventArgs e)
		{
			if ((Control.ModifierKeys != Keys.Shift || e.Button != MouseButtons.Left) && e.Button == MouseButtons.Left)
			{
				dragIsActive = true;
				MouseFirstDownPoint = e.Location;
			}
		}

		private void FormFeature_MouseMove(object sender, MouseEventArgs e)
		{
			if (dragIsActive)
			{
				Left = e.X + Left - MouseFirstDownPoint.X;
			}
			if (Location.X >= 0)
			{
				Left = 0;
				dragIsActive = false;
			}
			if (Location.X <= -120)
			{
				Left = -120;
				dragIsActive = false;
			}
		}

		private void FormFeature_MouseUp(object sender, MouseEventArgs e)
		{
			dragIsActive = false;
			if (Location.X > -25 && Location.X < 0)
			{
				Left = 0;
			}
			if (Location.X < -25 && Location.X > -80)
			{
				Left = -50;
			}
			if (Location.X < -80 && Location.X > -120)
			{
				Left = -120;
			}
		}

		private void pnlDelete_Paint(object sender, PaintEventArgs e)
		{
		}

		private void pnlDelete_Click(object sender, EventArgs e)
		{
			if (DialogResult.OK == MessageBox.Show(lblFeatureName.Text + " İsimli Adımı Silmek İstediğinizden Emin misiniz ?", "UYARI", MessageBoxButtons.OKCancel))
			{
				try
				{
					NewReferenceForm.newReferenceForm.reff.listFeatures.Remove(NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == lblFeatureName.Text));
					if (modelFinder != null && !string.IsNullOrEmpty(modelFinder[0].tempModelFinderPath))
					{
						File.Delete(modelFinder[0].tempModelFinderPath);
					}
					NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
					NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
					NewReferenceForm.newReferenceForm.AddPanelToForms(new FormFeature());
					DahsBoardForm.dashBoardForm.CreateProgrammingFeatures(NewReferenceForm.newReferenceForm.reff.listFeatures);
					_ = distance;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
				Close();
			}
			else
			{
				Location = new Point(-50, Location.Y);
			}
		}

		private void pnlChange_Click(object sender, EventArgs e)
		{
			FormModelProperty formModelProperty = new FormModelProperty(this);
			if (modelFinder != null)
			{
				if (modelFinder[0].roi != null)
				{
					NewReferenceForm.newReferenceForm.SelectedRoi = modelFinder[0].roi;
					NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected = true;
				}
				else if (modelFinder[0].circleMarker != null)
				{
					NewReferenceForm.newReferenceForm.SelectedCircleMarker = modelFinder[0].circleMarker;
					NewReferenceForm.newReferenceForm.SelectedCircleMarker.isMarkerSelected = true;
				}
			}
			formModelProperty.Show();
			formModelProperty.TopLevel = true;
		}

		private void pnlDelete_Paint_1(object sender, PaintEventArgs e)
		{
		}

		private void pnlChange_Paint(object sender, PaintEventArgs e)
		{
		}

		private void lblPosX_Click(object sender, EventArgs e)
		{
		}

		private void FormModel_DoubleClick(object sender, EventArgs e)
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			if (modelFinder[0].roi != null)
			{
				NewReferenceForm.newReferenceForm.SelectedRoi = modelFinder[0].roi;
				NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected = true;
			}
			else
			{
				NewReferenceForm.newReferenceForm.SelectedRoi = null;
			}
			if (modelFinder[0].circleMarker != null)
			{
				NewReferenceForm.newReferenceForm.SelectedCircleMarker = modelFinder[0].circleMarker;
				NewReferenceForm.newReferenceForm.SelectedCircleMarker.isMarkerSelected = true;
			}
			else
			{
				NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			}
			SendToTriPropertyForm();
			GraphicModel.graphicModel.selectedGeometry = modelFinder[0];
			GraphicModel.graphicModel.UpdateMultiSelection();
			NewReferenceForm.SelectedFeature = getFeature;
			selectedDraw = true;
			if (InvokeRequired)
			{
				Invoke((MethodInvoker)(() =>
				{
					Refresh();
				}));
			}
			else
			{
				Refresh();
			}
		}

		private void SendToTriPropertyForm()
		{
			if (FormPlaneProperty.formPlaneProperty != null && FormPlaneProperty.selectedListBox != null)
			{
				FormPlaneProperty.selectedListBox.Items.Add(Name);
			}
		}

		private void FormModel_Paint(object sender, PaintEventArgs e)
		{
			if (selectedDraw)
			{
				e.Graphics.DrawRectangle(Pens.LimeGreen, 52, 1, 497, Height - 2);
			}
		}
	}
}
