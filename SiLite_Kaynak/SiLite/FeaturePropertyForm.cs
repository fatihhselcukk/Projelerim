using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FeaturePropertyForm : Form
	{
		private FormMeas formFeature;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public FeaturePropertyForm(FormMeas form)
		{
			Location = lastPosition;
			InitializeComponent();
			formFeature = form;
			tbFeatureName.Text = form.lblFeatureName.Text;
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
			formFeature.Location = new Point(-50, formFeature.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formFeature.lblFeatureName.Text);
			switch (formFeature.Type)
			{
			}
			formFeature.Name = tbFeatureName.Text;
			if (formFeature.distance != null)
			{
				if (string.IsNullOrEmpty(tbNominal.Text))
				{
					MessageBox.Show("Lütfen Geçerli bir Nominal Değer Giriniz !!!");
				}
				double num = double.Parse(tbNominal.Text);
				formFeature.distance.tolerance.nominal = num;
				formFeature.distance.tolerance.upperTol = num + double.Parse(tbUpperTol.Text);
				formFeature.distance.tolerance.lowerTol = num - double.Parse(tbLowerTol.Text);
				formFeature.distance.pixeltoWorldAddition = double.Parse(tbAddition.Text);
				formFeature.distance.pixeltoWorldMultiply = double.Parse(tbMultiply.Text);
				if (groupBox1.Enabled)
				{
					formFeature.distance.tolerance.deltaX = double.Parse(tbDeltaX.Text);
					formFeature.distance.tolerance.deltaY = double.Parse(tbDeltaY.Text);
				}
			}
			formFeature.lblFeatureName.Text = formFeature.Name;
			if (feature != null)
			{
				feature.Name = formFeature.Name;
			}
			formFeature.Location = new Point(-50, formFeature.Location.Y);
			Close();
		}

		private void btnResetOrigin_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera.getImage == null || DahsBoardForm.reff == null)
			{
				return;
			}
			try
			{
				_ = NewReferenceForm.newReferenceForm.reff;
			}
			catch (Exception)
			{
				Task.Run(() =>
				{
					UpdateErrorInfo.ShowOnRunInfo("Küre Pozisyon Algılama Hatası !", clearBeforeText: false, isFault: false);
				});
			}
		}

		private void btnShowTolerances_Click(object sender, EventArgs e)
		{
			if (NewReferenceForm.dtToleranceTable != null)
			{
				if (NewReferenceForm.dtToleranceTable.Rows.Count == 0)
				{
					MessageBox.Show($"{NewReferenceForm.newReferenceForm.tbReferenceName.Text} Kod adlı parçaya ait tolerans kontrol listesi mevcut değil", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				}
			}
			else
			{
				MessageBox.Show($"{NewReferenceForm.newReferenceForm.tbReferenceName.Text} Kod adlı parçaya ait tolerans kontrol listesi mevcut değil", "UYARI", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
		}

		private void FeaturePropertyForm_Load(object sender, EventArgs e)
		{
			if (formFeature != null && formFeature.distance != null && formFeature.distance.tolerance != null)
			{
				tbNominal.Text = formFeature.distance.tolerance.nominal.ToString();
				tbUpperTol.Text = Math.Round(formFeature.distance.tolerance.upperTol - formFeature.distance.tolerance.nominal, 4).ToString();
				tbLowerTol.Text = Math.Round(formFeature.distance.tolerance.nominal - formFeature.distance.tolerance.lowerTol, 4).ToString();
				tbAddition.Text = formFeature.distance.pixeltoWorldAddition.ToString();
				tbMultiply.Text = formFeature.distance.pixeltoWorldMultiply.ToString();
				if (formFeature.distance.tolerance.deltaX != 0.0 || formFeature.distance.tolerance.deltaY != 0.0)
				{
					groupBox1.Enabled = true;
					tbDeltaX.Text = formFeature.distance.tolerance.deltaX.ToString();
					tbDeltaY.Text = formFeature.distance.tolerance.deltaY.ToString();
				}
			}
		}

		private void cbDeltaXYOfsett_CheckedChanged(object sender, EventArgs e)
		{
			if (groupBox1.Enabled)
			{
				groupBox1.Enabled = false;
			}
			else
			{
				groupBox1.Enabled = true;
			}
		}
	}
}
