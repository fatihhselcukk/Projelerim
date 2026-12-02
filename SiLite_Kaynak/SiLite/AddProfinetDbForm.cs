using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	public partial class AddProfinetDbForm : Form
	{
		private ProfinetObject dataObject;

		private ComboBox cbAdressList;

		private bool isDraggable;

		private Point dragStartPoint;

		private Point actualPoint;

		private static Point lastPosition;

		private string selectedItem = "";

		public AddProfinetDbForm()
		{
			InitializeComponent();
			LoadDataTypes();
		}

		public AddProfinetDbForm(ComboBox cb)
		{
			InitializeComponent();
			LoadDataTypes();
			cbAdressList = cb;
		}

		private void LoadDataTypes()
		{
			cbDataType.Items.AddRange(Enum.GetValues(typeof(profinetDataTypes)).Cast<object>().ToArray());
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

		private void cbConstructType_SelectedIndexChanged(object sender, EventArgs e)
		{
		}

		private void btnExitApplication_Click(object sender, EventArgs e)
		{
			Close();
		}

		private bool CheckBlankFields()
		{
			bool result = true;
			if (string.IsNullOrEmpty(tbDefinition.Text))
			{
				tbDefinition.BackColor = Color.Red;
				MessageBox.Show("Lütfen Tanım Kısmını Doldurunuz !");
				return false;
			}
			if (string.IsNullOrEmpty(tbDbAddress.Text))
			{
				tbDbAddress.BackColor = Color.Red;
				MessageBox.Show("Lütfen Adres Kısmını Doldurunuz !");
				return false;
			}
			if (cbDataType.SelectedItem == null)
			{
				cbDataType.BackColor = Color.Red;
				MessageBox.Show("Lütfen Data Tipi Seçiniz !");
				return false;
			}
			return result;
		}

		private void btnOK_Click(object sender, EventArgs e)
		{
			if (!CheckBlankFields())
			{
				return;
			}
			dataObject = new ProfinetObject();
			if (cbAdressList.Items.Contains(tbDefinition.Text))
			{
				MessageBox.Show("Aynı isimde başka bir DB Adres Mevcut. Lütfen Başka bir Tanım Yazınız !");
				tbDefinition.BackColor = Color.Red;
				return;
			}
			if (cbMasterAlarm.Checked && ProfinetObjectDatabase.db != null && ProfinetObjectDatabase.db.listProfinetObjects.Count > 0 && ProfinetObjectDatabase.db.listProfinetObjects.FindIndex((ProfinetObject x) => x.isMasterAlarm) != -1)
			{
				MessageBox.Show("Master Alarm Daha Önce Kayıt Edilmiş, \n Önceki kayıtı silmeden tekrar ekleyemezsiniz !!!");
				return;
			}
			try
			{
				dataObject.definition = tbDefinition.Text;
				dataObject.address = tbDbAddress.Text;
				dataObject.dataType = (profinetDataTypes)cbDataType.SelectedItem;
				dataObject.isContiniouslyRead = cbContiniouslyRead.Checked;
				dataObject.isAlarm = cbAlarm.Checked;
				dataObject.isMasterAlarm = cbMasterAlarm.Checked;
			}
			catch (Exception ex)
			{
				MessageBox.Show(ex.Message);
				return;
			}
			if (ProfinetObjectDatabase.db.listProfinetObjects == null)
			{
				ProfinetObjectDatabase.db.listProfinetObjects = new List<ProfinetObject>();
			}
			ProfinetObjectDatabase.db.listProfinetObjects.Add(dataObject);
			ProfinetObjectDatabase.SaveConfigurations();
			cbAdressList.Items.Clear();
			foreach (ProfinetObject listProfinetObject in ProfinetObjectDatabase.db.listProfinetObjects)
			{
				cbAdressList.Items.Add(listProfinetObject.definition);
			}
			Close();
		}
	}
}
