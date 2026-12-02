using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class RoiPropertyForm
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
			this.btnExitApplication = new System.Windows.Forms.Button();
			this.panel1 = new System.Windows.Forms.Panel();
			this.lblTitle = new System.Windows.Forms.Label();
			this.btnDeleteRoi = new System.Windows.Forms.Button();
			this.label2 = new System.Windows.Forms.Label();
			this.cbEdgeType = new System.Windows.Forms.ComboBox();
			this.cbSearchDirection = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.btnOK = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.tbSubRegionSize = new System.Windows.Forms.TextBox();
			this.tbEdgeValueMin = new System.Windows.Forms.TextBox();
			this.label4 = new System.Windows.Forms.Label();
			this.tbEdgeSmoothness = new System.Windows.Forms.TextBox();
			this.label5 = new System.Windows.Forms.Label();
			this.tbFallingEdgeDistance = new System.Windows.Forms.TextBox();
			this.label6 = new System.Windows.Forms.Label();
			this.cbEdgeFinderFunctions = new System.Windows.Forms.ComboBox();
			this.label7 = new System.Windows.Forms.Label();
			this.tbAngle = new System.Windows.Forms.TextBox();
			this.label8 = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(288, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(320, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(38, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "ROI";
			this.btnDeleteRoi.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
			this.btnDeleteRoi.ForeColor = System.Drawing.Color.Red;
			this.btnDeleteRoi.Location = new System.Drawing.Point(1, 340);
			this.btnDeleteRoi.Name = "btnDeleteRoi";
			this.btnDeleteRoi.Size = new System.Drawing.Size(59, 33);
			this.btnDeleteRoi.TabIndex = 13;
			this.btnDeleteRoi.Text = "Sil";
			this.btnDeleteRoi.UseVisualStyleBackColor = true;
			this.btnDeleteRoi.Click += new System.EventHandler(this.btnDeleteRoi_Click);
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(7, 46);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(149, 25);
			this.label2.TabIndex = 82;
			this.label2.Text = "Kenar Algılama :";
			this.cbEdgeType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbEdgeType.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbEdgeType.FormattingEnabled = true;
			this.cbEdgeType.Location = new System.Drawing.Point(162, 46);
			this.cbEdgeType.Name = "cbEdgeType";
			this.cbEdgeType.Size = new System.Drawing.Size(129, 29);
			this.cbEdgeType.TabIndex = 83;
			this.cbEdgeType.SelectedIndexChanged += new System.EventHandler(this.cbEdgeType_SelectedIndexChanged);
			this.cbSearchDirection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbSearchDirection.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbSearchDirection.FormattingEnabled = true;
			this.cbSearchDirection.Location = new System.Drawing.Point(162, 80);
			this.cbSearchDirection.Name = "cbSearchDirection";
			this.cbSearchDirection.Size = new System.Drawing.Size(129, 29);
			this.cbSearchDirection.TabIndex = 85;
			this.cbSearchDirection.SelectedIndexChanged += new System.EventHandler(this.cbSearchDirection_SelectedIndexChanged);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(43, 80);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(113, 25);
			this.label1.TabIndex = 84;
			this.label1.Text = "Aram Yönü :";
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(258, 340);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(59, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(2, 158);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(155, 25);
			this.label3.TabIndex = 87;
			this.label3.Text = "Sub Region Size :";
			this.tbSubRegionSize.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbSubRegionSize.Location = new System.Drawing.Point(163, 154);
			this.tbSubRegionSize.Name = "tbSubRegionSize";
			this.tbSubRegionSize.Size = new System.Drawing.Size(60, 29);
			this.tbSubRegionSize.TabIndex = 88;
			this.tbSubRegionSize.Text = "25";
			this.tbSubRegionSize.TextChanged += new System.EventHandler(this.tbSubRegionSize_TextChanged);
			this.tbEdgeValueMin.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbEdgeValueMin.Location = new System.Drawing.Point(163, 189);
			this.tbEdgeValueMin.Name = "tbEdgeValueMin";
			this.tbEdgeValueMin.Size = new System.Drawing.Size(60, 29);
			this.tbEdgeValueMin.TabIndex = 90;
			this.tbEdgeValueMin.Text = "2";
			this.tbEdgeValueMin.TextChanged += new System.EventHandler(this.tbEdgeValueMin_TextChanged);
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label4.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Location = new System.Drawing.Point(2, 193);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(151, 25);
			this.label4.TabIndex = 89;
			this.label4.Text = "EdgeValue_Min :";
			this.tbEdgeSmoothness.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbEdgeSmoothness.Location = new System.Drawing.Point(163, 224);
			this.tbEdgeSmoothness.Name = "tbEdgeSmoothness";
			this.tbEdgeSmoothness.Size = new System.Drawing.Size(60, 29);
			this.tbEdgeSmoothness.TabIndex = 92;
			this.tbEdgeSmoothness.Text = "100";
			this.tbEdgeSmoothness.TextChanged += new System.EventHandler(this.tbEdgeSmoothness_TextChanged);
			this.label5.AutoSize = true;
			this.label5.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label5.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label5.Location = new System.Drawing.Point(15, 228);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(138, 25);
			this.label5.TabIndex = 91;
			this.label5.Text = "EdgeSmthness:";
			this.tbFallingEdgeDistance.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbFallingEdgeDistance.Location = new System.Drawing.Point(163, 259);
			this.tbFallingEdgeDistance.Name = "tbFallingEdgeDistance";
			this.tbFallingEdgeDistance.Size = new System.Drawing.Size(60, 29);
			this.tbFallingEdgeDistance.TabIndex = 94;
			this.tbFallingEdgeDistance.Text = "0,06";
			this.label6.AutoSize = true;
			this.label6.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label6.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label6.Location = new System.Drawing.Point(0, 263);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(153, 25);
			this.label6.TabIndex = 93;
			this.label6.Text = "F.Edge Max Dist.:";
			this.cbEdgeFinderFunctions.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbEdgeFinderFunctions.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbEdgeFinderFunctions.FormattingEnabled = true;
			this.cbEdgeFinderFunctions.Location = new System.Drawing.Point(162, 115);
			this.cbEdgeFinderFunctions.Name = "cbEdgeFinderFunctions";
			this.cbEdgeFinderFunctions.Size = new System.Drawing.Size(129, 29);
			this.cbEdgeFinderFunctions.TabIndex = 96;
			this.cbEdgeFinderFunctions.SelectedIndexChanged += new System.EventHandler(this.cbEdgeFinderFunctions_SelectedIndexChanged);
			this.label7.AutoSize = true;
			this.label7.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label7.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label7.Location = new System.Drawing.Point(42, 115);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(114, 25);
			this.label7.TabIndex = 95;
			this.label7.Text = "Kenar Func.:";
			this.tbAngle.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbAngle.Location = new System.Drawing.Point(163, 295);
			this.tbAngle.Name = "tbAngle";
			this.tbAngle.Size = new System.Drawing.Size(60, 29);
			this.tbAngle.TabIndex = 98;
			this.tbAngle.Text = "0";
			this.label8.AutoSize = true;
			this.label8.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label8.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label8.Location = new System.Drawing.Point(88, 298);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(65, 25);
			this.label8.TabIndex = 97;
			this.label8.Text = "Angle:";
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(320, 375);
			this.Controls.Add(this.tbAngle);
			this.Controls.Add(this.label8);
			this.Controls.Add(this.cbEdgeFinderFunctions);
			this.Controls.Add(this.label7);
			this.Controls.Add(this.tbFallingEdgeDistance);
			this.Controls.Add(this.label6);
			this.Controls.Add(this.tbEdgeSmoothness);
			this.Controls.Add(this.label5);
			this.Controls.Add(this.tbEdgeValueMin);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.tbSubRegionSize);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.cbSearchDirection);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.cbEdgeType);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.btnDeleteRoi);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "RoiPropertyForm";
			this.ShowIcon = false;
			this.ShowInTaskbar = false;
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "MilAdjustForm";
			this.TopMost = true;
			this.Load += new System.EventHandler(this.MultiMeasurementForm_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();
		}

		#endregion

		private Button btnExitApplication;
		private Panel panel1;
		private Button btnDeleteRoi;
		private Label lblTitle;
		private Label label2;
		private ComboBox cbEdgeType;
		private ComboBox cbSearchDirection;
		private Label label1;
		private Button btnOK;
		private Label label3;
		private TextBox tbSubRegionSize;
		private TextBox tbEdgeValueMin;
		private Label label4;
		private TextBox tbEdgeSmoothness;
		private Label label5;
		private TextBox tbFallingEdgeDistance;
		private Label label6;
		private ComboBox cbEdgeFinderFunctions;
		private Label label7;
		private TextBox tbAngle;
		private Label label8;
	}
}
