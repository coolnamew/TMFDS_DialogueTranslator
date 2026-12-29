using TMFDS_DialogueTranslator.Model;

namespace TMFDS_DialogueTranslator.View
{
    public partial class SettingsForm : Form
    {
        private bool setupEnded = false;
        public SettingsForm()
        {
            InitializeComponent();
            textBox1.Text = Settings.Instance.AcronimA;
            textBox2.Text = Settings.Instance.AcronimB;
            textBox3.Text = Settings.Instance.AcronimC;
            textBox4.Text = Settings.Instance.AcronimD;
            textBox5.Text = Settings.Instance.AcronimL;
            textBox6.Text = Settings.Instance.AcronimP;
            textBox9.Text = Settings.Instance.AcronimQ;
            textBox7.Text = Settings.Instance.InputFolder;
            textBox8.Text = Settings.Instance.OutputFolder;
            cbDarkMode.Checked = Settings.Instance.IsDarkTheme;

            setupEnded = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (!setupEnded) { return; }
            Settings.Instance.AcronimA = textBox1.Text;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            if (!setupEnded) { return; }
            Settings.Instance.AcronimB = textBox2.Text;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            if (!setupEnded) { return; }
            Settings.Instance.AcronimC = textBox3.Text;
        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            if (!setupEnded) { return; }
            Settings.Instance.AcronimL = textBox5.Text;
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            if (!setupEnded) { return; }
            Settings.Instance.AcronimP = textBox6.Text;
        }

        private void textBox9_TextChanged(object sender, EventArgs e)
        {

            if (!setupEnded) { return; }
            Settings.Instance.AcronimQ = textBox9.Text;
        }

        private void btnImputFolder_Click(object sender, EventArgs e)
        {
            var result = folderBrowserDialog1.ShowDialog();
            if (result == DialogResult.OK)
                Settings.Instance.InputFolder = folderBrowserDialog1.SelectedPath;
            textBox7.Text = folderBrowserDialog1.SelectedPath;
        }

        private void btnOutputFolder_Click(object sender, EventArgs e)
        {
            var result = folderBrowserDialog1.ShowDialog();
            if (result == DialogResult.OK)
                Settings.Instance.OutputFolder = folderBrowserDialog1.SelectedPath;
            textBox8.Text = folderBrowserDialog1.SelectedPath;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            if (!setupEnded) { return; }
            Settings.Instance.AcronimD = textBox4.Text;
        }

        private void cbDarkMode_CheckedChanged(object sender, EventArgs e)
        {
            if (!setupEnded) { return; }
            Settings.Instance.IsDarkTheme = cbDarkMode.Checked;
        }

        private void SettingsForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Settings.Instance.Write();
        }
    }
}
