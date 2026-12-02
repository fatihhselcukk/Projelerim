using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormPosTolerance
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
			this.lblXLoc = new System.Windows.Forms.Label();
			this.labelAngle = new System.Windows.Forms.Label();
			this.pnlIcon = new System.Windows.Forms.Panel();
			this.lblYLoc = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lblZLoc = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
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
			this.lblFeatureName.Size = new System.Drawing.Size(134, 40);
			this.lblFeatureName.TabIndex = 2;
			this.lblFeatureName.Text = "POS TOL";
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
			this.lblXLoc.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblXLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblXLoc.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblXLoc.ForeColor = System.Drawing.Color.Lime;
			this.lblXLoc.Location = new System.Drawing.Point(452, 7);
			this.lblXLoc.Name = "lblXLoc";
			this.lblXLoc.Size = new System.Drawing.Size(87, 26);
			this.lblXLoc.TabIndex = 9;
			this.lblXLoc.Text = "0";
			this.lblXLoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblXLoc.Click += new System.EventHandler(this.lblPosX_Click);
			this.labelAngle.AutoSize = true;
			this.labelAngle.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.labelAngle.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.labelAngle.Location = new System.Drawing.Point(418, 9);
			this.labelAngle.Name = "labelAngle";
			this.labelAngle.Size = new System.Drawing.Size(28, 21);
			this.labelAngle.TabIndex = 6;
			this.labelAngle.Text = "X :";
			this.pnlIcon.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.pnlIcon.BackgroundImage = SiLite.Properties.Resources.iconOrigin;
			this.pnlIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.pnlIcon.Location = new System.Drawing.Point(53, 2);
			this.pnlIcon.Name = "pnlIcon";
			this.pnlIcon.Size = new System.Drawing.Size(66, 66);
			this.pnlIcon.TabIndex = 1;
			this.lblYLoc.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblYLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblYLoc.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblYLoc.ForeColor = System.Drawing.Color.Lime;
			this.lblYLoc.Location = new System.Drawing.Point(452, 35);
			this.lblYLoc.Name = "lblYLoc";
			this.lblYLoc.Size = new System.Drawing.Size(87, 26);
			this.lblYLoc.TabIndex = 10;
			this.lblYLoc.Text = "0";
			this.lblYLoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label2.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.label2.Location = new System.Drawing.Point(418, 36);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(28, 21);
			this.label2.TabIndex = 11;
			this.label2.Text = "Y :";
			this.lblZLoc.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
			this.lblZLoc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.lblZLoc.Font = new System.Drawing.Font("Digital Readout Thick Upright", 18f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblZLoc.ForeColor = System.Drawing.Color.Lime;
			this.lblZLoc.Location = new System.Drawing.Point(325, 7);
			this.lblZLoc.Name = "lblZLoc";
			this.lblZLoc.Size = new System.Drawing.Size(87, 26);
			this.lblZLoc.TabIndex = 13;
			this.lblZLoc.Text = "0";
			this.lblZLoc.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.label3.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
			this.label3.Location = new System.Drawing.Point(291, 9);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(28, 21);
			this.label3.TabIndex = 12;
			this.label3.Text = "Z :";
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
			this.BackColor = System.Drawing.Color.FromArgb(20, 20, 20);
			this.ClientSize = new System.Drawing.Size(620, 70);
			this.Controls.Add(this.lblZLoc);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lblYLoc);
			this.Controls.Add(this.lblXLoc);
			this.Controls.Add(this.labelAngle);
			this.Controls.Add(this.pnlChange);
			this.Controls.Add(this.lblFeatureName);
			this.Controls.Add(this.pnlIcon);
			this.Controls.Add(this.pnlDelete);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormPosTolerance";
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "FormFeature";
			this.Load += new System.EventHandler(this.FormCreateCenter_Load);
			this.Paint += new System.Windows.Forms.PaintEventHandler(this.FormCreateCenter_Paint);
			this.DoubleClick += new System.EventHandler(this.FormCreateCenter_DoubleClick);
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
		public Label lblXLoc;
		public Label labelAngle;
		public Label lblYLoc;
		public Label label2;
		public Label lblZLoc;
		public Label label3;
	}
}
