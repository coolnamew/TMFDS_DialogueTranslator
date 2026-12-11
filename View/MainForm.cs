using TMFDS_DialogueTranslator.Model;
using TMFDS_DialogueTranslator.View;
using static System.Windows.Forms.LinkLabel;

namespace TMFDS_DialogueTranslator
{
    public partial class MainForm : Form
    {
        public DialogueChunk? CurrentDialogue = null;
        private readonly List<DialogueFrameControl> frameControls = [];
        public MainForm()
        {
            InitializeComponent();
            CurrentDialogue = DialogueFileManager.ReadDialogueFile();

            PutDialogueIntoGUI();
        }
        public void PutDialogueIntoGUI()
        {
            if (CurrentDialogue == null) { throw new ArgumentNullException(); }
            logNameOriginal.Text = CurrentDialogue.logName;
            int fromTopInPixels = 0;
            foreach (DialogueFrame frame in CurrentDialogue.frames)
            {
                frameControls.Add(new(frame));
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

        private void openFileDialog_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (CurrentDialogue == null) { return; }
            DialogueFileManager.WriteDialogueFile(CurrentDialogue);
        }

        private void logNameTranslation_TextChanged(object sender, EventArgs e)
        {
            if (CurrentDialogue == null) { return; }
            if (String.IsNullOrWhiteSpace(logNameTranslation.Text)) { return; }
            CurrentDialogue.logName = logNameTranslation.Text;
        }

        private void groupBox1_Resize(object sender, EventArgs e)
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
    }

}
