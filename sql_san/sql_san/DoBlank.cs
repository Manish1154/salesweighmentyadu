using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Reflection;
using System.Windows.Forms;

namespace sql_san
{
	public class DoBlank
	{
		public DoBlank(Form frm)
		{
			foreach (Control control in frm.Controls)
			{
				this.doblank(control);
			}
		}

		public DoBlank()
		{
		}

		public DoBlank(Control ctr)
		{
			this.doblank(ctr);
		}

		public DoBlank(DataSet ds)
		{
			foreach (DataTable table in ds.Tables)
			{
				foreach (DataColumn column in table.Columns)
				{
					column.Dispose();
				}
			}
		}

		public void ClearDataGridView(DataGridView dgv)
		{
			for (int i = 0; i < dgv.RowCount; i++)
			{
				dgv.Rows.RemoveAt(i);
			}
		}

		private void doblank(Control ctr)
		{
			try
			{
				foreach (Control control in ctr.Controls)
				{
					this.doblank(control);
				}
				if (ctr.GetType().Name == "PictureBox")
				{
					((PictureBox)ctr).ImageLocation = "";
				}
				else if (!(ctr.GetType().Name == "TextBox" || ctr.GetType().Name == "ComboBox" ? false : !(ctr.GetType().Name == "RichTextBox")))
				{
					ctr.Text = "";
				}
				else if (ctr.GetType().Name == "MaskedTextBox")
				{
					ctr.Text = "";
				}
				else if (ctr.GetType() == typeof(CheckBox))
				{
					((CheckBox)ctr).Checked = false;
				}
				else if (ctr.GetType() == typeof(RadioButton))
				{
					((RadioButton)ctr).Checked = false;
				}
			}
			catch (Exception exception)
			{
			}
		}
	}
}