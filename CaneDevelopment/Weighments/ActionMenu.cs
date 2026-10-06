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
    public partial class ActionMenu : SForm
    {
        VibrantLib.Classes.ClActionMenu aparam = new VibrantLib.Classes.ClActionMenu();
        string controlid = null;
        Int64 oldValue;
        public ActionMenu()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            {

                txtconid.TextAlign = HorizontalAlignment.Left;
                txtName.TextAlign = HorizontalAlignment.Left;                
                try
                {
                    san_form1.start();                       
                    LoadGrid();
                }
                catch (Exception ex) { }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            txtconid.Enabled = true;
            controlid = null;
            txtconid.Focus();
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtconid.Text == "")
            {
                errorProvider1.SetError(txtconid, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtDescription.Text == "")
            {
                errorProvider1.SetError(txtDescription, "Cannot Be Blank");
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
                    if (controlid == null)
                    {
                        if (aparam.InsertControl(txtconid.Text.Trim(), txtName.Text.Trim(), txtDescription.Text.Trim(), (cbStatus.Checked ? "1" : "0"))) 
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();
                            LoadGrid();                           
                            txtconid.Focus();
                            controlid = null;
                        }
                    }
                    else
                    {
                                      
                        if (aparam.UpdateControl(txtconid.Text.Trim(), txtName.Text.Trim(), txtDescription.Text.Trim(), (cbStatus.Checked ? "1" : "0")))
                        {                        
                            MessageBox.Show("Update Successfully");
                            txtconid.Enabled = true;
                            Reset();
                            txtconid.Focus();
                            LoadGrid();                           
                        }
                        
                    }
                }

            }
            catch (Exception ex) { }
        }
        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = aparam.Getdata().Tables[0];
                gv_dispaly.Columns["Am_Code"].HeaderText = "Code";
                gv_dispaly.Columns["am_Name"].HeaderText = "Menu Name";
                gv_dispaly.Columns["am_Name"].Width = 300;
                gv_dispaly.Columns["am_desc"].HeaderText = "Description";
                gv_dispaly.Columns["am_desc"].Width = 200;
            }
            catch (Exception ex) { }
        }
        private void Reset()
        {
            txtconid.Text = "";
            txtName.Text = "";
            txtDescription.Text = "";
            cbStatus.Checked = false;
        }


        private void LoadData(string controlid)
        {
            try
            {
                DataRow dr = aparam.getDataRow(controlid);
                if (dr != null)
                {
                    txtconid.Text = dr["AM_CODE"].ToString();
                    txtName.Text = dr["AM_NAME"].ToString().Trim();
                    txtDescription.Text = dr["AM_DESC"].ToString();
                    cbStatus.Checked = dr["AM_STATUS"].ToString() == "1";
                    txtconid.Enabled = false;
                }
            }
            catch (Exception ex) { }
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    controlid = row.Cells["AM_CODE"].Value.ToString();
                    LoadData(controlid);
                }
            }
            catch (Exception ex) { }
        }

        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtconid.Text.Trim().Length > 0)
            {
                string str;
                str = aparam.Getconrolid(txtconid.Text);
                if (txtconid.Text == str)
                {
                    if (MessageBox.Show("This Control ID Is Already Exists") == DialogResult.OK)
                    {
                        txtconid.Text = "";
                    }
                    txtconid.Focus();
                }

            }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
