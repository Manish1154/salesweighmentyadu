using System;
using System.Data;
using System.Data.SqlClient;

namespace MandiWeighment.Data.oracle
{
    internal static class OracleDb
    {
        internal static DataSet get_Dataset(string query, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
            {
                DataSet data = new DataSet();
                adapter.Fill(data);
                return data;
            }
        }

        internal static DataTable get_Table(string query, string connectionString)
        {
            return get_Dataset(query, connectionString).Tables[0];
        }

        internal static DataRow get_DataRow(string query, string connectionString)
        {
            DataTable table = get_Table(query, connectionString);
            return table.Rows.Count == 0 ? null : table.Rows[0];
        }

        internal static object ExecuteScalar(string query, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        internal static string get_String(string query, string connectionString)
        {
            return Convert.ToString(ExecuteScalar(query, connectionString));
        }

        internal static int ExecuteNonQuery(string query, string connectionString)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                return command.ExecuteNonQuery();
            }
        }
    }
}
