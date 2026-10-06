using System;
using System.ComponentModel;

namespace sql_san
{
	public class columns
	{
		private string columnname;

		private string aliasname;

		private string columnas;

		[Category("column")]
		[DisplayName("Alias Name")]
		public string alias_name
		{
			get
			{
				return this.aliasname;
			}
			set
			{
				this.aliasname = value;
			}
		}

		[Category("column")]
		[DisplayName("Column As")]
		public string column_as
		{
			get
			{
				return this.columnas;
			}
			set
			{
				this.columnas = value;
			}
		}

		[Category("column")]
		[DisplayName("Column Name")]
		public string column_name
		{
			get
			{
				return this.columnname;
			}
			set
			{
				this.columnname = value;
			}
		}

		public columns()
		{
		}
	}
}