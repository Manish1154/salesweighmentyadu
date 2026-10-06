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
    public partial class OfficerMaster : SForm
    {
        OfficerMasterCla OMC = new OfficerMasterCla();
      public string EmpCode="";
      public string OldEmp_Name = "";
        public int Oldisactive;
        string FLAG = "";


        public OfficerMaster()
        {
            InitializeComponent();
        }
        public OfficerMaster(string a)
        {
            // TODO: Complete member initialization
            InitializeComponent();
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtOfficerCode.Text == "")
            {
                errorProvider1.SetError(txtOfficerCode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtOfficerName.Text == "")
            {
                errorProvider1.SetError(txtOfficerName, "Cannot Be Blank");
                isvalidate = false;
            }
            return isvalidate;
        }
        private void OfficerMaster_Load(object sender, EventArgs e)
        {
            try {
                san_form1.start();
                userActions1.HideSaveButton(userActions1.WillShowSaveButton(), btnsave);
                OMC.TableName = "SAP_EMP_MAST";
                LoadGrid();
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
        public void Reset()
        {
            txtOfficerCode.Text = "";
            txtOfficerName.Text = "";
            ChkActive.Checked = false;
        }
        void LoadGrid()
        {
            try
            {
                DataTable dt = OMC.getgridEmpdata();
                gv_dispaly.DataSource = dt;
                gv_dispaly.Columns["SAP_EMP_CD"].HeaderText = "Employee Code";
                gv_dispaly.Columns["SAP_EMP_CD"].Width = 100;
                gv_dispaly.Columns["SAP_EMP_NM"].HeaderText = "Employee Name";
                gv_dispaly.Columns["SAP_EMP_NM"].Width = 150;
                gv_dispaly.Columns["SAP_EMP_ACT"].HeaderText = "Active";
                gv_dispaly.Columns["SAP_EMP_ACT"].Width = 100;
            }
            catch (Exception ex)
            {
                //Logs.Log_Error(ex);
                MessageBox.Show(ex.Message);
            }
        }
        private void btnsave_Click(object sender, EventArgs e)
        {
            if (validate())
            {
                int IsActive;
                if (ChkActive.Checked == true)
                {
                    IsActive = 1;
                }
                else
                {
                    IsActive = 0;
                }
                if (btnsave.Text == "Save")
                {
                    bool data = OMC.InsertEmp(txtOfficerCode.Text.Trim(), txtOfficerName.Text.Trim(), IsActive.ToString());
                    if (data == true)
                    {
                        MessageBox.Show("Data Inserted Successfully");
                        Reset();
                        LoadGrid();
                    }
                    else
                    {
                        MessageBox.Show("Data Not Inserted");
                    }
                }
                else
                {
                    bool data = OMC.UpdateEmp(txtOfficerCode.Text.Trim(), txtOfficerName.Text.Trim(), IsActive.ToString());
                    if (data == true)
                    {
                        if (OldEmp_Name != txtOfficerName.Text.Trim())
                        {
                            FLAG = "OfficerName";
                            bool ins = OMC.InsertVibLog(txtOfficerCode.Text, "0", "SAP_EMP_MAST", FLAG, OldEmp_Name.Trim(), txtOfficerName.Text.Trim());
                        }
                        if (Oldisactive != IsActive)
                        {
                            FLAG = "IsActive";
                            bool ins = OMC.InsertVibLog(txtOfficerCode.Text, "0", "SAP_EMP_MAST", FLAG, Oldisactive.ToString(), IsActive.ToString());
                        }
                        MessageBox.Show("Updated Successfully");
                        Reset();
                        LoadGrid();
                    }
                    else
                    {
                        MessageBox.Show("Not Updated");
                    }
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
        void CenterCodeHelp()
        {
            DataTable dt = OracleDb.get_Table("Select SAP_EMP_CD,SAP_EMP_NM from SAP_EMP_MAST", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtOfficerCode, 1);
            hvr.ShowDialog();
        }
        private void txtCentreCode_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                CenterCodeHelp();
            }
        }
        private void txtOfficerCode_TextChanged(object sender, EventArgs e)
        {
            int IsActive;
            txtOfficerName.Text = "";
            if (txtOfficerCode.Text.Trim().Length > 0)
            {
                DataRow Set = OMC.getEmpName(txtOfficerCode.Text.Trim());
                if (Set != null && Set.Table.Rows.Count != null)
                {
                    txtOfficerName.Text = Set["SAP_EMP_NM"].ToString();
                    OldEmp_Name = Set["SAP_EMP_NM"].ToString();
                    int.TryParse(Set["SAP_EMP_ACT"].ToString(), out IsActive);
                    int.TryParse(Set["SAP_EMP_ACT"].ToString(), out Oldisactive);
                    if (IsActive == 1)
                    {
                        ChkActive.Checked = true;
                    }
                    else
                    {
                        ChkActive.Checked = false;
                    }
                    btnsave.Text = "Update";
                }
                else
                {
                    btnsave.Text = "Save";
                }
               
            }
            if (txtOfficerCode.Text == "")
            {
                txtOfficerCode.Text = "";
                txtOfficerName.Text = "";
                ChkActive.Checked = false;
                btnsave.Text = "Save";
            }
        }
        private void gv_dispaly_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)//TN_DATE,TN_TIME
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    EmpCode = row.Cells["SAP_EMP_CD"].Value.ToString();
                    LoadData(EmpCode);
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        void LoadData(string EmpCode)
        {
            int Isactive;
            DataRow dt = OMC.getEmpName(EmpCode);//TN_DATE,TN_TIME,TN_JTANK,TN_BXP,TN_POLP,TN_PTYP,TN_BXM,TN_POLM,TN_PTYM
            if (dt != null && dt.Table.Rows.Count > 0)
            {
                txtOfficerCode.Text = dt["SAP_EMP_CD"].ToString();
                txtOfficerName.Text = dt["SAP_EMP_NM"].ToString();
                int.TryParse(dt["SAP_EMP_ACT"].ToString(), out Isactive);
                if (Isactive == 1)
                {
                    ChkActive.Checked = true;
                }
                else
                {
                    ChkActive.Checked = false;
                }
                btnsave.Text = "Update";
            }           
        }
    }
}
