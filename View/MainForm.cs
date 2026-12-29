using TMFDS_DialogueTranslator.Model;
using TMFDS_DialogueTranslator.View;

namespace TMFDS_DialogueTranslator
{
    public partial class MainForm : Form
    {
        private bool _dialogueChanged = false;
        public bool DialogueChanged
        {
            get => _dialogueChanged;
            private set
            {
                if (value == false)
                    btnSave.ForeColor = Color.Red;
                else
                    btnSave.ForeColor = Color.Black;
                _dialogueChanged = value;
            }
        }
        public DialogueChunk? CurrentDialogue = null;
        public string[] filenames;
        private readonly List<DialogueFrameControl> frameControls = [];
        public MainForm()
        {
            InitializeComponent();
            
            if (string.IsNullOrEmpty(Settings.Instance.InputFolder))
            {
                filenames = [];
                lbFiles.Items.Add("No input folder selected!");
                return;
            }
            filenames = Directory.GetFiles(Settings.Instance.InputFolder);
            foreach (string filename in filenames)
                lbFiles.Items.Add(filename.Split('\\').Last());
            if (filenames.Contains(Settings.Instance.PreviousFile))
            {
                lbFiles.SelectedIndex = filenames.IndexOf(Settings.Instance.PreviousFile);
                CurrentDialogue = DialogueFileManager.ReadDialogueFile(Settings.Instance.PreviousFile);
                PutDialogueIntoGUI();
                btnOpenFile.Enabled = false;
                btnSave.Enabled = true;
            }
            
        }
        public void PutDialogueIntoGUI()
        {
            foreach (DialogueFrameControl control in frameControls)
            {
                Controls.Remove(control);
                control.Dispose();
            }
            frameControls.Clear();
            if (CurrentDialogue == null) { throw new ArgumentNullException(); }
            logNameOriginal.Text = CurrentDialogue.logName;
            logNameTranslation.Text = CurrentDialogue.logNameTranslated;
            int fromTopInPixels = 0;
            foreach (DialogueFrame frame in CurrentDialogue.frames)
                frameControls.Add(new(frame, this));
            foreach (var control in frameControls)
            {
                this.gbDialogues.Controls.Add(control);
                control.Top = fromTopInPixels;
                fromTopInPixels += control.Height + 50;
            }
            //gbDialogues.Height = fromTopInPixels;
            foreach (var control in frameControls)
                control.Width = gbDialogues.Width;
            labelDialogueType.Text = CurrentDialogue.dialogueType switch
            {
                DialogueType.advancement => "Advancement",
                DialogueType.computerUpdate => "Computer update",
                DialogueType.conversation => "Conversation",
                DialogueType.dictionary => "Dictionary",
                DialogueType.dopplerBreak => "Doppler break",
                DialogueType.entryNudge => "Entry nudge",
                DialogueType.journalEntries => "JournalEntries",
                DialogueType.miscListener => "Misc. Listener",
                DialogueType.returnFromBreak => "Return from break",
                DialogueType.struggleHint => "Struggle hint",
                _ => "Error"

            };
            if (!Settings.Instance.IsDarkTheme) { return; }

            BackColor = SystemColors.WindowFrame;
            lbFiles.BackColor = SystemColors.ControlDark;
            labelDialogueType.ForeColor = SystemColors.Window;
            logNameOriginal.BackColor = SystemColors.ControlDark;
            logNameTranslation.BackColor = SystemColors.ControlDark;
            gbDialogues.ForeColor = SystemColors.Control;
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
                control.Width = Convert.ToInt32(gbDialogues.Width * 0.9);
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
            if (filenames.Length == 0) { return; }
            CurrentDialogue = DialogueFileManager.ReadDialogueFile(filenames[lbFiles.SelectedIndex]);
            PutDialogueIntoGUI();
            btnOpenFile.Enabled = false;
            btnSave.Enabled = true;
            btnCopyOriginal.Enabled = true;
            BtnCopyTranslated.Enabled = true;
            Settings.Instance.PreviousFile = filenames[lbFiles.SelectedIndex];
        }

        private void btnInputFolder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Settings.Instance.InputFolder))
            {
                MessageBox.Show("No input folder selected");
                return;
            }
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo()
            {
                FileName = Settings.Instance.InputFolder,
                UseShellExecute = true,
                Verb = "open"
            });
        }

        private void btnOutputFolder_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Settings.Instance.OutputFolder))
            {
                MessageBox.Show("No output folder selected");
                return;
            }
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

        private void BtnCopyTranslated_Click(object sender, EventArgs e)
        {
            string result = "";
            foreach (DialogueFrameControl control in frameControls)
            {
                result += control.Frame.speaker switch
                {
                    Speaker.Alan => Settings.Instance.AcronimA,
                    Speaker.BScientist => Settings.Instance.AcronimB,
                    Speaker.Carrie => Settings.Instance.AcronimC,
                    Speaker.Doppler => Settings.Instance.AcronimD,
                    Speaker.AutoLog => Settings.Instance.AcronimL,
                    Speaker.Pilot => Settings.Instance.AcronimP,
                    Speaker.Qopilot => Settings.Instance.AcronimQ,
                    _ => "error",
                };
                result += ": ";
                if (control.Frame.translatedText != "")
                    result += control.Frame.translatedText;
                else
                    result += "Not translated yet";
                result += "\n\n";
            }
            Clipboard.SetText(result);
        }

        private void btnCopyOriginal_Click(object sender, EventArgs e)
        {
            string result = "";
            foreach (DialogueFrameControl control in frameControls)
            {
                result += control.Frame.speaker switch
                {
                    Speaker.Alan => Settings.Instance.AcronimA,
                    Speaker.BScientist => Settings.Instance.AcronimB,
                    Speaker.Carrie => Settings.Instance.AcronimC,
                    Speaker.Doppler => Settings.Instance.AcronimD,
                    Speaker.AutoLog => Settings.Instance.AcronimL,
                    Speaker.Pilot => Settings.Instance.AcronimP,
                    Speaker.Qopilot => Settings.Instance.AcronimQ,
                    _ => "error",
                };
                result += ": ";
                if (control.OriginalText != "")
                    result += control.OriginalText;
                else
                    result += "N/A";
                result += "\n\n";
            }
            Clipboard.SetText(result);
        }
    }

}
