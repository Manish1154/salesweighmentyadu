using System;
using System.Data.OleDb;
using System.Data.SqlClient;

namespace sql_san
{
	public class Ids
	{
		private DataWork dw;

		public Ids()
		{
		}

		public int countrows(string table, SqlConnection cn)
		{
			int num = 0;
			SqlDataReader sqlDataReader = this.dw.@select("*", table, cn);
			try
			{
				int num1 = 0;
				while (sqlDataReader.Read())
				{
					if (num1 < Convert.ToInt32(sqlDataReader[0]))
					{
						num1 = Convert.ToInt32(sqlDataReader[0]);
					}
				}
				if (num1 != 0)
				{
					num = num1;
					num++;
				}
				else
				{
					num = 1;
				}
				sqlDataReader.Close();
			}
			catch (Exception exception)
			{
				Console.WriteLine(exception);
				sqlDataReader.Close();
			}
			return num;
		}

		public string countRows(string s)
		{
			string str = "";
			try
			{
				string str1 = "";
				SqlDataReader sqlDataReader = this.dw.@select("*", s);
				while (sqlDataReader.Read())
				{
					str1 = sqlDataReader[0].ToString();
				}
				if (!(str1 == ""))
				{
					str = str1.Substring(this.su(str1) - 1);
					str = string.Concat(str, "/", str1.Substring(1, 2));
				}
				else
				{
					str = "0";
				}
				sqlDataReader.Close();
			}
			catch (Exception exception)
			{
				Console.WriteLine(exception);
			}
			return str;
		}

		public string countRows(string s, OleDbConnection cn)
		{
			string str = "";
			try
			{
				string str1 = "";
				OleDbDataReader oleDbDataReader = (new DataWork()).@select("*", s, cn);
				while (oleDbDataReader.Read())
				{
					str1 = oleDbDataReader[0].ToString();
				}
				if (!(str1 == ""))
				{
					str = str1.Substring(this.su(str1) - 1);
					str = string.Concat(str, "/", str1.Substring(1, 2));
				}
				else
				{
					str = "0";
				}
			}
			catch (Exception exception)
			{
				Console.WriteLine(exception);
			}
			return str;
		}

		public string getoledbnextid(OleDbConnection cn, string table, string field, string text)
		{
			OleDbCommand oleDbCommand = new OleDbCommand(string.Concat("select ", field, " from ", table), cn);
			OleDbDataReader oleDbDataReader = oleDbCommand.ExecuteReader();
			int num = 1;
			int length = text.Length;
			int num1 = 0;
			string str = null;
			while (oleDbDataReader.Read())
			{
				string str1 = oleDbDataReader[0].ToString();
				string str2 = str1.Substring(length + 1, str1.Length - (length + 1));
				int num2 = Convert.ToInt32(str2);
				if (num2 > num1)
				{
					num1 = num2;
				}
			}
			str = (!(str == "") ? string.Concat(text, "_", num1 + 1) : string.Concat(text, "_", num));
			oleDbDataReader.Close();
			return str;
		}

		public string getsqlnextid(SqlConnection cn, string table, string field, string text)
		{
			SqlCommand sqlCommand = new SqlCommand(string.Concat("select ", field, " from ", table), cn);
			SqlDataReader sqlDataReader = sqlCommand.ExecuteReader();
			int num = 1;
			int length = text.Length;
			int num1 = 0;
			string str = null;
			while (sqlDataReader.Read())
			{
				string str1 = sqlDataReader[0].ToString();
				string str2 = str1.Substring(length + 1, str1.Length - (length + 1));
				int num2 = Convert.ToInt32(str2);
				if (num2 > num1)
				{
					num1 = num2;
				}
			}
			str = (!(str == "") ? string.Concat(text, "_", num1 + 1) : string.Concat(text, "_", num));
			sqlDataReader.Close();
			return str;
		}

		public string ma(string ass)
		{
			string str = "";
			if (ass.Length == 1)
			{
				str = string.Concat("0000", ass);
			}
			else if (ass.Length == 2)
			{
				str = string.Concat("000", ass);
			}
			else if (ass.Length == 3)
			{
				str = string.Concat("00", ass);
			}
			else if (ass.Length == 4)
			{
				str = string.Concat("0", ass);
			}
			else if (ass.Length == 5)
			{
				str = ass ?? "";
			}
			return str;
		}

		public string setId(string s, string t, SqlConnection cn)
		{
			string str;
			string str1;
			this.dw = new DataWork(cn);
			int month = DateTime.Now.Month;
			int year = DateTime.Now.Year;
			string str2 = "";
			t = this.countRows(t);
			int num = 1;
			if (t != "0")
			{
				num = Convert.ToInt32(t.Substring(0, t.IndexOf("/")));
				num++;
				str2 = t.Substring(t.IndexOf("/") + 1);
			}
			if (month <= 3)
			{
				str = string.Concat(year);
				str = str.Substring(2);
				s = string.Concat(s, str);
				str1 = string.Concat(num);
				s = string.Concat(s, this.ma(str1));
			}
			else
			{
				str = string.Concat(year + 1);
				str = str.Substring(2);
				s = string.Concat(s, str);
				str1 = (!(str == str2) ? "1" : string.Concat(num));
				s = string.Concat(s, this.ma(str1));
			}
			return s;
		}

		public string setId(string s, string t, OleDbConnection cn)
		{
			string str;
			string str1;
			int month = DateTime.Now.Month;
			int year = DateTime.Now.Year;
			string str2 = "";
			t = this.countRows(t, cn);
			int num = 0;
			if (t != "0")
			{
				num = Convert.ToInt32(t.Substring(0, t.IndexOf("/")));
				num++;
				str2 = t.Substring(t.IndexOf("/") + 1);
			}
			if (month <= 3)
			{
				str = string.Concat(year);
				str = str.Substring(2, 4);
				s = string.Concat(s, str);
				str1 = string.Concat(num);
				s = string.Concat(s, this.ma(str1));
			}
			else
			{
				str = string.Concat(year + 1);
				str = str.Substring(2);
				s = string.Concat(s, str);
				str1 = (!(str == str2) ? "1" : string.Concat(num));
				s = string.Concat(s, this.ma(str1));
			}
			return s;
		}

		public string setId(string table, SqlConnection cn)
		{
			this.dw = new DataWork()
			{
				conn = cn
			};
			return this.countrows(table, cn).ToString();
		}

		private int su(string t)
		{
			int num = 3;
			string str = "0";
			do
			{
				str = t.Substring(num, 1);
				num++;
			}
			while (str == "0");
			return num;
		}
	}
}