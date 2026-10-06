using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace sql_san
{
	public class selectdata
	{
		private columns[] selectcolumn;

		private tables[] selecttable;

		private where[] selectwhere;

		private by[] @orderby;

		private by[] groupby;

		public SqlCommand cmd;

		public SqlParameterCollection sqlparams = null;

		public by[] group_by
		{
			set
			{
				this.groupby = value;
			}
		}

		public by[] order_by
		{
			set
			{
				this.@orderby = value;
			}
		}

		public columns[] select_column
		{
			get
			{
				return this.selectcolumn;
			}
			set
			{
				this.selectcolumn = value;
			}
		}

		public tables[] select_table
		{
			get
			{
				return this.selecttable;
			}
			set
			{
				this.selecttable = value;
			}
		}

		public where[] select_where
		{
			get
			{
				return this.selectwhere;
			}
			set
			{
				this.selectwhere = value;
			}
		}

		public selectdata()
		{
		}

		public string @select()
		{
			int i;
			string str = "select ";
			int num = 0;
			columns[] selectColumn = this.select_column;
			for (i = 0; i < (int)selectColumn.Length; i++)
			{
				columns column = selectColumn[i];
				if ((column.column_name == "" ? false : column.column_name != null))
				{
					if (num > 0)
					{
						str = string.Concat(str, ",");
					}
					str = ((column.alias_name == "" ? true : column.alias_name == null) ? string.Concat(str, column.column_name) : string.Concat(str, column.alias_name, ".", column.column_name));
					if ((column.alias_name != "") & column.column_as != null)
					{
						str = string.Concat(str, " as '", column.column_as, "'");
					}
				}
				num++;
			}
			str = string.Concat(str, " from ");
			int num1 = 0;
			tables[] selectTable = this.select_table;
			for (i = 0; i < (int)selectTable.Length; i++)
			{
				tables table = selectTable[i];
				if ((table.table_name == "" ? false : table.table_name != null))
				{
					if (num1 > 0)
					{
						str = string.Concat(str, " join ");
					}
					str = ((table.alias_name == "" ? true : table.alias_name == null) ? string.Concat(str, table.table_name) : string.Concat(str, table.table_name, " ", table.alias_name));
					if (num1 > 0)
					{
						string str1 = str;
						string[] onPalias = new string[] { str1, " On ", table.on_palias, ".", table.on_pcolumn, "=", table.alias_name, ".", table.on_column };
						str = string.Concat(onPalias);
					}
				}
				num1++;
			}
			if ((this.select_where == null ? false : (int)this.select_where.Length != 0))
			{
				str = string.Concat(str, " where ");
				int num2 = 0;
				where[] selectWhere = this.select_where;
				for (i = 0; i < (int)selectWhere.Length; i++)
				{
					where _where = selectWhere[i];
					if ((_where.column_name == "" ? false : _where.column_name != null))
					{
						if (num2 > 0)
						{
							object obj = str;
							object[] objArray = new object[] { obj, " ", _where.candition, " " };
							str = string.Concat(objArray);
						}
						str = ((_where.alias_name == "" ? true : _where.alias_name == null) ? string.Concat(str, _where.column_name) : string.Concat(str, _where.alias_name, ".", _where.column_name));
						str = string.Concat(str, "=");
						if (_where.data_from == where.da_from.Text)
						{
							str = string.Concat(str, _where.Text);
						}
						else if (_where.data_from == where.da_from.Control)
						{
							str = string.Concat(str, _where.control_data.Text);
						}
						else if (_where.data_from == where.da_from.Datagridview)
						{
							if (_where.wdgv[_where.dgv_column, _where.dgv_row].Value != null)
							{
								str = string.Concat(str, _where.wdgv[_where.dgv_column, _where.dgv_row].Value.ToString());
							}
						}
					}
					num2++;
				}
			}
			if (this.@orderby != null)
			{
				str = string.Concat(str, " order by ");
				str = string.Concat(str, this.@orderby[0].by_text);
			}
			if (this.groupby != null)
			{
				str = string.Concat(str, " group by ");
				str = string.Concat(str, this.groupby[0].by_text);
			}
			return str;
		}

		public string @select(bool issqlcommand)
		{
			where _where;
			string str;
			int i;
			where[] selectWhere;
			DateTime dateTime;
			string str1 = "select ";
			int num = 0;
			columns[] selectColumn = this.select_column;
			for (i = 0; i < (int)selectColumn.Length; i++)
			{
				columns column = selectColumn[i];
				if ((column.column_name == "" ? false : column.column_name != null))
				{
					if (num > 0)
					{
						str1 = string.Concat(str1, ",");
					}
					str1 = ((column.alias_name == "" ? true : column.alias_name == null) ? string.Concat(str1, column.column_name) : string.Concat(str1, column.alias_name, ".", column.column_name));
					if ((column.column_as == "" ? false : column.column_as != null))
					{
						str1 = string.Concat(str1, " as '", column.column_as, "'");
					}
				}
				num++;
			}
			str1 = string.Concat(str1, " from ");
			int num1 = 0;
			tables[] selectTable = this.select_table;
			for (i = 0; i < (int)selectTable.Length; i++)
			{
				tables table = selectTable[i];
				if ((table.table_name == "" ? false : table.table_name != null))
				{
					if (num1 > 0)
					{
						str1 = string.Concat(str1, " join ");
					}
					str1 = ((table.alias_name == "" ? true : table.alias_name == null) ? string.Concat(str1, table.table_name) : string.Concat(str1, table.table_name, " ", table.alias_name));
					if (num1 > 0)
					{
						string str2 = str1;
						string[] onPalias = new string[] { str2, " On ", table.on_palias, ".", table.on_pcolumn, "=", table.alias_name, ".", table.on_column };
						str1 = string.Concat(onPalias);
					}
				}
				num1++;
			}
			if ((this.select_where == null ? false : (int)this.select_where.Length != 0))
			{
				str1 = string.Concat(str1, " where ");
				int num2 = 0;
				selectWhere = this.select_where;
				for (i = 0; i < (int)selectWhere.Length; i++)
				{
					_where = selectWhere[i];
					if ((_where.column_name == "" ? false : _where.column_name != null))
					{
						if (num2 > 0)
						{
							object obj = str1;
							object[] objArray = new object[] { obj, " ", _where.candition, " " };
							str1 = string.Concat(objArray);
						}
						str1 = ((_where.alias_name == "" ? true : _where.alias_name == null) ? string.Concat(str1, _where.column_name) : string.Concat(str1, _where.alias_name, ".", _where.column_name));
						str1 = ((_where.col_variable == "" ? true : _where.col_variable == null) ? string.Concat(str1, "=@", _where.column_name) : string.Concat(str1, "=@", _where.col_variable));
						str1 = string.Concat(str1, " ");
					}
					num2++;
				}
			}
			if (this.@orderby != null)
			{
				str1 = string.Concat(str1, " order by ");
				str1 = string.Concat(str1, this.@orderby[0].by_text);
			}
			if (this.groupby != null)
			{
				str1 = string.Concat(str1, " group by ");
				str1 = string.Concat(str1, this.groupby[0].by_text);
			}
			this.cmd = new SqlCommand(str1, Connection.sqlcon);
			if ((this.select_where == null ? false : (int)this.select_where.Length != 0))
			{
				selectWhere = this.select_where;
				for (i = 0; i < (int)selectWhere.Length; i++)
				{
					_where = selectWhere[i];
					if ((_where.col_variable == "" ? true : _where.col_variable == null))
					{
						if (_where.data_from == where.da_from.Text)
						{
							this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), _where.Text));
						}
						else if (_where.data_from == where.da_from.Control)
						{
							if (!_where.is_date_time)
							{
								this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), _where.control_data.Text));
							}
							else
							{
								dateTime = DateTime.ParseExact(_where.control_data.Text.ToString(), "dd/MM/yyyy", null);
								str = dateTime.ToString("MM/dd/yyyy");
								this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), str));
							}
						}
						else if (_where.data_from == where.da_from.Datagridview)
						{
							if (_where.wdgv[_where.dgv_column, _where.dgv_row].Value != null)
							{
								this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), _where.wdgv[_where.dgv_column, _where.dgv_row].Value.ToString()));
							}
						}
						this.sqlparams = this.cmd.Parameters;
					}
					else if (_where.data_from == where.da_from.Text)
					{
						this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.col_variable), _where.Text));
					}
					else if (_where.data_from == where.da_from.Control)
					{
						if (!_where.is_date_time)
						{
							this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.col_variable), _where.control_data.Text));
						}
						else
						{
							dateTime = DateTime.ParseExact(_where.control_data.Text.ToString(), "dd/MM/yyyy", null);
							str = dateTime.ToString("MM/dd/yyyy");
							this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.col_variable), str));
						}
					}
					else if (_where.data_from == where.da_from.Datagridview)
					{
						if (_where.wdgv[_where.dgv_column, _where.dgv_row].Value != null)
						{
							this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.col_variable), _where.wdgv[_where.dgv_column, _where.dgv_row].Value.ToString()));
						}
					}
				}
			}
			return str1;
		}

		public string @select(bool issqlcommand, SqlConnection con)
		{
			where _where;
			int i;
			string str;
			string[] onPalias;
			where[] selectWhere;
			string str1 = "select ";
			int num = 0;
			columns[] selectColumn = this.select_column;
			for (i = 0; i < (int)selectColumn.Length; i++)
			{
				columns column = selectColumn[i];
				if ((column.column_name == "" ? false : column.column_name != null))
				{
					if (num > 0)
					{
						str1 = string.Concat(str1, ",");
					}
					str1 = ((column.alias_name == "" ? true : column.alias_name == null) ? string.Concat(str1, column.column_name) : string.Concat(str1, column.alias_name, ".", column.column_name));
					if ((column.column_as != "") & column.column_as != null)
					{
						str1 = string.Concat(str1, " as '", column.column_as, "'");
					}
				}
				num++;
			}
			str1 = string.Concat(str1, " from ");
			int num1 = 0;
			tables[] selectTable = this.select_table;
			for (i = 0; i < (int)selectTable.Length; i++)
			{
				tables table = selectTable[i];
				if ((table.table_name == "" ? false : table.table_name != null))
				{
					if (num1 > 0)
					{
						str1 = string.Concat(str1, " join ");
					}
					str1 = ((table.alias_name == "" ? true : table.alias_name == null) ? string.Concat(str1, table.table_name) : string.Concat(str1, table.table_name, " ", table.alias_name));
					if (num1 > 0)
					{
						str = str1;
						onPalias = new string[] { str, " On ", table.on_palias, ".", table.on_pcolumn, "=", table.alias_name, ".", table.on_column };
						str1 = string.Concat(onPalias);
					}
				}
				num1++;
			}
			if ((this.select_where == null ? false : (int)this.select_where.Length != 0))
			{
				str1 = string.Concat(str1, " where ");
				int num2 = 0;
				selectWhere = this.select_where;
				for (i = 0; i < (int)selectWhere.Length; i++)
				{
					_where = selectWhere[i];
					if ((_where.column_name == "" ? false : _where.column_name != null))
					{
						if (num2 > 0)
						{
							object obj = str1;
							object[] objArray = new object[] { obj, " ", _where.candition, " " };
							str1 = string.Concat(objArray);
						}
						if ((_where.alias_name == "" ? true : _where.alias_name == null))
						{
							str1 = string.Concat(str1, _where.column_name, "=@", _where.column_name);
						}
						else
						{
							str = str1;
							onPalias = new string[] { str, _where.alias_name, ".", _where.column_name, "=@", _where.column_name };
							str1 = string.Concat(onPalias);
						}
						str1 = string.Concat(str1, " ");
					}
					num2++;
				}
			}
			if ((this.@orderby == null ? false : (int)this.@orderby.Length > 0))
			{
				str1 = string.Concat(str1, " order by ");
				str1 = string.Concat(str1, this.@orderby[0].by_text);
			}
			if ((this.groupby == null ? false : (int)this.groupby.Length > 0))
			{
				str1 = string.Concat(str1, " group by ");
				str1 = string.Concat(str1, this.groupby[0].by_text);
			}
			this.cmd = new SqlCommand(str1, con);
			if ((this.select_where == null ? false : (int)this.select_where.Length != 0))
			{
				selectWhere = this.select_where;
				for (i = 0; i < (int)selectWhere.Length; i++)
				{
					_where = selectWhere[i];
					if (_where.data_from == where.da_from.Text)
					{
						this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), _where.Text));
					}
					else if (_where.data_from == where.da_from.Control)
					{
						this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), _where.control_data.Text));
					}
					else if (_where.data_from == where.da_from.Datagridview)
					{
						if (_where.wdgv[_where.dgv_column, _where.dgv_row].Value != null)
						{
							this.cmd.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), _where.wdgv[_where.dgv_column, _where.dgv_row].Value.ToString()));
						}
					}
				}
				this.sqlparams = this.cmd.Parameters;
			}
			return str1;
		}
	}
}