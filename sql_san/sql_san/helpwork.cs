using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class helpwork
	{
		private sql_san.columns[] column;

		private Control ctr;

		private Control clickctr;

		private Control nctr;

		private tables[] table;

		private where[] whe;

		private string[] clist;

		private string coltext;

		private Keys onkey;

		private bool dkey;

		private int colindex;

		private filldata[] fillcontrols;

		private int con;

		private int searchindex;

		private by[] @orderby;

		private by[] groupby;

		private helpwork.HelpShowOn _helpshowon;

		public Control Click_On_Control
		{
			get
			{
				return this.clickctr;
			}
			set
			{
				this.clickctr = value;
			}
		}

		public string col_text
		{
			get
			{
				return this.coltext;
			}
			set
			{
				this.coltext = value;
			}
		}

		public int column_index
		{
			get
			{
				return this.colindex;
			}
			set
			{
				this.colindex = value;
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

		[DisplayName("Current Control")]
		public Control current_control
		{
			get
			{
				return this.ctr;
			}
			set
			{
				this.ctr = value;
			}
		}

		public string[] custom_list
		{
			get
			{
				return this.clist;
			}
			set
			{
				this.clist = value;
			}
		}

		public bool Default_key
		{
			get
			{
				return this.dkey;
			}
			set
			{
				this.dkey = value;
			}
		}

		public filldata[] fill_control
		{
			get
			{
				return this.fillcontrols;
			}
			set
			{
				this.fillcontrols = value;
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

		public helpwork.HelpShowOn Help_Show_On
		{
			get
			{
				return this._helpshowon;
			}
			set
			{
				this._helpshowon = value;
			}
		}

		[DisplayName("Next Control")]
		public Control Next_control
		{
			get
			{
				return this.nctr;
			}
			set
			{
				this.nctr = value;
			}
		}

		public Keys On_key
		{
			get
			{
				return this.onkey;
			}
			set
			{
				this.onkey = value;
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

		public int search_on_index
		{
			get
			{
				return this.searchindex;
			}
			set
			{
				this.searchindex = value;
			}
		}

		public int sql_con
		{
			get
			{
				return this.con;
			}
			set
			{
				this.con = value;
			}
		}

		[DisplayName("Table Name")]
		public tables[] table_name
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

		[DisplayName("Where Condition")]
		public where[] whercandi
		{
			get
			{
				return this.whe;
			}
			set
			{
				this.whe = value;
			}
		}

		public helpwork()
		{
		}

		public enum HelpShowOn
		{
			none,
			On_Enter,
			On_Click
		}
	}
}