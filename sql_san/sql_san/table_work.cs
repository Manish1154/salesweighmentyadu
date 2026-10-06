using System;
using System.Data.SqlClient;

namespace sql_san
{
	public class table_work
	{
		private string tname = null;

		private string[] cols = null;

		private string[] type = null;

		private string[] nuls = null;

		private string prim = null;

		private string uniq = null;

		private string fork = null;

		private string fort = null;

		public string[] columns
		{
			get
			{
				return this.cols;
			}
			set
			{
				this.cols = value;
			}
		}

		public string[] columns_type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		public string foregin_key
		{
			get
			{
				return this.fork;
			}
			set
			{
				this.fork = value;
			}
		}

		public string foregin_table
		{
			get
			{
				return this.fort;
			}
			set
			{
				this.fort = value;
			}
		}

		public string[] nulls
		{
			get
			{
				return this.nuls;
			}
			set
			{
				this.nuls = value;
			}
		}

		public string primary_key
		{
			get
			{
				return this.prim;
			}
			set
			{
				this.prim = value;
			}
		}

		public string table_name
		{
			get
			{
				return this.tname;
			}
			set
			{
				this.tname = value;
			}
		}

		public table_work()
		{
		}

		public void create_table()
		{
			string str;
			string[] strArrays;
			string str1 = string.Concat("create table ", this.table_name, "(");
			for (int i = 0; i < (int)this.cols.Length; i++)
			{
				if (!(this.cols[i] == this.primary_key))
				{
					str = str1;
					strArrays = new string[] { str, this.cols[i], " ", this.type[i], " ", this.nulls[i] };
					str1 = string.Concat(strArrays);
				}
				else
				{
					str = str1;
					strArrays = new string[] { str, this.cols[i], " ", this.type[i], " ", this.nulls[i], " primary key" };
					str1 = string.Concat(strArrays);
				}
				str1 = (i == (int)this.cols.Length - 1 ? string.Concat(str1, ")") : string.Concat(str1, ","));
			}
			try
			{
				(new SqlCommand(str1, Connection.sqlcon)).ExecuteNonQuery();
			}
			catch (Exception exception)
			{
			}
		}
	}
}