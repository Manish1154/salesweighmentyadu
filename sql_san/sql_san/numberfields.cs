using System;
using System.Windows.Forms;

namespace sql_san
{
	public class numberfields
	{
		private Control numcontrol;

		private san_form.numbertype numtype;

		public Control num_control
		{
			get
			{
				return this.numcontrol;
			}
			set
			{
				this.numcontrol = value;
			}
		}

		public san_form.numbertype num_type
		{
			get
			{
				return this.numtype;
			}
			set
			{
				this.numtype = value;
			}
		}

		public numberfields()
		{
		}
	}
}