using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace sql_san
{
	public class roundbutton : Button
	{
		private roundbutton.buttont buttontype;

		public roundbutton.buttont button_type
		{
			get
			{
				return this.buttontype;
			}
			set
			{
				this.buttontype = value;
			}
		}

		public roundbutton()
		{
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			GraphicsPath graphicsPath;
			System.Drawing.Size clientSize;
			if (this.button_type != roundbutton.buttont.round)
			{
				graphicsPath = new GraphicsPath();
				int width = base.ClientSize.Width;
				clientSize = base.ClientSize;
				Rectangle rectangle = new Rectangle(2, 2, width, clientSize.Height);
				graphicsPath.AddRectangle(rectangle);
				base.Region = new System.Drawing.Region(graphicsPath);
				base.OnPaint(e);
			}
			else
			{
				graphicsPath = new GraphicsPath();
				clientSize = base.ClientSize;
				int num = clientSize.Width - 5;
				clientSize = base.ClientSize;
				graphicsPath.AddEllipse(2, 2, num, clientSize.Height - 5);
				base.Region = new System.Drawing.Region(graphicsPath);
				base.OnPaint(e);
			}
		}

		public enum buttont
		{
			round,
			rectengle
		}
	}
}