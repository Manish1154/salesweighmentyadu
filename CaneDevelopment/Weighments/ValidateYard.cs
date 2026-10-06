using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class ValidateYard : SForm
    {
        ClActionMenu AMenu = new ClActionMenu();
        ToolStripMenuItem menuitem;
        public static int ISModify = 0;
        public static int ISDelete = 0;
        VibrantLib.Classes.ValidateYard param = new VibrantLib.Classes.ValidateYard();
        public ValidateYard(ToolStripMenuItem menuitem)
        {
            InitializeComponent();
            this.menuitem = menuitem;
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            txtCounterID.TextAlign = HorizontalAlignment.Left;
            try
            {
                san_form1.start();
                DataSet dt = param.getModesGroup();
                if (dt.Tables[0].Rows.Count > 0)
                {
                    cbMode.DataSource = dt.Tables[0];
                    cbMode.DisplayMember = "GRP_NAME";
                    cbMode.ValueMember = "GRP_CODE";
                    LoadGrid();
                    cbMode.SelectedIndex = -1;
                }
                if (menuitem != null)
                {
                    string MenuItem = menuitem.Name;
                    if (Constr.currentuser.ToLower() == "su")
                    {
                        ISModify = 1; ISDelete = 1;
                    }
                    else
                    {

                        AMenu.getUserAction(MenuItem, Constr.currentuser, out ISModify, out ISDelete);
                    }
                }

            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
        }
        public bool validate()
        {
            errorProvider1.Clear();
            bool isvalidate = true;
            if (txtCounterID.Text.Trim() == "")
            {
                errorProvider1.SetError(txtCounterID, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbMode.SelectedIndex < 0)
            {
                errorProvider1.SetError(cbMode, "Cannot Be Blank");
                isvalidate = false;
            }
            if (txtMaxCount.Text.Trim() == "")
            {
                errorProvider1.SetError(txtMaxCount, "Cannot Be Blank");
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
                    int Found;
                    string Data = param.GetConterCount(txtCounterID.Text.Trim(), cbMode.SelectedValue.ToString());
                    int.TryParse(Data, out Found);
                    if (Found > 0)
                    {
                        if (MessageBox.Show("Do You Want To Update Data ?", "Update Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (param.UpdateData(txtCounterID.Text.Trim(), cbMode.SelectedValue.ToString(), txtMaxCount.Text.Trim()))
                            {
                                MessageBox.Show("Update Successfully");
                                Reset();
                                LoadGrid();
                                txtCounterID.Focus();
                                return;
                            }
                        }
                    }
                    if (ISModify != 1)
                    {
                        MessageBox.Show("Insert Not Allow");
                        return;
                    }
                    if (param.InsertData(txtCounterID.Text.Trim(), cbMode.SelectedValue.ToString(), txtMaxCount.Text.Trim()))
                    {
                        MessageBox.Show("Added Successfully");
                        Reset();
                        LoadGrid();
                        txtCounterID.Focus();
                    }
                }
            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
        }
        void LoadGrid()
        {
            try
            {
                gv_dispaly.DataSource = param.Getdata().Tables[0];
                gv_dispaly.Columns["k_id"].HeaderText = "Counter ID";
                gv_dispaly.Columns["k_kanta_name"].HeaderText = "Counter Name";
                gv_dispaly.Columns["k_kanta_name"].Width = 150;
                gv_dispaly.Columns["VY_MODE_GROUP"].HeaderText = "Group Code";
                gv_dispaly.Columns["GROUP_NAME"].HeaderText = "Group Name";
                gv_dispaly.Columns["GROUP_NAME"].Width = 150;
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
        private void Reset()
        {
            txtCounterID.Text = "";
            if (cbMode.Items.Count > 0)
            {
                cbMode.SelectedIndex = -1;
            }
            txtMaxCount.Text = "";
            txtCounterID.Enabled = true;
            cbMode.Enabled = true;
            btnSave.Text = "Save";
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            if (ISDelete != 1)
            {
                MessageBox.Show("Delete Not Allow");
                e.Cancel = true;
                return;
            }
            if (!deletedata())
            {
                e.Cancel = true;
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


                        string CounterID = row.Cells[0].Value.ToString();
                        string ModeCode = row.Cells[2].Value.ToString();
                        if (MessageBox.Show("Do You Want To Delete Data ?", "Delete Confirmation", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                        {
                            if (param.DeleteData(CounterID, ModeCode))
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
        private void txtCounterID_DoubleClick(object sender, EventArgs e)
        {
            CounterHelp();
        }

        private void txtCounterID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F1)
            {
                CounterHelp();
            }
        }
        void CounterHelp()
        {

            DataTable dt = VibrantLib.Classes.oracle.OracleDb.get_Table("SELECT k_id,k_kanta_name FROM kanta order by k_id", Constr.constr);
            helpdialog hvr = new helpdialog(dt, txtCounterID, 1);
            hvr.ShowDialog();

        }

        private void txtCounterID_Leave(object sender, EventArgs e)
        {
            if (txtCounterName.Text.Trim() == "" && txtCounterID.Text.Trim() != "")
            {
                MessageBox.Show("Counter Not Valid");
                txtCounterID.Text = "";
                txtCounterID.Focus();
            }
        }

        private void txtCounterID_TextChanged(object sender, EventArgs e)
        {
            txtCounterName.Text = param.GetCounterName(txtCounterID.Text);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void gv_dispaly_DoubleClick(object sender, EventArgs e)
        {
            try
            {
                if (gv_dispaly.SelectedRows.Count > 0)
                {
                    DataGridViewRow row = this.gv_dispaly.SelectedRows[0];
                    txtCounterID.Text = row.Cells["k_id"].Value.ToString();
                    cbMode.SelectedValue = row.Cells["VY_MODE_GROUP"].Value.ToString();
                    txtMaxCount.Text = row.Cells["MAX LIMIT"].Value.ToString();
                    txtCounterID.Enabled = false;
                    cbMode.Enabled = false;
                    btnSave.Text = "Update";
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }
    }
}
