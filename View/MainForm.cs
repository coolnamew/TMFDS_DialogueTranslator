using TMFDS_DialogueTranslator.Model;

namespace TMFDS_DialogueTranslator
{
    public partial class MainForm : Form
    {
        public DialogueChunk? CurrentDialogue = null;
        public MainForm()
        {
            InitializeComponent();
            CurrentDialogue = DialogueFileManager.ReadDialogueFile();
            DialogueFileManager.WriteDialogueFile(CurrentDialogue);
            PutDialogueIntoGUI();
        }
        public void PutDialogueIntoGUI()
        {
            if (CurrentDialogue == null) { throw new ArgumentNullException(); }
            logNameOriginal.Text = CurrentDialogue.logName;
            List<DialogueFrameControl> list = [];
            foreach (DialogueFrame frame in CurrentDialogue.frames)
            {
                list.Add(new(frame));
            }
            foreach (DialogueFrameControl frame in list)
            {
                this.gbDialogues.Controls.Add(frame);
                
            }
        }

        private void openFileDialog_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }

}
