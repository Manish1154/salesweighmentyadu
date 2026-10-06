using System;
using System.Collections;
using System.Reflection;
using System.Windows.Forms;

namespace sql_san
{
	public class SetEnable
	{
		private Control ctrl;

		public SetEnable(Control[] ctr, Form frm, bool option)
		{
			//Control control = null;
			foreach (Control control in frm.Controls)
			{
				if (!(control.GetType().Name == "GroupBox"))
				{
					control.Enabled = true;
				}
				else
				{
					foreach (Control control1 in control.Controls)
					{
						control1.Enabled = option;
					}
				}
			}
			Control[] controlArray = ctr;
			for (int i = 0; i < (int)controlArray.Length; i++)
			{
				ctrl = controlArray[i];
				ctrl.Enabled = false;
			}
		}

		public SetEnable(Control[] ctr, bool option)
		{
			Control[] controlArray = ctr;
			for (int i = 0; i < (int)controlArray.Length; i++)
			{
				this.@set(controlArray[i], option);
			}
		}

		public SetEnable(Form frm, bool option)
		{
			foreach (Control control in frm.Controls)
			{
				this.@set(control, option);
			}
		}

		private void @set(Control ctr, bool option)
		{
			foreach (Control control in ctr.Controls)
			{
				this.@set(control, option);
			}
			ctr.Enabled = option;
		}
	}
}