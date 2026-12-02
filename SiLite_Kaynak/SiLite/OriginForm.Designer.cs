using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class OriginForm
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
			this.label1 = new System.Windows.Forms.Label();
			this.pbIcon = new System.Windows.Forms.PictureBox();
			this.panel1 = new System.Windows.Forms.Panel();
			((System.ComponentModel.ISupportInitialize)this.pbIcon).BeginInit();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.label1.BackColor = System.Drawing.SystemColors.Info;
			this.label1.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.Color.Black;
			this.label1.Location = new System.Drawing.Point(67, 3);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(430, 26);
			this.label1.TabIndex = 1;
			this.label1.Text = "Origin Point";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			this.pbIcon.BackColor = System.Drawing.Color.White;
			this.pbIcon.BackgroundImage = SiLite.Properties.Resources.icons8_Scatter_Plot_68px;
			this.pbIcon.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.pbIcon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
			this.pbIcon.Location = new System.Drawing.Point(3, 3);
			this.pbIcon.Name = "pbIcon";
			this.pbIcon.Size = new System.Drawing.Size(58, 58);
			this.pbIcon.TabIndex = 0;
			this.pbIcon.TabStop = false;
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.pbIcon);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(500, 65);
			this.panel1.TabIndex = 2;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(36, 36, 49);
			this.ClientSize = new System.Drawing.Size(500, 65);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "OriginForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
			this.Text = "OriginForm";
			((System.ComponentModel.ISupportInitialize)this.pbIcon).EndInit();
			this.panel1.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		#endregion

		private PictureBox pbIcon;
		private Label label1;
		private Panel panel1;
	}
}
