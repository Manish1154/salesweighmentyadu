using System;
using System.Windows.Forms;

namespace sql_san
{
	public class fill_condition_group
	{
		private string _condition;

		private Control _check_control;

		public Control check_control
		{
			get
			{
				return this._check_control;
			}
			set
			{
				this._check_control = value;
			}
		}

		public string Condition
		{
			get
			{
				return this._condition;
			}
			set
			{
				this._condition = value;
			}
		}

		public fill_condition_group()
		{
		}
	}
}