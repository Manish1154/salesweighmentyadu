using System;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace sql_san
{
	public class combodata
	{
		public combodata()
		{
		}
        
		public void getoledbdata(ComboBox combobox, string table, string column, OleDbConnection con)
		{
			OleDbCommand oleDbCommand = new OleDbCommand(string.Concat("select ", column, " from ", table), con);
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			while (oleDbDataReader.Read())
			{
				combobox.Items.Add(oleDbDataReader[0].ToString());
			}
			oleDbDataReader.Close();
		}

		public void getoledbdata(CheckedListBox combobox, string table, string column, OleDbConnection con)
		{
			OleDbCommand oleDbCommand = new OleDbCommand(string.Concat("select ", column, " from ", table), con);
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			while (oleDbDataReader.Read())
			{
				combobox.Items.Add(oleDbDataReader[0].ToString());
			}
			oleDbDataReader.Close();
		}

		public void getoledbdata(ComboBox combobox, string table, string column, string where, OleDbConnection con)
		{
			OleDbDataReader oleDbDataReader = (new DataWork()).@select(column, table, where, con);
			while (oleDbDataReader.Read())
			{
				combobox.Items.Add(oleDbDataReader[0].ToString());
			}
			oleDbDataReader.Close();
		}

		public void getoledbdata(CheckedListBox combobox, string table, string column, string where, OleDbConnection con)
		{
			OleDbDataReader oleDbDataReader = (new DataWork()).@select(column, table, where, Connection.oledbcon);
			while (oleDbDataReader.Read())
			{
				combobox.Items.Add(oleDbDataReader[0].ToString());
			}
			oleDbDataReader.Close();
		}

		public void getsqldata(ComboBox combobox, string table, string column, SqlConnection con)
		{
			SqlCommand sqlCommand = new SqlCommand(string.Concat("select ", column, " from ", table), con);
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			while (sqlDataReader.Read())
			{
				combobox.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader.Close();
		}

		public void getsqldata(ComboBox combobox, string table, string column)
		{
			SqlCommand sqlCommand = new SqlCommand(string.Concat("select ", column, " from ", table), Connection.sqlcon);
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			while (sqlDataReader.Read())
			{
				combobox.Items.Add(sqlDataReader[0].ToString());
			}
			sqlDataReader.Close();
		}
	}
}