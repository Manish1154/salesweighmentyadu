using System;
using System.Windows.Forms;

namespace sql_san
{
	public class checkexist
	{
		private TextBox oncheck;

		private sql_san.columns[] column;

		private sql_san.tables[] table;

		private where[] candi;

		private by[] @orderby;

		private by[] groupby;

		public where[] candition
		{
			get
			{
				return this.candi;
			}
			set
			{
				this.candi = value;
			}
		}

		public sql_san.columns[] columns
		{
			get
			{
				return this.column;
			}
			set
			{
				this.column = value;
			}
		}

		public by[] group_by
		{
			get
			{
				return this.groupby;
			}
			set
			{
				this.groupby = value;
			}
		}

		public TextBox on_check
		{
			get
			{
				return this.oncheck;
			}
			set
			{
				this.oncheck = value;
			}
		}

		public by[] order_by
		{
			get
			{
				return this.@orderby;
			}
			set
			{
				this.@orderby = value;
			}
		}

		public sql_san.tables[] tables
		{
			get
			{
				return this.table;
			}
			set
			{
				this.table = value;
			}
		}

		public checkexist()
		{
		}
	}
}