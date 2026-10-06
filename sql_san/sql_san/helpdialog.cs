using System;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Resources;
using System.Windows.Forms;

namespace sql_san
{
	public class helpdialog : Form
	{
		private string[] arlist;

		private string heading;

		private int sindex;

		private SqlParameterCollection sqlparameters;

		private string query;

		private DataTable ddt;

		public Control current_control;

		private int tchangetime = 0;

		private int rsindex = 0;

		public ArrayList list = new ArrayList();

		private IContainer components = null;

		private Button button1;

		private Panel panel1;

		private Label label2;

		private Label label1;

		private DataGridView dataGridView1;

		private TextBox textBox1;

		private san_form san_form1;

		public string column_heading
		{
			get
			{
				return this.heading;
			}
			set
			{
				this.heading = value;
				this.check();
			}
		}

		public string[] rlist
		{
			get
			{
				return this.arlist;
			}
			set
			{
				this.arlist = value;
				this.check();
			}
		}

		public helpdialog()
		{
			this.InitializeComponent();
		}

		public helpdialog(string query, Control ctr, int searchindex)
		{
			this.InitializeComponent();
			this.ddt = (new DataWork()).getdataset(query).Tables[0];
			this.current_control = ctr;
			this.query = query;
			this.sindex = searchindex;
		}

		public helpdialog(string query, Control ctr, SqlConnection con, int searchindex)
		{
			this.InitializeComponent();
			this.ddt = (new DataWork()).getdataset(query, con).Tables[0];
			this.current_control = ctr;
			this.query = query;
			this.sindex = searchindex;
		}

		public helpdialog(string query, Control ctr, SqlConnection con, int searchindex, SqlParameterCollection sqlparams)
		{
			this.InitializeComponent();
			this.ddt = (new DataWork()).getdataset(query, con, sqlparams).Tables[0];
			this.current_control = ctr;
			this.query = query;
			this.sqlparameters = sqlparams;
			this.sindex = searchindex;
		}

		public helpdialog(DataTable dt, Control ctr, SqlConnection con, int searchindex)
		{
			this.InitializeComponent();
			this.current_control = ctr;
			this.ddt = dt;
			this.sindex = searchindex;
		}

		public helpdialog(DataTable dt, Control ctr, int searchindex)
		{
			this.InitializeComponent();
			this.current_control = ctr;
			this.ddt = dt;
			this.sindex = searchindex;
		}

		private void button1_Click(object sender, EventArgs e)
		{
		}

		private void check()
		{
			if ((this.column_heading == null ? false : this.rlist != null))
			{
				this.ddt = new DataTable();
				this.ddt.Columns.Add(this.column_heading);
				string[] strArrays = this.rlist;
				for (int i = 0; i < (int)strArrays.Length; i++)
				{
					string str = strArrays[i];
					this.ddt.Rows.Add(new object[] { str });
				}
			}
		}

		private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
		{
			for (int i = 0; i < this.dataGridView1.Columns.Count; i++)
			{
				string str = this.dataGridView1.CurrentRow.Cells[i].Value.ToString();
				this.list.Add(str);
			}
			if (this.current_control.GetType() != typeof(DataGridView))
			{
				this.current_control.Text = this.list[0].ToString();
			}
			else
			{
				DataGridView currentControl = (DataGridView)this.current_control;
				if (currentControl.DataSource != null)
				{
					DataTable dataSource = (DataTable)currentControl.DataSource;
					dataSource.Rows[currentControl.CurrentCell.RowIndex][currentControl.CurrentCell.ColumnIndex] = this.list[0].ToString();
				}
				currentControl.CurrentCell.Value = this.list[0].ToString();
			}
			base.Close();
		}

		protected override void Dispose(bool disposing)
		{
			if ((!disposing ? false : this.components != null))
			{
				this.components.Dispose();
			}
			base.Dispose(disposing);
		}

