using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace sql_san
{
	public class Focuse
	{
		private Control[] ctr;

		public Focuse()
		{
		}

		public Focuse(Control ctr)
		{
			ctr.Focus();
			ctr.BackColor = Color.Aqua;
		}

		public Focuse(Control[] ctr)
		{
			this.ctr = new Control[(int)ctr.Length];
			this.ctr = ctr;
			Control[] controlArray = ctr;
			for (int i = 0; i < (int)controlArray.Length; i++)
			{
				Control control = controlArray[i];
				control.KeyDown += new KeyEventHandler(this.ct_KeyDown);
				control.Enter += new EventHandler(this.ct_Enter);
			}
		}

		public Focuse(Form frm)
		{
			this.ctr = new Control[frm.Controls.Count];
			for (int i = 0; i < (int)this.ctr.Length; i++)
			{
				this.ctr[i] = frm.Controls[(int)this.ctr.Length - 1 - i];
				this.ctr[i].KeyUp += new KeyEventHandler(this.ct_KeyDown);
			}
		}

		private void ct_Enter(object sender, EventArgs e)
		{
			((Control)sender).BackColor = Color.Aqua;
		}

		private void ct_KeyDown(object sender, KeyEventArgs e)
		{
			int i;
			Exception exception;
			Control control = (Control)sender;
			if (e.KeyCode.ToString() == "Return")
			{
				for (i = 0; i < (int)this.ctr.Length; i++)
				{
					if (this.ctr[i].Name == control.Name)
					{
						try
						{
							this.ctr[i + 1].Focus();
							this.ctr[i].BackColor = Color.White;
						}
						catch (IndexOutOfRangeException indexOutOfRangeException)
						{
							this.ctr[0].Focus();
							this.ctr[0].BackColor = Color.Aqua;
							this.ctr[i].BackColor = Color.White;
						}
						catch (Exception exception1)
						{
							exception = exception1;
							this.ctr[0].Focus();
							this.ctr[0].BackColor = Color.Aqua;
							this.ctr[i].BackColor = Color.White;
						}
					}
				}
			}
			if (e.KeyCode.ToString() == "Down")
			{
				for (i = 0; i < (int)this.ctr.Length; i++)
				{
					if (this.ctr[i].Name == control.Name)
					{
						try
						{
							this.ctr[i + 1].Focus();
							this.ctr[i + 1].BackColor = Color.Aqua;
							this.ctr[i].BackColor = Color.White;
						}
						catch (Exception exception2)
						{
							exception = exception2;
						}
					}
				}
			}
			if (e.KeyCode.ToString() == "Up")
			{
				for (i = 0; i < (int)this.ctr.Length; i++)
				{
					if (this.ctr[i].Name == control.Name)
					{
						try
						{
							this.ctr[i - 1].Focus();
							this.ctr[i - 1].BackColor = Color.Aqua;
							this.ctr[i].BackColor = Color.White;
						}
						catch (Exception exception3)
						{
							exception = exception3;
						}
					}
				}
			}
		}

		public void StartFocuse(Control ctr)
		{
			ctr.Focus();
			ctr.BackColor = Color.Aqua;
		}
	}
}