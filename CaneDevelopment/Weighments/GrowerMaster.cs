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
    public partial class GrowerMaster : SForm
    {
        GrowerMasterCla Grow = new GrowerMasterCla();  
        private string MoCode;
        public string OldShifthourStart = "";
        public string OldShifthourEnd = "";
        public string GCode = "";
        public string Gvill = "";
        string FLAG = "";

        public GrowerMaster()
        {
            InitializeComponent();  
        }

        public GrowerMaster(string a)
        {
            // TODO: Complete member initialization
            InitializeComponent();  
            this.MoCode = a;  
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;              
            return isvalidate;  
        }      
        private void VillageMaster_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                LoadGrid(txtvillcodesearch.Text,txtvillnamesearch.Text,txtgrowercodesearch.Text, txtgrowernamesearch.Text);
                userActions1.HideSaveButton(userActions1.WillShowSaveButton(), button2);
                Grow.TableName = "Vib_Grower";  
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
        void LoadGrid(string Vcode,string V_name,string Gcode,string Gname)
        {
            try
            {
                gv_dispaly.DataSource = Grow.GetGrowerData(Vcode,V_name, Gcode, Gname);
                gv_dispaly.Columns["G_SOC_CD"].HeaderText = "Society Code";
                gv_dispaly.Columns["G_SOC_CD"].Width = 50;
                gv_dispaly.Columns["G_VILL"].HeaderText = "Village Code";
                gv_dispaly.Columns["V_NAME"].HeaderText = "Village Name";
                gv_dispaly.Columns["V_NAME"].Width = 150;
                gv_dispaly.Columns["G_CODE"].HeaderText = "Grower Code";
                gv_dispaly.Columns["G_NAME"].HeaderText = "Grower Name";
                gv_dispaly.Columns["G_name"].Width = 150;
                gv_dispaly.Columns["G_FATHER"].HeaderText = "Grower Father Name";
                gv_dispaly.Columns["G_FATHER"].Width = 150;
                gv_dispaly.Columns["G_MODE"].HeaderText = "Grower Mode";
                gv_dispaly.Columns["G_MODE"].Width = 50;
                gv_dispaly.Columns["MD_NAME"].HeaderText = "Mode Name";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        public void Reset()
        {
            txtvillnamesearch.Text = "";
            txtvillnamesearch.Text = "";
            txtgrowercodesearch.Text = "";
            txtgrowercodesearch.Text = "";
            txtvillnamesearch.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (validate())
            {
               // bool data = Grow.UpdateVillage(txtgrowercode.Text.Trim(), txtshifthourstart.Text.Trim(), txtshifthourend.Text.Trim());
                if (true)
                {
                    //if (OldShifthourStart != txtshifthourstart.Text.Trim())
                    //{
                    //    FLAG = "OldShifthourStart";
                    //   bool ins = Grow.InsertVibLog(txtgrowercode.Text, "0", "Vib_Village", FLAG, OldShifthourStart.Trim(), txtshifthourstart.Text.Trim());
                    //}
                    //if (OldShifthourEnd != txtshifthourend.Text)
                    //{
                    //    FLAG = "OldShifthourEnd";
                    //  bool ins = Grow.InsertVibLog(txtgrowercode.Text, "0", "Vib_Village", FLAG, OldShifthourEnd.Trim(), txtshifthourend.Text.Trim());
                    //}                  
                    MessageBox.Show("Updated Successfully");
                    LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text, txtgrowercodesearch.Text, txtgrowernamesearch.Text);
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
                    GCode = row.Cells["G_code"].Value.ToString();
                    Gvill = row.Cells["G_Vill"].Value.ToString();
                    Grower frm = new Grower(GCode, Gvill);
                    frm.ShowDialog();
                    //LoadData(ControlID);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }       

        private void txtvillcodesearch_TextChanged(object sender, EventArgs e)
        {
            LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text, txtgrowercodesearch.Text, txtgrowernamesearch.Text);
        }

        private void txtvillnamesearch_TextChanged(object sender, EventArgs e)
        {
            LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text, txtgrowercodesearch.Text, txtgrowernamesearch.Text);
        }

        private void txtgrowercodesearch_TextChanged(object sender, EventArgs e)
        {
            LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text,txtgrowercodesearch.Text, txtgrowernamesearch.Text);
        }

        private void txtgrowernamesearch_TextChanged(object sender, EventArgs e)
        {
            LoadGrid(txtvillcodesearch.Text, txtvillnamesearch.Text,txtgrowercodesearch.Text, txtgrowernamesearch.Text);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
