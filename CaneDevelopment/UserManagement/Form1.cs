using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using sql_san;

namespace CaneDevelopment.UserManagement
{
    public partial class Form1 : SForm
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void stextbox1_KeyPress(object sender, KeyPressEventArgs e)
        {
           
        }

        private void stextbox1_KeyDown(object sender, KeyEventArgs e)
        {
            
            
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            san_form1.start();
        }

        private void stextbox1_Leave(object sender, EventArgs e)
        {
            //string value = new DataWork().gettextdata("select v_name from village where v_code=" + stextbox1.Text);
            //stextbox3.Text = value;
            
        }

        private void stextbox2_Leave(object sender, EventArgs e)
        {
            //string value = new DataWork().gettextdata("select g_name from  grower where g_vill=" + stextbox1.Text+" and g_code="+stextbox2.Text);
            

            //Dictionary<string,string> grower = new DataWork().getdatarow("g_name,g_father", "grower", "g_vill=" + stextbox1.Text + " and g_code=" + stextbox2.Text);
            //stextbox5.Text = grower["g_father"];
            //stextbox4.Text = grower["g_name"];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void savebtn1_Click(object sender, EventArgs e)
        {
            //string QUERY = "insert into test_gr (gv_code,gg_code,gv_name,gg_name,gf_name) values(" + stextbox1.Text + "," + stextbox2.Text + ",'" + stextbox3.Text + "','" + stextbox4.Text + "','" + stextbox5.Text + "')";
            //if(new DataWork().insertdata(QUERY))

            //{
            //    MessageBox.Show("RECORD INSERTED");
            //    dataclear();
                
            //}
            //else
            //{
            //    MessageBox.Show("RECORD NOT INSERTED");
            //}

            dateTimePicker1.Text = stextbox6.Text;

        }

        private void dataclear()
        {
            stextbox1.Text = "";
            stextbox2.Text = "";
            stextbox3.Text = "";
            stextbox4.Text = "";
            stextbox5.Text = "";
            stextbox1.Focus();
        }

        private void savebtn2_Click(object sender, EventArgs e)
        {
            if (new DataWork().update("update test_gr set gg_name='" + stextbox4.Text + "' where gv_code="+stextbox1.Text+""))
            {
                MessageBox.Show("RECORDE UPDATED");
                dataclear();
            }
            else
            {
                MessageBox.Show("RECORD NOT UPDATED");
            }
           
        }

        private void savebtn3_Click(object sender, EventArgs e)
        {
            DataTable dt = new DataWork().getdataset("select * from fn_dblog(null,null)").Tables[0];
            if(dt.Rows[0][115]!=null)
            {
                byte[] bytearray = (byte[])dt.Rows[0][115];
                var Data = Encoding.ASCII.GetString(bytearray).Trim() + "\n";
            }
        }
    

    }
}
