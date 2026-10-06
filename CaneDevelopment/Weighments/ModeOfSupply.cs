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

namespace CaneDevelopment.Master
{
    public partial class ModeOfSupply : Form
    {
         VibrantLib.Classes.ModeOfSupply Mod = new  VibrantLib.Classes.ModeOfSupply();  
        private string MoCode;  

        public ModeOfSupply()
        {
            InitializeComponent();  
        }

        public ModeOfSupply(string a)
        {
            // TODO: Complete member initialization
            InitializeComponent();  
            this.MoCode = a;  
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;  
            if (txtCode.Text == "")
            {
                errorProvider1.SetError(txtCode, "Cannot Be Blank");  
                isvalidate = false;  
            }
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "Cannot Be Blank");  
                isvalidate = false;  
            }

            return isvalidate;  
        }
        private void button1_Click(object sender, EventArgs e)
        {
           
            if (validate())
            {

                if (MoCode == null && userActions1.IsSaveAllowed())
                {
                    Mod.Start(txtCode.Text.Trim(), txtName.Text.Trim(), txtHinName.Text.Trim(), txtDiscri.Text.Trim(),txtStdWeight.Text.Trim(),txtCartPurchy.Text.Trim(),txtMinSupWeight.Text.Trim(),txtMaxGrossWeight.Text.Trim(),txtMinGrossWT.Text.Trim(),txtMinTareWt.Text.Trim()); 
                    if (Mod.insert())
                    {
                        MessageBox.Show("Added Successfully");  
                        new DoBlank(this);  
                    }
                }
                else if (userActions1.IsUpdateAllowed())
                {
                    Mod.Start(txtCode.Text.Trim(), txtName.Text.Trim(), txtHinName.Text.Trim(), txtDiscri.Text.Trim(), txtStdWeight.Text.Trim(), txtCartPurchy.Text.Trim(), txtMinSupWeight.Text.Trim(), txtMaxGrossWeight.Text.Trim(), txtMinGrossWT.Text.Trim(), txtMinTareWt.Text.Trim(), true); 
                    if (Mod.update())
                    {
                        MessageBox.Show("Updated Successfully");  
                        this.Close();  
                    }

                }
            }
        }

        private void ModeOfSupply_Load(object sender, EventArgs e)
        {
            try{
                san_form1.start();
            
            userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button1);
            Mod.TableName = "Mode";  
            DataRow dr = null;  
            if (MoCode != null)
            {
                txtCode.Enabled = false;  
                dr = Mod.selectModeSupplyById(MoCode);  
                    txtCode.Text = dr["md_code"].ToString().Trim();  
                    txtName.Text = dr["md_name"].ToString().Trim();  
                    txtHinName.Text = dr["md_hname"].ToString().Trim();  
                    txtDiscri.Text = dr["md_Discription"].ToString().Trim();                    
                    txtStdWeight.Text = dr["md_qty"].ToString().Trim();
                    txtCartPurchy.Text = dr["md_no_pu"].ToString().Trim();
                    txtMinSupWeight.Text = dr["md_minqty"].ToString().Trim();
                    txtMinGrossWT.Text = dr["md_min_Gr"].ToString();
                    txtMaxGrossWeight.Text = dr["md_maxqty"].ToString().Trim();
                    txtMinTareWt.Text = dr["md_min_tr"].ToString();

            }
            }
            catch (Exception ex) { }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           if (MoCode != null)
            {
                Mod.deleteby(MoCode);  
                if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (Mod.Delete())
                    {
                        MessageBox.Show("Deleted Successfully");  
                        this.Close();  
                    }
                }
            }
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            txtName.Text = "";
            if (txtCode.Text.Trim().Length > 0)
            {
                txtName.Text = Mod.getModeName(txtCode.Text.Trim());
            }
        }

        private void txtCode_Leave(object sender, EventArgs e)
        {
            if (txtName.Text.Trim().Length > 0)
            {
                MessageBox.Show("This Id is already Exists");
                txtCode.Focus();
            }
        }

        private void txtMinSupWeight_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void ModeOfSupply_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
