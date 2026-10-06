using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace sql_san
{
	public static class connectionpool
	{
		public static List<SqlConnection> sqlpool;

		static connectionpool()
		{
			connectionpool.sqlpool = new List<SqlConnection>();
		}
	}
}