using sql_san;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.utility;

namespace CaneDevelopment.Weighments
{
    public partial class PurchyModification : SForm
    {
        VibrantLib.Classes.Activity.PurchyModification objPurchyModification = new VibrantLib.Classes.Activity.PurchyModification();
        public PurchyModification()
        {
            InitializeComponent();
        }
        string Vill = "", Grow = "", Mode = "", Categ = "", caneType = "", Alt = "";
        DateTime OldDt = new DateTime();
        private void PurchyModification_Load(object sender, EventArgs e)
        {
            san_form1.start();
            
        }

        private void p_main_Paint(object sender, PaintEventArgs e)
        {

        }
        public string pcateg { get; set; }

        private void txtIndent_Leave(object sender, EventArgs e)
        {
            if (txtIndent.Text.Trim().Length > 0)
            {
                BindData();
                pcateg = CmbCaneCategory.SelectedIndex.ToString();

            }
        }

        private void BindData()
        {
            try
            {

          
            DataRow dr = objPurchyModification.getIndentData(txtIndent.Text.Trim());
            if (dr != null)
            {
                int categ;
                txtVillCode.Text = dr["v_code"].ToString();
                txtVillName.Text = dr["v_name"].ToString();
                txtGrowerCode.Text = dr["g_code"].ToString();
                txtGrowerName.Text = dr["g_name"].ToString();
                txtSoHo.Text = dr["g_father"].ToString();
                txtModeOfSupp.Text = dr["is_mode"].ToString();
                Alt = dr["c_code"].ToString();
                txtIssuedAltCode.Text = dr["c_code"].ToString();
                txtIssuedAltName.Text = dr["c_name"].ToString();
                Mode = dr["is_mode"].ToString();
                txtSuppName.Text = dr["md_name"].ToString();
                int.TryParse(dr["is_categ"].ToString(), out categ);
                Categ = (categ / 10).ToString();
                caneType = (categ % 10).ToString();
                if ((categ / 10) == 1)
                {
                    CmbCaneCategory.SelectedIndex = 0;
                }
                else if ((categ / 10) == 2)
                {
                    CmbCaneCategory.SelectedIndex = 1;
                }
                else if ((categ / 10) == 3)
                {
                    CmbCaneCategory.SelectedIndex = 2;
                }

                string sysdateformat = utility.GetSystemDateFormat();
                DateTime dt = DateTime.Parse(dr["IS_DS_DT"].ToString());
                dtpD.MinDate = dt;
                dtpD.Value = dt;
                OldDt = dt;
                Vill = dr["v_code"].ToString();
                Grow = dr["g_code"].ToString();
                int Count = objPurchyModification.getNoOFModeUpdate(txtIndent.Text.Trim());
                lblCount.Text = "Mode Change Count=" + Count.ToString();
                if (Count < 2)
                {
                    lblCount.ForeColor = Color.Green;
                }
                else
                {
                    lblCount.ForeColor = Color.Red;
                }
                DataRow drGrowerMode = objPurchyModification.GetGrowerMode(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim());
                if (drGrowerMode != null)
                {
                    txtGrowMode.Text = drGrowerMode["md_code"].ToString();
                    txtGrowModeName.Text = drGrowerMode["md_name"].ToString();
                }
                DataRow drAlcentre = objPurchyModification.GetAltCentre(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim());
                if (drAlcentre != null)
                {
                    txtGrowerAltCode.Text = drAlcentre["c_code"].ToString();
                    txtGrowerAltName.Text = drAlcentre["c_name"].ToString();
                }
            }
            else
            {
                MessageBox.Show("Indent Is Invalid");
                txtIndent.Text = "";
                txtIndent.Focus();
            }
            }
            catch (Exception ex) {  }

        }

        private void txtIndent_TextChanged(object sender, EventArgs e)
        {
            Reset();
        }
        void Reset()
        {
            txtVillCode.Text = "";
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            txtModeOfSupp.Text = "";
            txtSuppName.Text = "";
            txtGrowMode.Text = "";
            txtGrowModeName.Text = "";
            dtpD.Text = "";
            pcateg = null;
            CmbCaneCategory.SelectedIndex = -1;
            lblCount.Text = "";
            txtIssuedAltCode.Text = "";
            txtIssuedAltName.Text = "";
            txtGrowerAltCode.Text = "";
            txtGrowerAltName.Text = "";
            
        }

