using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TMFDS_DialogueTranslator.Model;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TMFDS_DialogueTranslator
{
    public partial class DialogueLineControl : UserControl
    {
        private readonly DialoguePart Part;
        private readonly FlowLayoutPanel gbDialogues;
        public DialogueLineControl()
        {
            InitializeComponent();
            var mainForm = Parent?.Parent as MainForm;
            gbDialogues = mainForm?.Controls.Find("gbDialogues", false)[0] as FlowLayoutPanel;
        }
        public DialogueLineControl(DialoguePart part)
        {
            InitializeComponent();
            var mainForm = Parent?.Parent as MainForm;
            gbDialogues = mainForm?.Controls.Find("gbDialogues", false)[0] as FlowLayoutPanel;
            Part = part;
            lineOriginal.Text = part.txt;
        }

        private void lineTranslation_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(lineTranslation.Text)) { return; }
            Part.txt = lineTranslation.Text;
        }
        
    }
}
