using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class AddProfinetDbForm
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && components != null)
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.panel1 = new System.Windows.Forms.Panel();
			this.lblTitle = new System.Windows.Forms.Label();
			this.btnExitApplication = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.cbDataType = new System.Windows.Forms.ComboBox();
			this.btnOK = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.tbDefinition = new System.Windows.Forms.TextBox();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.cbContiniouslyRead = new System.Windows.Forms.CheckBox();
			this.tbDbAddress = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.cbAlarm = new System.Windows.Forms.CheckBox();
			this.cbMasterAlarm = new System.Windows.Forms.CheckBox();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(311, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(103, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Yeni DB Ekle";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(279, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(13, 60);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 25);
			this.label2.TabIndex = 82;
			this.label2.Text = "Data Tipi :";
			this.cbDataType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbDataType.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbDataType.FormattingEnabled = true;
			this.cbDataType.Location = new System.Drawing.Point(110, 60);
			this.cbDataType.Name = "cbDataType";
			this.cbDataType.Size = new System.Drawing.Size(172, 29);
			this.cbDataType.TabIndex = 83;
			this.cbDataType.SelectedIndexChanged += new System.EventHandler(this.cbConstructType_SelectedIndexChanged);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 307);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(311, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "<<EKLE>>";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(38, 99);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(71, 25);
			this.label1.TabIndex = 87;
			this.label1.Text = "Tanım :";
			this.tbDefinition.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbDefinition.Location = new System.Drawing.Point(110, 99);
			this.tbDefinition.Name = "tbDefinition";
			this.tbDefinition.Size = new System.Drawing.Size(172, 29);
			this.tbDefinition.TabIndex = 88;
			this.cbContiniouslyRead.AutoSize = true;
			this.cbContiniouslyRead.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbContiniouslyRead.ForeColor = System.Drawing.Color.White;
			this.cbContiniouslyRead.Location = new System.Drawing.Point(73, 191);
			this.cbContiniouslyRead.Name = "cbContiniouslyRead";
			this.cbContiniouslyRead.Size = new System.Drawing.Size(188, 29);
			this.cbContiniouslyRead.TabIndex = 89;
			this.cbContiniouslyRead.Text = "Sürekli Okuma Yap";
			this.cbContiniouslyRead.UseVisualStyleBackColor = true;
			this.tbDbAddress.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbDbAddress.Location = new System.Drawing.Point(110, 138);
			this.tbDbAddress.Name = "tbDbAddress";
			this.tbDbAddress.Size = new System.Drawing.Size(172, 29);
			this.tbDbAddress.TabIndex = 91;
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(40, 138);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(69, 25);
			this.label3.TabIndex = 90;
			this.label3.Text = "Adres :";
			this.cbAlarm.AutoSize = true;
			this.cbAlarm.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbAlarm.ForeColor = System.Drawing.Color.White;
			this.cbAlarm.Location = new System.Drawing.Point(73, 226);
			this.cbAlarm.Name = "cbAlarm";
			this.cbAlarm.Size = new System.Drawing.Size(180, 29);
			this.cbAlarm.TabIndex = 92;
			this.cbAlarm.Text = "Alarm Olarak Ekle";
			this.cbAlarm.UseVisualStyleBackColor = true;
			this.cbMasterAlarm.AutoSize = true;
			this.cbMasterAlarm.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbMasterAlarm.ForeColor = System.Drawing.Color.White;
			this.cbMasterAlarm.Location = new System.Drawing.Point(73, 261);
			this.cbMasterAlarm.Name = "cbMasterAlarm";
			this.cbMasterAlarm.Size = new System.Drawing.Size(144, 29);
			this.cbMasterAlarm.TabIndex = 93;
			this.cbMasterAlarm.Text = "Master Alarm";
			this.cbMasterAlarm.UseVisualStyleBackColor = true;
			this.AcceptButton = this.btnOK;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(311, 340);
			this.Controls.Add(this.cbMasterAlarm);
			this.Controls.Add(this.cbAlarm);
			this.Controls.Add(this.tbDbAddress);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.cbContiniouslyRead);
			this.Controls.Add(this.tbDefinition);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.cbDataType);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "AddProfinetDbForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Label lblTitle;
		private Label label2;
		private ComboBox cbDataType;
		private Button btnOK;
		private Label label1;
		private BackgroundWorker backgroundWorker1;
		public TextBox tbDefinition;
		private CheckBox cbContiniouslyRead;
		public TextBox tbDbAddress;
		private Label label3;
		private CheckBox cbAlarm;
		private CheckBox cbMasterAlarm;
	}
}
