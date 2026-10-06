using System;  
using System.Collections.Generic;  
using System.ComponentModel;  
using System.Data;  
using System.Drawing;  
using System.Linq;  
using System.Text;  
using System.Windows.Forms;using VibrantLib;  
using sql_san;  
namespace CaneDevelopment.Master
{
    public partial class FindTruckMaster : SForm
    {
        public FindTruckMaster()
        {
            InitializeComponent();  
        }
        VibrantLib.Classes.Truck obj = new VibrantLib.Classes.Truck();  
        private void FindTruckMaster_Load(object sender, EventArgs e)
        {
            
            LoadGrid();
            
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                TruckMaster frm = new TruckMaster();
                frm.ShowDialog();
                LoadGrid();
            }
            catch (Exception ex) { }
        }

        void LoadGrid()
        {
            try
            {
                DataTable dt = obj.get_grid_data(txtCode.Text.Trim(), txtTranCode.Text.Trim(), txtTranname.Text.Trim());               
                gv_display.DataSource = dt;
                gv_display.Columns["tr_no"].HeaderText = "Truck No";
                gv_display.Columns["tr_code"].HeaderText = "Transporter Code";
                gv_display.Columns["tr_name"].HeaderText = "Transporter Name";
                gv_display.Columns["tr_minwt"].HeaderText = "Minimum Weight";
                gv_display.Columns["tr_TokenCode"].HeaderText = "Token Code";
            }
            catch (Exception ex)
            {
                
                 MessageBox.Show(ex.Message); 

            }
        }
        private void toolStripButton2_Click(object sender, EventArgs e)
        {

            try
            {
                if (gv_display.RowCount > 0 && button2.Visible && button2.Enabled)
                {
                    DataGridViewRow row = gv_display.CurrentRow;
                    if (row.Cells[0] != null)
                    {
                        Form frm = new Master.TruckMaster(row.Cells[0].Value.ToString());
                        frm.ShowDialog();
                        LoadGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                
                

            }
        }

        private void txtTranname_TextChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGrid();
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message); 
                
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            reset();
        }

        private void reset()
        {
            txtCode.Text = "";
            txtTranCode.Text = "";
            txtTranname.Text = "";
            LoadGrid();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            try
            {
                deletedata();
                LoadGrid();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private bool deletedata()
        {
            try
            {
                if (gv_display.RowCount > 0 && button3.Visible && button3.Enabled)
                {
                    DataGridViewRow row = gv_display.CurrentRow;
                    if (row.Cells[0] != null)
                    {
                        string code = row.Cells[0].Value.ToString();
                        obj.start(code);
                        if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            string checkSatus = obj.CheckTruckNoInTokenOrGross(code);
                            if (checkSatus != "")
                            {
                                MessageBox.Show(checkSatus);
                                return false;
                            }
                            if (obj.Delete())
                            {
                                MessageBox.Show("Data Deleted");
                            }
                            else
                            {
                                MessageBox.Show("Data Not Deleted");
                            }
                        }
                        else
                        {
                            MessageBox.Show("Canceled");
                            return false;
                        }
                    }
                }
                else { return false; }

            }
            catch (Exception ex)
            {
                
           

            }
            return true;
        }

        private void gv_display_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            try
            {
                if (!deletedata())
                {
                    e.Cancel = true;
                }
            }
            catch (Exception ex) {  }
        }

        private void gv_display_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gv_display.RowCount > 0 && button2.Visible && button2.Enabled
)
                {
                    DataGridViewRow row = gv_display.CurrentRow;
                    if (row.Cells[0] != null)
                    {
                        Form frm = new Master.TruckMaster(row.Cells[0].Value.ToString());
                        frm.ShowDialog();
                        LoadGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message); 

            }
        }

        private void FindTruckMaster_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
