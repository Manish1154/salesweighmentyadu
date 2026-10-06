using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class CustomControl1 : Panel
	{
		private IContainer components = null;

		public CustomControl1()
		{
			this.InitializeComponent();
		}

		protected override void Dispose(bool disposing)
		{
			if ((!disposing ? false : this.components != null))
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
		}

		protected override void OnPaint(PaintEventArgs pe)
		{
			base.OnPaint(pe);
		}
	}
}