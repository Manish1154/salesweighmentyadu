using System;
using System.ComponentModel;
using System.Data;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;
using VibrantLib.Classes.Weighment;

namespace CaneDevelopment.Weighments.Other
{
    public partial class Oth_AutoToken : SForm
    {
        AutoToken_BL objBL = new AutoToken_BL();
        OtherWeightment_BL objOthBL = new OtherWeightment_BL();
        private int selectedAtId = -1;

        public Oth_AutoToken()
        {
            InitializeComponent();
        }

        private void Oth_AutoToken_Load(object sender, EventArgs e)
        {
            try
            {
                if (san_form1 != null)
                {
                    san_form1.start();
                }
                LoadItemCombo();
                LoadAutoTokenData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Load Item data to combo box
        /// </summary>
        private void LoadItemCombo()
        {
            try
            {
                DataTable dtItem = objBL.GetItemList();
                if (dtItem != null && dtItem.Rows.Count > 0)
                {
                    cbItem.DataSource = dtItem;
                    cbItem.DisplayMember = "IT_DESC";
                    cbItem.ValueMember = "IT_CODE";
                    cbItem.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading items: " + ex.Message);
            }
        }

        private void LoadAutoTokenData()
        {
            try
            {
                DataTable dt = objBL.GetAllAutoTokens();
                dgvAutoToken.DataSource = dt;
                lblTotal.Text = "Total Records: " + dt.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading auto tokens: " + ex.Message);
            }
        }

        /// <summary>
        /// Format data grid appearance
        /// </summary>
        private void FormatDataGrid()
        {
            try
            {
                dgvAutoToken.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                
                // Ensure all rows are visible
                foreach (DataGridViewRow row in dgvAutoToken.Rows)
                {
                    row.Height = 25;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error formatting grid: " + ex.Message);
            }
        }

        /// <summary>
        /// Validate form inputs
        /// </summary>
        private bool ValidateForm()
        {
            errorProvider1.Clear();
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtVehicleNo.Text))
            {
                errorProvider1.SetError(txtVehicleNo, "Vehicle No is required");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtUHFID.Text))
            {
                errorProvider1.SetError(txtUHFID, "UHF ID is required");
                isValid = false;
            }

            if (cbItem.SelectedIndex < 0 || cbItem.SelectedValue == null)
            {
                errorProvider1.SetError(cbItem, "Item Code is required");
                isValid = false;
            }

            return isValid;
        }

        /// <summary>
        /// Clear all form fields
        /// </summary>
        private void ClearForm()
        {
            txtVehicleNo.Text = "";
            txtUHFID.Text = "";
            cbItem.SelectedIndex = -1;
            chkEnabled.Checked = true;
            selectedAtId = -1;
            btnDelete.Enabled = false;
            btnSave.Text = "Save";
            errorProvider1.Clear();
            txtVehicleNo.Focus();
        }

        /// <summary>
        /// Save or Update Auto Token
        /// </summary>
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateForm())
                    return;

                string errorMsg = "";
                bool success = false;

                if (selectedAtId == -1)
                {
                    // Add new record
                    success = objBL.AddAutoToken(
                        txtVehicleNo.Text.Trim(),
                        txtUHFID.Text.Trim(),
                        cbItem.SelectedValue.ToString(),
                        chkEnabled.Checked,
                        out errorMsg
                    );

                    if (success)
                    {
                        MessageBox.Show("Auto Token added successfully!");
                        ClearForm();
                        LoadAutoTokenData();
                    }
                    else
                    {
                        MessageBox.Show("Error adding Auto Token: " + errorMsg);
                    }
                }
                else
                {
                    // Update existing record
                    success = objBL.UpdateAutoToken(
                        selectedAtId,
                        txtVehicleNo.Text.Trim(),
                        txtUHFID.Text.Trim(),
                        cbItem.SelectedValue.ToString(),
                        chkEnabled.Checked,
                        out errorMsg
                    );

                    if (success)
                    {
                        MessageBox.Show("Auto Token updated successfully!");
                        ClearForm();
                        LoadAutoTokenData();
                    }
                    else
                    {
                        MessageBox.Show("Error updating Auto Token: " + errorMsg);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Clear button click
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /// <summary>
        /// Delete button click
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedAtId == -1)
                {
                    MessageBox.Show("Please select a record to delete");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this record?",
                    "Delete Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    string errorMsg = "";
                    if (objBL.DeleteAutoToken(selectedAtId, out errorMsg))
                    {
                        MessageBox.Show("Auto Token deleted successfully!");
                        ClearForm();
                        LoadAutoTokenData();
                    }
                    else
                    {
                        MessageBox.Show("Error deleting Auto Token: " + errorMsg);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        /// <summary>
        /// Grid row double click to edit
        /// </summary>
        private void dgvAutoToken_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0)
                    return;

                DataGridViewRow row = dgvAutoToken.Rows[e.RowIndex];
                DataRowView rowData = row.DataBoundItem as DataRowView;
                if (rowData == null)
                {
                    MessageBox.Show("The selected auto token record is not available.");
                    return;
                }

                ClearForm();
                cbItem.SelectedValue = rowData["AT_ITEM_CODE"];
                if (cbItem.SelectedIndex < 0)
                {
                    MessageBox.Show("The item for this record is not available in the item list.");
                    return;
                }

                int atId = Convert.ToInt32(row.Cells["ColID"].Value);
                txtVehicleNo.Text = row.Cells["ColVehicleNo"].Value.ToString();
                txtUHFID.Text = row.Cells["ColUHFID"].Value.ToString();
                chkEnabled.Checked = Convert.ToBoolean(row.Cells["ColEnabled"].Value);

                selectedAtId = atId;
                btnDelete.Enabled = true;
                btnSave.Text = "Update";
                txtVehicleNo.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading record: " + ex.Message);
            }
        }

        /// <summary>
        /// Read UHF from card reader
        /// </summary>
        private void btnReadUHF_Click(object sender, EventArgs e)
        {
            try
            {
                // Read UHF card number from card reader
                string cardnumber = GWControl.getUHF1();
                
                if (cardnumber.Length < 5)
                {
                    MessageBox.Show("Please place the card on the reader");
                    return;
                }

                txtUHFID.Text = cardnumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error reading UHF: " + ex.Message);
            }
        }

        /// <summary>
        /// Clear UHF field
        /// </summary>
        private void btnClearUHF_Click(object sender, EventArgs e)
        {
            txtUHFID.Text = "";
            txtUHFID.Focus();
        }
    }
}
