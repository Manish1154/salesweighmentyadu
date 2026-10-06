using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class VendorMaster : SForm
    {
        ClActionMenu AMenu = new ClActionMenu();
        ToolStripMenuItem menuitem;
        VibrantLib.Classes.OtherItemMst aparam = new VibrantLib.Classes.OtherItemMst();
        string controlid = null;
        int ISModify, ISDelete;
        public VendorMaster(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            txtCode.TextAlign = HorizontalAlignment.Left;
            txtName.TextAlign = HorizontalAlignment.Left;
          
            try
            {
                string MenuItem = menuitem.Name;
                AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                

                san_form1.start();                              
                LoadGrid("");
            }
            catch (Exception ex) { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            txtCode.Enabled = true;
            controlid = null;
            CbExcisableType.SelectedIndex = -1;
            txtCode.Focus();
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
                errorProvider1.SetError(txtCode, "Cannot Be Blank");
                isvalidate = false;
            }
            
            if (CbExcisableType.SelectedIndex < 0)
            {
                errorProvider1.SetError(CbExcisableType, "Cannot Be Blank");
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
                        if (aparam.InsertVendor(txtCode.Text, txtName.Text,(CbExcisableType.SelectedIndex+1).ToString()))
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();
                            LoadGrid("");
                            txtCode.Focus();
                            controlid = null;
                        }
                    }
                    else
                    {
                        if (ISModify != 1 && Constr.currentuser.ToLower().Trim() != "su")
                        {
                            MessageBox.Show("Not Allow");
                            return;
                        }
                        UpdateLog ulog = new UpdateLog();
                        string Query1 = "select * from VIB_OTH_VENDOR where VD_CODE='" + txtCode.Text+"'";
                        DataTable OldData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                        if (aparam.UpdateVendor(txtCode.Text, txtName.Text, (CbExcisableType.SelectedIndex + 1).ToString()))
                        {
                            Query1 = "select * from VIB_OTH_VENDOR where VD_CODE='" + txtCode.Text + "'";
                            DataTable NewData = VibrantLib.Classes.oracle.OracleDb.get_Dataset(Query1, Constr.constr).Tables[0];
                            if (NewData != null)
                            {
                                ulog.UpdateLogData("0", OldData, NewData, "VIB_OTH_VENDOR", "Update", Constr.currentuser, "VD_CODE");
                            }
                            MessageBox.Show("Update Successfully");
                            txtCode.Enabled = true;
                            Reset();
                            txtCode.Focus();
                            LoadGrid("");
                        }

                    }
                }

            }
            catch (Exception ex) { }
        }
        void LoadGrid(string Data)
        {
            try
            {
                gv_dispaly.DataSource = aparam.GetdataVendor(Data, CbExcisableType.SelectedIndex + 1).Tables[0];
            }
            catch (Exception ex) { }
        }
        private void Reset()
        {
            txtCode.Text = "";
            txtName.Text = "";           
        }
        private void LoadData(string controlid)
        {
            try
            {
                DataRow dr = aparam.getDataRowvendor(controlid);
                if (dr != null)
                {
                    txtCode.Text = dr["VD_CODE"].ToString();
                    txtCode.Enabled = false;
                    txtName.Text = dr["VD_NAME"].ToString().Trim();
                    CbExcisableType.SelectedIndex = Convert.ToInt32(dr["VD_TYPE"].ToString()) - 1;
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
                    controlid = row.Cells["VD_CODE"].Value.ToString();
                    LoadData(controlid);
                }
            }
            catch (Exception ex) { }
        }

        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim().Length > 0)
            {
                string str;
                str = aparam.GetconrolidVendor(txtCode.Text);
                if (str.Length>0)
                {
                    if (MessageBox.Show("This Code Already Exists") == DialogResult.OK)
                    {
                        txtCode.Text = "";
                    }
                    txtCode.Focus();
                }

            }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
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

        private void CbExcisableType_SelectedIndexChanged(object sender, EventArgs e)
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
