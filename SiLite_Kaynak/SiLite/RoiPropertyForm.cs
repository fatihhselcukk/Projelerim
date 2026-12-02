using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class RoiPropertyForm : Form
	{
		public static RoiPropertyForm roiPropertyForm;

		private ROI openedROI;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		public RoiPropertyForm()
		{
			InitializeComponent();
		}

		public RoiPropertyForm(ROI roi)
		{
			InitializeComponent();
			roiPropertyForm = this;
			openedROI = roi;
			LoadDefault();
			cbEdgeType.SelectedItem = roi.EdgeDetectType;
			cbSearchDirection.SelectedItem = roi.SearchDirection;
			cbEdgeFinderFunctions.SelectedItem = roi.EdgeFinderType;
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

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			Close();
		}

		private void MultiMeasurementForm_Load(object sender, EventArgs e)
		{
		}

		private void LoadDefault()
		{
			foreach (object value in Enum.GetValues(typeof(EdgeDetectAlgorithmEnum)))
			{
				cbEdgeType.Items.Add(value);
			}
			foreach (object value2 in Enum.GetValues(typeof(SearchDirectionEnum)))
			{
				cbSearchDirection.Items.Add(value2);
			}
			foreach (object value3 in Enum.GetValues(typeof(EdgeDetectTypeEnum)))
			{
				cbEdgeFinderFunctions.Items.Add(value3);
			}
			tbSubRegionSize.Text = openedROI.subRegionNumber.ToString();
			tbEdgeValueMin.Text = openedROI.edgeValueMin.ToString();
			tbEdgeSmoothness.Text = openedROI.edgeSmoothness.ToString();
			tbAngle.Text = openedROI.angle.ToString();
			if (openedROI.leftFallingEdgePoint != null)
			{
				tbFallingEdgeDistance.Text = openedROI.leftFallingEdgePoint.maxEdgeDistance.ToString();
			}
			if (openedROI.rightFallingEdgePoint != null)
			{
				tbFallingEdgeDistance.Text = openedROI.rightFallingEdgePoint.maxEdgeDistance.ToString();
			}
		}

		private void btnDeleteRoi_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("Seçili Olan ROI yi Silmek İstediğinizden Emin Misiniz ?", "UYARI", MessageBoxButtons.OKCancel) != DialogResult.OK)
			{
				return;
			}
			try
			{
				int num = NewReferenceForm.newReferenceForm.reff.ListRois.FindIndex((ROI x) => x.getRoiID == openedROI.getRoiID);
				if (num != -1)
				{
					NewReferenceForm.newReferenceForm.reff.ListRois.RemoveAt(num);
				}
				else
				{
					NewReferenceForm.newReferenceForm.SelectedRoi = null;
				}
				Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			try
			{
				openedROI.subRegionNumber = int.Parse(tbSubRegionSize.Text);
				openedROI.edgeValueMin = float.Parse(tbEdgeValueMin.Text);
				openedROI.edgeSmoothness = int.Parse(tbEdgeSmoothness.Text);
				openedROI.angle = double.Parse(tbAngle.Text);
				if (openedROI.leftFallingEdgePoint != null)
				{
					openedROI.leftFallingEdgePoint.maxEdgeDistance = float.Parse(tbFallingEdgeDistance.Text);
				}
				if (openedROI.rightFallingEdgePoint != null)
				{
					openedROI.rightFallingEdgePoint.maxEdgeDistance = float.Parse(tbFallingEdgeDistance.Text);
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
			}
			NewReferenceForm.newReferenceForm.pBoxProfile.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.pBoxProfile.Refresh();
			}));
			Close();
		}

		private void cbEdgeType_SelectedIndexChanged(object sender, EventArgs e)
		{
			openedROI.EdgeDetectType = (EdgeDetectAlgorithmEnum)cbEdgeType.SelectedItem;
		}

		private void cbSearchDirection_SelectedIndexChanged(object sender, EventArgs e)
		{
			openedROI.SearchDirection = (SearchDirectionEnum)cbSearchDirection.SelectedItem;
		}

		private void cbEdgeFinderFunctions_SelectedIndexChanged(object sender, EventArgs e)
		{
			openedROI.EdgeFinderType = (EdgeDetectTypeEnum)cbEdgeFinderFunctions.SelectedItem;
		}

		private void tbSubRegionSize_TextChanged(object sender, EventArgs e)
		{
		}

		private void tbEdgeValueMin_TextChanged(object sender, EventArgs e)
		{
		}

		private void tbEdgeSmoothness_TextChanged(object sender, EventArgs e)
		{
		}
	}
}
