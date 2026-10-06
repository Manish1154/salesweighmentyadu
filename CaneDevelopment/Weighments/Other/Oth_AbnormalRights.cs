using sql_san;
using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class Oth_AbnormalRights : SForm
    {
        VibrantLib.Classes.ClAbnormalRights_Oth aparam = new VibrantLib.Classes.ClAbnormalRights_Oth();

        public Oth_AbnormalRights()
        {
            InitializeComponent();
        }
        private void ParameterSetting_Load(object sender, EventArgs e)
        {

            txtUserCode.TextAlign = HorizontalAlignment.Left;
            txtName.TextAlign = HorizontalAlignment.Left;
            try
            {
                san_form1.start();
            }
            catch (Exception ex) { }

        }
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtUserCode.Text == "")
            {
                errorProvider1.SetError(txtUserCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (MessageBox.Show("Do You Want Update  ?", "Update Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    aparam.DeleteUserAction(txtUserCode.Text.Trim());
                    foreach (DataGridViewRow item in gv_dispaly.Rows)
                    {
                        bool isSelected = Convert.ToBoolean(item.Cells[2].Value);
                        if (isSelected)
                        {
                            String menucode = item.Cells[0].Value.ToString();
                            aparam.InsertUserAction(txtUserCode.Text.Trim(), menucode);
                        }
                    }
                    MessageBox.Show("Updated");
                }
            }
        }
        void LoadGrid(string User)
        {
            try
            {
                gv_dispaly.Columns.Clear();
                gv_dispaly.DataSource = aparam.GetUserData().Tables[0];
                gv_dispaly.Columns["CODE"].Width = 50;
                gv_dispaly.Columns["CODE"].ReadOnly = true;
                gv_dispaly.Columns["REASON"].Width = 350;
                gv_dispaly.Columns["REASON"].ReadOnly = true;
                DataGridViewCheckBoxColumn checkColumn = new DataGridViewCheckBoxColumn();
                checkColumn.Name = "CHECK";
                checkColumn.HeaderText = "Is Active";
                gv_dispaly.Columns.Add(checkColumn);
                DataTable DTU = aparam.GetUserData(User).Tables[0];
                if (DTU != null && DTU.Rows.Count > 0)
                {
                    foreach (DataGridViewRow row in gv_dispaly.Rows)
                    {
                        string d = row.Cells[0].Value.ToString();
                        DataRow[] dd = DTU.Select("AR_ABCODE=" + d + "");
                        if (dd.Count() > 0)
                        {
                            row.Cells[2].Value = true;
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.ToString()); }
        }
        private void Reset()
        {
            txtUserCode.Text = "";
            txtName.Text = "";
        }
        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtUserCode.Text.Trim().Length > 0)
            {
                string str;
                str = aparam.UserName(txtUserCode.Text);
                if (str.ToString().Trim().Length > 0)
                {
                    txtName.Text = str;
                    LoadGrid(txtUserCode.Text.Trim());
                }
                else
                {
                    MessageBox.Show("Invalid User");
                    txtName.Text = "";
                    txtUserCode.Focus();
                }
            }
            else
            {
                txtName.Text = "";
                gv_dispaly.DataSource = null;
            }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void txtUserCode_TextChanged(object sender, EventArgs e)
        {
            txtName.Text = "";
            gv_dispaly.DataSource = null;
            gv_dispaly.Columns.Clear();
        }



        private void gv_dispaly_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {

            //foreach (DataGridViewRow item in gv_dispaly.Rows)
            //{
            //    string action = item.Cells[2].Value.ToString();
            //    item.Cells[3].Value = action == "1";
            //    //DataGridViewCheckBoxCell b = (DataGridViewCheckBoxCell)item.Cells[3];
            //    //if (action == "1")
            //    //{
            //    //    b.Selected = true;
            //    //}
            //    //else
            //    //{
            //    //    b.Selected = false;
            //    //}
            //}
        }

        private void gv_dispaly_ColumnAdded(object sender, DataGridViewColumnEventArgs e)
        {

        }
        private void gv_dispaly_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            try
            {
                DataTable DTU = aparam.GetUserData(txtUserCode.Text.Trim()).Tables[0];
                if (DTU != null && DTU.Rows.Count > 0)
                {
                    DataGridViewRow item = gv_dispaly.Rows[e.RowCount];
                    string Mid = item.Cells[0].Value.ToString();
                    DataRow[] dd = DTU.Select("AR_ABCODE=" + Mid + "");
                    if (dd.Count() > 0)
                    {
                        DataGridViewCheckBoxCell b = (DataGridViewCheckBoxCell)item.Cells[2];
                        b.Value = true;
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void txtUserCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                txtUserCodeHelp();
            }
        }

        private void txtUserCode_DoubleClick(object sender, EventArgs e)
        {
            txtUserCodeHelp();
        }
        void txtUserCodeHelp()
        {
            
            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("select  user_login,user_name from VIBUSERS order by user_login", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtUserCode, 1);
            hvr.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
