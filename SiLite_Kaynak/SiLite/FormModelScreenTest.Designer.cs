using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace SiLite
{
	partial class FormModelScreenTest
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
			this.tbStartX = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.label2 = new System.Windows.Forms.Label();
			this.tbStartY = new System.Windows.Forms.TextBox();
			this.gbAddLine = new System.Windows.Forms.GroupBox();
			this.btnAddLine = new System.Windows.Forms.Button();
			this.label3 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.tbEndX = new System.Windows.Forms.TextBox();
			this.tbEndY = new System.Windows.Forms.TextBox();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.btnAddCircle = new System.Windows.Forms.Button();
			this.label6 = new System.Windows.Forms.Label();
			this.tbCircleR = new System.Windows.Forms.TextBox();
			this.label7 = new System.Windows.Forms.Label();
			this.label8 = new System.Windows.Forms.Label();
			this.tbCircleX = new System.Windows.Forms.TextBox();
			this.tbCircleY = new System.Windows.Forms.TextBox();
			this.groupBox2 = new System.Windows.Forms.GroupBox();
			this.btnAddArc = new System.Windows.Forms.Button();
			this.label5 = new System.Windows.Forms.Label();
			this.tbArcRadius = new System.Windows.Forms.TextBox();
			this.label9 = new System.Windows.Forms.Label();
			this.label10 = new System.Windows.Forms.Label();
			this.tbArcX = new System.Windows.Forms.TextBox();
			this.tbArcY = new System.Windows.Forms.TextBox();
			this.label11 = new System.Windows.Forms.Label();
			this.tbArcStartAngle = new System.Windows.Forms.TextBox();
			this.label12 = new System.Windows.Forms.Label();
			this.tbArcEndAngle = new System.Windows.Forms.TextBox();
			this.gbAddLine.SuspendLayout();
			this.groupBox1.SuspendLayout();
			this.groupBox2.SuspendLayout();
			this.SuspendLayout();
			this.tbStartX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbStartX.Location = new System.Drawing.Point(88, 27);
			this.tbStartX.Name = "tbStartX";
			this.tbStartX.Size = new System.Drawing.Size(113, 26);
			this.tbStartX.TabIndex = 0;
			this.tbStartX.Text = "250";
			this.label1.AutoSize = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(20, 30);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(67, 20);
			this.label1.TabIndex = 1;
			this.label1.Text = "Start X :";
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(217, 30);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(67, 20);
			this.label2.TabIndex = 3;
			this.label2.Text = "Start Y :";
			this.tbStartY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbStartY.Location = new System.Drawing.Point(290, 27);
			this.tbStartY.Name = "tbStartY";
			this.tbStartY.Size = new System.Drawing.Size(113, 26);
			this.tbStartY.TabIndex = 2;
			this.tbStartY.Text = "1024";
			this.gbAddLine.Controls.Add(this.btnAddLine);
			this.gbAddLine.Controls.Add(this.label3);
			this.gbAddLine.Controls.Add(this.label4);
			this.gbAddLine.Controls.Add(this.tbEndX);
			this.gbAddLine.Controls.Add(this.tbEndY);
			this.gbAddLine.Controls.Add(this.label1);
			this.gbAddLine.Controls.Add(this.label2);
			this.gbAddLine.Controls.Add(this.tbStartX);
			this.gbAddLine.Controls.Add(this.tbStartY);
			this.gbAddLine.Location = new System.Drawing.Point(12, 12);
			this.gbAddLine.Name = "gbAddLine";
			this.gbAddLine.Size = new System.Drawing.Size(539, 119);
			this.gbAddLine.TabIndex = 4;
			this.gbAddLine.TabStop = false;
			this.gbAddLine.Text = "Add Line";
			this.btnAddLine.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAddLine.Location = new System.Drawing.Point(415, 27);
			this.btnAddLine.Name = "btnAddLine";
			this.btnAddLine.Size = new System.Drawing.Size(109, 67);
			this.btnAddLine.TabIndex = 8;
			this.btnAddLine.Text = "Add Line";
			this.btnAddLine.UseVisualStyleBackColor = true;
			this.btnAddLine.Click += new System.EventHandler(this.btnAddLine_Click);
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(26, 71);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(61, 20);
			this.label3.TabIndex = 5;
			this.label3.Text = "End X :";
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.Location = new System.Drawing.Point(223, 71);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(61, 20);
			this.label4.TabIndex = 7;
			this.label4.Text = "End Y :";
			this.tbEndX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbEndX.Location = new System.Drawing.Point(88, 68);
			this.tbEndX.Name = "tbEndX";
			this.tbEndX.Size = new System.Drawing.Size(113, 26);
			this.tbEndX.TabIndex = 4;
			this.tbEndX.Text = "2900";
			this.tbEndY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbEndY.Location = new System.Drawing.Point(290, 68);
			this.tbEndY.Name = "tbEndY";
			this.tbEndY.Size = new System.Drawing.Size(113, 26);
			this.tbEndY.TabIndex = 6;
			this.tbEndY.Text = "1024";
			this.groupBox1.Controls.Add(this.btnAddCircle);
			this.groupBox1.Controls.Add(this.label6);
			this.groupBox1.Controls.Add(this.tbCircleR);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.label8);
			this.groupBox1.Controls.Add(this.tbCircleX);
			this.groupBox1.Controls.Add(this.tbCircleY);
			this.groupBox1.Location = new System.Drawing.Point(12, 137);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(539, 119);
			this.groupBox1.TabIndex = 9;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Add Circle";
			this.btnAddCircle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAddCircle.Location = new System.Drawing.Point(415, 27);
			this.btnAddCircle.Name = "btnAddCircle";
			this.btnAddCircle.Size = new System.Drawing.Size(109, 67);
			this.btnAddCircle.TabIndex = 8;
			this.btnAddCircle.Text = "Add Circle";
			this.btnAddCircle.UseVisualStyleBackColor = true;
			this.btnAddCircle.Click += new System.EventHandler(this.btnAddCircle_Click);
			this.label6.AutoSize = true;
			this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label6.Location = new System.Drawing.Point(217, 30);
			this.label6.Name = "label6";
			this.label6.Size = new System.Drawing.Size(67, 20);
			this.label6.TabIndex = 7;
			this.label6.Text = "Radius :";
			this.tbCircleR.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbCircleR.Location = new System.Drawing.Point(290, 27);
			this.tbCircleR.Name = "tbCircleR";
			this.tbCircleR.Size = new System.Drawing.Size(94, 26);
			this.tbCircleR.TabIndex = 6;
			this.tbCircleR.Text = "350";
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.Location = new System.Drawing.Point(7, 30);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(80, 20);
			this.label7.TabIndex = 1;
			this.label7.Text = "Center X :";
			this.label8.AutoSize = true;
			this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label8.Location = new System.Drawing.Point(7, 71);
			this.label8.Name = "label8";
			this.label8.Size = new System.Drawing.Size(80, 20);
			this.label8.TabIndex = 3;
			this.label8.Text = "Center Y :";
			this.tbCircleX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbCircleX.Location = new System.Drawing.Point(88, 27);
			this.tbCircleX.Name = "tbCircleX";
			this.tbCircleX.Size = new System.Drawing.Size(105, 26);
			this.tbCircleX.TabIndex = 0;
			this.tbCircleX.Text = "1500";
			this.tbCircleY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbCircleY.Location = new System.Drawing.Point(88, 68);
			this.tbCircleY.Name = "tbCircleY";
			this.tbCircleY.Size = new System.Drawing.Size(105, 26);
			this.tbCircleY.TabIndex = 2;
			this.tbCircleY.Text = "1000";
			this.groupBox2.Controls.Add(this.label12);
			this.groupBox2.Controls.Add(this.tbArcEndAngle);
			this.groupBox2.Controls.Add(this.label11);
			this.groupBox2.Controls.Add(this.tbArcStartAngle);
			this.groupBox2.Controls.Add(this.btnAddArc);
			this.groupBox2.Controls.Add(this.label5);
			this.groupBox2.Controls.Add(this.tbArcRadius);
			this.groupBox2.Controls.Add(this.label9);
			this.groupBox2.Controls.Add(this.label10);
			this.groupBox2.Controls.Add(this.tbArcX);
			this.groupBox2.Controls.Add(this.tbArcY);
			this.groupBox2.Location = new System.Drawing.Point(12, 262);
			this.groupBox2.Name = "groupBox2";
			this.groupBox2.Size = new System.Drawing.Size(539, 140);
			this.groupBox2.TabIndex = 10;
			this.groupBox2.TabStop = false;
			this.groupBox2.Text = "Add Arc";
			this.btnAddArc.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnAddArc.Location = new System.Drawing.Point(415, 27);
			this.btnAddArc.Name = "btnAddArc";
			this.btnAddArc.Size = new System.Drawing.Size(109, 67);
			this.btnAddArc.TabIndex = 8;
			this.btnAddArc.Text = "Add Arc";
			this.btnAddArc.UseVisualStyleBackColor = true;
			this.btnAddArc.Click += new System.EventHandler(this.btnAddArc_Click);
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.Location = new System.Drawing.Point(217, 30);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(67, 20);
			this.label5.TabIndex = 7;
			this.label5.Text = "Radius :";
			this.tbArcRadius.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbArcRadius.Location = new System.Drawing.Point(290, 27);
			this.tbArcRadius.Name = "tbArcRadius";
			this.tbArcRadius.Size = new System.Drawing.Size(94, 26);
			this.tbArcRadius.TabIndex = 6;
			this.tbArcRadius.Text = "350";
			this.label9.AutoSize = true;
			this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label9.Location = new System.Drawing.Point(7, 30);
			this.label9.Name = "label9";
			this.label9.Size = new System.Drawing.Size(80, 20);
			this.label9.TabIndex = 1;
			this.label9.Text = "Center X :";
			this.label10.AutoSize = true;
			this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label10.Location = new System.Drawing.Point(7, 71);
			this.label10.Name = "label10";
			this.label10.Size = new System.Drawing.Size(80, 20);
			this.label10.TabIndex = 3;
			this.label10.Text = "Center Y :";
			this.tbArcX.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbArcX.Location = new System.Drawing.Point(88, 27);
			this.tbArcX.Name = "tbArcX";
			this.tbArcX.Size = new System.Drawing.Size(105, 26);
			this.tbArcX.TabIndex = 0;
			this.tbArcX.Text = "1500";
			this.tbArcY.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbArcY.Location = new System.Drawing.Point(88, 68);
			this.tbArcY.Name = "tbArcY";
			this.tbArcY.Size = new System.Drawing.Size(105, 26);
			this.tbArcY.TabIndex = 2;
			this.tbArcY.Text = "1000";
			this.label11.AutoSize = true;
			this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label11.Location = new System.Drawing.Point(202, 71);
			this.label11.Name = "label11";
			this.label11.Size = new System.Drawing.Size(82, 20);
			this.label11.TabIndex = 10;
			this.label11.Text = "St. Angle :";
			this.tbArcStartAngle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbArcStartAngle.Location = new System.Drawing.Point(290, 68);
			this.tbArcStartAngle.Name = "tbArcStartAngle";
			this.tbArcStartAngle.Size = new System.Drawing.Size(94, 26);
			this.tbArcStartAngle.TabIndex = 9;
			this.tbArcStartAngle.Text = "15";
			this.label12.AutoSize = true;
			this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label12.Location = new System.Drawing.Point(193, 111);
			this.label12.Name = "label12";
			this.label12.Size = new System.Drawing.Size(91, 20);
			this.label12.TabIndex = 12;
			this.label12.Text = "End Angle :";
			this.tbArcEndAngle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12f, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.tbArcEndAngle.Location = new System.Drawing.Point(290, 108);
			this.tbArcEndAngle.Name = "tbArcEndAngle";
			this.tbArcEndAngle.Size = new System.Drawing.Size(94, 26);
			this.tbArcEndAngle.TabIndex = 11;
			this.tbArcEndAngle.Text = "95";
			this.AutoScaleDimensions = new System.Drawing.SizeF(6f, 13f);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(562, 478);
			this.Controls.Add(this.groupBox2);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.gbAddLine);
			this.Name = "FormModelScreenTest";
			this.Text = "Model Ekran Test";
			this.gbAddLine.ResumeLayout(false);
			this.gbAddLine.PerformLayout();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.groupBox2.ResumeLayout(false);
			this.groupBox2.PerformLayout();
			this.ResumeLayout(false);
		}

		#endregion

		private TextBox tbStartX;
		private Label label1;
		private Label label2;
		private TextBox tbStartY;
		private GroupBox gbAddLine;
		private Label label3;
		private Label label4;
		private TextBox tbEndX;
		private TextBox tbEndY;
		private Button btnAddLine;
		private GroupBox groupBox1;
		private Button btnAddCircle;
		private Label label6;
		private TextBox tbCircleR;
		private Label label7;
		private Label label8;
		private TextBox tbCircleX;
		private TextBox tbCircleY;
		private GroupBox groupBox2;
		private Label label12;
		private TextBox tbArcEndAngle;
		private Label label11;
		private TextBox tbArcStartAngle;
		private Button btnAddArc;
		private Label label5;
		private TextBox tbArcRadius;
		private Label label9;
		private Label label10;
		private TextBox tbArcX;
		private TextBox tbArcY;
	}
}
