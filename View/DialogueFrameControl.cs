using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TMFDS_DialogueTranslator.Model;

namespace TMFDS_DialogueTranslator
{
    public partial class DialogueFrameControl : UserControl
    {
        public DialogueFrame Frame;
        public readonly List<DialogueLineControl> lineControls = [];
        public DialogueFrameControl()
        {
            InitializeComponent();
        }
        public DialogueFrameControl(DialogueFrame frame)
        {
            InitializeComponent();
            Frame = frame;

            speakerName.Text = "~~~ " + SpeakerEnumToSpeakerName(Frame.speaker) + " ~~~";
            int fromTopInPixels = 30;
            foreach (DialoguePart part in Frame.dialogueParts)
            {
                lineControls.Add(new(part));
            }
            foreach (var control in lineControls)
            {
                this.Controls.Add(control);
                control.Top = fromTopInPixels;
                fromTopInPixels += control.Height + 5;
            }
            Height = fromTopInPixels + 20;
        }
        public static string SpeakerEnumToSpeakerName(Speaker speaker)
        {
            return speaker switch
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
        }

        private void DialogueFrameControl_Resize(object sender, EventArgs e)
        {
            foreach (var control in lineControls)
            {
                control.Width = Width;
            }
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(Frame.GetMergedDialogueString());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Are you sure?","Deletion",buttons: MessageBoxButtons.OKCancel);
        }
    }
}
