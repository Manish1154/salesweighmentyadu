using System;
using System.ComponentModel;

namespace sql_san
{
	public class tables
	{
		private string tablename;

		private string aliasname;

		private string oncolumn;

		private string palias;

		private string pcolumn;

		[Category("table")]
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

		[Category("table")]
		[DisplayName("On Column name")]
		public string on_column
		{
			get
			{
				return this.oncolumn;
			}
			set
			{
				this.oncolumn = value;
			}
		}

		[Category("privius")]
		[DisplayName("On P Alias name")]
		public string on_palias
		{
			get
			{
				return this.palias;
			}
			set
			{
				this.palias = value;
			}
		}

		[Category("privius")]
		[DisplayName("On P Column name")]
		public string on_pcolumn
		{
			get
			{
				return this.pcolumn;
			}
			set
			{
				this.pcolumn = value;
			}
		}

		[Category("table")]
		[DisplayName("Table Name")]
		public string table_name
		{
			get
			{
				return this.tablename;
			}
			set
			{
				this.tablename = value;
			}
		}

		public tables()
		{
		}
	}
}