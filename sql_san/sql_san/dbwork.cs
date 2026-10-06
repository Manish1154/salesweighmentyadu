using System;
using System.Data.SqlClient;

namespace sql_san
{
	public class dbwork
	{
		private static string dbn;

		public static string dbname
		{
			get
			{
				return dbwork.dbn;
			}
			set
			{
				dbwork.dbn = value;
			}
		}

		static dbwork()
		{
			dbwork.dbn = null;
		}

		public dbwork()
		{
		}

		public void createdb()
		{
			try
			{
				SqlCommand sqlCommand = new SqlCommand(string.Concat("create database ", dbwork.dbname), Connection.sqlcon);
				sqlCommand.ExecuteNonQuery();
			}
			catch (Exception exception)
			{
			}
		}
	}
}