namespace TMFDS_DialogueTranslator.View
{
    partial class AddDeleteForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbDialogueParts = new ListBox();
            labelIndex = new Label();
            labelAmount = new Label();
            upDownIndex = new NumericUpDown();
            upDownAmount = new NumericUpDown();
            btnOK = new Button();
            btnCancel = new Button();
            ((System.ComponentModel.ISupportInitialize)upDownIndex).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDownAmount).BeginInit();
            SuspendLayout();
            // 
            // lbDialogueParts
            // 
            lbDialogueParts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lbDialogueParts.FormattingEnabled = true;
            lbDialogueParts.Location = new Point(12, 12);
            lbDialogueParts.Name = "lbDialogueParts";
            lbDialogueParts.Size = new Size(260, 139);
            lbDialogueParts.TabIndex = 0;
            lbDialogueParts.SelectedIndexChanged += lbDialogueParts_SelectedIndexChanged;
            // 
            // labelIndex
            // 
            labelIndex.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelIndex.AutoSize = true;
            labelIndex.Location = new Point(12, 179);
            labelIndex.Name = "labelIndex";
            labelIndex.Size = new Size(97, 15);
            labelIndex.TabIndex = 1;
            labelIndex.Text = "Delete\\Add after:";
            // 
            // labelAmount
            // 
            labelAmount.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            labelAmount.AutoSize = true;
            labelAmount.Location = new Point(12, 208);
            labelAmount.Name = "labelAmount";
            labelAmount.Size = new Size(77, 15);
            labelAmount.TabIndex = 2;
            labelAmount.Text = "Add amount:";
            // 
            // upDownIndex
            // 
            upDownIndex.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            upDownIndex.Location = new Point(152, 177);
            upDownIndex.Name = "upDownIndex";
            upDownIndex.Size = new Size(120, 23);
            upDownIndex.TabIndex = 3;
            upDownIndex.ValueChanged += upDownIndex_ValueChanged;
            // 
            // upDownAmount
            // 
            upDownAmount.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            upDownAmount.Location = new Point(152, 206);
            upDownAmount.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            upDownAmount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            upDownAmount.Name = "upDownAmount";
            upDownAmount.Size = new Size(120, 23);
            upDownAmount.TabIndex = 4;
            upDownAmount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            upDownAmount.ValueChanged += upDownAmount_ValueChanged;
            // 
            // btnOK
            // 
            btnOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnOK.Location = new Point(33, 234);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(75, 23);
            btnOK.TabIndex = 5;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(171, 234);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // AddDeleteForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnCancel;
            ClientSize = new Size(282, 269);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(upDownAmount);
            Controls.Add(upDownIndex);
            Controls.Add(labelAmount);
            Controls.Add(labelIndex);
            Controls.Add(lbDialogueParts);
            MaximizeBox = false;
            MinimumSize = new Size(260, 251);
            Name = "AddDeleteForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "AddDeleteForm";
            ((System.ComponentModel.ISupportInitialize)upDownIndex).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDownAmount).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbDialogueParts;
        private Label labelIndex;
        private Label labelAmount;
        private NumericUpDown upDownIndex;
        private NumericUpDown upDownAmount;
        private Button btnOK;
        private Button btnCancel;
    }
}