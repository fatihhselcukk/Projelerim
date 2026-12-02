using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class ConstructionSelectForm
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
			this.label2 = new System.Windows.Forms.Label();
			this.cbConstructType = new System.Windows.Forms.ComboBox();
			this.btnOK = new System.Windows.Forms.Button();
			this.label1 = new System.Windows.Forms.Label();
			this.tbSelectedItem1 = new System.Windows.Forms.TextBox();
			this.label3 = new System.Windows.Forms.Label();
			this.tbSelectedItem2 = new System.Windows.Forms.TextBox();
			this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
			this.btnAdd = new System.Windows.Forms.Button();
			this.btnDel2 = new System.Windows.Forms.Button();
			this.btnDel1 = new System.Windows.Forms.Button();
			this.cbConstructPointType = new System.Windows.Forms.ComboBox();
			this.label4 = new System.Windows.Forms.Label();
			this.tbFallingEdgeDistance = new System.Windows.Forms.TextBox();
			this.lblFallingEdge = new System.Windows.Forms.Label();
			this.panel1.SuspendLayout();
			this.SuspendLayout();
			this.panel1.BackColor = System.Drawing.Color.FromArgb(45, 45, 49);
			this.panel1.Controls.Add(this.lblTitle);
			this.panel1.Controls.Add(this.btnExitApplication);
			this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
			this.panel1.Location = new System.Drawing.Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(271, 32);
			this.panel1.TabIndex = 7;
			this.panel1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseDown);
			this.panel1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseMove);
			this.panel1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.panel1_MouseUp);
			this.lblTitle.AutoSize = true;
			this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitle.ForeColor = System.Drawing.Color.White;
			this.lblTitle.Location = new System.Drawing.Point(8, 5);
			this.lblTitle.Name = "lblTitle";
			this.lblTitle.Size = new System.Drawing.Size(78, 20);
			this.lblTitle.TabIndex = 4;
			this.lblTitle.Text = "Construct";
			this.btnExitApplication.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnExitApplication.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnExitApplication.Dock = System.Windows.Forms.DockStyle.Right;
			this.btnExitApplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnExitApplication.Location = new System.Drawing.Point(239, 0);
			this.btnExitApplication.Name = "btnExitApplication";
			this.btnExitApplication.Size = new System.Drawing.Size(32, 32);
			this.btnExitApplication.TabIndex = 3;
			this.btnExitApplication.UseVisualStyleBackColor = true;
			this.btnExitApplication.Click += new System.EventHandler(this.btnExitApplication_Click);
			this.label2.AutoSize = true;
			this.label2.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label2.Location = new System.Drawing.Point(19, 48);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(55, 25);
			this.label2.TabIndex = 82;
			this.label2.Text = "Geo :";
			this.cbConstructType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbConstructType.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbConstructType.FormattingEnabled = true;
			this.cbConstructType.Location = new System.Drawing.Point(80, 46);
			this.cbConstructType.Name = "cbConstructType";
			this.cbConstructType.Size = new System.Drawing.Size(172, 29);
			this.cbConstructType.TabIndex = 83;
			this.cbConstructType.SelectedIndexChanged += new System.EventHandler(this.cbConstructType_SelectedIndexChanged);
			this.btnOK.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.btnOK.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOK.ForeColor = System.Drawing.Color.Black;
			this.btnOK.Location = new System.Drawing.Point(0, 240);
			this.btnOK.Name = "btnOK";
			this.btnOK.Size = new System.Drawing.Size(271, 33);
			this.btnOK.TabIndex = 86;
			this.btnOK.Text = "Tamam";
			this.btnOK.UseVisualStyleBackColor = true;
			this.btnOK.Click += new System.EventHandler(this.btnOK_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label1.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label1.Location = new System.Drawing.Point(17, 87);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(57, 25);
			this.label1.TabIndex = 87;
			this.label1.Text = "Roi 1:";
			this.label1.Visible = false;
			this.tbSelectedItem1.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbSelectedItem1.Location = new System.Drawing.Point(80, 85);
			this.tbSelectedItem1.Name = "tbSelectedItem1";
			this.tbSelectedItem1.ReadOnly = true;
			this.tbSelectedItem1.Size = new System.Drawing.Size(136, 29);
			this.tbSelectedItem1.TabIndex = 88;
			this.tbSelectedItem1.Visible = false;
			this.tbSelectedItem1.Click += new System.EventHandler(this.tbSelectedItem1_Click);
			this.label3.AutoSize = true;
			this.label3.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label3.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label3.Location = new System.Drawing.Point(17, 126);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(57, 25);
			this.label3.TabIndex = 89;
			this.label3.Text = "Roi 2:";
			this.label3.Visible = false;
			this.tbSelectedItem2.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbSelectedItem2.Location = new System.Drawing.Point(80, 124);
			this.tbSelectedItem2.Name = "tbSelectedItem2";
			this.tbSelectedItem2.ReadOnly = true;
			this.tbSelectedItem2.Size = new System.Drawing.Size(136, 29);
			this.tbSelectedItem2.TabIndex = 90;
			this.tbSelectedItem2.Visible = false;
			this.tbSelectedItem2.Click += new System.EventHandler(this.tbSelectedItem2_Click);
			this.btnAdd.BackgroundImage = SiLite.Properties.Resources.icons8_Sum_50px;
			this.btnAdd.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnAdd.Location = new System.Drawing.Point(136, 159);
			this.btnAdd.Name = "btnAdd";
			this.btnAdd.Size = new System.Drawing.Size(30, 30);
			this.btnAdd.TabIndex = 93;
			this.btnAdd.UseVisualStyleBackColor = true;
			this.btnAdd.Visible = false;
			this.btnDel2.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnDel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
			this.btnDel2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDel2.Location = new System.Drawing.Point(222, 123);
			this.btnDel2.Name = "btnDel2";
			this.btnDel2.Size = new System.Drawing.Size(30, 30);
			this.btnDel2.TabIndex = 92;
			this.btnDel2.UseVisualStyleBackColor = true;
			this.btnDel2.Visible = false;
			this.btnDel2.Click += new System.EventHandler(this.btnDel2_Click);
			this.btnDel1.BackgroundImage = SiLite.Properties.Resources.icons8_Close_Window_48px;
			this.btnDel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
			this.btnDel1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnDel1.Location = new System.Drawing.Point(222, 85);
			this.btnDel1.Name = "btnDel1";
			this.btnDel1.Size = new System.Drawing.Size(30, 30);
			this.btnDel1.TabIndex = 91;
			this.btnDel1.UseVisualStyleBackColor = true;
			this.btnDel1.Visible = false;
			this.btnDel1.Click += new System.EventHandler(this.btnDel1_Click);
			this.cbConstructPointType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbConstructPointType.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.cbConstructPointType.FormattingEnabled = true;
			this.cbConstructPointType.Items.AddRange(new object[4] { "MinMaxPoints", "InterSectionPoints", "LeftFallingEdgePoints", "RightFallingEdgePoints" });
			this.cbConstructPointType.Location = new System.Drawing.Point(87, 204);
			this.cbConstructPointType.Name = "cbConstructPointType";
			this.cbConstructPointType.Size = new System.Drawing.Size(172, 25);
			this.cbConstructPointType.TabIndex = 96;
			this.cbConstructPointType.SelectedIndexChanged += new System.EventHandler(this.cbConstructPointType_SelectedIndexChanged);
			this.label4.AutoSize = true;
			this.label4.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.label4.Location = new System.Drawing.Point(8, 207);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(75, 17);
			this.label4.TabIndex = 95;
			this.label4.Text = "Point Type :";
			this.tbFallingEdgeDistance.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbFallingEdgeDistance.Location = new System.Drawing.Point(80, 163);
			this.tbFallingEdgeDistance.Name = "tbFallingEdgeDistance";
			this.tbFallingEdgeDistance.Size = new System.Drawing.Size(103, 29);
			this.tbFallingEdgeDistance.TabIndex = 98;
			this.tbFallingEdgeDistance.Text = "0,1";
			this.tbFallingEdgeDistance.Visible = false;
			this.lblFallingEdge.AutoSize = true;
			this.lblFallingEdge.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.lblFallingEdge.Font = new System.Drawing.Font("Segoe UI", 14.25f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblFallingEdge.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.lblFallingEdge.Location = new System.Drawing.Point(22, 165);
			this.lblFallingEdge.Name = "lblFallingEdge";
			this.lblFallingEdge.Size = new System.Drawing.Size(52, 25);
			this.lblFallingEdge.TabIndex = 97;
			this.lblFallingEdge.Text = "Dist.:";
			this.lblFallingEdge.Visible = false;
			this.AcceptButton = this.btnOK;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(35, 35, 35);
			this.ClientSize = new System.Drawing.Size(271, 273);
			this.Controls.Add(this.tbFallingEdgeDistance);
			this.Controls.Add(this.lblFallingEdge);
			this.Controls.Add(this.cbConstructPointType);
			this.Controls.Add(this.label4);
			this.Controls.Add(this.btnAdd);
			this.Controls.Add(this.btnDel2);
			this.Controls.Add(this.btnDel1);
			this.Controls.Add(this.tbSelectedItem2);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.tbSelectedItem1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.btnOK);
			this.Controls.Add(this.cbConstructType);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.panel1);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "ConstructionSelectForm";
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
		private Label label2;
		private ComboBox cbConstructType;
		private Button btnOK;
		private Label label1;
		private Label label3;
		private Button btnDel1;
		private Button btnDel2;
		private BackgroundWorker backgroundWorker1;
		private Button btnAdd;
		public TextBox tbSelectedItem1;
		public TextBox tbSelectedItem2;
		private ComboBox cbConstructPointType;
		private Label label4;
		public TextBox tbFallingEdgeDistance;
		private Label lblFallingEdge;
	}
}
