using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormMoveFeature : Form
	{
		private List<Feature> features;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FormMoveFeature(List<Feature> features)
		{
			Location = lastPosition;
			InitializeComponent();
			this.features = features;
			LoadFeatures();
		}

		private void LoadFeatures()
		{
			cbSelected.Items.Clear();
			cbMoveTo.Items.Clear();
			foreach (Feature feature in features)
			{
				cbSelected.Items.Add(feature.Name);
				cbMoveTo.Items.Add(feature.Name);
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
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (cbSelected.SelectedItem.ToString() == "")
			{
				MessageBox.Show("Lütfen Taşımak İstediğiniz Nesneyi Seçiniz !!!");
				return;
			}
			if (cbMoveTo.SelectedItem.ToString() == "")
			{
				MessageBox.Show("Lütfen Taşımak İstediğiniz Konumu Seçiniz !!!");
				return;
			}
			features.Find((Feature x) => x.Name == (string)cbSelected.SelectedItem);
			int index = features.FindIndex((Feature x) => x.Name == (string)cbSelected.SelectedItem);
			int num = features.FindIndex((Feature x) => x.Name == (string)cbMoveTo.SelectedItem);
			if (rbAfter.Checked)
			{
				num++;
			}
			Feature item = features[index];
			features.RemoveAt(index);
			if (num > features.Count - 1)
			{
				features.Insert(num - 1, item);
			}
			else
			{
				features.Insert(num, item);
			}
			CreateProgrammingFeatures(features);
			Close();
		}

		public void CreateProgrammingFeatures(List<Feature> listFeatures)
		{
			NewReferenceForm.newReferenceForm.pnlProg.Invoke((MethodInvoker)(() =>
			{
				NewReferenceForm.newReferenceForm.pnlProg.Controls.Clear();
			}));
			NewReferenceForm.newReferenceForm.panelProgVerticalOffset = 1;
			foreach (Feature listFeature in listFeatures)
			{
				switch (listFeature.Type)
				{
				case FeatureType.position:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPosition)listFeature);
					break;
				case FeatureType.model_finder:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormModel)listFeature);
					break;
				case FeatureType.scan_3d:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormScan3D)listFeature);
					break;
				case FeatureType.blob_finder:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormBlob)listFeature);
					break;
				case FeatureType.pattern_matcher:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPattern)listFeature);
					break;
				case FeatureType.data_matrix:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormDataMatrix)listFeature);
					break;
				case FeatureType.printOut:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPrintOut)listFeature);
					break;
				case FeatureType.triggerAll:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormTriggerAll)listFeature);
					break;
				case FeatureType.data_ocr:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormDataOCR)listFeature);
					break;
				case FeatureType.data_export:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormDataExport)listFeature);
					break;
				case FeatureType.save_image:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormSaveImage)listFeature);
					break;
				case FeatureType.anomaly_detector:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormAnomaly)listFeature);
					break;
				case FeatureType.cmd:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormCMD)listFeature);
					break;
				case FeatureType.pnts_segment:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPointsToRegression)listFeature);
					break;
				case FeatureType.intersection:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormIntersection)listFeature);
					break;
				case FeatureType.Measurement:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormMeas)listFeature);
					break;
				case FeatureType.Wait:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormWait)listFeature);
					break;
				case FeatureType.plane3d:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormPlane)listFeature);
					break;
				case FeatureType.leveling:
					NewReferenceForm.newReferenceForm.AddPanelToForms((FormCreateLeveling)listFeature);
					break;
				}
			}
		}
	}
}
