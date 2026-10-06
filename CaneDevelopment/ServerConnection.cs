using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using vib = VibrantLib.Classes;
using System.Data.SqlClient;

namespace CaneDevelopment
{
    public partial class ServerConnection : Form
    {
        public ServerConnection()
        {
            InitializeComponent();
        }
        public SqlConnection sqlcon { get; set; }
        private void btnSave_Click(object sender, EventArgs e)
        {
            #region write to bianry file to save cridencial
            //BinaryWriter bw;
            //bw = new BinaryWriter(new FileStream("ServerFile", FileMode.Create));
            //try
            //{
            //    bw.Write(txtServer.Text.Trim());
            //    bw.Write(txtUserID.Text.Trim());
            //    bw.Write(txtPassword.Text.Trim());
            //}
            //catch (Exception ex)
            //{
                
            //}
            //bw.Close();
            #endregion
            #region save cridencial to the registry
            {
                try
                {
                    // Check connection is correct 
                    string server,userid,password,database;
                    server=txtServer.Text.ToString();
                    userid=txtUserID.Text.ToString();
                    password=txtPassword.Text.ToString();
                    database=ConfigurationManager.AppSettings.Get("MainDatabase");
                    string connectionstring="Data source={0};  Initial Catalog={1};user id={2};password={3}; MultipleActiveResultSets=True";
                    SqlConnection con=new SqlConnection(string.Format(connectionstring,server,database,userid,password));
                    con.Open();
                    vib.ServerConnection scon = new vib.ServerConnection();
                    scon.SaveServerConnection(server, userid, password);
                    con.Close();
                    sqlcon = con;
                    this.DialogResult = DialogResult.OK;
                    this.Close();

                }
                catch (Exception ex)
                {
                    this.DialogResult = DialogResult.Cancel;
                    MessageBox.Show("This Connnection is not correct","Wrong Cridencial",MessageBoxButtons.OK,MessageBoxIcon.Stop);
                }
            }
            #endregion
        }
    }
}
