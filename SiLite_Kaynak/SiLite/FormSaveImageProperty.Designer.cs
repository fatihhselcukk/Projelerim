using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormSaveImageProperty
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
			this.tbFeatureName = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.cbSelectedCam = new System.Windows.Forms.ComboBox();
			this.cbUseHdrImage = new System.Windows.Forms.CheckBox();
			this.cbMaskImage = new System.Windows.Forms.CheckBox();
			this.tbJsonFilePath = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(352, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(193, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Pattern Matcher Özellikleri";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(320, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 254);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(352, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.tbFeatureName.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbFeatureName.Location = new System.Drawing.Point(140, 49);
			this.tbFeatureName.Name = "tbFeatureName";
			this.tbFeatureName.Size = new System.Drawing.Size(187, 29);
			this.tbFeatureName.TabIndex = 107;
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label5.Location = new System.Drawing.Point(69, 51);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(71, 25);
			this.label5.TabIndex = 106;
			this.label5.Text = "Name :";
			this.label10.AutoSize = true;
			this.label10.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label10.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label10.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label10.Location = new System.Drawing.Point(81, 84);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(59, 25);
			this.label10.TabIndex = 137;
			this.label10.Text = "Cam :";
			this.cbSelectedCam.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbSelectedCam.FormattingEnabled = true;
			this.cbSelectedCam.Location = new System.Drawing.Point(140, 82);
			this.cbSelectedCam.Name = "cbSelectedCam";
			this.cbSelectedCam.Size = new System.Drawing.Size(115, 29);
			this.cbSelectedCam.TabIndex = 136;
			this.cbUseHdrImage.AutoSize = true;
			this.cbUseHdrImage.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbUseHdrImage.ForeColor = System.Drawing.Color.White;
			this.cbUseHdrImage.Location = new System.Drawing.Point(123, 156);
			this.cbUseHdrImage.Name = "cbUseHdrImage";
			this.cbUseHdrImage.Size = new System.Drawing.Size(132, 25);
			this.cbUseHdrImage.TabIndex = 139;
			this.cbUseHdrImage.Text = "Use Hdr Image";
			this.cbUseHdrImage.UseVisualStyleBackColor = true;
			this.cbMaskImage.AutoSize = true;
			this.cbMaskImage.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbMaskImage.ForeColor = System.Drawing.Color.White;
			this.cbMaskImage.Location = new System.Drawing.Point(123, 187);
			this.cbMaskImage.Name = "cbMaskImage";
			this.cbMaskImage.Size = new System.Drawing.Size(161, 25);
			this.cbMaskImage.TabIndex = 140;
			this.cbMaskImage.Text = "Export Mask Image";
			this.cbMaskImage.UseVisualStyleBackColor = true;
			this.tbJsonFilePath.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbJsonFilePath.Location = new System.Drawing.Point(140, 121);
			this.tbJsonFilePath.Name = "tbJsonFilePath";
			this.tbJsonFilePath.Size = new System.Drawing.Size(187, 29);
			this.tbJsonFilePath.TabIndex = 142;
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(6, 123);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(134, 25);
			this.label1.TabIndex = 141;
			this.label1.Text = "Json File Path :";
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(352, 287);
			this.Controls.Add(this.tbJsonFilePath);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cbMaskImage);
			this.Controls.Add(this.cbUseHdrImage);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.cbSelectedCam);
			this.Controls.Add(this.tbFeatureName);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormSaveImageProperty";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.formSaveImageProperty_Load);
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
		public TextBox tbFeatureName;
		private Label label5;
		private Label label10;
		private ComboBox cbSelectedCam;
		private CheckBox cbUseHdrImage;
		private CheckBox cbMaskImage;
		public TextBox tbJsonFilePath;
		private Label label1;
	}
}
