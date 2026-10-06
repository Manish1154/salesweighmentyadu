using System;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	public class groupboxwork
	{
		public groupboxwork()
		{
		}

		public void backcolor(GroupBox gb)
		{
			gb.BackColor = Color.Transparent;
		}

		public void backcolor(GroupBox gb, Color color)
		{
			gb.BackColor = color;
		}
	}
}