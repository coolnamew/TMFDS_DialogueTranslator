namespace TMFDS_DialogueTranslator
{
    public partial class MainForm : Form
    {
        public DialogueChunk? CurrentDialogue = null;
        public string CurrentFileName = "";
        public MainForm()
        {
            InitializeComponent();
            CurrentDialogue = new DialogueChunk(true,"logname",DialogueType.advancement,true,0,1);
            PutDialogueIntoGUI();
        }
        public void PutDialogueIntoGUI()
        {
            if (CurrentDialogue == null) { throw new ArgumentNullException(); }
            logNameOriginal.Text = CurrentDialogue.logName;
            foreach (DialogueFrame frame in CurrentDialogue.frames)
            {
                DialogueFrameControl dpc = new(frame);
                this.gbDialogues.Controls.Add(dpc);
            }
        }

        private void openFileDialog_FileOk(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }
    }

}
