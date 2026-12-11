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
            SuspendLayout();
            // 
            // speakerName
            // 
            speakerName.AutoSize = true;
            speakerName.Location = new Point(6, 0);
            speakerName.Name = "speakerName";
            speakerName.Size = new Size(38, 15);
            speakerName.TabIndex = 2;
            speakerName.Text = "label1";
            // 
            // DialogueFrameControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(speakerName);
            Name = "DialogueFrameControl";
            Size = new Size(218, 50);
            Resize += DialogueFrameControl_Resize;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label speakerName;
    }
}
