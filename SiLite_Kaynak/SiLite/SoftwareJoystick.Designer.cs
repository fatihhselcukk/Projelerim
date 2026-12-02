using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class SoftwareJoystick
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
			this.tbPosition = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.btn_Pid_Go = new System.Windows.Forms.Button();
			this.btnSpeed = new System.Windows.Forms.Button();
			this.btnDownZ = new System.Windows.Forms.Button();
			this.btnUpZ = new System.Windows.Forms.Button();
			this.btnUsbRelay = new System.Windows.Forms.Button();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(350, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(133, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Software Joystick";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(318, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 350);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(350, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.tbPosition.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbPosition.Location = new System.Drawing.Point(114, 277);
			this.tbPosition.Name = "tbPosition";
			this.tbPosition.Size = new System.Drawing.Size(122, 31);
			this.tbPosition.TabIndex = 93;
			this.tbPosition.Text = "0";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(12, 280);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(101, 25);
			this.label1.TabIndex = 94;
			this.label1.Text = "PID Pos :";
			this.btn_Pid_Go.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn_Pid_Go.Location = new System.Drawing.Point(242, 277);
			this.btn_Pid_Go.Name = "btn_Pid_Go";
			this.btn_Pid_Go.Size = new System.Drawing.Size(68, 31);
			this.btn_Pid_Go.TabIndex = 95;
			this.btn_Pid_Go.Text = "Go";
			this.btn_Pid_Go.UseVisualStyleBackColor = true;
			this.btn_Pid_Go.Click += new System.EventHandler(this.btn_Pid_Go_Click);
			this.btnSpeed.BackgroundImage = SiLite.Properties.Resources.snail;
			this.btnSpeed.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnSpeed.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSpeed.Location = new System.Drawing.Point(221, 47);
			this.btnSpeed.Name = "btnSpeed";
			this.btnSpeed.Size = new System.Drawing.Size(102, 88);
			this.btnSpeed.TabIndex = 96;
			this.btnSpeed.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnSpeed.UseVisualStyleBackColor = true;
			this.btnSpeed.Click += new System.EventHandler(this.btnSpeed_Click);
			this.btnDownZ.BackgroundImage = SiLite.Properties.Resources.arrow_down;
			this.btnDownZ.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnDownZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDownZ.Location = new System.Drawing.Point(17, 141);
			this.btnDownZ.Name = "btnDownZ";
			this.btnDownZ.Size = new System.Drawing.Size(102, 88);
			this.btnDownZ.TabIndex = 92;
			this.btnDownZ.UseVisualStyleBackColor = true;
			this.btnDownZ.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnDownZ_MouseDown);
			this.btnDownZ.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnDownZ_MouseUp);
			this.btnUpZ.BackgroundImage = SiLite.Properties.Resources.arrow_up_1_;
			this.btnUpZ.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnUpZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnUpZ.Location = new System.Drawing.Point(17, 47);
			this.btnUpZ.Name = "btnUpZ";
			this.btnUpZ.Size = new System.Drawing.Size(102, 88);
			this.btnUpZ.TabIndex = 87;
			this.btnUpZ.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnUpZ.UseVisualStyleBackColor = true;
			this.btnUpZ.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnUpZ_MouseDown);
			this.btnUpZ.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnUpZ_MouseUp);
			this.btnUsbRelay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnUsbRelay.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnUsbRelay.Location = new System.Drawing.Point(221, 141);
			this.btnUsbRelay.Name = "btnUsbRelay";
			this.btnUsbRelay.Size = new System.Drawing.Size(102, 88);
			this.btnUsbRelay.TabIndex = 97;
			this.btnUsbRelay.Text = "USB RELAY";
			this.btnUsbRelay.UseVisualStyleBackColor = true;
			this.AcceptButton = this.btnOK;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(350, 383);
			this.Controls.Add(this.btnUsbRelay);
			this.Controls.Add(this.btnSpeed);
			this.Controls.Add(this.btn_Pid_Go);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.tbPosition);
			this.Controls.Add(this.btnDownZ);
			this.Controls.Add(this.btnUpZ);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "SoftwareJoystick";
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
		private Button btnOK;
		private BackgroundWorker backgroundWorker1;
		private Button btnUpZ;
		private Button btnDownZ;
		private TextBox tbPosition;
		private Label label1;
		private Button btn_Pid_Go;
		private Button btnSpeed;
		private Button btnUsbRelay;
	}
}
