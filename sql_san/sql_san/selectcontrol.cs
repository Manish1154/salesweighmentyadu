using System;
using System.Windows.Forms;

namespace sql_san
{
	public class selectcontrol
	{
		private Control scontrol;

		public Control s_control
		{
			get
			{
				return this.scontrol;
			}
			set
			{
				this.scontrol = value;
			}
		}

		public selectcontrol()
		{
		}
	}
}