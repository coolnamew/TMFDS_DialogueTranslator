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
            cbDarkMode = new CheckBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // btnClose
            // 
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Location = new Point(426, 361);
            btnClose.Margin = new Padding(3, 4, 3, 4);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(86, 31);
            btnClose.TabIndex = 0;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(7, 25);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 1;
            label1.Text = "Akers";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(7, 53);
            textBox1.Margin = new Padding(3, 4, 3, 4);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(105, 27);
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
            groupBox1.Location = new Point(14, 16);
            groupBox1.Margin = new Padding(3, 4, 3, 4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(3, 4, 3, 4);
            groupBox1.Size = new Size(498, 164);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acronims";
            // 
            // textBox9
            // 
            textBox9.Location = new Point(265, 125);
            textBox9.Margin = new Padding(3, 4, 3, 4);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(105, 27);
            textBox9.TabIndex = 15;
            textBox9.TextChanged += textBox9_TextChanged;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(265, 101);
            label9.Name = "label9";
            label9.Size = new Size(60, 20);
            label9.TabIndex = 14;
            label9.Text = "Qopilot";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(136, 125);
            textBox6.Margin = new Padding(3, 4, 3, 4);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(105, 27);
            textBox6.TabIndex = 13;
            textBox6.TextChanged += textBox6_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(134, 101);
            label6.Name = "label6";
            label6.Size = new Size(39, 20);
            label6.TabIndex = 12;
            label6.Text = "Pilot";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(136, 53);
            textBox2.Margin = new Padding(3, 4, 3, 4);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(105, 27);
            textBox2.TabIndex = 5;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(7, 125);
            textBox5.Margin = new Padding(3, 4, 3, 4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(105, 27);
            textBox5.TabIndex = 11;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 101);
            label5.Name = "label5";
            label5.Size = new Size(66, 20);
            label5.TabIndex = 10;
            label5.Text = "AutoLog";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(136, 25);
            label2.Name = "label2";
            label2.Size = new Size(62, 20);
            label2.TabIndex = 4;
            label2.Text = "Bautista";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(265, 53);
            textBox3.Margin = new Padding(3, 4, 3, 4);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(105, 27);
            textBox3.TabIndex = 7;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(386, 53);
            textBox4.Margin = new Padding(3, 4, 3, 4);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(105, 27);
            textBox4.TabIndex = 9;
            textBox4.TextChanged += textBox4_TextChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(386, 29);
            label4.Name = "label4";
            label4.Size = new Size(64, 20);
            label4.TabIndex = 8;
            label4.Text = "Doppler";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(263, 25);
            label3.Name = "label3";
            label3.Size = new Size(53, 20);
            label3.TabIndex = 6;
            label3.Text = "Collins";
            // 
            // textBox7
            // 
            textBox7.Location = new Point(7, 49);
            textBox7.Margin = new Padding(3, 4, 3, 4);
            textBox7.Name = "textBox7";
            textBox7.ReadOnly = true;
            textBox7.Size = new Size(420, 27);
            textBox7.TabIndex = 15;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(7, 25);
            label7.Name = "label7";
            label7.Size = new Size(87, 20);
            label7.TabIndex = 14;
            label7.Text = "Input folder";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(7, 111);
            textBox8.Margin = new Padding(3, 4, 3, 4);
            textBox8.Name = "textBox8";
            textBox8.ReadOnly = true;
            textBox8.Size = new Size(420, 27);
            textBox8.TabIndex = 17;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(7, 87);
            label8.Name = "label8";
            label8.Size = new Size(99, 20);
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
            groupBox2.Location = new Point(14, 188);
            groupBox2.Margin = new Padding(3, 4, 3, 4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(3, 4, 3, 4);
            groupBox2.Size = new Size(498, 157);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Folders";
            // 
            // btnOutputFolder
            // 
            btnOutputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnOutputFolder.Location = new Point(434, 109);
            btnOutputFolder.Margin = new Padding(3, 4, 3, 4);
            btnOutputFolder.Name = "btnOutputFolder";
            btnOutputFolder.Size = new Size(57, 31);
            btnOutputFolder.TabIndex = 18;
            btnOutputFolder.Text = "Pick...";
            btnOutputFolder.UseVisualStyleBackColor = true;
            btnOutputFolder.Click += btnOutputFolder_Click;
            // 
            // btnImputFolder
            // 
            btnImputFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnImputFolder.Location = new Point(434, 49);
            btnImputFolder.Margin = new Padding(3, 4, 3, 4);
            btnImputFolder.Name = "btnImputFolder";
            btnImputFolder.Size = new Size(57, 31);
            btnImputFolder.TabIndex = 14;
            btnImputFolder.Text = "Pick...";
            btnImputFolder.UseVisualStyleBackColor = true;
            btnImputFolder.Click += btnImputFolder_Click;
            // 
            // cbDarkMode
            // 
            cbDarkMode.AutoSize = true;
            cbDarkMode.Location = new Point(22, 360);
            cbDarkMode.Margin = new Padding(3, 4, 3, 4);
            cbDarkMode.Name = "cbDarkMode";
            cbDarkMode.Size = new Size(105, 24);
            cbDarkMode.TabIndex = 5;
            cbDarkMode.Text = "Dark mode";
            cbDarkMode.UseVisualStyleBackColor = true;
            cbDarkMode.CheckedChanged += cbDarkMode_CheckedChanged;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(523, 397);
            Controls.Add(cbDarkMode);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(btnClose);
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            MaximumSize = new Size(541, 444);
            MinimizeBox = false;
            MinimumSize = new Size(541, 444);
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
        private CheckBox cbDarkMode;
    }
}