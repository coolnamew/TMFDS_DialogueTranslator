using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TMFDS_DialogueTranslator.Model;
using TMFDS_DialogueTranslator.View;

namespace TMFDS_DialogueTranslator
{
    public partial class DialogueFrameControl : UserControl
    {
        public DialogueFrame Frame { get; }
        private DialoguePart DeletedPart { get; set; }
        public List<DialogueLineControl> LineControls { get; }
        public MainForm MainForm { get; }
        public DialogueFrameControl()
        {
            InitializeComponent();
        }
        public DialogueFrameControl(DialogueFrame frame, MainForm form)
        {
            InitializeComponent();
            MainForm = form;
            Frame = frame;
            LineControls = [];
            speakerName.Text = "~~~ " + SpeakerEnumToSpeakerName(Frame.speaker) + " ~~~";
            int fromTopInPixels = 30;
            foreach (DialoguePart part in Frame.dialogueParts)
            {
                LineControls.Add(new(part));
            }
            foreach (var control in LineControls)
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
            foreach (var control in LineControls)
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
            AddDeleteForm form = new AddDeleteForm(Frame.dialogueParts,false);
            DialogResult result = form.ShowDialog();
            if (result == DialogResult.Cancel) { return; }
            for (int i = 0; i < form.InputedAmount; i++)
            {
                Frame.dialogueParts.Insert(form.InputedIndex, new DialoguePart());
            }
            MainForm.PutDialogueIntoGUI();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            AddDeleteForm form = new AddDeleteForm(Frame.dialogueParts,true);
            DialogResult result = form.ShowDialog();
            if (result == DialogResult.Cancel) { return; }
            DeletedPart = Frame.dialogueParts[form.InputedIndex];
            Frame.dialogueParts.RemoveAt(form.InputedIndex);
            MainForm.PutDialogueIntoGUI();
            btnSeeDeleted.Visible = true;
        }

        private void btnSeeDeleted_Click(object sender, EventArgs e)
        {
            MessageBox.Show(string.Concat("$\n$\n$\n",DeletedPart.msgDelay, 
                DeletedPart.charDelay, DeletedPart.clearPrev, DeletedPart.txt));
        }
    }
}
