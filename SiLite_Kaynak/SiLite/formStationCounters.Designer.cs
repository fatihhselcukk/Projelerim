using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class formStationCounters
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
			this.lblLs1Total = new System.Windows.Forms.Label();
			this.lblTotalPfhfass = new System.Windows.Forms.Label();
			this.lblLs2Total = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.lblLs3Total = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.SuspendLayout();
			this.lblLs1Total.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
			this.lblLs1Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblLs1Total.ForeColor = System.Drawing.Color.Lime;
			this.lblLs1Total.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLs1Total.Location = new System.Drawing.Point(108, 9);
			this.lblLs1Total.Name = "lblLs1Total";
			this.lblLs1Total.Size = new System.Drawing.Size(77, 32);
			this.lblLs1Total.TabIndex = 7;
			this.lblLs1Total.Text = "0";
			this.lblLs1Total.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblTotalPfhfass.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTotalPfhfass.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblTotalPfhfass.Image = SiLite.Properties.Resources.icons8_Sigma_32px;
			this.lblTotalPfhfass.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblTotalPfhfass.Location = new System.Drawing.Point(12, 9);
			this.lblTotalPfhfass.Name = "lblTotalPfhfass";
			this.lblTotalPfhfass.Size = new System.Drawing.Size(90, 32);
			this.lblTotalPfhfass.TabIndex = 6;
			this.lblTotalPfhfass.Text = "LS1 :";
			this.lblTotalPfhfass.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblLs2Total.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
			this.lblLs2Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblLs2Total.ForeColor = System.Drawing.Color.Lime;
			this.lblLs2Total.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLs2Total.Location = new System.Drawing.Point(311, 9);
			this.lblLs2Total.Name = "lblLs2Total";
			this.lblLs2Total.Size = new System.Drawing.Size(77, 32);
			this.lblLs2Total.TabIndex = 9;
			this.lblLs2Total.Text = "0";
			this.lblLs2Total.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblLs2Total.Click += new System.EventHandler(this.label1_Click);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Image = SiLite.Properties.Resources.icons8_Sigma_32px;
			this.label2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label2.Location = new System.Drawing.Point(215, 9);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(90, 32);
			this.label2.TabIndex = 8;
			this.label2.Text = "LS2 :";
			this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.lblLs3Total.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);
			this.lblLs3Total.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblLs3Total.ForeColor = System.Drawing.Color.Lime;
			this.lblLs3Total.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.lblLs3Total.Location = new System.Drawing.Point(514, 9);
			this.lblLs3Total.Name = "lblLs3Total";
			this.lblLs3Total.Size = new System.Drawing.Size(77, 32);
			this.lblLs3Total.TabIndex = 11;
			this.lblLs3Total.Text = "0";
			this.lblLs3Total.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.label4.Font = new System.Drawing.Font("Segoe UI", 15.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Image = SiLite.Properties.Resources.icons8_Sigma_32px;
			this.label4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.label4.Location = new System.Drawing.Point(418, 9);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(90, 32);
			this.label4.TabIndex = 10;
			this.label4.Text = "LS3 :";
			this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
			this.BackColor = System.Drawing.Color.FromArgb(36, 36, 36);
			this.ClientSize = new System.Drawing.Size(604, 53);
			this.Controls.Add(this.lblLs3Total);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.lblLs2Total);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.lblLs1Total);
			this.Controls.Add(this.lblTotalPfhfass);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "formStationCounters";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "formStationCounters";
			this.ResumeLayout(false);
		}

		#endregion

		public Label lblLs1Total;
		private Label lblTotalPfhfass;
		public Label lblLs2Total;
		private Label label2;
		public Label lblLs3Total;
		private Label label4;
	}
}
