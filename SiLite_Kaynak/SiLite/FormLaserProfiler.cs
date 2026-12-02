using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	[Serializable]
	public partial class FormLaserProfiler : Form
	{
		public new string Name = "";

		public FeatureType Type;

		public string subFeature = "";

		public Distance distance;

		public bool selectedDraw;

		private bool dragIsActive;

		private Point MouseFirstDownPoint;

		public int index;

		public LaserProfiler laserProfiler;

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
			laserProfiler = laserProfiler,
			Name = Name,
			Type = Type,
			index = index
		};

		public FormLaserProfiler()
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

		private void RemoveType()
		{
			if (laserProfiler.pntsRegression.objGeometry != null)
			{
				switch (laserProfiler.pntsRegression.objGeometry.GetType().Name)
				{
				case "Segment":
					GraphicModel.graphicModel.modelInfo.segments.Remove((GraphicModel.Segment)laserProfiler.pntsRegression.objGeometry);
					break;
				case "Circle":
					GraphicModel.graphicModel.modelInfo.circles.Remove((GraphicModel.Circle)laserProfiler.pntsRegression.objGeometry);
					break;
				case "Arc":
					GraphicModel.graphicModel.modelInfo.arcs.Remove((GraphicModel.Arc)laserProfiler.pntsRegression.objGeometry);
					break;
				}
			}
		}

		private void pnlDelete_Click(object sender, EventArgs e)
		{
			if (DialogResult.OK == MessageBox.Show(lblFeatureName.Text + " İsimli Adımı Silmek İstediğinizden Emin misiniz ?", "UYARI", MessageBoxButtons.OKCancel))
			{
				try
				{
					if (laserProfiler == null)
					{
						return;
					}
					if (laserProfiler.pntsRegression.objGeometry != null)
					{
						RemoveType();
					}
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
			FormLaserProfilerProperty formLaserProfilerProperty = new FormLaserProfilerProperty(this);
			formLaserProfilerProperty.Show();
			formLaserProfilerProperty.TopLevel = true;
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

		private void FormPointsToSegment_DoubleClick(object sender, EventArgs e)
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
			if (!NewReferenceForm.isModelScreenEnable)
			{
				if (laserProfiler != null)
				{
					if (laserProfiler.pntsRegression.roi != null)
					{
						NewReferenceForm.newReferenceForm.SelectedRoi = laserProfiler.pntsRegression.roi;
						NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected = true;
					}
					else
					{
						NewReferenceForm.newReferenceForm.SelectedRoi = null;
					}
					if (laserProfiler.pntsRegression.polygon != null)
					{
						NewReferenceForm.newReferenceForm.tempPoints.Clear();
						NewReferenceForm.newReferenceForm.tempPoints.AddRange(laserProfiler.pntsRegression.polygon.Points);
						laserProfiler.LaserON();
					}
					else
					{
						NewReferenceForm.newReferenceForm.tempPoints.Clear();
					}
				}
			}
			else
			{
				SendToTriPropertyForm();
				if (laserProfiler != null)
				{
					GraphicModel.graphicModel.selectedGeometry = laserProfiler.pntsRegression.objGeometry;
					GraphicModel.graphicModel.UpdateMultiSelection();
				}
			}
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
			else if (FormStereoTriangulationProperty.formStereoTriProperty != null && FormStereoTriangulationProperty.selectedTextBox != null)
			{
				FormStereoTriangulationProperty.selectedTextBox.Text = Name;
			}
		}

		private void FormPointsToSegment_Paint(object sender, PaintEventArgs e)
		{
			if (selectedDraw)
			{
				e.Graphics.DrawRectangle(Pens.LimeGreen, 52, 1, 497, Height - 2);
			}
		}

		private void FormPointsToRegression_Load(object sender, EventArgs e)
		{
			if (laserProfiler != null && laserProfiler.pntsRegression.points != null)
			{
				lblNumPoints.Text = laserProfiler.pntsRegression.points.Length.ToString();
			}
		}
	}
}
