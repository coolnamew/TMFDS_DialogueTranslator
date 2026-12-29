namespace TMFDS_DialogueTranslator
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
            splitContainer = new SplitContainer();
            btnOutputFolder = new Button();
            btnOpenFile = new Button();
            lbFiles = new ListBox();
            btnInputFolder = new Button();
            btnCopyOriginal = new Button();
            BtnCopyTranslated = new Button();
            labelDialogueType = new Label();
            btnSettings = new Button();
            gbDialogues = new FlowLayoutPanel();
            btnSave = new Button();
            logNameTranslation = new TextBox();
            logNameOriginal = new TextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer
            // 
            splitContainer.Dock = DockStyle.Fill;
            splitContainer.Location = new Point(0, 0);
            splitContainer.Margin = new Padding(3, 4, 3, 4);
            splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(btnOutputFolder);
            splitContainer.Panel1.Controls.Add(btnOpenFile);
            splitContainer.Panel1.Controls.Add(lbFiles);
            splitContainer.Panel1.Controls.Add(btnInputFolder);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(btnCopyOriginal);
            splitContainer.Panel2.Controls.Add(BtnCopyTranslated);
            splitContainer.Panel2.Controls.Add(labelDialogueType);
            splitContainer.Panel2.Controls.Add(btnSettings);
            splitContainer.Panel2.Controls.Add(gbDialogues);
            splitContainer.Panel2.Controls.Add(btnSave);
            splitContainer.Panel2.Controls.Add(logNameTranslation);
            splitContainer.Panel2.Controls.Add(logNameOriginal);
            splitContainer.Size = new Size(914, 600);
            splitContainer.SplitterDistance = 252;
            splitContainer.SplitterWidth = 5;
            splitContainer.TabIndex = 0;
            // 
            // btnOutputFolder
            // 
            btnOutputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOutputFolder.Location = new Point(184, 553);
            btnOutputFolder.Margin = new Padding(3, 4, 3, 4);
            btnOutputFolder.Name = "btnOutputFolder";
            btnOutputFolder.Size = new Size(64, 31);
            btnOutputFolder.TabIndex = 5;
            btnOutputFolder.Text = "Output";
            btnOutputFolder.UseVisualStyleBackColor = true;
            btnOutputFolder.Click += btnOutputFolder_Click;
            // 
            // btnOpenFile
            // 
            btnOpenFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOpenFile.Enabled = false;
            btnOpenFile.Location = new Point(14, 555);
            btnOpenFile.Margin = new Padding(3, 4, 3, 4);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(101, 31);
            btnOpenFile.TabIndex = 4;
            btnOpenFile.Text = "Open file";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // lbFiles
            // 
            lbFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lbFiles.FormattingEnabled = true;
            lbFiles.Location = new Point(14, 20);
            lbFiles.Margin = new Padding(3, 4, 3, 4);
            lbFiles.Name = "lbFiles";
            lbFiles.Size = new Size(234, 524);
            lbFiles.TabIndex = 0;
            lbFiles.SelectedIndexChanged += lbFiles_SelectedIndexChanged;
            // 
            // btnInputFolder
            // 
            btnInputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnInputFolder.Location = new Point(119, 553);
            btnInputFolder.Margin = new Padding(3, 4, 3, 4);
            btnInputFolder.Name = "btnInputFolder";
            btnInputFolder.Size = new Size(58, 31);
            btnInputFolder.TabIndex = 3;
            btnInputFolder.Text = "Input";
            btnInputFolder.UseVisualStyleBackColor = true;
            btnInputFolder.Click += btnInputFolder_Click;
            // 
            // btnCopyOriginal
            // 
            btnCopyOriginal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCopyOriginal.Enabled = false;
            btnCopyOriginal.Location = new Point(293, 553);
            btnCopyOriginal.Margin = new Padding(3, 4, 3, 4);
            btnCopyOriginal.Name = "btnCopyOriginal";
            btnCopyOriginal.Size = new Size(113, 31);
            btnCopyOriginal.TabIndex = 7;
            btnCopyOriginal.Text = "Copy original";
            btnCopyOriginal.UseVisualStyleBackColor = true;
            btnCopyOriginal.Click += btnCopyOriginal_Click;
            // 
            // BtnCopyTranslated
            // 
            BtnCopyTranslated.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCopyTranslated.Enabled = false;
            BtnCopyTranslated.Location = new Point(412, 553);
            BtnCopyTranslated.Margin = new Padding(3, 4, 3, 4);
            BtnCopyTranslated.Name = "BtnCopyTranslated";
            BtnCopyTranslated.Size = new Size(124, 31);
            BtnCopyTranslated.TabIndex = 6;
            BtnCopyTranslated.Text = "Copy translated";
            BtnCopyTranslated.UseVisualStyleBackColor = true;
            BtnCopyTranslated.Click += BtnCopyTranslated_Click;
            // 
            // labelDialogueType
            // 
            labelDialogueType.AutoSize = true;
            labelDialogueType.Location = new Point(16, 12);
            labelDialogueType.Name = "labelDialogueType";
            labelDialogueType.Size = new Size(155, 20);
            labelDialogueType.TabIndex = 5;
            labelDialogueType.Text = "No dialogue selected!";
            // 
            // btnSettings
            // 
            btnSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSettings.Location = new Point(17, 555);
            btnSettings.Margin = new Padding(3, 4, 3, 4);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(101, 31);
            btnSettings.TabIndex = 4;
            btnSettings.Text = "Settings";
            btnSettings.UseVisualStyleBackColor = true;
            btnSettings.Click += btnSettings_Click;
            // 
            // gbDialogues
            // 
            gbDialogues.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbDialogues.AutoScroll = true;
            gbDialogues.BorderStyle = BorderStyle.FixedSingle;
            gbDialogues.FlowDirection = FlowDirection.TopDown;
            gbDialogues.Location = new Point(17, 123);
            gbDialogues.Margin = new Padding(3, 4, 3, 4);
            gbDialogues.Name = "gbDialogues";
            gbDialogues.Size = new Size(623, 422);
            gbDialogues.TabIndex = 1;
            gbDialogues.WrapContents = false;
            gbDialogues.Resize += gbDialogues_Resize;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Enabled = false;
            btnSave.Location = new Point(555, 553);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(86, 31);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // logNameTranslation
            // 
            logNameTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            logNameTranslation.Location = new Point(17, 84);
            logNameTranslation.Margin = new Padding(3, 4, 3, 4);
            logNameTranslation.Name = "logNameTranslation";
            logNameTranslation.PlaceholderText = "Translated log entry name....";
            logNameTranslation.Size = new Size(623, 27);
            logNameTranslation.TabIndex = 1;
            logNameTranslation.TextChanged += logNameTranslation_TextChanged;
            // 
            // logNameOriginal
            // 
            logNameOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            logNameOriginal.Location = new Point(16, 45);
            logNameOriginal.Margin = new Padding(3, 4, 3, 4);
            logNameOriginal.Name = "logNameOriginal";
            logNameOriginal.ReadOnly = true;
            logNameOriginal.Size = new Size(624, 27);
            logNameOriginal.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(splitContainer);
            Margin = new Padding(3, 4, 3, 4);
            Name = "MainForm";
            Text = "The Message From Deep Space Dialogue Translator";
            WindowState = FormWindowState.Maximized;
            FormClosing += MainForm_FormClosing;
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            splitContainer.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer;
        private ListBox lbFiles;
        private TextBox logNameTranslation;
        private TextBox logNameOriginal;
        private Button btnSave;
        private FlowLayoutPanel gbDialogues;
        private Button btnInputFolder;
        private Button btnSettings;
        private Button btnOpenFile;
        private Button btnOutputFolder;
        private Label labelDialogueType;
        private Button BtnCopyTranslated;
        private Button btnCopyOriginal;
    }
}
