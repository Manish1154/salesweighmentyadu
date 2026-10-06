using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class where
	{
		private int dgrow;

		private int dgcolumn;

		private string column;

		private string aliasname;

		private where.da_from Datafrom;

		private string data;

		private Control controldata;

		private where.where_condition candi;

		private DataGridView dgv;

		private bool isdatetime;

		private string colvariable;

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

		[Category("Candition")]
		[DisplayName("Where Candition")]
		public where.where_condition candition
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

		[Category("table")]
		[DisplayName("Column Variable")]
		public string col_variable
		{
			get
			{
				return this.colvariable;
			}
			set
			{
				this.colvariable = value;
			}
		}

		[Category("table")]
		[DisplayName("Column Name")]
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

		[Category("Data from will come")]
		[DisplayName("Control Data")]
		public Control control_data
		{
			get
			{
				return this.controldata;
			}
			set
			{
				this.controldata = value;
			}
		}

		[Category("Data from will come")]
		[DisplayName("Data From")]
		public where.da_from data_from
		{
			get
			{
				return this.Datafrom;
			}
			set
			{
				this.Datafrom = value;
			}
		}

		[Category("Data from will come")]
		[DisplayName("grid view Column index")]
		public int dgv_column
		{
			get
			{
				return this.dgcolumn;
			}
			set
			{
				this.dgcolumn = value;
			}
		}

		[Category("Data from will come")]
		[DisplayName("grid view Row index")]
		public int dgv_row
		{
			get
			{
				return this.dgrow;
			}
			set
			{
				this.dgrow = value;
			}
		}

		[Category("Data from will come")]
		[DisplayName("Is Date Time")]
		public bool is_date_time
		{
			get
			{
				return this.isdatetime;
			}
			set
			{
				this.isdatetime = value;
			}
		}

		[Category("Data from will come")]
		[DisplayName("Text Data")]
		public string Text
		{
			get
			{
				return this.data;
			}
			set
			{
				this.data = value;
			}
		}

		[Category("Data from will come")]
		[DisplayName("Data Grid View")]
		public DataGridView wdgv
		{
			get
			{
				return this.dgv;
			}
			set
			{
				this.dgv = value;
			}
		}

		public where()
		{
		}

		public enum da_from
		{
			Text,
			Control,
			Datagridview
		}

		public enum where_condition
		{
			no,
			and,
			or,
			not_in,
			between
		}
	}
}