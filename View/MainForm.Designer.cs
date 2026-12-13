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
            splitContainer.Panel2.Controls.Add(labelDialogueType);
            splitContainer.Panel2.Controls.Add(btnSettings);
            splitContainer.Panel2.Controls.Add(gbDialogues);
            splitContainer.Panel2.Controls.Add(btnSave);
            splitContainer.Panel2.Controls.Add(logNameTranslation);
            splitContainer.Panel2.Controls.Add(logNameOriginal);
            splitContainer.Size = new Size(800, 450);
            splitContainer.SplitterDistance = 266;
            splitContainer.TabIndex = 0;
            // 
            // btnOutputFolder
            // 
            btnOutputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOutputFolder.Location = new Point(207, 415);
            btnOutputFolder.Name = "btnOutputFolder";
            btnOutputFolder.Size = new Size(56, 23);
            btnOutputFolder.TabIndex = 5;
            btnOutputFolder.Text = "Output";
            btnOutputFolder.UseVisualStyleBackColor = true;
            btnOutputFolder.Click += btnOutputFolder_Click;
            // 
            // btnOpenFile
            // 
            btnOpenFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOpenFile.Enabled = false;
            btnOpenFile.Location = new Point(12, 416);
            btnOpenFile.Name = "btnOpenFile";
            btnOpenFile.Size = new Size(88, 23);
            btnOpenFile.TabIndex = 4;
            btnOpenFile.Text = "Open file";
            btnOpenFile.UseVisualStyleBackColor = true;
            btnOpenFile.Click += btnOpenFile_Click;
            // 
            // lbFiles
            // 
            lbFiles.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lbFiles.FormattingEnabled = true;
            lbFiles.Location = new Point(12, 15);
            lbFiles.Name = "lbFiles";
            lbFiles.Size = new Size(254, 394);
            lbFiles.TabIndex = 0;
            lbFiles.SelectedIndexChanged += lbFiles_SelectedIndexChanged;
            // 
            // btnInputFolder
            // 
            btnInputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnInputFolder.Location = new Point(150, 415);
            btnInputFolder.Name = "btnInputFolder";
            btnInputFolder.Size = new Size(51, 23);
            btnInputFolder.TabIndex = 3;
            btnInputFolder.Text = "Input";
            btnInputFolder.UseVisualStyleBackColor = true;
            btnInputFolder.Click += btnInputFolder_Click;
            // 
            // labelDialogueType
            // 
            labelDialogueType.AutoSize = true;
            labelDialogueType.Location = new Point(14, 9);
            labelDialogueType.Name = "labelDialogueType";
            labelDialogueType.Size = new Size(121, 15);
            labelDialogueType.TabIndex = 5;
            labelDialogueType.Text = "No dialogue selected!";
            // 
            // btnSettings
            // 
            btnSettings.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnSettings.Location = new Point(15, 416);
            btnSettings.Name = "btnSettings";
            btnSettings.Size = new Size(88, 23);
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
            gbDialogues.Location = new Point(15, 92);
            gbDialogues.Name = "gbDialogues";
            gbDialogues.Size = new Size(503, 317);
            gbDialogues.TabIndex = 1;
            gbDialogues.WrapContents = false;
            gbDialogues.Resize += gbDialogues_Resize;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Enabled = false;
            btnSave.Location = new Point(443, 415);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // logNameTranslation
            // 
            logNameTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            logNameTranslation.Location = new Point(15, 63);
            logNameTranslation.Name = "logNameTranslation";
            logNameTranslation.PlaceholderText = "Translated log entry name....";
            logNameTranslation.Size = new Size(503, 23);
            logNameTranslation.TabIndex = 1;
            logNameTranslation.TextChanged += logNameTranslation_TextChanged;
            // 
            // logNameOriginal
            // 
            logNameOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            logNameOriginal.Location = new Point(14, 34);
            logNameOriginal.Name = "logNameOriginal";
            logNameOriginal.ReadOnly = true;
            logNameOriginal.Size = new Size(504, 23);
            logNameOriginal.TabIndex = 0;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(splitContainer);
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
    }
}
