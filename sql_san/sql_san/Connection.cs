using System;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace sql_san
{
	public class Connection
	{
		private static string connectionstring;

		private static SqlConnection sqlcn;

		private static OleDbConnection oledbcn;

		public static OleDbConnection oledbcon
		{
			get
			{
				return Connection.oledbcn;
			}
			set
			{
				Connection.oledbcn = value;
			}
		}

		public static string SetConnectionString
		{
			get
			{
				return Connection.connectionstring;
			}
			set
			{
				Connection.connectionstring = value;
			}
		}

		public static SqlConnection sqlcon
		{
			get
			{
				return Connection.sqlcn;
			}
			set
			{
				Connection.sqlcn = value;
			}
		}

		public Connection()
		{
		}
	}
}