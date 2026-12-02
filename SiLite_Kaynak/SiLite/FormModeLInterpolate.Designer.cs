using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using SiLite.Properties;

namespace SiLite
{
	partial class FormModeLInterpolate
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SiLite.FormModeLInterpolate));
			this.panel1 = new System.Windows.Forms.Panel();
			this.lblTitle = new System.Windows.Forms.Label();
			this.btnExitApplication = new System.Windows.Forms.Button();
			this.btnOK = new System.Windows.Forms.Button();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.btnAdd = new System.Windows.Forms.Button();
			this.cbInterpolateData = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.tbZValue = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.btnBackLight = new System.Windows.Forms.Button();
			this.label6 = new System.Windows.Forms.Label();
			this.btnSwitchLaser = new System.Windows.Forms.Button();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.pBoxProjectorImage = new System.Windows.Forms.PictureBox();
			this.btnGetPrjImage = new System.Windows.Forms.Button();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.btnGetCamImage = new System.Windows.Forms.Button();
			this.pBoxCamImage = new System.Windows.Forms.PictureBox();
			this.btnCameraProperties = new System.Windows.Forms.Button();
			this.panel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pBoxProjectorImage).BeginInit();
			this.groupBox2.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pBoxCamImage).BeginInit();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(482, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(194, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Model Finder Interpolation";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(450, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 596);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(482, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.btnAdd.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAdd.Location = new System.Drawing.Point(317, 415);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(129, 29);
			this.btnAdd.TabIndex = 109;
			this.btnAdd.Text = "Add";
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Click += new System.EventHandler(this.btnGetRoi_Click);
			this.cbInterpolateData.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbInterpolateData.FormattingEnabled = true;
			this.cbInterpolateData.Location = new System.Drawing.Point(80, 51);
			this.cbInterpolateData.Name = "cbInterpolateData";
			this.cbInterpolateData.Size = new System.Drawing.Size(366, 29);
			this.cbInterpolateData.TabIndex = 110;
			this.cbInterpolateData.SelectedIndexChanged += new System.EventHandler(this.cbInterpolateData_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(14, 52);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(60, 25);
			this.label1.TabIndex = 111;
			this.label1.Text = "Data :";
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(376, 19);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(44, 25);
			this.label3.TabIndex = 115;
			this.label3.Text = "mm";
			this.tbZValue.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbZValue.Location = new System.Drawing.Point(282, 19);
			this.tbZValue.Name = "tbZValue";
			this.tbZValue.Size = new System.Drawing.Size(88, 29);
			this.tbZValue.TabIndex = 114;
			this.tbZValue.Text = "0.0000";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Location = new System.Drawing.Point(192, 21);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(84, 25);
			this.label4.TabIndex = 113;
			this.label4.Text = "Z Value :";
			this.label8.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label8.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label8.Location = new System.Drawing.Point(239, 100);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(107, 30);
			this.label8.TabIndex = 119;
			this.label8.Text = "Ring Light";
			this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnBackLight.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnBackLight.BackgroundImage");
			this.btnBackLight.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnBackLight.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnBackLight.Location = new System.Drawing.Point(195, 103);
			this.btnBackLight.Name = "btnBackLight";
			this.btnBackLight.Size = new System.Drawing.Size(44, 29);
			this.btnBackLight.TabIndex = 118;
			this.btnBackLight.UseVisualStyleBackColor = true;
			this.btnBackLight.Click += new System.EventHandler(this.btnBackLight_Click);
			this.label6.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label6.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label6.Location = new System.Drawing.Point(239, 100);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(96, 30);
			this.label6.TabIndex = 117;
			this.label6.Text = "Projector";
			this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnSwitchLaser.BackgroundImage = (System.Drawing.Image)resources.GetObject("btnSwitchLaser.BackgroundImage");
			this.btnSwitchLaser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnSwitchLaser.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnSwitchLaser.Location = new System.Drawing.Point(195, 103);
			this.btnSwitchLaser.Name = "btnSwitchLaser";
			this.btnSwitchLaser.Size = new System.Drawing.Size(44, 29);
			this.btnSwitchLaser.TabIndex = 116;
			this.btnSwitchLaser.UseVisualStyleBackColor = true;
			this.btnSwitchLaser.Click += new System.EventHandler(this.btnSwitchLaser_Click);
			this.groupBox1.Controls.Add(this.btnGetPrjImage);
			this.groupBox1.Controls.Add(this.pBoxProjectorImage);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.tbZValue);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.btnSwitchLaser);
			this.groupBox1.ForeColor = System.Drawing.Color.White;
			this.groupBox1.Location = new System.Drawing.Point(14, 97);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(434, 153);
			this.groupBox1.TabIndex = 120;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Projector Image";
			this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
			this.pBoxProjectorImage.BackColor = System.Drawing.Color.Black;
			this.pBoxProjectorImage.Location = new System.Drawing.Point(8, 19);
			this.pBoxProjectorImage.Name = "pBoxProjectorImage";
			this.pBoxProjectorImage.Size = new System.Drawing.Size(180, 120);
			this.pBoxProjectorImage.TabIndex = 0;
			this.pBoxProjectorImage.TabStop = false;
			this.btnGetPrjImage.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGetPrjImage.ForeColor = System.Drawing.SystemColors.ControlText;
			this.btnGetPrjImage.Location = new System.Drawing.Point(197, 54);
			this.btnGetPrjImage.Name = "btnGetPrjImage";
			this.btnGetPrjImage.Size = new System.Drawing.Size(129, 29);
			this.btnGetPrjImage.TabIndex = 121;
			this.btnGetPrjImage.Text = "Get Image";
			this.btnGetPrjImage.UseVisualStyleBackColor = true;
			this.btnGetPrjImage.Click += new System.EventHandler(this.btnGetPrjImage_Click);
			this.groupBox2.Controls.Add(this.btnGetCamImage);
			this.groupBox2.Controls.Add(this.pBoxCamImage);
			this.groupBox2.Controls.Add(this.label8);
			this.groupBox2.Controls.Add(this.btnBackLight);
			this.groupBox2.ForeColor = System.Drawing.Color.White;
			this.groupBox2.Location = new System.Drawing.Point(14, 256);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(434, 153);
			this.groupBox2.TabIndex = 122;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "CheckerBoard Image";
			this.btnGetCamImage.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnGetCamImage.ForeColor = System.Drawing.SystemColors.ControlText;
			this.btnGetCamImage.Location = new System.Drawing.Point(194, 19);
			this.btnGetCamImage.Name = "btnGetCamImage";
			this.btnGetCamImage.Size = new System.Drawing.Size(129, 29);
			this.btnGetCamImage.TabIndex = 121;
			this.btnGetCamImage.Text = "Get Image";
			this.btnGetCamImage.UseVisualStyleBackColor = true;
			this.btnGetCamImage.Click += new System.EventHandler(this.btnGetCamImage_Click);
			this.pBoxCamImage.BackColor = System.Drawing.Color.Black;
			this.pBoxCamImage.Location = new System.Drawing.Point(8, 19);
			this.pBoxCamImage.Name = "pBoxCamImage";
			this.pBoxCamImage.Size = new System.Drawing.Size(180, 120);
			this.pBoxCamImage.TabIndex = 0;
			this.pBoxCamImage.TabStop = false;
			this.btnCameraProperties.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnCameraProperties.ForeColor = System.Drawing.SystemColors.ControlText;
			this.btnCameraProperties.Location = new System.Drawing.Point(12, 415);
			this.btnCameraProperties.Name = "btnCameraProperties";
			this.btnCameraProperties.Size = new System.Drawing.Size(129, 29);
			this.btnCameraProperties.TabIndex = 123;
			this.btnCameraProperties.Text = "Cam Properties";
			this.btnCameraProperties.UseVisualStyleBackColor = true;
			this.btnCameraProperties.Click += new System.EventHandler(this.btnCameraProperties_Click);
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(482, 629);
			this.Controls.Add(this.btnCameraProperties);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cbInterpolateData);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormModeLInterpolate";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.FormModelProperty_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pBoxProjectorImage).EndInit();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pBoxCamImage).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Label lblTitle;
		private Button btnOK;
		private BackgroundWorker backgroundWorker1;
		private Button btnAdd;
		private ComboBox cbInterpolateData;
		private Label label1;
		private Label label3;
		public TextBox tbZValue;
		private Label label4;
		private Label label8;
		private Button btnBackLight;
		private Label label6;
		private Button btnSwitchLaser;
		private GroupBox groupBox1;
		private Button btnGetPrjImage;
		private PictureBox pBoxProjectorImage;
		private GroupBox groupBox2;
		private Button btnGetCamImage;
		private PictureBox pBoxCamImage;
		private Button btnCameraProperties;
	}
}
