using System;
using System.Data;
using System.Data.SqlClient;

namespace MandiWeighment.Data
{
    internal sealed class KantaAudit
    {
        internal bool InsertVibLog(string code1, string code2, string table, string column,
            string oldValue, string newValue)
        {
            const string query = @"INSERT INTO VIB_LOG
(L_CODE1, L_CODE2, L_TABLE, L_Column, L_OLD_VALUE, L_NEW_VALUE, L_MAC_ADD, L_L_IP,
 L_I_IP, L_COM_NAME, L_CPU_NO, L_HD_NO, L_UP_DATE, L_UP_BY, L_APP_BY, L_REMARK)
VALUES (@code1, @code2, @table, @column, @old, @new, @mac, @localIp,
 @internetIp, @host, @cpu, @disk, GETDATE(), @user, '0', ' ')";
            using (SqlConnection connection = new SqlConnection(Constr.constr))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                Add(command, "@code1", code1);
                Add(command, "@code2", code2);
                Add(command, "@table", table);
                Add(command, "@column", column);
                Add(command, "@old", oldValue);
                Add(command, "@new", newValue);
                Add(command, "@mac", GWControl.MACAddress);
                Add(command, "@localIp", GWControl.LocalIPAddress);
                Add(command, "@internetIp", GWControl.InternetIP);
                Add(command, "@host", GWControl.HostName);
                Add(command, "@cpu", GWControl.CPUID);
                Add(command, "@disk", GWControl.HDID);
                Add(command, "@user", Constr.currentuser);
                connection.Open();
                int count = command.ExecuteNonQuery();
                if (count <= 0)
                    throw new InvalidOperationException("The weighbridge change was not logged.");
                return true;
            }
        }

        private static void Add(SqlCommand command, string name, string value)
        {
            command.Parameters.Add(name, SqlDbType.NVarChar, -1).Value = value ?? "";
        }
    }
}
