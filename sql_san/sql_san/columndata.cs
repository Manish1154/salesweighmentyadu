using System;

namespace sql_san
{
	public class columndata
	{
		private string column = null;

		private string @value = null;

		public string column_name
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

		public string column_value
		{
			get
			{
				return this.@value;
			}
			set
			{
				this.@value = value;
			}
		}

		public columndata()
		{
		}
	}
}