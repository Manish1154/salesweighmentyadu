using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using MandiWeighment.Data;
using sql_san;

namespace MandiWeighment.Forms
{
    public partial class Oth_AbnormalRights : SForm
    {
        private readonly AbnormalRepository repository = new AbnormalRepository();
        private string loadedUser;

        public Oth_AbnormalRights()
        {
            InitializeComponent();
        }

        private void ParameterSetting_Load(object sender, EventArgs e)
        {
            if (!ParameterRepository.CanEdit)
            {
                MessageBox.Show("Only SU can manage Mandi abnormal rights.");
                Close();
                return;
            }
            Text = "Mandi Abnormal Rights";
            gv_dispaly.AutoGenerateColumns = true;
        }

        private void txtUserCode_TextChanged(object sender, EventArgs e)
        {
            loadedUser = null;
            txtName.Clear();
            gv_dispaly.DataSource = null;
        }

        private void txtconid_Leave(object sender, EventArgs e)
        {
            if (txtUserCode.Text.Trim().Length == 0)
                return;
            Run(delegate
            {
                string user = txtUserCode.Text.Trim();
                string name = repository.GetUserName(user);
                if (string.IsNullOrWhiteSpace(name))
                    throw new InvalidOperationException("Mandi user not found or inactive.");
                DataTable rights = repository.GetRights(user);
                rights.Columns["CHECK"].ReadOnly = false;
                gv_dispaly.DataSource = rights;
                gv_dispaly.Columns["CODE"].ReadOnly = true;
                gv_dispaly.Columns["REASON"].ReadOnly = true;
                gv_dispaly.Columns["CODE"].Width = 60;
                gv_dispaly.Columns["REASON"].Width = 350;
                gv_dispaly.Columns["CHECK"].HeaderText = "Is Active";
                txtName.Text = name;
                loadedUser = user;
            });
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Run(delegate
            {
                if (loadedUser == null || !string.Equals(loadedUser, txtUserCode.Text.Trim(), StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("Enter a valid Mandi user first.");
                if (!gv_dispaly.EndEdit())
                    throw new InvalidOperationException("Finish editing the selected right.");
                List<int> reasons = new List<int>();
                foreach (DataGridViewRow row in gv_dispaly.Rows)
                    if (Convert.ToBoolean(row.Cells["CHECK"].Value))
                        reasons.Add(Convert.ToInt32(row.Cells["CODE"].Value));
                if (MessageBox.Show("Update this user's Mandi abnormal rights?", "Confirm",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;
                repository.SaveRights(loadedUser, reasons);
                MessageBox.Show("Mandi abnormal rights updated.");
            });
        }

        private void gv_dispaly_UserDeletingRow(object sender, DataGridViewRowCancelEventArgs e) { e.Cancel = true; }
        private void btnDelete_Click(object sender, EventArgs e) { Close(); }

        private void Run(Action operation)
        {
            try { operation(); }
            catch (SqlException ex) { MessageBox.Show("Database error: " + ex.Message); }
            catch (InvalidOperationException ex) { MessageBox.Show(ex.Message); }
            catch (ArgumentException ex) { MessageBox.Show(ex.Message); }
        }
    }
}
