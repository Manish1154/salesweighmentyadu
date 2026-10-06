using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{

    public class dataimport : VibrantLib.Classes.comman.Comman
    {



        public DataTable get_list_columns(string source_table)
        {
            string query = "select COLUMN_NAME,DATA_TYPE from INFORMATION_SCHEMA.COLUMNS where table_name=@table";
            return get_data_set(query, Parameter("table", source_table)).Tables[0];
        }

        public DataTable get_source_table_list(string source_conn_str)
        {
            return get_data_set(source_conn_str, "select Table_name from INFORMATION_SCHEMA.TABLES").Tables[0];
        }

        public DataTable get_source_columns(string source_table, string source_conn_str)
        {
            string query = "select COLUMN_NAME from INFORMATION_SCHEMA.COLUMNS where table_name=@table";
            return get_data_set(source_conn_str, query, Parameter("table", source_table)).Tables[0];
        }


        public void trancatetable(string destination_table)
        {
            string query = "truncate table " + destination_table;
            SqlCommand cmd = new SqlCommand(query, sql_san.Connection.sqlcon);
            cmd.ExecuteNonQuery();
        }

        public bool ImportDataByQuery(string source_conn_str, string importquery)
        {
            return execute_non_query(importquery);
        }
    }
}
