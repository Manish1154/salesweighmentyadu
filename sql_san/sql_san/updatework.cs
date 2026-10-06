using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class updatework
	{
		private update_column[] upcolumn;

		private tables[] updatetable;

		private where[] updatewhere;

		private by[] @orderby;

		private by[] groupby;

		private Button updatebutton;

		private bool isgridview;

		private DataGridView dgv;

		private bool _automatic_update;

		[Description("if automatic update then it will create own event hander otherwise you will able to use this funcnality by doupdate property it will return true or false")]
		[DisplayName("Is Automatic Update")]
		public bool automatic_update
		{
			get
			{
				return this._automatic_update;
			}
			set
			{
				this._automatic_update = value;
			}
		}

		public DataGridView gridview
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

		public bool is_grid_view
		{
			get
			{
				return this.isgridview;
			}
			set
			{
				this.isgridview = value;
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

		public Button update_button
		{
			get
			{
				return this.updatebutton;
			}
			set
			{
				this.updatebutton = value;
			}
		}

		public tables[] update_table
		{
			get
			{
				return this.updatetable;
			}
			set
			{
				this.updatetable = value;
			}
		}

		public where[] update_where
		{
			get
			{
				return this.updatewhere;
			}
			set
			{
				this.updatewhere = value;
			}
		}

		public update_column[] updatecolumn
		{
			get
			{
				return this.upcolumn;
			}
			set
			{
				this.upcolumn = value;
			}
		}

		public updatework()
		{
		}
	}
}