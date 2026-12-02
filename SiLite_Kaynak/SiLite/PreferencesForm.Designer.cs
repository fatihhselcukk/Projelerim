using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Windows.Forms;
using SiLite.Properties;

namespace SiLite
{
	partial class PreferencesForm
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
			this.pnlMenuBar = new System.Windows.Forms.Panel();
			this.btnMeasSetting = new System.Windows.Forms.Button();
			this.btnSaveData = new System.Windows.Forms.Button();
			this.btnOutputsSetting = new System.Windows.Forms.Button();
			this.btnDriverSetting = new System.Windows.Forms.Button();
			this.btnSensorSetting = new System.Windows.Forms.Button();
			this.pnlSetMain = new System.Windows.Forms.Panel();
			this.pnlMenuBar.SuspendLayout();
			this.SuspendLayout();
			this.pnlMenuBar.Controls.Add(this.btnMeasSetting);
			this.pnlMenuBar.Controls.Add(this.btnSaveData);
			this.pnlMenuBar.Controls.Add(this.btnOutputsSetting);
			this.pnlMenuBar.Controls.Add(this.btnDriverSetting);
			this.pnlMenuBar.Controls.Add(this.btnSensorSetting);
			this.pnlMenuBar.Location = new System.Drawing.Point(0, 0);
			this.pnlMenuBar.Name = "pnlMenuBar";
			this.pnlMenuBar.Size = new System.Drawing.Size(135, 788);
			this.pnlMenuBar.TabIndex = 0;
			this.btnMeasSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.btnMeasSetting.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnMeasSetting.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnMeasSetting.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.btnMeasSetting.Image = SiLite.Properties.Resources.icons8_Caliper_100px;
			this.btnMeasSetting.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnMeasSetting.Location = new System.Drawing.Point(3, 425);
			this.btnMeasSetting.Name = "btnMeasSetting";
			this.btnMeasSetting.Size = new System.Drawing.Size(132, 132);
			this.btnMeasSetting.TabIndex = 6;
			this.btnMeasSetting.Text = "Ölçüm";
			this.btnMeasSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnMeasSetting.UseVisualStyleBackColor = true;
			this.btnMeasSetting.Click += new System.EventHandler(this.btnMeasSetting_Click);
			this.btnSaveData.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.btnSaveData.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnSaveData.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSaveData.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.btnSaveData.Image = SiLite.Properties.Resources.icons8_Save_100px;
			this.btnSaveData.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnSaveData.Location = new System.Drawing.Point(3, 653);
			this.btnSaveData.Name = "btnSaveData";
			this.btnSaveData.Size = new System.Drawing.Size(132, 132);
			this.btnSaveData.TabIndex = 5;
			this.btnSaveData.Text = "Kaydet";
			this.btnSaveData.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnSaveData.UseVisualStyleBackColor = true;
			this.btnSaveData.Click += new System.EventHandler(this.btnSaveData_Click);
			this.btnOutputsSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.btnOutputsSetting.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnOutputsSetting.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnOutputsSetting.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.btnOutputsSetting.Image = SiLite.Properties.Resources.icons8_Transistor_100px;
			this.btnOutputsSetting.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnOutputsSetting.Location = new System.Drawing.Point(3, 287);
			this.btnOutputsSetting.Name = "btnOutputsSetting";
			this.btnOutputsSetting.Size = new System.Drawing.Size(132, 132);
			this.btnOutputsSetting.TabIndex = 4;
			this.btnOutputsSetting.Text = "Digital IO";
			this.btnOutputsSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnOutputsSetting.UseVisualStyleBackColor = true;
			this.btnOutputsSetting.Click += new System.EventHandler(this.btnOutputsSetting_Click);
			this.btnDriverSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.btnDriverSetting.Enabled = false;
			this.btnDriverSetting.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnDriverSetting.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnDriverSetting.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.btnDriverSetting.Image = SiLite.Properties.Resources.icons8_Turbocharger_100px;
			this.btnDriverSetting.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnDriverSetting.Location = new System.Drawing.Point(3, 149);
			this.btnDriverSetting.Name = "btnDriverSetting";
			this.btnDriverSetting.Size = new System.Drawing.Size(132, 132);
			this.btnDriverSetting.TabIndex = 3;
			this.btnDriverSetting.Text = "Sürücü";
			this.btnDriverSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnDriverSetting.UseVisualStyleBackColor = true;
			this.btnDriverSetting.Click += new System.EventHandler(this.btnDriverSetting_Click);
			this.btnSensorSetting.BackColor = System.Drawing.Color.FromArgb(36, 36, 40);
			this.btnSensorSetting.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.btnSensorSetting.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
			this.btnSensorSetting.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSensorSetting.ForeColor = System.Drawing.SystemColors.ButtonFace;
			this.btnSensorSetting.Image = SiLite.Properties.Resources.icons8_Lens_100px;
			this.btnSensorSetting.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
			this.btnSensorSetting.Location = new System.Drawing.Point(3, 11);
			this.btnSensorSetting.Name = "btnSensorSetting";
			this.btnSensorSetting.Size = new System.Drawing.Size(132, 132);
			this.btnSensorSetting.TabIndex = 2;
			this.btnSensorSetting.Text = "Sensör";
			this.btnSensorSetting.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
			this.btnSensorSetting.UseVisualStyleBackColor = false;
			this.btnSensorSetting.Click += new System.EventHandler(this.btnSensorSetting_Click);
			this.pnlSetMain.BackColor = System.Drawing.Color.FromArgb(36, 36, 40);
			this.pnlSetMain.Location = new System.Drawing.Point(140, 0);
			this.pnlSetMain.Name = "pnlSetMain";
			this.pnlSetMain.Size = new System.Drawing.Size(1116, 788);
			this.pnlSetMain.TabIndex = 1;
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.FromArgb(36, 36, 49);
			this.ClientSize = new System.Drawing.Size(1256, 788);
			this.Controls.Add(this.pnlSetMain);
			this.Controls.Add(this.pnlMenuBar);
			this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			this.Name = "PreferencesForm";
			this.Text = "PreferencesForm";
			this.pnlMenuBar.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		#endregion

		private Panel pnlMenuBar;
		private Button btnSensorSetting;
		private Button btnDriverSetting;
		private Button btnOutputsSetting;
		private Panel pnlSetMain;
		private Button btnSaveData;
		private Button btnMeasSetting;
	}
}
