using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace MandiWeighment.Data
{
    internal sealed class AbnormalRepository
    {
        private readonly string connectionString = Constr.constr;

        private const long DocumentBase = 9000000000000L;
        private const int GrossAiReason = 1;
        private const int TareAiReason = 2;
        private const int VehicleMismatchReason = 3;
        private const string VehicleMismatchDescription = "ANPR vehicle mismatch on second weighment";

        private const string MandiRequest = @"
FROM [ISLDB_2627].dbo.OTH_ABNORMAL_WMNT a
LEFT JOIN [ISLDB_2627].dbo.OTH_ABNORMAL_REASON r ON r.ABR_CODE = a.AW_REASON
JOIN dbo.MANDI_WEIGHMENT m ON m.MW_ID BETWEEN 1 AND 999999999999
    AND a.AW_DOC_NO = 9000000000000 + m.MW_ID
    AND UPPER(LTRIM(RTRIM(a.AW_TRUCK))) COLLATE DATABASE_DEFAULT = UPPER(LTRIM(RTRIM(m.MW_VEHICLE_NO)))
WHERE a.AW_DOC_NO BETWEEN 9000000000000 AND 9999999999999
  AND a.AW_REASON IN (1, 2, 3)
  AND EXISTS (SELECT 1 FROM dbo.MANDI_ABNORMAL_RIGHTS r
              WHERE UPPER(r.MAR_USER) = UPPER(@actor) AND r.MAR_REASON = a.AW_REASON)";

        public DataTable GetRequests()
        {
            string sql = @"SELECT a.AW_DOC_NO, a.AW_WB_NO, a.AW_REASON, a.AW_DATE_TIME,
       a.AW_TRUCK, a.AW_FST_REMARKS, a.AW_REF_DOC_NO, a.AW_ACTION,
       r.ABR_REASON, a.AW_UP_DATE
" + MandiRequest + @"
  AND a.AW_TRAN_CMP = 0
ORDER BY a.AW_DATE_TIME DESC";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                AddActor(command);
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public string GetEmployeeName(int employee)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT SAP_EMP_NM FROM [ISLDB_2627].dbo.VIB_EMP_MAST WHERE SAP_EMP_CD = @employee", connection))
            {
                command.Parameters.Add("@employee", SqlDbType.Int).Value = employee;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    string name = Convert.ToString(reader[0]).Trim();
                    if (reader.Read())
                        throw new InvalidOperationException("The employee code is not unique.");
                    return name;
                }
            }
        }

        public void Decide(long document, int weighbridge, int reason, int employee, string remark, bool approve)
        {
            if (document <= DocumentBase || document > 9999999999999L || (reason != GrossAiReason && reason != TareAiReason && reason != VehicleMismatchReason))
                throw new ArgumentException("This is not a Mandi abnormal request.");
            const string update = @"
UPDATE a SET AW_ACTION = @action, AW_APP_BY = @employee, AW_UP_BY = @actor,
    AW_UP_DATE = GETDATE(), AW_REMARK = @remark,
    AW_TRAN_CMP = CASE WHEN @action = 2 THEN 1 ELSE AW_TRAN_CMP END
FROM [ISLDB_2627].dbo.OTH_ABNORMAL_WMNT a
WHERE a.AW_DOC_NO = @document AND a.AW_WB_NO = @weighbridge AND a.AW_REASON = @reason
  AND a.AW_ACTION = 0 AND a.AW_TRAN_CMP = 0
  AND EXISTS (SELECT 1 FROM dbo.MANDI_WEIGHMENT m
              WHERE m.MW_ID BETWEEN 1 AND 999999999999 AND a.AW_DOC_NO = 9000000000000 + m.MW_ID
              AND UPPER(LTRIM(RTRIM(a.AW_TRUCK))) COLLATE DATABASE_DEFAULT = UPPER(LTRIM(RTRIM(m.MW_VEHICLE_NO))))
  AND EXISTS (SELECT 1 FROM dbo.MANDI_ABNORMAL_RIGHTS r
              WHERE UPPER(r.MAR_USER) = UPPER(@actor) AND r.MAR_REASON = a.AW_REASON)
  AND EXISTS (SELECT 1 FROM [ISLDB_2627].dbo.VIB_EMP_MAST e WHERE e.SAP_EMP_CD = @employee)
  AND (@action = 1 OR EXISTS (SELECT 1 FROM [ISLDB_2627].dbo.OTH_ABNORMAL_REASON r
                              WHERE r.ABR_CODE = a.AW_REASON AND r.ABR_DISAPPROVE = 1))";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                using (SqlCommand command = new SqlCommand(update, connection, transaction))
                {
                    AddActor(command);
                    command.Parameters.Add("@document", SqlDbType.BigInt).Value = document;
                    command.Parameters.Add("@weighbridge", SqlDbType.Int).Value = weighbridge;
                    command.Parameters.Add("@reason", SqlDbType.Int).Value = reason;
                    command.Parameters.Add("@employee", SqlDbType.Int).Value = employee;
                    command.Parameters.Add("@action", SqlDbType.Int).Value = approve ? 1 : 2;
                    command.Parameters.Add("@remark", SqlDbType.VarChar, 50).Value = string.IsNullOrWhiteSpace(remark) ? " " : remark.Trim();
                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The request changed, permission is missing, the employee is invalid, or disapproval is not allowed. Refresh and check the request.");
                    transaction.Commit();
                }
            }
        }

        internal static long DocumentNumber(long weighmentId)
        {
            if (weighmentId < 1 || weighmentId > 999999999999L)
                throw new InvalidOperationException("The weighment ID is outside the reserved abnormal-document range.");
            return DocumentBase + weighmentId;
        }

        internal static string CheckVehicle(SqlConnection connection, SqlTransaction transaction,
            MandiDetails details, int weighbridge, string detected, out bool closeAbnormal)
        {
            closeAbnormal = false;
            long document = DocumentNumber(details.Id);
            int? action = null;
            int recordedWeighbridge = 0;
            string recordedVehicle = null, recordedDetection = null;
            using (SqlCommand command = new SqlCommand(
                @"SELECT AW_ACTION, AW_WB_NO, AW_TRUCK, AW_FST_REMARKS
FROM [ISLDB_2627].dbo.OTH_ABNORMAL_WMNT WITH (UPDLOCK, HOLDLOCK)
WHERE AW_DOC_NO = @document AND AW_REASON = @reason", connection, transaction))
            {
                command.Parameters.Add("@document", SqlDbType.BigInt).Value = document;
                command.Parameters.Add("@reason", SqlDbType.Int).Value = VehicleMismatchReason;
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        action = Convert.ToInt32(reader["AW_ACTION"]);
                        recordedWeighbridge = Convert.ToInt32(reader["AW_WB_NO"]);
                        recordedVehicle = Convert.ToString(reader["AW_TRUCK"]).Trim();
                        recordedDetection = Convert.ToString(reader["AW_FST_REMARKS"]).Trim();
                        if (reader.Read())
                            throw new InvalidOperationException("Multiple ANPR abnormal requests exist for this weighment; contact an administrator.");
                    }
                }
            }

            bool matches = string.Equals(details.VehicleNo.Trim(), detected.Trim(), StringComparison.OrdinalIgnoreCase);
            if (action.HasValue)
            {
                if (recordedWeighbridge != weighbridge ||
                    !string.Equals(recordedVehicle, details.VehicleNo.Trim(), StringComparison.OrdinalIgnoreCase))
                    return "An ANPR abnormal request already exists for a different weighbridge or vehicle; contact an administrator.";
                if (action.Value != 1)
                    return action.Value == 0 ? "ANPR mismatch is awaiting approval." : "ANPR mismatch was not approved.";
                if (!matches && !string.Equals(recordedDetection, detected.Trim(), StringComparison.OrdinalIgnoreCase))
                    return "The ANPR reading changed after the abnormal request; the previous approval cannot be reused.";
                closeAbnormal = true;
                return null;
            }
            if (matches)
                return null;
            using (SqlCommand command = new SqlCommand(
                @"INSERT INTO [ISLDB_2627].dbo.OTH_ABNORMAL_WMNT
(AW_DOC_NO, AW_DATE_TIME, AW_DATE, AW_TIME, AW_REF_DOC_NO, AW_TRUCK, AW_WB_NO,
 AW_STATUS, AW_REASON, AW_ACTION, AW_FST_REMARKS, AW_SUG_DIFF, AW_TRAN_CMP)
SELECT @document, GETDATE(), CAST(GETDATE() AS date), DATEPART(hour, GETDATE()) * 100 + DATEPART(minute, GETDATE()),
 0, @vehicle, @weighbridge, 0, @reason, 0, @detected, 0, 0
WHERE EXISTS (SELECT 1 FROM [ISLDB_2627].dbo.OTH_ABNORMAL_REASON
              WHERE ABR_CODE = @reason AND ABR_REASON = @description)", connection, transaction))
            {
                command.Parameters.Add("@document", SqlDbType.BigInt).Value = document;
                command.Parameters.Add("@vehicle", SqlDbType.VarChar, 50).Value = details.VehicleNo.Trim();
                command.Parameters.Add("@weighbridge", SqlDbType.Int).Value = weighbridge;
                command.Parameters.Add("@reason", SqlDbType.Int).Value = VehicleMismatchReason;
                command.Parameters.Add("@detected", SqlDbType.VarChar, 50).Value = detected.Trim();
                command.Parameters.Add("@description", SqlDbType.VarChar, 100).Value = VehicleMismatchDescription;
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("ANPR abnormal reason 3 is missing or has a different description. Review the reason setup script.");
            }
            return "ANPR mismatch: saved vehicle " + details.VehicleNo + ", detected " + detected + ". Approval is required.";
        }

        internal static void CompleteVehicleRequest(SqlConnection connection, SqlTransaction transaction, long weighmentId, int weighbridge)
        {
            using (SqlCommand command = new SqlCommand(
                @"UPDATE [ISLDB_2627].dbo.OTH_ABNORMAL_WMNT SET AW_TRAN_CMP = 1
WHERE AW_DOC_NO = @document AND AW_WB_NO = @weighbridge AND AW_REASON = @reason AND AW_ACTION = 1 AND AW_TRAN_CMP = 0", connection, transaction))
            {
                command.Parameters.Add("@document", SqlDbType.BigInt).Value = DocumentNumber(weighmentId);
                command.Parameters.Add("@weighbridge", SqlDbType.Int).Value = weighbridge;
                command.Parameters.Add("@reason", SqlDbType.Int).Value = VehicleMismatchReason;
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("The abnormal approval changed. Refresh and retry.");
            }
        }

        public string GetUserName(string user)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT USER_NAME FROM dbo.VIBUSERS WHERE UPPER(USER_LOGIN) = UPPER(@user) AND ISACTIVE = 1", connection))
            {
                command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = user;
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;
                    string name = Convert.ToString(reader[0]).Trim();
                    if (reader.Read())
                        throw new InvalidOperationException("The user code is not unique.");
                    return name;
                }
            }
        }

        public DataTable GetRights(string user)
        {
            RequireRightsAdministrator();
            const string sql = @"SELECT a.ABR_CODE AS CODE, a.ABR_REASON AS REASON,
CAST(CASE WHEN EXISTS (SELECT 1 FROM dbo.MANDI_ABNORMAL_RIGHTS r
    WHERE UPPER(r.MAR_USER) = UPPER(@user) AND r.MAR_REASON = a.ABR_CODE) THEN 1 ELSE 0 END AS bit) AS [CHECK]
FROM [ISLDB_2627].dbo.OTH_ABNORMAL_REASON a WHERE a.ABR_CODE IN (1, 2, 3) ORDER BY a.ABR_CODE";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = user;
                DataTable table = new DataTable();
                adapter.Fill(table);
                DataRow[] vehicleReason = table.Select("CODE = 3");
                if (vehicleReason.Length != 1 ||
                    !string.Equals(Convert.ToString(vehicleReason[0]["REASON"]).Trim(), VehicleMismatchDescription, StringComparison.Ordinal))
                    throw new InvalidOperationException("ANPR abnormal reason 3 is missing or has a different description. Review the reason setup script.");
                return table;
            }
        }

        public void SaveRights(string user, IList<int> reasons)
        {
            RequireRightsAdministrator();
            foreach (int reason in reasons)
                if (reason != GrossAiReason && reason != TareAiReason && reason != VehicleMismatchReason)
                    throw new ArgumentException("Invalid Mandi abnormal reason.");

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction(IsolationLevel.Serializable))
                {
                    using (SqlCommand command = new SqlCommand(
                        "SELECT COUNT(*) FROM dbo.VIBUSERS WITH (UPDLOCK, HOLDLOCK) WHERE UPPER(USER_LOGIN) = UPPER(@user) AND ISACTIVE = 1", connection, transaction))
                    {
                        command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = user;
                        if (Convert.ToInt32(command.ExecuteScalar()) != 1)
                            throw new InvalidOperationException("The selected user is no longer active or is not unique.");
                    }
                    using (SqlCommand command = new SqlCommand(
                        "DELETE FROM dbo.MANDI_ABNORMAL_RIGHTS WHERE UPPER(MAR_USER) = UPPER(@user)", connection, transaction))
                    {
                        command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = user;
                        command.ExecuteNonQuery();
                    }
                    foreach (int reason in reasons)
                    {
                        using (SqlCommand command = new SqlCommand(
                            @"INSERT INTO dbo.MANDI_ABNORMAL_RIGHTS (MAR_USER, MAR_REASON, MAR_UPDATED_BY, MAR_UPDATED_AT)
SELECT @user, ABR_CODE, @actor, GETDATE() FROM [ISLDB_2627].dbo.OTH_ABNORMAL_REASON WHERE ABR_CODE = @reason", connection, transaction))
                        {
                            command.Parameters.Add("@user", SqlDbType.NVarChar, 100).Value = user;
                            command.Parameters.Add("@reason", SqlDbType.Int).Value = reason;
                            AddActor(command);
                            if (command.ExecuteNonQuery() != 1)
                                throw new InvalidOperationException("An abnormal reason is missing or duplicated.");
                        }
                    }
                    transaction.Commit();
                }
            }
        }

        private static void AddActor(SqlCommand command)
        {
            if (string.IsNullOrWhiteSpace(Constr.currentuser))
                throw new InvalidOperationException("No user is signed in.");
            command.Parameters.Add("@actor", SqlDbType.NVarChar, 100).Value = Constr.currentuser;
        }

        private static void RequireRightsAdministrator()
        {
            if (!ParameterRepository.CanEdit)
                throw new InvalidOperationException("Only SU can manage Mandi abnormal rights.");
        }
    }
}
