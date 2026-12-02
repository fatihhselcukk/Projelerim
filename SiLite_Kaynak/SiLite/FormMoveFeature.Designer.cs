using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormMoveFeature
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
			this.btnOK = new System.Windows.Forms.Button();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.label1 = new System.Windows.Forms.Label();
			this.cbSelected = new System.Windows.Forms.ComboBox();
			this.cbMoveTo = new System.Windows.Forms.ComboBox();
			this.label2 = new System.Windows.Forms.Label();
			this.btnExitApplication = new System.Windows.Forms.Button();
			this.rbBefore = new System.Windows.Forms.RadioButton();
			this.rbAfter = new System.Windows.Forms.RadioButton();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(339, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(110, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Nesne Taşıma";
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 221);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(339, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "<< Taşı >>";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(12, 50);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(84, 25);
			this.label1.TabIndex = 96;
			this.label1.Text = "Taşınan :";
			this.cbSelected.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbSelected.FormattingEnabled = true;
			this.cbSelected.Items.AddRange(new object[7] { "720", "460", "360", "270", "180", "90", "45" });
			this.cbSelected.Location = new System.Drawing.Point(102, 50);
			this.cbSelected.Name = "cbSelected";
			this.cbSelected.Size = new System.Drawing.Size(133, 29);
			this.cbSelected.TabIndex = 97;
			this.cbMoveTo.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbMoveTo.FormattingEnabled = true;
			this.cbMoveTo.Items.AddRange(new object[7] { "720", "460", "360", "270", "180", "90", "45" });
			this.cbMoveTo.Location = new System.Drawing.Point(157, 142);
			this.cbMoveTo.Name = "cbMoveTo";
			this.cbMoveTo.Size = new System.Drawing.Size(142, 29);
			this.cbMoveTo.TabIndex = 99;
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(12, 142);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(139, 25);
			this.label2.TabIndex = 98;
			this.label2.Text = "Taşınacağı Yer :";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(307, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.rbBefore.AutoSize = true;
			this.rbBefore.ForeColor = System.Drawing.Color.White;
			this.rbBefore.Location = new System.Drawing.Point(66, 101);
			this.rbBefore.Name = "rbBefore";
			this.rbBefore.Size = new System.Drawing.Size(58, 17);
			this.rbBefore.TabIndex = 100;
			this.rbBefore.TabStop = true;
			this.rbBefore.Text = "Öncesi";
			this.rbBefore.UseVisualStyleBackColor = true;
			this.rbAfter.AutoSize = true;
			this.rbAfter.ForeColor = System.Drawing.Color.White;
			this.rbAfter.Location = new System.Drawing.Point(130, 101);
			this.rbAfter.Name = "rbAfter";
			this.rbAfter.Size = new System.Drawing.Size(60, 17);
			this.rbAfter.TabIndex = 101;
			this.rbAfter.TabStop = true;
			this.rbAfter.Text = "Sonrası";
			this.rbAfter.UseVisualStyleBackColor = true;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(339, 254);
			this.Controls.Add(this.rbAfter);
			this.Controls.Add(this.rbBefore);
			this.Controls.Add(this.cbMoveTo);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.cbSelected);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormMoveFeature";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Label lblTitle;
		private Button btnOK;
		private BackgroundWorker backgroundWorker1;
		private Label label1;
		private ComboBox cbSelected;
		private ComboBox cbMoveTo;
		private Label label2;
		private RadioButton rbBefore;
		private RadioButton rbAfter;
	}
}
