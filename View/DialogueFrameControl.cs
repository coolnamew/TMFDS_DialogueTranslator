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
        public DialogueFrameControl()
        {
            InitializeComponent();
        }
        public DialogueFrameControl(DialogueFrame frame)
        {
            InitializeComponent();
            Frame = frame;
            speakerName.Text = SpeakerEnumToSpeakerName(Frame.speaker);
            foreach (DialoguePart part in Frame.dialogueParts)
            {
                DialogueLineControl dlc = new(part);
                this.groupBox.Controls.Add(dlc);
            }
        }
        public static string SpeakerEnumToSpeakerName(Speaker speaker)
        {
            switch (speaker)
            {
                case Speaker.Alan:
                    return "Akers";
                case Speaker.BScientist:
                    return "Bautista";
                case Speaker.Carrie:
                    return "Collins";
                case Speaker.Doppler:
                    return "Doppler";
                case Speaker.AutoLog:
                    return "AutoLog";
                case Speaker.Pilot:
                    return "Pilot";
                case Speaker.Qopilot:
                    return "Qopilot";
                default:
                    return "Error";
            }
        }
    }
}
