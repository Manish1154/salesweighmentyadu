
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes.Activity;

namespace CaneDevelopment.Weighments
{
    public partial class MillPurchyPaymentLock : SForm
    {
        public MillPurchyPaymentLock()
        {
            InitializeComponent();
        }
        PaymentLock objPaymentLock = new PaymentLock();

        private void MillPurchyPaymentLock_Load(object sender, EventArgs e)
        {
            san_form1.start();
            cbLock.Checked = false;
            txtReasonCode.Enabled = false;
        }
        string reasonCode = "";
        private void txtMillPurNo_Leave(object sender, EventArgs e)
        {
            if (txtMillPurNo.Text.Trim().Length > 0)
            {
                DataRow dr =null;
                if(chPPayLock.Checked)
                {
                    dr = objPaymentLock.getDataP(txtMillPurNo.Text.Trim());
                }
                else
                {
                    dr = objPaymentLock.getData(txtMillPurNo.Text.Trim());
                }
                if (dr != null)
                {
                    txtDate.Text = dr["MDate"].ToString();
                    txtGrowerName.Text = dr["g_name"].ToString();
                    txtgrowerFather.Text = dr["g_father"].ToString();
                    txtIndentNo.Text = dr["M_IND_NO"].ToString();
                    txtNetWeight.Text = dr["M_FinalWt"].ToString();
                    txtAmount.Text = dr["M_AMOUNT"].ToString();
                    reasonCode = dr["M_PAY_LOCK"].ToString();
                    if (reasonCode != "0")
                    {
                        cbLock.Checked = true;
                        txtReasonCode.Text = reasonCode;
                    }
                    else
                    {
                        cbLock.Checked = false;
                        txtReasonCode.Text = "";
                        txtReasonCode.Enabled = false;
                    }
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (checkform())
            {
                string Adv = "";
                if(chPPayLock.Checked)
                {
                    Adv = objPaymentLock.CheckAdvanceP(txtMillPurNo.Text.Trim());
                }
                else
                {
                    Adv = objPaymentLock.CheckAdvance(txtMillPurNo.Text.Trim());
                }
                if (Adv.Length > 0)
                {                   
                    string Isloacked = "";
                    int islock;
                    int RCode=0;
                    if (cbLock.Checked)
                    {
                        int.TryParse(txtReasonCode.Text.Trim(), out RCode);
                    }
                    if (cbLock.Checked)
                    {
                        if (chPPayLock.Checked)
                        {
                            Isloacked = objPaymentLock.checkIsLockedP(txtMillPurNo.Text.Trim());
                        }
                        else
                        {
                            Isloacked = objPaymentLock.checkIsLocked(txtMillPurNo.Text.Trim());
                        }
                        int.TryParse(Isloacked, out islock);
                        if (islock > 0)
                        {
                            MessageBox.Show("Purchy Payment Already Locked");
                        }
                        else
                        {
                            bool isValid = true;
                            if (txtReasonCode.Text.Trim().Length < 1)
                            {
                                isValid = false;
                                errorProvider1.SetError(txtReasonCode, "Please Enter Reason Code");
                            }

                            if (txtReasonName.Text.Trim().Length < 1)
                            {
                                isValid = false;
                                errorProvider1.SetError(txtReasonCode, "Please Enter Valid Reason Code");
                            }
                            if (isValid)
                            {
                                int a = 0;
                                if(chPPayLock.Checked)
                                {
                                    a = objPaymentLock.LockPurchyP(txtMillPurNo.Text.Trim(), txtReasonCode.Text.Trim());
                                }
                                else
                                {
                                    a = objPaymentLock.LockPurchy(txtMillPurNo.Text.Trim(), txtReasonCode.Text.Trim());
                                }
                                if (a > 0)
                                {
                                    MessageBox.Show("Purchy Payment Locked..");
                                    reset();
                                    txtMillPurNo.Text = "";
                                    txtMillPurNo.Focus();
                                }
                            }
                        }
                    }
                    else
                    {
                        if(chPPayLock.Checked)
                        {
                            Isloacked = objPaymentLock.checkIsLockedP(txtMillPurNo.Text.Trim());
                        }
                        else
                        {
                            Isloacked = objPaymentLock.checkIsLocked(txtMillPurNo.Text.Trim());
                        }
                        int.TryParse(Isloacked, out islock);
                        if (islock > 0)
                        {
                            int a=0;
                            if(chPPayLock.Checked)
                            {
                                 a = objPaymentLock.LockPurchyP(txtMillPurNo.Text.Trim(), "0");
                            }
                            else
                            {
                                 a = objPaymentLock.LockPurchy(txtMillPurNo.Text.Trim(), "0");
                            }
                            if (a > 0)
                            {
                                MessageBox.Show("Purchy Payment UnLocked.."); reset();
                                txtMillPurNo.Text = "";
                                txtMillPurNo.Focus();
                            }
                            else
                            {
                                MessageBox.Show("Error");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Purchy Payment Already UnLocked");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Purchy Payment Already Processed");
                }
            }
        }

        private bool checkform()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtMillPurNo.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtMillPurNo, "Please Enter Code");

            }

            if (txtGrowerName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtMillPurNo, "Please Enter valid Purchy No");
            }
           
            return isvalid;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtReasonCode_TextChanged(object sender, EventArgs e)
        {
            txtReasonName.Text = "";
            if (txtReasonCode.Text.Trim().Length > 0)
            {
                txtReasonName.Text = objPaymentLock.getReasonName(txtReasonCode.Text.Trim());
            }
        }

        private void txtMillPurNo_TextChanged(object sender, EventArgs e)
        {
            reset();
        }
        void reset()
        {
            txtDate.Text = string.Empty;
            txtGrowerName.Text = string.Empty;
            txtgrowerFather.Text = string.Empty;
            txtIndentNo.Text = string.Empty;
            txtNetWeight.Text = string.Empty;
            txtAmount.Text = string.Empty;
            txtReasonCode.Text = string.Empty;
            txtReasonName.Text = string.Empty;
            cbLock.Checked = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            reset();
            txtMillPurNo.Text = "";
            txtMillPurNo.Focus();
        }

        private void cbLock_CheckedChanged(object sender, EventArgs e)
        {
            if (cbLock.Checked)
            {
                txtReasonCode.Enabled = true;
                txtReasonCode.Text = "";
            }
            else
            {
                txtReasonCode.Enabled = false;
                txtReasonCode.Text = "";
            }
        }
    }
}
