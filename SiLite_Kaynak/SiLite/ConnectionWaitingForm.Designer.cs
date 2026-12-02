using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class ConnectionWaitingForm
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
			this.lblMessage = new System.Windows.Forms.Label();
			this.lblStepInfo = new System.Windows.Forms.Label();
			this.btnExitSleepMode = new System.Windows.Forms.Button();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).BeginInit();
			this.SuspendLayout();
			this.lblMessage.Font = new System.Drawing.Font("Microsoft Sans Serif", 24f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblMessage.ForeColor = System.Drawing.Color.White;
			this.lblMessage.Location = new System.Drawing.Point(230, 45);
			this.lblMessage.Name = "lblMessage";
			this.lblMessage.Size = new System.Drawing.Size(465, 45);
			this.lblMessage.TabIndex = 3;
			this.lblMessage.Text = "Ölçüm Yapılıyor, Bekleyiniz !";
			this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.lblMessage.Click += new System.EventHandler(this.lblMessage_Click);
			this.lblStepInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 22f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
			this.lblStepInfo.ForeColor = System.Drawing.Color.FromArgb(180, 210, 255);
			this.lblStepInfo.Location = new System.Drawing.Point(230, 93);
			this.lblStepInfo.Name = "lblStepInfo";
			this.lblStepInfo.Size = new System.Drawing.Size(465, 42);
			this.lblStepInfo.TabIndex = 6;
			this.lblStepInfo.Text = "";
			this.lblStepInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.btnExitSleepMode.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnExitSleepMode.Location = new System.Drawing.Point(369, 97);
			this.btnExitSleepMode.Name = "btnExitSleepMode";
			this.btnExitSleepMode.Size = new System.Drawing.Size(128, 30);
			this.btnExitSleepMode.TabIndex = 5;
			this.btnExitSleepMode.Text = "<< Kapat >>";
			this.btnExitSleepMode.UseVisualStyleBackColor = true;
			this.btnExitSleepMode.Visible = false;
			this.btnExitSleepMode.Click += new System.EventHandler(this.btnExitSleepMode_Click);
			this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
			this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.pictureBox1.Image = SiLite.Properties.Resources.output_onlinegiftools;
			this.pictureBox1.InitialImage = null;
			this.pictureBox1.Location = new System.Drawing.Point(12, 12);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(217, 115);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(36, 45, 49);
			this.ClientSize = new System.Drawing.Size(707, 145);
			this.Controls.Add(this.lblStepInfo);
			this.Controls.Add(this.btnExitSleepMode);
			this.Controls.Add(this.lblMessage);
			this.Controls.Add(this.pictureBox1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "ConnectionWaitingForm";
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "CameraConnectionIssueForm";
			this.TopMost = true;
			this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CamSleepForm_FormClosed);
			this.Load += new System.EventHandler(this.CameraConnectionIssueForm_Load);
			((System.ComponentModel.ISupportInitialize)this.pictureBox1).EndInit();
			this.ResumeLayout(false);
		}

		#endregion

		private PictureBox pictureBox1;
		private Label lblMessage;
		private Label lblStepInfo;
		private Button btnExitSleepMode;
	}
}
