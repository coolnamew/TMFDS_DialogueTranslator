using TMFDS_DialogueTranslator.Model;
using TMFDS_DialogueTranslator.View;

namespace TMFDS_DialogueTranslator
{
    public partial class MainForm : Form
    {
        //private bool _dialogueChanged = false;
        //public bool DialogueChanged
        //{
        //    get => _dialogueChanged;
        //    private set
        //    {
        //        if (value == false)
        //            btnSave.ForeColor = Color.Red;
        //        else
        //            btnSave.ForeColor = Color.Black;
        //        _dialogueChanged = value;
        //    }
        //}
        public DialogueChunk? CurrentDialogue = null;
        public string[] filenames;
        private readonly List<DialogueFrameControl> frameControls = [];
        public MainForm()
        {
            InitializeComponent();
            filenames = Directory.GetFiles(Settings.Instance.InputFolder);
            foreach (string filename in filenames)
                lbFiles.Items.Add(filename.Split('\\').Last());
            if (filenames.Contains(Settings.Instance.PreviousFile))
            {
                lbFiles.SelectedIndex = filenames.IndexOf(Settings.Instance.PreviousFile);
                DialogueFileManager.CurrentFileName = Settings.Instance.PreviousFile;
                CurrentDialogue = DialogueFileManager.ReadDialogueFile();
                PutDialogueIntoGUI();
                btnOpenFile.Enabled = false;
                btnSave.Enabled = true;
            }
        }
        public void PutDialogueIntoGUI()
        {
            foreach (DialogueFrameControl controlI in frameControls)
            {
                foreach (DialogueLineControl controlJ in controlI.lineControls)
                {
                    controlJ.Dispose();
                    controlI.Controls.Remove(controlJ);
                }
                controlI.Dispose();
                Controls.Add(controlI);
            }
            if (CurrentDialogue == null) { throw new ArgumentNullException(); }
            logNameOriginal.Text = CurrentDialogue.logName;
            int fromTopInPixels = 0;
            foreach (DialogueFrame frame in CurrentDialogue.frames)
            {
                frameControls.Add(new(frame,this));
            }
            foreach (var control in frameControls)
            {
                this.gbDialogues.Controls.Add(control);
                control.Top = fromTopInPixels;
                fromTopInPixels += control.Height + 50;
            }
            //gbDialogues.Height = fromTopInPixels;
            foreach (var control in frameControls)
            {
                control.Width = gbDialogues.Width;
            }
        }



        private void btnSave_Click(object sender, EventArgs e)
        {
            if (CurrentDialogue == null) { return; }
            DialogueFileManager.WriteDialogueFile(CurrentDialogue);
            MessageBox.Show("Saved!");
        }

        private void logNameTranslation_TextChanged(object sender, EventArgs e)
        {
            if (CurrentDialogue == null) { return; }
            if (String.IsNullOrWhiteSpace(logNameTranslation.Text)) { return; }
            CurrentDialogue.logName = logNameTranslation.Text;
        }

        private void gbDialogues_Resize(object sender, EventArgs e)
        {
            foreach (var control in frameControls)
            {
                control.Width = gbDialogues.Width;
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new();
            settingsForm.ShowDialog();
        }

        private void lbFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnOpenFile.Enabled = true;
        }

        private void btnOpenFile_Click(object sender, EventArgs e)
        {
            if (lbFiles.SelectedIndex == -1) { return; }
            DialogueFileManager.CurrentFileName = filenames[lbFiles.SelectedIndex];
            CurrentDialogue = DialogueFileManager.ReadDialogueFile();
            PutDialogueIntoGUI();
            btnOpenFile.Enabled = false;
            btnSave.Enabled = true;
            Settings.Instance.PreviousFile = filenames[lbFiles.SelectedIndex];
        }

        private void btnInputFolder_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = Settings.Instance.InputFolder,
                UseShellExecute = true,
                Verb = "open"
            });
        }

        private void btnOutputFolder_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = Settings.Instance.OutputFolder,
                UseShellExecute = true,
                Verb = "open"
            });
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Settings.Instance.Write();
        }
    }

}
