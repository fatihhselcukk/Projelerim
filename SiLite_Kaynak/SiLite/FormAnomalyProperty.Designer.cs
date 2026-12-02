using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormAnomalyProperty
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
			this.label2 = new System.Windows.Forms.Label();
			this.btnGetRoi = new System.Windows.Forms.Button();
			this.tbRoiID = new System.Windows.Forms.TextBox();
			this.tbFeatureName = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.tbAcceptenceLevel = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.btnDefineModel = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.tbNfoundModel = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.tbModelResult = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.cbAccuracy = new System.Windows.Forms.ComboBox();
			this.label10 = new System.Windows.Forms.Label();
			this.cbSelectedCam = new System.Windows.Forms.ComboBox();
			this.cbUseHdrImage = new System.Windows.Forms.CheckBox();
			this.label7 = new System.Windows.Forms.Label();
			this.tbMaskFileName = new System.Windows.Forms.TextBox();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(364, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(206, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Anomaly Detector Özellikleri";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(332, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 389);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(364, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(69, 184);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(70, 25);
			this.label2.TabIndex = 110;
			this.label2.Text = "Roi ID :";
			this.btnGetRoi.Location = new System.Drawing.Point(260, 185);
			this.btnGetRoi.Name = "btnGetRoi";
			this.btnGetRoi.Size = new System.Drawing.Size(66, 29);
			this.btnGetRoi.TabIndex = 109;
			this.btnGetRoi.Text = "get Roi";
			this.btnGetRoi.UseVisualStyleBackColor = true;
			this.btnGetRoi.Click += new System.EventHandler(this.btnGetRoi_Click);
			this.tbRoiID.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbRoiID.Location = new System.Drawing.Point(139, 184);
			this.tbRoiID.Name = "tbRoiID";
			this.tbRoiID.ReadOnly = true;
			this.tbRoiID.Size = new System.Drawing.Size(115, 29);
			this.tbRoiID.TabIndex = 108;
			this.tbFeatureName.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbFeatureName.Location = new System.Drawing.Point(139, 46);
			this.tbFeatureName.Name = "tbFeatureName";
			this.tbFeatureName.Size = new System.Drawing.Size(187, 29);
			this.tbFeatureName.TabIndex = 107;
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label5.Location = new System.Drawing.Point(68, 48);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(71, 25);
			this.label5.TabIndex = 106;
			this.label5.Text = "Name :";
			this.tbAcceptenceLevel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbAcceptenceLevel.Location = new System.Drawing.Point(139, 113);
			this.tbAcceptenceLevel.Name = "tbAcceptenceLevel";
			this.tbAcceptenceLevel.Size = new System.Drawing.Size(115, 29);
			this.tbAcceptenceLevel.TabIndex = 116;
			this.tbAcceptenceLevel.Text = "50";
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(21, 114);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(118, 25);
			this.label3.TabIndex = 115;
			this.label3.Text = "Acceptence :";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Location = new System.Drawing.Point(259, 115);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(28, 25);
			this.label4.TabIndex = 117;
			this.label4.Text = "%";
			this.btnDefineModel.Enabled = false;
			this.btnDefineModel.Location = new System.Drawing.Point(260, 219);
			this.btnDefineModel.Name = "btnDefineModel";
			this.btnDefineModel.Size = new System.Drawing.Size(66, 64);
			this.btnDefineModel.TabIndex = 118;
			this.btnDefineModel.Text = "Define Pattern";
			this.btnDefineModel.UseVisualStyleBackColor = true;
			this.btnDefineModel.Click += new System.EventHandler(this.btnDefineModel_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(49, 219);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(90, 25);
			this.label1.TabIndex = 120;
			this.label1.Text = "n Found :";
			this.tbNfoundModel.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbNfoundModel.Location = new System.Drawing.Point(139, 219);
			this.tbNfoundModel.Name = "tbNfoundModel";
			this.tbNfoundModel.ReadOnly = true;
			this.tbNfoundModel.Size = new System.Drawing.Size(115, 29);
			this.tbNfoundModel.TabIndex = 119;
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label6.Location = new System.Drawing.Point(68, 254);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(71, 25);
			this.label6.TabIndex = 122;
			this.label6.Text = "Result :";
			this.tbModelResult.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbModelResult.Location = new System.Drawing.Point(139, 254);
			this.tbModelResult.Name = "tbModelResult";
			this.tbModelResult.ReadOnly = true;
			this.tbModelResult.Size = new System.Drawing.Size(115, 29);
			this.tbModelResult.TabIndex = 121;
			this.label8.AutoSize = true;
			this.label8.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label8.Location = new System.Drawing.Point(42, 149);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(97, 25);
			this.label8.TabIndex = 125;
			this.label8.Text = "Accuracy :";
			this.cbAccuracy.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbAccuracy.FormattingEnabled = true;
			this.cbAccuracy.Location = new System.Drawing.Point(139, 148);
			this.cbAccuracy.Name = "cbAccuracy";
			this.cbAccuracy.Size = new System.Drawing.Size(115, 29);
			this.cbAccuracy.TabIndex = 126;
			this.cbAccuracy.SelectedIndexChanged += new System.EventHandler(this.cbAccuracy_SelectedIndexChanged);
			this.label10.AutoSize = true;
			this.label10.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label10.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label10.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label10.Location = new System.Drawing.Point(80, 81);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(59, 25);
			this.label10.TabIndex = 137;
			this.label10.Text = "Cam :";
			this.cbSelectedCam.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbSelectedCam.FormattingEnabled = true;
			this.cbSelectedCam.Location = new System.Drawing.Point(139, 79);
			this.cbSelectedCam.Name = "cbSelectedCam";
			this.cbSelectedCam.Size = new System.Drawing.Size(115, 29);
			this.cbSelectedCam.TabIndex = 136;
			this.cbUseHdrImage.AutoSize = true;
			this.cbUseHdrImage.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbUseHdrImage.ForeColor = System.Drawing.Color.White;
			this.cbUseHdrImage.Location = new System.Drawing.Point(122, 328);
			this.cbUseHdrImage.Name = "cbUseHdrImage";
			this.cbUseHdrImage.Size = new System.Drawing.Size(132, 25);
			this.cbUseHdrImage.TabIndex = 138;
			this.cbUseHdrImage.Text = "Use Hdr Image";
			this.cbUseHdrImage.UseVisualStyleBackColor = true;
			this.label7.AutoSize = true;
			this.label7.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label7.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label7.Location = new System.Drawing.Point(-2, 289);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(141, 25);
			this.label7.TabIndex = 140;
			this.label7.Text = "Mask File Path :";
			this.tbMaskFileName.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbMaskFileName.Location = new System.Drawing.Point(139, 289);
			this.tbMaskFileName.Name = "tbMaskFileName";
			this.tbMaskFileName.Size = new System.Drawing.Size(148, 29);
			this.tbMaskFileName.TabIndex = 139;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(364, 422);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.tbMaskFileName);
			this.Controls.Add(this.cbUseHdrImage);
			this.Controls.Add(this.label10);
			this.Controls.Add(this.cbSelectedCam);
			this.Controls.Add(this.cbAccuracy);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.tbModelResult);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.tbNfoundModel);
			this.Controls.Add(this.btnDefineModel);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.tbAcceptenceLevel);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.btnGetRoi);
			this.Controls.Add(this.tbRoiID);
			this.Controls.Add(this.tbFeatureName);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormAnomalyProperty";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.formAIProperty_Load);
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
		private Label label2;
		private Button btnGetRoi;
		public TextBox tbRoiID;
		public TextBox tbFeatureName;
		private Label label5;
		public TextBox tbAcceptenceLevel;
		private Label label3;
		private Label label4;
		private Button btnDefineModel;
		private Label label1;
		public TextBox tbNfoundModel;
		private Label label6;
		public TextBox tbModelResult;
		private Label label8;
		private ComboBox cbAccuracy;
		private Label label10;
		private ComboBox cbSelectedCam;
		private CheckBox cbUseHdrImage;
		private Label label7;
		public TextBox tbMaskFileName;
	}
}
