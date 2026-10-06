using System;
using System.Windows.Forms;

namespace sql_san
{
	public class control_columns : columns
	{
		private Control fillcontrol;

		private int colindex;

		private control_columns.control_type _controltype;

		private fill_condition_group[] _condition_group;

		public int Col_index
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

		public fill_condition_group[] condition_group
		{
			get
			{
				return this._condition_group;
			}
			set
			{
				this._condition_group = value;
			}
		}

		public control_columns.control_type controltype
		{
			get
			{
				return this._controltype;
			}
			set
			{
				this._controltype = value;
			}
		}

		public Control Fill_control
		{
			get
			{
				return this.fillcontrol;
			}
			set
			{
				this.fillcontrol = value;
			}
		}

		public control_columns()
		{
		}

		public enum control_type
		{
			textbox,
			combobox,
			checkbox,
			radiobutton
		}
	}
}