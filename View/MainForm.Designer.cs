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
            lbFiles = new ListBox();
            gbDialogues = new GroupBox();
            btnSave = new Button();
            logNameTranslation = new TextBox();
            logNameOriginal = new TextBox();
            openFileDialog = new OpenFileDialog();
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
            splitContainer.Panel1.Controls.Add(lbFiles);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(gbDialogues);
            splitContainer.Panel2.Controls.Add(btnSave);
            splitContainer.Panel2.Controls.Add(logNameTranslation);
            splitContainer.Panel2.Controls.Add(logNameOriginal);
            splitContainer.Size = new Size(800, 450);
            splitContainer.SplitterDistance = 266;
            splitContainer.TabIndex = 0;
            // 
            // lbFiles
            // 
            lbFiles.Dock = DockStyle.Fill;
            lbFiles.FormattingEnabled = true;
            lbFiles.Location = new Point(0, 0);
            lbFiles.Name = "lbFiles";
            lbFiles.Size = new Size(266, 450);
            lbFiles.TabIndex = 0;
            // 
            // gbDialogues
            // 
            gbDialogues.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gbDialogues.Location = new Point(15, 83);
            gbDialogues.Name = "gbDialogues";
            gbDialogues.Size = new Size(503, 326);
            gbDialogues.TabIndex = 3;
            gbDialogues.TabStop = false;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(443, 415);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(75, 23);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // logNameTranslation
            // 
            logNameTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            logNameTranslation.Location = new Point(15, 54);
            logNameTranslation.Name = "logNameTranslation";
            logNameTranslation.PlaceholderText = "Translated log entry name....";
            logNameTranslation.Size = new Size(503, 23);
            logNameTranslation.TabIndex = 1;
            // 
            // logNameOriginal
            // 
            logNameOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            logNameOriginal.Location = new Point(15, 25);
            logNameOriginal.Name = "logNameOriginal";
            logNameOriginal.ReadOnly = true;
            logNameOriginal.Size = new Size(504, 23);
            logNameOriginal.TabIndex = 0;
            // 
            // openFileDialog
            // 
            openFileDialog.FileName = "openFileDialog";
            openFileDialog.FileOk += openFileDialog_FileOk;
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
        private OpenFileDialog openFileDialog;
        private TextBox logNameTranslation;
        private TextBox logNameOriginal;
        private Button btnSave;
        private GroupBox gbDialogues;
    }
}
