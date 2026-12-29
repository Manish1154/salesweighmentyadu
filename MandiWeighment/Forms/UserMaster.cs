using sql_san;
using System;
using System.Data;
using System.Windows.Forms;

namespace MandiWeighment.Weighments
{
    public partial class UserMaster : SForm
    {
        MandiWeighment.Data.UserMst aparam = new MandiWeighment.Data.UserMst();
        string controlid = null;
        Int64 oldValue;
        public UserMaster()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            txtCode.TextAlign = HorizontalAlignment.Left;
            txtName.TextAlign = HorizontalAlignment.Left;
            try
            {
                san_form1.start();
                binduser();
                LoadGrid();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        void binduser()
        {
            DataTable ds = aparam.GetRoll();
            ddluserroll.DataSource = ds;
            ddluserroll.DisplayMember = "R_Name";  // Column for display
            ddluserroll.ValueMember = "R_Id";      // Column for the values (set this first)
            ddluserroll.SelectedValue = -1;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            txtCode.Enabled = true;
            controlid = null;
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
                errorProvider1.SetError(txtName, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtPassword.Text == "")
            {
                errorProvider1.SetError(txtPassword, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtimeino.Text == "")
            {
                errorProvider1.SetError(txtimeino, "Cannot Be Blank");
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
                    int IsActive = 0,IsChecker=0;
                    if (CbIsActive.Checked) IsActive = 1;
                    if (chkischecker.Checked) IsChecker = 1;
                    if (controlid == null)
                    {
                        if (aparam.InsertUser(txtCode.Text, txtName.Text, dtpValidDay.Value.ToString("dd-MMM-yyyy"), txtPassword.Text,txtRemark.Text, IsActive.ToString(),txtimeino.Text.Trim(),IsChecker.ToString(),ddluserroll.SelectedValue.ToString()))
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();
                            LoadGrid();
                            txtCode.Focus();
                            controlid = null;
                        }
                    }
                    else
                    {
                        if (aparam.UpdateControl(txtCode.Text, txtName.Text, dtpValidDay.Value.ToString("dd-MMM-yyyy"), txtPassword.Text,txtRemark.Text, IsActive.ToString(), txtimeino.Text.Trim(), IsChecker.ToString(),ddluserroll.SelectedValue.ToString()))
                        {
                            MessageBox.Show("Update Successfully");
                            txtCode.Enabled = true;
                            Reset();
                            txtCode.Focus();
                            LoadGrid();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = aparam.Getdata().Tables[0];
                gv_dispaly.Columns["LASTLOGINDATE"].Width = 120;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Reset()
        {
            txtCode.Text = "";
            txtName.Text = "";
            txtPassword.Text = "";
            dtpValidDay.Value = DateTime.Now;
            txtRemark.Text = "";
            CbIsActive.Checked = false;
            txtimeino.Text = "";
            chkischecker.Checked = false;
            ddluserroll.SelectedValue = -1;
        }
        private void LoadData(string controlid)
        {
            try
            {
                DataRow dr = aparam.getDataRow(controlid);
                if (dr != null)
                {
                    txtCode.Text = dr["USER_LOGIN"].ToString();
                    txtCode.Enabled = false;
                    txtName.Text = dr["USER_NAME"].ToString().Trim();
                    txtPassword.Text = dr["passwd3"].ToString();
                    dtpValidDay.Value = Convert.ToDateTime(dr["VALIDITY_DATE"].ToString());      
                    txtRemark.Text= dr["uremark"].ToString();
                    if (dr["isactive"].ToString() == "1")
                    {
                        CbIsActive.Checked = true;
                    }
                    else
                    {
                        CbIsActive.Checked = false;
                    }
                    txtimeino.Text = dr["USER_IMEI_NO"].ToString();                    
                    if (dr["IS_CHECKER"].ToString() == "1")
                    {
                        chkischecker.Checked = true;
                    }
                    else
                    {
                        chkischecker.Checked = false;
                    }
                    ddluserroll.SelectedValue = Convert.ToInt32(dr["User_Roll"]);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    controlid = row.Cells["usercode"].Value.ToString();
                    LoadData(controlid);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtCode.Text.Trim().Length > 0)
            {
                string str;
                str = aparam.Getconrolid(txtCode.Text);
                if (txtCode.Text == str)
                {
                    if (MessageBox.Show("User Code Already Exists") == DialogResult.OK)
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

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtPassword_DoubleClick(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '*')
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
