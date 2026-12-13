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
            btnAdd = new Button();
            btnRemove = new Button();
            btnSeeDeleted = new Button();
            SuspendLayout();
            // 
            // speakerName
            // 
            speakerName.Location = new Point(3, 7);
            speakerName.Name = "speakerName";
            speakerName.Size = new Size(159, 15);
            speakerName.TabIndex = 2;
            speakerName.Text = "label1";
            speakerName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnCopy
            // 
            btnCopy.Location = new Point(168, 3);
            btnCopy.Name = "btnCopy";
            btnCopy.Size = new Size(47, 23);
            btnCopy.TabIndex = 3;
            btnCopy.Text = "Copy";
            btnCopy.UseVisualStyleBackColor = true;
            btnCopy.Click += btnCopy_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(221, 3);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(32, 23);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "+";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(259, 3);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(32, 23);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "-";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnSeeDeleted
            // 
            btnSeeDeleted.Location = new Point(297, 3);
            btnSeeDeleted.Name = "btnSeeDeleted";
            btnSeeDeleted.Size = new Size(32, 23);
            btnSeeDeleted.TabIndex = 6;
            btnSeeDeleted.Text = "<-";
            btnSeeDeleted.UseVisualStyleBackColor = true;
            btnSeeDeleted.Visible = false;
            btnSeeDeleted.Click += btnSeeDeleted_Click;
            // 
            // DialogueFrameControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(btnSeeDeleted);
            Controls.Add(btnRemove);
            Controls.Add(btnAdd);
            Controls.Add(btnCopy);
            Controls.Add(speakerName);
            Name = "DialogueFrameControl";
            Size = new Size(360, 55);
            Resize += DialogueFrameControl_Resize;
            ResumeLayout(false);
        }

        #endregion
        private Label speakerName;
        private Button btnCopy;
        private Button btnAdd;
        private Button btnRemove;
        private Button btnSeeDeleted;
    }
}
