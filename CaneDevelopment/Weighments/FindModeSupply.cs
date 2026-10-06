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
    public partial class FindModeSupply : SForm
    {
         VibrantLib.Classes.ModeOfSupply Mod = new  VibrantLib.Classes.ModeOfSupply();  
        public FindModeSupply()
        {
            InitializeComponent();  
        }

        private void LoadGrid()
        {
            DataSet ds;  
            ds = Mod.selectModeSupplyAll(txtCode.Text.Trim(),txtName.Text.Trim(),txtDescription.Text.Trim());  
            dataGridView1.DataSource = ds.Tables[0].DefaultView;
            dataGridView1.Columns["md_code"].HeaderText = "Code";
            dataGridView1.Columns["md_name"].HeaderText = "Name";
            dataGridView1.Columns["md_hname"].HeaderText = "Hindi Name";
            dataGridView1.Columns["md_Discription"].HeaderText = "Discription";            
            dataGridView1.Columns["md_qty"].HeaderText = "Std Weight";
            dataGridView1.Columns["md_no_pu"].HeaderText = "Cart Purchy";
            dataGridView1.Columns["md_minqty"].HeaderText = "Min Weight";
            dataGridView1.Columns["md_min_Gr"].HeaderText = "Min Gross Weight";
            dataGridView1.Columns["md_maxqty"].HeaderText = "Max Gross Weight";
            dataGridView1.Columns["md_min_tr"].HeaderText = "Min Tare Weight";

        }

        private void FindModeSupply_Load(object sender, EventArgs e)
        {
            try
            {
                Mod.TableName = "Mode";
                LoadGrid();
                

            }
            catch (Exception ex) {}
        }


        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            try
            {
                Form obj = new Master.ModeOfSupply();
                obj.ShowDialog();
                LoadGrid();
            }
            catch (Exception ex) {}
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0 && button2.Visible && button2.Enabled)
                {
                    DataGridViewRow row = this.dataGridView1.SelectedRows[0];
                    string a = row.Cells["md_code"].Value.ToString();
                    ModeOfSupply frm = new ModeOfSupply(a);
                    frm.ShowDialog();
                    LoadGrid();
                }
            }
            catch (Exception ex) {}
        }

        public bool remove()
        {
            if (dataGridView1.SelectedRows.Count > 0 && button3.Visible && button3.Enabled)
            {
                DataGridViewRow row = this.dataGridView1.SelectedRows[0];
                string a = row.Cells["md_code"].Value.ToString();  
                Mod.deleteby(a);  
                if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (Mod.Delete())
                    {
                        MessageBox.Show("Deleted Successfully");  
                    }
                }
                else
                {
                    MessageBox.Show("Cancele");  
                    return false;  
                }
            }
            else { return false; }

            return true;  
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            remove();  
            LoadGrid();  
        }

        private void Reset()
        {
            txtCode.Text = "";  
            txtName.Text = "";  
            txtDescription.Text = "";  
            LoadGrid();  
        }
        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            Reset();  
        }

        private void txtCode_TextChanged(object sender, EventArgs e)
        {
            LoadGrid();  
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            LoadGrid();  
        }

        private void txtDescription_TextChanged(object sender, EventArgs e)
        {
            LoadGrid();                                     
        }

        private void dataGridView1_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (!remove())
            {
                e.Cancel = true;  
            }
        }

        private void dataGridView1_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0 && button2.Visible && button2.Enabled)
                {
                    DataGridViewRow row = this.dataGridView1.SelectedRows[0];
                    string a = row.Cells["md_code"].Value.ToString();
                    ModeOfSupply frm = new ModeOfSupply(a);
                    frm.ShowDialog();
                    LoadGrid();
                }
            }
        catch(Exception ex) {  }
       }
        private void FindModeSupply_FormClosed(object sender, FormClosedEventArgs e)
        {

            
        }
    }
}