        private void txtVillCode_TextChanged(object sender, EventArgs e)
        {
            txtVillName.Text = "";
            txtGrowerCode.Text = "";
            txtGrowerName.Text = "";
            if (txtVillCode.Text.Trim().Length > 0)
            {
                txtVillName.Text = objPurchyModification.getVillageName(txtVillCode.Text.Trim());
            }
        }

        private void txtGrowerCode_TextChanged(object sender, EventArgs e)
        {
            txtGrowerName.Text = "";
            txtSoHo.Text = "";
            if (txtVillCode.Text.Trim().Length > 0 && txtGrowerCode.Text.Trim().Length > 0)
            {
                txtGrowerName.Text = objPurchyModification.getGrowerName(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim());
                txtSoHo.Text = objPurchyModification.getGrowerFatherName(txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim());
            }
        }

        private void txtModeOfSupp_TextChanged(object sender, EventArgs e)
        {
            txtSuppName.Text = "";
            if (txtModeOfSupp.Text.Trim().Length > 0)
            {
                txtSuppName.Text = objPurchyModification.getMode(txtModeOfSupp.Text.Trim());
            }
        }

        private void txtModeOfSupp_Click(object sender, EventArgs e)
        {

            TextBox t = (TextBox)sender;
            t.SelectAll();

        }



