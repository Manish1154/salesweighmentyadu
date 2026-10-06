using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.Classes;
using VibrantLib.Model;
using vibclass = VibrantLib.Classes;
using System.Data.SqlClient;
using VibrantLib.utility;

namespace CaneDevelopment
{
    public partial class frmLogin : Form
    {

        #region objects and variables
        VibrantLib.UserManagement.Usermanagement usermanagement = new VibrantLib.UserManagement.Usermanagement();
        #endregion

        public frmLogin()
        {
            InitializeComponent();
        }
        public bool LoginStatus { get; set; }
        VibrantLib.Classes.comman.login log = new VibrantLib.Classes.comman.login();
        private void frmLogin_Load(object sender, EventArgs e)
        {
            san_form1.start();
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (!LoginStatus)
            {
                Application.Exit();
            }
        }
        VibrantLib.Classes.comman.login Login = new VibrantLib.Classes.comman.login();
        private void button1_Click(object sender, EventArgs e)
        {
            try
             {             
                // Login.ConIndex = 0;
                string user = txtuser.Text.Trim();
                if (user != "")
                {
                    string dbpassword = "";
                    DateTime dtValidity = new DateTime();
                    DateTime dtCurDate = new DateTime();
                    DataTable dt = Login.GetPass(user);
                    int LoginFlg = 0;
                    string MACHINE = "";
                    string IsActive = "0";
                    if (dt != null && dt.Rows.Count > 0)
                    {
                        DataRow dr = dt.Rows[0];
                        //byte[] binaryString = (byte[])dr[0];
                        //dbpassword = VibrantLib.utility.utility.ByteToString(binaryString);
                        dbpassword = dr[0].ToString();
                        dtValidity = Convert.ToDateTime(dr[1].ToString());
                        dtCurDate = Convert.ToDateTime(dr[2].ToString());
                        LoginFlg = Convert.ToInt32(dr["ISLogin"].ToString());
                        MACHINE = dr["Machine"].ToString();
                        IsActive = dr["IsActive"].ToString();
                        Constr.currentuser = dr["USER_LOGIN"].ToString(); 
                        Constr.UserName= dr["USER_Name"].ToString();
                    }
                    if (LoginFlg != 0 && SystemInfo.GetHostName().ToUpper()!= MACHINE.ToUpper() && user.ToUpper()!="SU")
                    {
                        LoginStatus = false;
                        MessageBox.Show("USER ALREADEY LOGIN ON "+ MACHINE);
                        return;
                    }
                    if (dtValidity.Date < dtCurDate.Date)
                    {
                        LoginStatus = false;
                        MessageBox.Show("USER VALIDITY DATE EXPIRED");
                        return;
                    }
                    if (IsActive != "1")
                    {
                        LoginStatus = false;
                        MessageBox.Show("USER NOT ACTIVE");
                        return;
                    }
                    string password = txtpassword.Text.Trim();
                    if (password != "")
                    {
                        if (dbpassword.Trim().ToUpper() == password.ToUpper())
                        {
                            
                            Constr.logintime = DateTime.Now;
                            //Login.UpdateLastLoginTime(user);
                            LoginStatus = true;
                            #region get userdatabase to connect
                            {
                                try
                                {
                                    //VibrantLib.Classes.ServerConnection servermain = new VibrantLib.Classes.ServerConnection();                                    
                                    Constr.constr = Constr.Mainconstr;
                                    //Connection.sqlcon.Close();
                                    //SqlConnection maindbconnection = Connection.sqlcon;
                                    //Connection.sqlcon = new SqlConnection(Constr.constr);
                                    //connectionpool.sqlpool.Clear();
                                    //maindbconnection.Open();
                                    //Connection.sqlcon.Open();
                                    //connectionpool.sqlpool.Add(Connection.sqlcon);
                                    //connectionpool.sqlpool.Add(maindbconnection);
                                }
                                catch (Exception ex)
                                {
                                    MessageBox.Show(ex.Message);
                                }

                            }
                            #endregion
                            DialogResult = DialogResult.OK;
                            this.Close();

                        }
                        else
                        {
                            LoginStatus = false;

                            lblerror.Visible = true;
                        }
                    }
                    else
                    {
                        MessageBox.Show("Password Can Not Be Blank");
                    }
                }
                else
                {
                    MessageBox.Show("Please Fill user name");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace);
                Program.mainform.Current_Status = ex.Message;
            }
        }

        private void txtuser_TextChanged(object sender, EventArgs e)
      {
            if (txtuser.Text.Trim().Length > 0)
            {
                lbluser.Text = Login.getusername(txtuser.Text.Trim());
                VibrantLib.Classes.Constr.currentuserName = lbluser.Text;
            }
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            //created {pradeep,2016-12-04}

            try
            {
                if (txtuser.Text.Trim().Length > 0)
                {
                    string userid = txtuser.Text.Trim();
                    if (usermanagement.GetUserExist(userid))
                    {
                        //updated {pradeep,2016-12-09}
                        // usermanagement.SendRequestToForgotPassword(userid);
                        //if(new Dialogs.ForgotPasswordVarification(userid).ShowDialog()==DialogResult.OK)
                        //{
                        //    usermanagement.SendRequestToForgotPassword(userid);
                        //}
                        //else
                        //{
                        //    string msg = " Entered Mobile Number Not Varified ";
                        //    MessageBox.Show(msg);

                        //}
                    }
                    else
                    {
                        string msg = "Entered User id Does Not Exist";
                        MessageBox.Show(msg);
                    }
                }
                else
                {
                    string msg = "Please Enter Userid then press Forgot password";
                    MessageBox.Show(msg, "worning");
                }
            }
            catch (Exception ex)
            {
                Program.mainform.Current_Status = "Error : " + ex.Message;
            }
        }

        private void txtuser_Leave(object sender, EventArgs e)
        {
            //DataTable dt1 = Login.GetSeason(txtuser.Text.Trim());
            //if (dt1 != null && dt1.Rows.Count > 0)
            //{
            //    cmbseason.DataSource = dt1;
            //    cmbseason.DisplayMember = "Season";
            //    cmbseason.ValueMember = "Id";
            //    cmbseason.SelectedIndex = 0;
            //}

            if (txtuser.Text.Trim().Length > 0)
            {
                DataTable dt = Login.GetPass(txtuser.Text.Trim());
                if (dt == null || dt.Rows.Count == 0)
                {
                    MessageBox.Show("You are not Identified!");
                    txtuser.Text = "";
                    txtuser.Focus();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
