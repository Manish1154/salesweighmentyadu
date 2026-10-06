using sql_san;
using System;
using System.Data;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments
{
    public partial class ValidateCounter : SForm
    {
        VibrantLib.Classes.ValidateCounter param = new VibrantLib.Classes.ValidateCounter();
        public ValidateCounter()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            txtCounterID.TextAlign = HorizontalAlignment.Left;
            try
            {
                san_form1.start();
                DataSet dt = param.getModes();
                if (dt.Tables[0].Rows.Count > 0)
                {
                    cbMode.DataSource = dt.Tables[0];
                    cbMode.DisplayMember = "MD_NAME";
                    cbMode.ValueMember = "MD_CODE";
                    LoadGrid();
                    cbMode.SelectedIndex = -1;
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
            if (txtCounterID.Text == "")
            {
                errorProvider1.SetError(txtCounterID, "Cannot Be Blank");
                isvalidate = false;
            }
            if (cbMode.SelectedIndex < 0)
            {
                errorProvider1.SetError(cbMode, "Cannot Be Blank");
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
                        MessageBox.Show("Mapping Alreadey Found");
                        return;
                    }
                    if (param.InsertData(txtCounterID.Text.Trim(), cbMode.SelectedValue.ToString()))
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
                gv_dispaly.Columns["md_code"].HeaderText = "Mode Code";
                gv_dispaly.Columns["md_name"].HeaderText = "Mode Name";
                gv_dispaly.Columns["md_name"].Width = 150;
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
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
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
    }
}
