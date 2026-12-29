using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace MandiWeighment
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private DataTable FindUser(string user)
        {
            const string query = @"SELECT PASSWD3, CAST(VALIDITY_DATE AS DATE) AS VALIDITY_DATE,
GETDATE() AS CURDATE, ISLogin, Machine, USER_LOGIN, isactive, USER_NAME
FROM VIBUSERS WHERE UPPER(USER_LOGIN) = UPPER(@user)";
            using (SqlConnection connection = new SqlConnection(Constr.Mainconstr))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = user;
                DataTable result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            san_form1.start();
            FormBorderStyle = FormBorderStyle.None;
        }

        private void frmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string user = txtuser.Text.Trim();
            string password = txtpassword.Text.Trim();
            if (user.Length == 0 || password.Length == 0)
            {
                MessageBox.Show("Enter user name and password.");
                return;
            }

            try
            {
                DataTable users = FindUser(user);
                if (users.Rows.Count != 1)
                {
                    lblerror.Visible = true;
                    return;
                }

                DataRow row = users.Rows[0];
                string machine = row["Machine"].ToString();
                if (Convert.ToInt32(row["ISLogin"]) != 0
                    && !string.Equals(Environment.MachineName, machine, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(user, "SU", StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("USER ALREADY LOGIN ON " + machine);
                    return;
                }
                if (Convert.ToDateTime(row["VALIDITY_DATE"]).Date < Convert.ToDateTime(row["CURDATE"]).Date)
                {
                    MessageBox.Show("USER VALIDITY DATE EXPIRED");
                    return;
                }
                if (row["isactive"].ToString() != "1")
                {
                    MessageBox.Show("USER NOT ACTIVE");
                    return;
                }
                if (!string.Equals(row["PASSWD3"].ToString().Trim(), password, StringComparison.OrdinalIgnoreCase))
                {
                    lblerror.Visible = true;
                    return;
                }

                Constr.currentuser = row["USER_LOGIN"].ToString();
                Constr.UserName = row["USER_NAME"].ToString();
                Constr.currentuserName = Constr.UserName;
                Constr.constr = Constr.Mainconstr;
                Constr.logintime = DateTime.Now;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Login failed: " + ex.Message);
            }
            catch (FormatException ex)
            {
                MessageBox.Show("Invalid user data: " + ex.Message);
            }
        }

        private void txtuser_TextChanged(object sender, EventArgs e)
        {
            lbluser.Text = "";
            lblerror.Visible = false;
        }

        private void txtuser_Leave(object sender, EventArgs e)
        {
            if (txtuser.Text.Trim().Length == 0)
                return;
            try
            {
                DataTable users = FindUser(txtuser.Text.Trim());
                if (users.Rows.Count == 1)
                    lbluser.Text = users.Rows[0]["USER_NAME"].ToString();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Unable to load user: " + ex.Message);
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
