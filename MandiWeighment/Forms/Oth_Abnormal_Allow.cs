using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MandiWeighment.Data;
using sql_san;

namespace MandiWeighment.Forms
{
    public partial class Oth_Abnormal_Allow : SForm
    {
        private readonly AbnormalRepository repository = new AbnormalRepository();
        private int selectedReason;

        public Oth_Abnormal_Allow()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            Text = "Mandi Abnormal Approval";
            txtSugarDiff.Visible = false;
            lblSugarWeightLabel.Visible = false;
            tabControl1.TabPages.Remove(tabPage2);
            gv_dispaly.ReadOnly = true;
            Run(LoadGrid);
        }

        private void LoadGrid()
        {
            ResetSelection();
            gv_dispaly.DataSource = repository.GetRequests();
            gv_dispaly.Columns["AW_DOC_NO"].HeaderText = "Abnormal Document";
            gv_dispaly.Columns["AW_WB_NO"].HeaderText = "Weighbridge";
            gv_dispaly.Columns["AW_REASON"].HeaderText = "Reason Code";
            gv_dispaly.Columns["AW_DATE_TIME"].HeaderText = "Date / Time";
            gv_dispaly.Columns["AW_TRUCK"].HeaderText = "Vehicle";
            gv_dispaly.Columns["AW_FST_REMARKS"].HeaderText = "Details / ANPR Vehicle";
            gv_dispaly.Columns["AW_REF_DOC_NO"].HeaderText = "Reference";
            gv_dispaly.Columns["AW_ACTION"].HeaderText = "Action (0 pending, 1 approved)";
            gv_dispaly.Columns["ABR_REASON"].HeaderText = "Reason";
            gv_dispaly.Columns["AW_UP_DATE"].HeaderText = "Updated";
        }

        private void ResetSelection()
        {
            selectedReason = 0;
            txtDocNo.Clear();
            txtDetails.Clear();
            txtReason.Clear();
            txtDateTime.Clear();
            txtCounterNo.Clear();
            txtRefNo.Clear();
            txtCentre.Clear();
            txtAppBy.Clear();
            txtAppName.Clear();
            txtRemark.Clear();
        }

        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            if (gv_dispaly.SelectedRows.Count != 1)
                return;
            DataGridViewRow row = gv_dispaly.SelectedRows[0];
            if (Convert.ToInt32(row.Cells["AW_ACTION"].Value) != 0)
            {
                MessageBox.Show("Action has already been taken.");
                return;
            }
            ResetSelection();
            selectedReason = Convert.ToInt32(row.Cells["AW_REASON"].Value);
            txtDocNo.Text = Convert.ToString(row.Cells["AW_DOC_NO"].Value);
            txtCounterNo.Text = Convert.ToString(row.Cells["AW_WB_NO"].Value);
            txtReason.Text = Convert.ToString(row.Cells["ABR_REASON"].Value);
            txtDetails.Text = Convert.ToString(row.Cells["AW_FST_REMARKS"].Value);
            txtDateTime.Text = Convert.ToString(row.Cells["AW_DATE_TIME"].Value);
            txtRefNo.Text = Convert.ToString(row.Cells["AW_REF_DOC_NO"].Value);
            txtCentre.Text = Convert.ToString(row.Cells["AW_TRUCK"].Value);
            txtAppBy.Focus();
        }

        private void txtAppBy_TextChanged(object sender, EventArgs e)
        {
            txtAppName.Clear();
        }

        private void txtAppBy_Leave(object sender, EventArgs e)
        {
            if (txtAppBy.Text.Trim().Length != 0)
                Run(delegate { ValidateEmployee(); });
        }

        private int ValidateEmployee()
        {
            int employee;
            if (!int.TryParse(txtAppBy.Text.Trim(), out employee) || employee <= 0)
                throw new InvalidOperationException("Enter a valid numeric employee code.");
            string name = repository.GetEmployeeName(employee);
            if (string.IsNullOrWhiteSpace(name))
                throw new InvalidOperationException("Employee code not found in Other Weighment.");
            txtAppName.Text = name;
            return employee;
        }

        private void Decide(bool approve)
        {
            long document;
            int weighbridge;
            if (!long.TryParse(txtDocNo.Text, out document) ||
                !int.TryParse(txtCounterNo.Text, out weighbridge) || selectedReason == 0)
                throw new InvalidOperationException("Select a pending Mandi request first.");
            int employee = ValidateEmployee();
            string action = approve ? "approve" : "disapprove";
            if (MessageBox.Show("Do you want to " + action + " this request?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;
            repository.Decide(document, weighbridge, selectedReason, employee, txtRemark.Text, approve);
            MessageBox.Show("Request " + (approve ? "approved." : "disapproved."));
            LoadGrid();
        }

        private void btnSave_Click(object sender, EventArgs e) { Run(delegate { Decide(true); }); }
        private void button1_Click(object sender, EventArgs e) { Run(delegate { Decide(false); }); }
        private void button3_Click(object sender, EventArgs e) { Run(LoadGrid); }
        private void btnDelete_Click(object sender, EventArgs e) { Close(); }
        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e) { e.Cancel = true; }

        private void Run(Action operation)
        {
            try { operation(); }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
        }
    }
}
