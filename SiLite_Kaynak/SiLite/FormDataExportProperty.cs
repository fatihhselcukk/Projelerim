using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormDataExportProperty : Form
	{
		private FormDataExport formDataExport;

		public static FormDataExportProperty formDataExportProperty;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormDataExportProperty(FormDataExport form)
		{
			Location = lastPosition;
			InitializeComponent();
			formDataExport = form;
			formDataExportProperty = this;
			cbCoordinateSystem.Items.Clear();
			cbCoordinateSystem.DataSource = Enum.GetValues(typeof(DataExport.ShiftCoordinate));
		}

		private void FormCMDProperty_Load(object sender, EventArgs e)
		{
			tbFeatureName.Text = formDataExport.Name;
			if (formDataExport.dataExport != null)
			{
				cbXReversed.Checked = formDataExport.dataExport.xReversed;
				cbYReversed.Checked = formDataExport.dataExport.yReversed;
				cbSendRxValue.Checked = formDataExport.dataExport.sendRxData;
				cbSendRYValue.Checked = formDataExport.dataExport.sendRyData;
				tbZValue.Text = formDataExport.dataExport.zValue.ToString();
				tbXOffset.Text = formDataExport.dataExport.x_pos_offset.ToString();
				tbYOffset.Text = formDataExport.dataExport.y_pos_offset.ToString();
				tbAngOffset.Text = formDataExport.dataExport.r_ang_offset.ToString();
				tbXCoeff.Text = formDataExport.dataExport.xCoeff.ToString();
				tbYCoeff.Text = formDataExport.dataExport.yCoeff.ToString();
				tbRxOffset.Text = formDataExport.dataExport.rx_pos_offset.ToString();
				tbRyOffset.Text = formDataExport.dataExport.ry_pos_offset.ToString();
				tbCenterPointX.Text = formDataExport.dataExport.centerPointX.ToString();
				cbCoordinateSystem.SelectedItem = formDataExport.dataExport.enumShiftCoordinate;
				cbSendExportOK.Checked = formDataExport.dataExport.sendExportOK;
				cbSendXData.Checked = formDataExport.dataExport.sendXData;
				cbSendYValue.Checked = formDataExport.dataExport.sendYData;
				cbSendAngle.Checked = formDataExport.dataExport.sendAngleData;
				cbAngleReverse.Checked = formDataExport.dataExport.angleReversed;
				if (formDataExport.dataExport.patterns != null)
				{
					tbSelectedItem1.Text = formDataExport.dataExport.patterns[0].name;
				}
				else if (formDataExport.dataExport.model != null)
				{
					tbSelectedItem1.Text = formDataExport.dataExport.model.name;
				}
				tbFilePath.Text = formDataExport.dataExport.pipeConFilePath;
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
			formDataExport.Location = new Point(-50, formDataExport.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formDataExport.lblFeatureName.Text);
			if (string.IsNullOrEmpty(tbSelectedItem1.Text))
			{
				MessageBox.Show("Lütfen Data Export için geçerli bir nesne seçiniz !");
				return;
			}
			if (formDataExport.dataExport != null)
			{
				formDataExport.dataExport.xReversed = cbXReversed.Checked;
				formDataExport.dataExport.yReversed = cbYReversed.Checked;
				formDataExport.dataExport.sendRxData = cbSendRxValue.Checked;
				formDataExport.dataExport.sendRyData = cbSendRYValue.Checked;
				formDataExport.dataExport.zValue = double.Parse(tbZValue.Text);
				formDataExport.dataExport.x_pos_offset = double.Parse(tbXOffset.Text);
				formDataExport.dataExport.y_pos_offset = double.Parse(tbYOffset.Text);
				formDataExport.dataExport.r_ang_offset = double.Parse(tbAngOffset.Text);
				formDataExport.dataExport.xCoeff = double.Parse(tbXCoeff.Text);
				formDataExport.dataExport.yCoeff = double.Parse(tbYCoeff.Text);
				formDataExport.dataExport.rx_pos_offset = double.Parse(tbRxOffset.Text);
				formDataExport.dataExport.ry_pos_offset = double.Parse(tbRyOffset.Text);
				formDataExport.dataExport.centerPointX = double.Parse(tbCenterPointX.Text);
				formDataExport.dataExport.enumShiftCoordinate = (DataExport.ShiftCoordinate)cbCoordinateSystem.SelectedItem;
				formDataExport.dataExport.sendExportOK = cbSendExportOK.Checked;
				formDataExport.dataExport.sendXData = cbSendXData.Checked;
				formDataExport.dataExport.sendYData = cbSendYValue.Checked;
				formDataExport.dataExport.sendAngleData = cbSendAngle.Checked;
				formDataExport.dataExport.angleReversed = cbAngleReverse.Checked;
			}
			if (GraphicModel.graphicModel.listSelectedTypes.Count != 0)
			{
				string name = GraphicModel.graphicModel.listSelectedTypes[0].GetType().Name;
				if (name == "PatternMatcher")
				{
					PatternMatcher item = (PatternMatcher)GraphicModel.graphicModel.listSelectedTypes[0];
					if (formDataExport.dataExport.patterns == null)
					{
						formDataExport.dataExport.patterns = new List<PatternMatcher>();
					}
					formDataExport.dataExport.patterns.Clear();
					formDataExport.dataExport.patterns.Add(item);
				}
				if (name == "ModelFinder")
				{
					ModelFinder model = (ModelFinder)GraphicModel.graphicModel.listSelectedTypes[0];
					if (formDataExport.dataExport.model == null)
					{
						formDataExport.dataExport.model = model;
					}
				}
			}
			formDataExport.Name = tbFeatureName.Text;
			formDataExport.lblFeatureName.Text = formDataExport.Name;
			if (feature != null)
			{
				feature.Name = formDataExport.Name;
			}
			formDataExport.Location = new Point(-50, formDataExport.Location.Y);
			Close();
		}

		private void cbCommands_SelectedIndexChanged(object sender, EventArgs e)
		{
			GraphicModel.graphicModel.listSelectedTypes.Clear();
		}

		private void btnGetFile_Click(object sender, EventArgs e)
		{
			OpenFileDialog openFileDialog = new OpenFileDialog();
			openFileDialog.Title = "Bağlantı Dosyasını Seçin";
			openFileDialog.Filter = "Metin Dosyası (*.txt)|*.txt|Tüm Dosyalar (*.*)|*.*";
			if (openFileDialog.ShowDialog() == DialogResult.OK)
			{
				formDataExport.dataExport.pipeConFilePath = openFileDialog.FileName;
				tbFilePath.Text = formDataExport.dataExport.pipeConFilePath;
			}
		}

		private void btnDel1_Click(object sender, EventArgs e)
		{
		}
	}
}
