using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class FormWaitProperty : Form
	{
		private FormWait formWait;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		public bool polyEnable;

		public FormWaitProperty(FormWait form)
		{
			Location = lastPosition;
			InitializeComponent();
			formWait = form;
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
			formWait.Location = new Point(-50, formWait.Location.Y);
			Close();
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			Feature feature = NewReferenceForm.newReferenceForm.reff.listFeatures.Find((Feature x) => x.Name == formWait.lblFeatureName.Text);
			if (rbTimer.Checked && tbWaitValue.Text == "")
			{
				MessageBox.Show("Lütfen geçerli bir Bekleme Süresi giriniz !!!");
				return;
			}
			if (rbWaitSignal.Checked && cbSignalList.SelectedItem == null)
			{
				MessageBox.Show("Lütfen geçerli bir Sinyal Tipi Seçiniz !!!");
				return;
			}
			formWait.Name = tbFeatureName.Text;
			formWait.lblFeatureName.Text = formWait.Name;
			if (feature != null)
			{
				feature.Name = formWait.Name;
			}
			if (rbWaitSignal.Checked)
			{
				ProfinetObject profinetObject = ProfinetObjectDatabase.db.listProfinetObjects.Find((ProfinetObject x) => x.definition == (string)cbSignalList.SelectedItem);
				if (profinetObject != null)
				{
					feature.waitValue.signal = profinetObject;
					feature.waitValue.waitType = Wait.enumWaitType.waitSelectedSignal;
					formWait.lblWaitValue.Text = profinetObject.definition;
				}
			}
			else if (rbWaitUntil.Checked)
			{
				ProfinetObject profinetObject2 = ProfinetObjectDatabase.db.listProfinetObjects.Find((ProfinetObject x) => x.definition == (string)cbSignalList.SelectedItem);
				if (profinetObject2 != null)
				{
					feature.waitValue.signal = profinetObject2;
					feature.waitValue.waitType = Wait.enumWaitType.waitUntil;
					formWait.lblWaitValue.Text = profinetObject2.definition;
				}
			}
			else
			{
				feature.waitValue.waitType = Wait.enumWaitType.constTimer;
				feature.waitValue.waitInMs = int.Parse(tbWaitValue.Text);
				formWait.lblWaitValue.Text = feature.waitValue.waitInMs.ToString();
			}
			formWait.waitValue = feature.waitValue;
			formWait.Location = new Point(-50, formWait.Location.Y);
			Close();
		}

		private void btnResetOrigin_Click(object sender, EventArgs e)
		{
			if (StartMeasurement.SelectedCamera == null || DahsBoardForm.reff == null)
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

		private void btnGetPos_Click(object sender, EventArgs e)
		{
			tbWaitValue.Text = $"{StartMeasurement.yScaleValue:000.000}";
		}

		private void btnPolyEnable_Click(object sender, EventArgs e)
		{
		}

		private void rbWaitSignal_CheckedChanged(object sender, EventArgs e)
		{
			if (rbWaitSignal.Checked)
			{
				cbSignalList.Enabled = true;
				tbWaitValue.Enabled = false;
			}
		}

		private void rbTimer_CheckedChanged(object sender, EventArgs e)
		{
			if (rbTimer.Checked)
			{
				cbSignalList.Enabled = false;
				tbWaitValue.Enabled = true;
			}
		}

		private void FormWaitProperty_Load(object sender, EventArgs e)
		{
			cbSignalList.Items.Clear();
			if (ProfinetObjectDatabase.db.listProfinetObjects != null)
			{
				foreach (ProfinetObject listProfinetObject in ProfinetObjectDatabase.db.listProfinetObjects)
				{
					cbSignalList.Items.Add(listProfinetObject.definition);
				}
			}
			if (formWait.waitValue != null)
			{
				switch (formWait.waitValue.waitType)
				{
				case Wait.enumWaitType.constTimer:
					tbWaitValue.Enabled = true;
					cbSignalList.Enabled = false;
					tbWaitValue.Text = formWait.waitValue.waitInMs.ToString();
					rbTimer.Checked = true;
					break;
				case Wait.enumWaitType.waitSelectedSignal:
					rbWaitSignal.Checked = true;
					tbWaitValue.Enabled = false;
					cbSignalList.Enabled = true;
					cbSignalList.SelectedItem = formWait.waitValue.signal.definition;
					break;
				case Wait.enumWaitType.waitUntil:
					rbWaitUntil.Checked = true;
					tbWaitValue.Enabled = false;
					cbSignalList.Enabled = true;
					cbSignalList.SelectedItem = formWait.waitValue.signal.definition;
					break;
				}
			}
		}

		private void cbSignalList_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void tbWaitUntil_CheckedChanged(object sender, EventArgs e)
		{
			if (rbWaitUntil.Checked)
			{
				cbSignalList.Enabled = true;
				tbWaitValue.Enabled = false;
			}
		}
	}
}
