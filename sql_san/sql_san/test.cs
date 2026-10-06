using System;
using System.Collections;
using System.Reflection;
using System.Windows.Forms;

namespace sql_san
{
	public class test
	{
		public test(Form frm)
		{
			foreach (Control control in frm.Controls)
			{
				this.check(control);
			}
		}

		public void check(Control ctr)
		{
			foreach (Control control in ctr.Controls)
			{
				if (!(control.GetType().Name == "TextBox"))
				{
					this.check(control);
				}
				else
				{
					MessageBox.Show("this is text box");
				}
			}
		}
	}
}