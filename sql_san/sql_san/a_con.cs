using System;
using System.Data.SqlClient;

namespace sql_san
{
	internal class a_con
	{
		private static SqlConnection sqlcn;

		public static SqlConnection sqlcon
		{
			get
			{
				return a_con.sqlcn;
			}
			set
			{
				a_con.sqlcn = value;
			}
		}

		public a_con()
		{
		}
	}
}