namespace DebugToVS
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            panelDrop = new Panel();
            flowDropButtons = new FlowLayoutPanel();
            btnBrowseFolder = new Button();
            btnBrowseFiles = new Button();
            btnSamples = new Button();
            lblDropHint = new Label();
            lblDropTitle = new Label();
            samplesMenu = new ContextMenuStrip(components);
            splitMain = new SplitContainer();
            lvAssemblies = new ListView();
            colFile = new ColumnHeader();
            colKind = new ColumnHeader();
            colFramework = new ColumnHeader();
            colPlatform = new ColumnHeader();
            colVersion = new ColumnHeader();
            colPdb = new ColumnHeader();
            colNotes = new ColumnHeader();
            panelListBar = new Panel();
            btnSelectNone = new Button();
            btnSelectRecommended = new Button();
            lblSelection = new Label();
            txtLog = new TextBox();
            grpOptions = new GroupBox();
            tblOptions = new TableLayoutPanel();
            lblOutput = new Label();
            txtOutput = new TextBox();
            btnBrowseOutput = new Button();
            chkCopyDeps = new CheckBox();
            lblSolution = new Label();
            txtSolutionName = new TextBox();
            chkCopyData = new CheckBox();
            chkUsePdb = new CheckBox();
            chkSdkStyle = new CheckBox();
            chkBuildAfter = new CheckBox();
            panelBottom = new Panel();
            panelProgress = new Panel();
            progressBar = new ProgressBar();
            lblStatus = new Label();
            flowActions = new FlowLayoutPanel();
            btnConvert = new Button();
            btnCancel = new Button();
            btnOpenVS = new Button();
            btnOpenFolder = new Button();
            toolTip = new ToolTip(components);
            panelDrop.SuspendLayout();
            flowDropButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
            splitMain.Panel1.SuspendLayout();
            splitMain.Panel2.SuspendLayout();
            splitMain.SuspendLayout();
            panelListBar.SuspendLayout();
            grpOptions.SuspendLayout();
            tblOptions.SuspendLayout();
            panelBottom.SuspendLayout();
            panelProgress.SuspendLayout();
            flowActions.SuspendLayout();
            SuspendLayout();
            //
            // panelDrop
            //
            panelDrop.AllowDrop = true;
            panelDrop.BackColor = Color.FromArgb(240, 245, 252);
            panelDrop.BorderStyle = BorderStyle.FixedSingle;
            panelDrop.Controls.Add(flowDropButtons);
            panelDrop.Controls.Add(lblDropHint);
            panelDrop.Controls.Add(lblDropTitle);
            panelDrop.Dock = DockStyle.Top;
            panelDrop.Location = new Point(10, 10);
            panelDrop.Name = "panelDrop";
            panelDrop.Padding = new Padding(12, 10, 12, 8);
            panelDrop.Size = new Size(1044, 118);
            panelDrop.TabIndex = 0;
            panelDrop.DragDrop += OnDragDrop;
            panelDrop.DragEnter += OnDragEnter;
            panelDrop.DragLeave += OnDragLeave;
            //
            // flowDropButtons
            //
            flowDropButtons.AutoSize = true;
            flowDropButtons.Controls.Add(btnBrowseFolder);
            flowDropButtons.Controls.Add(btnBrowseFiles);
            flowDropButtons.Controls.Add(btnSamples);
            flowDropButtons.Dock = DockStyle.Top;
            flowDropButtons.Location = new Point(12, 64);
            flowDropButtons.Name = "flowDropButtons";
            flowDropButtons.Padding = new Padding(0, 6, 0, 0);
            flowDropButtons.Size = new Size(1018, 41);
            flowDropButtons.TabIndex = 2;
            flowDropButtons.WrapContents = false;
            //
            // btnBrowseFolder
            //
            btnBrowseFolder.AutoSize = true;
            btnBrowseFolder.Location = new Point(0, 6);
            btnBrowseFolder.Margin = new Padding(0, 0, 8, 0);
            btnBrowseFolder.Name = "btnBrowseFolder";
            btnBrowseFolder.Padding = new Padding(8, 2, 8, 2);
            btnBrowseFolder.Size = new Size(129, 35);
            btnBrowseFolder.TabIndex = 0;
            btnBrowseFolder.Text = "📁 Klasör seç…";
            btnBrowseFolder.UseVisualStyleBackColor = true;
            btnBrowseFolder.Click += btnBrowseFolder_Click;
            //
            // btnBrowseFiles
            //
            btnBrowseFiles.AutoSize = true;
            btnBrowseFiles.Location = new Point(137, 6);
            btnBrowseFiles.Margin = new Padding(0, 0, 8, 0);
            btnBrowseFiles.Name = "btnBrowseFiles";
            btnBrowseFiles.Padding = new Padding(8, 2, 8, 2);
            btnBrowseFiles.Size = new Size(167, 35);
            btnBrowseFiles.TabIndex = 1;
            btnBrowseFiles.Text = "📄 .exe / .dll seç…";
            btnBrowseFiles.UseVisualStyleBackColor = true;
            btnBrowseFiles.Click += btnBrowseFiles_Click;
            //
            // btnSamples
            //
            btnSamples.AutoSize = true;
            btnSamples.Location = new Point(312, 6);
            btnSamples.Margin = new Padding(0, 0, 8, 0);
            btnSamples.Name = "btnSamples";
            btnSamples.Padding = new Padding(8, 2, 8, 2);
            btnSamples.Size = new Size(213, 35);
            btnSamples.TabIndex = 2;
            btnSamples.Text = "⭐ Örnek projeler (aranıyor…)";
            btnSamples.UseVisualStyleBackColor = true;
            btnSamples.Click += btnSamples_Click;
            //
            // lblDropHint
            //
            lblDropHint.AutoSize = true;
            lblDropHint.Dock = DockStyle.Top;
            lblDropHint.ForeColor = SystemColors.GrayText;
            lblDropHint.Location = new Point(12, 39);
            lblDropHint.Name = "lblDropHint";
            lblDropHint.Padding = new Padding(0, 4, 0, 0);
            lblDropHint.Size = new Size(626, 25);
            lblDropHint.TabIndex = 1;
            lblDropHint.Text = "Örn. ...\\SiLite\\bin\\x64\\Debug — yanında .pdb varsa değişken adları da geri gelir. Yalnızca .NET (C#/VB) dosyaları dönüştürülebilir.";
            //
            // lblDropTitle
            //
            lblDropTitle.AutoSize = true;
            lblDropTitle.Dock = DockStyle.Top;
            lblDropTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblDropTitle.ForeColor = Color.FromArgb(31, 78, 140);
            lblDropTitle.Location = new Point(12, 10);
            lblDropTitle.Name = "lblDropTitle";
            lblDropTitle.Size = new Size(624, 29);
            lblDropTitle.TabIndex = 0;
            lblDropTitle.Text = "Debug klasörünü veya .exe / .dll dosyalarını buraya bırakın";
            //
            // samplesMenu
            //
            samplesMenu.ImageScalingSize = new Size(20, 20);
            samplesMenu.Name = "samplesMenu";
            samplesMenu.Size = new Size(61, 4);
            //
            // splitMain
            //
            splitMain.Dock = DockStyle.Fill;
            splitMain.Location = new Point(10, 128);
            splitMain.Name = "splitMain";
            splitMain.Orientation = Orientation.Horizontal;
            //
            // splitMain.Panel1
            //
            splitMain.Panel1.Controls.Add(lvAssemblies);
            splitMain.Panel1.Controls.Add(panelListBar);
            splitMain.Panel1.Padding = new Padding(0, 8, 0, 0);
            //
            // splitMain.Panel2
            //
            splitMain.Panel2.Controls.Add(txtLog);
            splitMain.Size = new Size(1044, 371);
            splitMain.SplitterDistance = 220;
            splitMain.SplitterWidth = 6;
            splitMain.TabIndex = 1;
            //
            // lvAssemblies
            //
            lvAssemblies.AllowDrop = true;
            lvAssemblies.CheckBoxes = true;
            lvAssemblies.Columns.AddRange(new ColumnHeader[] { colFile, colKind, colFramework, colPlatform, colVersion, colPdb, colNotes });
            lvAssemblies.Dock = DockStyle.Fill;
            lvAssemblies.FullRowSelect = true;
            lvAssemblies.Location = new Point(0, 44);
            lvAssemblies.Name = "lvAssemblies";
            lvAssemblies.ShowItemToolTips = true;
            lvAssemblies.Size = new Size(1044, 176);
            lvAssemblies.TabIndex = 1;
            lvAssemblies.UseCompatibleStateImageBehavior = false;
            lvAssemblies.View = View.Details;
            lvAssemblies.ItemCheck += lvAssemblies_ItemCheck;
            lvAssemblies.ItemChecked += lvAssemblies_ItemChecked;
            lvAssemblies.DragDrop += OnDragDrop;
            lvAssemblies.DragEnter += OnDragEnter;
            //
            // colFile
            //
            colFile.Text = "Dosya";
            colFile.Width = 250;
            //
            // colKind
            //
            colKind.Text = "Tür";
            colKind.Width = 220;
            //
            // colFramework
            //
            colFramework.Text = "Hedef çatı";
            colFramework.Width = 130;
            //
            // colPlatform
            //
            colPlatform.Text = "Platform";
            colPlatform.Width = 70;
            //
            // colVersion
            //
            colVersion.Text = "Sürüm";
            colVersion.Width = 80;
            //
            // colPdb
            //
            colPdb.Text = "PDB";
            colPdb.Width = 95;
            //
            // colNotes
            //
            colNotes.Text = "Notlar / neden";
            colNotes.Width = 420;
            //
            // panelListBar
            //
            panelListBar.Controls.Add(btnSelectNone);
            panelListBar.Controls.Add(btnSelectRecommended);
            panelListBar.Controls.Add(lblSelection);
            panelListBar.Dock = DockStyle.Top;
            panelListBar.Location = new Point(0, 8);
            panelListBar.Name = "panelListBar";
            panelListBar.Size = new Size(1044, 36);
            panelListBar.TabIndex = 0;
            //
            // btnSelectNone
            //
            btnSelectNone.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSelectNone.AutoSize = true;
            btnSelectNone.Location = new Point(942, 0);
            btnSelectNone.Name = "btnSelectNone";
            btnSelectNone.Size = new Size(102, 30);
            btnSelectNone.TabIndex = 2;
            btnSelectNone.Text = "Hiçbiri";
            btnSelectNone.UseVisualStyleBackColor = true;
            btnSelectNone.Click += btnSelectNone_Click;
            //
            // btnSelectRecommended
            //
            btnSelectRecommended.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnSelectRecommended.AutoSize = true;
            btnSelectRecommended.Location = new Point(792, 0);
            btnSelectRecommended.Name = "btnSelectRecommended";
            btnSelectRecommended.Size = new Size(144, 30);
            btnSelectRecommended.TabIndex = 1;
            btnSelectRecommended.Text = "Önerilenleri seç";
            btnSelectRecommended.UseVisualStyleBackColor = true;
            btnSelectRecommended.Click += btnSelectRecommended_Click;
            //
            // lblSelection
            //
            lblSelection.AutoSize = true;
            lblSelection.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblSelection.Location = new Point(0, 5);
            lblSelection.Name = "lblSelection";
            lblSelection.Size = new Size(254, 20);
            lblSelection.TabIndex = 0;
            lblSelection.Text = "Dönüştürülecek dosyaları işaretleyin";
            //
            // txtLog
            //
            txtLog.BackColor = Color.FromArgb(30, 30, 30);
            txtLog.Dock = DockStyle.Fill;
            txtLog.Font = new Font("Consolas", 9.5F);
            txtLog.ForeColor = Color.Gainsboro;
            txtLog.Location = new Point(0, 0);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(1044, 145);
            txtLog.TabIndex = 0;
            txtLog.WordWrap = false;
            //
            // grpOptions
            //
            grpOptions.Controls.Add(tblOptions);
            grpOptions.Dock = DockStyle.Bottom;
            grpOptions.Location = new Point(10, 499);
            grpOptions.Name = "grpOptions";
            grpOptions.Padding = new Padding(10, 6, 10, 6);
            grpOptions.Size = new Size(1044, 160);
            grpOptions.TabIndex = 2;
            grpOptions.TabStop = false;
            grpOptions.Text = "Ayarlar";
            //
            // tblOptions
            //
            tblOptions.ColumnCount = 4;
            tblOptions.ColumnStyles.Add(new ColumnStyle());
            tblOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
            tblOptions.ColumnStyles.Add(new ColumnStyle());
            tblOptions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
            tblOptions.Controls.Add(lblOutput, 0, 0);
            tblOptions.Controls.Add(txtOutput, 1, 0);
            tblOptions.Controls.Add(btnBrowseOutput, 2, 0);
            tblOptions.Controls.Add(chkCopyDeps, 3, 0);
            tblOptions.Controls.Add(lblSolution, 0, 1);
            tblOptions.Controls.Add(txtSolutionName, 1, 1);
            tblOptions.Controls.Add(chkCopyData, 3, 1);
            tblOptions.Controls.Add(chkUsePdb, 1, 2);
            tblOptions.Controls.Add(chkSdkStyle, 3, 2);
            tblOptions.Controls.Add(chkBuildAfter, 1, 3);
            tblOptions.Dock = DockStyle.Fill;
            tblOptions.Location = new Point(10, 26);
            tblOptions.Name = "tblOptions";
            tblOptions.RowCount = 4;
            tblOptions.RowStyles.Add(new RowStyle());
            tblOptions.RowStyles.Add(new RowStyle());
            tblOptions.RowStyles.Add(new RowStyle());
            tblOptions.RowStyles.Add(new RowStyle());
            tblOptions.Size = new Size(1024, 128);
            tblOptions.TabIndex = 0;
            //
            // lblOutput
            //
            lblOutput.Anchor = AnchorStyles.Left;
            lblOutput.AutoSize = true;
            lblOutput.Location = new Point(3, 8);
            lblOutput.Name = "lblOutput";
            lblOutput.Size = new Size(100, 20);
            lblOutput.TabIndex = 0;
            lblOutput.Text = "Çıktı klasörü:";
            //
            // txtOutput
            //
            txtOutput.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtOutput.Location = new Point(109, 4);
            txtOutput.Name = "txtOutput";
            txtOutput.Size = new Size(431, 27);
            txtOutput.TabIndex = 1;
            //
            // btnBrowseOutput
            //
            btnBrowseOutput.AutoSize = true;
            btnBrowseOutput.Location = new Point(546, 3);
            btnBrowseOutput.Name = "btnBrowseOutput";
            btnBrowseOutput.Size = new Size(40, 30);
            btnBrowseOutput.TabIndex = 2;
            btnBrowseOutput.Text = "…";
            btnBrowseOutput.UseVisualStyleBackColor = true;
            btnBrowseOutput.Click += btnBrowseOutput_Click;
            //
            // chkCopyDeps
            //
            chkCopyDeps.Anchor = AnchorStyles.Left;
            chkCopyDeps.AutoSize = true;
            chkCopyDeps.Checked = true;
            chkCopyDeps.CheckState = CheckState.Checked;
            chkCopyDeps.Location = new Point(602, 6);
            chkCopyDeps.Margin = new Padding(13, 3, 3, 3);
            chkCopyDeps.Name = "chkCopyDeps";
            chkCopyDeps.Size = new Size(283, 24);
            chkCopyDeps.TabIndex = 6;
            chkCopyDeps.Text = "Referans DLL'lerini çözüme kopyala (lib\\)";
            chkCopyDeps.UseVisualStyleBackColor = true;
            //
            // lblSolution
            //
            lblSolution.Anchor = AnchorStyles.Left;
            lblSolution.AutoSize = true;
            lblSolution.Location = new Point(3, 43);
            lblSolution.Name = "lblSolution";
            lblSolution.Size = new Size(80, 20);
            lblSolution.TabIndex = 3;
            lblSolution.Text = "Çözüm adı:";
            //
            // txtSolutionName
            //
            txtSolutionName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSolutionName.Location = new Point(109, 39);
            txtSolutionName.Name = "txtSolutionName";
            txtSolutionName.Size = new Size(431, 27);
            txtSolutionName.TabIndex = 4;
            //
            // chkCopyData
            //
            chkCopyData.Anchor = AnchorStyles.Left;
            chkCopyData.AutoSize = true;
            chkCopyData.Location = new Point(602, 41);
            chkCopyData.Margin = new Padding(13, 3, 3, 3);
            chkCopyData.Name = "chkCopyData";
            chkCopyData.Size = new Size(330, 24);
            chkCopyData.TabIndex = 7;
            chkCopyData.Text = "Çalışma verilerini de kopyala (F5 ile çalıştırmak için)";
            chkCopyData.UseVisualStyleBackColor = true;
            //
            // chkUsePdb
            //
            chkUsePdb.AutoSize = true;
            chkUsePdb.Checked = true;
            chkUsePdb.CheckState = CheckState.Checked;
            chkUsePdb.Location = new Point(109, 73);
            chkUsePdb.Name = "chkUsePdb";
            chkUsePdb.Size = new Size(273, 24);
            chkUsePdb.TabIndex = 5;
            chkUsePdb.Text = "PDB'den değişken adlarını geri getir";
            chkUsePdb.UseVisualStyleBackColor = true;
            //
            // chkSdkStyle
            //
            chkSdkStyle.AutoSize = true;
            chkSdkStyle.Checked = true;
            chkSdkStyle.CheckState = CheckState.Checked;
            chkSdkStyle.Location = new Point(602, 73);
            chkSdkStyle.Margin = new Padding(13, 3, 3, 3);
            chkSdkStyle.Name = "chkSdkStyle";
            chkSdkStyle.Size = new Size(299, 24);
            chkSdkStyle.TabIndex = 8;
            chkSdkStyle.Text = "Yeni (SDK-style) .csproj biçimini kullan";
            chkSdkStyle.UseVisualStyleBackColor = true;
            //
            // chkBuildAfter
            //
            chkBuildAfter.AutoSize = true;
            chkBuildAfter.Checked = true;
            chkBuildAfter.CheckState = CheckState.Checked;
            chkBuildAfter.Location = new Point(109, 103);
            chkBuildAfter.Name = "chkBuildAfter";
            chkBuildAfter.Size = new Size(313, 24);
            chkBuildAfter.TabIndex = 9;
            chkBuildAfter.Text = "Dönüştürdükten sonra derlemeyi dene";
            chkBuildAfter.UseVisualStyleBackColor = true;
            //
            // panelBottom
            //
            panelBottom.Controls.Add(panelProgress);
            panelBottom.Controls.Add(flowActions);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(10, 659);
            panelBottom.Name = "panelBottom";
            panelBottom.Padding = new Padding(0, 8, 0, 0);
            panelBottom.Size = new Size(1044, 54);
            panelBottom.TabIndex = 3;
            //
            // panelProgress
            //
            panelProgress.Controls.Add(progressBar);
            panelProgress.Controls.Add(lblStatus);
            panelProgress.Dock = DockStyle.Fill;
            panelProgress.Location = new Point(0, 8);
            panelProgress.Name = "panelProgress";
            panelProgress.Padding = new Padding(0, 0, 12, 0);
            panelProgress.Size = new Size(460, 46);
            panelProgress.TabIndex = 0;
            //
            // progressBar
            //
            progressBar.Dock = DockStyle.Top;
            progressBar.Location = new Point(0, 22);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(448, 16);
            progressBar.TabIndex = 1;
            //
            // lblStatus
            //
            lblStatus.AutoEllipsis = true;
            lblStatus.Dock = DockStyle.Top;
            lblStatus.Location = new Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(448, 22);
            lblStatus.TabIndex = 0;
            lblStatus.Text = "Hazır";
            //
            // flowActions
            //
            flowActions.AutoSize = true;
            flowActions.Controls.Add(btnConvert);
            flowActions.Controls.Add(btnCancel);
            flowActions.Controls.Add(btnOpenVS);
            flowActions.Controls.Add(btnOpenFolder);
            flowActions.Dock = DockStyle.Right;
            flowActions.Location = new Point(460, 8);
            flowActions.Name = "flowActions";
            flowActions.Size = new Size(584, 46);
            flowActions.TabIndex = 1;
            flowActions.WrapContents = false;
            //
            // btnConvert
            //
            btnConvert.AutoSize = true;
            btnConvert.BackColor = Color.FromArgb(0, 120, 212);
            btnConvert.Enabled = false;
            btnConvert.FlatAppearance.BorderSize = 0;
            btnConvert.FlatStyle = FlatStyle.Flat;
            btnConvert.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnConvert.ForeColor = Color.White;
            btnConvert.Location = new Point(3, 3);
            btnConvert.Name = "btnConvert";
            btnConvert.Padding = new Padding(14, 2, 14, 2);
            btnConvert.Size = new Size(148, 38);
            btnConvert.TabIndex = 0;
            btnConvert.Text = "▶ Dönüştür";
            btnConvert.UseVisualStyleBackColor = false;
            btnConvert.Click += btnConvert_Click;
            //
            // btnCancel
            //
            btnCancel.AutoSize = true;
            btnCancel.Enabled = false;
            btnCancel.Location = new Point(157, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(6, 2, 6, 2);
            btnCancel.Size = new Size(86, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "İptal";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            //
            // btnOpenVS
            //
            btnOpenVS.AutoSize = true;
            btnOpenVS.Enabled = false;
            btnOpenVS.Location = new Point(249, 3);
            btnOpenVS.Name = "btnOpenVS";
            btnOpenVS.Padding = new Padding(6, 2, 6, 2);
            btnOpenVS.Size = new Size(184, 38);
            btnOpenVS.TabIndex = 2;
            btnOpenVS.Text = "Visual Studio'da aç";
            btnOpenVS.UseVisualStyleBackColor = true;
            btnOpenVS.Click += btnOpenVS_Click;
            //
            // btnOpenFolder
            //
            btnOpenFolder.AutoSize = true;
            btnOpenFolder.Enabled = false;
            btnOpenFolder.Location = new Point(439, 3);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Padding = new Padding(6, 2, 6, 2);
            btnOpenFolder.Size = new Size(142, 38);
            btnOpenFolder.TabIndex = 3;
            btnOpenFolder.Text = "Klasörü aç";
            btnOpenFolder.UseVisualStyleBackColor = true;
            btnOpenFolder.Click += btnOpenFolder_Click;
            //
            // MainForm
            //
            AllowDrop = true;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 740);
            Controls.Add(splitMain);
            Controls.Add(grpOptions);
            Controls.Add(panelBottom);
            Controls.Add(panelDrop);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(900, 640);
            Name = "MainForm";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Debug → Visual Studio Dönüştürücü";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            DragDrop += OnDragDrop;
            DragEnter += OnDragEnter;
            panelDrop.ResumeLayout(false);
            panelDrop.PerformLayout();
            flowDropButtons.ResumeLayout(false);
            flowDropButtons.PerformLayout();
            splitMain.Panel1.ResumeLayout(false);
            splitMain.Panel2.ResumeLayout(false);
            splitMain.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
            splitMain.ResumeLayout(false);
            panelListBar.ResumeLayout(false);
            panelListBar.PerformLayout();
            grpOptions.ResumeLayout(false);
            tblOptions.ResumeLayout(false);
            tblOptions.PerformLayout();
            panelBottom.ResumeLayout(false);
            panelBottom.PerformLayout();
            panelProgress.ResumeLayout(false);
            flowActions.ResumeLayout(false);
            flowActions.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelDrop;
        private FlowLayoutPanel flowDropButtons;
        private Button btnBrowseFolder;
        private Button btnBrowseFiles;
        private Button btnSamples;
        private Label lblDropHint;
        private Label lblDropTitle;
        private ContextMenuStrip samplesMenu;
        private SplitContainer splitMain;
        private ListView lvAssemblies;
        private ColumnHeader colFile;
        private ColumnHeader colKind;
        private ColumnHeader colFramework;
        private ColumnHeader colPlatform;
        private ColumnHeader colVersion;
        private ColumnHeader colPdb;
        private ColumnHeader colNotes;
        private Panel panelListBar;
        private Button btnSelectNone;
        private Button btnSelectRecommended;
        private Label lblSelection;
        private TextBox txtLog;
        private GroupBox grpOptions;
        private TableLayoutPanel tblOptions;
        private Label lblOutput;
        private TextBox txtOutput;
        private Button btnBrowseOutput;
        private CheckBox chkCopyDeps;
        private Label lblSolution;
        private TextBox txtSolutionName;
        private CheckBox chkCopyData;
        private CheckBox chkUsePdb;
        private CheckBox chkSdkStyle;
        private CheckBox chkBuildAfter;
        private Panel panelBottom;
        private Panel panelProgress;
        private ProgressBar progressBar;
        private Label lblStatus;
        private FlowLayoutPanel flowActions;
        private Button btnConvert;
        private Button btnCancel;
        private Button btnOpenVS;
        private Button btnOpenFolder;
        private ToolTip toolTip;
    }
}
