using System;
using System.Windows.Forms;

namespace sql_san
{
	public class form_fill
	{
		private Control vcontrol;

		private setquery[] squery;

		private fillquery[] fillcontrols;

		private filldatagrid[] fillgrid;

		private selectcontrol[] btnshow;

		private selectcontrol[] btnhide;

		private bool _ontextchange = false;

		public selectcontrol[] btn_hide
		{
			get
			{
				return this.btnhide;
			}
			set
			{
				this.btnhide = value;
			}
		}

		public selectcontrol[] btn_show
		{
			get
			{
				return this.btnshow;
			}
			set
			{
				this.btnshow = value;
			}
		}

		public fillquery[] fill_controls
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

		public filldatagrid[] fill_grid
		{
			get
			{
				return this.fillgrid;
			}
			set
			{
				this.fillgrid = value;
			}
		}

		public bool ontextchange
		{
			get
			{
				return this._ontextchange;
			}
			set
			{
				this._ontextchange = value;
			}
		}

		public setquery[] set_query
		{
			get
			{
				return this.squery;
			}
			set
			{
				this.squery = value;
			}
		}

		public Control v_control
		{
			get
			{
				return this.vcontrol;
			}
			set
			{
				this.vcontrol = value;
			}
		}

		public form_fill()
		{
		}
	}
}