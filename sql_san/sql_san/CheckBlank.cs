using System;
using System.Collections;
using System.Reflection;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace sql_san
{
	public class CheckBlank
	{
		public CheckBlank()
		{
		}

		private int blank_work(Control control)
		{
			int num = 0;
			if (control.Controls.Count > 0)
			{
				foreach (Control control1 in control.Controls)
				{
					num = this.blank_work(control1);
					if (num == 1)
					{
						break;
					}
				}
			}
			else if ((!(control.GetType().Name == "TextBox") || !(control.Text == "") ? false : control.Enabled))
			{
				num = 1;
			}
			return num;
		}

		public bool check_blanks(Control[] ctr)
		{
			bool flag = true;
			Control[] controlArray = ctr;
			int num = 0;
			while (num < (int)controlArray.Length)
			{
				Control control = controlArray[num];
				if (!(control.Text == ""))
				{
					num++;
				}
				else
				{
					control.Focus();
					MessageBox.Show("some field are blank \n you should fill those blank field ", "fields are blank");
					flag = false;
					break;
				}
			}
			return flag;
		}

		public bool check_blanks(Form frm)
		{
			int num = 0;
			foreach (Control control in frm.Controls)
			{
				if (!(control.GetType().Name == "DataGridView"))
				{
					num = this.blank_work(control);
					if (num == 1)
					{
						break;
					}
				}
			}
			bool flag = true;
			if (num == 1)
			{
				MessageBox.Show("some field are blank \n you should fill those blank field ", "fields are blank");
				flag = false;
			}
			return flag;
		}

		public bool check_blanks(Control frm)
		{
			int num = 0;
			if (frm.Text == "")
			{
				num = 1;
			}
			bool flag = true;
			if (num == 1)
			{
				MessageBox.Show("some field are blank \n you should fill those blank field ", "fields are blank");
				flag = false;
			}
			return flag;
		}
	}
}