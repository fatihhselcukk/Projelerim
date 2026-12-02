using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Management;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormInitialize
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
			this.pBoxLogo = new System.Windows.Forms.PictureBox();
			this.pBarInitialize = new System.Windows.Forms.ProgressBar();
			this.panel1 = new System.Windows.Forms.Panel();
			this.pnlLicense = new System.Windows.Forms.Panel();
			this.lblStatus = new System.Windows.Forms.Label();
			this.txtInfo = new System.Windows.Forms.Label();
			((System.ComponentModel.ISupportInitialize)this.pBoxLogo).BeginInit();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.pBoxLogo.Image = SiLite.Properties.Resources.AkimVision_Acilis;
			this.pBoxLogo.InitialImage = null;
			this.pBoxLogo.Location = new System.Drawing.Point(0, 0);
			this.pBoxLogo.Margin = new System.Windows.Forms.Padding(2);
			this.pBoxLogo.Name = "pBoxLogo";
			this.pBoxLogo.Size = new System.Drawing.Size(600, 347);
			this.pBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pBoxLogo.TabIndex = 0;
			this.pBoxLogo.TabStop = false;
			this.pBarInitialize.Location = new System.Drawing.Point(0, 469);
			this.pBarInitialize.Margin = new System.Windows.Forms.Padding(2);
			this.pBarInitialize.MarqueeAnimationSpeed = 20;
			this.pBarInitialize.Maximum = 20;
			this.pBarInitialize.Name = "pBarInitialize";
			this.pBarInitialize.Size = new System.Drawing.Size(600, 19);
			this.pBarInitialize.Step = 1;
			this.pBarInitialize.TabIndex = 1;
			this.pBarInitialize.SizeChanged += new System.EventHandler(this.pBarInitialize_SizeChanged);
			this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.pnlLicense);
			this.panel1.Controls.Add(this.lblStatus);
			this.panel1.Controls.Add(this.txtInfo);
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Margin = new System.Windows.Forms.Padding(2);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(600, 488);
			this.panel1.TabIndex = 2;
			this.pnlLicense.Location = new System.Drawing.Point(198, 351);
			this.pnlLicense.Name = "pnlLicense";
			this.pnlLicense.Size = new System.Drawing.Size(224, 76);
			this.pnlLicense.TabIndex = 2;
			this.pnlLicense.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlLicense_Paint);
			this.lblStatus.AutoSize = true;
			this.lblStatus.Location = new System.Drawing.Point(212, 439);
			this.lblStatus.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblStatus.Name = "lblStatus";
			this.lblStatus.Size = new System.Drawing.Size(44, 13);
			this.lblStatus.TabIndex = 1;
			this.lblStatus.Text = "Durum :";
			this.txtInfo.AutoSize = true;
			this.txtInfo.Location = new System.Drawing.Point(256, 439);
			this.txtInfo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.txtInfo.Name = "txtInfo";
			this.txtInfo.Size = new System.Drawing.Size(141, 13);
			this.txtInfo.TabIndex = 0;
			this.txtInfo.Text = "Lisanslar Kontrol Ediliyor.......";
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
			this.ClientSize = new System.Drawing.Size(600, 488);
			this.Controls.Add(this.pBarInitialize);
			this.Controls.Add(this.pBoxLogo);
			this.Controls.Add(this.panel1);
			this.ForeColor = System.Drawing.SystemColors.Control;
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "FormInitialize";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Akım Vision";
			this.Load += new System.EventHandler(this.FormInıtialize_Load);
			((System.ComponentModel.ISupportInitialize)this.pBoxLogo).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
		}

		#endregion

		private PictureBox pBoxLogo;
		private ProgressBar pBarInitialize;
		private Panel panel1;
		private Label lblStatus;
		private Label txtInfo;
		private Panel pnlLicense;
	}
}
