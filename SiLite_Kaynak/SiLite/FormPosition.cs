using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	[Serializable]
	public partial class FormPosition : Form
	{
		public ROI measurementROI;

		public new string Name = "";

		public FeatureType Type;

		public string subFeature = "";

		public Distance distance;

		private bool selectedDraw;

		private bool dragIsActive;

		private Point MouseFirstDownPoint;

		public Position position;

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
			position = position,
			Name = Name,
			Type = Type,
			index = index
		};

		public FormPosition()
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
					NewReferenceForm.newReferenceForm.reff.listFeatures.Remove(NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == lblFeatureName.Text));
					NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
					NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
					DahsBoardForm.dashBoardForm.CreateProgrammingFeatures(NewReferenceForm.newReferenceForm.reff.listFeatures);
					_ = distance;
				}
				catch (Exception ex)
				{
					MessageBox.Show(ex.Message);
				}
				NewReferenceForm.newReferenceForm.pBoxProfile.Refresh();
				Close();
			}
			else
			{
				Location = new Point(-50, Location.Y);
			}
		}

		private void pnlChange_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Konumu Güncellemek İstediğinizden Emin misiniz ?", "UYARI - KONUM DÜZELTME", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
			{
				return;
			}
			position.xPosition = StartMeasurement.xScaleValue;
			position.zPosition = StartMeasurement.zScaleValue;
			position.yPosition = StartMeasurement.yScaleValue;
			selectedDraw = true;
			lblPosX.Text = position.xPosition.ToString();
			lblPosY.Text = position.yPosition.ToString();
			lblPosZ.Text = position.zPosition.ToString();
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
			Location = new Point(-50, Location.Y);
		}

		private void pnlDelete_Paint_1(object sender, PaintEventArgs e)
		{
		}

		private void pnlChange_Paint(object sender, PaintEventArgs e)
		{
		}

		private void FormPosition_DoubleClick(object sender, EventArgs e)
		{
			NewReferenceForm.newReferenceForm.DeSelectOthers();
			NewReferenceForm.newReferenceForm.selectedRoiID = "";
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
			GoPosDirectly(position);
		}

		private void FormPosition_Paint(object sender, PaintEventArgs e)
		{
			if (selectedDraw)
			{
				e.Graphics.DrawRectangle(Pens.LimeGreen, 52, 1, 497, Height - 2);
			}
		}

		public void GoPosDirectly(Position pos)
		{
			if (MessageBox.Show($"Lazer Kafa X-Z Ekseninde - X : {pos.xPosition.ToString()} - Z : {pos.zPosition.ToString()} Pozisyonuna Gidecektir. Çarpışma Riski Olmadığından Emin Olunuz", "UYARI - ÇARPIŞMA RİSKİ", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
			{
				if (!position.yPosEnable)
				{
					StartMeasurement.startMeasurement.GoPos(pos);
				}
				else
				{
					StartMeasurement.startMeasurement.GoYAxis(pos.yPosition);
				}
			}
		}

		private void lblPosY_DoubleClick(object sender, EventArgs e)
		{
			if (!position.yPosEnable)
			{
				position.yPosEnable = true;
				lblPosY.ForeColor = Color.Lime;
				lblPosX.ForeColor = Color.Silver;
				lblPosZ.ForeColor = Color.Silver;
			}
			else
			{
				position.yPosEnable = false;
				lblPosY.ForeColor = Color.Silver;
				lblPosX.ForeColor = Color.Lime;
				lblPosZ.ForeColor = Color.Lime;
			}
		}

		private void FormPosition_Load(object sender, EventArgs e)
		{
			if (position.yPosEnable)
			{
				lblPosY.ForeColor = Color.Lime;
				lblPosX.ForeColor = Color.Silver;
				lblPosZ.ForeColor = Color.Silver;
			}
			else
			{
				lblPosY.ForeColor = Color.Silver;
				lblPosX.ForeColor = Color.Lime;
				lblPosZ.ForeColor = Color.Lime;
			}
		}
	}
}
