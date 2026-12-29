using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;

namespace CaneDevelopment.Weighments.Other
{
    public partial class OtherWeighmentBackup : SForm
    {
        private int? selectedToken;

        public OtherWeighmentBackup()
        {
            InitializeComponent();
        }

        private void SearchChanged(object sender, EventArgs e)
        {
            resultsGrid.DataSource = null;
            ClearDetails();
        }

        private void Search_Click(object sender, EventArgs e)
        {
            resultsGrid.DataSource = null;
            ClearDetails();
            string doNumber = txtDoNumber.Text.Trim();
            string tokenText = txtTokenNumber.Text.Trim();
            int token;
            if (doNumber.Length == 0 && tokenText.Length == 0)
            {
                MessageBox.Show("Enter a DO Number or Token Number.");
                return;
            }
            if (tokenText.Length > 0 && !int.TryParse(tokenText, out token))
            {
                MessageBox.Show("Enter a valid Token Number.");
                return;
            }
            if (doNumber.Length > 12)
            {
                MessageBox.Show("DO Number cannot exceed 12 characters.");
                return;
            }

            const string query = @"SELECT c.OTH_NO, c.OTHER_IGP, c.OTH_ITEM AS IT_CODE, i.IT_DESC,
c.OTH_TRUCK, v.VD_NAME, CASE WHEN c.OTH_WMNT_TYPE = 1 THEN 'Outward' ELSE 'Inward' END AS WTTYPE,
FORMAT(c.OTH_TOKEN_DATE, 'dd/MM/yyyy') AS TOKEN_DATE, tokuser.user_name AS TOKEN_USER,
FORMAT(c.OTH_GROSS_DATE, 'dd/MM/yyyy') AS GROSS_DATE, grsuser.user_name AS GROSS_USER,
FORMAT(c.OTH_TARE_DATE, 'dd/MM/yyyy') AS TARE_DATE, trsuser.user_name AS TARE_USER,
c.OTH_GROSS, c.OTH_TARE,
CASE WHEN c.OTH_TARE > 0 AND c.OTH_GROSS > 0 THEN c.OTH_GROSS - c.OTH_TARE ELSE 0 END AS NETW,
CASE WHEN c.OTH_CANCEL <> 0 THEN 'CANCELLED' ELSE '' END AS CANCEL_STATUS
FROM dbo.VIB_OTHER_CANE AS c
LEFT JOIN VIB_OTHER_ITEM AS i ON c.OTH_ITEM = i.IT_CODE
LEFT JOIN VIB_OTH_VENDOR AS v ON c.OTH_SUPPLIER = v.VD_CODE
LEFT JOIN VIBusers AS tokuser ON RTRIM(LTRIM(c.OTH_TOKEN_OPER)) = RTRIM(LTRIM(tokuser.user_login))
LEFT JOIN VIBusers AS grsuser ON RTRIM(LTRIM(c.OTH_GROSS_OPER)) = RTRIM(LTRIM(grsuser.user_login))
LEFT JOIN VIBusers AS trsuser ON RTRIM(LTRIM(c.OTH_TARE_OPER)) = RTRIM(LTRIM(trsuser.user_login))
WHERE (@Token IS NULL OR c.OTH_NO = @Token)
  AND (@DoNumber IS NULL OR c.OTHER_IGP = @DoNumber)
ORDER BY c.OTH_NO";

            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                using (SqlCommand command = new SqlCommand(query, connection))
                using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                {
                    command.Parameters.Add("@Token", SqlDbType.Int).Value =
                        tokenText.Length == 0 ? (object)DBNull.Value : int.Parse(tokenText);
                    command.Parameters.Add("@DoNumber", SqlDbType.VarChar, 12).Value =
                        doNumber.Length == 0 ? (object)DBNull.Value : doNumber;
                    DataTable matches = new DataTable();
                    adapter.Fill(matches);
                    if (matches.Rows.Count == 0)
                    {
                        MessageBox.Show("No matching weighment found.");
                        return;
                    }
                    resultsGrid.DataSource = matches;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Search failed: " + ex.Message);
            }
        }

        private void ResultsGrid_SelectionChanged(object sender, EventArgs e)
        {
            ClearDetails();
            if (resultsGrid.SelectedRows.Count != 1)
                return;
            DataRowView selected = resultsGrid.SelectedRows[0].DataBoundItem as DataRowView;
            if (selected == null)
                return;

            DataRow row = selected.Row;
            selectedToken = Convert.ToInt32(row["OTH_NO"]);
            txtDetailToken.Text = row["OTH_NO"].ToString().Trim();
            txtDetailDo.Text = row["OTHER_IGP"].ToString().Trim();
            txtItemCode.Text = row["IT_CODE"].ToString().Trim();
            txtItem.Text = row["IT_DESC"].ToString().Trim();
            txtTruck.Text = row["OTH_TRUCK"].ToString().Trim();
            txtSupplier.Text = row["VD_NAME"].ToString().Trim();
            txtType.Text = row["WTTYPE"].ToString().Trim();
            txtTokenDate.Text = row["TOKEN_DATE"].ToString().Trim();
            txtTokenUser.Text = row["TOKEN_USER"].ToString().Trim();
            txtGrossDate.Text = row["GROSS_DATE"].ToString().Trim();
            txtGrossUser.Text = row["GROSS_USER"].ToString().Trim();
            txtGross.Text = row["OTH_GROSS"].ToString().Trim();
            txtTareDate.Text = row["TARE_DATE"].ToString().Trim();
            txtTareUser.Text = row["TARE_USER"].ToString().Trim();
            txtTare.Text = row["OTH_TARE"].ToString().Trim();
            txtNet.Text = row["NETW"].ToString().Trim();
            txtStatus.Text = row["CANCEL_STATUS"].ToString().Trim();
            btnBackup.Enabled = true;
        }

