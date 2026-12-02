using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using ColorProgressBar;
using SiLite.Properties;

namespace SiLite
{
	partial class FormResult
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
			this.lblFeatureName = new System.Windows.Forms.Label();
			this.clickTimer = new System.Windows.Forms.Timer(this.components);
			this.pnlIcon = new System.Windows.Forms.Panel();
			this.lblResult = new System.Windows.Forms.Label();
			this.colorDialog1 = new System.Windows.Forms.ColorDialog();
			this.colorProgressBar = new global::ColorProgressBar.ColorProgressBar();
			this.lblNominal = new System.Windows.Forms.Label();
			this.SuspendLayout();
			this.lblFeatureName.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblFeatureName.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.lblFeatureName.Location = new System.Drawing.Point(51, 8);
			this.lblFeatureName.Name = "lblFeatureName";
			this.lblFeatureName.Size = new System.Drawing.Size(188, 30);
			this.lblFeatureName.TabIndex = 2;
			this.lblFeatureName.Text = "Origin";
			this.pnlIcon.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.pnlIcon.BackgroundImage = SiLite.Properties.Resources.iconOrigin;
			this.pnlIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.pnlIcon.Location = new System.Drawing.Point(2, 2);
			this.pnlIcon.Name = "pnlIcon";
			this.pnlIcon.Size = new System.Drawing.Size(40, 40);
			this.pnlIcon.TabIndex = 1;
			this.lblResult.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblResult.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblResult.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblResult.ForeColor = System.Drawing.Color.Lime;
			this.lblResult.Location = new System.Drawing.Point(283, 8);
			this.lblResult.Name = "lblResult";
			this.lblResult.Size = new System.Drawing.Size(70, 30);
			this.lblResult.TabIndex = 3;
			this.lblResult.Text = "0";
			this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.colorProgressBar.BarColor = System.Drawing.Color.Lime;
			this.colorProgressBar.BorderColor = System.Drawing.Color.Black;
			this.colorProgressBar.FillStyle = global::ColorProgressBar.ColorProgressBar.FillStyles.Solid;
			this.colorProgressBar.Location = new System.Drawing.Point(357, 13);
			this.colorProgressBar.Maximum = 1000;
			this.colorProgressBar.Minimum = 0;
			this.colorProgressBar.Name = "colorProgressBar";
			this.colorProgressBar.Size = new System.Drawing.Size(193, 20);
			this.colorProgressBar.Step = 10;
			this.colorProgressBar.TabIndex = 4;
			this.colorProgressBar.Value = 500;
			this.lblNominal.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblNominal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblNominal.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNominal.ForeColor = System.Drawing.Color.FromArgb(224, 224, 224);
			this.lblNominal.Location = new System.Drawing.Point(211, 8);
			this.lblNominal.Name = "lblNominal";
			this.lblNominal.Size = new System.Drawing.Size(70, 30);
			this.lblNominal.TabIndex = 5;
			this.lblNominal.Text = "0";
			this.lblNominal.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
			this.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.ClientSize = new System.Drawing.Size(562, 45);
			this.Controls.Add(this.lblNominal);
			this.Controls.Add(this.colorProgressBar);
			this.Controls.Add(this.lblResult);
			this.Controls.Add(this.lblFeatureName);
			this.Controls.Add(this.pnlIcon);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormResult";
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "FormFeature";
			this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormResult_Paint);
			this.ResumeLayout(false);
		}

		#endregion

		public Label lblFeatureName;
		public Panel pnlIcon;
		private Timer clickTimer;
		public Label lblResult;
		private ColorDialog colorDialog1;
		public Label lblNominal;
	}
}
