using sql_san;  
using System;  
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
    public partial class Grower : SForm
    {
        GrowerMasterCla Grow = new GrowerMasterCla();  
        private string MoCode;
        public string OldShifthourStart = "";
        public string OldShifthourEnd = "";
        public string GCode = "";
        public string VCode = "";
        string FLAG = "";
        public string g_vill { get; set; }
        public string g_code { get; set; }

        public Grower(string G_Code, string G_vill)
        {
            InitializeComponent();
            this.g_vill = G_vill;
            this.g_code = G_Code;
            LoadData();
        }

        public Grower(string a)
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
        private void GrowerMaster_Load(object sender, EventArgs e)
        {
            try
            {
                san_form1.start();
                Grow.TableName = "Vib_Grower";
                LoadMillpurGrid();
                LoadIssuedGrid();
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
        void LoadMillpurGrid()
        {
            try
            {
                gv_Millpurdispaly.DataSource = Grow.GetGrowerMillpurData(g_vill, g_code);
                gv_Millpurdispaly.Columns["M_number"].HeaderText = "MillPurchyNo";
                gv_Millpurdispaly.Columns["M_IND_NO"].HeaderText = "PurchyNo";
                gv_Millpurdispaly.Columns["M_Date"].HeaderText = "MillPurchyDate";
                gv_Millpurdispaly.Columns["Category"].HeaderText = "Category";
                gv_Millpurdispaly.Columns["M_Gross"].HeaderText = "Gross";
                gv_Millpurdispaly.Columns["M_Tare"].HeaderText = "Tare";
                gv_Millpurdispaly.Columns["M_Joona"].HeaderText = "Joona";
                gv_Millpurdispaly.Columns["NetWt"].HeaderText = "NetWt";
                gv_Millpurdispaly.Columns["M_AMOUNT"].HeaderText = "Amount";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        void LoadIssuedGrid()
        {
            try
            {
                gv_Issueddisplay.DataSource = Grow.GetGrowerIssuedData(g_vill, g_code);
                gv_Issueddisplay.Columns["Is_No"].HeaderText = "Issued NO";
                gv_Issueddisplay.Columns["Is_Is_dt"].HeaderText = "Issued Date";
                gv_Issueddisplay.Columns["Is_ds_dt"].HeaderText = "Dispatch Date";
                gv_Issueddisplay.Columns["Category"].HeaderText = "Category";
                gv_Issueddisplay.Columns["Is_Ftn"].HeaderText = "FortNight"; 
                gv_Issueddisplay.Columns["WeightFlag"].HeaderText = "WeightFlag"; 
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        public void Reset()
        {
           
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
                    Reset();                    
                }
                else 
                {
                    MessageBox.Show("Not Updated");
                }
            }
        }
        
        public void LoadData()
        {
            DataTable dt = Grow.LoadGrower(g_vill, g_code);//TN_DATE,TN_TIME,TN_JTANK,TN_BXP,TN_POLP,TN_PTYP,TN_BXM,TN_POLM,TN_PTYM
            if (dt != null && dt.Rows.Count > 0)
            {
                txtsocietycode.Text = dt.Rows[0]["G_SOC_CD"].ToString();
                txtsocietyname.Text = dt.Rows[0]["SO_NAME"].ToString();
                txtvillagecode.Text = dt.Rows[0]["G_VILL"].ToString();
                txtvillagename.Text = dt.Rows[0]["V_NAME"].ToString();
                txtgrowercode.Text = dt.Rows[0]["G_CODE"].ToString();
                txtgrowername.Text = dt.Rows[0]["G_NAME"].ToString();
                txtgrowerfather.Text = dt.Rows[0]["G_FATHER"].ToString();
                txtmodecode.Text = dt.Rows[0]["G_MODE"].ToString();
                txtmodename.Text = dt.Rows[0]["MD_NAME"].ToString();
                txtgphoneno.Text = dt.Rows[0]["G_PHONE"].ToString();
                txtgunicode.Text = dt.Rows[0]["G_UNI_CODE"].ToString();
                if (dt.Rows[0]["G_LOCK"].ToString() == "1") { cbGlock.Checked = true; }
                txtgrowercode.Enabled = false;
                txtgrowername.Enabled = false;
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }
        }
    }
}
