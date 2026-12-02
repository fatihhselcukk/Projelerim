using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	[Serializable]
	public partial class FormCircle : Form
	{
		public new string Name = "";

		public FeatureType Type;

		public string subFeature = "";

		public Distance distance;

		public GraphicModel.Arc[] arcs;

		public string selectedCam = "";

		public string selectedLight = "";

		public string imageSavePath = "";

		private bool selectedDraw;

		private bool dragIsActive;

		private Point MouseFirstDownPoint;

		public int index;

		public GraphicModel.Circle circle;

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
			circle = circle,
			Name = Name,
			Type = Type,
			index = index
		};

		public FormCircle()
		{
			InitializeComponent();
		}

		private void FormFeature_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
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
					Feature feat = NewReferenceForm.newReferenceForm.reff.listFeatures.FirstOrDefault((Feature x) => x.Name == lblFeatureName.Text);
					if (feat == null || feat.circle == null || GraphicModel.graphicModel.modelInfo == null)
					{
						return;
					}
					GraphicModel.Circle circle = GraphicModel.graphicModel.modelInfo.circles.FirstOrDefault((GraphicModel.Circle x) => x.center_x == feat.circle.center_x);
					if (circle == null)
					{
						return;
					}
					GraphicModel.graphicModel.modelInfo.circles.Remove(circle);
					NewReferenceForm.newReferenceForm.reff.listFeatures.Remove(NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == lblFeatureName.Text));
					NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
					NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
					DahsBoardForm.dashBoardForm.CreateProgrammingFeatures(NewReferenceForm.newReferenceForm.reff.listFeatures);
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

		private void FormPointsToSegment_Paint(object sender, PaintEventArgs e)
		{
			if (selectedDraw)
			{
				e.Graphics.DrawRectangle(Pens.LimeGreen, 52, 1, 497, Height - 2);
			}
		}

		private void FormCircle_DoubleClick(object sender, EventArgs e)
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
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
			if (!NewReferenceForm.isModelScreenEnable)
			{
				return;
			}
			if (MeasurementForm.measurementForm != null)
			{
				GraphicModel.graphicModel.selectedGeometry = circle;
				GraphicModel.graphicModel.UpdateMultiSelection();
				return;
			}
			for (int num = 0; num < circle.arcs.Length; num++)
			{
				GraphicModel.graphicModel.listSelectedTypes.Add(circle.arcs[num]);
				GraphicModel.graphicModel.Render();
			}
		}
	}
}
