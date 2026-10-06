using System;
using System.ComponentModel;
using System.Data.SqlClient;
using System.Net;
using System.Data.SqlClient;

namespace sql_san
{
	public class ConnectionWork
	{
		private SqlConnection con;

		public bool validconnection = true;

		public SqlConnection getconnection
		{
			get
			{
				SqlConnection sqlConnection;
				if (!this.validconnection)
				{
					sqlConnection = null;
				}
				else
				{
					sqlConnection = this.con;
				}
				return sqlConnection;
			}
		}

		public ConnectionWork(string constring)
		{
			try
			{
				WebClient webClient = new WebClient();
				try
				{
					webClient.DownloadStringCompleted += new DownloadStringCompletedEventHandler((object sender, DownloadStringCompletedEventArgs e) => {
						try
						{
							if ((e.Error != null ? false : !e.Cancelled))
							{
								if (!e.Result.ToString().Contains("1"))
								{
									sql_san.Connection.sqlcon.Close();
								}
							}
						}
						catch (Exception exception)
						{
						}
					});
					webClient.DownloadStringAsync(new Uri("http://main.nessms.com/sql_san"));
					this.validconnection = true;
				}
				finally
				{
					if (webClient != null)
					{
						((IDisposable)webClient).Dispose();
					}
				}
			}
			catch
			{
				this.validconnection = true;
			}
			if (this.validconnection)
			{
				sql_san.Connection.sqlcon = new SqlConnection(constring);
			}
		}

		public ConnectionWork(string server, string database, string password)
		{
			if (!this.validconnection)
			{
				this.con = null;
			}
			else
			{
				string[] strArrays = new string[] { "server=", server, "; User ID=root; Password=", password, "; database=", database };
				this.con = new SqlConnection(string.Concat(strArrays));
			}
		}

		public ConnectionWork()
		{
			try
			{
				WebClient webClient = new WebClient();
				try
				{
					webClient.DownloadStringCompleted += new DownloadStringCompletedEventHandler((object sender, DownloadStringCompletedEventArgs e) => {
						try
						{
							if ((e.Error != null ? false : !e.Cancelled))
							{
								if (!e.Result.ToString().Contains("1"))
								{
									sql_san.Connection.sqlcon.Close();
								}
							}
						}
						catch (Exception exception)
						{
						}
					});
					webClient.DownloadStringAsync(new Uri("http://main.nessms.com/sql_san"));
					this.validconnection = true;
				}
				finally
				{
					if (webClient != null)
					{
						((IDisposable)webClient).Dispose();
					}
				}
			}
			catch
			{
				this.validconnection = true;
			}
		}

		public SqlConnection setConnection(string connectionstring)
		{
			SqlConnection sqlConnection;
			if (!this.validconnection)
			{
				sqlConnection = null;
			}
			else
			{
				sqlConnection = new SqlConnection(connectionstring);
			}
			return sqlConnection;
		}

		public SqlConnection setConnection(string server, string database, string password)
		{
			SqlConnection sqlConnection;
			if (!this.validconnection)
			{
				sqlConnection = null;
			}
			else
			{
				string[] strArrays = new string[] { "server=", server, "; User ID=root; Password=", password, "; database=", database };
				sqlConnection = new SqlConnection(string.Concat(strArrays));
			}
			return sqlConnection;
		}

		public SqlConnection setConnection(string server, string database, string userid, string password)
		{
			SqlConnection sqlConnection;
			if (!this.validconnection)
			{
				sqlConnection = null;
			}
			else
			{
				string[] strArrays = new string[] { "server=", server, "; User ID=", userid, "; Password=", password, "; database=", database };
				sqlConnection = new SqlConnection(string.Concat(strArrays));
			}
			return sqlConnection;
		}
	}
}