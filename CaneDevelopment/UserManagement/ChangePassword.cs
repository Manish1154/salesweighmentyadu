using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.UserManagement;
using VibrantLib.Classes;
using System.Text.RegularExpressions;
using VibrantLib;


namespace CaneDevelopment.UserManagement
{
    public partial class ChangePassword : SForm
    {
        #region objects
        Usermanagement usermanagement = new Usermanagement();
        Regex regexitem = new Regex("^[a-zA-Z0-9!@#$%^&*()_+<>?-~`:;'\"\\|]*$");
        public bool oldpasswordmatched { get; set; }
        public bool mobilenumbermatched { get; set; }
        public bool newpasswordcurrect { get; set; }
        public bool conformpasswordmatched { get; set; }

        #endregion
        public ChangePassword()
        {
            InitializeComponent();
        }

        private void ChangePassword_Load(object sender, EventArgs e)
        {
            san_form1.start();
            var user=Constr.user;
            tUserID.Text = user.u_code.ToString();
            tUserName.Text = user.u_name.ToString();
            tOldPassword.Focus();
        }

        private void tOldPassword_Leave(object sender, EventArgs e)
        {
            string password=tOldPassword.Text;
            if(usermanagement.CheckCurrentPassword(password))
            {
                pbOldPassword.Image = Properties.Resources.check;
                oldpasswordmatched = true;
            }
            else
            {
                pbOldPassword.Image = Properties.Resources.Erase;
                oldpasswordmatched = false;
            }
        }

        private void tMobileNumber_Leave(object sender, EventArgs e)
        {
            string number = tMobileNumber.Text;
            if(usermanagement.CheckMobileNumber(number))
            {
                pbMobileNumber.Image = Properties.Resources.check;
                mobilenumbermatched = true;
            }
            else
            {
                pbMobileNumber.Image = Properties.Resources.Erase;
                mobilenumbermatched = false;
            }
        }

        private void tNedPassword_Leave(object sender, EventArgs e)
        {


            if (regexitem.IsMatch(tNewPassword.Text.Trim()))
            {
                if (tNewPassword.Text.Trim().Length >= 6)
                {
                    lblNewPasswordError.Text = "";
                    newpasswordcurrect = true;
                    pbNewPassword.Image = Properties.Resources.check;
                }
                else
                {
                    lblNewPasswordError.Text = "New Password can not less the 6 character";
                }
            }
            else
            {
                lblNewPasswordError.Text = "New Password should be contains special charecter [a-zA-Z0-9 ] *$!@#%^&()";
            }

        }

        private void tConformPassword_Leave(object sender, EventArgs e)
        {
            if (regexitem.IsMatch(tConformPassword.Text.Trim()))
            {
                if (tConformPassword.Text.Trim().Length >= 6)
                {
                    if(tConformPassword.Text.Trim()==tNewPassword.Text.Trim())
                    {
                        lblNewPasswordError.Text = "";
                        conformpasswordmatched = true;
                        pbConformPassword.Image = Properties.Resources.check;
                    }
                    else
                    {
                        lblNewPasswordError.Text = "New Password and Conform Password Does Not Matched";
                    }
                }
                else
                {
                    lblNewPasswordError.Text = "New Password can not less the 6 character";
                }
            }
            else
            {
                lblNewPasswordError.Text = "New Password should be contains special charecter [a-zA-Z0-9 ] *$!@#%^&()";
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            try
            {
                if(oldpasswordmatched && mobilenumbermatched && newpasswordcurrect && conformpasswordmatched)
                {
                    string msg = "Are you sure to change password \nOne sms will send to registered mobile number.";
                    if(MessageBox.Show(msg,"Passwod Change Conformation",MessageBoxButtons.OKCancel,MessageBoxIcon.Information)==DialogResult.OK)
                    {
                        string userid=tUserID.Text;
                        string newpassword=tNewPassword.Text;
                        if (usermanagement.ChangePassword(userid, newpassword))
                        {
                            MessageBox.Show("Your Password Change Successfuly", "Success", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                            reset();
                            Program.mainform.Current_Status = "Password has changed => message send to mobile number and administrator";
                        }
                        else
                            MessageBox.Show("Your Password Not Changed", "Error", MessageBoxButtons.OKCancel, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                
                Program.mainform.Current_Status = ex.Message;
            }
        }

        private void reset()
        {
            new DoBlank(this);
            pbOldPassword.Image = null;
            pbNewPassword.Image = null;
            pbMobileNumber.Image = null;
            pbConformPassword.Image = null;
            tOldPassword.Focus();
        }
    }
}