        private void ClearDetails()
        {
            selectedToken = null;
            btnBackup.Enabled = false;
            foreach (Control control in detailsLayout.Controls)
            {
                TextBox textBox = control as TextBox;
                if (textBox != null)
                    textBox.Clear();
            }
        }

        private void Backup_Click(object sender, EventArgs e)
        {
            if (!selectedToken.HasValue)
            {
                MessageBox.Show("Select a weighment to move.");
                return;
            }

            int original = selectedToken.Value;
            long backup = long.Parse(original.ToString(CultureInfo.InvariantCulture) + "99", CultureInfo.InvariantCulture);
            string movedBy = Constr.currentuser == null ? "" : Constr.currentuser.Trim();
            if (movedBy.Length == 0 || movedBy.Length > 128)
            {
                MessageBox.Show("A valid logged-in user is required to move a weighment.");
                return;
            }
            if (MessageBox.Show("Move token " + original + " to backup token " + backup +
                "?\nThe current record will be deleted from the original table.",
                "Confirm move", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                return;

            const string query = @"
IF EXISTS (SELECT 1 FROM sys.foreign_keys
    WHERE referenced_object_id = OBJECT_ID(N'dbo.VIB_OTHER_CANE')
      AND is_disabled = 0 AND delete_referential_action <> 0)
    THROW 50002, 'Move blocked: a cascading delete relationship can change related records. Contact your database administrator.', 1;
DECLARE @columns nvarchar(max), @values nvarchar(max), @sql nvarchar(max);
SELECT @columns = STUFF((SELECT ',' + QUOTENAME(name)
    FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.VIB_OTHER_CANE')
    ORDER BY column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 1, ''),
 @values = STUFF((SELECT ',' + CASE WHEN name = 'OTH_NO' THEN '@Backup'
    ELSE 'deleted.' + QUOTENAME(name) END
    FROM sys.columns WHERE object_id = OBJECT_ID(N'dbo.VIB_OTHER_CANE')
    ORDER BY column_id FOR XML PATH(''), TYPE).value('.', 'nvarchar(max)'), 1, 1, '');
IF @columns IS NULL OR @values IS NULL
    THROW 50000, 'Source table dbo.VIB_OTHER_CANE was not found.', 1;
SET @sql = N'DELETE s
    OUTPUT ' + @values + N', @MovedBy, SYSDATETIME()
    INTO dbo.VIB_OTHER_CANE_BACKUP (' + @columns + N', OTH_MOVED_BY, OTH_MOVED_DATE)
    FROM dbo.VIB_OTHER_CANE AS s WHERE s.OTH_NO = @Original;
    SET @MovedCount = @@ROWCOUNT;';
EXEC sys.sp_executesql @sql,
    N'@Original int, @Backup bigint, @MovedBy nvarchar(128), @MovedCount int OUTPUT',
    @Original, @Backup, @MovedBy, @MovedCount OUTPUT;";

            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                {
                    connection.Open();
                    using (SqlTransaction transaction = connection.BeginTransaction())
                    using (SqlCommand command = new SqlCommand(query, connection, transaction))
                    {
                        command.Parameters.Add("@Original", SqlDbType.Int).Value = original;
                        command.Parameters.Add("@Backup", SqlDbType.BigInt).Value = backup;
                        command.Parameters.Add("@MovedBy", SqlDbType.NVarChar, 128).Value = movedBy;
                        SqlParameter movedCount = command.Parameters.Add("@MovedCount", SqlDbType.Int);
                        movedCount.Direction = ParameterDirection.Output;
                        command.ExecuteNonQuery();
                        if (Convert.ToInt32(movedCount.Value) != 1)
                        {
                            transaction.Rollback();
                            MessageBox.Show("The source record no longer exists. Search again.");
                            SearchChanged(sender, e);
                            return;
                        }
                        transaction.Commit();
                    }
                }
                SearchChanged(sender, e);
                MessageBox.Show("Weighment moved to backup Token Number " + backup + ".");
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MessageBox.Show("A duplicate key prevented the move. Check backup Token Number " + backup + ". The original was not deleted.");
                else
                    MessageBox.Show("Move failed or its result could not be confirmed. Check both tables before retrying: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show("Move failed or its result could not be confirmed. Check both tables before retrying: " + ex.Message);
            }
        }

        private void Exit_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
