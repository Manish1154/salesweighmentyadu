using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
	[ProvideProperty("requiered", typeof(Control))]
	[ProvideProperty("serial", typeof(Control))]
	public class submitform : Component, IExtenderProvider
	{
		public Hashtable control_list = new Hashtable();

		private Button submitbutton;

		private Control[] req_control;

		private Form frm;

		private Control s_focuse;

		private IContainer components = null;

		public Form getform
		{
			get
			{
				return this.frm;
			}
			set
			{
				this.frm = value;
				this.frm.Load += new EventHandler(this.frm_Load);
			}
		}

		public Control[] RequieredControls
		{
			get
			{
				return this.getrcontrollength();
			}
		}

		public Control start_focuse
		{
			get
			{
				return this.s_focuse;
			}
			set
			{
				this.s_focuse = value;
				this.startf();
			}
		}

		public Button SubmitButton
		{
			get
			{
				return this.submitbutton;
			}
			set
			{
				this.submitbutton = value;
			}
		}

		public submitform()
		{
			this.InitializeComponent();
		}

		public submitform(IContainer container)
		{
			container.Add(this);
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

		private void frm_Load(object sender, EventArgs e)
		{
			//Control key = null;
			int num = 0;
			foreach (Control key in this.control_list.Keys)
			{
				if (((submitform.parom)this.control_list[key]).serial > 0)
				{
					num++;
				}
			}
			Control[] controlArray = new Control[num];
			for (int i = 0; i < num; i++)
			{
				foreach (Control control in this.control_list.Keys)
				{
					if (((submitform.parom)this.control_list[control]).serial == i + 1)
					{
						controlArray[i] = control;
					}
				}
			}
			Focuse focuse = new Focuse(controlArray);
		}

		private Control[] getrcontrollength()
		{
			//Control key = null;
			int num = 0;
			foreach (Control key in this.control_list.Keys)
			{
				if (((submitform.parom)this.control_list[key]).requiered)
				{
					num++;
				}
			}
			this.req_control = new Control[num];
			num = 0;
			foreach (Control control in this.control_list.Keys)
			{
				if (((submitform.parom)this.control_list[control]).requiered)
				{
					this.req_control[num] = control;
					num++;
				}
			}
			return this.req_control;
		}

		public bool Getrequiered(Control ctr)
		{
			bool flag;
			flag = (!this.control_list.Contains(ctr) ? false : ((submitform.parom)this.control_list[ctr]).requiered);
			return flag;
		}

		public int Getserial(Control ctr)
		{
			int num;
			if (!this.control_list.Contains(ctr))
			{
				num = 0;
			}
			else
			{
				submitform.parom item = (submitform.parom)this.control_list[ctr];
				num = (item.serial != 0 ? item.serial : 0);
			}
			return num;
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
		}

		public void Setrequiered(Control ctr, bool val)
		{
			submitform.parom _parom;
			if (!this.control_list.Contains(ctr))
			{
				_parom = new submitform.parom()
				{
					requiered = val
				};
				this.control_list.Add(ctr, _parom);
				if (val)
				{
					ctr.BackColor = Color.Red;
				}
			}
			else
			{
				_parom = (submitform.parom)this.control_list[ctr];
				if (_parom.requiered != val)
				{
					_parom.requiered = val;
					this.control_list[ctr] = _parom;
					if (val)
					{
						ctr.BackColor = Color.Red;
					}
				}
			}
		}

		public void Setserial(Control ctr, int val)
		{
			submitform.parom _parom;
			if (!this.control_list.Contains(ctr))
			{
				_parom = new submitform.parom()
				{
					serial = val
				};
				this.control_list.Add(ctr, _parom);
			}
			else
			{
				_parom = (submitform.parom)this.control_list[ctr];
				_parom.serial = val;
				this.control_list[ctr] = _parom;
			}
		}

		private void startf()
		{
			(new Focuse()).StartFocuse(this.s_focuse);
		}

		bool System.ComponentModel.IExtenderProvider.CanExtend(object target)
		{
			return (target == null ? false : true);
		}

		private class parom
		{
			public bool requiered;

			public int serial;

			public parom()
			{
			}
		}
	}
}