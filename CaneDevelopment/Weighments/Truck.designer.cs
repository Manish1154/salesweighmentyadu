namespace CaneDevelopment.Master
{
    partial class Truck
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed;   otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            this.txtVOMobile = new System.Windows.Forms.TextBox();
            this.txtVDMobile = new System.Windows.Forms.TextBox();
            this.txtvehicleCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            this.ddlvehicletype = new System.Windows.Forms.ComboBox();
            this.dtpvalidinsudate = new System.Windows.Forms.DateTimePicker();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txttrucksearch = new System.Windows.Forms.TextBox();
            this.txtvehiclename = new System.Windows.Forms.TextBox();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.button2 = new System.Windows.Forms.Button();
            this.btnrefresh = new System.Windows.Forms.Button();
            this.btnupload = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtlicencepath = new System.Windows.Forms.TextBox();
            this.txtVinsuComp = new System.Windows.Forms.TextBox();
            this.txtVinsurance = new System.Windows.Forms.TextBox();
            this.txtVDLicence = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txtVdriver = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtvehicleowner = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtVOMobile
            // 
            this.txtVOMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVOMobile.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVOMobile.Location = new System.Drawing.Point(491, 51);
            this.txtVOMobile.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVOMobile.MaxLength = 10;
            this.txtVOMobile.Name = "txtVOMobile";
            this.san_form1.Setrequiered(this.txtVOMobile, false);
            this.san_form1.Setserial(this.txtVOMobile, 0);
            this.txtVOMobile.Size = new System.Drawing.Size(157, 23);
            this.txtVOMobile.TabIndex = 4;
            // 
            // txtVDMobile
            // 
            this.txtVDMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVDMobile.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVDMobile.Location = new System.Drawing.Point(491, 79);
            this.txtVDMobile.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVDMobile.MaxLength = 10;
            this.txtVDMobile.Name = "txtVDMobile";
            this.san_form1.Setrequiered(this.txtVDMobile, false);
            this.san_form1.Setserial(this.txtVDMobile, 0);
            this.txtVDMobile.Size = new System.Drawing.Size(157, 23);
            this.txtVDMobile.TabIndex = 6;
            // 
            // txtvehicleCode
            // 
            this.txtvehicleCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvehicleCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvehicleCode.Location = new System.Drawing.Point(152, 22);
            this.txtvehicleCode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvehicleCode.MaxLength = 10;
            this.txtvehicleCode.Name = "txtvehicleCode";
            this.san_form1.Setrequiered(this.txtvehicleCode, false);
            this.san_form1.Setserial(this.txtvehicleCode, 0);
            this.txtvehicleCode.Size = new System.Drawing.Size(102, 23);
            this.txtvehicleCode.TabIndex = 0;
            this.txtvehicleCode.TextChanged += new System.EventHandler(this.txtvillcodesearch_TextChanged);
            this.txtvehicleCode.Leave += new System.EventHandler(this.txtvehicleCode_Leave);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 18F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(157, 27);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(153, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mode Master ";
            // 
            // san_form1
            // 
            this.san_form1.check_exist = null;
            this.san_form1.current_form = this;
            this.san_form1.delete_work = null;
            this.san_form1.DirectFormFill = null;
            this.san_form1.fill_formgrid = null;
            this.san_form1.form_validation = null;
            this.san_form1.helplist = new sql_san.helpwork[0];
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtVOMobile;
            numberfields1.num_type = sql_san.san_form.numbertype.mobile;
            numberfields2.num_control = this.txtVDMobile;
            numberfields2.num_type = sql_san.san_form.numbertype.mobile;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(110, 65);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(683, 518);
            this.p_main.TabIndex = 40;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(677, 512);
            this.panel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.ddlvehicletype);
            this.groupBox2.Controls.Add(this.dtpvalidinsudate);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.txtvehiclename);
            this.groupBox2.Controls.Add(this.txtvehicleCode);
            this.groupBox2.Controls.Add(this.gv_dispaly);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.btnrefresh);
            this.groupBox2.Controls.Add(this.btnupload);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.txtlicencepath);
            this.groupBox2.Controls.Add(this.txtVinsuComp);
            this.groupBox2.Controls.Add(this.txtVinsurance);
            this.groupBox2.Controls.Add(this.txtVDLicence);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.txtVOMobile);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txtVDMobile);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txtVdriver);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtvehicleowner);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(3, 5);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(671, 510);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Truck";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(449, 27);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(82, 15);
            this.label12.TabIndex = 76;
            this.label12.Text = "Vehicle Type :";
            // 
            // ddlvehicletype
            // 
            this.ddlvehicletype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddlvehicletype.FormattingEnabled = true;
            this.ddlvehicletype.Location = new System.Drawing.Point(531, 23);
            this.ddlvehicletype.Name = "ddlvehicletype";
            this.san_form1.Setrequiered(this.ddlvehicletype, false);
            this.san_form1.Setserial(this.ddlvehicletype, 0);
            this.ddlvehicletype.Size = new System.Drawing.Size(116, 23);
            this.ddlvehicletype.TabIndex = 2;
            // 
            // dtpvalidinsudate
            // 
            this.dtpvalidinsudate.CustomFormat = "dd/MM/yyyy";
            this.dtpvalidinsudate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpvalidinsudate.Location = new System.Drawing.Point(152, 166);
            this.dtpvalidinsudate.Name = "dtpvalidinsudate";
            this.san_form1.Setrequiered(this.dtpvalidinsudate, false);
            this.san_form1.Setserial(this.dtpvalidinsudate, 0);
            this.dtpvalidinsudate.Size = new System.Drawing.Size(113, 23);
            this.dtpvalidinsudate.TabIndex = 10;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txttrucksearch);
            this.groupBox1.Location = new System.Drawing.Point(22, 227);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(220, 51);
            this.groupBox1.TabIndex = 71;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(7, 23);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(73, 15);
            this.label11.TabIndex = 77;
            this.label11.Text = "Truck Code :";
            // 
            // txttrucksearch
            // 
            this.txttrucksearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txttrucksearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txttrucksearch.Location = new System.Drawing.Point(83, 19);
            this.txttrucksearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txttrucksearch.MaxLength = 9;
            this.txttrucksearch.Name = "txttrucksearch";
            this.san_form1.Setrequiered(this.txttrucksearch, false);
            this.san_form1.Setserial(this.txttrucksearch, 0);
            this.txttrucksearch.Size = new System.Drawing.Size(131, 23);
            this.txttrucksearch.TabIndex = 74;
            this.txttrucksearch.TextChanged += new System.EventHandler(this.txtvillcodesearch_TextChanged);
            // 
            // txtvehiclename
            // 
            this.txtvehiclename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvehiclename.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvehiclename.Location = new System.Drawing.Point(256, 22);
            this.txtvehiclename.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvehiclename.MaxLength = 30;
            this.txtvehiclename.Name = "txtvehiclename";
            this.san_form1.Setrequiered(this.txtvehiclename, false);
            this.san_form1.Setserial(this.txtvehiclename, 0);
            this.txtvehiclename.Size = new System.Drawing.Size(187, 23);
            this.txtvehiclename.TabIndex = 1;
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToAddRows = false;
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(-3, 291);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(675, 214);
            this.gv_dispaly.TabIndex = 66;
            this.gv_dispaly.TabStop = false;
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick);
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(349, 226);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(8, 0, 1, 0);
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(66, 35);
            this.button2.TabIndex = 9;
            this.button2.Text = "&Exit";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // btnrefresh
            // 
            this.btnrefresh.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnrefresh.Image = global::CaneDevelopment.Properties.Resources.refresh;
            this.btnrefresh.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnrefresh.Location = new System.Drawing.Point(419, 227);
            this.btnrefresh.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnrefresh.Name = "btnrefresh";
            this.btnrefresh.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.san_form1.Setrequiered(this.btnrefresh, false);
            this.san_form1.Setserial(this.btnrefresh, 0);
            this.btnrefresh.Size = new System.Drawing.Size(86, 35);
            this.btnrefresh.TabIndex = 10;
            this.btnrefresh.Text = "Refresh";
            this.btnrefresh.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnrefresh.UseVisualStyleBackColor = true;
            this.btnrefresh.Click += new System.EventHandler(this.btnrefresh_Click);
            // 
            // btnupload
            // 
            this.btnupload.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnupload.Location = new System.Drawing.Point(569, 108);
            this.btnupload.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnupload.Name = "btnupload";
            this.btnupload.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.san_form1.Setrequiered(this.btnupload, false);
            this.san_form1.Setserial(this.btnupload, 0);
            this.btnupload.Size = new System.Drawing.Size(96, 24);
            this.btnupload.TabIndex = 8;
            this.btnupload.Text = "UploadFile";
            this.btnupload.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnupload.UseVisualStyleBackColor = true;
            this.btnupload.Visible = false;
            this.btnupload.Click += new System.EventHandler(this.btnupload_Click);
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(259, 226);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(86, 35);
            this.button1.TabIndex = 11;
            this.button1.Text = "Save";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtlicencepath
            // 
            this.txtlicencepath.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtlicencepath.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtlicencepath.Location = new System.Drawing.Point(320, 109);
            this.txtlicencepath.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtlicencepath.MaxLength = 50;
            this.txtlicencepath.Name = "txtlicencepath";
            this.txtlicencepath.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtlicencepath, false);
            this.san_form1.Setserial(this.txtlicencepath, 0);
            this.txtlicencepath.Size = new System.Drawing.Size(245, 23);
            this.txtlicencepath.TabIndex = 7;
            this.txtlicencepath.Visible = false;
            // 
            // txtVinsuComp
            // 
            this.txtVinsuComp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVinsuComp.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVinsuComp.Location = new System.Drawing.Point(491, 138);
            this.txtVinsuComp.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVinsuComp.MaxLength = 500;
            this.txtVinsuComp.Name = "txtVinsuComp";
            this.san_form1.Setrequiered(this.txtVinsuComp, false);
            this.san_form1.Setserial(this.txtVinsuComp, 0);
            this.txtVinsuComp.Size = new System.Drawing.Size(157, 23);
            this.txtVinsuComp.TabIndex = 9;
            // 
            // txtVinsurance
            // 
            this.txtVinsurance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVinsurance.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVinsurance.Location = new System.Drawing.Point(152, 138);
            this.txtVinsurance.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVinsurance.MaxLength = 500;
            this.txtVinsurance.Name = "txtVinsurance";
            this.san_form1.Setrequiered(this.txtVinsurance, false);
            this.san_form1.Setserial(this.txtVinsurance, 0);
            this.txtVinsurance.Size = new System.Drawing.Size(157, 23);
            this.txtVinsurance.TabIndex = 8;
            // 
            // txtVDLicence
            // 
            this.txtVDLicence.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVDLicence.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVDLicence.Location = new System.Drawing.Point(152, 109);
            this.txtVDLicence.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVDLicence.MaxLength = 50;
            this.txtVDLicence.Name = "txtVDLicence";
            this.san_form1.Setrequiered(this.txtVDLicence, false);
            this.san_form1.Setserial(this.txtVDLicence, 0);
            this.txtVDLicence.Size = new System.Drawing.Size(157, 23);
            this.txtVDLicence.TabIndex = 7;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(374, 142);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(113, 15);
            this.label8.TabIndex = 64;
            this.label8.Text = "Vehicle Insu Comp :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(17, 170);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(131, 15);
            this.label10.TabIndex = 64;
            this.label10.Text = "Vehicle Insu validdate :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(40, 141);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(108, 15);
            this.label5.TabIndex = 64;
            this.label5.Text = "Vehicle Insurance :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(57, 112);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(91, 15);
            this.label9.TabIndex = 64;
            this.label9.Text = "Driver Licence :";
            // 
            // txtVdriver
            // 
            this.txtVdriver.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVdriver.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVdriver.Location = new System.Drawing.Point(152, 80);
            this.txtVdriver.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtVdriver.MaxLength = 100;
            this.txtVdriver.Name = "txtVdriver";
            this.san_form1.Setrequiered(this.txtVdriver, false);
            this.san_form1.Setserial(this.txtVdriver, 0);
            this.txtVdriver.Size = new System.Drawing.Size(157, 23);
            this.txtVdriver.TabIndex = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(394, 55);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(93, 15);
            this.label6.TabIndex = 64;
            this.label6.Text = "Owner Mobile :";
            // 
            // txtvehicleowner
            // 
            this.txtvehicleowner.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvehicleowner.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvehicleowner.Location = new System.Drawing.Point(152, 51);
            this.txtvehicleowner.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvehicleowner.MaxLength = 100;
            this.txtvehicleowner.Name = "txtvehicleowner";
            this.san_form1.Setrequiered(this.txtvehicleowner, false);
            this.san_form1.Setserial(this.txtvehicleowner, 0);
            this.txtvehicleowner.Size = new System.Drawing.Size(157, 23);
            this.txtvehicleowner.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(398, 83);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(89, 15);
            this.label7.TabIndex = 64;
            this.label7.Text = "Driver Mobile :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(58, 84);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(90, 15);
            this.label4.TabIndex = 64;
            this.label4.Text = "Vehicle Driver :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(54, 55);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(94, 15);
            this.label3.TabIndex = 64;
            this.label3.Text = "Vehicle Owner :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(67, 26);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(81, 15);
            this.label2.TabIndex = 64;
            this.label2.Text = "Vehicle Code:";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // Truck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(928, 622);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Truck";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.ModeMaster_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtVDLicence;
        private System.Windows.Forms.TextBox txtVOMobile;
        private System.Windows.Forms.TextBox txtVDMobile;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtVdriver;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtvehicleowner;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView gv_dispaly;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtvehiclename;
        private System.Windows.Forms.TextBox txtvehicleCode;
        private System.Windows.Forms.TextBox txttrucksearch;
        private System.Windows.Forms.Button btnrefresh;
        private System.Windows.Forms.Button btnupload;
        private System.Windows.Forms.TextBox txtlicencepath;
        private System.Windows.Forms.TextBox txtVinsuComp;
        private System.Windows.Forms.TextBox txtVinsurance;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpvalidinsudate;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox ddlvehicletype;
    }
}