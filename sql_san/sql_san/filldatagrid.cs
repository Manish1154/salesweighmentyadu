using System;
using System.Windows.Forms;

namespace sql_san
{
	public class filldatagrid
	{
		private fillquery[] squery;

		private DataGridView grid;

		public DataGridView gridview
		{
			get
			{
				return this.grid;
			}
			set
			{
				this.grid = value;
			}
		}

		public fillquery[] set_query
		{
			get
			{
				return this.squery;
			}
			set
			{
				this.squery = value;
			}
		}

		public filldatagrid()
		{
		}
	}
}