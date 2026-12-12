using TMFDS_DialogueTranslator.View;

namespace TMFDS_DialogueTranslator
{
    partial class DialogueLineControl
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
            lineOriginal = new CustomTextBox();
            lineTranslation = new CustomTextBox();
            SuspendLayout();
            // 
            // lineOriginal
            // 
            lineOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lineOriginal.Location = new Point(3, 3);
            lineOriginal.Multiline = true;
            lineOriginal.Name = "lineOriginal";
            lineOriginal.ReadOnly = true;
            lineOriginal.Size = new Size(262, 22);
            lineOriginal.TabIndex = 0;
            // 
            // lineTranslation
            // 
            lineTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lineTranslation.Location = new Point(3, 31);
            lineTranslation.Multiline = true;
            lineTranslation.Name = "lineTranslation";
            lineTranslation.PlaceholderText = "Translated line...";
            lineTranslation.Size = new Size(262, 29);
            lineTranslation.TabIndex = 1;
            lineTranslation.TextChanged += lineTranslation_TextChanged;
            
            // 
            // DialogueLineControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(lineTranslation);
            Controls.Add(lineOriginal);
            Name = "DialogueLineControl";
            Size = new Size(268, 66);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomTextBox lineOriginal;
        private CustomTextBox lineTranslation;
    }
}
