using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Speech.Synthesis;
using System.Windows.Forms;

namespace sql_san
{
	[ProvideProperty("helpwork", typeof(Control))]
	[ProvideProperty("requiered", typeof(Control))]
	[ProvideProperty("serial", typeof(Control))]
	public class san_form : Component, IExtenderProvider
	{
		private Control[] se_ctr;

		private Hashtable ctr_se = new Hashtable();

		private List<Control> ctr_req = new List<Control>();

		public Hashtable control_list = new Hashtable();

		private Button submitbtn = null;

		private Form form = null;

		private bool iscloseonescape = true;

		public static SpeechSynthesizer speaker;

		private string[] tables;

		private san_form.t_columns[] tcols;

		private object obj;

		private callmdichild[] _mdichildcall;

		private Form _mdiparent;

		private int gridrow = 0;

		private helpwork[] hw;

		private deletework[] dw;

		private updatework[] update;

		private form_fill[] formvalidation;

		public Dictionary<string, object> storememory = new Dictionary<string, object>();

		private Control startcontrol;

		private numberfields[] numfields;

		public Dictionary<Control, san_form.numbertype> numcontrols = new Dictionary<Control, san_form.numbertype>();

		public Dictionary<Control, san_form.stringtype> StringControls = new Dictionary<Control, san_form.stringtype>();

		private bool isdisit = false;

		private filldatagrid[] fillformgrid;

		private checkexist[] cexist;

		public DataTable gridviewdt;

		private ContextMenuStrip contextmenu = null;

		private ArrayList hl_ar_dg = new ArrayList();

		private ArrayList hl_ar_ctr = new ArrayList();

		private DataGridView dg;

		private string query = "";

		private Control next_control = null;

		private IContainer components = null;

		public checkexist[] check_exist
		{
			get
			{
				return this.cexist;
			}
			set
			{
				this.cexist = value;
			}
		}

		public Form current_form
		{
			get
			{
				return this.form;
			}
			set
			{
				this.form = value;
			}
		}

		public deletework[] delete_work
		{
			get
			{
				return this.dw;
			}
			set
			{
				this.dw = value;
			}
		}

		[Category("Form Fill")]
		public form_fill[] DirectFormFill
		{
			get;
			set;
		}

		public filldatagrid[] fill_formgrid
		{
			get
			{
				return this.fillformgrid;
			}
			set
			{
				this.fillformgrid = value;
			}
		}

		public form_fill[] form_validation
		{
			get
			{
				return this.formvalidation;
			}
			set
			{
				this.formvalidation = value;
			}
		}

		public helpwork[] helplist
		{
			get
			{
				return this.hw;
			}
			set
			{
				this.hw = value;
			}
		}

		public bool is_closeonescape
		{
			get
			{
				return this.iscloseonescape;
			}
			set
			{
				this.iscloseonescape = value;
			}
		}

		public callmdichild[] mdichildcalls
		{
			get
			{
				return this._mdichildcall;
			}
			set
			{
				this._mdichildcall = value;
			}
		}

		[Category("Form Object")]
		public Form mdiparent
		{
			get
			{
				return this._mdiparent;
			}
			set
			{
				this._mdiparent = value;
			}
		}

		public numberfields[] num_fields
		{
			get
			{
				return this.numfields;
			}
			set
			{
				this.numfields = value;
			}
		}

		public Control[] Required_control
		{
			get
			{
				return this.ctr_req.ToArray();
			}
		}

		public Control start_control
		{
			get
			{
				return this.startcontrol;
			}
			set
			{
				this.startcontrol = value;
			}
		}

		public StringField[] StringFields
		{
			get;
			set;
		}

		public Button submit_button
		{
			get
			{
				return this.submitbtn;
			}
			set
			{
				this.submitbtn = value;
			}
		}

		public System.Windows.Forms.TabControl TabControl
		{
			get;
			set;
		}

		public san_form.t_columns[] table_list
		{
			get
			{
				return this.tcols;
			}
			set
			{
				this.tcols = value;
			}
		}

		public updatework[] update_work
		{
			get
			{
				return this.update;
			}
			set
			{
				this.update = value;
			}
		}

		static san_form()
		{
			san_form.speaker = new SpeechSynthesizer();
		}

		public san_form()
		{
			this.InitializeComponent();
		}

		public san_form(IContainer container)
		{
			container.Add(this);
			this.InitializeComponent();
		}

		private void arrayentry(san_form.t_columns tc)
		{
			for (int i = 0; i < tc.set_grid.Rows.Count - 1; i++)
			{
				this.gridrow = i;
				this.entry(tc);
			}
		}

		public void callform(Form frm)
		{
			san_TabPage tag;
			bool flag = false;
			Form[] mdiChildren = this.mdiparent.MdiChildren;
			for (int i = 0; i < (int)mdiChildren.Length; i++)
			{
				Form wheat = mdiChildren[i];
				if (frm.Text == wheat.Text)
				{
					wheat.Activate();
					if (this.TabControl != null)
					{
						tag = (san_TabPage)wheat.Tag;
						tag.Select();
					}
					wheat.BackColor = Color.Wheat;
					flag = true;
				}
			}
			if (!flag)
			{
				if (this.TabControl != null)
				{
					this.TabControl.Visible = true;
					tag = new san_TabPage(frm.Text);
					tag.Enter += new EventHandler(this.tp_Enter);
					tag.Tag = frm;
					frm.Tag = tag;
					this.TabControl.TabPages.Add(tag);
					frm.FormClosed += new FormClosedEventHandler(this.frm_FormClosed);
				}
				frm.MdiParent = this.mdiparent;
				frm.BackColor = Color.Wheat;
				frm.Dock = DockStyle.Fill;
				frm.FormBorderStyle = FormBorderStyle.None;
				frm.Show();
				if (frm.Controls.ContainsKey("p_main"))
				{
					(new works()).SetInCenter(frm, frm.Controls["p_main"]);
				}
			}
		}

		private void callmdichild_event(object sender, KeyEventArgs e)
		{
			Control control = (Control)sender;
			callmdichild[] callmdichildArray = this.mdichildcalls;
			for (int i = 0; i < (int)callmdichildArray.Length; i++)
			{
				callmdichild _callmdichild = callmdichildArray[i];
				if (_callmdichild.oncontrol == control)
				{
					if ((e.Modifiers | e.KeyCode) == _callmdichild.onkey)
					{
						this.callform(_callmdichild.showform);
					}
				}
			}
		}

		private void ctr_Enter(object sender, EventArgs e)
		{
		}

