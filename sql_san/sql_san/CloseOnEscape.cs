using System;
using System.Collections;
using System.Windows.Forms;
using System.Windows.Forms.Layout;

namespace sql_san
{
	public class CloseOnEscape
	{
		private Form fm;

		public CloseOnEscape(Form frm)
		{
			this.fm = frm;
			foreach (Control control in frm.Controls)
			{
				this.close(control);
				control.KeyDown += new KeyEventHandler(this.ctr_KeyDown);
			}
		}

		private void close(Control control)
		{
			foreach (Control control1 in control.Controls)
			{
				if (control1.Controls.Count > 0)
				{
					this.close(control1);
				}
				control1.KeyDown += new KeyEventHandler(this.ctr_KeyDown);
			}
		}

		private void ctr_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.KeyCode.ToString() == "Escape")
			{
				this.fm.Close();
			}
		}
	}
}