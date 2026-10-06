using System;
using System.Collections;
using System.Drawing;
using System.Reflection;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace sql_san
{
	public class works
	{
		private Control[] updategroup = null;

		private Control[] savegroup = null;

		public Control[] save_group_controls
		{
			get
			{
				return this.savegroup;
			}
			set
			{
				this.savegroup = value;
			}
		}

		public Control[] Update_group_controls
		{
			get
			{
				return this.updategroup;
			}
			set
			{
				this.updategroup = value;
			}
		}

		public works()
		{
		}

		public void ColorForm(Form frm, Color color)
		{
			frm.BackColor = color;
		}

		private void dotransparent(Control ctr)
		{
		}

		public void frmgrid(DataGridView grid)
		{
			DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle();
			grid.AllowUserToAddRows = false;
			grid.AllowUserToDeleteRows = false;
			dataGridViewCellStyle.BackColor = Color.FromArgb(192, 255, 255);
			grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle;
			grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
			grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			grid.RowHeadersVisible = false;
			grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			grid.ShowEditingIcon = false;
		}

		public void onlydigit(TextBox tb)
		{
			tb.KeyPress += new KeyPressEventHandler(this.tb_KeyPress);
		}

		public void setbordernone(Control[] ctr)
		{
			Control[] controlArray = ctr;
			for (int i = 0; i < (int)controlArray.Length; i++)
			{
				Control control = controlArray[i];
				if (control.GetType().Name == "TextBox")
				{
					((TextBox)control).BorderStyle = BorderStyle.None;
				}
			}
		}

		public void SetDownLocation(Form frm, Control ctr)
		{
			int height = frm.Size.Height;
			Size size = ctr.Size;
			ctr.Location = new Point(0, height - size.Height * 2);
			ctr.Width = frm.Width;
		}

		public void SetHeightWidth(Form frm, Control ctr)
		{
			ctr.Size = new Size(frm.Width, frm.Height);
		}

		public void SetInCenter(Form frm, Control ctr)
		{
			Size size = frm.Size;
			int width = size.Width / 2;
			size = ctr.Size;
			int num = width - size.Width / 2;
			size = frm.Size;
			int height = size.Height / 2;
			size = ctr.Size;
			ctr.Location = new Point(num, height - size.Height / 2);
		}

		public void SetInCenter(Control frm, Control ctr)
		{
			Size size = frm.Size;
			int width = size.Width / 2;
			size = ctr.Size;
			ctr.Location = new Point(width - size.Width / 2, ctr.Location.Y);
		}

		public void settransparentbackcolor(Form frm)
		{
			foreach (Control control in frm.Controls)
			{
				if (!(control.GetType().ToString() == "Label"))
				{
					try
					{
						control.BackColor = Color.Transparent;
					}
					catch (Exception exception)
					{
					}
				}
				else
				{
					control.BackColor = Color.Transparent;
				}
			}
		}

		public void SetWidth(Form frm, Control ctr)
		{
			ctr.Size = new Size(frm.Width, ctr.Height);
		}

		public bool show_save_group()
		{
			int i;
			bool flag = false;
			try
			{
				Control[] controlArray = this.updategroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = false;
				}
				controlArray = this.savegroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = true;
				}
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		public bool show_save_group(Form current_form)
		{
			int i;
			bool flag = false;
			try
			{
				DoBlank doBlank = new DoBlank(current_form);
				Control[] controlArray = this.updategroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = false;
				}
				controlArray = this.savegroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = true;
				}
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		public bool show_update_group()
		{
			int i;
			bool flag = false;
			try
			{
				Control[] controlArray = this.updategroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = true;
				}
				controlArray = this.savegroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = false;
				}
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		public bool show_update_group(Form Current_form)
		{
			int i;
			bool flag = false;
			try
			{
				DoBlank doBlank = new DoBlank(Current_form);
				Control[] controlArray = this.updategroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = true;
				}
				controlArray = this.savegroup;
				for (i = 0; i < (int)controlArray.Length; i++)
				{
					controlArray[i].Enabled = false;
				}
				flag = true;
			}
			catch
			{
				flag = false;
			}
			return flag;
		}

		public void speek_msg(string msg)
		{
			san_form.speaker.Rate = -3;
			san_form.speaker.SpeakAsync(msg);
		}

		private void tb_KeyPress(object sender, KeyPressEventArgs e)
		{
			bool flag = false;
			Control control = (Control)sender;
			char keyChar = e.KeyChar;
			if (((keyChar < Convert.ToChar(Keys.D0) || keyChar > Convert.ToChar(Keys.D9)) && keyChar != Convert.ToChar(Keys.Back) ? keyChar != Convert.ToChar(Keys.Delete) : false))
			{
				flag = true;
			}
			e.Handled = flag;
		}
	}
}