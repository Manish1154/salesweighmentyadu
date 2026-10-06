using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;

namespace sql_san
{
	public class SForm : Form
	{
		private IContainer components = null;

		private Panel panel1;

		private PictureBox pictureBox1;

		private Label label1;

		public string MenuName
		{
			get;
			set;
		}

		public SForm()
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
			this.panel1 = new Panel();
			this.label1 = new Label();
			this.pictureBox1 = new PictureBox();
			this.panel1.SuspendLayout();
			((ISupportInitialize)this.pictureBox1).BeginInit();
			base.SuspendLayout();
			this.panel1.BackColor = Color.Black;
			this.panel1.BorderStyle = BorderStyle.FixedSingle;
			this.panel1.Controls.Add(this.label1);
			this.panel1.Controls.Add(this.pictureBox1);
			this.panel1.Dock = DockStyle.Top;
			this.panel1.Location = new Point(0, 0);
			this.panel1.Name = "panel1";
			this.panel1.Size = new System.Drawing.Size(346, 28);
			this.panel1.TabIndex = 0;
			this.label1.AutoSize = true;
			this.label1.Location = new Point(8, 6);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(35, 13);
			this.label1.TabIndex = 1;
			this.label1.Text = "label1";
			this.pictureBox1.Cursor = Cursors.Hand;
			this.pictureBox1.Dock = DockStyle.Right;
			this.pictureBox1.Image = Resource.deletered;
			this.pictureBox1.Location = new Point(315, 0);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(29, 26);
			this.pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			this.pictureBox1.Click += new EventHandler(this.pictureBox1_Click);
			base.ClientSize = new System.Drawing.Size(346, 262);
			base.Controls.Add(this.panel1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
			base.KeyPreview = true;
			base.Name = "SForm";
			base.Load += new EventHandler(this.SForm_Load);
			
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((ISupportInitialize)this.pictureBox1).EndInit();
			base.ResumeLayout(false);
		}

		private void pictureBox1_Click(object sender, EventArgs e)
		{
			base.Close();
		}

		private void SForm_KeyDown(object sender, KeyEventArgs e)
		{
		}

		private void SForm_Load(object sender, EventArgs e)
		{
			this.AutoScroll = true;
			this.label1.Text = this.Text;
			this.label1.Font = this.Font;
			this.label1.Font = new System.Drawing.Font(this.Font.FontFamily, 10f, FontStyle.Bold);
			this.label1.ForeColor = Color.White;
		}
	}
}