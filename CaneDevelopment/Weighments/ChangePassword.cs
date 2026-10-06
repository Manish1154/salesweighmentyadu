using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class ChangePassword : SForm
    {
        VibrantLib.Classes.ClActionMenu aparam = new VibrantLib.Classes.ClActionMenu();
        VibrantLib.Classes.comman.login Login = new VibrantLib.Classes.comman.login();
        public ChangePassword()
        {
            InitializeComponent();
        }
        private void ParameterSetting_Load(object sender, EventArgs e)
        {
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
            if (txtOldPass.Text == "")
            {
                errorProvider1.SetError(txtOldPass, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtNewPass.Text == "")
            {
                errorProvider1.SetError(txtNewPass, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtConfirmPass.Text == "")
            {
                errorProvider1.SetError(txtConfirmPass, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                if (MessageBox.Show("Do You Want Change Password  ?", "Change Password Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    DataTable dt = Login.GetPass(Constr.currentuser);
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];
                        if (dr[0].ToString().Trim().ToUpper() == txtOldPass.Text.Trim().ToUpper())
                        {
                            if (txtConfirmPass.Text.Trim() == txtNewPass.Text.Trim())
                            {
                                if (txtConfirmPass.Text.Trim().ToUpper() == txtOldPass.Text.Trim().ToUpper())
                                {
                                    MessageBox.Show("New Password and Old Password Can not be Same");
                                    return;
                                }

                                if (aparam.ChangePassword(txtConfirmPass.Text.Trim()))
                                {
                                    MessageBox.Show("Password Changed Successfuly!");
                                    Reset();
                                    txtOldPass.Focus();
                                }
                            }
                            else
                            {
                                MessageBox.Show("New Password and Conform Password Not Match");
                            }

                        }
                        else
                        {
                            MessageBox.Show("Old Password Not Match");
                        }
                    }
                    //if (aparam.ReleaseUser(txtUserCode.Text.Trim()))
                    //{
                    //    MessageBox.Show("User Released");
                    //    txtUserCode.Text = "";                        
                    //    txtUserCode.Focus();
                    //}
                }
            }
        }
        private void Reset()
        {
            txtOldPass.Text = "";
            txtNewPass.Text = "";
            txtConfirmPass.Text = "";
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