        private bool checkforvillgrochange()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtIndent.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndent, "Please Enter Indent");
            }
            if (txtVillCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtVillCode, "Please Enter Code");
            }
            if (txtVillName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtVillCode, "Please Enter valid Code");
            }
            if (txtGrowerCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtGrowerCode, "Please Enter Code");
            }
            if (txtGrowerName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtGrowerCode, "Please Enter valid Code");
            }
            return isvalid;

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
           try{
               if (checkforvillgrochange())
            {
                if (txtVillCode.Text.Trim() != Vill || txtGrowerCode.Text.Trim() != Grow)
                {
                    if (MessageBox.Show("Do You Want Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        bool isUpdate = objPurchyModification.UpdateVillGrow(txtIndent.Text.Trim(), txtVillCode.Text.Trim(), txtGrowerCode.Text.Trim(), Vill, Grow);
                        if (isUpdate)
                        {
                            MessageBox.Show("Updated");
                            Reset();
                            txtIndent.Focus();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Nothing To Update");
                }
            }
           }
           catch (Exception ex) {}

        }

        private void button2_Click(object sender, EventArgs e)
        {
           try{
               if (checkforMode())
            {
                
                    if (MessageBox.Show("Do You Want Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        int Count = objPurchyModification.getNoOFModeUpdate(txtIndent.Text.Trim());
                        //if (Count < 2)
                        //{
                            bool isUpdate = objPurchyModification.UpdateMode(txtIndent.Text.Trim(), Mode, txtModeOfSupp.Text.Trim(), Vill, Grow);
                            if (isUpdate)
                            {
                                MessageBox.Show("Updated");
                                txtIndent.Text = "";
                                txtIndent.Focus();
                            }
                        //}
                        //else
                        //{
                        //    MessageBox.Show("No. Of Mode Update of This Grower is Exceeded");
                        //    txtIndent.Text = "";
                        //    txtIndent.Focus();
                        //}
                    }
                
            }
           }
           catch (Exception ex) {}

        }

        private bool checkforMode()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtIndent.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndent, "Please Enter Indent");
            }
            if (txtModeOfSupp.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtModeOfSupp, "Please Enter Code");
            }
            if (txtSuppName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtModeOfSupp, "Please Enter valid Code");
            }
            return isvalid;
        }

        private void button3_Click(object sender, EventArgs e)
        {
           try{
               if (checkforCateg())
            {
                if (Convert.ToInt32( pcateg) < CmbCaneCategory.SelectedIndex)
                {
                    if ((CmbCaneCategory.SelectedIndex + 1).ToString() != Categ)
                    {
                        if (MessageBox.Show("Do You Want Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            bool isUpdate = objPurchyModification.UpdateCateg(txtIndent.Text.Trim(), Categ, (CmbCaneCategory.SelectedIndex + 1).ToString().Trim(), caneType);
                            if (isUpdate)
                            {
                                MessageBox.Show("Updated");
                                txtIndent.Text = "";
                                txtIndent.Focus();
                            }
                        }
                    }

                    else
                    {
                        MessageBox.Show("Nothing To Update");
                    }
                }
                else
                {
                    MessageBox.Show("General To Early Not Allowed");
                }
            }
           }
           catch (Exception ex) { }

        }

        private bool checkforCateg()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtIndent.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndent, "Please Enter Indent");
            }
            if (CmbCaneCategory.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtModeOfSupp, "Please Select Categ");
            }
            return isvalid;
        }

        private void button4_Click(object sender, EventArgs e)
        {
           try{
               if (checkforDate())
            {
                if (OldDt.Date != dtpD.Value.Date)
                {
                    if (MessageBox.Show("Do You Want Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                    {
                        bool isUpdate = objPurchyModification.UpdateDate(txtIndent.Text.Trim(), OldDt, dtpD.Value);
                        if (isUpdate)
                        {
                            MessageBox.Show("Updated");
                            txtIndent.Text = "";
                            txtIndent.Focus();
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Nothing To Update");
                }
            }
           }
           catch (Exception ex) { }

        }

        private bool checkforDate()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtIndent.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndent, "Please Enter Indent");
            }
            if (txtVillName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndent, "Please Enter Valid Indent");
            }
            return isvalid;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAltUpdate_Click(object sender, EventArgs e)
        {
            try{
                if (checkforAlt())
            {                
                    string gate = objPurchyModification.getGate();
                    if (gate != txtIssuedAltCode.Text.Trim())
                    {
                        if (MessageBox.Show("Do You Want Proceed ?", "Opration Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            bool isUpdate = objPurchyModification.UpdateAltCentre(txtIndent.Text.Trim(), Alt, txtIssuedAltCode.Text.Trim(), Vill, Grow);
                            if (isUpdate)
                            {
                                MessageBox.Show("Updated");
                                txtIndent.Text = "";
                                txtIndent.Focus();
                            }
                            else
                            {
                                MessageBox.Show("Error");
                                txtIndent.Text = "";
                                txtIndent.Focus();
                            }

                        }
                        else
                        {
                            MessageBox.Show("Nothing To Update");
                        }
                    }
                    else
                    {
                        MessageBox.Show("Gate Update Not Allow");
                        txtIndent.Text = "";
                        txtIndent.Focus();
                    }
                    
                
            }
            }
            catch (Exception ex) { }

        }

        private bool checkforAlt()
        {
            errorProvider1.Clear();
            bool isvalid = true;
            if (txtIndent.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIndent, "Please Enter Indent");
            }
            if (txtIssuedAltCode.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIssuedAltCode, "Please Enter Code");
            }
            if (txtIssuedAltName.Text.Trim().Length < 1)
            {
                isvalid = false;
                errorProvider1.SetError(txtIssuedAltCode, "Please Enter Code");
            }
            return isvalid;
        }
       
        private void txtIssuedAltCode_TextChanged(object sender, EventArgs e)
        {
            txtIssuedAltName.Text = "";
            if (txtIssuedAltCode.Text.Trim().Length > 0)
            {
                txtIssuedAltName.Text = objPurchyModification.getCentreName(txtIssuedAltCode.Text.Trim());
            }
        }

        private void CmbCaneCategory_SelectedIndexChanged(object sender, EventArgs e)

        {
           try{
               if (pcateg != null)
            {
                int ppcateg = Convert.ToInt32(pcateg);
                if (Convert.ToInt32(pcateg) > CmbCaneCategory.SelectedIndex)
                {
                    MessageBox.Show("Lower To Higher Not Allowed");
                    CmbCaneCategory.SelectedIndex = ppcateg;

                }
            }
           }
           catch (Exception ex) {}

        }

        private void PurchyModification_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
