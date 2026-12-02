using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FeaturePropertyForm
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
			this.label1 = new System.Windows.Forms.Label();
			this.tbNominal = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.tbUpperTol = new System.Windows.Forms.TextBox();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.tbLowerTol = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.tbFeatureName = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.tbAddition = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.cbDeltaXYOfsett = new System.Windows.Forms.CheckBox();
			this.label7 = new System.Windows.Forms.Label();
			this.tbDeltaY = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.tbDeltaX = new System.Windows.Forms.TextBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.label9 = new System.Windows.Forms.Label();
			this.tbMultiply = new System.Windows.Forms.TextBox();
			this.panel1.SuspendLayout();
			this.groupBox1.SuspendLayout();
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
			this.lblTitle.Size = new System.Drawing.Size(87, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Tolerances";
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
			this.btnOK.Location = new System.Drawing.Point(0, 336);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(339, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(33, 171);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(45, 25);
			this.label1.TabIndex = 87;
			this.label1.Text = "Tol :";
			this.tbNominal.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbNominal.Location = new System.Drawing.Point(80, 169);
			this.tbNominal.Name = "tbNominal";
			this.tbNominal.Size = new System.Drawing.Size(79, 29);
			this.tbNominal.TabIndex = 88;
			this.tbNominal.Text = "0.0";
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(77, 135);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(84, 25);
			this.label3.TabIndex = 89;
			this.label3.Text = "Nominal";
			this.tbUpperTol.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbUpperTol.Location = new System.Drawing.Point(165, 169);
			this.tbUpperTol.Name = "tbUpperTol";
			this.tbUpperTol.Size = new System.Drawing.Size(79, 29);
			this.tbUpperTol.TabIndex = 90;
			this.tbUpperTol.Text = "0.2";
			this.tbLowerTol.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbLowerTol.Location = new System.Drawing.Point(250, 169);
			this.tbLowerTol.Name = "tbLowerTol";
			this.tbLowerTol.Size = new System.Drawing.Size(79, 29);
			this.tbLowerTol.TabIndex = 91;
			this.tbLowerTol.Text = "0.2";
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(173, 135);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(64, 25);
			this.label2.TabIndex = 92;
			this.label2.Text = "Upper";
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Location = new System.Drawing.Point(258, 135);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(63, 25);
			this.label4.TabIndex = 93;
			this.label4.Text = "Lower";
			this.tbFeatureName.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbFeatureName.Location = new System.Drawing.Point(80, 49);
			this.tbFeatureName.Name = "tbFeatureName";
			this.tbFeatureName.Size = new System.Drawing.Size(164, 29);
			this.tbFeatureName.TabIndex = 95;
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label5.Location = new System.Drawing.Point(7, 51);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(71, 25);
			this.label5.TabIndex = 94;
			this.label5.Text = "Name :";
			this.tbAddition.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbAddition.Location = new System.Drawing.Point(82, 94);
			this.tbAddition.Name = "tbAddition";
			this.tbAddition.Size = new System.Drawing.Size(79, 29);
			this.tbAddition.TabIndex = 99;
			this.tbAddition.Text = "1";
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label6.Location = new System.Drawing.Point(27, 94);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(55, 25);
			this.label6.TabIndex = 100;
			this.label6.Text = "Add :";
			this.cbDeltaXYOfsett.AutoSize = true;
			this.cbDeltaXYOfsett.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbDeltaXYOfsett.ForeColor = System.Drawing.Color.White;
			this.cbDeltaXYOfsett.Location = new System.Drawing.Point(16, 211);
			this.cbDeltaXYOfsett.Name = "cbDeltaXYOfsett";
			this.cbDeltaXYOfsett.Size = new System.Drawing.Size(172, 29);
			this.cbDeltaXYOfsett.TabIndex = 101;
			this.cbDeltaXYOfsett.Text = "XY Offset Uygula";
			this.cbDeltaXYOfsett.UseVisualStyleBackColor = true;
			this.cbDeltaXYOfsett.CheckedChanged += new System.EventHandler(this.cbDeltaXYOfsett_CheckedChanged);
			this.label7.AutoSize = true;
			this.label7.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label7.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label7.Location = new System.Drawing.Point(151, 25);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(32, 25);
			this.label7.TabIndex = 105;
			this.label7.Text = "Y :";
			this.tbDeltaY.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbDeltaY.Location = new System.Drawing.Point(189, 25);
			this.tbDeltaY.Name = "tbDeltaY";
			this.tbDeltaY.Size = new System.Drawing.Size(79, 29);
			this.tbDeltaY.TabIndex = 104;
			this.tbDeltaY.Text = "0.0";
			this.label8.AutoSize = true;
			this.label8.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label8.Location = new System.Drawing.Point(24, 25);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(32, 25);
			this.label8.TabIndex = 103;
			this.label8.Text = "X :";
			this.tbDeltaX.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbDeltaX.Location = new System.Drawing.Point(64, 25);
			this.tbDeltaX.Name = "tbDeltaX";
			this.tbDeltaX.Size = new System.Drawing.Size(79, 29);
			this.tbDeltaX.TabIndex = 102;
			this.tbDeltaX.Text = "0.0";
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.tbDeltaY);
			this.groupBox1.Controls.Add(this.label8);
			this.groupBox1.Controls.Add(this.tbDeltaX);
			this.groupBox1.Enabled = false;
			this.groupBox1.ForeColor = System.Drawing.Color.White;
			this.groupBox1.Location = new System.Drawing.Point(16, 243);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(311, 77);
			this.groupBox1.TabIndex = 106;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "XY Offset";
			this.label9.AutoSize = true;
			this.label9.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label9.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label9.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label9.Location = new System.Drawing.Point(166, 94);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(58, 25);
			this.label9.TabIndex = 108;
			this.label9.Text = "Mul. :";
			this.tbMultiply.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbMultiply.Location = new System.Drawing.Point(226, 94);
			this.tbMultiply.Name = "tbMultiply";
			this.tbMultiply.Size = new System.Drawing.Size(79, 29);
			this.tbMultiply.TabIndex = 107;
			this.tbMultiply.Text = "1";
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(339, 369);
			this.Controls.Add(this.label9);
			this.Controls.Add(this.tbMultiply);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.cbDeltaXYOfsett);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.tbAddition);
			this.Controls.Add(this.tbFeatureName);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.tbLowerTol);
			this.Controls.Add(this.tbUpperTol);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.tbNominal);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FeaturePropertyForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.FeaturePropertyForm_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Label lblTitle;
		private Button btnOK;
		private Label label1;
		private Label label3;
		private BackgroundWorker backgroundWorker1;
		public TextBox tbNominal;
		public TextBox tbUpperTol;
		public TextBox tbLowerTol;
		private Label label2;
		private Label label4;
		public TextBox tbFeatureName;
		private Label label5;
		public TextBox tbAddition;
		private Label label6;
		public CheckBox cbDeltaXYOfsett;
		private Label label7;
		public TextBox tbDeltaY;
		private Label label8;
		public TextBox tbDeltaX;
		private GroupBox groupBox1;
		private Label label9;
		public TextBox tbMultiply;
	}
}
