using System;

namespace sql_san
{
	public class fillquery
	{
		private control_columns[] fqcolumn;

		private tables[] fqtable;

		private where[] fqwhere;

		private by[] @orderby;

		private by[] groupby;

		public control_columns[] fq_column
		{
			get
			{
				return this.fqcolumn;
			}
			set
			{
				this.fqcolumn = value;
			}
		}

		public tables[] fq_table
		{
			get
			{
				return this.fqtable;
			}
			set
			{
				this.fqtable = value;
			}
		}

		public where[] fq_where
		{
			get
			{
				return this.fqwhere;
			}
			set
			{
				this.fqwhere = value;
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

		public fillquery()
		{
		}
	}
}