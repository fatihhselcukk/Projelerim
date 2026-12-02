using System;
using System.ComponentModel;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class FormWaitProperty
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
			this.label1 = new System.Windows.Forms.Label();
			this.tbWaitValue = new System.Windows.Forms.TextBox();
			this.label2 = new System.Windows.Forms.Label();
			this.cbSignalList = new System.Windows.Forms.ComboBox();
			this.label3 = new System.Windows.Forms.Label();
			this.rbTimer = new System.Windows.Forms.RadioButton();
			this.rbWaitSignal = new System.Windows.Forms.RadioButton();
			this.rbWaitUntil = new System.Windows.Forms.RadioButton();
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
			this.lblTitle.Size = new System.Drawing.Size(111, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Wait Özellikleri";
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
			this.btnOK.Location = new System.Drawing.Point(0, 298);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(339, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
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
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(43, 143);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(59, 25);
			this.label1.TabIndex = 96;
			this.label1.Text = "Süre :";
			this.tbWaitValue.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbWaitValue.Location = new System.Drawing.Point(104, 143);
			this.tbWaitValue.Name = "tbWaitValue";
			this.tbWaitValue.Size = new System.Drawing.Size(89, 29);
			this.tbWaitValue.TabIndex = 97;
			this.tbWaitValue.Text = "2500";
			this.tbWaitValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(199, 143);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(36, 25);
			this.label2.TabIndex = 98;
			this.label2.Text = "ms";
			this.cbSignalList.Enabled = false;
			this.cbSignalList.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbSignalList.FormattingEnabled = true;
			this.cbSignalList.Location = new System.Drawing.Point(104, 194);
			this.cbSignalList.Name = "cbSignalList";
			this.cbSignalList.Size = new System.Drawing.Size(162, 29);
			this.cbSignalList.TabIndex = 99;
			this.cbSignalList.SelectedIndexChanged += new System.EventHandler(this.cbSignalList_SelectedIndexChanged);
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(29, 195);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(73, 25);
			this.label3.TabIndex = 100;
			this.label3.Text = "Signal :";
			this.rbTimer.AutoSize = true;
			this.rbTimer.Checked = true;
			this.rbTimer.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.rbTimer.ForeColor = System.Drawing.Color.White;
			this.rbTimer.Location = new System.Drawing.Point(25, 98);
			this.rbTimer.Name = "rbTimer";
			this.rbTimer.Size = new System.Drawing.Size(68, 25);
			this.rbTimer.TabIndex = 101;
			this.rbTimer.TabStop = true;
			this.rbTimer.Text = "Timer";
			this.rbTimer.UseVisualStyleBackColor = true;
			this.rbTimer.CheckedChanged += new System.EventHandler(this.rbTimer_CheckedChanged);
			this.rbWaitSignal.AutoSize = true;
			this.rbWaitSignal.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.rbWaitSignal.ForeColor = System.Drawing.Color.White;
			this.rbWaitSignal.Location = new System.Drawing.Point(98, 98);
			this.rbWaitSignal.Name = "rbWaitSignal";
			this.rbWaitSignal.Size = new System.Drawing.Size(106, 25);
			this.rbWaitSignal.TabIndex = 102;
			this.rbWaitSignal.Text = "Wait Signal";
			this.rbWaitSignal.UseVisualStyleBackColor = true;
			this.rbWaitSignal.CheckedChanged += new System.EventHandler(this.rbWaitSignal_CheckedChanged);
			this.rbWaitUntil.AutoSize = true;
			this.rbWaitUntil.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.rbWaitUntil.ForeColor = System.Drawing.Color.White;
			this.rbWaitUntil.Location = new System.Drawing.Point(210, 98);
			this.rbWaitUntil.Name = "rbWaitUntil";
			this.rbWaitUntil.Size = new System.Drawing.Size(112, 25);
			this.rbWaitUntil.TabIndex = 103;
			this.rbWaitUntil.Text = "End Routine";
			this.rbWaitUntil.UseVisualStyleBackColor = true;
			this.rbWaitUntil.CheckedChanged += new System.EventHandler(this.tbWaitUntil_CheckedChanged);
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(339, 331);
			this.Controls.Add(this.rbWaitUntil);
			this.Controls.Add(this.rbWaitSignal);
			this.Controls.Add(this.rbTimer);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.cbSignalList);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.tbWaitValue);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.tbFeatureName);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "FormWaitProperty";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.FormWaitProperty_Load);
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
		private Label label1;
		public TextBox tbWaitValue;
		private Label label2;
		private ComboBox cbSignalList;
		private Label label3;
		private RadioButton rbTimer;
		private RadioButton rbWaitSignal;
		private RadioButton rbWaitUntil;
	}
}
