using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class AutoToken_BL
    {
        /// <summary>
        /// Get all auto token records
        /// </summary>
        public DataTable GetAllAutoTokens()
        {
            string Query = @"SELECT AT_ID, AT_VEHICLE_NO, AT_UHF_ID, AT_ITEM_CODE,
CONCAT(AT_ITEM_CODE, ' - ', COALESCE(IT_DESC, '[item not found]'), ' - ',
    CASE IT_INOUT WHEN 1 THEN 'Outward' WHEN 2 THEN 'Inward' ELSE 'Unknown' END) AS AT_ITEM_DISPLAY,
CAST(AT_ENABLED AS bit) AS AT_ENABLED, AT_CREATED_DATE, AT_CREATED_BY
FROM VIB_AUTO_TOKEN
LEFT JOIN VIB_OTHER_ITEM ON IT_CODE = cast(AT_ITEM_CODE as int)
ORDER BY AT_CREATED_DATE DESC";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        /// <summary>
        /// Get auto token by vehicle number
        /// </summary>
        public DataRow GetAutoTokenByVehicle(string vehicleNo)
        {
            return GetAutoToken("AT_VEHICLE_NO", vehicleNo);
        }

        /// <summary>
        /// Get auto token by UHF ID
        /// </summary>
        public DataRow GetAutoTokenByUHF(string uhfId)
        {
            return GetAutoToken("AT_UHF_ID", uhfId);
        }

        private DataRow GetAutoToken(string column, string value)
        {
            string query = "SELECT AT_ID, AT_VEHICLE_NO, AT_UHF_ID, AT_ITEM_CODE, AT_ENABLED FROM VIB_AUTO_TOKEN WHERE " + column + " = @value AND AT_ENABLED = 1";
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.AddWithValue("@value", value.Trim());
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table.Rows.Count > 0 ? table.Rows[0] : null;
            }
        }

        /// <summary>
        /// Add new auto token record
        /// </summary>
        public bool AddAutoToken(string vehicleNo, string uhfId, string itemCode, bool isEnabled, out string errorMsg)
        {
            errorMsg = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                {
                    connection.Open();
                    if (!CheckDuplicates(connection, vehicleNo, uhfId, null, out errorMsg))
                        return false;

                    string query = "INSERT INTO VIB_AUTO_TOKEN (AT_VEHICLE_NO, AT_UHF_ID, AT_ITEM_CODE, AT_ENABLED, AT_CREATED_DATE, AT_CREATED_BY) VALUES (@vehicle, @uhf, @item, @enabled, GETDATE(), @user); SELECT @@ROWCOUNT";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        AddTokenParameters(command, vehicleNo, uhfId, itemCode, isEnabled);
                        command.Parameters.AddWithValue("@user", (object)Constr.currentuser ?? DBNull.Value);
                        if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                        {
                            errorMsg = "The auto token was not added.";
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Update existing auto token record
        /// </summary>
        public bool UpdateAutoToken(int atId, string vehicleNo, string uhfId, string itemCode, bool isEnabled, out string errorMsg)
        {
            errorMsg = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                {
                    connection.Open();
                    if (!CheckDuplicates(connection, vehicleNo, uhfId, atId, out errorMsg))
                        return false;

                    string query = "UPDATE VIB_AUTO_TOKEN SET AT_VEHICLE_NO = @vehicle, AT_UHF_ID = @uhf, AT_ITEM_CODE = @item, AT_ENABLED = @enabled WHERE AT_ID = @id; SELECT @@ROWCOUNT";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        AddTokenParameters(command, vehicleNo, uhfId, itemCode, isEnabled);
                        command.Parameters.AddWithValue("@id", atId);
                        if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                        {
                            errorMsg = "The auto token was not found or was not updated.";
                            return false;
                        }
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
                return false;
            }
        }

        private static bool CheckDuplicates(SqlConnection connection, string vehicleNo, string uhfId, int? atId, out string errorMsg)
        {
            string query = "SELECT COUNT(*) FROM VIB_AUTO_TOKEN WHERE {0} = @value AND (@id IS NULL OR AT_ID <> @id)";
            using (SqlCommand command = new SqlCommand(string.Format(query, "AT_VEHICLE_NO"), connection))
            {
                command.Parameters.AddWithValue("@value", vehicleNo.Trim());
                command.Parameters.Add("@id", SqlDbType.Int).Value = (object)atId ?? DBNull.Value;
                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                {
                    errorMsg = "Vehicle Number already exists in Auto Token.";
                    return false;
                }

                command.CommandText = string.Format(query, "AT_UHF_ID");
                command.Parameters["@value"].Value = uhfId.Trim();
                if (Convert.ToInt32(command.ExecuteScalar()) > 0)
                {
                    errorMsg = "UHF ID already exists in Auto Token.";
                    return false;
                }
            }
            errorMsg = "";
            return true;
        }

        private static void AddTokenParameters(SqlCommand command, string vehicleNo, string uhfId, string itemCode, bool isEnabled)
        {
            command.Parameters.AddWithValue("@vehicle", vehicleNo.Trim());
            command.Parameters.AddWithValue("@uhf", uhfId.Trim());
            command.Parameters.AddWithValue("@item", itemCode.Trim());
            command.Parameters.AddWithValue("@enabled", isEnabled);
        }

        /// <summary>
        /// Delete auto token record
        /// </summary>
        public bool DeleteAutoToken(int atId, out string errorMsg)
        {
            errorMsg = "";
            try
            {
                using (SqlConnection connection = new SqlConnection(Constr.constr))
                using (SqlCommand command = new SqlCommand("DELETE FROM VIB_AUTO_TOKEN WHERE AT_ID = @id; SELECT @@ROWCOUNT", connection))
                {
                    command.Parameters.AddWithValue("@id", atId);
                    connection.Open();
                    if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                    {
                        errorMsg = "The auto token was not found or was not deleted.";
                        return false;
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                errorMsg = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Get item list for dropdown
        /// </summary>
        public DataTable GetItemList()
        {
            string Query = "";
            if (GWControl.FACTORY_CODE == 51)
            {
                Query = "SELECT IT_CODE, IT_DESC+'-'+CAST(IT_CODE AS VARCHAR(100)) AS IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_DESC";
            }
            else
            {
                Query = "SELECT IT_CODE, IT_DESC AS IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_CODE";
            }
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
    }
}
