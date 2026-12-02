using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SiLite
{
	public partial class FormModelScreenTest : Form
	{
		public static GraphicModel.ModelInfo model;

		public FormModelScreenTest()
		{
			InitializeComponent();
		}

		private void btnAddLine_Click(object sender, EventArgs e)
		{
			if (model == null)
			{
				model = new GraphicModel.ModelInfo();
			}
			GraphicModel.Segment segment = new GraphicModel.Segment();
			segment.start_x = float.Parse(tbStartX.Text);
			segment.start_y = float.Parse(tbStartY.Text);
			segment.end_x = float.Parse(tbEndX.Text);
			segment.end_y = float.Parse(tbEndY.Text);
			model.segments.Add(segment);
			GraphicModel.graphicModel.Render(model);
		}

		private void btnAddCircle_Click(object sender, EventArgs e)
		{
			if (model == null)
			{
				model = new GraphicModel.ModelInfo();
			}
			GraphicModel.Circle circle = new GraphicModel.Circle();
			circle.center_x = float.Parse(tbCircleX.Text);
			circle.center_y = float.Parse(tbCircleY.Text);
			circle.radius = float.Parse(tbCircleR.Text);
			model.circles.Add(circle);
			GraphicModel.graphicModel.Render(model);
		}

		private void btnAddArc_Click(object sender, EventArgs e)
		{
			if (model == null)
			{
				model = new GraphicModel.ModelInfo();
			}
			GraphicModel.Arc arc = new GraphicModel.Arc();
			arc.center_x = float.Parse(tbArcX.Text);
			arc.center_y = float.Parse(tbArcY.Text);
			arc.radius = float.Parse(tbArcRadius.Text);
			arc.angle_start = float.Parse(tbArcStartAngle.Text);
			arc.angle_end = float.Parse(tbArcEndAngle.Text);
			model.arcs.Add(arc);
			GraphicModel.graphicModel.Render(model);
		}
	}
}
