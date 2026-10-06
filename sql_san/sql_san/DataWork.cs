using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace sql_san
{
	public class DataWork
	{
		private SqlConnection conobject;

		private SqlDataReader dr;

		public SqlConnection conn
		{
			get
			{
				return this.conobject;
			}
			set
			{
				this.conobject = value;
			}
		}

		public DataWork()
		{
		}

		public DataWork(SqlConnection con)
		{
			this.conobject = con;
		}

		public bool checkexist(string table, string column, string data)
		{
			bool flag;
			try
			{
				string str = string.Concat(column, "=@col");
				SqlParameter[] sqlParameter = new SqlParameter[] { new SqlParameter("@col", data) };
				flag = (!(this.gettextdata(column, table, str, sqlParameter) == data) ? false : true);
			}
			catch (Exception exception)
			{
				flag = false;
			}
			return flag;
		}

		public bool delete(string query, SqlConnection con)
		{
			bool flag = true;
			try
			{
				(new SqlCommand(query, con)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool delete(string query)
		{
			bool flag = true;
			try
			{
				(new SqlCommand(query, Connection.sqlcon)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool delete(string query, OleDbConnection con)
		{
			bool flag = true;
			try
			{
				(new OleDbCommand(query, con)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool delete(string table, string where, SqlConnection connection)
		{
			bool flag = true;
			try
			{
				SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from ", table, " where ", where), connection);
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool delete(string table, string where, OleDbConnection connection)
		{
			bool flag = true;
			try
			{
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat("delete from ", table, " where", where), connection);
				oleDbCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool delete(string data, string table, string where)
		{
			bool flag = true;
			try
			{
				SqlCommand sqlCommand = new SqlCommand(string.Concat("delete from ", table, " where  ", where), Connection.sqlcon);
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public string[] getdataarray(string column, string table, SqlConnection con)
		{
			string[] str = null;
			SqlDataReader sqlDataReader = this.@select(column, table, con);
			int num = 0;
			while (sqlDataReader.Read())
			{
				num++;
			}
			sqlDataReader.Close();
			if (num > 0)
			{
				str = new string[num];
				sqlDataReader = this.@select(column, table, con);
				int num1 = 0;
				while (sqlDataReader.Read())
				{
					str[num1] = sqlDataReader[0].ToString();
					num1++;
				}
				sqlDataReader.Close();
			}
			return str;
		}

		public string[] getdataarray(string column, string table)
		{
			string[] str = null;
			SqlDataReader sqlDataReader = this.@select(column, table, Connection.sqlcon);
			int num = 0;
			while (sqlDataReader.Read())
			{
				num++;
			}
			sqlDataReader.Close();
			if (num > 0)
			{
				str = new string[num];
				sqlDataReader = this.@select(column, table, Connection.sqlcon);
				int num1 = 0;
				while (sqlDataReader.Read())
				{
					str[num1] = sqlDataReader[0].ToString();
					num1++;
				}
				sqlDataReader.Close();
			}
			return str;
		}

		public string[] getdataarray(string column, string table, string where)
		{
			string[] str = null;
			SqlDataReader sqlDataReader = this.@select(column, table, where, Connection.sqlcon);
			int num = 0;
			while (sqlDataReader.Read())
			{
				num++;
			}
			sqlDataReader.Close();
			if (num > 0)
			{
				str = new string[num];
				sqlDataReader = this.@select(column, table, where, Connection.sqlcon);
				int num1 = 0;
				while (sqlDataReader.Read())
				{
					str[num1] = sqlDataReader[0].ToString();
					num1++;
				}
				sqlDataReader.Close();
			}
			return str;
		}

		public string[] getdataarray(string column, DataTable table)
		{
			string[] str = new string[table.Rows.Count];
			for (int i = 0; i < table.Rows.Count; i++)
			{
				str[i] = table.Rows[i][column].ToString();
			}
			return str;
		}

		public string[] getdataarray(string column, string table, OleDbConnection con)
		{
			string[] str = null;
			OleDbDataReader oleDbDataReader = this.@select(column, table, con);
			int num = 0;
			while (oleDbDataReader.Read())
			{
				num++;
			}
			oleDbDataReader.Close();
			if (num > 0)
			{
				str = new string[num];
				oleDbDataReader = this.@select(column, table, con);
				int num1 = 0;
				while (oleDbDataReader.Read())
				{
					str[num1] = oleDbDataReader[0].ToString();
					num1++;
				}
				oleDbDataReader.Close();
			}
			return str;
		}

		public Dictionary<string, string> getdatarow(string column, string table)
		{
			Dictionary<string, string> strs = new Dictionary<string, string>();
			SqlDataReader sqlDataReader = this.@select(column, table, Connection.sqlcon);
			int num = 0;
			if (sqlDataReader.Read())
			{
				num++;
			}
			sqlDataReader.Close();
			if (num > 0)
			{
				sqlDataReader = this.@select(column, table, Connection.sqlcon);
				int i = 0;
				sqlDataReader.Read();
				for (i = 0; i <= sqlDataReader.FieldCount; i++)
				{
					strs.Add(sqlDataReader.GetName(i).ToString(), sqlDataReader[i].ToString());
				}
				sqlDataReader.Close();
			}
			return strs;
		}

		public Dictionary<string, string> getdatarow(string column, string table, string where)
		{
			Dictionary<string, string> strs = new Dictionary<string, string>();
			SqlDataReader sqlDataReader = this.@select(column, table, where, Connection.sqlcon);
			int num = 0;
			if (sqlDataReader != null)
			{
				if (sqlDataReader.Read())
				{
					num++;
				}
				sqlDataReader.Close();
				if (num > 0)
				{
					sqlDataReader = this.@select(column, table, where, Connection.sqlcon);
					int i = 0;
					sqlDataReader.Read();
					for (i = 0; i < sqlDataReader.FieldCount; i++)
					{
						strs.Add(sqlDataReader.GetName(i).ToString(), sqlDataReader[i].ToString());
					}
					sqlDataReader.Close();
				}
			}
			return strs;
		}

		public DataSet getdataset(string column, string table, OleDbConnection cn)
		{
			DataSet dataSet = new DataSet();
			this.selectAdapter(column, table, cn).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string column, string table, SqlConnection cn)
		{
			DataSet dataSet = new DataSet();
			this.selectAdapter(column, table, cn).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string column, string table)
		{
			DataSet dataSet = new DataSet();
			this.selectAdapter(column, table, Connection.sqlcon).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string query, SqlConnection cn)
		{
			DataSet dataSet = new DataSet();
			SqlCommand sqlCommand = new SqlCommand(query, cn);
			(new SqlDataAdapter(sqlCommand)).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string query, SqlConnection cn, SqlParameterCollection sqlparams)
		{
			DataSet dataSet = new DataSet();
			SqlCommand sqlCommand = new SqlCommand(query, cn);
			foreach (SqlParameter sqlparam in sqlparams)
			{
				sqlCommand.Parameters.Add(new SqlParameter(sqlparam.ParameterName, sqlparam.Value));
			}
			(new SqlDataAdapter(sqlCommand)).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string query)
		{
			DataSet dataSet = new DataSet();
			SqlCommand sqlCommand = new SqlCommand(query, Connection.sqlcon);
			(new SqlDataAdapter(sqlCommand)).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string column, string table, string where, OleDbConnection cn)
		{
			DataSet dataSet = new DataSet();
			this.selectAdapter(column, table, where, cn).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string column, string table, string where, SqlConnection cn)
		{
			DataSet dataSet = new DataSet();
			this.selectAdapter(column, table, where, cn).Fill(dataSet);
			return dataSet;
		}

		public DataSet getdataset(string column, string table, string where)
		{
			DataSet dataSet = new DataSet();
			this.selectAdapter(column, table, where, Connection.sqlcon).Fill(dataSet);
			return dataSet;
		}

		public string getmaxdata(string column, string table)
		{
			string str = null;
			try
			{
				SqlDataReader sqlDataReader = this.@select(string.Concat("max(", column, ")"), table, Connection.sqlcon);
				if (sqlDataReader.Read())
				{
					str = sqlDataReader[0].ToString();
				}
				sqlDataReader.Close();
			}
			catch (Exception exception)
			{
				this.dr.Close();
			}
			return str;
		}

		public string gettextdata(string column, string table, string condition, OleDbConnection con)
		{
			string str = null;
			try
			{
				OleDbDataReader oleDbDataReader = this.@select(column, table, condition, con);
				if (oleDbDataReader.Read())
				{
					str = oleDbDataReader[0].ToString();
				}
				oleDbDataReader.Close();
			}
			catch (Exception exception)
			{
				this.dr.Close();
			}
			return str;
		}

		public string gettextdata(string column, string table, string condition, SqlConnection con)
		{
			string str = null;
			try
			{
				SqlDataReader sqlDataReader = this.@select(column, table, condition, con);
				if (sqlDataReader.Read())
				{
					str = sqlDataReader[0].ToString();
				}
				sqlDataReader.Close();
			}
			catch (Exception exception)
			{
				this.dr.Close();
			}
			return str;
		}

		public string gettextdata(string column, string table, string condition)
		{
			string str = null;
			try
			{
				SqlDataReader sqlDataReader = this.@select(column, table, condition, Connection.sqlcon);
				if (sqlDataReader.Read())
				{
					str = sqlDataReader[0].ToString();
				}
				sqlDataReader.Close();
			}
			catch (Exception exception)
			{
				this.dr.Close();
			}
			return str;
		}

		public string gettextdata(string column, string table, string condition, params SqlParameter[] parameter)
		{
			string str = null;
			try
			{
				SqlDataReader sqlDataReader = this.@select(column, table, condition, Connection.sqlcon, parameter);
				if (sqlDataReader.Read())
				{
					str = sqlDataReader[0].ToString();
				}
				sqlDataReader.Close();
			}
			catch (Exception exception)
			{
				this.dr.Close();
			}
			return str;
		}

		public string gettextdata(string query)
		{
			string str = null;
			try
			{
				SqlDataReader sqlDataReader = this.@select(query, Connection.sqlcon);
				if (sqlDataReader.Read())
				{
					str = sqlDataReader[0].ToString();
				}
				sqlDataReader.Close();
			}
			catch (Exception exception)
			{
				this.dr.Close();
			}
			return str;
		}

		public bool insertdata(string data, string table, string[] values)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "insert into ", table, " values(", data, ")" };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), Connection.sqlcon);
				string[] strArrays1 = data.Split(new char[] { ',' });
				int num = 0;
				string[] strArrays2 = strArrays1;
				for (int i = 0; i < (int)strArrays2.Length; i++)
				{
					string str = strArrays2[i];
					try
					{
						sqlCommand.Parameters.Add(new SqlParameter(str.Substring(1), values[num]));
					}
					catch (Exception exception)
					{
						MessageBox.Show(string.Concat("Given value for ", str, " parameter is not right"));
					}
					num++;
				}
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string query, SqlConnection con)
		{
			bool flag = true;
			try
			{
				(new SqlCommand(query, con)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string query)
		{
			bool flag = true;
			try
			{
				(new SqlCommand(query, Connection.sqlcon)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string query, OleDbConnection con)
		{
			bool flag = true;
			try
			{
				(new OleDbCommand(query, con)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string data, string table, SqlConnection connection)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "insert into ", table, " values(", data, ")" };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), connection);
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				MessageBox.Show(sqlException.Message);
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string data, string table)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "insert into ", table, " values(", data, ")" };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), Connection.sqlcon);
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				MessageBox.Show(sqlException.Message);
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string feilds, string data, string table, SqlConnection connection)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "insert into ", table, "(", feilds, ") values(", data, ")" };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), connection);
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				MessageBox.Show(sqlException.Message);
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string feilds, string data, string[] value, string table)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "insert into ", table, "(", feilds, ") values(", data, ")" };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), Connection.sqlcon);
				string[] strArrays1 = data.Split(new char[] { ',' });
				for (int i = 0; i < (int)strArrays1.Length; i++)
				{
					sqlCommand.Parameters.Add(new SqlParameter(strArrays1[i], value[i]));
				}
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				MessageBox.Show(sqlException.Message);
				flag = false;
			}
			return flag;
		}

		public bool insertdata(string data, string table, OleDbConnection connection)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "insert into ", table, " values(", data, ")" };
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(strArrays), connection);
				oleDbCommand.ExecuteNonQuery();
			}
			catch (OleDbException oleDbException)
			{
				MessageBox.Show(oleDbException.Message);
				flag = false;
			}
			return flag;
		}

		public SqlDataReader @select(string data, string table, SqlConnection connection)
		{
			try
			{
				SqlCommand sqlCommand = new SqlCommand(string.Concat("select ", data, " from ", table), connection);
				this.dr = sqlCommand.ExecuteReader();
			}
			catch (SqlException sqlException1)
			{
                SqlException sqlException = sqlException1;
				this.dr = null;
				MessageBox.Show(string.Concat("error in program ", sqlException.Message));
			}
			return this.dr;
		}

		public OleDbDataReader @select(string data, string table, OleDbConnection connection)
		{
			OleDbDataReader oleDbDataReader;
			try
			{
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat("select ", data, " from ", table), connection);
				oleDbDataReader = oleDbCommand.ExecuteReader();
			}
			catch (SqlException sqlException1)
			{
				SqlException sqlException = sqlException1;
				oleDbDataReader = null;
				MessageBox.Show(string.Concat("error in program ", sqlException.Message));
			}
			return oleDbDataReader;
		}

		public SqlDataReader @select(string data, string table)
		{
			SqlCommand sqlCommand = new SqlCommand(string.Concat("select ", data, " from ", table), Connection.sqlcon);
			this.dr = sqlCommand.ExecuteReader();
			return this.dr;
		}

		public SqlDataReader @select(string query, SqlConnection connection)
		{
			this.dr = (new SqlCommand(query, connection)).ExecuteReader();
			return this.dr;
		}

		public SqlDataReader @select(string data, string table, string where, SqlConnection connection)
		{
			try
			{
				string[] strArrays = new string[] { "select ", data, " from ", table, " where ", where };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), connection);
				this.dr = sqlCommand.ExecuteReader();
			}
			catch (SqlException sqlException)
			{
				this.dr = null;
			}
			return this.dr;
		}

		public SqlDataReader @select(string data, string table, string where, SqlConnection connection, params SqlParameter[] parameters)
		{
			try
			{
				string[] strArrays = new string[] { "select ", data, " from ", table, " where ", where };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), connection);
				SqlParameter[] sqlParameterArray = parameters;
				for (int i = 0; i < (int)sqlParameterArray.Length; i++)
				{
					SqlParameter sqlParameter = sqlParameterArray[i];
					sqlCommand.Parameters.Add(sqlParameter);
				}
				this.dr = sqlCommand.ExecuteReader();
			}
			catch (SqlException sqlException)
			{
				this.dr = null;
			}
			return this.dr;
		}

		public OleDbDataReader @select(string data, string table, string where, OleDbConnection connection)
		{
			OleDbDataReader oleDbDataReader;
			try
			{
				string[] strArrays = new string[] { "select ", data, " from ", table, " where ", where };
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(strArrays), connection);
				oleDbDataReader = oleDbCommand.ExecuteReader();
			}
			catch (SqlException sqlException)
			{
				oleDbDataReader = null;
			}
			return oleDbDataReader;
		}

		public SqlDataReader @select(string data, string table, string where)
		{
			try
			{
				string[] strArrays = new string[] { "select ", data, " from ", table, " where ", where };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), Connection.sqlcon);
				this.dr = sqlCommand.ExecuteReader();
			}
			catch (SqlException sqlException)
			{
				this.dr = null;
			}
			return this.dr;
		}

		public SqlDataAdapter selectAdapter(string data, string table)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select ", data, " from ", table), Connection.sqlcon);
			return sqlDataAdapter;
		}

		public OleDbDataAdapter selectAdapter(string data, string table, OleDbConnection connection)
		{
			OleDbDataAdapter oleDbDataAdapter = new OleDbDataAdapter(string.Concat("select ", data, " from ", table), connection);
			return oleDbDataAdapter;
		}

		public SqlDataAdapter selectAdapter(string data, string table, SqlConnection connection)
		{
			SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(string.Concat("select ", data, " from ", table), connection);
			return sqlDataAdapter;
		}

		public SqlDataAdapter selectAdapter(string data, string table, string where, SqlConnection connection)
		{
			string[] strArrays = new string[] { "select ", data, " from ", table, " where ", where };
			return new SqlDataAdapter(string.Concat(strArrays), connection);
		}

		public OleDbDataAdapter selectAdapter(string data, string table, string where, OleDbConnection connection)
		{
			string[] strArrays = new string[] { "select ", data, " from ", table, " where ", where };
			return new OleDbDataAdapter(string.Concat(strArrays), connection);
		}

		public SqlDataAdapter selectAdapter(string data, string table, string where)
		{
			string[] strArrays = new string[] { "select ", data, " from ", table, " where ", where };
			return new SqlDataAdapter(string.Concat(strArrays), Connection.sqlcon);
		}

		public bool update(string query, SqlConnection con)
		{
			bool flag = true;
			try
			{
				(new SqlCommand(query, con)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool update(string query)
		{
			bool flag = true;
			try
			{
				(new SqlCommand(query, Connection.sqlcon)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool update(string query, OleDbConnection con)
		{
			bool flag = true;
			try
			{
				(new OleDbCommand(query, con)).ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool update(string data, string table, string where, SqlConnection connection)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "update ", table, " set ", data, " where ", where };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), connection);
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool update(string data, string table, string where, OleDbConnection connection)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "update ", table, " set ", data, " where ", where };
				OleDbCommand oleDbCommand = new OleDbCommand(string.Concat(strArrays), connection);
				oleDbCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}

		public bool update(string data, string table, string where)
		{
			bool flag = true;
			try
			{
				string[] strArrays = new string[] { "update ", table, " set ", data, " where ", where };
				SqlCommand sqlCommand = new SqlCommand(string.Concat(strArrays), Connection.sqlcon);
				sqlCommand.ExecuteNonQuery();
			}
			catch (SqlException sqlException)
			{
				flag = false;
			}
			return flag;
		}
	}
}