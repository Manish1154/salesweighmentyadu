using sql_san;  
using System;  
using System.Collections.Generic;  
using System.ComponentModel;  
using System.Data;  
using System.Data.SqlClient;  
using System.Drawing;  
using System.Linq;  
using System.Text;  
using System.Windows.Forms;using VibrantLib;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Master
{
    public partial class CentreMaster : SForm
    {
        CentreMasterCla Cnt = new CentreMasterCla();  
        private string CCode="";
        public string OLdC_Name = "";
        public int OldisGateallow;
        public string OldFreePurhydate = "";
        string FLAG = "";

        public CentreMaster()
        {
            InitializeComponent();  
        }
        public CentreMaster(string a)
        {
            // TODO: Complete member initialization
            InitializeComponent();  
            this.CCode = a;  
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;  
            if (txtCentreCode.Text == "")
            {
                errorProvider1.SetError(txtCentreCode, "Cannot Be Blank");  
                isvalidate = false;  
            }
            if (txtCentName.Text == "")
            {
                errorProvider1.SetError(txtCentName, "Cannot Be Blank");  
                isvalidate = false;  
            }           
            return isvalidate;  
        }      
        private void CentreMaster_Load(object sender, EventArgs e)
        {
            try{
                san_form1.start();            
            userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button1);
            Cnt.TableName = "Centre";  
            DataRow dr = null;  
            if (CCode != null)
            {
                //txtModeCode.Enabled = false;  
                //dr = Mod.selectModeSupplyById(MoCode);  
                //    txtModeCode.Text = dr["md_code"].ToString().Trim();  
                //    txtModeName.Text = dr["md_name"].ToString().Trim();  
                //    txtHinName.Text = dr["md_hname"].ToString().Trim();  
                //    txtDiscri.Text = dr["md_Discription"].ToString().Trim();                    
                //    txtStdWeight.Text = dr["md_qty"].ToString().Trim();
                //    txtCartPurchy.Text = dr["md_no_pu"].ToString().Trim();
                //    txtMinSupWeight.Text = dr["md_minqty"].ToString().Trim();
                //    txtMinGrossWT.Text = dr["md_min_Gr"].ToString();
                //    txtMaxGrossWeight.Text = dr["md_maxqty"].ToString().Trim();
                //    txtMinTareWt.Text = dr["md_min_tr"].ToString();
            }
            }
            catch (Exception ex) { }
        }

        private void txtMinSupWeight_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void ModeOfSupply_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }    
        public void Reset()
        {
            txtCentreCode.Text = "";
            txtCentName.Text = "";
            chkgateallow.Checked = false;
            dtofreepurchydate.Text = DateTime.Now.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                int Isgateallow;
                if (chkgateallow.Checked==true)
                {
                    Isgateallow = 1;
                }
                else
                {
                    Isgateallow = 0;
                }
                bool data = Cnt.UpdateCentre(txtCentreCode.Text.Trim(), txtCentName.Text.Trim(), Isgateallow.ToString(),dtofreepurchydate.Value.ToString());
                if (data == true)
                {
                    if (OLdC_Name != txtCentName.Text.Trim())
                    {
                        Cnt.InsertVibLog(txtCentreCode.Text.Trim(), "0", "Centre", "CentreName", OLdC_Name, txtCentName.Text.Trim());
                    }
                    if (OldisGateallow != Isgateallow)
                    {
                        FLAG = "ISGateAllow";
                        bool ins = Cnt.InsertVibLog(txtCentreCode.Text.Trim(), "0", "Centre", FLAG, OldisGateallow.ToString(), Isgateallow.ToString());
                    }
                    if (OldFreePurhydate != dtofreepurchydate.Value.ToString())
                    {
                        FLAG = "FreePurchyDateChange";
                        bool ins = Cnt.InsertVibLog(txtCentreCode.Text.Trim(), "0", "Centre", FLAG, OldFreePurhydate, dtofreepurchydate.Value.ToString());
                    }
                    MessageBox.Show("Updated Successfully");
                    Reset();
                }
                else
                {
                    MessageBox.Show("Not Updated");
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        void CenterCodeHelp()
        {
            DataTable dt = OracleDb.get_Table("Select C_Code,C_Name from VIB_Centre",Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtCentreCode, 1);
            hvr.ShowDialog();
        }

        private void txtCentreCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                CenterCodeHelp();
            }
        }
        private void txtCentreCode_Leave(object sender, EventArgs e)
        {
            int IsGateAllow;
            txtCentName.Text = "";
            if (txtCentreCode.Text.Trim().Length > 0)
            {
                DataRow Set = Cnt.getCentreName(txtCentreCode.Text.Trim());
                if (Set != null && Set.Table.Rows.Count > 0)
                {
                    txtCentName.Text = Set["C_Name"].ToString();
                    OLdC_Name = Set["C_Name"].ToString();
                    dtofreepurchydate.Text = Set["C_Free_Dt"].ToString();
                    OldFreePurhydate = Set["C_Free_Dt"].ToString();
                    int.TryParse(Set["C_Wmnt_Gate"].ToString(), out IsGateAllow);
                    int.TryParse(Set["C_Wmnt_Gate"].ToString(), out OldisGateallow);
                    if (IsGateAllow == 1)
                    {
                        chkgateallow.Checked = true;
                    }
                    else
                    {
                        chkgateallow.Checked = false;
                    }
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                }
            }          
        }

        private void txtCentreCode_TextChanged(object sender, EventArgs e)
        {
            if (txtCentreCode.Text == "")
            {
                txtCentreCode.Text = "";
                txtCentName.Text = "";
                chkgateallow.Checked = false;
                dtofreepurchydate.Text = DateTime.Now.ToString();
            }

        }
    }
}
