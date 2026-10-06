using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	public class expender : Panel
	{
		private Panel header = new Panel();

		private Label lb = new Label();

		private PictureBox pb = new PictureBox();

		private string imgminus = "Minus.png";

		private string imgplus = "plus.png";

		private int thisheight = 0;

		private Timer timer = new Timer();

		private string timertype = "";

		private IContainer components = null;

		public System.Drawing.Font header_fornt
		{
			get
			{
				return this.lb.Font;
			}
			set
			{
				this.lb.Font = value;
			}
		}

		public int header_height
		{
			get
			{
				return this.header.Height;
			}
			set
			{
				this.header.Height = value;
			}
		}

		public Color headerbackcolor
		{
			get
			{
				return this.header.BackColor;
			}
			set
			{
				this.header.BackColor = value;
			}
		}

		public System.Windows.Forms.BorderStyle headerborder
		{
			get
			{
				return this.header.BorderStyle;
			}
			set
			{
				this.header.BorderStyle = value;
			}
		}

		public Color headerforecolor
		{
			get
			{
				return this.header.ForeColor;
			}
			set
			{
				this.header.ForeColor = value;
			}
		}

		public int headerheight
		{
			get
			{
				return this.header.Height;
			}
			set
			{
				this.header.Height = value;
			}
		}

		public string headerimgminus
		{
			get
			{
				return this.imgminus;
			}
			set
			{
				this.imgminus = value;
			}
		}

		public string headerimgplus
		{
			get
			{
				return this.imgplus;
			}
			set
			{
				this.imgplus = value;
			}
		}

		public string headertext
		{
			get
			{
				return this.lb.Text;
			}
			set
			{
				this.lb.Text = value;
			}
		}

		public System.Windows.Forms.BorderStyle headertext_border
		{
			get
			{
				return this.lb.BorderStyle;
			}
			set
			{
				this.lb.BorderStyle = value;
			}
		}

		public int headerwidth
		{
			get
			{
				return this.header.Width;
			}
			set
			{
				this.header.Width = value;
			}
		}

		public System.Windows.Forms.BorderStyle iconeborder
		{
			get
			{
				return this.pb.BorderStyle;
			}
			set
			{
				this.pb.BorderStyle = value;
			}
		}

		public PictureBoxSizeMode iconesizemode
		{
			get
			{
				return this.pb.SizeMode;
			}
			set
			{
				this.pb.SizeMode = value;
			}
		}

		public expender()
		{
			this.InitializeComponent();
			this.lb.AutoSize = true;
			base.Controls.Add(this.header);
			this.header.Controls.Add(this.lb);
			this.header.BackColor = Color.Red;
			this.header.Height = 25;
			this.pb.Height = 20;
			this.pb.Width = 20;
			this.header.Controls.Add(this.pb);
			this.pb.BringToFront();
			this.pb.ImageLocation = this.imgminus;
			this.pb.Click += new EventHandler(this.pb_Click);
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
			this.header.Width = base.Width;
			this.pb.Location = new Point(base.Width - (this.pb.Width + 5), this.header.Height / 2 - this.pb.Height / 2);
		}

		private void pb_Click(object sender, EventArgs e)
		{
			this.timer.Interval = 10;
			if (this.pb.ImageLocation == this.imgminus)
			{
				this.thisheight = base.Height;
				this.timer.Tick += new EventHandler(this.timer_Tick);
				this.timer.Start();
			}
			else if (this.pb.ImageLocation == this.imgplus)
			{
				this.timer.Tick += new EventHandler(this.timer_Tick1);
				this.timer.Start();
			}
		}

		private void timer_Tick(object sender, EventArgs e)
		{
			if (base.Height < this.header.Height)
			{
				this.pb.ImageLocation = this.imgplus;
				this.timer.Stop();
				this.timer.Tick -= new EventHandler(this.timer_Tick);
			}
			else
			{
				base.Height = base.Height - 1;
			}
		}

		private void timer_Tick1(object sender, EventArgs e)
		{
			if (base.Height >= this.thisheight)
			{
				this.pb.ImageLocation = this.imgminus;
				this.timer.Stop();
				this.timer.Tick -= new EventHandler(this.timer_Tick1);
			}
			else
			{
				base.Height = base.Height + 1;
			}
		}
	}
}