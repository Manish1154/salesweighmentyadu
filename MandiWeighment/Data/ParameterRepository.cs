using System;
using System.Data;
using System.Data.SqlClient;

namespace MandiWeighment.Data
{
    internal sealed class ParameterRepository
    {
        private readonly string connectionString = Constr.constr;

        public static bool CanEdit
        {
            get { return string.Equals(Constr.currentuser, "SU", StringComparison.OrdinalIgnoreCase); }
        }

        public DataTable GetData(string type, bool includeInactive, string search)
        {
            int minimum = 0, maximum = 0;
            bool filterRange = true;
            switch (type)
            {
                case "ALL": filterRange = false; break;
                case "PURCHASE  TOKEN": minimum = 1; maximum = 50; break;
                case "CENTRE  TOKEN": minimum = 151; maximum = 200; break;
                case "PURCHASE  GROSS": minimum = 51; maximum = 100; break;
                case "CENTRE  GROSS": minimum = 201; maximum = 250; break;
                case "PURCHASE  TARE": minimum = 101; maximum = 150; break;
                case "CENTRE  TARE": minimum = 251; maximum = 300; break;
                case "ADDITIONAL": minimum = 501; maximum = 550; break;
                case "PRESS MUD": minimum = 301; maximum = 350; break;
                case "OTHER WIGHTMENT": minimum = 351; maximum = 400; break;
                case "PURCHY PORTING": minimum = 401; maximum = 420; break;
                default: throw new InvalidOperationException("Select a valid parameter type.");
            }

            string query = @"SELECT CON_ID, CON_VALUE, CON_STANDARD, CON_DESC, CON_ISACTIVE
FROM WEIGHT_PARAM WHERE (@all = 1 OR CON_ISACTIVE = 1) AND (@search = '' OR CON_DESC LIKE '%' + @search + '%')";
            if (filterRange)
                query += " AND CON_ID BETWEEN @minimum AND @maximum";
            query += " ORDER BY CON_ID";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@all", SqlDbType.Bit).Value = includeInactive;
                command.Parameters.Add("@search", SqlDbType.NVarChar, 50).Value = search;
                if (filterRange)
                {
                    command.Parameters.Add("@minimum", SqlDbType.Int).Value = minimum;
                    command.Parameters.Add("@maximum", SqlDbType.Int).Value = maximum;
                }
                DataTable result = new DataTable();
                adapter.Fill(result);
                return result;
            }
        }

        public DataRow GetRow(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(
                "SELECT CON_ID, CON_VALUE, CON_STANDARD, CON_DESC, CON_ISACTIVE FROM WEIGHT_PARAM WHERE CON_ID = @id", connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                DataTable table = new DataTable();
                adapter.Fill(table);
                return table.Rows.Count == 0 ? null : table.Rows[0];
            }
        }

        public bool Exists(int id)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM WEIGHT_PARAM WHERE CON_ID = @id", connection))
            {
                command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connection.Open();
                return Convert.ToInt32(command.ExecuteScalar()) > 0;
            }
        }

        public void Insert(int id, long value, string description, bool active, string standard)
        {
            EnsureCanEdit();
            const string query = @"INSERT INTO WEIGHT_PARAM (CON_ID, CON_VALUE, CON_DESC, CON_ISACTIVE, CON_STANDARD)
VALUES (@id, @value, @description, @active, @standard)";
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                AddValues(command, id, value, description, active, standard);
                connection.Open();
                if (command.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("The parameter was not added.");
            }
        }

        public void Update(int id, long value, string description, bool active, string standard)
        {
            EnsureCanEdit();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    long oldValue;
                    string oldStandard;
                    using (SqlCommand read = new SqlCommand(
                        "SELECT CON_VALUE, CON_STANDARD FROM WEIGHT_PARAM WITH (UPDLOCK, HOLDLOCK) WHERE CON_ID = @id", connection, transaction))
                    {
                        read.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        using (SqlDataReader reader = read.ExecuteReader())
                        {
                            if (!reader.Read())
                                throw new InvalidOperationException("The parameter no longer exists.");
                            oldValue = Convert.ToInt64(reader["CON_VALUE"]);
                            oldStandard = Convert.ToString(reader["CON_STANDARD"]);
                        }
                    }

                    const string update = @"UPDATE WEIGHT_PARAM SET CON_VALUE = @value, CON_DESC = @description,
CON_ISACTIVE = @active, CON_STANDARD = @standard WHERE CON_ID = @id";
                    using (SqlCommand command = new SqlCommand(update, connection, transaction))
                    {
                        AddValues(command, id, value, description, active, standard);
                        if (standard.Length == 0)
                            command.Parameters["@standard"].Value = DBNull.Value;
                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The parameter was not updated.");
                    }

                    const string log = @"INSERT INTO WEIGHT_PARAM_LOG
(P_ID, P_NEW_VALUE, P_OLD_VALUE, P_MAC_ADD, P_L_IP, P_I_IP, P_COM_NAME, P_CPU_NO,
 P_HD_NO, P_UP_BY, P_UP_DATE, P_APP_BY, P_REMARK, P_STND_OLD, P_STND_NEW)
VALUES (@id, @value, @oldValue, @mac, @localIp, @internetIp, @host, @cpu,
 @disk, @user, GETDATE(), '0', ' ', @oldStandard, @newStandard)";
                    using (SqlCommand command = new SqlCommand(log, connection, transaction))
                    {
                        command.Parameters.Add("@id", SqlDbType.Int).Value = id;
                        command.Parameters.Add("@value", SqlDbType.BigInt).Value = value;
                        command.Parameters.Add("@oldValue", SqlDbType.BigInt).Value = oldValue;
                        AddText(command, "@mac", GWControl.MACAddress);
                        AddText(command, "@localIp", GWControl.LocalIPAddress);
                        AddText(command, "@internetIp", GWControl.InternetIP);
                        AddText(command, "@host", GWControl.HostName);
                        AddText(command, "@cpu", GWControl.CPUID);
                        AddText(command, "@disk", GWControl.HDID);
                        AddText(command, "@user", Constr.currentuser);
                        bool logStandards = oldStandard.Length > 0 && standard.Length > 0;
                        command.Parameters.Add("@oldStandard", SqlDbType.NVarChar, 100).Value = logStandards ? (object)oldStandard : DBNull.Value;
                        command.Parameters.Add("@newStandard", SqlDbType.NVarChar, 100).Value = logStandards ? (object)standard : DBNull.Value;
                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The parameter update was not logged.");
                    }
                    transaction.Commit();
                }
            }
        }

        private static void AddValues(SqlCommand command, int id, long value, string description, bool active, string standard)
        {
            command.Parameters.Add("@id", SqlDbType.Int).Value = id;
            command.Parameters.Add("@value", SqlDbType.BigInt).Value = value;
            command.Parameters.Add("@description", SqlDbType.NVarChar, 100).Value = description;
            command.Parameters.Add("@active", SqlDbType.Bit).Value = active;
            command.Parameters.Add("@standard", SqlDbType.NVarChar, 12).Value = standard;
        }

        private static void AddText(SqlCommand command, string name, string value)
        {
            command.Parameters.Add(name, SqlDbType.NVarChar, 100).Value = value ?? "";
        }

        private static void EnsureCanEdit()
        {
            if (!CanEdit)
                throw new UnauthorizedAccessException("Only SU can modify parameter settings.");
        }
    }
}
