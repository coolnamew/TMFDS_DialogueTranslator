using TMFDS_DialogueTranslator.View;

namespace TMFDS_DialogueTranslator
{
    partial class DialogueFrameControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            speakerName = new Label();
            btnCopy = new Button();
            tbOriginal = new CustomTextBox();
            tbTranslation = new CustomTextBox();
            btnCopyTranslated = new Button();
            SuspendLayout();
            // 
            // speakerName
            // 
            speakerName.Location = new Point(3, 7);
            speakerName.Name = "speakerName";
            speakerName.Size = new Size(159, 15);
            speakerName.TabIndex = 2;
            speakerName.Text = "label1";
            speakerName.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnCopy
            // 
            btnCopy.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopy.Location = new Point(265, 24);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(47, 23);
            btnCopy.TabIndex = 3;
            btnCopy.Text = "Copy";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // tbOriginal
            // 
            tbOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbOriginal.Location = new Point(3, 25);
            tbOriginal.Multiline = true;
            tbOriginal.Name = "tbOriginal";
            tbOriginal.ReadOnly = true;
            tbOriginal.Size = new Size(256, 23);
            tbOriginal.TabIndex = 7;
            // 
            // tbTranslation
            // 
            tbTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            tbTranslation.Location = new Point(3, 54);
            tbTranslation.Multiline = true;
            tbTranslation.Name = "tbTranslation";
            tbTranslation.PlaceholderText = "Your text here...";
            tbTranslation.Size = new Size(256, 23);
            tbTranslation.TabIndex = 8;
            tbTranslation.TextChanged += tbTranslation_TextChanged;
            // 
            // btnCopyTranslated
            // 
            btnCopyTranslated.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCopyTranslated.Location = new Point(265, 53);
            btnCopyTranslated.Name = "btnCopyTranslated";
            btnCopyTranslated.Size = new Size(47, 23);
            btnCopyTranslated.TabIndex = 9;
            btnCopyTranslated.Text = "Copy";
            btnCopyTranslated.UseVisualStyleBackColor = true;
            btnCopyTranslated.Click += btnCopyTranslated_Click;
            // 
            // DialogueFrameControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnCopyTranslated);
            Controls.Add(tbTranslation);
            Controls.Add(tbOriginal);
            Controls.Add(btnCopy);
            Controls.Add(speakerName);
            Name = "DialogueFrameControl";
            Size = new Size(379, 96);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label speakerName;
        private Button btnCopy;
        private CustomTextBox tbOriginal;
        private CustomTextBox tbTranslation;
        private Button btnCopyTranslated;
    }
}
