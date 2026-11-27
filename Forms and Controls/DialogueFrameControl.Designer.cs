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
            groupBox = new GroupBox();
            speakerName = new Label();
            SuspendLayout();
            // 
            // groupBox
            // 
            groupBox.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox.AutoSize = true;
            groupBox.Location = new Point(0, 17);
            groupBox.Name = "groupBox";
            groupBox.Size = new Size(218, 123);
            groupBox.TabIndex = 1;
            groupBox.TabStop = false;
            groupBox.Text = "groupBox1";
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
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Controls.Add(speakerName);
            Controls.Add(groupBox);
            Name = "DialogueFrameControl";
            Size = new Size(218, 140);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox;
        private Label speakerName;
    }
}
