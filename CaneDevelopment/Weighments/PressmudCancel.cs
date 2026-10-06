using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighments
{
    public partial class PressmudCancel : SForm
    {

        VibrantLib.Classes.Pressmud_Data objPressmud = new VibrantLib.Classes.Pressmud_Data();        
        public PressmudCancel()
        {
            InitializeComponent();
        }
        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            san_form1.start();
        }
        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            txtVill.Text = "";
            txtVill.Focus();
        }
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtVill.Text == "")
            {
                errorProvider1.SetError(txtVill, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillName.Text == "")
            {
                errorProvider1.SetError(txtVill, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGroCode.Text == "")
            {
                errorProvider1.SetError(txtGroCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtGroName.Text == "")
            {
                errorProvider1.SetError(txtGroCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtBookQty.Text == "")
            {
                errorProvider1.SetError(txtBookQty, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtMobile.Text.Trim().Length != 10)
            {
                errorProvider1.SetError(txtMobile, "Mobile Should be 10 Digit");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {
                    try
                    {
                        if (MessageBox.Show("Do You Want Cancel ?", "Cancel Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                        {
                            if (objPressmud.CancelToken(GWControl.SEASON, txtToken.Text, Constr.currentuser))
                            {
                                MessageBox.Show("Press Mud Token Cancel Successfully");
                                txtToken.Text = "";
                                txtToken.Focus();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString());
                    }
                }

            }
            catch (Exception ex) { }
        }

        private void Reset()
        {
            txtIfsc.Text = "";
            txtGroFather.Text = "";
            txtBankName.Text = "";
            txtGroName.Text = "";
            txtBankCode.Text = "";
            txtAdharno.Text = "";
            txtCla.Text = "";
            txtSuplly.Text = "";
            txtBookQty.Text = "";
            txtMobile.Text = "";
            txtBQuota.Text = "";
            txtBankAccount.Text = "";
            txtSoc.Text = "";
            txtGrowerMobile.Text = "";
            txtSurveyArea.Text = "";
            txtVill.Text = "";
            txtVillName.Text = "";
            txtGroCode.Text = "";
            txtDelDate.Text = "";
            txtStatus.Text = "";
            CmbTokenType.SelectedIndex = -1;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
       
        private void txtToken_TextChanged(object sender, EventArgs e)
        {
            Reset();
        }

        private void txtToken_Leave(object sender, EventArgs e)
        {
            if (txtToken.Text.Trim().Length > 0 )
            {
                DataRow drData = objPressmud.getTokenDataForDel(txtToken.Text.Trim(),GWControl.SEASON);
                if (drData != null)
                {

                    txtVill.Text = drData["v_code"].ToString();
                    txtVillName.Text = drData["v_name"].ToString();
                    txtGroCode.Text = drData["g_code"].ToString();
                    txtGroName.Text = drData["g_name"].ToString();
                    txtGroFather.Text = drData["g_father"].ToString();
                    txtGrowerMobile.Text = drData["g_phonno"].ToString();
                    txtBankCode.Text = drData["g_bankcd"].ToString();
                    txtBankName.Text = drData["bnk_name"].ToString();
                    txtIfsc.Text = drData["bnk_ifsc"].ToString();
                    txtCla.Text = Convert.ToDecimal(drData["g_tarea"].ToString()).ToString("0.000");
                    txtBankAccount.Text = drData["g_bankac"].ToString();
                    txtAdharno.Text = drData["g_adhar"].ToString();
                    txtSoc.Text = drData["so_name"].ToString();
                    txtBQuota.Text = drData["g_bquota"].ToString();
                    txtMobile.Text = drData["pd_mobileno"].ToString();
                    txtBookQty.Text = drData["pd_pm_qty"].ToString();
                    txtDelDate.Text = drData["deldate"].ToString();
                    CmbTokenType.SelectedIndex=Convert.ToInt32(drData["PD_TOK_TYPE"].ToString());
                    txtSuplly.Text = objPressmud.getPurchaseData(txtVill.Text.Trim(), txtGroCode.Text.Trim());
                    txtSurveyArea.Text = Convert.ToDecimal(objPressmud.getSurveyArea(txtVill.Text.Trim(), txtGroCode.Text.Trim())).ToString("0.000");
                    string Status = drData["pd_status"].ToString();
                    txtStatus.Text = Status + "/" + drData["PD_STATUS_DESC"].ToString();
                    if (Status == "6")
                    {
                        MessageBox.Show("TOKEN ALREADY CANCELED");
                        txtToken.Text = "";
                        txtToken.Focus();
                    }
                    else if (Status == "2")
                    {
                        MessageBox.Show("THIS TOKEN ALREADY IN PLANT");
                        txtToken.Text = "";
                        txtToken.Focus();
                    }
                    else if (Status == "3")
                    {
                        MessageBox.Show("THIS TOKEN ALREADY AT LOADING POINT");
                        txtToken.Text = "";
                        txtToken.Focus();
                    }
                    else if (Status == "5")
                    {
                        MessageBox.Show("THIS TOKEN ALREADY LIFTED");
                        txtToken.Text = "";
                        txtToken.Focus();
                    }
                    else if (Status != "1")
                    {
                        MessageBox.Show("UNDEFINED STATUS");
                        txtToken.Text = "";
                        txtToken.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid Token");
                    txtToken.Text = "";
                    txtToken.Focus();
                }

            }
        }
    }
}
