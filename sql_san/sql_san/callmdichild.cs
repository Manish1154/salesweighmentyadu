using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class callmdichild
	{
		private Form _showform;

		private callmdichild.type_of_form_show _showtype = callmdichild.type_of_form_show.form;

		private Keys _onkey;

		private Control _oncontrol;

		public Control oncontrol
		{
			get
			{
				return this._oncontrol;
			}
			set
			{
				this._oncontrol = value;
			}
		}

		public Keys onkey
		{
			get
			{
				return this._onkey;
			}
			set
			{
				this._onkey = value;
			}
		}

		[Category("Form Object")]
		public Form showform
		{
			get
			{
				return this._showform;
			}
			set
			{
				this._showform = value;
			}
		}

		public callmdichild.type_of_form_show showtype
		{
			get
			{
				return this._showtype;
			}
			set
			{
				this._showtype = value;
			}
		}

		public callmdichild()
		{
		}

		public enum type_of_form_show
		{
			form,
			dialog
		}
	}
}