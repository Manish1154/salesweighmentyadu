using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	public class san_TabPage : TabPage
	{
		private IContainer components = null;

		public san_TabPage()
		{
			this.InitializeComponent();
		}

		public san_TabPage(string name) : base(name)
		{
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

		protected override void OnPaint(PaintEventArgs e)
		{
			base.OnPaint(e);
			Graphics graphics = e.Graphics;
			System.Drawing.Font font = new System.Drawing.Font("Calibri", 10f, FontStyle.Bold);
			Brush red = Brushes.Red;
			Rectangle bounds = base.Bounds;
			float right = (float)(bounds.Right - 15);
			bounds = base.Bounds;
			graphics.DrawString("x", font, red, right, (float)(bounds.Top + 4));
		}
	}
}