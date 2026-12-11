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
            button2 = new Button();
            button1 = new Button();
            lbFiles = new ListBox();
            btnOpenFolder = new Button();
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
            splitContainer.Panel1.Controls.Add(button2);
            splitContainer.Panel1.Controls.Add(button1);
            splitContainer.Panel1.Controls.Add(lbFiles);
            splitContainer.Panel1.Controls.Add(btnOpenFolder);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(btnSettings);
            splitContainer.Panel2.Controls.Add(gbDialogues);
            splitContainer.Panel2.Controls.Add(btnSave);
            splitContainer.Panel2.Controls.Add(logNameTranslation);
            splitContainer.Panel2.Controls.Add(logNameOriginal);
            splitContainer.Size = new Size(800, 450);
            splitContainer.SplitterDistance = 266;
            splitContainer.TabIndex = 0;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.Location = new Point(207, 415);
            button2.Name = "button2";
            button2.Size = new Size(56, 23);
            button2.TabIndex = 5;
            button2.Text = "Output";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            button1.Enabled = false;
            button1.Location = new Point(12, 416);
            button1.Name = "button1";
            button1.Size = new Size(88, 23);
            button1.TabIndex = 4;
            button1.Text = "Open file";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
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
            // btnOpenFolder
            // 
            btnOpenFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOpenFolder.Location = new Point(150, 415);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(51, 23);
            btnOpenFolder.TabIndex = 3;
            btnOpenFolder.Text = "Input";
            btnOpenFolder.UseVisualStyleBackColor = true;
            btnOpenFolder.Click += btnOpenFolder_Click;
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
            gbDialogues.Location = new Point(15, 73);
            gbDialogues.Name = "gbDialogues";
            gbDialogues.Size = new Size(503, 336);
            gbDialogues.TabIndex = 1;
            gbDialogues.WrapContents = false;
            gbDialogues.Resize += groupBox1_Resize;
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
            logNameTranslation.Location = new Point(16, 44);
            logNameTranslation.Name = "logNameTranslation";
            logNameTranslation.PlaceholderText = "Translated log entry name....";
            logNameTranslation.Size = new Size(503, 23);
            logNameTranslation.TabIndex = 1;
            logNameTranslation.TextChanged += logNameTranslation_TextChanged;
            // 
            // logNameOriginal
            // 
            logNameOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            logNameOriginal.Location = new Point(15, 15);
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
        private Button btnOpenFolder;
        private Button btnSettings;
        private Button button1;
        private Button button2;
    }
}
