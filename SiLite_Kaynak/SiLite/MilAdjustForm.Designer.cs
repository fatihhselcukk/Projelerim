using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class MilAdjustForm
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
			this.btnExitApplication = new System.Windows.Forms.Button();
			this.trackBarPeakWidthNominal = new System.Windows.Forms.TrackBar();
			this.trackBarPeakWidthDelta = new System.Windows.Forms.TrackBar();
			this.trackBarMinContrast = new System.Windows.Forms.TrackBar();
			this.panel1 = new System.Windows.Forms.Panel();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.lblMinContrast = new System.Windows.Forms.Label();
			this.lblPeakWidthDelta = new System.Windows.Forms.Label();
			this.lblPeakWidthNominal = new System.Windows.Forms.Label();
			this.btnUpdate = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)this.trackBarPeakWidthNominal).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.trackBarPeakWidthDelta).BeginInit();
			((System.ComponentModel.ISupportInitialize)this.trackBarMinContrast).BeginInit();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(368, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.trackBarPeakWidthNominal.Location = new System.Drawing.Point(30, 64);
			this.trackBarPeakWidthNominal.Maximum = 255;
			this.trackBarPeakWidthNominal.Name = "trackBarPeakWidthNominal";
			this.trackBarPeakWidthNominal.Size = new System.Drawing.Size(342, 45);
			this.trackBarPeakWidthNominal.TabIndex = 4;
			this.trackBarPeakWidthNominal.Scroll += new System.EventHandler(this.trackBarPeakWidthNominal_Scroll);
			this.trackBarPeakWidthDelta.Location = new System.Drawing.Point(30, 131);
			this.trackBarPeakWidthDelta.Maximum = 255;
			this.trackBarPeakWidthDelta.Name = "trackBarPeakWidthDelta";
			this.trackBarPeakWidthDelta.Size = new System.Drawing.Size(342, 45);
			this.trackBarPeakWidthDelta.TabIndex = 5;
			this.trackBarPeakWidthDelta.Scroll += new System.EventHandler(this.trackBarPeakWidthDelta_Scroll);
			this.trackBarMinContrast.Location = new System.Drawing.Point(30, 198);
			this.trackBarMinContrast.Maximum = 255;
			this.trackBarMinContrast.Name = "trackBarMinContrast";
			this.trackBarMinContrast.Size = new System.Drawing.Size(342, 45);
			this.trackBarMinContrast.TabIndex = 6;
			this.trackBarMinContrast.Scroll += new System.EventHandler(this.trackBarMinContrast_Scroll);
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(400, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.White;
			this.label1.Location = new System.Drawing.Point(8, 5);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(159, 20);
			this.label1.TabIndex = 4;
			this.label1.Text = "Lazer Profil İnce Ayar";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.Color.White;
			this.label2.Location = new System.Drawing.Point(9, 45);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(127, 16);
			this.label2.TabIndex = 5;
			this.label2.Text = "PeakWidthNominal:";
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.Color.White;
			this.label3.Location = new System.Drawing.Point(9, 112);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(109, 16);
			this.label3.TabIndex = 8;
			this.label3.Text = "PeakWidthDelta:";
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.Color.White;
			this.label4.Location = new System.Drawing.Point(9, 179);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(113, 16);
			this.label4.TabIndex = 9;
			this.label4.Text = "MinimumContrast:";
			this.lblMinContrast.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.lblMinContrast.AutoSize = true;
			this.lblMinContrast.Font = new System.Drawing.Font("Digital Readout Thick Upright", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMinContrast.ForeColor = System.Drawing.Color.Red;
			this.lblMinContrast.Location = new System.Drawing.Point(358, 180);
			this.lblMinContrast.Name = "lblMinContrast";
			this.lblMinContrast.Size = new System.Drawing.Size(14, 15);
			this.lblMinContrast.TabIndex = 10;
			this.lblMinContrast.Text = "0";
			this.lblMinContrast.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblPeakWidthDelta.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.lblPeakWidthDelta.AutoSize = true;
			this.lblPeakWidthDelta.Font = new System.Drawing.Font("Digital Readout Thick Upright", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPeakWidthDelta.ForeColor = System.Drawing.Color.Red;
			this.lblPeakWidthDelta.Location = new System.Drawing.Point(358, 112);
			this.lblPeakWidthDelta.Name = "lblPeakWidthDelta";
			this.lblPeakWidthDelta.Size = new System.Drawing.Size(14, 15);
			this.lblPeakWidthDelta.TabIndex = 11;
			this.lblPeakWidthDelta.Text = "0";
			this.lblPeakWidthDelta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblPeakWidthNominal.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
			this.lblPeakWidthNominal.AutoSize = true;
			this.lblPeakWidthNominal.Font = new System.Drawing.Font("Digital Readout Thick Upright", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPeakWidthNominal.ForeColor = System.Drawing.Color.Red;
			this.lblPeakWidthNominal.Location = new System.Drawing.Point(358, 45);
			this.lblPeakWidthNominal.Name = "lblPeakWidthNominal";
			this.lblPeakWidthNominal.Size = new System.Drawing.Size(14, 15);
			this.lblPeakWidthNominal.TabIndex = 12;
			this.lblPeakWidthNominal.Text = "0";
			this.lblPeakWidthNominal.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.btnUpdate.Location = new System.Drawing.Point(135, 237);
			this.btnUpdate.Name = "btnUpdate";
			this.btnUpdate.Size = new System.Drawing.Size(137, 33);
			this.btnUpdate.TabIndex = 13;
			this.btnUpdate.Text = "Kaydet - Kapat";
			this.btnUpdate.UseVisualStyleBackColor = true;
			this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(400, 276);
			this.Controls.Add(this.btnUpdate);
			this.Controls.Add(this.lblPeakWidthNominal);
			this.Controls.Add(this.lblPeakWidthDelta);
			this.Controls.Add(this.lblMinContrast);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.panel1);
			this.Controls.Add(this.trackBarMinContrast);
			this.Controls.Add(this.trackBarPeakWidthDelta);
			this.Controls.Add(this.trackBarPeakWidthNominal);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "MilAdjustForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			((System.ComponentModel.ISupportInitialize)this.trackBarPeakWidthNominal).EndInit();
			((System.ComponentModel.ISupportInitialize)this.trackBarPeakWidthDelta).EndInit();
			((System.ComponentModel.ISupportInitialize)this.trackBarMinContrast).EndInit();
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btnExitApplication;
		private TrackBar trackBarPeakWidthNominal;
		private TrackBar trackBarPeakWidthDelta;
		private TrackBar trackBarMinContrast;
		private Panel panel1;
		private Label label1;
		private Label label2;
		private Label label3;
		private Label label4;
		private Label lblMinContrast;
		private Label lblPeakWidthDelta;
		private Label lblPeakWidthNominal;
		private Button btnUpdate;
	}
}
