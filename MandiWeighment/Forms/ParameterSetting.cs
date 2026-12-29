using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MandiWeighment.Data;
using sql_san;

namespace MandiWeighment.Weighments
{
    public partial class ParameterSetting : SForm
    {
        private readonly ParameterRepository param = new ParameterRepository();
        private int? controlId;
        private bool initializing = true;

        public ParameterSetting()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            txtconid.TextAlign = HorizontalAlignment.Left;
            txtconvalue.TextAlign = HorizontalAlignment.Left;
            cbParameterType.SelectedIndex = 0;
            san_form1.start();
            ApplyEditPermission();
            initializing = false;
            LoadGrid();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            Reset();
            txtconid.Focus();
        }

        private bool ValidateInput(out int id, out long value)
        {
            errorProvider1.Clear();
            bool valid = true;
            if (!int.TryParse(txtconid.Text.Trim(), out id))
            {
                errorProvider1.SetError(txtconid, "Enter a valid control ID.");
                valid = false;
            }
            if (!long.TryParse(txtconvalue.Text.Trim(), out value))
            {
                errorProvider1.SetError(txtconvalue, "Enter a valid control value.");
                valid = false;
            }
            if (txtDescription.Text.Trim().Length == 0)
            {
                errorProvider1.SetError(txtDescription, "Cannot be blank.");
                valid = false;
            }
            return valid;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ParameterRepository.CanEdit)
            {
                MessageBox.Show(this, "Only SU can modify parameter settings.");
                return;
            }
            int id;
            long value;
            if (!ValidateInput(out id, out value))
                return;
            long minimum, maximum;
            if (!GWControl.CheckValidate(id, value, out minimum, out maximum))
            {
                MessageBox.Show(this, "PARAMETER ID=>" + id + " VALUE IS=>" + value +
                    " IT SHOULD BE BETWEEN " + minimum + " TO " + maximum);
                return;
            }

            try
            {
                if (controlId.HasValue)
                {
                    if (controlId.Value != id)
                        throw new InvalidOperationException("The selected control ID has changed. Select the parameter again.");
                    param.Update(id, value, txtDescription.Text.Trim(), cbIsActive.Checked, txtStandard.Text.Trim());
                }
                else
                {
                    param.Insert(id, value, txtDescription.Text.Trim(), cbIsActive.Checked, txtStandard.Text.Trim());
                }

                GWControl.ApplyWeightParameter(id, value);
                MessageBox.Show(this, controlId.HasValue ? "Update Successfully" : "Added Successfully");
                Reset();
                LoadGrid();
                txtconid.Focus();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to save parameter: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message);
            }
            catch (OverflowException ex)
            {
                MessageBox.Show(this, "Invalid parameter value: " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(this, ex.Message);
            }
        }

        private void LoadGrid()
        {
            if (initializing)
                return;
            try
            {
                gv_dispaly.DataSource = param.GetData(cbParameterType.Text.ToUpperInvariant(), cbAll.Checked, txtSearchDesc.Text.Trim());
                gv_dispaly.Columns["con_id"].HeaderText = "Control ID";
                gv_dispaly.Columns["con_value"].HeaderText = "Control Value";
                gv_dispaly.Columns["con_standard"].HeaderText = "Standard Value";
                gv_dispaly.Columns["con_desc"].HeaderText = "Description";
                gv_dispaly.Columns["con_desc"].Width = 530;
                gv_dispaly.Columns["con_isactive"].HeaderText = "ISACTIVE";
                gv_dispaly.Columns["con_isactive"].Width = 530;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to load parameters: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message);
            }
        }

        private void Reset()
        {
            controlId = null;
            txtconid.Enabled = true;
            txtStandard.Enabled = true;
            txtDescription.Enabled = true;
            cbIsActive.Enabled = true;
            txtconid.Clear();
            txtconvalue.Clear();
            txtDescription.Clear();
            txtStandard.Clear();
            ApplyEditPermission();
        }

        private void ApplyEditPermission()
        {
            bool canEdit = ParameterRepository.CanEdit;
            btnSave.Enabled = canEdit;
            button3.Enabled = canEdit;
            txtconid.ReadOnly = !canEdit;
            txtconvalue.ReadOnly = !canEdit;
            txtStandard.ReadOnly = !canEdit;
            txtDescription.ReadOnly = !canEdit;
            cbIsActive.Enabled = canEdit;
        }

        private void gv_dispaly_DoubleClick_1(object sender, EventArgs e)
        {
            if (gv_dispaly.SelectedRows.Count == 0 || gv_dispaly.SelectedRows[0].IsNewRow)
                return;
            try
            {
                int id = Convert.ToInt32(gv_dispaly.SelectedRows[0].Cells["con_id"].Value);
                DataRow row = param.GetRow(id);
                if (row == null)
                    throw new InvalidOperationException("The selected parameter no longer exists.");
                controlId = id;
                txtconid.Text = row["con_id"].ToString();
                txtconvalue.Text = row["con_value"].ToString();
                txtDescription.Text = row["con_desc"].ToString();
                txtStandard.Text = row["con_standard"].ToString();
                cbIsActive.Checked = row["con_isactive"] != DBNull.Value && Convert.ToInt32(row["con_isactive"]) == 1;
                txtconid.Enabled = false;
                ApplyEditPermission();
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to load parameter: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, "Invalid parameter data: " + ex.Message);
            }
            catch (OverflowException ex)
            {
                MessageBox.Show(this, "Invalid parameter data: " + ex.Message);
            }
        }

        private void txtconid_Leave(object sender, EventArgs e)
        {
            int id;
            if (!ParameterRepository.CanEdit || controlId.HasValue || !int.TryParse(txtconid.Text.Trim(), out id))
                return;
            try
            {
                if (param.Exists(id))
                {
                    MessageBox.Show(this, "This Control ID Is Already Exists");
                    txtconid.Clear();
                    txtconid.Focus();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show(this, "Unable to check control ID: " + ex.Message);
            }
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e)
        {
            e.Cancel = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void cbAll_CheckedChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            LoadGrid();
        }
    }
}
