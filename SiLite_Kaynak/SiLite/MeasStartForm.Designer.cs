using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SiLite
{
	partial class MeasStartForm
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
			this.btnExit = new System.Windows.Forms.Button();
			this.btnStartMeas = new System.Windows.Forms.Button();
			this.btnLoadPart = new System.Windows.Forms.Button();
			this.SuspendLayout();
			this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnExit.Location = new System.Drawing.Point(489, 12);
			this.btnExit.Name = "btnExit";
			this.btnExit.Size = new System.Drawing.Size(128, 114);
			this.btnExit.TabIndex = 5;
			this.btnExit.Text = "<< IPTAL>>";
			this.btnExit.UseVisualStyleBackColor = true;
			this.btnExit.Click += new System.EventHandler(this.btnExitSleepMode_Click);
			this.btnStartMeas.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnStartMeas.Location = new System.Drawing.Point(280, 12);
			this.btnStartMeas.Name = "btnStartMeas";
			this.btnStartMeas.Size = new System.Drawing.Size(128, 114);
			this.btnStartMeas.TabIndex = 6;
			this.btnStartMeas.Text = "ÖLÇÜMÜ BAŞLAT";
			this.btnStartMeas.UseVisualStyleBackColor = true;
			this.btnStartMeas.Click += new System.EventHandler(this.btnStartMeas_Click);
			this.btnLoadPart.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnLoadPart.Location = new System.Drawing.Point(63, 12);
			this.btnLoadPart.Name = "btnLoadPart";
			this.btnLoadPart.Size = new System.Drawing.Size(128, 114);
			this.btnLoadPart.TabIndex = 7;
			this.btnLoadPart.Text = "PARÇA YÜKLE";
			this.btnLoadPart.UseVisualStyleBackColor = true;
			this.btnLoadPart.Click += new System.EventHandler(this.btnLoadPart_Click);
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(36, 45, 49);
			this.ClientSize = new System.Drawing.Size(707, 138);
			this.Controls.Add(this.btnLoadPart);
			this.Controls.Add(this.btnStartMeas);
			this.Controls.Add(this.btnExit);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "MeasStartForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "CameraConnectionIssueForm";
			this.TopMost = true;
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CamSleepForm_FormClosed);
			this.Load += new System.EventHandler(this.CameraConnectionIssueForm_Load);
			this.ResumeLayout(false);
		}

		#endregion

		private Button btnExit;
		public Button btnStartMeas;
		public Button btnLoadPart;
	}
}
