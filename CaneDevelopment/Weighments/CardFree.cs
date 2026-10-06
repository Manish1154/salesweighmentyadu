using NFCcardreader;
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class CardFree : SForm
    {
        public CardFree()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.AssignCardNumber AssCardNo = new AssignCardNumber();
        SmartCard smCard = new SmartCard();
        string cardnumber = "";

        private bool checkform()
        {
            errorProvider1.Clear();
            bool flag = true;
            try
            {
                if (txt_cardnumber.Text == "")
                {
                    errorProvider1.SetError(txt_cardnumber, "Enter number for card");
                    flag = false;
                }
                if (lbl_cardpunched.Text == "")
                {
                    errorProvider1.SetError(lbl_cardpunched, "Please punch the card");
                    flag = false;
                }
            }
            catch (Exception ex)
            {
                flag = false;
            }
            return flag;
        }

        private void CardFree_Load(object sender, EventArgs e)
        {
            san_form1.start();
        }

        private void btn_save_Click(object sender, EventArgs e)
        {
            if (checkform())
            {
                if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    string cardnum = AssCardNo.GetCardNo(lbl_cardpunched.Text.Trim());
                    if (cardnum != null && cardnum.Length > 0)
                    {
                        if (AssCardNo.updateCardStatus(cardnum))
                        {
                            MessageBox.Show("Card Free");
                            txt_cardnumber.Text = "";
                            lbl_cardpunched.Text = "";
                        }
                        else
                        {
                            MessageBox.Show("Error");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Card Not Found");
                    }
                }
            }
        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            bool IsConnected = false;
            string cardnumber = smCard.getCardNumber(out IsConnected);
            if (cardnumber.Length > 1)
            {
                lbl_cardpunched.Text = cardnumber;
                string _CardNo = AssCardNo.GetCardNo(cardnumber);
                if (_CardNo == null || _CardNo == "")
                {
                    MessageBox.Show("INVALID CARD");
                }
                else
                {
                    txt_cardnumber.Text = _CardNo;
                }
            }

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
