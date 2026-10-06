using System;
using System.Windows.Forms;

namespace sql_san
{
	public class filldata
	{
		private Control control;

		private int ind;

		public Control Fill_control
		{
			get
			{
				return this.control;
			}
			set
			{
				this.control = value;
			}
		}

		public int index
		{
			get
			{
				return this.ind;
			}
			set
			{
				this.ind = value;
			}
		}

		public filldata()
		{
		}
	}
}