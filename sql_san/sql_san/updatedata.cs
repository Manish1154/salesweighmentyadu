using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace sql_san
{
	public class updatedata
	{
		public Dictionary<string, string> data = new Dictionary<string, string>();

		public List<where> wheredata = new List<where>();

		public updatedata()
		{
		}

		public bool update(string table, int rowno)
		{
			//KeyValuePair<string, string> datum = new KeyValuePair<string, string>();
			//where wheredatum = null;
			DateTime value;
			string str = "";
			string[] strArrays = new string[this.data.Count];
			int num = 0;
			foreach (KeyValuePair<string, string> datum in this.data)
			{
				str = string.Concat(str, datum.Key, "=@", datum.Key);
				if (num + 1 != this.data.Count)
				{
					str = string.Concat(str, ",");
				}
				num++;
			}
			string str1 = string.Concat("update ", table, " set ", str);
			if (this.wheredata != null)
			{
				str1 = string.Concat(str1, " where ");
				string str2 = " ";
				int num1 = 0;
				foreach (where wheredatum in this.wheredata)
				{
					if (num1 != 0)
					{
						object obj = str2;
						object[] objArray = new object[] { obj, " ", wheredatum.candition, " " };
						str2 = string.Concat(objArray);
					}
					str2 = ((wheredatum.col_variable == null ? true : !(wheredatum.col_variable != "")) ? string.Concat(str2, wheredatum.column_name, " =@", wheredatum.column_name) : string.Concat(str2, wheredatum.column_name, " =@", wheredatum.col_variable));
					num1++;
				}
				str1 = string.Concat(str1, str2);
			}
			SqlCommand sqlCommand = new SqlCommand(str1, Connection.sqlcon);
			foreach (KeyValuePair<string, string> keyValuePair in this.data)
			{
				sqlCommand.Parameters.Add(new SqlParameter(keyValuePair.Key, keyValuePair.Value));
			}
			if (this.wheredata != null)
			{
				foreach (where _where in this.wheredata)
				{
					string text = "";
					if (_where.data_from == where.da_from.Control)
					{
						if (_where.control_data.GetType() != typeof(DateTimePicker))
						{
							text = _where.control_data.Text;
						}
						else
						{
							value = ((DateTimePicker)_where.control_data).Value;
							text = value.ToString("MM/dd/yyyy");
						}
					}
					else if (_where.data_from == where.da_from.Datagridview)
					{
						if (_where.wdgv[_where.dgv_column, rowno].Value != null)
						{
							if (!_where.is_date_time)
							{
								text = _where.wdgv[_where.dgv_column, rowno].Value.ToString();
							}
							else
							{
								value = DateTime.Parse(_where.wdgv[_where.dgv_column, rowno].Value.ToString());
								text = value.ToString("MM/dd/yyyy");
							}
						}
					}
					else if (_where.data_from == where.da_from.Text)
					{
						text = _where.Text;
					}
					if ((_where.col_variable == null ? true : !(_where.col_variable != "")))
					{
						sqlCommand.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), text));
					}
					else
					{
						sqlCommand.Parameters.Add(new SqlParameter(string.Concat("@", _where.col_variable), text));
					}
				}
			}
			sqlCommand.ExecuteNonQuery();
			return true;
		}
	}
}