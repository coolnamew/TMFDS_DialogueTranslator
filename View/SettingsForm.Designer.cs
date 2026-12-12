namespace TMFDS_DialogueTranslator.View
{
    partial class SettingsForm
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
            btnClose = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            groupBox1 = new GroupBox();
            textBox9 = new TextBox();
            label9 = new Label();
            textBox6 = new TextBox();
            label6 = new Label();
            textBox2 = new TextBox();
            textBox5 = new TextBox();
            label5 = new Label();
            label2 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label4 = new Label();
            label3 = new Label();
            textBox7 = new TextBox();
            label7 = new Label();
            textBox8 = new TextBox();
            label8 = new Label();
            groupBox2 = new GroupBox();
            btnOutputFolder = new Button();
            btnImputFolder = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            label10 = new Label();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(373, 271);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(75, 23);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 19);
            label1.Name = "label1";
            label1.Size = new Size(36, 15);
            label1.TabIndex = 1;
            label1.Text = "Akers";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(6, 40);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(92, 23);
            textBox1.TabIndex = 2;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(textBox9);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox6);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(textBox1);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(436, 123);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acronims";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(232, 94);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(92, 23);
            textBox9.TabIndex = 15;
            textBox9.TextChanged += textBox9_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(232, 76);
            label9.Name = "label9";
            label9.Size = new Size(47, 15);
            label9.TabIndex = 14;
            label9.Text = "Qopilot";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(119, 94);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(92, 23);
            textBox6.TabIndex = 13;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(117, 76);
            label6.Name = "label6";
            label6.Size = new Size(31, 15);
            label6.TabIndex = 12;
            label6.Text = "Pilot";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(119, 40);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(92, 23);
            textBox2.TabIndex = 5;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(6, 94);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(92, 23);
            textBox5.TabIndex = 11;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 76);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 10;
            label5.Text = "AutoLog";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(119, 19);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 4;
            label2.Text = "Bautista";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(232, 40);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(92, 23);
            textBox3.TabIndex = 7;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(338, 40);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(92, 23);
            textBox4.TabIndex = 9;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(338, 22);
            label4.Name = "label4";
            label4.Size = new Size(49, 15);
            label4.TabIndex = 8;
            label4.Text = "Doppler";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(230, 19);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 6;
            label3.Text = "Collins";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(6, 37);
            textBox7.Name = "textBox7";
            textBox7.ReadOnly = true;
            textBox7.Size = new Size(368, 23);
            textBox7.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(6, 19);
            label7.Name = "label7";
            label7.Size = new Size(69, 15);
            label7.TabIndex = 14;
            label7.Text = "Input folder";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(6, 83);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(368, 23);
            textBox8.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 65);
            label8.Name = "label8";
            label8.Size = new Size(79, 15);
            label8.TabIndex = 16;
            label8.Text = "Output folder";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnOutputFolder);
            groupBox2.Controls.Add(btnImputFolder);
            groupBox2.Controls.Add(textBox7);
            groupBox2.Controls.Add(textBox8);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label7);
            groupBox2.Location = new Point(12, 141);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(436, 118);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Folders";
            // 
            // btnOutputFolder
            // 
            btnOutputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOutputFolder.Location = new Point(380, 82);
            btnOutputFolder.Name = "btnOutputFolder";
            btnOutputFolder.Size = new Size(50, 23);
            btnOutputFolder.TabIndex = 18;
            btnOutputFolder.Text = "Pick...";
            btnOutputFolder.UseVisualStyleBackColor = true;
            btnOutputFolder.Click += btnOutputFolder_Click;
            // 
            // btnImputFolder
            // 
            btnImputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnImputFolder.Location = new Point(380, 37);
            btnImputFolder.Name = "btnImputFolder";
            btnImputFolder.Size = new Size(50, 23);
            btnImputFolder.TabIndex = 14;
            btnImputFolder.Text = "Pick...";
            btnImputFolder.UseVisualStyleBackColor = true;
            btnImputFolder.Click += btnImputFolder_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(12, 275);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 5;
            label10.Text = "label10";
            label10.Visible = false;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(66, 273);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(94, 19);
            radioButton1.TabIndex = 6;
            radioButton1.TabStop = true;
            radioButton1.Text = "radioButton1";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.Visible = false;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(166, 273);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(94, 19);
            radioButton2.TabIndex = 7;
            radioButton2.TabStop = true;
            radioButton2.Text = "radioButton2";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.Visible = false;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 306);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(label10);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnClose);
            MaximizeBox = false;
            MaximumSize = new Size(476, 345);
            MinimizeBox = false;
            MinimumSize = new Size(476, 345);
            Name = "SettingsForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Settings";
            FormClosing += SettingsForm_FormClosing;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnClose;
        private Label label1;
        private TextBox textBox1;
        private GroupBox groupBox1;
        private TextBox textBox2;
        private Label label2;
        private TextBox textBox3;
        private Label label3;
        private TextBox textBox4;
        private Label label4;
        private TextBox textBox5;
        private Label label5;
        private TextBox textBox6;
        private Label label6;
        private TextBox textBox7;
        private Label label7;
        private TextBox textBox8;
        private Label label8;
        private GroupBox groupBox2;
        private Button btnOutputFolder;
        private Button btnImputFolder;
        private FolderBrowserDialog folderBrowserDialog1;
        private TextBox textBox9;
        private Label label9;
        private Label label10;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
    }
}