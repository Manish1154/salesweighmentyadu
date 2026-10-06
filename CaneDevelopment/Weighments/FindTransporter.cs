using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib;

namespace CaneDevelopment.Master
{
    public partial class FindTransporter : SForm
    {
        public FindTransporter()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Transporter obj = new VibrantLib.Classes.Transporter();  

        private void FindTransporter_Load(object sender, EventArgs e)
        {
             
            LoadGrid();  
        }
        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Transporter frm = new Transporter();
                frm.ShowDialog();
                LoadGrid();
            }
            catch (Exception ex) { }
        }
        void LoadGrid()
        {
            try
            {
                DataTable dt = obj.get_grid_data(txtCode.Text.Trim(), txtName.Text.Trim(), txtDiscription.Text.Trim());            
                gv_display.DataSource = dt;
                gv_display.Columns["TR_CODE"].HeaderText = "Code";
                gv_display.Columns["TR_NAME"].HeaderText = "Name";
                gv_display.Columns["TR_HINDINAME"].HeaderText = "HindiName";
                gv_display.Columns["TR_DESCRIPTION"].HeaderText = "Description";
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
                        Form frm = new Master.Transporter(row.Cells[0].Value.ToString());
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

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            deletedata();
            LoadGrid();  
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
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show(ex.Message); 
            }
            return true;
        }

        private void gv_display_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gv_display.RowCount > 0 && button2.Visible && button2.Enabled)
                {
                    DataGridViewRow row = gv_display.CurrentRow;
                    if (row.Cells[0] != null)
                    {
                        Form frm = new Master.Transporter(row.Cells[0].Value.ToString());
                        frm.ShowDialog();
                        LoadGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                
              

            }
        }
        private void gv_display_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!deletedata())
            {
                e.Cancel = true;
            }
        }

        private void txtDiscription_TextChanged(object sender, EventArgs e)
        {
            try
            {
                LoadGrid();
            }
            catch (Exception ex)
            {
                
               
            }
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Reset();
        }
        private void Reset()
        {
            txtCode.Text = "";
            txtName.Text = "";
            txtDiscription.Text = "";
            LoadGrid();
        }

        private void FindTransporter_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
