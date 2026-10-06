using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using sql_san;
using VibrantLib;
using NFCcardreader;

namespace CaneDevelopment.Master
{
    public partial class AsignCardNumber : SForm
    {

        #region variables
        VibrantLib.Classes.AssignCardNumber asigncard = new VibrantLib.Classes.AssignCardNumber();
        #endregion

        public AsignCardNumber()
        {
            InitializeComponent();
        }
        string cardnumber = "";
        private void AsignCardNumber_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();               
                DataTable dt =GWControl.getModeGroup();
                comboBox1.DataSource = new BindingSource(dt, null);
                comboBox1.DisplayMember = "MODENAME";
                comboBox1.ValueMember = "MODECODE";
                LoadGrid("");
              //  userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btn_save);              
            }
            catch (Exception ex) { }
        }

        void LoadGrid(string Number)
        {
            gv_display.DataSource = asigncard.getGridData(Number).Tables[0];
            gv_display.Columns["sc_number"].HeaderText = "Number";
            gv_display.Columns["sc_cardnumber"].HeaderText = "Card Number";
            gv_display.Columns["sc_cardnumber"].Width = 200;
            gv_display.Columns["sc_status"].HeaderText = "Status";
            gv_display.Columns["md_name"].HeaderText = "Mode Group";
            gv_display.Columns["md_name"].Width = 200;
            gv_display.Columns["SC_CRD_RUN_STATUS"].HeaderText = "Runing Status";
            gv_display.Columns["SC_CRD_RUN_STATUS"].Width = 200;

        }
        string CardNumber = "";
        private void btn_save_Click(object sender, EventArgs e)
        {
            if (checkform())
            {
                if (CardNumber == "" && userActions1.IsSaveAllowed())
                {                  
                  int a= asigncard.cardnumberinsert(txt_cardnumber.Text, lbl_cardpunched.Text, Convert.ToInt32(comboBox1.SelectedValue.ToString()));
                    if (a>0)
                    {
                        MessageBox.Show("Card Asigned");
                        lbl_cardpunched.Text = "";
                        txt_cardnumber.Text = "";
                        txt_cardnumber.Focus();
                        LoadGrid("");
                    }
                }
                else if (userActions1.IsUpdateAllowed())
                {
                    int b = asigncard.UpdateCard(txt_cardnumber.Text, lbl_cardpunched.Text, Convert.ToInt32(comboBox1.SelectedValue.ToString()));                   
                    if(b>0)
                    {
                        MessageBox.Show("Card Updated");
                        lbl_cardpunched.Text = "";
                        txt_cardnumber.Text = "";
                        txt_cardnumber.Enabled = true;
                        txt_cardnumber.Focus();
                        LoadGrid("");
                    }
                }

            }
        }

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
                if (lbl_cardpunched.Text == "" || lbl_cardpunched.Text == "Card Numer") 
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

        private void txt_cardnumber_Leave(object sender, EventArgs e)
        {
            ///check number allready exist or not 
            ///
            if (asigncard.numberstatus(txt_cardnumber.Text))
            {
                MessageBox.Show("Number is allready exist");
                txt_cardnumber.Focus();
                txt_cardnumber.Text = "";
                return;
            }

        }

        private void btn_cardpunch_Click(object sender, EventArgs e)
        {
            if (txt_cardnumber.Text != "")
            {
                lbl_cardpunched.Text = "";
                bool IsConnected = false;
                string cardnumber = smCard.getCardNumber(out IsConnected);
                if (cardnumber.Length > 1)
                {

                    lbl_cardpunched.Text = cardnumber;
                    if (asigncard.CheckCard(lbl_cardpunched.Text))
                    {
                        MessageBox.Show("CARD NUMBER ALREADY EXISTS");
                        lbl_cardpunched.Text = "";
                    }
                }
                else
                {
                    MessageBox.Show("PLEASE PUT CARD ON CARD READER");
                }
            }
            else
            {
                MessageBox.Show("Please Fill number then click on this button");
            }
        }
        SmartCard smCard = new SmartCard();
        //private void timer1_Tick(object sender, EventArgs e)
        //{
        //    timer1.Stop();
        //    bool IsConnected = false;
        //    string cardnumber = smCard.getCardNumber(out IsConnected);
        //    if (cardnumber.Length > 1)
        //    {         
                
        //        lbl_cardpunched.Text = cardnumber;
        //        if (asigncard.CheckCard(lbl_cardpunched.Text))
        //        {
        //            MessageBox.Show("CARD NUMBER ALREADY EXISTS");
        //            lbl_cardpunched.Text="";
        //        }
        //    }
        //    else
        //    {
        //        timer1.Start();
        //    }
        //    //smCard.Close_CardReader();

        //}

        private void gv_display_DoubleClick(object sender, EventArgs e)
        {
            if (gv_display.SelectedRows.Count > 0)
            {
                DataGridViewRow row = this.gv_display.SelectedRows[0];
                CardNumber = row.Cells["sc_number"].Value.ToString();
                LoadData(CardNumber);
            }
        }

        private void LoadData(string CardNumber)
        {
            try
            {
                DataRow dr = asigncard.getCartDetail(CardNumber);
                if (dr != null)
                {
                    txt_cardnumber.Text = dr["sc_number"].ToString();
                    lbl_cardpunched.Text = dr["sc_cardnumber"].ToString();
                    int a;
                    int.TryParse(dr["sc_mode"].ToString(), out a);
                    comboBox1.SelectedValue = a;
                    txt_cardnumber.Enabled = false;
                }
            }
            catch (Exception ex) { }
        }

        private void gv_display_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!deletedata())
            {
                e.Cancel = true;
            }
        }
        private bool deletedata()
        {
            try
            {
                if (gv_display.RowCount > 0)
                {
                    DataGridViewRow row = gv_display.CurrentRow;
                    if (row.Cells[0] != null)
                    {
                        string code = row.Cells[0].Value.ToString();
                        if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (asigncard.DeleteData(code))
                            {
                                MessageBox.Show("Data Deleted");
                            }
                            else
                            {
                                MessageBox.Show("Data Not Deleted");
                                return false;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Canceled");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                


            }
            return true;
        }

        private void AsignCardNumber_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void txtScardNumber_TextChanged(object sender, EventArgs e)
        {
            if (txtScardNumber.Text.Length > 0)
            {
                LoadGrid(txtScardNumber.Text.Trim());
            }
            else
            {
                LoadGrid("");
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
