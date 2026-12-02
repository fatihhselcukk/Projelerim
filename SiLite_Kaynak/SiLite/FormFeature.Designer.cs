using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormFeature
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
			this.components = new System.ComponentModel.Container();
			this.pnlDelete = new System.Windows.Forms.Panel();
			this.lblSil = new System.Windows.Forms.Label();
			this.lblFeatureName = new System.Windows.Forms.Label();
			this.pnlChange = new System.Windows.Forms.Panel();
			this.lblChange = new System.Windows.Forms.Label();
			this.clickTimer = new System.Windows.Forms.Timer(this.components);
			this.pnlIcon = new System.Windows.Forms.Panel();
			this.lblResult = new System.Windows.Forms.Label();
			this.lblPosZ = new System.Windows.Forms.Label();
			this.lblPosLaser = new System.Windows.Forms.Label();
			this.labelX = new System.Windows.Forms.Label();
			this.labelZ = new System.Windows.Forms.Label();
			this.labelLaser = new System.Windows.Forms.Label();
			this.lblPosX = new System.Windows.Forms.Label();
			this.pnlDelete.SuspendLayout();
			this.pnlChange.SuspendLayout();
			this.SuspendLayout();
			this.pnlDelete.BackColor = System.Drawing.Color.Red;
			this.pnlDelete.Controls.Add(this.lblSil);
			this.pnlDelete.Dock = System.Windows.Forms.DockStyle.Left;
			this.pnlDelete.Location = new System.Drawing.Point(0, 0);
			this.pnlDelete.Name = "pnlDelete";
			this.pnlDelete.Size = new System.Drawing.Size(50, 70);
			this.pnlDelete.TabIndex = 0;
			this.pnlDelete.Click += new System.EventHandler(this.pnlDelete_Click);
			this.pnlDelete.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlDelete_Paint_1);
			this.lblSil.AutoSize = true;
			this.lblSil.Font = new System.Drawing.Font("Microsoft Sans Serif", 15f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblSil.ForeColor = System.Drawing.Color.White;
			this.lblSil.Location = new System.Drawing.Point(7, 21);
			this.lblSil.Name = "lblSil";
			this.lblSil.Size = new System.Drawing.Size(34, 25);
			this.lblSil.TabIndex = 0;
			this.lblSil.Text = "Sil";
			this.lblSil.Click += new System.EventHandler(this.pnlDelete_Click);
			this.lblFeatureName.AutoSize = true;
			this.lblFeatureName.Font = new System.Drawing.Font("Segoe UI", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblFeatureName.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.lblFeatureName.Location = new System.Drawing.Point(129, 14);
			this.lblFeatureName.Name = "lblFeatureName";
			this.lblFeatureName.Size = new System.Drawing.Size(103, 40);
			this.lblFeatureName.TabIndex = 2;
			this.lblFeatureName.Text = "Origin";
			this.pnlChange.BackColor = System.Drawing.Color.RoyalBlue;
			this.pnlChange.Controls.Add(this.lblChange);
			this.pnlChange.Dock = System.Windows.Forms.DockStyle.Right;
			this.pnlChange.Location = new System.Drawing.Point(550, 0);
			this.pnlChange.Name = "pnlChange";
			this.pnlChange.Size = new System.Drawing.Size(70, 70);
			this.pnlChange.TabIndex = 1;
			this.pnlChange.Click += new System.EventHandler(this.pnlChange_Click);
			this.pnlChange.Paint += new System.Windows.Forms.PaintEventHandler(this.pnlChange_Paint);
			this.lblChange.AutoSize = true;
			this.lblChange.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblChange.ForeColor = System.Drawing.Color.White;
			this.lblChange.Location = new System.Drawing.Point(1, 23);
			this.lblChange.Name = "lblChange";
			this.lblChange.Size = new System.Drawing.Size(68, 20);
			this.lblChange.TabIndex = 0;
			this.lblChange.Text = "Düzenle";
			this.lblChange.Click += new System.EventHandler(this.pnlChange_Click);
			this.pnlIcon.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.pnlIcon.BackgroundImage = SiLite.Properties.Resources.iconOrigin;
			this.pnlIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.pnlIcon.Location = new System.Drawing.Point(53, 2);
			this.pnlIcon.Name = "pnlIcon";
			this.pnlIcon.Size = new System.Drawing.Size(66, 66);
			this.pnlIcon.TabIndex = 1;
			this.lblResult.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblResult.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblResult.ForeColor = System.Drawing.Color.Lime;
			this.lblResult.Location = new System.Drawing.Point(189, 7);
			this.lblResult.Name = "lblResult";
			this.lblResult.Size = new System.Drawing.Size(21, 18);
			this.lblResult.TabIndex = 3;
			this.lblResult.Text = "0";
			this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblResult.Visible = false;
			this.lblPosZ.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblPosZ.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPosZ.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPosZ.ForeColor = System.Drawing.Color.Lime;
			this.lblPosZ.Location = new System.Drawing.Point(348, 28);
			this.lblPosZ.Name = "lblPosZ";
			this.lblPosZ.Size = new System.Drawing.Size(88, 26);
			this.lblPosZ.TabIndex = 4;
			this.lblPosZ.Text = "0";
			this.lblPosZ.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblPosLaser.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblPosLaser.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPosLaser.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPosLaser.ForeColor = System.Drawing.Color.Lime;
			this.lblPosLaser.Location = new System.Drawing.Point(442, 28);
			this.lblPosLaser.Name = "lblPosLaser";
			this.lblPosLaser.Size = new System.Drawing.Size(68, 26);
			this.lblPosLaser.TabIndex = 5;
			this.lblPosLaser.Text = "0";
			this.lblPosLaser.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.labelX.AutoSize = true;
			this.labelX.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.labelX.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.labelX.Location = new System.Drawing.Point(287, 4);
			this.labelX.Name = "labelX";
			this.labelX.Size = new System.Drawing.Size(20, 21);
			this.labelX.TabIndex = 6;
			this.labelX.Text = "X";
			this.labelZ.AutoSize = true;
			this.labelZ.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.labelZ.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.labelZ.Location = new System.Drawing.Point(380, 4);
			this.labelZ.Name = "labelZ";
			this.labelZ.Size = new System.Drawing.Size(20, 21);
			this.labelZ.TabIndex = 7;
			this.labelZ.Text = "Z";
			this.labelLaser.AutoSize = true;
			this.labelLaser.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.labelLaser.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.labelLaser.Location = new System.Drawing.Point(449, 4);
			this.labelLaser.Name = "labelLaser";
			this.labelLaser.Size = new System.Drawing.Size(49, 21);
			this.labelLaser.TabIndex = 8;
			this.labelLaser.Text = "Laser";
			this.lblPosX.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblPosX.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblPosX.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblPosX.ForeColor = System.Drawing.Color.Lime;
			this.lblPosX.Location = new System.Drawing.Point(254, 28);
			this.lblPosX.Name = "lblPosX";
			this.lblPosX.Size = new System.Drawing.Size(88, 26);
			this.lblPosX.TabIndex = 9;
			this.lblPosX.Text = "0";
			this.lblPosX.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.ClientSize = new System.Drawing.Size(620, 70);
			this.Controls.Add(this.lblPosX);
			this.Controls.Add(this.labelLaser);
			this.Controls.Add(this.labelZ);
			this.Controls.Add(this.labelX);
			this.Controls.Add(this.lblPosLaser);
			this.Controls.Add(this.lblPosZ);
			this.Controls.Add(this.lblResult);
			this.Controls.Add(this.pnlChange);
			this.Controls.Add(this.lblFeatureName);
			this.Controls.Add(this.pnlIcon);
			this.Controls.Add(this.pnlDelete);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormFeature";
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "FormFeature";
			this.DoubleClick += new System.EventHandler(this.FormFeature_DoubleClick);
			this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.FormFeature_MouseDown);
			this.MouseMove += new System.Windows.Forms.MouseEventHandler(this.FormFeature_MouseMove);
			this.MouseUp += new System.Windows.Forms.MouseEventHandler(this.FormFeature_MouseUp);
			this.pnlDelete.ResumeLayout(false);
			this.pnlDelete.PerformLayout();
			this.pnlChange.ResumeLayout(false);
			this.pnlChange.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Panel pnlDelete;
		private Label lblSil;
		private Panel pnlChange;
		private Label lblChange;
		public Label lblFeatureName;
		public Panel pnlIcon;
		private Timer clickTimer;
		public Label lblResult;
		public Label lblPosZ;
		public Label lblPosLaser;
		public Label labelX;
		public Label labelZ;
		public Label labelLaser;
		public Label lblPosX;
	}
}
