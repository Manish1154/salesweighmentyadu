using System;
using System.Windows.Forms;

namespace sql_san
{
	public class update_column : columns
	{
		private san_form.datatype fromdata;

		private Control datacontrol;

		private string stringdata;

		private int columnindex;

		private bool isdatetime;

		private san_form.idtype isid;

		private string idstring;

		public int colum_index
		{
			get
			{
				return this.columnindex;
			}
			set
			{
				this.columnindex = value;
			}
		}

		public Control data_control
		{
			get
			{
				return this.datacontrol;
			}
			set
			{
				this.datacontrol = value;
			}
		}

		public san_form.datatype from_data
		{
			get
			{
				return this.fromdata;
			}
			set
			{
				this.fromdata = value;
			}
		}

		public string id_string
		{
			get
			{
				return this.idstring;
			}
			set
			{
				this.idstring = value;
			}
		}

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

		public san_form.idtype is_id
		{
			get
			{
				return this.isid;
			}
			set
			{
				this.isid = value;
			}
		}

		public string string_data
		{
			get
			{
				return this.stringdata;
			}
			set
			{
				this.stringdata = value;
			}
		}

		public update_column()
		{
		}
	}
}