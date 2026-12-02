using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Structure;
using SiLite.Properties;

namespace SiLite
{
	partial class FormBigScreen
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
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.pBoxImage = new System.Windows.Forms.PictureBox();
			this.LBLaNNOTATİON = new System.Windows.Forms.Label();
			this.lblNokMeasurements = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.pBoxImage).BeginInit();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(1155, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(97, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "NOK Screen";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(1123, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.pBoxImage.BackColor = System.Drawing.Color.Black;
			this.pBoxImage.Location = new System.Drawing.Point(0, 32);
			this.pBoxImage.Name = "pBoxImage";
			this.pBoxImage.Size = new System.Drawing.Size(1155, 770);
			this.pBoxImage.TabIndex = 87;
			this.pBoxImage.TabStop = false;
			this.pBoxImage.Paint += new System.Windows.Forms.PaintEventHandler(this.pBoxImage_Paint);
			this.LBLaNNOTATİON.Font = new System.Drawing.Font("Segoe UI", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.LBLaNNOTATİON.ForeColor = System.Drawing.Color.Red;
			this.LBLaNNOTATİON.Location = new System.Drawing.Point(5, 808);
			this.LBLaNNOTATİON.Name = "LBLaNNOTATİON";
			this.LBLaNNOTATİON.Size = new System.Drawing.Size(1150, 86);
			this.LBLaNNOTATİON.TabIndex = 88;
			this.LBLaNNOTATİON.Text = "LÜTFEN İŞ PARÇASINI \"HURDA\" KUTUSUNA AT !!!";
			this.LBLaNNOTATİON.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblNokMeasurements.BackColor = System.Drawing.Color.Transparent;
			this.lblNokMeasurements.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNokMeasurements.ForeColor = System.Drawing.Color.Red;
			this.lblNokMeasurements.Location = new System.Drawing.Point(662, 716);
			this.lblNokMeasurements.Name = "lblNokMeasurements";
			this.lblNokMeasurements.Size = new System.Drawing.Size(481, 73);
			this.lblNokMeasurements.TabIndex = 89;
			this.lblNokMeasurements.TextAlign = System.Drawing.ContentAlignment.TopRight;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(1155, 900);
			this.Controls.Add(this.lblNokMeasurements);
			this.Controls.Add(this.LBLaNNOTATİON);
			this.Controls.Add(this.pBoxImage);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormBigScreen";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.FormBigScreen_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.pBoxImage).EndInit();
			this.ResumeLayout(false);
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Label lblTitle;
		private BackgroundWorker backgroundWorker1;
		private PictureBox pBoxImage;
		private Label LBLaNNOTATİON;
		private Label lblNokMeasurements;
	}
}
