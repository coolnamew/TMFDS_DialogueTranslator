using System.ComponentModel;
using TMFDS_DialogueTranslator.Model;

namespace TMFDS_DialogueTranslator
{
    public partial class DialogueFrameControl : UserControl
    {
        public string OriginalText { get { return tbOriginal.Text; } }
        public DialogueFrame Frame { get; }
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public MainForm MainForm { get; }
        public DialogueFrameControl(DialogueFrame frame, MainForm form)
        {
            InitializeComponent();
            MainForm = form;
            Frame = frame;
            speakerName.Text = Frame.speaker switch
            {
                Speaker.Alan => "Akers",
                Speaker.BScientist => "Bautista",
                Speaker.Carrie => "Collins",
                Speaker.Doppler => "Doppler",
                Speaker.AutoLog => "AutoLog",
                Speaker.Pilot => "Pilot",
                Speaker.Qopilot => "Qopilot",
                _ => "Error",
            };
            tbOriginal.Text = Global.MergeDialogueStrings(Frame);
            string str = Frame.translatedText;
            // ^ is an Index from end operator,
            // [^1] is the last element
            if (str.Length >0 && str[^1] == '@') { str = str.Substring(0, str.Length - 1); }
            Frame.translatedText = str;
            tbTranslation.Text = Frame.translatedText;
            if (!Settings.Instance.IsDarkTheme) { return;}

            speakerName.ForeColor = Color.White;
            tbOriginal.BackColor = SystemColors.ControlDark;
            tbTranslation.BackColor = SystemColors.ControlDark;
            btnCopy.BackColor = SystemColors.ControlDark;
            btnCopyTranslated.BackColor = SystemColors.ControlDark;
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(Global.MergeDialogueStrings(Frame));
        }

        private void btnCopyTranslated_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(Global.MergeDialogueStrings(Frame));
        }

        private void tbTranslation_TextChanged(object sender, EventArgs e)
        {
            Frame.translatedText = tbTranslation.Text;
        }

        
    }
}
