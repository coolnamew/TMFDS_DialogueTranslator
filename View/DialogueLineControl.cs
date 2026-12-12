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
        private string animation;
        public DialogueLineControl()
        {
            InitializeComponent();
        }
        public DialogueLineControl(DialoguePart part)
        {
            InitializeComponent();
            Part = part;
            if (part.txt.Count(c => c == '$') > 1)
            {
                lineOriginal.Text = part.txt;
                return;
            }
            string str = part.txt;
            for (int num = str.IndexOf("$anim"); num != -1; num = str.IndexOf("$anim", num))
            {
                int num2 = 6;
                while (num + num2 >= str.Length)
                {
                    num2--;
                }
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))
                {
                    num2++;
                }
                if (num + num2 < str.Length && char.IsDigit(str[num + num2]))
                {
                    num2++;
                }
                animation = str.Substring(num, num2);
                str = str.Replace(animation,"%%");
            }
            lineOriginal.Text = str;
        }

        private void lineTranslation_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(lineTranslation.Text)) { return; }
            Part.txt = lineTranslation.Text.Replace("%%",animation);
        }
        
    }
}
