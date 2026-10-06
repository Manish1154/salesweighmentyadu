namespace CaneDevelopment.Weighments
{
    partial class PurchyModification
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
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
            sql_san.helpwork helpwork1 = new sql_san.helpwork();
            sql_san.columns columns1 = new sql_san.columns();
            sql_san.columns columns2 = new sql_san.columns();
            sql_san.tables tables1 = new sql_san.tables();
            sql_san.helpwork helpwork2 = new sql_san.helpwork();
            sql_san.columns columns3 = new sql_san.columns();
            sql_san.columns columns4 = new sql_san.columns();
            sql_san.columns columns5 = new sql_san.columns();
            sql_san.tables tables2 = new sql_san.tables();
            sql_san.where where1 = new sql_san.where();
            sql_san.helpwork helpwork3 = new sql_san.helpwork();
            sql_san.columns columns6 = new sql_san.columns();
            sql_san.columns columns7 = new sql_san.columns();
            sql_san.tables tables3 = new sql_san.tables();
            sql_san.helpwork helpwork4 = new sql_san.helpwork();
            sql_san.columns columns8 = new sql_san.columns();
            sql_san.columns columns9 = new sql_san.columns();
            sql_san.tables tables4 = new sql_san.tables();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            sql_san.numberfields numberfields6 = new sql_san.numberfields();
            sql_san.numberfields numberfields7 = new sql_san.numberfields();
            this.txtVillCode = new System.Windows.Forms.TextBox();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.txtModeOfSupp = new System.Windows.Forms.TextBox();
            this.txtIssuedAltCode = new System.Windows.Forms.TextBox();
            this.txtIndent = new System.Windows.Forms.TextBox();
            this.txtGrowMode = new System.Windows.Forms.TextBox();
            this.txtGrowerAltCode = new System.Windows.Forms.TextBox();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new sql_san.information_panel();
            this.lblCount = new System.Windows.Forms.Label();
            this.button4 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btnAltUpdate = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.CmbCaneCategory = new System.Windows.Forms.ComboBox();
            this.dtpD = new System.Windows.Forms.DateTimePicker();
            this.txtGrowerAltName = new System.Windows.Forms.TextBox();
            this.txtGrowModeName = new System.Windows.Forms.TextBox();
            this.txtIssuedAltName = new System.Windows.Forms.TextBox();
            this.txtSuppName = new System.Windows.Forms.TextBox();
            this.txtSoHo = new System.Windows.Forms.TextBox();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtVillCode
            // 
            this.txtVillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillCode.Enabled = false;
            this.txtVillCode.Location = new System.Drawing.Point(125, 63);
            this.txtVillCode.Name = "txtVillCode";
            this.san_form1.Setrequiered(this.txtVillCode, false);
            this.san_form1.Setserial(this.txtVillCode, 0);
            this.txtVillCode.Size = new System.Drawing.Size(47, 23);
            this.txtVillCode.TabIndex = 1;
            this.txtVillCode.Click += new System.EventHandler(this.txtModeOfSupp_Click);
            this.txtVillCode.TextChanged += new System.EventHandler(this.txtVillCode_TextChanged);
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.Enabled = false;
            this.txtGrowerCode.Location = new System.Drawing.Point(125, 88);
            this.txtGrowerCode.MaxLength = 6;
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(47, 23);
            this.txtGrowerCode.TabIndex = 3;
            this.txtGrowerCode.Click += new System.EventHandler(this.txtModeOfSupp_Click);
            this.txtGrowerCode.TextChanged += new System.EventHandler(this.txtGrowerCode_TextChanged);
            // 
            // txtModeOfSupp
            // 
            this.txtModeOfSupp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeOfSupp.Location = new System.Drawing.Point(125, 138);
            this.txtModeOfSupp.Name = "txtModeOfSupp";
            this.san_form1.Setrequiered(this.txtModeOfSupp, false);
            this.san_form1.Setserial(this.txtModeOfSupp, 0);
            this.txtModeOfSupp.Size = new System.Drawing.Size(47, 23);
            this.txtModeOfSupp.TabIndex = 7;
            this.txtModeOfSupp.Click += new System.EventHandler(this.txtModeOfSupp_Click);
            this.txtModeOfSupp.TextChanged += new System.EventHandler(this.txtModeOfSupp_TextChanged);
            // 
            // txtIssuedAltCode
            // 
            this.txtIssuedAltCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIssuedAltCode.Location = new System.Drawing.Point(125, 241);
            this.txtIssuedAltCode.Name = "txtIssuedAltCode";
            this.san_form1.Setrequiered(this.txtIssuedAltCode, false);
            this.san_form1.Setserial(this.txtIssuedAltCode, 0);
            this.txtIssuedAltCode.Size = new System.Drawing.Size(47, 23);
            this.txtIssuedAltCode.TabIndex = 17;
            this.txtIssuedAltCode.TextChanged += new System.EventHandler(this.txtIssuedAltCode_TextChanged);
            // 
            // txtIndent
            // 
            this.txtIndent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndent.Location = new System.Drawing.Point(125, 38);
            this.txtIndent.MaxLength = 11;
            this.txtIndent.Name = "txtIndent";
            this.san_form1.Setrequiered(this.txtIndent, false);
            this.san_form1.Setserial(this.txtIndent, 0);
            this.txtIndent.Size = new System.Drawing.Size(93, 23);
            this.txtIndent.TabIndex = 0;
            this.txtIndent.Click += new System.EventHandler(this.txtModeOfSupp_Click);
            this.txtIndent.TextChanged += new System.EventHandler(this.txtIndent_TextChanged);
            this.txtIndent.Leave += new System.EventHandler(this.txtIndent_Leave);
            // 
            // txtGrowMode
            // 
            this.txtGrowMode.BackColor = System.Drawing.Color.Gainsboro;
            this.txtGrowMode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowMode.Enabled = false;
            this.txtGrowMode.Location = new System.Drawing.Point(125, 164);
            this.txtGrowMode.Name = "txtGrowMode";
            this.san_form1.Setrequiered(this.txtGrowMode, false);
            this.san_form1.Setserial(this.txtGrowMode, 0);
            this.txtGrowMode.Size = new System.Drawing.Size(47, 23);
            this.txtGrowMode.TabIndex = 10;
            this.txtGrowMode.Click += new System.EventHandler(this.txtModeOfSupp_Click);
            this.txtGrowMode.TextChanged += new System.EventHandler(this.txtModeOfSupp_TextChanged);
            // 
            // txtGrowerAltCode
            // 
            this.txtGrowerAltCode.BackColor = System.Drawing.Color.Gainsboro;
            this.txtGrowerAltCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerAltCode.Enabled = false;
            this.txtGrowerAltCode.Location = new System.Drawing.Point(125, 267);
            this.txtGrowerAltCode.Name = "txtGrowerAltCode";
            this.san_form1.Setrequiered(this.txtGrowerAltCode, false);
            this.san_form1.Setserial(this.txtGrowerAltCode, 0);
            this.txtGrowerAltCode.Size = new System.Drawing.Size(47, 23);
            this.txtGrowerAltCode.TabIndex = 20;
            this.txtGrowerAltCode.Click += new System.EventHandler(this.txtModeOfSupp_Click);
            this.txtGrowerAltCode.TextChanged += new System.EventHandler(this.txtModeOfSupp_TextChanged);
            // 
            // san_form1
            // 
            this.san_form1.check_exist = null;
            this.san_form1.current_form = this;
            this.san_form1.delete_work = null;
            this.san_form1.DirectFormFill = null;
            this.san_form1.fill_formgrid = null;
            this.san_form1.form_validation = null;
            helpwork1.Click_On_Control = null;
            helpwork1.col_text = null;
            helpwork1.column_index = 0;
            columns1.alias_name = null;
            columns1.column_as = null;
            columns1.column_name = "v_code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "v_name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtVillCode;
            helpwork1.custom_list = null;
            helpwork1.Default_key = false;
            helpwork1.fill_control = null;
            helpwork1.group_by = null;
            helpwork1.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork1.Next_control = null;
            helpwork1.On_key = System.Windows.Forms.Keys.F1;
            helpwork1.order_by = null;
            helpwork1.search_on_index = 1;
            helpwork1.sql_con = 0;
            tables1.alias_name = null;
            tables1.on_column = null;
            tables1.on_palias = null;
            tables1.on_pcolumn = null;
            tables1.table_name = "Village";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            helpwork2.Click_On_Control = null;
            helpwork2.col_text = null;
            helpwork2.column_index = 0;
            columns3.alias_name = null;
            columns3.column_as = null;
            columns3.column_name = "g_code";
            columns4.alias_name = null;
            columns4.column_as = null;
            columns4.column_name = "G_name";
            columns5.alias_name = null;
            columns5.column_as = null;
            columns5.column_name = "g_father";
            helpwork2.columns = new sql_san.columns[] {
        columns3,
        columns4,
        columns5};
            helpwork2.current_control = this.txtGrowerCode;
            helpwork2.custom_list = null;
            helpwork2.Default_key = false;
            helpwork2.fill_control = null;
            helpwork2.group_by = null;
            helpwork2.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork2.Next_control = null;
            helpwork2.On_key = System.Windows.Forms.Keys.F1;
            helpwork2.order_by = null;
            helpwork2.search_on_index = 1;
            helpwork2.sql_con = 0;
            tables2.alias_name = null;
            tables2.on_column = null;
            tables2.on_palias = null;
            tables2.on_pcolumn = null;
            tables2.table_name = "Grower";
            helpwork2.table_name = new sql_san.tables[] {
        tables2};
            where1.alias_name = null;
            where1.candition = sql_san.where.where_condition.no;
            where1.col_variable = "";
            where1.column_name = "g_vill";
            where1.control_data = this.txtVillCode;
            where1.data_from = sql_san.where.da_from.Control;
            where1.dgv_column = 0;
            where1.dgv_row = 0;
            where1.is_date_time = false;
            where1.Text = null;
            where1.wdgv = null;
            helpwork2.whercandi = new sql_san.where[] {
        where1};
            helpwork3.Click_On_Control = null;
            helpwork3.col_text = null;
            helpwork3.column_index = 0;
            columns6.alias_name = null;
            columns6.column_as = null;
            columns6.column_name = "md_code";
            columns7.alias_name = null;
            columns7.column_as = null;
            columns7.column_name = "md_name";
            helpwork3.columns = new sql_san.columns[] {
        columns6,
        columns7};
            helpwork3.current_control = this.txtModeOfSupp;
            helpwork3.custom_list = null;
            helpwork3.Default_key = false;
            helpwork3.fill_control = null;
            helpwork3.group_by = null;
            helpwork3.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork3.Next_control = null;
            helpwork3.On_key = System.Windows.Forms.Keys.F1;
            helpwork3.order_by = null;
            helpwork3.search_on_index = 1;
            helpwork3.sql_con = 0;
            tables3.alias_name = null;
            tables3.on_column = null;
            tables3.on_palias = null;
            tables3.on_pcolumn = null;
            tables3.table_name = "Mode";
            helpwork3.table_name = new sql_san.tables[] {
        tables3};
            helpwork3.whercandi = null;
            helpwork4.Click_On_Control = null;
            helpwork4.col_text = null;
            helpwork4.column_index = 0;
            columns8.alias_name = null;
            columns8.column_as = null;
            columns8.column_name = "c_code";
            columns9.alias_name = null;
            columns9.column_as = null;
            columns9.column_name = "c_name";
            helpwork4.columns = new sql_san.columns[] {
        columns8,
        columns9};
            helpwork4.current_control = this.txtIssuedAltCode;
            helpwork4.custom_list = null;
            helpwork4.Default_key = false;
            helpwork4.fill_control = null;
            helpwork4.group_by = null;
            helpwork4.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork4.Next_control = null;
            helpwork4.On_key = System.Windows.Forms.Keys.F1;
            helpwork4.order_by = null;
            helpwork4.search_on_index = 1;
            helpwork4.sql_con = 0;
            tables4.alias_name = null;
            tables4.on_column = null;
            tables4.on_palias = null;
            tables4.on_pcolumn = null;
            tables4.table_name = "Centre";
            helpwork4.table_name = new sql_san.tables[] {
        tables4};
            helpwork4.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1,
        helpwork2,
        helpwork3,
        helpwork4};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtIndent;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtVillCode;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtGrowerCode;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtModeOfSupp;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtGrowMode;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            numberfields6.num_control = this.txtIssuedAltCode;
            numberfields6.num_type = sql_san.san_form.numbertype.number;
            numberfields7.num_control = this.txtGrowerAltCode;
            numberfields7.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4,
        numberfields5,
        numberfields6,
        numberfields7};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // p_main
            // 
            this.p_main.AutoScroll = true;
            this.p_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_main.Controls.Add(this.lblCount);
            this.p_main.Controls.Add(this.button4);
            this.p_main.Controls.Add(this.button3);
            this.p_main.Controls.Add(this.btnAltUpdate);
            this.p_main.Controls.Add(this.button2);
            this.p_main.Controls.Add(this.button1);
            this.p_main.Controls.Add(this.btnDelete);
            this.p_main.Controls.Add(this.CmbCaneCategory);
            this.p_main.Controls.Add(this.dtpD);
            this.p_main.Controls.Add(this.txtGrowerAltCode);
            this.p_main.Controls.Add(this.txtGrowMode);
            this.p_main.Controls.Add(this.txtGrowerAltName);
            this.p_main.Controls.Add(this.txtGrowModeName);
            this.p_main.Controls.Add(this.txtIssuedAltCode);
            this.p_main.Controls.Add(this.txtIssuedAltName);
            this.p_main.Controls.Add(this.txtModeOfSupp);
            this.p_main.Controls.Add(this.txtSuppName);
            this.p_main.Controls.Add(this.txtSoHo);
            this.p_main.Controls.Add(this.txtGrowerCode);
            this.p_main.Controls.Add(this.txtGrowerName);
            this.p_main.Controls.Add(this.txtVillCode);
            this.p_main.Controls.Add(this.label4);
            this.p_main.Controls.Add(this.txtVillName);
            this.p_main.Controls.Add(this.label2);
            this.p_main.Controls.Add(this.label3);
            this.p_main.Controls.Add(this.txtIndent);
            this.p_main.Controls.Add(this.label12);
            this.p_main.Controls.Add(this.label11);
            this.p_main.Controls.Add(this.label8);
            this.p_main.Controls.Add(this.label7);
            this.p_main.Controls.Add(this.label5);
            this.p_main.Controls.Add(this.label10);
            this.p_main.Controls.Add(this.label9);
            this.p_main.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.p_main.head_background = System.Drawing.Color.Black;
            this.p_main.head_font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_forecolor = System.Drawing.Color.White;
            this.p_main.head_height = 30;
            this.p_main.head_in_centre = false;
            this.p_main.head_text = "Purchy Modifiaction";
            this.p_main.Location = new System.Drawing.Point(144, 48);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(512, 363);
            this.p_main.TabIndex = 0;
            this.p_main.Paint += new System.Windows.Forms.PaintEventHandler(this.p_main_Paint);
            // 
            // lblCount
            // 
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(354, 189);
            this.lblCount.Name = "lblCount";
            this.san_form1.Setrequiered(this.lblCount, false);
            this.san_form1.Setserial(this.lblCount, 0);
            this.lblCount.Size = new System.Drawing.Size(0, 15);
            this.lblCount.TabIndex = 14;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(243, 215);
            this.button4.Name = "button4";
            this.button4.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button4, false);
            this.san_form1.Setserial(this.button4, 0);
            this.button4.Size = new System.Drawing.Size(89, 23);
            this.button4.TabIndex = 16;
            this.button4.TabStop = false;
            this.button4.Text = "Update";
            this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(243, 189);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button3, false);
            this.san_form1.Setserial(this.button3, 0);
            this.button3.Size = new System.Drawing.Size(89, 23);
            this.button3.TabIndex = 13;
            this.button3.TabStop = false;
            this.button3.Text = "Update";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnAltUpdate
            // 
            this.btnAltUpdate.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAltUpdate.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnAltUpdate.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAltUpdate.Location = new System.Drawing.Point(357, 241);
            this.btnAltUpdate.Name = "btnAltUpdate";
            this.btnAltUpdate.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnAltUpdate, false);
            this.san_form1.Setserial(this.btnAltUpdate, 0);
            this.btnAltUpdate.Size = new System.Drawing.Size(89, 23);
            this.btnAltUpdate.TabIndex = 19;
            this.btnAltUpdate.Text = "Update";
            this.btnAltUpdate.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAltUpdate.UseVisualStyleBackColor = true;
            this.btnAltUpdate.Click += new System.EventHandler(this.btnAltUpdate_Click);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(357, 138);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(89, 23);
            this.button2.TabIndex = 9;
            this.button2.Text = "Update";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(357, 88);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(89, 23);
            this.button1.TabIndex = 5;
            this.button1.Text = "Update";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Visible = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(208, 314);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(81, 32);
            this.btnDelete.TabIndex = 22;
            this.btnDelete.Text = "&EXIT";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // CmbCaneCategory
            // 
            this.CmbCaneCategory.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbCaneCategory.FormattingEnabled = true;
            this.CmbCaneCategory.Items.AddRange(new object[] {
            "Early",
            "General",
            "Reject"});
            this.CmbCaneCategory.Location = new System.Drawing.Point(125, 189);
            this.CmbCaneCategory.Name = "CmbCaneCategory";
            this.san_form1.Setrequiered(this.CmbCaneCategory, false);
            this.san_form1.Setserial(this.CmbCaneCategory, 0);
            this.CmbCaneCategory.Size = new System.Drawing.Size(112, 23);
            this.CmbCaneCategory.TabIndex = 12;
            this.CmbCaneCategory.SelectedIndexChanged += new System.EventHandler(this.CmbCaneCategory_SelectedIndexChanged);
            // 
            // dtpD
            // 
            this.dtpD.CustomFormat = "dd/MM/yyyy";
            this.dtpD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpD.Location = new System.Drawing.Point(125, 215);
            this.dtpD.Name = "dtpD";
            this.san_form1.Setrequiered(this.dtpD, false);
            this.san_form1.Setserial(this.dtpD, 0);
            this.dtpD.Size = new System.Drawing.Size(112, 23);
            this.dtpD.TabIndex = 15;
            // 
            // txtGrowerAltName
            // 
            this.txtGrowerAltName.BackColor = System.Drawing.Color.Gainsboro;
            this.txtGrowerAltName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerAltName.Enabled = false;
            this.txtGrowerAltName.Location = new System.Drawing.Point(175, 267);
            this.txtGrowerAltName.Name = "txtGrowerAltName";
            this.san_form1.Setrequiered(this.txtGrowerAltName, false);
            this.san_form1.Setserial(this.txtGrowerAltName, 0);
            this.txtGrowerAltName.Size = new System.Drawing.Size(178, 23);
            this.txtGrowerAltName.TabIndex = 21;
            // 
            // txtGrowModeName
            // 
            this.txtGrowModeName.BackColor = System.Drawing.Color.Gainsboro;
            this.txtGrowModeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowModeName.Enabled = false;
            this.txtGrowModeName.Location = new System.Drawing.Point(175, 164);
            this.txtGrowModeName.Name = "txtGrowModeName";
            this.san_form1.Setrequiered(this.txtGrowModeName, false);
            this.san_form1.Setserial(this.txtGrowModeName, 0);
            this.txtGrowModeName.Size = new System.Drawing.Size(178, 23);
            this.txtGrowModeName.TabIndex = 11;
            // 
            // txtIssuedAltName
            // 
            this.txtIssuedAltName.BackColor = System.Drawing.Color.White;
            this.txtIssuedAltName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIssuedAltName.Location = new System.Drawing.Point(175, 241);
            this.txtIssuedAltName.Name = "txtIssuedAltName";
            this.san_form1.Setrequiered(this.txtIssuedAltName, false);
            this.san_form1.Setserial(this.txtIssuedAltName, 0);
            this.txtIssuedAltName.Size = new System.Drawing.Size(178, 23);
            this.txtIssuedAltName.TabIndex = 18;
            // 
            // txtSuppName
            // 
            this.txtSuppName.BackColor = System.Drawing.Color.White;
            this.txtSuppName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuppName.Location = new System.Drawing.Point(175, 138);
            this.txtSuppName.Name = "txtSuppName";
            this.san_form1.Setrequiered(this.txtSuppName, false);
            this.san_form1.Setserial(this.txtSuppName, 0);
            this.txtSuppName.Size = new System.Drawing.Size(178, 23);
            this.txtSuppName.TabIndex = 8;
            // 
            // txtSoHo
            // 
            this.txtSoHo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoHo.Enabled = false;
            this.txtSoHo.Location = new System.Drawing.Point(125, 113);
            this.txtSoHo.Name = "txtSoHo";
            this.san_form1.Setrequiered(this.txtSoHo, false);
            this.san_form1.Setserial(this.txtSoHo, 0);
            this.txtSoHo.Size = new System.Drawing.Size(227, 23);
            this.txtSoHo.TabIndex = 6;
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BackColor = System.Drawing.Color.White;
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Location = new System.Drawing.Point(175, 88);
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(178, 23);
            this.txtGrowerName.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 271);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(116, 15);
            this.label4.TabIndex = 59;
            this.label4.Text = "Grower Alt Centre :";
            // 
            // txtVillName
            // 
            this.txtVillName.BackColor = System.Drawing.Color.White;
            this.txtVillName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillName.Enabled = false;
            this.txtVillName.Location = new System.Drawing.Point(175, 63);
            this.txtVillName.Name = "txtVillName";
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(178, 23);
            this.txtVillName.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(33, 168);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(91, 15);
            this.label2.TabIndex = 59;
            this.label2.Text = "Grower Mode :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(16, 245);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(108, 15);
            this.label3.TabIndex = 59;
            this.label3.Text = "Issued Alt Centre :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(41, 142);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(83, 15);
            this.label12.TabIndex = 59;
            this.label12.Text = "Issued Mode :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(31, 193);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(93, 15);
            this.label11.TabIndex = 57;
            this.label11.Text = "Cane Category :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(67, 117);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(57, 15);
            this.label8.TabIndex = 56;
            this.label8.Text = "S/o,H/o :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(37, 91);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(87, 15);
            this.label7.TabIndex = 55;
            this.label7.Text = "Grower Code :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(43, 66);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 53;
            this.label5.Text = "Village Code :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(77, 219);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(47, 15);
            this.label10.TabIndex = 51;
            this.label10.Text = "Dated :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(52, 42);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(72, 15);
            this.label9.TabIndex = 49;
            this.label9.Text = "Indent No. :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // PurchyModification
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(968, 442);
            this.Controls.Add(this.p_main);
            this.Name = "PurchyModification";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "PurchyModification";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PurchyModification_FormClosed);
            this.Load += new System.EventHandler(this.PurchyModification_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private sql_san.san_form san_form1;
        private UserManagement.UserActions userActions1;
        private sql_san.information_panel p_main;
        private System.Windows.Forms.ComboBox CmbCaneCategory;
        private System.Windows.Forms.DateTimePicker dtpD;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtSoHo;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtGrowerCode;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtGrowerName;
        private System.Windows.Forms.TextBox txtVillCode;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtVillName;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtIndent;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.TextBox txtGrowMode;
        private System.Windows.Forms.TextBox txtGrowModeName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnAltUpdate;
        private System.Windows.Forms.TextBox txtGrowerAltCode;
        private System.Windows.Forms.TextBox txtGrowerAltName;
        private System.Windows.Forms.TextBox txtIssuedAltCode;
        private System.Windows.Forms.TextBox txtIssuedAltName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtModeOfSupp;
        private System.Windows.Forms.TextBox txtSuppName;

    }
}