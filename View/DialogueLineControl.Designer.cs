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
            checkClearPrev = new CheckBox();
            upDownCharDelay = new DomainUpDown();
            upDownMsgDelay = new DomainUpDown();
            SuspendLayout();
            // 
            // lineOriginal
            // 
            lineOriginal.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lineOriginal.Location = new Point(3, 32);
            lineOriginal.Margin = new Padding(3, 3, 8, 3);
            lineOriginal.Multiline = true;
            lineOriginal.Name = "lineOriginal";
            lineOriginal.ReadOnly = true;
            lineOriginal.Size = new Size(428, 22);
            lineOriginal.TabIndex = 0;
            // 
            // lineTranslation
            // 
            lineTranslation.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lineTranslation.Location = new Point(3, 60);
            lineTranslation.Multiline = true;
            lineTranslation.Name = "lineTranslation";
            lineTranslation.PlaceholderText = "Translated line...";
            lineTranslation.Size = new Size(428, 29);
            lineTranslation.TabIndex = 1;
            lineTranslation.TextChanged += lineTranslation_TextChanged;
            // 
            // checkClearPrev
            // 
            checkClearPrev.AutoSize = true;
            checkClearPrev.Location = new Point(352, 4);
            checkClearPrev.Name = "checkClearPrev";
            checkClearPrev.Size = new Size(79, 19);
            checkClearPrev.TabIndex = 2;
            checkClearPrev.Text = "Clear prev";
            checkClearPrev.UseVisualStyleBackColor = true;
            checkClearPrev.CheckedChanged += checkClearPrev_CheckedChanged;
            // 
            // upDownCharDelay
            // 
            upDownCharDelay.Location = new Point(173, 3);
            upDownCharDelay.Name = "upDownCharDelay";
            upDownCharDelay.Size = new Size(173, 23);
            upDownCharDelay.TabIndex = 3;
            upDownCharDelay.SelectedItemChanged += upDownCharDelay_SelectedItemChanged;
            // 
            // upDownMsgDelay
            // 
            upDownMsgDelay.Location = new Point(3, 3);
            upDownMsgDelay.Name = "upDownMsgDelay";
            upDownMsgDelay.Size = new Size(164, 23);
            upDownMsgDelay.TabIndex = 4;
            upDownMsgDelay.SelectedItemChanged += upDownMsgDelay_SelectedItemChanged;
            // 
            // DialogueLineControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(upDownMsgDelay);
            Controls.Add(upDownCharDelay);
            Controls.Add(checkClearPrev);
            Controls.Add(lineTranslation);
            Controls.Add(lineOriginal);
            Name = "DialogueLineControl";
            Size = new Size(437, 107);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CustomTextBox lineOriginal;
        private CustomTextBox lineTranslation;
        private CheckBox checkClearPrev;
        private DomainUpDown upDownCharDelay;
        private DomainUpDown upDownMsgDelay;
    }
}
