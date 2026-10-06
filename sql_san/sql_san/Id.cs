using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace sql_san
{
	internal class Id
	{
		private string id = "";

		private string c;

		public Id()
		{
		}

		public string ad(int g)
		{
			string str = "";
			string str1 = g.ToString();
			if (str1.Length == 1)
			{
				str = string.Concat("0000", str1);
			}
			else if (str1.Length == 2)
			{
				str = string.Concat("000", str1);
			}
			else if (str1.Length == 3)
			{
				str = string.Concat("00", str1);
			}
			else if (str1.Length == 4)
			{
				str = string.Concat("0", str1);
			}
			else if (str1.Length == 5)
			{
				str = str1 ?? "";
			}
			return str;
		}

		public string getId(string table, string column)
		{
			int year = DateTime.Now.Year;
			int month = DateTime.Now.Month;
			string str = "";
			str = (month.ToString().Length >= 2 ? month.ToString() : string.Concat("0", month));
			string str1 = year.ToString();
			int length = year.ToString().Length;
			str1 = str1.Substring(2, length - 2);
			string str2 = this.getval(table, column);
			if (!(str2 == ""))
			{
				string str3 = str2.Substring(2, 2);
				string str4 = str2.Substring(0, 2);
				if (Convert.ToInt32(str1) > Convert.ToInt32(str4))
				{
					str1 = Convert.ToInt32(str1).ToString();
				}
				int num = str2.ToString().Length;
				this.c = str2.Substring(4);
				int num1 = Convert.ToInt32(this.c);
				if (Convert.ToInt32(str3) != Convert.ToInt32(str))
				{
					num1 = 0;
				}
				num1++;
				this.id = string.Concat(str1, str, this.ad(num1));
			}
			else
			{
				str2 = "1";
				this.id = string.Concat(str1, str, this.ad(Convert.ToInt32(str2)));
			}
			return this.id;
		}

		private string getval(string table, string column)
		{
			string str = "";
			SqlCommand sqlCommand = new SqlCommand(string.Concat("select ", column, " from ", table), connectionpool.sqlpool[0]);
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			while (sqlDataReader.Read())
			{
				str = sqlDataReader[0].ToString();
			}
			sqlDataReader.Close();
			return str;
		}
	}
}