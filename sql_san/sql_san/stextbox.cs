using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class stextbox : TextBox
	{
		private bool help = false;

		private Control helpcontrol = null;

		private IContainer components = null;

		public Control help_control
		{
			get
			{
				return this.helpcontrol;
			}
			set
			{
				this.helpcontrol = value;
			}
		}

		public stextbox()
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
	}
}