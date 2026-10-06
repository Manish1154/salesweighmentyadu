using System;

namespace sql_san
{
	public class setquery
	{
		private columns[] svcolumn;

		private tables[] svtable;

		private where[] svwhere;

		private by[] @orderby;

		private by[] groupby;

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

		public columns[] sv_column
		{
			get
			{
				return this.svcolumn;
			}
			set
			{
				this.svcolumn = value;
			}
		}

		public tables[] sv_table
		{
			get
			{
				return this.svtable;
			}
			set
			{
				this.svtable = value;
			}
		}

		public where[] sv_where
		{
			get
			{
				return this.svwhere;
			}
			set
			{
				this.svwhere = value;
			}
		}

		public setquery()
		{
		}
	}
}