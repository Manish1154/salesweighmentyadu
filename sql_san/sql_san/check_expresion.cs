using System;
using System.Collections;
using System.ComponentModel;
using System.Linq;
using System.Windows.Forms;

namespace sql_san
{
	[ProvideProperty("number_type", typeof(Control))]
	public class check_expresion : Component, IExtenderProvider
	{
		private Hashtable controls = new Hashtable();

		private IContainer components = null;

		public check_expresion()
		{
			this.InitializeComponent();
		}

		public check_expresion(IContainer container)
		{
			container.Add(this);
			this.InitializeComponent();
		}

		public bool CanExtend(object target)
		{
			return (target == null ? false : true);
		}

		protected override void Dispose(bool disposing)
		{
			if ((!disposing ? false : this.components != null))
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		public string Getnumber_type(Control ctr)
		{
			string item = "";
			if (this.controls.Contains(ctr))
			{
				item = (string)this.controls[ctr];
			}
			return item;
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
		}

		private void mobile_type(object sender, KeyPressEventArgs e)
		{
			bool flag = false;
			Control control = (Control)sender;
			string str = "0123456789";
			char keyChar = e.KeyChar;
			if ((str.Contains<char>(keyChar) || keyChar == '\b' || keyChar == '\r' ? false : keyChar != '\u001B'))
			{
				flag = true;
			}
			else if (control.Text.Length > 12)
			{
				flag = true;
			}
			e.Handled = flag;
		}

		private void money_type(object sender, KeyPressEventArgs e)
		{
			bool flag = false;
			Control control = (Control)sender;
			string str = "0123456789.";
			char keyChar = e.KeyChar;
			if ((str.Contains<char>(keyChar) || keyChar == '\b' || keyChar == '\r' ? false : keyChar != '\u001B'))
			{
				flag = true;
			}
			else if ((keyChar != '.' ? false : control.Text.Contains<char>(keyChar)))
			{
				flag = true;
			}
			e.Handled = flag;
		}

		private void number(object sender, KeyPressEventArgs e)
		{
			bool flag = false;
			Control control = (Control)sender;
			string str = "0123456789";
			char keyChar = e.KeyChar;
			if ((str.Contains<char>(keyChar) || keyChar == '\b' || keyChar == '\r' ? false : keyChar != '\u001B'))
			{
				flag = true;
			}
			e.Handled = flag;
		}

		public void Setnumber_type(Control ctr, string val)
		{
			if (!this.controls.Contains(ctr))
			{
				this.controls.Add(ctr, val);
			}
			else
			{
				this.controls[ctr] = val;
			}
			if (val.ToLower() == "mobile")
			{
				ctr.KeyPress += new KeyPressEventHandler(this.mobile_type);
			}
			else if (val.ToLower() == "number")
			{
				ctr.KeyPress += new KeyPressEventHandler(this.number);
			}
			else if (val.ToLower() == "money")
			{
				ctr.KeyPress += new KeyPressEventHandler(this.money_type);
			}
			else if (val.ToLower() == "weight")
			{
				ctr.KeyPress += new KeyPressEventHandler(this.money_type);
			}
		}
	}
}