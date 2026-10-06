using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class UserRelease : SForm
    {
        VibrantLib.Classes.ClActionMenu aparam = new VibrantLib.Classes.ClActionMenu();
        public UserRelease()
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
                if (MessageBox.Show("Do You Want Release  ?", "Release Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (aparam.ReleaseUser(txtUserCode.Text.Trim()))
                    {
                        MessageBox.Show("User Released");
                        txtUserCode.Text = "";                        
                        txtUserCode.Focus();
                    }

                }
            }
        }

        private void Reset()
        {
            txtName.Text = "";
            txtMachine.Text = "";
            txtLastLogTime.Text = "";
        }
        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtUserCode.Text.Trim().Length > 0)
            {
                DataRow dr = aparam.UserNameInfo(txtUserCode.Text);
                if (dr != null)
                {
                    txtName.Text = dr["USER_NAME"].ToString();
                    txtMachine.Text = dr["MACHINE"].ToString();
                    txtLastLogTime.Text = Convert.ToDateTime(dr["LAST_LOGIN_DATE"].ToString()).ToString("dd/MM/yyyy HH:mm");
                    if (dr["ISLOGIN"].ToString() == "0")
                    {
                        MessageBox.Show("User Already Release");
                        txtUserCode.Text = "";
                        txtUserCode.Focus();
                    }
                }
                else
                {
                    MessageBox.Show("Invalid User");
                    Reset();
                    txtUserCode.Focus();
                }
            }

        }
        private void txtUserCode_TextChanged(object sender, EventArgs e)
        {
            Reset();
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
