using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class Other_license : SForm
    {
        VibrantLib.Classes.OtherItemMst aparam = new VibrantLib.Classes.OtherItemMst();
        string controlid = null;
        public Other_license()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
         
            txtName.TextAlign = HorizontalAlignment.Left;
            try
            {
                san_form1.start();
               
                LoadGrid();
            }
            catch (Exception ex) { }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();            
            controlid = null;
            txtName.Focus();
            txtName.Enabled = true;
        }

        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            
            if (txtName.Text == "")
            {
                errorProvider1.SetError(txtName, "Cannot Be Blank");
                isvalidate = false;
            }
            
           

            return isvalidate;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (validate())
                {                   
                    if (controlid == null)
                    {
                        if (aparam.Insertlicense(txtName.Text,dtpFrom.Value.ToString("yyyy-MM-dd HH:mm:ss"), dtpTo.Value.ToString("yyyy-MM-dd HH:mm:ss")))
                        {
                            MessageBox.Show("Added Successfully");
                            Reset();
                            LoadGrid();
                            txtName.Focus();
                            controlid = null;
                        }
                    }
                    else
                    {

                        if (aparam.Updatelicense(txtName.Text, dtpFrom.Value.ToString("yyyy-MM-dd HH:mm:ss"), dtpTo.Value.ToString("yyyy-MM-dd HH:mm:ss")))
                        {
                            MessageBox.Show("Update Successfully");
                            txtName.Enabled = true;
                            Reset();
                            txtName.Focus();
                            LoadGrid();
                        }

                    }
                }

            }
            catch (Exception ex) { }
        }
        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = aparam.Getdatalicense().Tables[0];
                gv_dispaly.Columns[0].Width = 200;
                gv_dispaly.Columns[0].HeaderText = "License";
                gv_dispaly.Columns[1].Width = 200;
                gv_dispaly.Columns[1].HeaderText = "StartDate";
                gv_dispaly.Columns[2].Width = 200;
                gv_dispaly.Columns[2].HeaderText = "EndDate";
            }
            catch (Exception ex) { }
        }
        private void Reset()
        {           
            txtName.Text = "";
            dtpFrom.Value = DateTime.Now;
            dtpTo.Value = DateTime.Now;
        }
        private void LoadData(string controlid)
        {
            try
            {
                DataRow dr = aparam.getDataLicense(controlid);
                if (dr != null)
                {
                   txtName.Text = dr["license_NO"].ToString();
                    txtName.Enabled = false;
                    dtpFrom.Value = Convert.ToDateTime(dr["STARTDT"].ToString());
                    dtpTo.Value = Convert.ToDateTime(dr["ENDDATE"].ToString());
                }
            }
            catch (Exception ex) { }
        }
        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    controlid = row.Cells["license_NO"].Value.ToString();
                    LoadData(controlid);
                }
            }
            catch (Exception ex) { }
        }

        

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!deletedata())
            {
                e.Cancel = true;
            }
            else
            {
                errorProvider1.Clear();
                Reset();
                controlid = null;
                txtName.Focus();
                txtName.Enabled = true;
            }
        }
        private bool deletedata()
        {
            try
            {
                if (gv_dispaly.RowCount > 0)
                {
                    DataGridViewRow row = gv_dispaly.CurrentRow;
                    if (row.Cells[0] != null)
                    {
                        string code = row.Cells[0].Value.ToString();
                        if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (aparam.Deletelicense(code))
                            {
                                MessageBox.Show("Data Deleted");
                            }
                            else
                            {
                                MessageBox.Show("Data Not Deleted");
                                return false;
                            }
                        }
                        else
                        {
                            MessageBox.Show("Canceled");
                            return false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
            }
            return true;
        }
        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
       

       

       
    }
}
