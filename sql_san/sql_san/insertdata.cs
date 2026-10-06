using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace sql_san
{
	public class insertdata
	{
		public Dictionary<string, string> data = new Dictionary<string, string>();

		public insertdata()
		{
		}

		public bool insert(string table)
		{
			//KeyValuePair<string, string> datum = new KeyValuePair<string, string>();
			bool flag = false;
			try
			{
				string str = "";
				string str1 = "";
				string[] value = new string[this.data.Count];
				int num = 0;
				foreach (KeyValuePair<string, string> datum in this.data)
				{
					str1 = string.Concat(str1, datum.Key);
					str = ((!datum.Key.StartsWith("[") ? true : !datum.Key.EndsWith("]")) ? string.Concat(str, "@", datum.Key) : string.Concat(str, "@", datum.Key.Substring(1, datum.Key.Length - 2)));
					value[num] = datum.Value;
					if (num + 1 != this.data.Count)
					{
						str = string.Concat(str, ",");
						str1 = string.Concat(str1, ",");
					}
					num++;
				}
				string[] strArrays = new string[] { "insert into ", table, " (", str1, ") values(", str, ")" };
				string str2 = string.Concat(strArrays);
				SqlCommand sqlCommand = new SqlCommand(str2, Connection.sqlcon);
				foreach (KeyValuePair<string, string> keyValuePair in this.data)
				{
					if ((!keyValuePair.Key.StartsWith("[") ? true : !keyValuePair.Key.EndsWith("]")))
					{
						sqlCommand.Parameters.Add(new SqlParameter(keyValuePair.Key, keyValuePair.Value));
					}
					else
					{
						sqlCommand.Parameters.Add(new SqlParameter(keyValuePair.Key.Substring(1, keyValuePair.Key.Length - 2), keyValuePair.Value));
					}
				}
				sqlCommand.ExecuteNonQuery();
				flag = true;
			}
			catch (Exception exception1)
			{
				Exception exception = exception1;
				san_form.speaker.SpeakAsync("Some Errors Occers.");
				MessageBox.Show(exception.Message);
			}
			return flag;
		}
	}
}