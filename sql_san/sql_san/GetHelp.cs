using System;
using System.Windows.Forms;

namespace sql_san
{
	public class GetHelp
	{
		private static ListBox items;

		private static TextBox currentbox;

		static GetHelp()
		{
			GetHelp.items = null;
			GetHelp.currentbox = null;
		}

		public GetHelp()
		{
		}

		public void help(string[] list, TextBox sender)
		{
			if (sender.Text == "")
			{
				GetHelp.items.Items.Clear();
				GetHelp.currentbox = sender;
				GetHelp.items.Items.AddRange(list);
				GetHelp.items.Visible = true;
				GetHelp.items.Focus();
			}
		}

		private static void items_DoubleClick(object sender, EventArgs e)
		{
			try
			{
				GetHelp.currentbox.Text = GetHelp.items.SelectedItem.ToString();
				GetHelp.items.Visible = false;
				GetHelp.currentbox.Focus();
			}
			catch (Exception exception)
			{
				MessageBox.Show("Set textbox as currentbox");
			}
		}

		private static void items_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				try
				{
					GetHelp.currentbox.Text = GetHelp.items.SelectedItem.ToString();
					GetHelp.items.Visible = false;
					GetHelp.currentbox.Focus();
				}
				catch (Exception exception)
				{
					MessageBox.Show("Set textbox as currentbox");
				}
			}
		}

		public static void listboxevent(ListBox lsb)
		{
			GetHelp.items = lsb;
			GetHelp.items.KeyDown += new KeyEventHandler(GetHelp.items_KeyDown);
			GetHelp.items.DoubleClick += new EventHandler(GetHelp.items_DoubleClick);
		}
	}
}