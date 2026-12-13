using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TMFDS_DialogueTranslator.Model;

namespace TMFDS_DialogueTranslator.View
{
    public partial class AddDeleteForm : Form
    {
        public int InputedIndex { get; private set; } = 0;
        public int InputedAmount { get; private set; } = 1;

        public AddDeleteForm(List<DialoguePart> parts, bool isDeleting)
        {
            InitializeComponent();
            for (int i = 0; i < parts.Count; i++)
            {
                lbDialogueParts.Items.Add($"{i}. {parts[i].txt}");
            }
            upDownIndex.Maximum = parts.Count - 1;
            if (isDeleting)
            {
                upDownAmount.Visible = false;
                labelAmount.Visible = false;
                labelIndex.Text = "Deleting number:";
            }
            else
            {
                upDownAmount.Visible = true;
                labelAmount.Visible = true;
                labelIndex.Text = "Adding before:";
            }
        }

        private void lbDialogueParts_SelectedIndexChanged(object sender, EventArgs e)
        {
            upDownIndex.Value = lbDialogueParts.SelectedIndex;
        }

        private void upDownIndex_ValueChanged(object sender, EventArgs e)
        {
            InputedIndex = (int)upDownIndex.Value;
        }

        private void upDownAmount_ValueChanged(object sender, EventArgs e)
        {
            InputedAmount = (int)upDownAmount.Value;
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            
            this.Close();
            DialogResult = DialogResult.OK;
        }
    }
}
