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
    public partial class ModeMaster : SForm
    {
        ModeMasterCla Mod = new  ModeMasterCla();  
        private string MoCode;
        public string OldMinGrosswt = "";
        public string OldMaxGrosswt = "";
        public string OldMinTrwt = "";
        public string OldMaxTrwt = "";
        public string OldMinnetwt = "";
        public string OldMaxnetwt = "";
        string FLAG = "";

        public ModeMaster()
        {
            InitializeComponent();  
        }

        public ModeMaster(string a)
        {
            // TODO: Complete member initialization
            InitializeComponent();  
            this.MoCode = a;  
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;  
            if (txtModeCode.Text == "")
            {
                errorProvider1.SetError(txtModeCode, "Cannot Be Blank");  
                isvalidate = false;  
            }
            if (txtModeName.Text == "")
            {
                errorProvider1.SetError(txtModeName, "Cannot Be Blank");  
                isvalidate = false;  
            }
            if (txtmingrwt.Text == "")
            {
                errorProvider1.SetError(txtmingrwt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtmaxgrwt.Text == "")
            {
                errorProvider1.SetError(txtmaxgrwt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtmintarewt.Text == "")
            {
                errorProvider1.SetError(txtmintarewt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtmaxtarewt.Text == "")
            {
                errorProvider1.SetError(txtmaxtarewt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtminnetwt.Text == "")
            {
                errorProvider1.SetError(txtminnetwt, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtmaxnetwt.Text == "")
            {
                errorProvider1.SetError(txtmaxnetwt, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;  
        }      
        private void ModeMaster_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
            
            userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button1);
            Mod.TableName = "Mode";  
            DataRow dr = null;  
            if (MoCode != null)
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
                //    txtOldMinGrosswt.Text = dr["md_min_Gr"].ToString();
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

        private void txtModeCode_TextChanged(object sender, EventArgs e)
        {           
            if (txtModeCode.Text == "")
            {
                Reset();
            }
        }

        public void Reset()
        {
            txtModeCode.Text = "";
            txtModeCode.Text = "";
            txtModeName.Text = "";
            txtmingrwt.Text = "";
            txtmaxgrwt.Text = "";
            txtmintarewt.Text = "";
            txtmaxtarewt.Text = "";
            txtminnetwt.Text = "";
            txtmaxnetwt.Text = "";
            txtModeCode.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                bool data= Mod.UpdateMode(txtModeCode.Text.Trim(), txtModeName.Text.Trim(), txtmingrwt.Text.Trim(), txtmaxgrwt.Text.Trim(), txtmintarewt.Text.Trim(), txtmaxtarewt.Text.Trim(), txtminnetwt.Text.Trim(),txtmaxnetwt.Text.Trim());
                if (data==true)
                {
                    if (OldMinGrosswt != txtmingrwt.Text.Trim())
                    {
                        FLAG = "ModeMinGrosswt";
                        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMinGrosswt.Trim(), txtmingrwt.Text.Trim());
                    }
                    if (OldMaxGrosswt != txtmaxgrwt.Text)
                    {
                        FLAG = "ModeMaxGrosswt";
                        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMaxGrosswt.Trim(), txtmaxgrwt.Text.Trim());
                    }
                    if (OldMinTrwt.Trim() != txtmintarewt.Text.Trim())
                    {
                        FLAG = "ModeMinTareWt";
                        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMinTrwt.Trim(), txtmintarewt.Text.Trim());
                    }
                    if (OldMaxTrwt.Trim() != txtmaxtarewt.Text.Trim())
                    {
                        FLAG = "ModeMaxTareWt";
                        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMaxTrwt.Trim(), txtmaxtarewt.Text.Trim());
                    }
                    if (OldMinnetwt.Trim() != txtminnetwt.Text.Trim())
                    {
                        FLAG = "ModeMinNetWt";
                        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMinnetwt.Trim(), txtminnetwt.Text.Trim());
                    }
                    if (OldMaxnetwt.Trim() != txtmaxnetwt.Text.Trim())
                    {
                        FLAG = "ModeMaxNetWt";
                        bool ins = Mod.InsertVibLog(txtModeCode.Text, "0", "Vib_Modes", FLAG, OldMaxnetwt.Trim(), txtmaxnetwt.Text.Trim());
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
              DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("Select Md_Code,Md_Name from VIB_MODES",Constr.constr);
              helpdialog hvr = new helpdialog(dt, txtModeCode, 1);
              hvr.ShowDialog();
          }
         
        private void txtModeCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                CenterCodeHelp();
            }
        }

        private void txtModeCode_Leave(object sender, EventArgs e)
        {
            txtModeName.Text = "";
            if (txtModeCode.Text.Trim().Length > 0)
            {
                DataRow Set = Mod.getModeName(txtModeCode.Text.Trim());
                if (Set != null && Set.Table.Rows.Count > 0)
                {
                    txtModeCode.Text = Set["Md_Code"].ToString();
                    txtModeName.Text = Set["Md_Name"].ToString();
                    txtmingrwt.Text = Set["MD_MIN_GR"].ToString();
                    OldMinGrosswt = Set["MD_MIN_GR"].ToString();
                    txtmaxgrwt.Text = Set["MD_MAX_GROSS"].ToString();
                    OldMaxGrosswt = Set["MD_MAX_GROSS"].ToString();
                    txtmintarewt.Text = Set["MD_MIN_TARE"].ToString();
                    OldMinTrwt = Set["MD_MIN_TARE"].ToString();
                    txtmaxtarewt.Text = Set["MD_MAX_TARE_LIMIT"].ToString();
                    OldMaxTrwt = Set["MD_MAX_TARE_LIMIT"].ToString();
                    txtminnetwt.Text = Set["Md_Min_Nt"].ToString();
                    OldMinnetwt = Set["Md_Min_Nt"].ToString();
                    txtmaxnetwt.Text = Set["Md_Max_Nt"].ToString();
                    OldMaxnetwt = Set["Md_Max_Nt"].ToString();
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                    Reset();
                }
            }
        }
    }
}
