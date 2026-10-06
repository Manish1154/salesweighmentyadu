
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes.comman;

namespace CaneDevelopment.Weighments
{
    public partial class CancelForm : SForm
    {
        public CancelForm()
        {
            InitializeComponent();
            
        }
        VibrantLib.Classes.Weighment.PurGross objGross = new VibrantLib.Classes.Weighment.PurGross();
        VibrantLib.Classes.Weighment.PurTokenCaneWt objPurTokenCaneWt = new VibrantLib.Classes.Weighment.PurTokenCaneWt();
        VibrantLib.Classes.Weighment.PurTare ObjTare = new VibrantLib.Classes.Weighment.PurTare();
        VibrantLib.Classes.Weighment.Cancel objCancel = new VibrantLib.Classes.Weighment.Cancel();
        private void CancelForm_Load(object sender, EventArgs e)
        {
            san_form1.start();
            btnCancel.Enabled = false;
        }
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtIndent.Text == "")
            {
                errorProvider1.SetError(txtIndent, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtVillCode.Text == "")
            {
                errorProvider1.SetError(txtIndent, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void txtIndent_Leave(object sender, EventArgs e)
        {
            Clear();
            if (txtIndent.Text.Trim().Length > 0)
            {
                BindData();
            }
        }
        string Mode = "";
        void Clear()
        {
            txtTokenNo.Text = "";
            txtVillCode.Text = "";
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtVarietyCode.Text = "";
            txtVarietyName.Text = "";
            CmbCaneCategory.Text = "";
            lblStatus.Text = "";
            txtGrosswt.Text = "";
            txtJoonaWeight.Text = "";
            txtFinalWeight.Text = "";
            txtTareWeight.Text = "";
            btnCancel.Enabled = false;
            Mode = "";
        }

        private void BindData()
        {
            if (objPurTokenCaneWt.getIndentStatus(txtIndent.Text.Trim()))
            {
                DataRow drToken = objPurTokenCaneWt.getDataRow(txtIndent.Text.Trim());
                DataRow drGross = objGross.getDataRow(txtIndent.Text.Trim());
                DataRow drMillPur = ObjTare.getDataRow(txtIndent.Text.Trim());
                if (drToken != null)
                {
                    txtTokenNo.Text = drToken["T_TokenNo"].ToString();
                    txtVillCode.Text = drToken["T_VillCode"].ToString();
                    txtVillName.Text = drToken["v_name"].ToString();
                    txtGrowerCode.Text = drToken["T_GrowerCode"].ToString();
                    txtGrowerName.Text = drToken["g_name"].ToString();
                    txtSoHo.Text = drToken["g_father"].ToString();
                    txtModeOfSupp.Text = drToken["T_ModSupp"].ToString();
                    txtSuppName.Text = drToken["md_name"].ToString();
                    txtVarietyCode.Text = drToken["T_Variety"].ToString();
                    txtVarietyName.Text = drToken["vr_name"].ToString();
                    CmbCaneCategory.Text = drToken["Name"].ToString();
                    dtpD.Text = drToken["T_Date1"].ToString();
                    lblStatus.Text = "Indent in Token";
                    btnCancel.Text = "Token Cancel";
                    btnCancel.Enabled = true;
                    Mode = "1";

                }
                else if (drGross != null)
                {
                    txtTokenNo.Text = drGross["G_TokenNo"].ToString();
                    txtVillCode.Text = drGross["G_VillCode"].ToString();
                    txtVillName.Text = drGross["v_name"].ToString();
                    txtGrowerCode.Text = drGross["G_GrowerCode"].ToString();
                    txtGrowerName.Text = drGross["g_name"].ToString();
                    txtSoHo.Text = drGross["g_father"].ToString();
                    txtModeOfSupp.Text = drGross["G_ModSupp"].ToString();
                    txtSuppName.Text = drGross["md_name"].ToString();
                    txtVarietyCode.Text = drGross["G_Variety"].ToString();
                    txtVarietyName.Text = drGross["vr_name"].ToString();
                    CmbCaneCategory.Text = drGross["Name"].ToString();
                    dtpD.Text = drGross["G_Date1"].ToString();
                    txtGrosswt.Text = drGross["G_GrossWt"].ToString();
                    lblStatus.Text = "Indent in Gross";
                    btnCancel.Text = "Gross Cancel";
                    btnCancel.Enabled = true;
                    Mode = "2";
                }
                else if (drMillPur != null)
                {
                    txtTokenNo.Text = drMillPur["M_TOK_NO"].ToString();
                    txtVillCode.Text = drMillPur["M_VILL"].ToString();
                    txtVillName.Text = drMillPur["v_name"].ToString();
                    txtGrowerCode.Text = drMillPur["M_GROW"].ToString();
                    txtGrowerName.Text = drMillPur["g_name"].ToString();
                    txtSoHo.Text = drMillPur["g_father"].ToString();
                    txtModeOfSupp.Text = drMillPur["M_MODE"].ToString();
                    txtSuppName.Text = drMillPur["md_name"].ToString();
                    txtVarietyCode.Text = drMillPur["M_VAR"].ToString();
                    txtVarietyName.Text = drMillPur["vr_name"].ToString();
                    CmbCaneCategory.Text = drMillPur["Name"].ToString();
                    dtpD.Text = drMillPur["M_DATE"].ToString();
                    txtGrosswt.Text = drMillPur["M_GROSS"].ToString();
                    txtTareWeight.Text = drMillPur["M_TARE"].ToString();
                    txtJoonaWeight.Text = drMillPur["M_JOONA"].ToString();
                    txtFinalWeight.Text = drMillPur["M_FinalWt"].ToString();
                    lblStatus.Text = "Indent in Tare";
                    btnCancel.Text = "Tare Cancel";
                    btnCancel.Enabled = true;
                    Mode = "3";
                }
                else
                {
                    MessageBox.Show("Indent No Not Valid");
                    btnCancel.Enabled = false;
                    txtIndent.Text = "";
                    txtIndent.Focus();
                }
            }
            else
            {
                MessageBox.Show("Indent No Not Valid");
                btnCancel.Enabled = false;
                txtIndent.Text = "";
                txtIndent.Focus();
            }
        }

        private void btnTokenCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void txtIndent_TextChanged(object sender, EventArgs e)
        {
            Clear();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {


            if (validate() && Mode.Trim().Length>0)
            {
                if (MessageBox.Show("Do You Want To Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (Mode == "1")
                    {
                        bool opration = objCancel.CancelToken(txtIndent.Text.Trim());
                        if(opration)
                        {
                        MessageBox.Show("Done");                        
                        }
                        else
                        {
                        MessageBox.Show("Error");
                        }
                    }
                    else if (Mode == "2")
                    {
                        bool opration = objCancel.CancelGross(txtIndent.Text.Trim());
                        if (opration)
                        {
                            MessageBox.Show("Done");
                        }
                        else
                        {
                            MessageBox.Show("Error");
                        }
                    }
                    else if (Mode == "3")
                    {
                        bool opration = objCancel.CancelTare(txtIndent.Text.Trim());
                        if (opration)
                        {
                            MessageBox.Show("Done");
                        }
                        else
                        {
                            MessageBox.Show("Error");
                        }
                    }

                    txtIndent.Text = "";
                    txtIndent.Focus();
                }
            }
        }
    }
}
