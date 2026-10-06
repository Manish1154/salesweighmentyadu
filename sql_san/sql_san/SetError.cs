using System;
using System.Collections;
using System.ComponentModel;
using System.Reflection;
using System.Windows.Forms;

namespace sql_san
{
	public class SetError
	{
		private ErrorProvider er;

		public SetError()
		{
		}

		public SetError(Control c)
		{
			this.er = new ErrorProvider();
			c.Leave += new EventHandler(this.c_Leave);
		}

		public SetError(Form frm, ErrorProvider er)
		{
			
			this.er = er;
			foreach (Control control3 in frm.Controls)
			{
				if (!(control3.GetType().Name == "DataGridView"))
				{
					if (control3.GetType().Name == "TabControl")
					{
						foreach (Control control4 in control3.Controls)
						{
							if (control4.GetType().Name == "TabPage")
							{
								foreach (Control control5 in control4.Controls)
								{
									if (control5.GetType().Name == "GroupBox")
									{
										foreach (Control control6 in control5.Controls)
										{
											control6.Leave += new EventHandler(this.ctr_Leave);
										}
									}
									else if (control5.GetType().Name == "Panel")
									{
										foreach (Control control2 in control5.Controls)
										{
											control2.Leave += new EventHandler(this.ctr_Leave);
										}
									}
									else if (control5.GetType().Name != "Button")
									{
										control5.Leave += new EventHandler(this.ctr_Leave);
									}
								}
							}
						}
					}
					else if (control3.GetType().Name == "GroupBox")
					{
						foreach (Control control7 in control3.Controls)
						{
							control7.Leave += new EventHandler(this.ctr_Leave);
						}
					}
					else if (control3.GetType().Name == "Panel")
					{
						foreach (Control control in control3.Controls)
						{
							if (!(control3.GetType().Name == "GroupBox"))
							{
								control.Leave += new EventHandler(this.ctr_Leave);
							}
							else
							{
								foreach (Control control1 in control3.Controls)
								{
									control1.Leave += new EventHandler(this.ctr_Leave);
								}
							}
						}
					}
					else if (control3.GetType().Name != "Button")
					{
						control3.Leave += new EventHandler(this.ctr_Leave);
					}
				}
			}
		}

		private void c_Leave(object sender, EventArgs e)
		{
			if (!(((Control)sender).Text == ""))
			{
				this.er.Dispose();
			}
			else
			{
				this.er.SetError((Control)sender, "Requered to fill this fields");
			}
		}

		private void ctr_Leave(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			if (!(control.Text == ""))
			{
				this.er.Dispose();
			}
			else
			{
				this.er.SetError(control, "You can not left this field blank");
				control.Focus();
			}
		}

		public void set_errors(Control[] ct, ErrorProvider er)
		{
			this.er = er;
			Control[] controlArray = ct;
			for (int i = 0; i < (int)controlArray.Length; i++)
			{
				controlArray[i].Leave += new EventHandler(this.ctr_Leave);
			}
		}
	}
}