		private void Form2_Load(object sender, EventArgs e)
		{
			Point location;
			if (this.rlist == null)
			{
				if (this.current_control.GetType() != typeof(DataGridView))
				{
					location = this.current_control.Parent.Location;
					int x = location.X;
					location = this.current_control.Location;
					int num = x + location.X + this.current_control.Width;
					location = this.current_control.Parent.Location;
					int y = location.Y;
					location = this.current_control.Location;
					base.SetDesktopLocation(num, y + location.Y + this.current_control.Height + 30);
				}
				else
				{
					DataGridView currentControl = (DataGridView)this.current_control;
					Rectangle cellDisplayRectangle = currentControl.GetCellDisplayRectangle(currentControl.CurrentCell.ColumnIndex, currentControl.CurrentCell.RowIndex, false);
					int width = cellDisplayRectangle.X;
					cellDisplayRectangle = currentControl.GetCellDisplayRectangle(currentControl.CurrentCell.ColumnIndex, currentControl.CurrentCell.RowIndex, false);
					int height = cellDisplayRectangle.Y;
					cellDisplayRectangle = currentControl.GetCellDisplayRectangle(currentControl.CurrentCell.ColumnIndex, currentControl.CurrentCell.RowIndex, false);
					height += cellDisplayRectangle.Height;
					cellDisplayRectangle = currentControl.GetCellDisplayRectangle(currentControl.CurrentCell.ColumnIndex, currentControl.CurrentCell.RowIndex, false);
					width += cellDisplayRectangle.Width;
					location = this.dataGridView1.Location;
					width += location.X;
					location = this.dataGridView1.Location;
					height += location.Y;
					base.SetDesktopLocation(width, height + 30);
				}
			}
			this.dataGridView1.DataSource = this.ddt;
			this.rsindex = this.sindex;
			if (this.current_control.GetType() != typeof(DataGridView))
			{
				this.textBox1.Text = this.current_control.Text;
			}
			else if (((DataGridView)this.current_control).CurrentCell.Value != null)
			{
				this.textBox1.Text = ((DataGridView)this.current_control).CurrentCell.Value.ToString();
			}
			if (this.textBox1.Text != "")
			{
				this.sindex = 0;
			}
			this.textBox1.Focus();
			CloseOnEscape closeOnEscape = new CloseOnEscape(this);
		}

		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(helpdialog));
			this.button1 = new Button();
			this.panel1 = new Panel();
			this.label2 = new Label();
			this.label1 = new Label();
			this.dataGridView1 = new DataGridView();
			this.textBox1 = new TextBox();
			this.san_form1 = new san_form(this.components);
			this.panel1.SuspendLayout();
			((ISupportInitialize)this.dataGridView1).BeginInit();
			base.SuspendLayout();
			this.button1.DialogResult = System.Windows.Forms.DialogResult.OK;
			this.button1.Location = new Point(142, 191);
			this.button1.Name = "button1";
			this.san_form1.Setrequiered(this.button1, false);
			this.san_form1.Setserial(this.button1, 0);
			this.button1.Size = new System.Drawing.Size(75, 23);
			this.button1.TabIndex = 5;
			this.button1.Text = "button1";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new EventHandler(this.button1_Click);
			this.panel1.BackColor = Color.PeachPuff;
			this.panel1.BackgroundImage = (Image)componentResourceManager.GetObject("panel1.BackgroundImage");
			this.panel1.BackgroundImageLayout = ImageLayout.Stretch;
			this.panel1.Controls.Add(this.label2);
			this.panel1.Controls.Add(this.label1);
			this.panel1.Dock = DockStyle.Top;
			this.panel1.Location = new Point(0, 0);
			this.panel1.Name = "panel1";
			this.san_form1.Setrequiered(this.panel1, false);
			this.san_form1.Setserial(this.panel1, 0);
			this.panel1.Size = new System.Drawing.Size(470, 33);
			this.panel1.TabIndex = 2;
			this.panel1.MouseMove += new MouseEventHandler(this.panel1_MouseMove);
			this.label2.AutoSize = true;
			this.label2.BackColor = Color.Transparent;
			this.label2.Cursor = Cursors.Hand;
			this.label2.Font = new System.Drawing.Font("Arial", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
			this.label2.Location = new Point(365, 6);
			this.label2.Name = "label2";
			this.san_form1.Setrequiered(this.label2, false);
			this.san_form1.Setserial(this.label2, 0);
			this.label2.Size = new System.Drawing.Size(93, 16);
			this.label2.TabIndex = 1;
			this.label2.Text = "Close[Escape]";
			this.label2.Visible = false;
			this.label2.Click += new EventHandler(this.label2_Click);
			this.label1.AutoSize = true;
			this.label1.BackColor = Color.Transparent;
			this.label1.Font = new System.Drawing.Font("Monotype Corsiva", 14.25f, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
			this.label1.Location = new Point(10, 2);
			this.label1.Name = "label1";
			this.san_form1.Setrequiered(this.label1, false);
			this.san_form1.Setserial(this.label1, 0);
			this.label1.Size = new System.Drawing.Size(91, 22);
			this.label1.TabIndex = 0;
			this.label1.Text = "Data Help";
			this.dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
			this.dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Dock = DockStyle.Fill;
			this.dataGridView1.Location = new Point(0, 33);
			this.dataGridView1.Name = "dataGridView1";
			this.san_form1.Setrequiered(this.dataGridView1, false);
			this.dataGridView1.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
			this.dataGridView1.RowHeadersVisible = false;
			this.dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
			this.san_form1.Setserial(this.dataGridView1, 0);
			this.dataGridView1.Size = new System.Drawing.Size(470, 253);
			this.dataGridView1.TabIndex = 3;
			this.dataGridView1.CellClick += new DataGridViewCellEventHandler(this.dataGridView1_CellClick);
			this.textBox1.Dock = DockStyle.Bottom;
			this.textBox1.Location = new Point(0, 266);
			this.textBox1.Name = "textBox1";
			this.san_form1.Setrequiered(this.textBox1, false);
			this.san_form1.Setserial(this.textBox1, 0);
			this.textBox1.Size = new System.Drawing.Size(470, 20);
			this.textBox1.TabIndex = 1;
			this.textBox1.TextChanged += new EventHandler(this.textBox1_TextChanged);
			this.textBox1.KeyDown += new KeyEventHandler(this.textBox1_KeyDown);
			this.textBox1.Leave += new EventHandler(this.textBox1_Leave);
			this.san_form1.check_exist = null;
			this.san_form1.current_form = this;
			this.san_form1.delete_work = null;
			this.san_form1.fill_formgrid = null;
			this.san_form1.form_validation = null;
			this.san_form1.helplist = null;
			this.san_form1.is_closeonescape = true;
			this.san_form1.num_fields = null;
			this.san_form1.start_control = null;
			this.san_form1.submit_button = null;
			this.san_form1.table_list = null;
			this.san_form1.update_work = null;
			base.AutoScaleDimensions = new SizeF(6f, 13f);
			base.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			base.ClientSize = new System.Drawing.Size(470, 286);
			base.Controls.Add(this.textBox1);
			base.Controls.Add(this.dataGridView1);
			base.Controls.Add(this.panel1);
			base.Controls.Add(this.button1);
			base.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
			base.Name = "helpdialog";
			this.san_form1.Setrequiered(this, false);
			this.san_form1.Setserial(this, 0);
			this.Text = "Form2";
			base.Load += new EventHandler(this.Form2_Load);
			this.panel1.ResumeLayout(false);
			this.panel1.PerformLayout();
			((ISupportInitialize)this.dataGridView1).EndInit();
			base.ResumeLayout(false);
			base.PerformLayout();
		}

		private void label2_Click(object sender, EventArgs e)
		{
		}

		private void panel1_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Button == System.Windows.Forms.MouseButtons.Left)
			{
				base.Location = Control.MousePosition;
			}
		}

		private void textBox1_KeyDown(object sender, KeyEventArgs e)
		{
			if ((this.dataGridView1.RowCount <= 0 || this.dataGridView1[0, 0].Value == null ? false : this.dataGridView1[0, 0].ToString() != ""))
			{
				if (e.KeyCode == Keys.Down)
				{
					if (this.dataGridView1.CurrentRow.Index < this.dataGridView1.Rows.Count - 2)
					{
						this.dataGridView1.CurrentCell = this.dataGridView1[0, this.dataGridView1.CurrentRow.Index + 1];
					}
				}
				else if (e.KeyCode == Keys.Up)
				{
					if (this.dataGridView1.CurrentRow.Index > 0)
					{
						this.dataGridView1.CurrentCell = this.dataGridView1[0, this.dataGridView1.CurrentRow.Index - 1];
					}
				}
				else if (e.KeyCode == Keys.Return)
				{
					for (int i = 0; i < this.dataGridView1.Columns.Count; i++)
					{
						string str = this.dataGridView1.CurrentRow.Cells[i].Value.ToString();
						this.list.Add(str);
					}
					if (this.current_control.GetType() != typeof(DataGridView))
					{
						this.current_control.Text = this.list[0].ToString();
					}
					else
					{
						DataGridView currentControl = (DataGridView)this.current_control;
						if (currentControl.DataSource != null)
						{
							DataTable dataSource = (DataTable)currentControl.DataSource;
							dataSource.Rows[currentControl.CurrentCell.RowIndex][currentControl.CurrentCell.ColumnIndex] = this.list[0].ToString();
						}
						currentControl.CurrentCell.Value = this.list[0].ToString();
					}
					base.Close();
				}
			}
		}

		private void textBox1_Leave(object sender, EventArgs e)
		{
			this.textBox1.Focus();
		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{
			string[] columnName;
			DataTable table = null;
			DataView dataViews = new DataView(this.ddt);
			try
			{
				dataViews.RowFilter = string.Concat(this.ddt.Columns[this.sindex].ColumnName, " like '*", this.textBox1.Text, "*'");
				table = dataViews.ToTable();
			}
			catch(Exception ex)
			{
                //if ((this.query == null ? false : Convert.ToString(this.query).Trim() != ""))
                //{
                //	if (!this.query.ToLower().Contains("where"))
                //	{
                //		DataWork dataWork = new DataWork();
                //		columnName = new string[] { this.query, " where ", this.ddt.Columns[this.sindex].ColumnName, " like '%", this.textBox1.Text, "%'" };
                //		table = dataWork.getdataset(string.Concat(columnName)).Tables[0];
                //	}
                //	else
                //	{
                //		DataWork dataWork1 = new DataWork();
                //		columnName = new string[] { this.query, " and ", this.ddt.Columns[this.sindex].ColumnName, " like '%", this.textBox1.Text, "%'" };
                //		table = dataWork1.getdataset(string.Concat(columnName)).Tables[0];
                //	}
                //}
                table = this.ddt;

            }
			this.dataGridView1.DataSource = table;
			this.sindex = this.rsindex;
		}
	}
}