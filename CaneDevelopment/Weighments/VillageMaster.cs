using sql_san;  
using System;  
using System.Collections.Generic;  
using System.ComponentModel;  
using System.Data;  
using System.Data.SqlClient;  
using System.Drawing;  
using System.Linq;  
using System.Text;  
using System.Windows.Forms;using VibrantLib;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Master
{
    public partial class VillageMaster : SForm
    {
        VillageMasterCla vill = new VillageMasterCla();  
        private string MoCode;
        public string OldShifthourStart = "";
        public string OldShifthourEnd = "";
        public string ControlID = "";
        string FLAG = "";

        public VillageMaster()
        {
            InitializeComponent();  
        }

        public VillageMaster(string a)
        {
            // TODO: Complete member initialization
            InitializeComponent();  
            this.MoCode = a;  
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;  
            if (txtvillagecode.Text == "")
            {
                errorProvider1.SetError(txtvillagecode, "Cannot Be Blank");  
                isvalidate = false;  
            }
            if (txtvillagename.Text == "")
            {
                errorProvider1.SetError(txtvillagename, "Cannot Be Blank");  
                isvalidate = false;  
            }
            if (txtshifthourstart.Text == "")
            {
                errorProvider1.SetError(txtshifthourstart, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtshifthourend.Text == "")
            {
                errorProvider1.SetError(txtshifthourend, "Cannot Be Blank");
                isvalidate = false;
            }
            
            return isvalidate;  
        }      
        private void VillageMaster_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text);
                userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button1);
                vill.TableName = "Village";  
            DataRow dr = null;          
            }
            catch (Exception ex) { }
        }

        private void txtMinSupWeight_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void ModeOfSupply_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }

        private void txtvillagecode_TextChanged(object sender, EventArgs e)
        {           
            if (txtvillagecode.Text == "")
            {
               
            }
        }
        void LoadGrid(string Vcode,string V_name)
        {
            try
            {
                gv_dispaly.DataSource = vill.GetvillageData(Vcode,V_name);
                gv_dispaly.Columns["V_code"].HeaderText = "VillageCode";
                gv_dispaly.Columns["V_name"].HeaderText = "Village Name";
                gv_dispaly.Columns["V_name"].Width = 200;
                gv_dispaly.Columns["V_TIME_FR"].HeaderText = "Shift Start Time";
                gv_dispaly.Columns["V_TIME_FR"].Width = 120;
                gv_dispaly.Columns["V_TIME_TO"].HeaderText = "Shift End Time";
                gv_dispaly.Columns["V_TIME_TO"].Width = 120;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        public void Reset()
        {
            txtvillagecode.Text = "";
            txtvillagecode.Text = "";
            txtvillagename.Text = "";
            txtshifthourstart.Text = "";
            txtshifthourend.Text = "";          
            txtvillagecode.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                bool data = vill.UpdateVillage(txtvillagecode.Text.Trim(), txtshifthourstart.Text.Trim(), txtshifthourend.Text.Trim());
                if (data == true)
                {
                    if (OldShifthourStart != txtshifthourstart.Text.Trim())
                    {
                        FLAG = "OldShifthourStart";
                       bool ins = vill.InsertVibLog(txtvillagecode.Text, "0", "Vib_Village", FLAG, OldShifthourStart.Trim(), txtshifthourstart.Text.Trim());
                    }
                    if (OldShifthourEnd != txtshifthourend.Text)
                    {
                        FLAG = "OldShifthourEnd";
                      bool ins = vill.InsertVibLog(txtvillagecode.Text, "0", "Vib_Village", FLAG, OldShifthourEnd.Trim(), txtshifthourend.Text.Trim());
                    }                  
                    MessageBox.Show("Updated Successfully");
                    LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text);
                    Reset();                    
                }
                else 
                {
                    MessageBox.Show("Not Updated");
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }     

        private void gv_dispaly_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)//TN_DATE,TN_TIME
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    ControlID = row.Cells["V_code"].Value.ToString();
                    LoadData(ControlID);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        public void LoadData(string ControlCode)
        {
            DataTable dt = vill.LoadVillage(ControlCode);//TN_DATE,TN_TIME,TN_JTANK,TN_BXP,TN_POLP,TN_PTYP,TN_BXM,TN_POLM,TN_PTYM
            if (dt != null && dt.Rows.Count > 0)
            {
                txtvillagecode.Text = dt.Rows[0]["V_CODE"].ToString();
                txtvillagename.Text = dt.Rows[0]["V_Name"].ToString();
                txtshifthourstart.Text = dt.Rows[0]["V_TIME_FR"].ToString();
                OldShifthourStart = dt.Rows[0]["V_TIME_FR"].ToString();
                txtshifthourend.Text = dt.Rows[0]["V_TIME_TO"].ToString();
                OldShifthourEnd = dt.Rows[0]["V_TIME_TO"].ToString();
                txtvillagecode.Enabled = false;
                txtvillagename.Enabled = false;
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }
        }

        private void txtvillcodesearch_TextChanged(object sender, EventArgs e)
        {
            if (txtvillcodesearch.Text.Length>0)
            {
                LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text);
            }
        }

        private void txtvillnamesearch_TextChanged(object sender, EventArgs e)
        {
            if (txtvillnamesearch.Text.Length>0)
            {

                LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text);
            }
        }
    }
}
