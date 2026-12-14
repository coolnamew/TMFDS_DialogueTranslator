using TMFDS_DialogueTranslator.Model;

namespace TMFDS_DialogueTranslator
{
    public partial class DialogueLineControl : UserControl
    {
        private readonly DialoguePart Part;
        private string? Animation { get; set; }
        public DialogueLineControl(DialoguePart part)
        {
            InitializeComponent();
            Part = part;
            if (part.txt.Count(c => c == '$') > 1)
            {
                lineOriginal.Text = part.txt;
                return;
            }
            lineOriginal.Text = RemoveAnimations(part.txt);
            upDownCharDelay.Text = part.charDelay.ToString();
            upDownMsgDelay.Text = part.msgDelay.ToString();
            checkClearPrev.Checked = part.clearPrev;
            if (string.IsNullOrWhiteSpace(part.txtTranslated)) { return; }
            lineTranslation.Text = RemoveAnimations(part.txtTranslated);
        }

        private void lineTranslation_TextChanged(object sender, EventArgs e)
        {
            if (String.IsNullOrWhiteSpace(lineTranslation.Text)) { return; }
            Part.txt = lineTranslation.Text.Replace("%%", Animation);
        }

        private void upDownMsgDelay_SelectedItemChanged(object sender, EventArgs e)
        {
            Part.msgDelay = Convert.ToDouble(upDownMsgDelay.Text);
        }

        private void upDownCharDelay_SelectedItemChanged(object sender, EventArgs e)
        {
            Part.charDelay = Convert.ToDouble(upDownCharDelay.Text);
        }

        private void checkClearPrev_CheckedChanged(object sender, EventArgs e)
        {
            Part.clearPrev = checkClearPrev.Checked;
        }
        private string RemoveAnimations(string str)
        {
            if (!string.IsNullOrWhiteSpace(Animation))
                return str.Replace(Animation, "%%");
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
                Animation = str.Substring(num, num2);
                str = str.Replace(Animation, "%%");
            }
            return str;
        }
    }
}
