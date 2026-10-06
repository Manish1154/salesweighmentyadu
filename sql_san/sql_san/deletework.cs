using System;
using System.ComponentModel;
using System.Windows.Forms;

namespace sql_san
{
	public class deletework
	{
		private string table;

		private where[] candi;

		private Button delbtn;

		[DisplayName("Where Condition")]
		public where[] candition
		{
			get
			{
				return this.candi;
			}
			set
			{
				this.candi = value;
			}
		}

		public Button delete_button
		{
			get
			{
				return this.delbtn;
			}
			set
			{
				this.delbtn = value;
			}
		}

		[DisplayName("Table name")]
		public string tablename
		{
			get
			{
				return this.table;
			}
			set
			{
				this.table = value;
			}
		}

		public deletework()
		{
		}

		public void start()
		{
		}
	}
}