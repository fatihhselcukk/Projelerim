using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class LaserAngleForm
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
			this.btnOK = new System.Windows.Forms.Button();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.btn0 = new System.Windows.Forms.Button();
			this.btn45 = new System.Windows.Forms.Button();
			this.btn45Minus = new System.Windows.Forms.Button();
			this.btn90Minus = new System.Windows.Forms.Button();
			this.btn90 = new System.Windows.Forms.Button();
			this.btn135Minus = new System.Windows.Forms.Button();
			this.btn135 = new System.Windows.Forms.Button();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(350, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(151, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Lazer Kafa Açı Ayarı";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(318, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 350);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(350, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.btn0.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn0.Location = new System.Drawing.Point(120, 53);
			this.btn0.Name = "btn0";
			this.btn0.Size = new System.Drawing.Size(102, 88);
			this.btn0.TabIndex = 87;
			this.btn0.Text = "0";
			this.btn0.UseVisualStyleBackColor = true;
			this.btn0.Click += new System.EventHandler(this.btn0_Click);
			this.btn45.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn45.Location = new System.Drawing.Point(228, 53);
			this.btn45.Name = "btn45";
			this.btn45.Size = new System.Drawing.Size(102, 88);
			this.btn45.TabIndex = 88;
			this.btn45.Text = "+45";
			this.btn45.UseVisualStyleBackColor = true;
			this.btn45.Click += new System.EventHandler(this.btn45_Click_1);
			this.btn45Minus.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn45Minus.Location = new System.Drawing.Point(12, 53);
			this.btn45Minus.Name = "btn45Minus";
			this.btn45Minus.Size = new System.Drawing.Size(102, 88);
			this.btn45Minus.TabIndex = 89;
			this.btn45Minus.Text = "-45";
			this.btn45Minus.UseVisualStyleBackColor = true;
			this.btn45Minus.Click += new System.EventHandler(this.btn45_Click);
			this.btn90Minus.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn90Minus.Location = new System.Drawing.Point(12, 147);
			this.btn90Minus.Name = "btn90Minus";
			this.btn90Minus.Size = new System.Drawing.Size(102, 88);
			this.btn90Minus.TabIndex = 92;
			this.btn90Minus.Text = "-90";
			this.btn90Minus.UseVisualStyleBackColor = true;
			this.btn90Minus.Click += new System.EventHandler(this.btn90Minus_Click);
			this.btn90.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn90.Location = new System.Drawing.Point(228, 147);
			this.btn90.Name = "btn90";
			this.btn90.Size = new System.Drawing.Size(102, 88);
			this.btn90.TabIndex = 91;
			this.btn90.Text = "+90";
			this.btn90.UseVisualStyleBackColor = true;
			this.btn90.Click += new System.EventHandler(this.btn90_Click);
			this.btn135Minus.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn135Minus.Location = new System.Drawing.Point(12, 241);
			this.btn135Minus.Name = "btn135Minus";
			this.btn135Minus.Size = new System.Drawing.Size(102, 88);
			this.btn135Minus.TabIndex = 95;
			this.btn135Minus.Text = "-135";
			this.btn135Minus.UseVisualStyleBackColor = true;
			this.btn135Minus.Click += new System.EventHandler(this.btn135Minus_Click);
			this.btn135.Font = new System.Drawing.Font("Microsoft Sans Serif", 21.75f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btn135.Location = new System.Drawing.Point(228, 241);
			this.btn135.Name = "btn135";
			this.btn135.Size = new System.Drawing.Size(102, 88);
			this.btn135.TabIndex = 94;
			this.btn135.Text = "+135";
			this.btn135.UseVisualStyleBackColor = true;
			this.btn135.Click += new System.EventHandler(this.btn135_Click);
			this.AcceptButton = this.btnOK;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(350, 383);
			this.Controls.Add(this.btn135Minus);
			this.Controls.Add(this.btn135);
			this.Controls.Add(this.btn90Minus);
			this.Controls.Add(this.btn90);
			this.Controls.Add(this.btn45Minus);
			this.Controls.Add(this.btn45);
			this.Controls.Add(this.btn0);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "LaserAngleForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Label lblTitle;
		private Button btnOK;
		private BackgroundWorker backgroundWorker1;
		private Button btn0;
		private Button btn45;
		private Button btn45Minus;
		private Button btn90Minus;
		private Button btn90;
		private Button btn135Minus;
		private Button btn135;
	}
}
