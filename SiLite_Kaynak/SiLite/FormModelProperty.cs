using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormModelProperty : Form
	{
		private FormModel formModel;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormModelProperty(FormModel form)
		{
			Location = lastPosition;
			InitializeComponent();
			formModel = form;
			for (int i = 0; i < StartMeasurement.listCameras.Count; i++)
			{
				cbSelectedCam.Items.Add(StartMeasurement.listCameras[i].camInfo.name);
			}
			cbSearchShape.Items.AddRange(Enum.GetValues(typeof(enumModelSearchShape)).Cast<object>().ToArray());
			LoadScannerLights();
		}

		private void LoadScannerLights()
		{
			cbTypesLights.Items.Clear();
			if (Devices.dev.listScanners != null)
			{
				for (int i = 0; i < Devices.dev.listScanners.Count; i++)
				{
					cbTypesLights.Items.Add(Devices.dev.listScanners[i].Name);
				}
			}
			cbTypesLights.Items.Add("PLC_LED");
		}

		private void FormModelProperty_Load(object sender, EventArgs e)
		{
			cbAccuracy.Items.Clear();
			cbAccuracy.DataSource = Enum.GetValues(typeof(patternAccuracy));
			tbFeatureName.Text = formModel.lblFeatureName.Text;
			cbModels.Items.Clear();
			for (int i = 0; i < formModel.modelFinder.Count; i++)
			{
				cbModels.Items.Add(formModel.modelFinder[i].name);
				cbModels.SelectedIndex = 0;
			}
			_ = formModel.modelFinder[cbModels.SelectedIndex];
			if (formModel.modelFinder != null)
			{
				tbAcceptenceLevel.Text = formModel.modelFinder[cbModels.SelectedIndex].acceptenceLevel.ToString();
				cbSelectedCam.SelectedText = formModel.modelFinder[cbModels.SelectedIndex].whichCamera.name;
				if (formModel.modelFinder[cbModels.SelectedIndex].useHdrImage)
				{
					cbUseHdrImage.Checked = true;
				}
				else
				{
					cbUseHdrImage.Checked = false;
				}
				tbSmoothnessVal.Text = formModel.modelFinder[0].smoothness.ToString();
				cbSelectedCam.SelectedText = formModel.modelFinder[0].whichCamera.name;
				if (formModel.modelFinder[cbModels.SelectedIndex].roi != null)
				{
					tbRoiID.Text = formModel.modelFinder[cbModels.SelectedIndex].roi.getRoiID;
				}
				else if (formModel.modelFinder[0].circleMarker != null)
				{
					btnDefineModel.Text = "Execute Marker";
				}
				tbRadius.Text = formModel.modelFinder[0].targetRadius.ToString();
				tbFindNumber.Text = formModel.modelFinder[0].targetNmodelSearch.ToString();
				tbSagittaTol.Text = formModel.modelFinder[0].sagitta_tolerance.ToString();
				tbSeperationXY.Text = formModel.modelFinder[0].seperationXY.ToString();
				cbSearchShape.SelectedItem = Enum.Parse(typeof(enumModelSearchShape), formModel.modelFinder[0].searchType.ToString());
				if (formModel.modelFinder[0].searchType == enumModelSearchShape.Circle)
				{
					grpBoxCircle.Enabled = true;
				}
				tbMaxScaleFactor.Text = formModel.modelFinder[0].maxScaleFactor.ToString();
				cbExecuteCircleMarker.Checked = formModel.modelFinder[0].executeCircleMarker;
				if (!string.IsNullOrEmpty(formModel.modelFinder[cbModels.SelectedIndex].illuminationType))
				{
					cbTypesLights.SelectedItem = formModel.modelFinder[cbModels.SelectedIndex].illuminationType;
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
			formModel.Location = new Point(-50, formModel.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (formModel.modelFinder[cbModels.SelectedIndex] != null)
			{
				formModel.lblSearchResult.Text = formModel.modelFinder[0].result.ToString();
				formModel.modelFinder[cbModels.SelectedIndex].acceptenceLevel = int.Parse(tbAcceptenceLevel.Text);
				formModel.modelFinder[cbModels.SelectedIndex].smoothness = int.Parse(tbSmoothnessVal.Text);
				if (cbUseHdrImage.Checked)
				{
					formModel.modelFinder[cbModels.SelectedIndex].useHdrImage = true;
				}
				else
				{
					formModel.modelFinder[cbModels.SelectedIndex].useHdrImage = false;
				}
				if (cbAccuracy.SelectedItem != null)
				{
					formModel.modelFinder[cbModels.SelectedIndex].selectedAccuracy = (patternAccuracy)cbAccuracy.SelectedItem;
				}
				formModel.modelFinder[0].seperationXY = double.Parse(tbSeperationXY.Text);
				int num = StartMeasurement.listCameras.FindIndex((Camera x) => x.camInfo.name == (string)cbSelectedCam.SelectedItem);
				if (num != -1)
				{
					formModel.modelFinder[cbModels.SelectedIndex].whichCamera = StartMeasurement.listCameras[num].camInfo;
				}
				formModel.modelFinder[0].searchType = (enumModelSearchShape)cbSearchShape.SelectedItem;
				formModel.modelFinder[0].targetRadius = double.Parse(tbRadius.Text);
				formModel.modelFinder[0].targetNmodelSearch = int.Parse(tbFindNumber.Text);
				formModel.modelFinder[0].sagitta_tolerance = double.Parse(tbSagittaTol.Text);
				formModel.modelFinder[0].maxScaleFactor = double.Parse(tbMaxScaleFactor.Text);
				formModel.modelFinder[0].executeCircleMarker = cbExecuteCircleMarker.Checked;
				if (cbTypesLights.SelectedItem != null)
				{
					formModel.modelFinder[cbModels.SelectedIndex].illuminationType = (string)cbTypesLights.SelectedItem;
				}
			}
			formModel.Name = tbFeatureName.Text;
			formModel.modelFinder[0].name = tbFeatureName.Text;
			formModel.lblFeatureName.Text = formModel.Name;
			NewReferenceForm.newReferenceForm.SelectedRoi = null;
			NewReferenceForm.newReferenceForm.SelectedCircleMarker = null;
			formModel.Location = new Point(-50, formModel.Location.Y);
			Close();
		}

		private void btnGetRoi_Click(object sender, EventArgs e)
		{
			if (NewReferenceForm.newReferenceForm.SelectedRoi == null || !NewReferenceForm.newReferenceForm.SelectedRoi.isRoiSelected)
			{
				MessageBox.Show("Lütfen Kenar Yakalamak için Roi veya Circle Marker Seçiniz !!!");
				return;
			}
			if (cbModels.SelectedItem != null)
			{
				formModel.modelFinder[cbModels.SelectedIndex].roi = NewReferenceForm.newReferenceForm.SelectedRoi;
				tbRoiID.Text = formModel.modelFinder[cbModels.SelectedIndex].roi.getRoiID;
				formModel.modelFinder[cbModels.SelectedIndex].roi.modFinder = formModel.modelFinder[cbModels.SelectedIndex];
				btnGetRoi.BackColor = Color.LimeGreen;
			}
			NewReferenceForm.newReferenceForm.btnRoi.BackColor = Color.FromArgb(36, 36, 49);
			NewReferenceForm.newReferenceForm.btnCircleMarker.BackColor = Color.FromArgb(36, 36, 49);
		}

		private void btnDefineModel_Click(object sender, EventArgs e)
		{
			if (cbModels.SelectedItem == null)
			{
				return;
			}
			if (formModel.modelFinder[cbModels.SelectedIndex].roi == null)
			{
				MessageBox.Show("Lütfen önce Roi seçimini yapınız.");
				return;
			}
			double num = 0.0;
			if (StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera != null && StartMeasurement.SelectedCamera.isCameraOnline)
			{
				if (cbModels.SelectedItem == null)
				{
					MessageBox.Show("Lütfen Tanıtmak istediğiniz modeli seçiniz !!!");
					return;
				}
				num = formModel.modelFinder[cbModels.SelectedIndex].DefineModelFinder(StartMeasurement.SelectedCamera.getImage);
				if (num != 0.0)
				{
					formModel.modelFinder[cbModels.SelectedIndex].isModelNeedUpdate = true;
				}
			}
			formModel.modelFinder[cbModels.SelectedIndex].whichCamera = StartMeasurement.SelectedCamera.camInfo;
			tbModelResult.Text = num.ToString();
			tbNfoundModel.Text = formModel.modelFinder[cbModels.SelectedIndex].numberOfModelFind.ToString();
		}

		private void cbUseHdrImage_CheckedChanged(object sender, EventArgs e)
		{
		}

		private void cbSearchShape_SelectedIndexChanged(object sender, EventArgs e)
		{
			if ((enumModelSearchShape)cbSearchShape.SelectedItem == enumModelSearchShape.Circle)
			{
				grpBoxCircle.Enabled = true;
				formModel.modelFinder[0].searchType = enumModelSearchShape.Circle;
			}
			else
			{
				grpBoxCircle.Enabled = false;
				formModel.modelFinder[0].searchType = enumModelSearchShape.Default;
			}
		}

		private void btnAddPattern_Click(object sender, EventArgs e)
		{
			if (formModel.modelFinder != null)
			{
				formModel.modelFinder.Add(new ModelFinder());
				formModel.modelFinder.Last().name = formModel.modelFinder[0].name;
				ModelFinder modelFinder = formModel.modelFinder.Last();
				modelFinder.name = modelFinder.name + "_" + formModel.modelFinder.Last().index_number;
				formModel.modelFinder.Last().whichCamera = formModel.modelFinder[0].whichCamera;
				cbModels.Items.Clear();
				for (int i = 0; i < formModel.modelFinder.Count; i++)
				{
					cbModels.Items.Add(formModel.modelFinder[i].name);
				}
			}
		}

		private void cbModels_SelectedIndexChanged(object sender, EventArgs e)
		{
			if (formModel.modelFinder[cbModels.SelectedIndex] != null)
			{
				tbAcceptenceLevel.Text = formModel.modelFinder[cbModels.SelectedIndex].acceptenceLevel.ToString();
				cbSelectedCam.SelectedText = formModel.modelFinder[cbModels.SelectedIndex].whichCamera.name;
				if (formModel.modelFinder[cbModels.SelectedIndex].useHdrImage)
				{
					cbUseHdrImage.Checked = true;
				}
				else
				{
					cbUseHdrImage.Checked = false;
				}
				if (formModel.modelFinder[cbModels.SelectedIndex].roi != null)
				{
					tbRoiID.Text = formModel.modelFinder[cbModels.SelectedIndex].roi.getRoiID;
				}
				_ = formModel.modelFinder[cbModels.SelectedIndex].selectedAccuracy;
				cbAccuracy.SelectedItem = formModel.modelFinder[cbModels.SelectedIndex].selectedAccuracy;
				if (formModel.modelFinder[cbModels.SelectedIndex] != null && formModel.modelFinder[cbModels.SelectedIndex].roi != null)
				{
					NewReferenceForm.newReferenceForm.SelectedRoi = formModel.modelFinder[cbModels.SelectedIndex].roi;
				}
			}
		}
	}
}
