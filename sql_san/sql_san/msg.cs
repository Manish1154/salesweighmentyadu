using System;
using System.Windows.Forms;

namespace sql_san
{
	public class msg
	{
		public msg()
		{
		}

		public static void show(string msg)
		{
			MessageBox.Show(msg);
		}

		public static void show(string msg, string caption)
		{
			MessageBox.Show(msg, caption);
		}

		public static void show(string msg, string caption, MessageBoxButtons buttons)
		{
			MessageBox.Show(msg, caption, buttons);
		}

		public static void show(string msg, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			MessageBox.Show(msg, caption, buttons, icon);
		}
	}
}