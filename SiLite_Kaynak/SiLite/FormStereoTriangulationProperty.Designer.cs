using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormStereoTriangulationProperty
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
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.cbConstructType = new System.Windows.Forms.ComboBox();
			this.tbSelectedItem2 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.tbSelectedItem1 = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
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
			this.lblTitle.Size = new System.Drawing.Size(214, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Stereo Triangulation property";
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
			this.btnOK.Location = new System.Drawing.Point(0, 266);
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
			this.tbNumPoints.Location = new System.Drawing.Point(126, 215);
			this.tbNumPoints.Name = "tbNumPoints";
			this.tbNumPoints.ReadOnly = true;
			this.tbNumPoints.Size = new System.Drawing.Size(137, 29);
			this.tbNumPoints.TabIndex = 97;
			this.tbNumPoints.TextChanged += new System.EventHandler(this.tbYPosition_TextChanged);
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(30, 215);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(96, 25);
			this.label2.TabIndex = 100;
			this.label2.Text = "Pnts Size :";
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(71, 180);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(55, 25);
			this.label3.TabIndex = 101;
			this.label3.Text = "Geo :";
			this.cbConstructType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbConstructType.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbConstructType.FormattingEnabled = true;
			this.cbConstructType.Items.AddRange(new object[1] { "Point3D" });
			this.cbConstructType.Location = new System.Drawing.Point(126, 179);
			this.cbConstructType.Name = "cbConstructType";
			this.cbConstructType.Size = new System.Drawing.Size(137, 29);
			this.cbConstructType.TabIndex = 102;
			this.cbConstructType.SelectedIndexChanged += new System.EventHandler(this.cbConstructType_SelectedIndexChanged);
			this.tbSelectedItem2.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbSelectedItem2.Location = new System.Drawing.Point(127, 123);
			this.tbSelectedItem2.Name = "tbSelectedItem2";
			this.tbSelectedItem2.ReadOnly = true;
			this.tbSelectedItem2.Size = new System.Drawing.Size(136, 29);
			this.tbSelectedItem2.TabIndex = 106;
			this.tbSelectedItem2.Click += new System.EventHandler(this.tbSelectedItem2_Click);
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(63, 120);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(61, 25);
			this.label1.TabIndex = 105;
			this.label1.Text = "Arg 2:";
			this.tbSelectedItem1.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbSelectedItem1.Location = new System.Drawing.Point(126, 86);
			this.tbSelectedItem1.Name = "tbSelectedItem1";
			this.tbSelectedItem1.ReadOnly = true;
			this.tbSelectedItem1.Size = new System.Drawing.Size(136, 29);
			this.tbSelectedItem1.TabIndex = 104;
			this.tbSelectedItem1.Click += new System.EventHandler(this.tbSelectedItem1_Click);
			this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Location = new System.Drawing.Point(63, 83);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(61, 25);
			this.label4.TabIndex = 103;
			this.label4.Text = "Arg 1:";
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(339, 299);
			this.Controls.Add(this.tbSelectedItem2);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.tbSelectedItem1);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.cbConstructType);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.tbNumPoints);
			this.Controls.Add(this.tbFeatureName);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormStereoTriangulationProperty";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.FormStereoTriangulationProperty_Load);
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
		private Label label2;
		private Label label3;
		private ComboBox cbConstructType;
		public TextBox tbSelectedItem2;
		private Label label1;
		public TextBox tbSelectedItem1;
		private Label label4;
	}
}
