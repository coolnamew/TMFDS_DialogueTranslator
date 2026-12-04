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
    public partial class DialogueLineControl : UserControl
    {
        DialoguePart Part;
        public DialogueLineControl()
        {
            InitializeComponent();
        }
        public DialogueLineControl(DialoguePart part)
        {
            InitializeComponent();
            Part = part;
            lineOriginal.Text = part.txt;
        }
    }
}
