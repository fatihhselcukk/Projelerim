using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormPointsToRegressionProperty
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
			this.tbFeatureName = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.tbNumPoints = new System.Windows.Forms.TextBox();
			this.btnGetRoi = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.cbConstructType = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.cbSubFeature = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.tbCircleInnerOffset = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.tbCircleOuterOffset = new System.Windows.Forms.TextBox();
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
			this.lblTitle.Size = new System.Drawing.Size(203, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Points to Segment Property";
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
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 289);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(339, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.tbFeatureName.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbFeatureName.Location = new System.Drawing.Point(126, 49);
			this.tbFeatureName.Name = "tbFeatureName";
			this.tbFeatureName.Size = new System.Drawing.Size(187, 29);
			this.tbFeatureName.TabIndex = 95;
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label5.Location = new System.Drawing.Point(55, 51);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(71, 25);
			this.label5.TabIndex = 94;
			this.label5.Text = "Name :";
			this.tbNumPoints.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbNumPoints.Location = new System.Drawing.Point(126, 156);
			this.tbNumPoints.Name = "tbNumPoints";
			this.tbNumPoints.ReadOnly = true;
			this.tbNumPoints.Size = new System.Drawing.Size(115, 29);
			this.tbNumPoints.TabIndex = 97;
			this.tbNumPoints.TextChanged += new System.EventHandler(this.tbYPosition_TextChanged);
			this.btnGetRoi.Enabled = false;
			this.btnGetRoi.Location = new System.Drawing.Point(247, 157);
			this.btnGetRoi.Name = "btnGetRoi";
			this.btnGetRoi.Size = new System.Drawing.Size(66, 29);
			this.btnGetRoi.TabIndex = 99;
			this.btnGetRoi.Text = "get Roi";
			this.btnGetRoi.UseVisualStyleBackColor = true;
			this.btnGetRoi.Click += new System.EventHandler(this.btnGetPolyPoints_Click);
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(30, 156);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 25);
			this.label2.TabIndex = 100;
			this.label2.Text = "Pnts Size :";
			this.cbConstructType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbConstructType.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbConstructType.FormattingEnabled = true;
			this.cbConstructType.Items.AddRange(new object[6] { "Point", "Segment", "Circle", "Arc", "Plane", "Cylinder" });
			this.cbConstructType.Location = new System.Drawing.Point(126, 84);
			this.cbConstructType.Name = "cbConstructType";
			this.cbConstructType.Size = new System.Drawing.Size(115, 29);
			this.cbConstructType.TabIndex = 102;
			this.cbConstructType.SelectedIndexChanged += new System.EventHandler(this.cbConstructType_SelectedIndexChanged);
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(71, 86);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(55, 25);
			this.label3.TabIndex = 101;
			this.label3.Text = "Geo :";
			this.cbSubFeature.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbSubFeature.Enabled = false;
			this.cbSubFeature.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbSubFeature.FormattingEnabled = true;
			this.cbSubFeature.Items.AddRange(new object[3] { "MinPoint", "MaxPoint", "AverageZ" });
			this.cbSubFeature.Location = new System.Drawing.Point(126, 120);
			this.cbSubFeature.Name = "cbSubFeature";
			this.cbSubFeature.Size = new System.Drawing.Size(115, 29);
			this.cbSubFeature.TabIndex = 104;
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(5, 122);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(121, 25);
			this.label1.TabIndex = 103;
			this.label1.Text = "Sub Feature :";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Location = new System.Drawing.Point(6, 191);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(120, 25);
			this.label4.TabIndex = 106;
			this.label4.Text = "Inner Offset :";
			this.tbCircleInnerOffset.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbCircleInnerOffset.Location = new System.Drawing.Point(126, 191);
			this.tbCircleInnerOffset.Name = "tbCircleInnerOffset";
			this.tbCircleInnerOffset.ReadOnly = true;
			this.tbCircleInnerOffset.Size = new System.Drawing.Size(115, 29);
			this.tbCircleInnerOffset.TabIndex = 105;
			this.tbCircleInnerOffset.Text = "10";
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label6.Location = new System.Drawing.Point(2, 226);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(124, 25);
			this.label6.TabIndex = 108;
			this.label6.Text = "Outer Offset :";
			this.tbCircleOuterOffset.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbCircleOuterOffset.Location = new System.Drawing.Point(126, 226);
			this.tbCircleOuterOffset.Name = "tbCircleOuterOffset";
			this.tbCircleOuterOffset.ReadOnly = true;
			this.tbCircleOuterOffset.Size = new System.Drawing.Size(115, 29);
			this.tbCircleOuterOffset.TabIndex = 107;
			this.tbCircleOuterOffset.Text = "10";
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(339, 322);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.tbCircleOuterOffset);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.tbCircleInnerOffset);
			this.Controls.Add(this.cbSubFeature);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cbConstructType);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.btnGetRoi);
			this.Controls.Add(this.tbNumPoints);
			this.Controls.Add(this.tbFeatureName);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormPointsToRegressionProperty";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.FormPointsToSegmentProperty_Load);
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
		public TextBox tbFeatureName;
		private Label label5;
		public TextBox tbNumPoints;
		private Button btnGetRoi;
		private Label label2;
		private ComboBox cbConstructType;
		private Label label3;
		private ComboBox cbSubFeature;
		private Label label1;
		private Label label4;
		public TextBox tbCircleInnerOffset;
		private Label label6;
		public TextBox tbCircleOuterOffset;
	}
}
