using System;
using System.Data;
using System.Windows.Forms;

namespace sql_san
{
	public class GridWork
	{
		public GridWork()
		{
		}

		public void setgriddata(DataGridView gv, string table, string columns)
		{
			gv.DataSource = (new DataWork()).getdataset(columns, table, Connection.sqlcon).Tables[0];
		}

		public void setgriddata(DataGridView gv, string table, string columns, string where)
		{
			gv.DataSource = (new DataWork()).getdataset(columns, table, where, Connection.sqlcon).Tables[0];
		}
	}
}