		private void ctr_Enter1(object sender, EventArgs e)
		{
			helpdialog _helpdialog;
			Control control = (Control)sender;
			helpwork[] helpworkArray = this.helplist;
			int num = 0;
			while (num < (int)helpworkArray.Length)
			{
				helpwork _helpwork = helpworkArray[num];
				if (_helpwork.current_control != control)
				{
					num++;
				}
				else
				{
					if ((_helpwork.custom_list == null ? true : (int)_helpwork.custom_list.Length <= 0))
					{
						selectdata selectdatum = new selectdata()
						{
							select_column = _helpwork.columns,
							select_table = _helpwork.table_name,
							select_where = _helpwork.whercandi,
							order_by = _helpwork.order_by,
							group_by = _helpwork.group_by
						};
						if (connectionpool.sqlpool.Count <= 0)
						{
							this.query = selectdatum.@select(true);
						}
						else
						{
							this.query = selectdatum.@select(true, connectionpool.sqlpool[_helpwork.sql_con]);
						}
						if (connectionpool.sqlpool.Count <= 0)
						{
							_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, control, Connection.sqlcon, _helpwork.search_on_index) : new helpdialog(this.query, control, Connection.sqlcon, _helpwork.search_on_index, selectdatum.sqlparams));
						}
						else
						{
							_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, control, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index) : new helpdialog(this.query, control, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index, selectdatum.sqlparams));
						}
						_helpdialog.ShowDialog();
						if (_helpdialog.list != null)
						{
							if (_helpwork.fill_control != null)
							{
								this.fillcontrols(_helpwork.fill_control, _helpdialog.list);
							}
						}
					}
					else
					{
						DataTable dataTable = new DataTable();
						dataTable.Columns.Add(_helpwork.col_text);
						string[] customList = _helpwork.custom_list;
						for (int i = 0; i < (int)customList.Length; i++)
						{
							string str = customList[i];
							dataTable.Rows.Add(new object[] { str });
						}
						_helpdialog = new helpdialog(dataTable, control, _helpwork.search_on_index);
						if (_helpdialog.ShowDialog() == DialogResult.OK)
						{
							if (_helpwork.fill_control != null)
							{
							}
						}
					}
					break;
				}
			}
		}

		private void ctr_gethelpKeyDown(object sender, KeyEventArgs e)
		{
            //06/08/2020
			//helpdialog _helpdialog;
			//try
			//{
			//	Control control = (Control)sender;
			//	helpwork[] helpworkArray = this.helplist;
			//	for (int i = 0; i < (int)helpworkArray.Length; i++)
			//	{
			//		helpwork _helpwork = helpworkArray[i];
			//		if (control == _helpwork.current_control)
			//		{
			//			if (e.KeyCode == _helpwork.On_key)
			//			{
			//				control.Text = "";
			//				if ((_helpwork.custom_list == null ? true : (int)_helpwork.custom_list.Length <= 0))
			//				{
			//					this.next_control = _helpwork.Next_control;
			//					selectdata selectdatum = new selectdata()
			//					{
			//						select_column = _helpwork.columns,
			//						select_table = _helpwork.table_name,
			//						select_where = _helpwork.whercandi,
			//						order_by = _helpwork.order_by,
			//						group_by = _helpwork.group_by
			//					};
			//					this.query = selectdatum.@select(true, connectionpool.sqlpool[_helpwork.sql_con]);
			//					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectdatum.cmd);
			//					DataSet dataSet = new DataSet();
			//					sqlDataAdapter.Fill(dataSet);
			//					_helpdialog = new helpdialog(dataSet.Tables[0], control, _helpwork.search_on_index);
			//					_helpdialog.ShowDialog();
			//				}
			//				else
			//				{
			//					DataTable dataTable = new DataTable();
			//					dataTable.Columns.Add(_helpwork.col_text);
			//					string[] customList = _helpwork.custom_list;
			//					for (int j = 0; j < (int)customList.Length; j++)
			//					{
			//						string str = customList[j];
			//						dataTable.Rows.Add(new object[] { str });
			//					}
			//					_helpdialog = new helpdialog(dataTable, control, _helpwork.search_on_index);
			//					_helpdialog.ShowDialog();
			//				}
			//				break;
			//			}
			//		}
			//	}
			//}
			//catch
			//{
			//}
		}

		private void current_control_KeyDown(object sender, KeyEventArgs e)
		{
			DataTable dataTable;
			string str;
			helpdialog _helpdialog;
			selectdata selectdatum;
			string[] customList;
			int j;
			object[] objArray;
			try
			{
				Control control = (Control)sender;
				helpwork[] helpworkArray = this.helplist;
				for (int i = 0; i < (int)helpworkArray.Length; i++)
				{
					helpwork _helpwork = helpworkArray[i];
					if (control == _helpwork.current_control)
					{
						if (((DataGridView)control).CurrentCell.ColumnIndex == _helpwork.column_index)
						{
							if (_helpwork.Default_key)
							{
								if (e.KeyCode == Keys.Return)
								{
									if (_helpwork.custom_list == null)
									{
										selectdatum = new selectdata()
										{
											select_column = _helpwork.columns,
											select_table = _helpwork.table_name,
											select_where = _helpwork.whercandi,
											order_by = _helpwork.order_by,
											group_by = _helpwork.group_by
										};
										if (connectionpool.sqlpool.Count <= 0)
										{
											this.query = selectdatum.@select(true);
										}
										else
										{
											this.query = selectdatum.@select(true, connectionpool.sqlpool[_helpwork.sql_con]);
										}
										if (connectionpool.sqlpool.Count <= 0)
										{
											_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, control, Connection.sqlcon, _helpwork.search_on_index) : new helpdialog(this.query, control, Connection.sqlcon, _helpwork.search_on_index, selectdatum.sqlparams));
										}
										else
										{
											_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, control, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index) : new helpdialog(this.query, control, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index, selectdatum.sqlparams));
										}
										_helpdialog.ShowDialog();
									}
									else
									{
										dataTable = new DataTable();
										dataTable.Columns.Add(_helpwork.col_text);
										customList = _helpwork.custom_list;
										for (j = 0; j < (int)customList.Length; j++)
										{
											str = customList[j];
											DataRowCollection rows = dataTable.Rows;
											objArray = new object[] { str };
											rows.Add(objArray);
										}
										_helpdialog = new helpdialog(dataTable, control, _helpwork.search_on_index);
										_helpdialog.ShowDialog();
									}
									break;
								}
							}
							else if (e.KeyCode == _helpwork.On_key)
							{
								if (_helpwork.custom_list == null)
								{
									selectdatum = new selectdata()
									{
										select_column = _helpwork.columns,
										select_table = _helpwork.table_name,
										select_where = _helpwork.whercandi,
										order_by = _helpwork.order_by,
										group_by = _helpwork.group_by
									};
									if (connectionpool.sqlpool.Count <= 0)
									{
										this.query = selectdatum.@select(true);
									}
									else
									{
										this.query = selectdatum.@select(true, connectionpool.sqlpool[_helpwork.sql_con]);
									}
									if (connectionpool.sqlpool.Count <= 0)
									{
										_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, control, Connection.sqlcon, _helpwork.search_on_index) : new helpdialog(this.query, control, Connection.sqlcon, _helpwork.search_on_index, selectdatum.sqlparams));
									}
									else
									{
										_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, control, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index) : new helpdialog(this.query, control, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index, selectdatum.sqlparams));
									}
									_helpdialog.ShowDialog();
								}
								else
								{
									dataTable = new DataTable();
									dataTable.Columns.Add(_helpwork.col_text);
									customList = _helpwork.custom_list;
									for (j = 0; j < (int)customList.Length; j++)
									{
										str = customList[j];
										DataRowCollection dataRowCollection = dataTable.Rows;
										objArray = new object[] { str };
										dataRowCollection.Add(objArray);
									}
									_helpdialog = new helpdialog(dataTable, control, _helpwork.search_on_index);
									_helpdialog.ShowDialog();
								}
								break;
							}
						}
					}
				}
			}
			catch (Exception exception)
			{
			}
		}

		private void delete_button_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			deletework[] deleteWork = this.delete_work;
			for (int i = 0; i < (int)deleteWork.Length; i++)
			{
				deletework _deletework = deleteWork[i];
				if (button == _deletework.delete_button)
				{
					if (DialogResult.Yes == MessageBox.Show("Do you want to delete this data ?", "Delete conformation", MessageBoxButtons.YesNo, MessageBoxIcon.Question))
					{
						this.deletebe(_deletework.candition, _deletework.tablename);
						if ((this.fill_formgrid == null ? false : (int)this.fill_formgrid.Length > 0))
						{
							this.fillgrid();
						}
						DoBlank doBlank = new DoBlank(this.current_form);
						if (this.start_control != null)
						{
							this.start_control.Focus();
						}
						MessageBox.Show("Data Deleted successfuly");
					}
				}
			}
		}

		private void deletebe(where[] wheredata, string tablename)
		{
			where _where;
			where[] whereArray;
			int i;
			DateTime value;
			string str = string.Concat("delete from ", tablename, " ");
			if (wheredata != null)
			{
				str = string.Concat(str, " where ");
				string str1 = " ";
				int num = 0;
				whereArray = wheredata;
				for (i = 0; i < (int)whereArray.Length; i++)
				{
					_where = whereArray[i];
					if (num != 0)
					{
						object obj = str1;
						object[] objArray = new object[] { obj, " ", _where.candition, " " };
						str1 = string.Concat(objArray);
					}
					str1 = string.Concat(str1, _where.column_name, " =@", _where.column_name);
					num++;
				}
				str = string.Concat(str, str1);
			}
			SqlCommand sqlCommand = new SqlCommand(str, Connection.sqlcon);
			int num1 = 0;
			if (wheredata != null)
			{
				whereArray = wheredata;
				for (i = 0; i < (int)whereArray.Length; i++)
				{
					_where = whereArray[i];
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
						if (_where.wdgv[_where.dgv_column, num1].Value != null)
						{
							if (!_where.is_date_time)
							{
								text = _where.wdgv[_where.dgv_column, num1].Value.ToString();
							}
							else
							{
								value = DateTime.Parse(_where.wdgv[_where.dgv_column, num1].Value.ToString());
								text = value.ToString("MM/dd/yyyy");
							}
						}
					}
					else if (_where.data_from == where.da_from.Text)
					{
						text = _where.Text;
					}
					sqlCommand.Parameters.Add(new SqlParameter(string.Concat("@", _where.column_name), text));
				}
			}
			sqlCommand.ExecuteNonQuery();
		}

		private void dg_CellEnter(object sender, DataGridViewCellEventArgs e)
		{
			helpdialog _helpdialog;
			try
			{
				Control control = (Control)sender;
				helpwork[] helpworkArray = this.helplist;
				for (int i = 0; i < (int)helpworkArray.Length; i++)
				{
					helpwork _helpwork = helpworkArray[i];
					if (control == _helpwork.current_control)
					{
						DataGridView dataGridView = (DataGridView)control;
						if (dataGridView.CurrentCell.ColumnIndex == _helpwork.column_index)
						{
							if ((_helpwork.custom_list == null ? true : (int)_helpwork.custom_list.Length <= 0))
							{
								selectdata selectdatum = new selectdata()
								{
									select_column = _helpwork.columns,
									select_table = _helpwork.table_name,
									select_where = _helpwork.whercandi,
									order_by = _helpwork.order_by,
									group_by = _helpwork.group_by
								};
								this.query = selectdatum.@select(true, connectionpool.sqlpool[_helpwork.sql_con]);
								SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectdatum.cmd);
								DataSet dataSet = new DataSet();
								sqlDataAdapter.Fill(dataSet);
								_helpdialog = new helpdialog(dataSet.Tables[0], control, _helpwork.search_on_index);
								_helpdialog.ShowDialog();
							}
							else
							{
								DataTable dataTable = new DataTable();
								dataTable.Columns.Add(_helpwork.col_text);
								string[] customList = _helpwork.custom_list;
								for (int j = 0; j < (int)customList.Length; j++)
								{
									string str = customList[j];
									dataTable.Rows.Add(new object[] { str });
								}
								_helpdialog = new helpdialog(dataTable, control, _helpwork.search_on_index);
								_helpdialog.ShowDialog();
							}
							if (dataGridView.CurrentCell.ColumnIndex == dataGridView.Columns.Count)
							{
								SendKeys.Send("{DOWN}");
								SendKeys.Send("{HOME}");
							}
							else
							{
								SendKeys.Send("{RIGHT}");
							}
							break;
						}
					}
				}
			}
			catch (Exception exception)
			{
			}
		}

		protected override void Dispose(bool disposing)
		{
			if ((!disposing ? false : this.components != null))
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void entry(san_form.t_columns tc)
		{
			string str;
			DateTime value;
			insertdata insertdatum = new insertdata();
			san_form.column_data[] columnslist = tc.Columnslist;
			for (int i = 0; i < (int)columnslist.Length; i++)
			{
				san_form.column_data columnDatum = columnslist[i];
				if (columnDatum.select_data == san_form.datatype.String_type)
				{
					insertdatum.data.Add(columnDatum.column_name, columnDatum.string_data);
				}
				else if (columnDatum.select_data == san_form.datatype.Data_control)
				{
					string text = columnDatum.data.Text;
					if (columnDatum.data.GetType() == typeof(DateTimePicker))
					{
						value = ((DateTimePicker)columnDatum.data).Value;
						text = value.ToString("MM/dd/yyyy");
					}
					insertdatum.data.Add(columnDatum.column_name, text);
				}
				else if (columnDatum.select_data == san_form.datatype.datagridview_column)
				{
					if (columnDatum.g_colltype == san_form.griddata.Column_id)
					{
						str = "";
						int num = Convert.ToInt16(columnDatum.string_data);
						if (tc.set_grid[num, this.gridrow].Value != null)
						{
							str = tc.set_grid[num, this.gridrow].Value.ToString();
						}
						if (columnDatum.is_datetime)
						{
							value = DateTime.Parse(str);
							str = value.ToString("MM/dd/yyyy");
						}
						insertdatum.data.Add(columnDatum.column_name, str);
					}
					else if (columnDatum.g_colltype == san_form.griddata.Column_name)
					{
						str = "";
						if (tc.set_grid[columnDatum.string_data, this.gridrow].Value != null)
						{
							str = tc.set_grid[columnDatum.string_data, this.gridrow].Value.ToString();
						}
						if (columnDatum.is_datetime)
						{
							value = DateTime.Parse(str);
							str = value.ToString("MM/dd/yyyy");
						}
						insertdatum.data.Add(columnDatum.column_name, str);
					}
				}
				else if (columnDatum.select_data == san_form.datatype.frommemory)
				{
					foreach (KeyValuePair<string, object> keyValuePair in this.storememory)
					{
						if (keyValuePair.Key == columnDatum.from_memory)
						{
							insertdatum.data.Add(columnDatum.column_name, keyValuePair.Value.ToString());
						}
					}
				}
				else if (columnDatum.select_data == san_form.datatype.Id_type)
				{
					Ids id = new Ids();
					string tableName = "";
					bool flag = true;
					string columnName = "";
					if (!columnDatum.is_other_table)
					{
						tableName = tc.table_name;
						columnName = columnDatum.column_name;
					}
					else if (!(columnDatum.other_table.Trim() != ""))
					{
						MessageBox.Show("hello sir ! You have not entered any Table name . sorry it can not insert value");
						san_form.speaker.SpeakAsync("hello sir ! You have not entered any Table name . sorry it can not insert value");
						flag = false;
					}
					else
					{
						tableName = columnDatum.other_table;
						if (!(columnDatum.other_table_column_Name != ""))
						{
							MessageBox.Show("hello sir ! You have not entered any Column name . sorry it can not insert value");
							san_form.speaker.SpeakAsync("hello sir ! You have not entered any Column name . sorry it can not insert value");
							flag = false;
						}
						else
						{
							columnName = columnDatum.other_table_column_Name;
						}
					}
					string str1 = "";
					if (columnDatum.is_id == san_form.idtype.Long_ID)
					{
						str1 = id.setId(columnDatum.id_string, tableName, Connection.sqlcon);
					}
					if (columnDatum.is_id == san_form.idtype.Name_ID)
					{
						str1 = id.getsqlnextid(Connection.sqlcon, tableName, columnName, columnDatum.id_string);
					}
					if (columnDatum.is_id == san_form.idtype.Serial_ID)
					{
						str1 = id.setId(tableName, Connection.sqlcon);
					}
					if (columnDatum.is_id == san_form.idtype.Serial_ID_by_column)
					{
						MessageBox.Show("this is not set yet");
						flag = false;
					}
					if (flag)
					{
						insertdatum.data.Add(columnDatum.column_name, str1.ToString());
						if (columnDatum.sendto_memory != null)
						{
							this.storememory.Add(columnDatum.sendto_memory, str1.ToString());
						}
					}
				}
			}
			insertdatum.insert(tc.table_name);
		}

		private void fillcontrols(filldata[] fd, ArrayList list)
		{
			if (fd != null)
			{
				try
				{
					filldata[] filldataArray = fd;
					for (int i = 0; i < (int)filldataArray.Length; i++)
					{
						filldata str = filldataArray[i];
						str.Fill_control.Text = list[str.index].ToString();
					}
				}
				catch
				{
				}
			}
		}

		public void fillgrid()
		{
			string str = "";
			filldatagrid[] fillFormgrid = this.fill_formgrid;
			for (int i = 0; i < (int)fillFormgrid.Length; i++)
			{
				filldatagrid wheat = fillFormgrid[i];
				try
				{
					selectdata selectdatum = new selectdata()
					{
						select_column = wheat.set_query[0].fq_column,
						select_table = wheat.set_query[0].fq_table,
						select_where = wheat.set_query[0].fq_where,
						order_by = wheat.set_query[0].order_by,
						group_by = wheat.set_query[0].group_by
					};
					str = selectdatum.@select(true);
					SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectdatum.cmd);
					DataSet dataSet = new DataSet();
					sqlDataAdapter.Fill(dataSet);
					this.gridviewdt = dataSet.Tables[0];
					try
					{
						wheat.gridview.DataSource = this.gridviewdt;
					}
					catch
					{
					}
					foreach (DataGridViewColumn column in wheat.gridview.Columns)
					{
						column.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
					}
					wheat.gridview.BackgroundColor = Color.Wheat;
				}
				catch (Exception exception1)
				{
					Exception exception = exception1;
					MessageBox.Show(string.Concat("There is Some data error , Please Contact to your vendor.\n\n", exception.Message, "\n\n", str));
				}
			}
		}
		private void form_KeyDown(object sender, KeyEventArgs e)
		{
			if (e.Handled)
			{
				e.Handled = false;
			}
			else if (e.KeyCode == Keys.Return)
			{
				SendKeys.Send("{TAB}");
			}
			else if (e.KeyData == (Keys.Back | Keys.Control))
			{
				SendKeys.Send("+{TAB}");
			}
			else if (e.KeyData == (Keys.Back | Keys.Control))
			{
				try
				{
					if (this.form.ActiveControl.Text == "")
					{
						SendKeys.Send("+{TAB}");
					}
				}
				catch
				{
				}
			}
			else if (e.KeyCode == Keys.Escape)
			{
				if (this.iscloseonescape)
				{
					if (MessageBox.Show("Do you want to close this form ?", "Conformation Question", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
					{
						this.form.Close();
					}
				}
			}
		}

		private void frm_FormClosed(object sender, FormClosedEventArgs e)
		{
			try
			{
				san_TabPage tag = (san_TabPage)((Form)sender).Tag;
				this.TabControl.TabPages.Remove(tag);
				((san_TabPage)this.mdiparent.ActiveMdiChild.Tag).Select();
			}
			catch
			{
			}
		}

		public bool Getrequiered(Control ctr)
		{
			bool flag;
			if (!this.control_list.Contains(ctr))
			{
				flag = false;
			}
			else
			{
				flag = (((san_form.parom)this.control_list[ctr]).requiered ? true : false);
			}
			return flag;
		}

		public int Getserial(Control ctr)
		{
			int num;
			if (!this.control_list.Contains(ctr))
			{
				num = 0;
			}
			else
			{
				san_form.parom item = (san_form.parom)this.control_list[ctr];
				num = (item.serial != 0 ? item.serial : 0);
			}
			return num;
		}

		private void help_on_click(object sender, EventArgs e)
		{
			helpdialog _helpdialog;
			Control control = (Control)sender;
			helpwork[] helpworkArray = this.helplist;
			int num = 0;
			while (num < (int)helpworkArray.Length)
			{
				helpwork _helpwork = helpworkArray[num];
				if (_helpwork.Click_On_Control != control)
				{
					num++;
				}
				else
				{
					Control currentControl = _helpwork.current_control;
					if ((_helpwork.custom_list == null ? true : (int)_helpwork.custom_list.Length <= 0))
					{
						selectdata selectdatum = new selectdata()
						{
							select_column = _helpwork.columns,
							select_table = _helpwork.table_name,
							select_where = _helpwork.whercandi,
							order_by = _helpwork.order_by,
							group_by = _helpwork.group_by
						};
						if (connectionpool.sqlpool.Count <= 0)
						{
							this.query = selectdatum.@select(true);
						}
						else
						{
							this.query = selectdatum.@select(true, connectionpool.sqlpool[_helpwork.sql_con]);
						}
						if (connectionpool.sqlpool.Count <= 0)
						{
							_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, currentControl, Connection.sqlcon, _helpwork.search_on_index) : new helpdialog(this.query, currentControl, Connection.sqlcon, _helpwork.search_on_index, selectdatum.sqlparams));
						}
						else
						{
							_helpdialog = (selectdatum.sqlparams == null ? new helpdialog(this.query, currentControl, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index) : new helpdialog(this.query, currentControl, connectionpool.sqlpool[_helpwork.sql_con], _helpwork.search_on_index, selectdatum.sqlparams));
						}
						_helpdialog.ShowDialog();
						if (_helpdialog.list != null)
						{
							if (_helpwork.fill_control != null)
							{
								this.fillcontrols(_helpwork.fill_control, _helpdialog.list);
							}
						}
					}
					else
					{
						DataTable dataTable = new DataTable();
						dataTable.Columns.Add(_helpwork.col_text);
						string[] customList = _helpwork.custom_list;
						for (int i = 0; i < (int)customList.Length; i++)
						{
							string str = customList[i];
							dataTable.Rows.Add(new object[] { str });
						}
						_helpdialog = new helpdialog(dataTable, currentControl, _helpwork.search_on_index);
						if (_helpdialog.ShowDialog() == DialogResult.OK)
						{
							if (_helpwork.fill_control != null)
							{
							}
						}
					}
					break;
				}
			}
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
		}

		private void num_control_Enter(object sender, EventArgs e)
		{
			if (sender.GetType() == typeof(TextBox))
			{
				((TextBox)sender).SelectAll();
			}
		}

		private void num_control_KeyDown(object sender, KeyEventArgs e)
		{
			bool flag;
			this.isdisit = true;
			if ((e.KeyCode < Keys.D0 || e.KeyCode > Keys.D9) && e.KeyCode != Keys.Back && e.KeyCode != Keys.Delete && e.KeyCode != Keys.Up && e.KeyCode != Keys.Down && e.KeyCode != Keys.Return && e.KeyCode != Keys.Escape && e.KeyCode != Keys.Control && e.KeyCode != Keys.Alt && e.KeyCode != Keys.Shift && e.KeyCode != Keys.Decimal)
			{
				flag = (e.KeyCode < Keys.NumPad0 ? true : e.KeyCode > Keys.NumPad9);
			}
			else
			{
				flag = false;
			}
			if (flag)
			{
				this.isdisit = false;
			}
			else
			{
				Control control = (Control)sender;
				if (this.numcontrols[control] == san_form.numbertype.mobile)
				{
					if (control.Text.Length == 10)
					{
						if ((e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete || e.KeyCode == Keys.Up || e.KeyCode == Keys.Down || e.KeyCode == Keys.Return || e.KeyCode == Keys.Escape || e.KeyCode == Keys.Control || e.KeyCode == Keys.Alt ? false : e.KeyCode != Keys.Shift))
						{
							this.isdisit = false;
						}
					}
				}
				if (this.numcontrols[control] == san_form.numbertype.number)
				{
					if (e.KeyCode == Keys.Decimal)
					{
						this.isdisit = false;
					}
				}
				if (this.numcontrols[control] == san_form.numbertype.money)
				{
					if (e.KeyCode == Keys.Decimal)
					{
						if (control.Text.Contains("."))
						{
							this.isdisit = false;
						}
					}
				}
				if (this.numcontrols[control] == san_form.numbertype.weight)
				{
					if (e.KeyCode == Keys.Decimal)
					{
						if (control.Text.Contains("."))
						{
							this.isdisit = false;
						}
					}
				}              
            }
		}

		private void num_control_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (!this.isdisit)
			{
				e.Handled = true;
			}
		}

		private void num_control_Leave(object sender, EventArgs e)
		{
			if (!(((Control)sender).Text != ""))
			{
				((Control)sender).Text = "0.00";
			}
			else if (!((Control)sender).Text.Contains("."))
			{
				Control control = (Control)sender;
				control.Text = string.Concat(control.Text, ".00");
			}
		}

		private void on_check_Enter(object sender, EventArgs e)
		{
			TextBox textBox = sender as TextBox;
			checkexist[] checkExist = this.check_exist;
			for (int i = 0; i < (int)checkExist.Length; i++)
			{
				checkexist _checkexist = checkExist[i];
				if (textBox == _checkexist.on_check)
				{
					AutoCompleteStringCollection autoCompleteStringCollections = new AutoCompleteStringCollection();
					selectdata selectdatum = new selectdata()
					{
						select_column = _checkexist.columns,
						select_table = _checkexist.tables,
						select_where = _checkexist.candition,
						order_by = _checkexist.order_by,
						group_by = _checkexist.group_by
					};
					string str = selectdatum.@select();
					DataTable item = (new DataWork()).getdataset(str).Tables[0];
					for (int j = 0; j < item.Rows.Count; j++)
					{
						autoCompleteStringCollections.Add(item.Rows[j][0].ToString());
					}
					_checkexist.on_check.AutoCompleteCustomSource = autoCompleteStringCollections;
				}
			}
		}

		private void req_ctr_Leave(object sender, EventArgs e)
		{
			Control control = (Control)sender;
			if ((control.Text.Trim() == "" ? true : control.Text == null))
			{
				san_form.speaker.Volume = 100;
				san_form.speaker.SpeakAsync("Hello sir ! You are leaving required field to blank Please fill it. Thank you");
			}
		}

		private void set_requiredicon()
		{
			foreach (Control ctrReq in this.ctr_req)
			{
				//san_required sanRequired = new san_required()
				//{
				//	Name = string.Concat("req_", ctrReq.Name)
				//};
				//Point location = ctrReq.Location;
				//int x = location.X + ctrReq.Width;
				//location = ctrReq.Location;
				//sanRequired.Location = new Point(x, location.Y - 5);
				//sanRequired.BringToFront();
				//ctrReq.Parent.Controls.Add(sanRequired);
				//ctrReq.Leave += new EventHandler(this.req_ctr_Leave);
			}
		}

		private void setarraydata(updatework uw)
		{
			for (int i = 0; i < uw.gridview.Rows.Count - 1; i++)
			{
				columns column = new columns()
				{
					column_name = "*"
				};
				columns[] columnsArray = new columns[] { column };
				selectdata selectdatum = new selectdata()
				{
					select_column = columnsArray,
					select_table = uw.update_table,
					select_where = uw.update_where,
					order_by = uw.order_by,
					group_by = uw.group_by
				};
				selectdatum.@select(true);
				SqlDataReader sqlDataReader = selectdatum.cmd.ExecuteReader();
				bool flag = false;
				if (sqlDataReader.Read())
				{
					flag = true;
				}
				if (!sqlDataReader.IsClosed)
				{
					sqlDataReader.Close();
				}
				Dictionary<string, string> strs = this.setdata(uw.updatecolumn, i, uw.update_table[0].table_name);
				if (!flag)
				{
					insertdata insertdatum = new insertdata()
					{
						data = strs
					};
					insertdatum.insert(uw.update_table[0].table_name);
				}
				else
				{
					updatedata updatedatum = new updatedata()
					{
						data = strs
					};
					where[] updateWhere = uw.update_where;
					for (int j = 0; j < (int)updateWhere.Length; j++)
					{
						where _where = updateWhere[j];
						updatedatum.wheredata.Add(_where);
					}
					updatedatum.update(uw.update_table[0].table_name, i);
				}
			}
		}

		private Dictionary<string, string> setdata(update_column[] ucolumns, int gridrow, string table_name)
		{
			DateTime value;
			Dictionary<string, string> strs = new Dictionary<string, string>();
			update_column[] updateColumnArray = ucolumns;
			for (int i = 0; i < (int)updateColumnArray.Length; i++)
			{
				update_column updateColumn = updateColumnArray[i];
				if (updateColumn.from_data == san_form.datatype.String_type)
				{
					strs.Add(updateColumn.column_name, updateColumn.string_data);
				}
				else if (updateColumn.from_data == san_form.datatype.Data_control)
				{
					string text = updateColumn.data_control.Text;
					if (updateColumn.data_control.GetType() == typeof(DateTimePicker))
					{
						value = ((DateTimePicker)updateColumn.data_control).Value;
						text = value.ToString("MM/dd/yyyy");
					}
					strs.Add(updateColumn.column_name, text);
				}
				else if (updateColumn.from_data == san_form.datatype.datagridview_column)
				{
					string str = "";
					int num = Convert.ToInt16(updateColumn.colum_index);
					if (((DataGridView)updateColumn.data_control)[num, gridrow].Value != null)
					{
						str = ((DataGridView)updateColumn.data_control)[num, gridrow].Value.ToString();
					}
					if (updateColumn.is_date_time)
					{
						value = DateTime.Parse(str);
						str = value.ToString("MM/dd/yyyy");
					}
					strs.Add(updateColumn.column_name, str);
				}
				else if (updateColumn.from_data == san_form.datatype.Id_type)
				{
					Ids id = new Ids();
					string tableName = "";
					bool flag = true;
					string columnName = "";
					tableName = table_name;
					columnName = updateColumn.column_name;
					string str1 = "";
					if (updateColumn.is_id == san_form.idtype.Long_ID)
					{
						str1 = id.setId(updateColumn.id_string, tableName, Connection.sqlcon);
					}
					if (updateColumn.is_id == san_form.idtype.Name_ID)
					{
						str1 = id.getsqlnextid(Connection.sqlcon, tableName, columnName, updateColumn.id_string);
					}
					if (updateColumn.is_id == san_form.idtype.Serial_ID)
					{
						str1 = id.setId(tableName, Connection.sqlcon);
					}
					if (updateColumn.is_id == san_form.idtype.Serial_ID_by_column)
					{
						MessageBox.Show("this is not set yet");
						flag = false;
					}
					if (flag)
					{
						strs.Add(updateColumn.column_name, str1.ToString());
					}
				}
			}
			return strs;
		}

		public void Setrequiered(Control ctr, bool val)
		{
			san_form.parom _parom;
			if (!this.control_list.Contains(ctr))
			{
				_parom = new san_form.parom()
				{
					requiered = val
				};
				this.control_list.Add(ctr, _parom);
			}
			else
			{
				_parom = (san_form.parom)this.control_list[ctr];
				_parom.requiered = val;
				this.control_list[ctr] = _parom;
			}
		}

		public void Setserial(Control ctr, int val)
		{
			san_form.parom _parom;
			if (!this.control_list.Contains(ctr))
			{
				_parom = new san_form.parom()
				{
					serial = val
				};
				this.control_list.Add(ctr, _parom);
			}
			else
			{
				_parom = (san_form.parom)this.control_list[ctr];
				_parom.serial = val;
				this.control_list[ctr] = _parom;
			}
		}

		public void start()
		{
			Control key = null;
			int i;
			if (this.form == null)
			{
				MessageBox.Show("Form instence Not set ", "form not found");
			}
			else
			{
				this.form.KeyDown += new KeyEventHandler(this.form_KeyDown);
				this.form.KeyPreview = true;
			}
			if ((this.fillformgrid == null ? false : (int)this.fillformgrid.Length > 0))
			{
				this.fillgrid();
			}
			if (this.submitbtn != null)
			{
				this.submitbtn.Click += new EventHandler(this.submitbtn_Click);
			}
			if (this.control_list.Count > 0)
			{
				this.se_ctr = new Control[this.control_list.Count];
				foreach (Control key1 in this.control_list.Keys)
				{
					if (((san_form.parom)this.control_list[key1]).requiered)
					{
						this.ctr_req.Add(key1);
					}
				}
			}
			if (this.ctr_req.Count > 0)
			{
				this.set_requiredicon();
			}
			if (this.helplist != null)
			{
				this.start_helpwork();
			}
			if ((this.DirectFormFill == null ? false : (int)this.DirectFormFill.Length > 0))
			{
				this.start_DirectFormFill();
			}
			if (this.formvalidation != null)
			{
				this.start_formvalidate();
			}
			if ((this.update_work == null ? false : (int)this.update_work.Length > 0))
			{
				this.start_updatework();
			}
			if (this.start_control != null)
			{
				this.start_control.Focus();
			}
			if ((this.delete_work == null ? false : (int)this.delete_work.Length > 0))
			{
				deletework[] deleteWork = this.delete_work;
				for (i = 0; i < (int)deleteWork.Length; i++)
				{
					deletework _deletework = deleteWork[i];
					_deletework.delete_button.Click += new EventHandler(this.delete_button_Click);
				}
			}
			if ((this.num_fields == null ? false : (int)this.num_fields.Length > 0))
			{
				numberfields[] numFields = this.num_fields;
				for (i = 0; i < (int)numFields.Length; i++)
				{
					numberfields numberfield = numFields[i];
					if (numberfield.num_control.GetType() == typeof(TextBox))
					{
						((TextBox)numberfield.num_control).TextAlign = HorizontalAlignment.Right;
					}
					numberfield.num_control.KeyDown += new KeyEventHandler(this.num_control_KeyDown);
					numberfield.num_control.KeyPress += new KeyPressEventHandler(this.num_control_KeyPress);
					if (numberfield.num_type == san_form.numbertype.money)
					{
						numberfield.num_control.Text = "0.00";
						numberfield.num_control.Leave += new EventHandler(this.num_control_Leave);
						numberfield.num_control.Enter += new EventHandler(this.num_control_Enter);
					}
					if (numberfield.num_type == san_form.numbertype.weight)
					{
						numberfield.num_control.Text = "0.000";
						numberfield.num_control.Leave += new EventHandler(this.wnum_control_Leave);
						numberfield.num_control.Enter += new EventHandler(this.num_control_Enter);
					}
					this.numcontrols.Add(numberfield.num_control, numberfield.num_type);
				}
			}
			if ((this.StringFields == null ? false : (int)this.StringFields.Length > 0))
			{
				StringField[] stringFields = this.StringFields;
				for (i = 0; i < (int)stringFields.Length; i++)
				{
					StringField stringField = stringFields[i];
					stringField.StringControl.KeyPress += new KeyPressEventHandler(this.StringControl_KeyPress);
					this.StringControls.Add(stringField.StringControl, stringField.StringType);
				}
			}
			if ((this.check_exist == null ? false : (int)this.check_exist.Length > 0))
			{
				checkexist[] checkExist = this.check_exist;
				for (i = 0; i < (int)checkExist.Length; i++)
				{
					checkexist _checkexist = checkExist[i];
					_checkexist.on_check.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
					_checkexist.on_check.AutoCompleteSource = AutoCompleteSource.CustomSource;
					_checkexist.on_check.Enter += new EventHandler(this.on_check_Enter);
					AutoCompleteStringCollection autoCompleteStringCollections = new AutoCompleteStringCollection();
					selectdata selectdatum = new selectdata()
					{
						select_column = _checkexist.columns,
						select_table = _checkexist.tables,
						select_where = _checkexist.candition,
						order_by = _checkexist.order_by,
						group_by = _checkexist.group_by
					};
					string str = selectdatum.@select();
					DataTable item = (new DataWork()).getdataset(str).Tables[0];
					for (int j = 0; j < item.Rows.Count; j++)
					{
						autoCompleteStringCollections.Add(item.Rows[j][0].ToString());
					}
					_checkexist.on_check.AutoCompleteCustomSource = autoCompleteStringCollections;
				}
			}
			if ((this.mdichildcalls == null ? false : (int)this.mdichildcalls.Length > 0))
			{
				if (this.mdiparent != null)
				{
					callmdichild[] callmdichildArray = this.mdichildcalls;
					for (i = 0; i < (int)callmdichildArray.Length; i++)
					{
						key = callmdichildArray[i].oncontrol;
						key.KeyDown += new KeyEventHandler(this.callmdichild_event);
					}
				}
			}
		}

		public void start_DirectFormFill()
		{
			form_fill[] directFormFill = this.DirectFormFill;
			for (int i = 0; i < (int)directFormFill.Length; i++)
			{
				form_fill formFill = directFormFill[i];
				if (formFill.v_control != null)
				{
					Control vControl = formFill.v_control;
					if (formFill.ontextchange)
					{
						vControl.TextChanged += new EventHandler(this.vd_control_TextChanged);
					}
					else
					{
						vControl.Leave += new EventHandler(this.vd_control_Leave);
					}
				}
			}
		}

		public void start_formvalidate()
		{
			form_fill[] formValidation = this.form_validation;
			for (int i = 0; i < (int)formValidation.Length; i++)
			{
				form_fill formFill = formValidation[i];
				if (formFill.v_control != null)
				{
					Control vControl = formFill.v_control;
					if (formFill.ontextchange)
					{
						vControl.TextChanged += new EventHandler(this.v_control_Textchange);
					}
					else
					{
						vControl.Leave += new EventHandler(this.v_control_Leave);
					}
				}
			}
		}

		public void start_help()
		{
			foreach (object hlArDg in this.hl_ar_dg)
			{
				(hlArDg as DataGridView).CellEnter += new DataGridViewCellEventHandler(this.dg_CellEnter);
			}
			foreach (object hlArCtr in this.hl_ar_ctr)
			{
				(hlArCtr as Control).Enter += new EventHandler(this.ctr_Enter1);
			}
		}

		public void start_helpwork()
		{
			helpwork[] helpworkArray = this.helplist;
			for (int i = 0; i < (int)helpworkArray.Length; i++)
			{
				helpwork _helpwork = helpworkArray[i];
				Control currentControl = _helpwork.current_control;
				if (currentControl.GetType() != typeof(DataGridView))
				{
					if (_helpwork.Help_Show_On == helpwork.HelpShowOn.On_Enter)
					{
						currentControl.Enter += new EventHandler(this.ctr_Enter1);
					}
					else if (_helpwork.Help_Show_On == helpwork.HelpShowOn.On_Click)
					{
						_helpwork.Click_On_Control.Click += new EventHandler(this.help_on_click);
					}
					this.hl_ar_ctr.Add(currentControl);
					Keys onKey = _helpwork.On_key;
					currentControl.KeyDown += new KeyEventHandler(this.ctr_gethelpKeyDown);
				}
				else if (!this.hl_ar_dg.Contains(currentControl))
				{
					((DataGridView)currentControl).CellEnter += new DataGridViewCellEventHandler(this.dg_CellEnter);
					this.hl_ar_dg.Add(currentControl);
				}
			}
		}

		public void start_updatework()
		{
			updatework[] updateWork = this.update_work;
			for (int i = 0; i < (int)updateWork.Length; i++)
			{
				updatework _updatework = updateWork[i];
				if (_updatework.update_button != null)
				{
					_updatework.update_button.Click += new EventHandler(this.update_button_Click);
				}
			}
		}

		public void stop_help()
		{
			foreach (object hlArDg in this.hl_ar_dg)
			{
				(hlArDg as DataGridView).CellEnter -= new DataGridViewCellEventHandler(this.dg_CellEnter);
			}
			foreach (object hlArCtr in this.hl_ar_ctr)
			{
				(hlArCtr as Control).Enter -= new EventHandler(this.ctr_Enter1);
			}
		}

		private void StringControl_KeyPress(object sender, KeyPressEventArgs e)
		{
			san_form.stringtype _stringtype;
			Control control = (Control)sender;
			this.StringControls.TryGetValue(control, out _stringtype);
			MessageBox.Show("comming");
			if (_stringtype == san_form.stringtype.OnlyCharacter)
			{
				if ((char.IsLetter(e.KeyChar) ? false : !char.IsControl(e.KeyChar)))
				{
					e.Handled = true;
				}
			}
		}

		private void submitbtn_Click(object sender, EventArgs e)
		{
			san_form.t_columns tColumn;
			int i;
			bool flag = true;
			if (this.ctr_req.Count > 0)
			{
				foreach (Control ctrReq in this.ctr_req)
				{
					if ((ctrReq.Text.Trim() == "" ? true : ctrReq.Text == null))
					{
						ctrReq.Focus();
						flag = false;
						san_form.speaker.SpeakAsync("Hello sir ! Fill required blank fields. Thank you");
						break;
					}
				}
			}
			if (flag)
			{
				san_form.t_columns[] tableList = this.table_list;
				san_form.t_columns[] tColumnsArray = tableList;
				for (i = 0; i < (int)tColumnsArray.Length; i++)
				{
					tColumn = tColumnsArray[i];
					if (tColumn.delete_before)
					{
						this.deletebe(tColumn.delete_where, tColumn.table_name);
					}
					if (!tColumn.is_grid)
					{
						this.entry(tColumn);
					}
					else
					{
						this.arrayentry(tColumn);
					}
				}
				tColumnsArray = tableList;
				for (i = 0; i < (int)tColumnsArray.Length; i++)
				{
					tColumn = tColumnsArray[i];
					san_form.column_data[] columnslist = tColumn.Columnslist;
					for (int j = 0; j < (int)columnslist.Length; j++)
					{
						san_form.column_data columnDatum = columnslist[j];
						try
						{
							if (columnDatum.data.GetType() != typeof(DataGridView))
							{
								columnDatum.data.Text = "";
							}
							else
							{
								DataGridView dataGridView = (DataGridView)columnDatum.data;
								dataGridView.Rows.Clear();
								if (dataGridView.DataSource != null)
								{
									DataTable dataSource = (DataTable)dataGridView.DataSource;
									dataGridView.DataSource = null;
									for (int k = 0; k < dataSource.Columns.Count; k++)
									{
										dataGridView.Columns.Add(dataSource.Columns[k].ColumnName.ToString(), dataSource.Columns[k].ColumnName);
									}
								}
							}
						}
						catch
						{
						}
					}
					san_form.speaker.SpeakAsync("Record has been inserted");
				}
			}
			if ((this.fill_formgrid == null ? false : (int)this.fill_formgrid.Length > 0))
			{
				this.fillgrid();
			}
			if (this.start_control != null)
			{
				this.start_control.Focus();
			}
		}

		bool System.ComponentModel.IExtenderProvider.CanExtend(object target)
		{
			return ((!(target is Control) ? true : target is san_form) ? false : true);
		}

		private void tp_Enter(object sender, EventArgs e)
		{
			try
			{
				((Form)((san_TabPage)sender).Tag).Activate();
			}
			catch
			{
			}
		}

		private void update_button_Click(object sender, EventArgs e)
		{
			Button button = (Button)sender;
			updatework[] updateWork = this.update_work;
			for (int i = 0; i < (int)updateWork.Length; i++)
			{
				updatework _updatework = updateWork[i];
				if (_updatework.update_button == button)
				{
					if (!_updatework.is_grid_view)
					{
						columns column = new columns()
						{
							column_name = "*"
						};
						columns[] columnsArray = new columns[] { column };
						selectdata selectdatum = new selectdata()
						{
							select_column = columnsArray,
							select_table = _updatework.update_table,
							select_where = _updatework.update_where,
							order_by = _updatework.order_by,
							group_by = _updatework.group_by
						};
						selectdatum.@select(true);
						SqlDataReader sqlDataReader = selectdatum.cmd.ExecuteReader();
						bool flag = false;
						if (sqlDataReader.Read())
						{
							flag = true;
						}
						if (!sqlDataReader.IsClosed)
						{
							sqlDataReader.Close();
						}
						Dictionary<string, string> strs = this.setdata(_updatework.updatecolumn, 0, _updatework.update_table[0].table_name);
						if (!flag)
						{
							insertdata insertdatum = new insertdata()
							{
								data = strs
							};
							insertdatum.insert(_updatework.update_table[0].table_name);
						}
						else
						{
							updatedata updatedatum = new updatedata()
							{
								data = strs
							};
							where[] updateWhere = _updatework.update_where;
							for (int j = 0; j < (int)updateWhere.Length; j++)
							{
								where _where = updateWhere[j];
								updatedatum.wheredata.Add(_where);
							}
							updatedatum.update(_updatework.update_table[0].table_name, 0);
						}
					}
					else
					{
						this.setarraydata(_updatework);
					}
					DoBlank doBlank = new DoBlank(this.current_form);
					if (this.startcontrol != null)
					{
						this.start_control.Focus();
					}
					if ((this.fill_formgrid == null ? false : (int)this.fill_formgrid.Length > 0))
					{
						this.fillgrid();
					}
				}
			}
		}

		public void v_control_Leave(object sender, EventArgs e)
		{
			selectcontrol _selectcontrol;
			int j;
			selectcontrol[] btnShow;
			Control control = (Control)sender;
			form_fill[] formValidation = this.form_validation;
			for (int i = 0; i < (int)formValidation.Length; i++)
			{
				form_fill formFill = formValidation[i];
				if (formFill.v_control == control)
				{
					this.stop_help();
					selectdata selectdatum = new selectdata()
					{
						select_column = formFill.set_query[0].sv_column,
						select_table = formFill.set_query[0].sv_table,
						select_where = formFill.set_query[0].sv_where,
						order_by = formFill.set_query[0].order_by,
						group_by = formFill.set_query[0].group_by
					};
					this.query = selectdatum.@select(true);
					SqlDataReader sqlDataReader = selectdatum.cmd.ExecuteReader();
					ArrayList arrayLists = new ArrayList();
					while (sqlDataReader.Read())
					{
						arrayLists.Add(sqlDataReader[0].ToString());
					}
					if (!sqlDataReader.IsClosed)
					{
						sqlDataReader.Close();
					}
					foreach (string arrayList in arrayLists)
					{
						if (control.Text == arrayList)
						{
							if (formFill.fill_controls != null)
							{
								fillquery[] fillControls = formFill.fill_controls;
								for (j = 0; j < (int)fillControls.Length; j++)
								{
									fillquery _fillquery = fillControls[j];
									selectdatum = new selectdata()
									{
										select_column = _fillquery.fq_column,
										select_table = _fillquery.fq_table,
										select_where = _fillquery.fq_where,
										order_by = _fillquery.order_by,
										group_by = _fillquery.group_by
									};
									selectdatum.@select(true);
									sqlDataReader = selectdatum.cmd.ExecuteReader();
									while (sqlDataReader.Read())
									{
										control_columns[] fqColumn = _fillquery.fq_column;
										for (int k = 0; k < (int)fqColumn.Length; k++)
										{
											control_columns controlColumn = fqColumn[k];
											string str = sqlDataReader[controlColumn.column_name].ToString();
											if (controlColumn.controltype != control_columns.control_type.textbox)
											{
												fill_condition_group[] conditionGroup = controlColumn.condition_group;
												for (int l = 0; l < (int)conditionGroup.Length; l++)
												{
													if (conditionGroup[l].Condition.ToLower() == str.ToLower())
													{
														if ((controlColumn.Fill_control.GetType() == typeof(CheckBox) ? true : controlColumn.Fill_control.GetType() == typeof(RadioButton)))
														{
															if (controlColumn.Fill_control.GetType() == typeof(CheckBox))
															{
																((CheckBox)controlColumn.Fill_control).Checked = true;
															}
															else if (controlColumn.Fill_control.GetType() == typeof(RadioButton))
															{
																((RadioButton)controlColumn.Fill_control).Checked = true;
															}
														}
													}
												}
											}
											else
											{
												controlColumn.Fill_control.Text = str;
											}
										}
									}
									sqlDataReader.Close();
								}
							}
							if (formFill.fill_grid != null)
							{
								filldatagrid[] fillGrid = formFill.fill_grid;
								for (j = 0; j < (int)fillGrid.Length; j++)
								{
									filldatagrid _filldatagrid = fillGrid[j];
									selectdatum = new selectdata()
									{
										select_column = _filldatagrid.set_query[0].fq_column,
										select_table = _filldatagrid.set_query[0].fq_table,
										select_where = _filldatagrid.set_query[0].fq_where,
										order_by = _filldatagrid.set_query[0].order_by,
										group_by = _filldatagrid.set_query[0].group_by
									};
									selectdatum.@select(true);
									SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectdatum.cmd);
									DataTable dataTable = new DataTable();
									sqlDataAdapter.Fill(dataTable);
									try
									{
										_filldatagrid.gridview.Rows.Clear();
									}
									catch
									{
									}
									if (dataTable.Rows.Count > 0)
									{
										try
										{
											try
											{
												_filldatagrid.gridview.Rows.Add(dataTable.Rows.Count);
											}
											catch
											{
											}
											for (int m = 0; m < dataTable.Rows.Count; m++)
											{
												for (int n = 0; n < dataTable.Columns.Count; n++)
												{
													_filldatagrid.gridview[n, m].Value = dataTable.Rows[m][n].ToString();
												}
											}
										}
										catch (Exception exception)
										{
											if (exception.Message == "Rows cannot be programmatically added to the DataGridView's rows collection when the control is data-bound.")
											{
												_filldatagrid.gridview.DataSource = dataTable;
											}
										}
									}
								}
							}
						}
						if ((formFill.btn_show == null ? false : (int)formFill.btn_show.Length > 0))
						{
							btnShow = formFill.btn_show;
							for (j = 0; j < (int)btnShow.Length; j++)
							{
								_selectcontrol = btnShow[j];
								if (_selectcontrol.s_control.GetType() == typeof(roundbutton))
								{
									((Button)_selectcontrol.s_control).Visible = true;
								}
								else if (_selectcontrol.s_control.GetType() == typeof(Button))
								{
									((Button)_selectcontrol.s_control).Visible = true;
								}
							}
						}
						if ((formFill.btn_hide == null ? false : (int)formFill.btn_hide.Length > 0))
						{
							btnShow = formFill.btn_hide;
							for (j = 0; j < (int)btnShow.Length; j++)
							{
								_selectcontrol = btnShow[j];
								if (_selectcontrol.s_control.GetType() == typeof(roundbutton))
								{
									((Button)_selectcontrol.s_control).Visible = false;
								}
								else if (_selectcontrol.s_control.GetType() == typeof(Button))
								{
									((Button)_selectcontrol.s_control).Visible = false;
								}
							}
						}
					}
					this.start_help();
				}
			}
		}

		public void v_control_Textchange(object sender, EventArgs e)
		{
			selectcontrol _selectcontrol;
			int j;
			selectcontrol[] btnShow;
			Control control = (Control)sender;
			form_fill[] formValidation = this.form_validation;
			for (int i = 0; i < (int)formValidation.Length; i++)
			{
				form_fill formFill = formValidation[i];
				if (formFill.v_control == control)
				{
					this.stop_help();
					selectdata selectdatum = new selectdata()
					{
						select_column = formFill.set_query[0].sv_column,
						select_table = formFill.set_query[0].sv_table,
						select_where = formFill.set_query[0].sv_where,
						order_by = formFill.set_query[0].order_by,
						group_by = formFill.set_query[0].group_by
					};
					this.query = selectdatum.@select(true);
					SqlDataReader sqlDataReader = selectdatum.cmd.ExecuteReader();
					ArrayList arrayLists = new ArrayList();
					while (sqlDataReader.Read())
					{
						arrayLists.Add(sqlDataReader[0].ToString());
					}
					if (!sqlDataReader.IsClosed)
					{
						sqlDataReader.Close();
					}
					foreach (string arrayList in arrayLists)
					{
						if (control.Text == arrayList)
						{
							if (formFill.fill_controls != null)
							{
								fillquery[] fillControls = formFill.fill_controls;
								for (j = 0; j < (int)fillControls.Length; j++)
								{
									fillquery _fillquery = fillControls[j];
									selectdatum = new selectdata()
									{
										select_column = _fillquery.fq_column,
										select_table = _fillquery.fq_table,
										select_where = _fillquery.fq_where,
										order_by = _fillquery.order_by,
										group_by = _fillquery.group_by
									};
									selectdatum.@select(true);
									sqlDataReader = selectdatum.cmd.ExecuteReader();
									while (sqlDataReader.Read())
									{
										control_columns[] fqColumn = _fillquery.fq_column;
										for (int k = 0; k < (int)fqColumn.Length; k++)
										{
											control_columns controlColumn = fqColumn[k];
											string str = sqlDataReader[controlColumn.column_name].ToString();
											if (controlColumn.controltype != control_columns.control_type.textbox)
											{
												fill_condition_group[] conditionGroup = controlColumn.condition_group;
												for (int l = 0; l < (int)conditionGroup.Length; l++)
												{
													fill_condition_group fillConditionGroup = conditionGroup[l];
													if (fillConditionGroup.Condition.ToLower() == str.ToLower())
													{
														if ((fillConditionGroup.check_control.GetType() == typeof(CheckBox) ? true : fillConditionGroup.check_control.GetType() == typeof(RadioButton)))
														{
															if (fillConditionGroup.check_control.GetType() == typeof(CheckBox))
															{
																((CheckBox)fillConditionGroup.check_control).Checked = true;
															}
															else if (fillConditionGroup.check_control.GetType() == typeof(RadioButton))
															{
																((RadioButton)fillConditionGroup.check_control).Checked = true;
															}
														}
													}
												}
											}
											else
											{
												controlColumn.Fill_control.Text = str;
											}
										}
									}
									sqlDataReader.Close();
								}
							}
							if (formFill.fill_grid != null)
							{
								filldatagrid[] fillGrid = formFill.fill_grid;
								for (j = 0; j < (int)fillGrid.Length; j++)
								{
									filldatagrid _filldatagrid = fillGrid[j];
									selectdatum = new selectdata()
									{
										select_column = _filldatagrid.set_query[0].fq_column,
										select_table = _filldatagrid.set_query[0].fq_table,
										select_where = _filldatagrid.set_query[0].fq_where,
										order_by = _filldatagrid.set_query[0].order_by,
										group_by = _filldatagrid.set_query[0].group_by
									};
									selectdatum.@select(true);
									SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectdatum.cmd);
									DataTable dataTable = new DataTable();
									sqlDataAdapter.Fill(dataTable);
									try
									{
										_filldatagrid.gridview.Rows.Clear();
									}
									catch
									{
									}
									if (dataTable.Rows.Count > 0)
									{
										try
										{
											try
											{
												_filldatagrid.gridview.Rows.Add(dataTable.Rows.Count);
											}
											catch
											{
											}
											for (int m = 0; m < dataTable.Rows.Count; m++)
											{
												for (int n = 0; n < dataTable.Columns.Count; n++)
												{
													_filldatagrid.gridview[n, m].Value = dataTable.Rows[m][n].ToString();
												}
											}
										}
										catch (Exception exception)
										{
											if (exception.Message == "Rows cannot be programmatically added to the DataGridView's rows collection when the control is data-bound.")
											{
												_filldatagrid.gridview.DataSource = dataTable;
											}
										}
									}
								}
							}
						}
						if ((formFill.btn_show == null ? false : (int)formFill.btn_show.Length > 0))
						{
							btnShow = formFill.btn_show;
							for (j = 0; j < (int)btnShow.Length; j++)
							{
								_selectcontrol = btnShow[j];
								if (_selectcontrol.s_control.GetType() == typeof(roundbutton))
								{
									((Button)_selectcontrol.s_control).Visible = true;
								}
								else if (_selectcontrol.s_control.GetType() == typeof(Button))
								{
									((Button)_selectcontrol.s_control).Visible = true;
								}
							}
						}
						if ((formFill.btn_hide == null ? false : (int)formFill.btn_hide.Length > 0))
						{
							btnShow = formFill.btn_hide;
							for (j = 0; j < (int)btnShow.Length; j++)
							{
								_selectcontrol = btnShow[j];
								if (_selectcontrol.s_control.GetType() == typeof(roundbutton))
								{
									((Button)_selectcontrol.s_control).Visible = false;
								}
								else if (_selectcontrol.s_control.GetType() == typeof(Button))
								{
									((Button)_selectcontrol.s_control).Visible = false;
								}
							}
						}
					}
					this.start_help();
				}
			}
		}

		private void vd_control_Leave(object sender, EventArgs e)
		{
			selectdata selectdatum;
			control_columns controlColumn;
			fill_condition_group fillConditionGroup;
			int j;
			control_columns[] fqColumn;
			int k;
			fill_condition_group[] conditionGroup;
			int l;
			Control control = (Control)sender;
			form_fill[] directFormFill = this.DirectFormFill;
			for (int i = 0; i < (int)directFormFill.Length; i++)
			{
				form_fill formFill = directFormFill[i];
				if (formFill.v_control == control)
				{
					if (formFill.fill_controls != null)
					{
						fillquery[] fillControls = formFill.fill_controls;
						for (j = 0; j < (int)fillControls.Length; j++)
						{
							fillquery _fillquery = fillControls[j];
							selectdatum = new selectdata()
							{
								select_column = _fillquery.fq_column,
								select_table = _fillquery.fq_table,
								select_where = _fillquery.fq_where,
								order_by = _fillquery.order_by,
								group_by = _fillquery.group_by
							};
							selectdatum.@select(true);
							SqlDataReader sqlDataReader = selectdatum.cmd.ExecuteReader();
							if (!sqlDataReader.HasRows)
							{
								fqColumn = _fillquery.fq_column;
								for (k = 0; k < (int)fqColumn.Length; k++)
								{
									controlColumn = fqColumn[k];
									if (controlColumn.controltype != control_columns.control_type.textbox)
									{
										conditionGroup = controlColumn.condition_group;
										for (l = 0; l < (int)conditionGroup.Length; l++)
										{
											fillConditionGroup = conditionGroup[l];
											if ((fillConditionGroup.check_control.GetType() == typeof(CheckBox) ? true : fillConditionGroup.check_control.GetType() == typeof(RadioButton)))
											{
												if (fillConditionGroup.check_control.GetType() == typeof(CheckBox))
												{
													((CheckBox)fillConditionGroup.check_control).Checked = false;
												}
												else if (fillConditionGroup.check_control.GetType() == typeof(RadioButton))
												{
													((RadioButton)fillConditionGroup.check_control).Checked = false;
												}
											}
										}
									}
									else
									{
										controlColumn.Fill_control.Text = "";
									}
								}
							}
							else
							{
								while (sqlDataReader.Read())
								{
									fqColumn = _fillquery.fq_column;
									for (k = 0; k < (int)fqColumn.Length; k++)
									{
										controlColumn = fqColumn[k];
										string str = sqlDataReader[controlColumn.column_name].ToString();
										if (controlColumn.controltype != control_columns.control_type.textbox)
										{
											conditionGroup = controlColumn.condition_group;
											for (l = 0; l < (int)conditionGroup.Length; l++)
											{
												fillConditionGroup = conditionGroup[l];
												if (fillConditionGroup.Condition.ToLower() == str.ToLower())
												{
													if ((controlColumn.Fill_control.GetType() == typeof(CheckBox) ? true : controlColumn.Fill_control.GetType() == typeof(RadioButton)))
													{
														if (controlColumn.Fill_control.GetType() == typeof(CheckBox))
														{
															((CheckBox)controlColumn.Fill_control).Checked = true;
														}
														else if (controlColumn.Fill_control.GetType() == typeof(RadioButton))
														{
															((RadioButton)controlColumn.Fill_control).Checked = true;
														}
													}
												}
											}
										}
										else
										{
											controlColumn.Fill_control.Text = str;
										}
									}
								}
							}
							sqlDataReader.Close();
						}
					}
					if (formFill.fill_grid != null)
					{
						filldatagrid[] fillGrid = formFill.fill_grid;
						for (j = 0; j < (int)fillGrid.Length; j++)
						{
							filldatagrid _filldatagrid = fillGrid[j];
							selectdatum = new selectdata()
							{
								select_column = _filldatagrid.set_query[0].fq_column,
								select_table = _filldatagrid.set_query[0].fq_table,
								select_where = _filldatagrid.set_query[0].fq_where,
								order_by = _filldatagrid.set_query[0].order_by,
								group_by = _filldatagrid.set_query[0].group_by
							};
							selectdatum.@select(true);
							SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectdatum.cmd);
							DataTable dataTable = new DataTable();
							sqlDataAdapter.Fill(dataTable);
							try
							{
								_filldatagrid.gridview.Rows.Clear();
							}
							catch
							{
							}
							if (dataTable.Rows.Count > 0)
							{
								try
								{
									try
									{
										_filldatagrid.gridview.Rows.Add(dataTable.Rows.Count);
									}
									catch
									{
									}
									for (int m = 0; m < dataTable.Rows.Count; m++)
									{
										for (int n = 0; n < dataTable.Columns.Count; n++)
										{
											_filldatagrid.gridview[n, m].Value = dataTable.Rows[m][n].ToString();
										}
									}
								}
								catch (Exception exception)
								{
									if (exception.Message == "Rows cannot be programmatically added to the DataGridView's rows collection when the control is data-bound.")
									{
										_filldatagrid.gridview.DataSource = dataTable;
									}
								}
							}
						}
					}
				}
			}
		}

		private void vd_control_TextChanged(object sender, EventArgs e)
		{
			selectdata selectdatum;
			control_columns controlColumn;
			fill_condition_group fillConditionGroup;
			int j;
			control_columns[] fqColumn;
			int k;
			fill_condition_group[] conditionGroup;
			int l;
			Control control = (Control)sender;
			form_fill[] directFormFill = this.DirectFormFill;
			for (int i = 0; i < (int)directFormFill.Length; i++)
			{
				form_fill formFill = directFormFill[i];
				if (formFill.v_control == control)
				{
					if (formFill.fill_controls != null)
					{
						fillquery[] fillControls = formFill.fill_controls;
						for (j = 0; j < (int)fillControls.Length; j++)
						{
							fillquery _fillquery = fillControls[j];
							selectdatum = new selectdata()
							{
								select_column = _fillquery.fq_column,
								select_table = _fillquery.fq_table,
								select_where = _fillquery.fq_where,
								order_by = _fillquery.order_by,
								group_by = _fillquery.group_by
							};
							selectdatum.@select(true);
							SqlDataReader sqlDataReader = selectdatum.cmd.ExecuteReader();
							if (!sqlDataReader.HasRows)
							{
								fqColumn = _fillquery.fq_column;
								for (k = 0; k < (int)fqColumn.Length; k++)
								{
									controlColumn = fqColumn[k];
									if (controlColumn.controltype != control_columns.control_type.textbox)
									{
										conditionGroup = controlColumn.condition_group;
										for (l = 0; l < (int)conditionGroup.Length; l++)
										{
											fillConditionGroup = conditionGroup[l];
											if ((fillConditionGroup.check_control.GetType() == typeof(CheckBox) ? true : fillConditionGroup.check_control.GetType() == typeof(RadioButton)))
											{
												if (fillConditionGroup.check_control.GetType() == typeof(CheckBox))
												{
													((CheckBox)fillConditionGroup.check_control).Checked = false;
												}
												else if (fillConditionGroup.check_control.GetType() == typeof(RadioButton))
												{
													((RadioButton)fillConditionGroup.check_control).Checked = false;
												}
											}
										}
									}
									else
									{
										controlColumn.Fill_control.Text = "";
									}
								}
							}
							else
							{
								while (sqlDataReader.Read())
								{
									fqColumn = _fillquery.fq_column;
									for (k = 0; k < (int)fqColumn.Length; k++)
									{
										controlColumn = fqColumn[k];
										string str = sqlDataReader[controlColumn.column_name].ToString();
										if (controlColumn.controltype != control_columns.control_type.textbox)
										{
											conditionGroup = controlColumn.condition_group;
											for (l = 0; l < (int)conditionGroup.Length; l++)
											{
												fillConditionGroup = conditionGroup[l];
												if (fillConditionGroup.Condition.ToLower() == str.ToLower())
												{
													if ((fillConditionGroup.check_control.GetType() == typeof(CheckBox) ? true : fillConditionGroup.check_control.GetType() == typeof(RadioButton)))
													{
														if (fillConditionGroup.check_control.GetType() == typeof(CheckBox))
														{
															((CheckBox)fillConditionGroup.check_control).Checked = true;
														}
														else if (fillConditionGroup.check_control.GetType() == typeof(RadioButton))
														{
															((RadioButton)fillConditionGroup.check_control).Checked = true;
														}
													}
												}
											}
										}
										else
										{
											controlColumn.Fill_control.Text = str;
										}
									}
								}
							}
							sqlDataReader.Close();
						}
					}
					if (formFill.fill_grid != null)
					{
						filldatagrid[] fillGrid = formFill.fill_grid;
						for (j = 0; j < (int)fillGrid.Length; j++)
						{
							filldatagrid _filldatagrid = fillGrid[j];
							selectdatum = new selectdata()
							{
								select_column = _filldatagrid.set_query[0].fq_column,
								select_table = _filldatagrid.set_query[0].fq_table,
								select_where = _filldatagrid.set_query[0].fq_where,
								order_by = _filldatagrid.set_query[0].order_by,
								group_by = _filldatagrid.set_query[0].group_by
							};
							selectdatum.@select(true);
							SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(selectdatum.cmd);
							DataTable dataTable = new DataTable();
							sqlDataAdapter.Fill(dataTable);
							try
							{
								_filldatagrid.gridview.Rows.Clear();
							}
							catch
							{
							}
							if (dataTable.Rows.Count > 0)
							{
								try
								{
									try
									{
										_filldatagrid.gridview.Rows.Add(dataTable.Rows.Count);
									}
									catch
									{
									}
									for (int m = 0; m < dataTable.Rows.Count; m++)
									{
										for (int n = 0; n < dataTable.Columns.Count; n++)
										{
											_filldatagrid.gridview[n, m].Value = dataTable.Rows[m][n].ToString();
										}
									}
								}
								catch (Exception exception)
								{
									if (exception.Message == "Rows cannot be programmatically added to the DataGridView's rows collection when the control is data-bound.")
									{
										_filldatagrid.gridview.DataSource = dataTable;
									}
								}
							}
						}
					}
				}
			}
		}

		private void wnum_control_Leave(object sender, EventArgs e)
		{
			if (!(((Control)sender).Text != ""))
			{
				((Control)sender).Text = "0.000";
			}
			else if (!((Control)sender).Text.Contains("."))
			{
				Control control = (Control)sender;
				control.Text = string.Concat(control.Text, ".000");
			}
		}

		public class column_data
		{
			private string column;

			private Control ctr;

			private san_form.datatype data_type;

			private string stringdata;

			private san_form.griddata col_type;

			private bool othertable;

			private string tablename;

			private string idstring;

			private san_form.idtype isid;

			private string columnname;

			private string frommemory;

			private string sendtomemory;

			private bool isdatetime;

			[Category("table")]
			[DisplayName("Column Name")]
			public string column_name
			{
				get
				{
					return this.column;
				}
				set
				{
					this.column = value;
				}
			}

			[Category("Data")]
			[DisplayName("Data Control")]
			public Control data
			{
				get
				{
					return this.ctr;
				}
				set
				{
					this.ctr = value;
				}
			}

			[Category("Memory")]
			[DisplayName("From Memory Key")]
			public string from_memory
			{
				get
				{
					return this.frommemory;
				}
				set
				{
					this.frommemory = value;
				}
			}

			[Category("Datagridview")]
			[DisplayName("Grid Index/name")]
			public san_form.griddata g_colltype
			{
				get
				{
					return this.col_type;
				}
				set
				{
					this.col_type = value;
				}
			}

			[Category("ID")]
			[DisplayName("ID String")]
			public string id_string
			{
				get
				{
					return this.idstring;
				}
				set
				{
					this.idstring = value;
				}
			}

			[Category("Datagridview")]
			[DisplayName("Is Datetime")]
			public bool is_datetime
			{
				get
				{
					return this.isdatetime;
				}
				set
				{
					this.isdatetime = value;
				}
			}

			[Category("ID")]
			[DisplayName("Is ID Will")]
			public san_form.idtype is_id
			{
				get
				{
					return this.isid;
				}
				set
				{
					this.isid = value;
				}
			}

			[Category("Table")]
			[DisplayName("Is From other table")]
			public bool is_other_table
			{
				get
				{
					return this.othertable;
				}
				set
				{
					this.othertable = value;
				}
			}

			[Category("Table")]
			[DisplayName("Other Table Name")]
			public string other_table
			{
				get
				{
					return this.tablename;
				}
				set
				{
					this.tablename = value;
				}
			}

			[Category("Table")]
			[DisplayName("Other table column name")]
			public string other_table_column_Name
			{
				get
				{
					return this.columnname;
				}
				set
				{
					this.columnname = value;
				}
			}

			[Category("Data Type")]
			[DisplayName("Select Data Type")]
			public san_form.datatype select_data
			{
				get
				{
					return this.data_type;
				}
				set
				{
					this.data_type = value;
				}
			}

			[Category("Memory")]
			[DisplayName("Send To Memory Key")]
			public string sendto_memory
			{
				get
				{
					return this.sendtomemory;
				}
				set
				{
					this.sendtomemory = value;
				}
			}

			[Category("Data")]
			[DisplayName("String Data")]
			public string string_data
			{
				get
				{
					return this.stringdata;
				}
				set
				{
					this.stringdata = value;
				}
			}

			public column_data()
			{
			}
		}

		public enum datatype
		{
			String_type,
			Data_control,
			Id_type,
			datagridview_column,
			frommemory
		}

		public enum griddata
		{
			Column_id,
			Column_name
		}

		public enum idtype
		{
			Serial_ID,
			Name_ID,
			Long_ID,
			Serial_ID_by_column
		}

		public enum numbertype
		{
			mobile,
			number,
			money,
			weight
		}

		private class parom
		{
			public bool requiered;

			public int serial;

			public parom()
			{
			}
		}

		public enum stringtype
		{
			OnlyCharacter,
			CharecterNumber,
			CharecterNumberUnderScore,
			CharecterNumberAttherate,
			CharecterUnderscore,
			CharecterAttherate
		}

		public class t_columns
		{
			private string table;

			private san_form.column_data[] columns;

			private DataGridView grid;

			private bool isgrid;

			private bool deletebefore;

			private where[] wheredelete;

			[DisplayName("Set Column List")]
			public san_form.column_data[] Columnslist
			{
				get
				{
					return this.columns;
				}
				set
				{
					this.columns = value;
				}
			}

			public bool delete_before
			{
				get
				{
					return this.deletebefore;
				}
				set
				{
					this.deletebefore = value;
				}
			}

			public where[] delete_where
			{
				get
				{
					return this.wheredelete;
				}
				set
				{
					this.wheredelete = value;
				}
			}

			[DisplayName("Is Datagridview data")]
			public bool is_grid
			{
				get
				{
					return this.isgrid;
				}
				set
				{
					this.isgrid = value;
				}
			}

			[DisplayName("Set Datagridview")]
			public DataGridView set_grid
			{
				get
				{
					return this.grid;
				}
				set
				{
					this.grid = value;
				}
			}

			[DisplayName("Table Name")]
			public string table_name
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

			public t_columns()
			{
			}
		}
	}
}