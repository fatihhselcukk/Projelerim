using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormTriggerAllProperty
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
			this.btnOK = new System.Windows.Forms.Button();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.label5 = new System.Windows.Forms.Label();
			this.tbFeatureName = new System.Windows.Forms.TextBox();
			this.lblCameras = new System.Windows.Forms.Label();
			this.clbCameras = new System.Windows.Forms.CheckedListBox();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(339, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f);
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Trigger All Özellikleri";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(307, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 363);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(339, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25f);
			this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label5.Location = new System.Drawing.Point(8, 48);
			this.label5.Name = "label5";
			this.label5.TabIndex = 106;
			this.label5.Text = "Name :";
			this.tbFeatureName.Font = new System.Drawing.Font("Segoe UI", 12f);
			this.tbFeatureName.Location = new System.Drawing.Point(100, 46);
			this.tbFeatureName.Name = "tbFeatureName";
			this.tbFeatureName.Size = new System.Drawing.Size(220, 29);
			this.tbFeatureName.TabIndex = 107;
			this.lblCameras.AutoSize = true;
			this.lblCameras.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.lblCameras.Font = new System.Drawing.Font("Segoe UI", 12f);
			this.lblCameras.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblCameras.Location = new System.Drawing.Point(8, 88);
			this.lblCameras.Name = "lblCameras";
			this.lblCameras.TabIndex = 108;
			this.lblCameras.Text = "Trigger Edilecek Pi Kameralar :";
			this.clbCameras.BackColor = System.Drawing.Color.FromArgb(50, 50, 55);
			this.clbCameras.CheckOnClick = true;
			this.clbCameras.Font = new System.Drawing.Font("Segoe UI", 11f);
			this.clbCameras.ForeColor = System.Drawing.Color.White;
			this.clbCameras.FormattingEnabled = true;
			this.clbCameras.Location = new System.Drawing.Point(8, 115);
			this.clbCameras.Name = "clbCameras";
			this.clbCameras.Size = new System.Drawing.Size(323, 230);
			this.clbCameras.TabIndex = 109;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(339, 396);
			this.Controls.Add(this.clbCameras);
			this.Controls.Add(this.lblCameras);
			this.Controls.Add(this.tbFeatureName);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormTriggerAllProperty";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "FormTriggerAllProperty";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.formDataMatrixProperty_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Label lblTitle;
		private Button btnOK;
		private BackgroundWorker backgroundWorker1;
		private Label label5;
		public TextBox tbFeatureName;
		private Label lblCameras;
		private CheckedListBox clbCameras;
	}
}
