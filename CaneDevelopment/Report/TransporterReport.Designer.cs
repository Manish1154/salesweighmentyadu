namespace CaneDevelopment.Reports.Others_Report
{
    partial class TransporterReport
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
            sql_san.columns columns3 = new sql_san.columns();
            sql_san.tables tables1 = new sql_san.tables();
            sql_san.helpwork helpwork2 = new sql_san.helpwork();
            sql_san.columns columns4 = new sql_san.columns();
            sql_san.columns columns5 = new sql_san.columns();
            sql_san.columns columns6 = new sql_san.columns();
            sql_san.tables tables2 = new sql_san.tables();
            sql_san.helpwork helpwork3 = new sql_san.helpwork();
            sql_san.columns columns7 = new sql_san.columns();
            sql_san.columns columns8 = new sql_san.columns();
            sql_san.tables tables3 = new sql_san.tables();
            sql_san.helpwork helpwork4 = new sql_san.helpwork();
            sql_san.columns columns9 = new sql_san.columns();
            sql_san.columns columns10 = new sql_san.columns();
            sql_san.tables tables4 = new sql_san.tables();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            this.txtTransFrom = new System.Windows.Forms.TextBox();
            this.TxtTransTo = new System.Windows.Forms.TextBox();
            this.txtCentreFrom = new System.Windows.Forms.TextBox();
            this.txtCentreTo = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtnTruckNoWiseSummary = new System.Windows.Forms.RadioButton();
            this.rbDeatils = new System.Windows.Forms.RadioButton();
            this.rbTransWiseSummary = new System.Windows.Forms.RadioButton();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dtpDateTo = new System.Windows.Forms.DateTimePicker();
            this.dtpDateFrom = new System.Windows.Forms.DateTimePicker();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.rbtnCentreWiseSumm = new System.Windows.Forms.RadioButton();
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTransFrom
            // 
            this.txtTransFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTransFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransFrom.Location = new System.Drawing.Point(106, 9);
            this.txtTransFrom.MaxLength = 4;
            this.txtTransFrom.Name = "txtTransFrom";
            this.san_form1.Setrequiered(this.txtTransFrom, false);
            this.san_form1.Setserial(this.txtTransFrom, 0);
            this.txtTransFrom.Size = new System.Drawing.Size(90, 23);
            this.txtTransFrom.TabIndex = 0;
            this.txtTransFrom.Text = "0";
            this.txtTransFrom.Click += new System.EventHandler(this.txtTransFrom_Click);
            this.txtTransFrom.Leave += new System.EventHandler(this.txtTransFrom_Leave);
            // 
            // TxtTransTo
            // 
            this.TxtTransTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtTransTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtTransTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtTransTo.Location = new System.Drawing.Point(242, 9);
            this.TxtTransTo.MaxLength = 4;
            this.TxtTransTo.Name = "TxtTransTo";
            this.san_form1.Setrequiered(this.TxtTransTo, false);
            this.san_form1.Setserial(this.TxtTransTo, 0);
            this.TxtTransTo.Size = new System.Drawing.Size(90, 23);
            this.TxtTransTo.TabIndex = 1;
            this.TxtTransTo.Text = "9999";
            this.TxtTransTo.Click += new System.EventHandler(this.txtTransFrom_Click);
            this.TxtTransTo.Leave += new System.EventHandler(this.TxtTransTo_Leave);
            // 
            // txtCentreFrom
            // 
            this.txtCentreFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCentreFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCentreFrom.Location = new System.Drawing.Point(106, 35);
            this.txtCentreFrom.MaxLength = 4;
            this.txtCentreFrom.Name = "txtCentreFrom";
            this.san_form1.Setrequiered(this.txtCentreFrom, false);
            this.san_form1.Setserial(this.txtCentreFrom, 0);
            this.txtCentreFrom.Size = new System.Drawing.Size(90, 23);
            this.txtCentreFrom.TabIndex = 2;
            this.txtCentreFrom.Text = "0";
            this.txtCentreFrom.Click += new System.EventHandler(this.txtTransFrom_Click);
            this.txtCentreFrom.Leave += new System.EventHandler(this.txtCentreFrom_Leave);
            // 
            // txtCentreTo
            // 
            this.txtCentreTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCentreTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCentreTo.Location = new System.Drawing.Point(242, 35);
            this.txtCentreTo.MaxLength = 4;
            this.txtCentreTo.Name = "txtCentreTo";
            this.san_form1.Setrequiered(this.txtCentreTo, false);
            this.san_form1.Setserial(this.txtCentreTo, 0);
            this.txtCentreTo.Size = new System.Drawing.Size(90, 23);
            this.txtCentreTo.TabIndex = 3;
            this.txtCentreTo.Text = "9999";
            this.txtCentreTo.Click += new System.EventHandler(this.txtTransFrom_Click);
            this.txtCentreTo.Leave += new System.EventHandler(this.txtCentreTo_Leave);
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.label14);
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(244, 132);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(393, 244);
            this.p_main.TabIndex = 1;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(116, 0);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(189, 26);
            this.label14.TabIndex = 29;
            this.label14.Text = "Transport Bill Report";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.rbtnCentreWiseSumm);
            this.panel2.Controls.Add(this.rbtnTruckNoWiseSummary);
            this.panel2.Controls.Add(this.rbDeatils);
            this.panel2.Controls.Add(this.rbTransWiseSummary);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.dtpDateTo);
            this.panel2.Controls.Add(this.dtpDateFrom);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txtCentreFrom);
            this.panel2.Controls.Add(this.txtTransFrom);
            this.panel2.Controls.Add(this.txtCentreTo);
            this.panel2.Controls.Add(this.TxtTransTo);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblStatus);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 32);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(387, 210);
            this.panel2.TabIndex = 0;
            // 
            // rbtnTruckNoWiseSummary
            // 
            this.rbtnTruckNoWiseSummary.AutoSize = true;
            this.rbtnTruckNoWiseSummary.Location = new System.Drawing.Point(15, 128);
            this.rbtnTruckNoWiseSummary.Name = "rbtnTruckNoWiseSummary";
            this.san_form1.Setrequiered(this.rbtnTruckNoWiseSummary, false);
            this.san_form1.Setserial(this.rbtnTruckNoWiseSummary, 0);
            this.rbtnTruckNoWiseSummary.Size = new System.Drawing.Size(164, 17);
            this.rbtnTruckNoWiseSummary.TabIndex = 32;
            this.rbtnTruckNoWiseSummary.TabStop = true;
            this.rbtnTruckNoWiseSummary.Text = "Truck No Wise Summary";
            this.rbtnTruckNoWiseSummary.UseVisualStyleBackColor = true;
            // 
            // rbDeatils
            // 
            this.rbDeatils.AutoSize = true;
            this.rbDeatils.Location = new System.Drawing.Point(15, 92);
            this.rbDeatils.Name = "rbDeatils";
            this.san_form1.Setrequiered(this.rbDeatils, false);
            this.san_form1.Setserial(this.rbDeatils, 0);
            this.rbDeatils.Size = new System.Drawing.Size(58, 17);
            this.rbDeatils.TabIndex = 31;
            this.rbDeatils.TabStop = true;
            this.rbDeatils.Text = "Detail";
            this.rbDeatils.UseVisualStyleBackColor = true;
            // 
            // rbTransWiseSummary
            // 
            this.rbTransWiseSummary.AutoSize = true;
            this.rbTransWiseSummary.Location = new System.Drawing.Point(15, 110);
            this.rbTransWiseSummary.Name = "rbTransWiseSummary";
            this.san_form1.Setrequiered(this.rbTransWiseSummary, false);
            this.san_form1.Setserial(this.rbTransWiseSummary, 0);
            this.rbTransWiseSummary.Size = new System.Drawing.Size(165, 17);
            this.rbTransWiseSummary.TabIndex = 30;
            this.rbTransWiseSummary.TabStop = true;
            this.rbTransWiseSummary.Text = "Transport Wise Summary";
            this.rbTransWiseSummary.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(259, 167);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(110, 38);
            this.btnDelete.TabIndex = 12;
            this.btnDelete.Text = "&EXIT";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dtpDateTo
            // 
            this.dtpDateTo.CustomFormat = "dd/MM/yyyy";
            this.dtpDateTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateTo.Location = new System.Drawing.Point(242, 60);
            this.dtpDateTo.Name = "dtpDateTo";
            this.san_form1.Setrequiered(this.dtpDateTo, false);
            this.san_form1.Setserial(this.dtpDateTo, 0);
            this.dtpDateTo.Size = new System.Drawing.Size(90, 23);
            this.dtpDateTo.TabIndex = 5;
            // 
            // dtpDateFrom
            // 
            this.dtpDateFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpDateFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDateFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDateFrom.Location = new System.Drawing.Point(106, 60);
            this.dtpDateFrom.Name = "dtpDateFrom";
            this.san_form1.Setrequiered(this.dtpDateFrom, false);
            this.san_form1.Setserial(this.dtpDateFrom, 0);
            this.dtpDateFrom.Size = new System.Drawing.Size(90, 23);
            this.dtpDateFrom.TabIndex = 4;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(205, 40);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(30, 13);
            this.label16.TabIndex = 29;
            this.label16.Text = "To :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(15, 40);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(85, 13);
            this.label15.TabIndex = 27;
            this.label15.Text = "Centre Code :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(16, 14);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(84, 13);
            this.label13.TabIndex = 0;
            this.label13.Text = "Trans. Code :";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(143, 167);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "&PROCESS";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(205, 14);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "To :";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(118, 299);
            this.lblStatus.Name = "lblStatus";
            this.san_form1.Setrequiered(this.lblStatus, false);
            this.san_form1.Setserial(this.lblStatus, 0);
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 65);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Date From :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(205, 65);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "To :";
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
            columns1.column_name = "TR_CODE";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "TR_NAME";
            columns3.alias_name = null;
            columns3.column_as = null;
            columns3.column_name = "Tr_father";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2,
        columns3};
            helpwork1.current_control = this.txtTransFrom;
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
            tables1.table_name = "Transporter";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            helpwork2.Click_On_Control = null;
            helpwork2.col_text = null;
            helpwork2.column_index = 0;
            columns4.alias_name = null;
            columns4.column_as = null;
            columns4.column_name = "TR_CODE";
            columns5.alias_name = null;
            columns5.column_as = null;
            columns5.column_name = "TR_NAME";
            columns6.alias_name = null;
            columns6.column_as = null;
            columns6.column_name = "Tr_father";
            helpwork2.columns = new sql_san.columns[] {
        columns4,
        columns5,
        columns6};
            helpwork2.current_control = this.TxtTransTo;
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
            tables2.table_name = "Transporter";
            helpwork2.table_name = new sql_san.tables[] {
        tables2};
            helpwork2.whercandi = null;
            helpwork3.Click_On_Control = null;
            helpwork3.col_text = null;
            helpwork3.column_index = 0;
            columns7.alias_name = null;
            columns7.column_as = null;
            columns7.column_name = "C_CODE";
            columns8.alias_name = null;
            columns8.column_as = null;
            columns8.column_name = "C_NAME";
            helpwork3.columns = new sql_san.columns[] {
        columns7,
        columns8};
            helpwork3.current_control = this.txtCentreFrom;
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
            tables3.table_name = "CENTRE";
            helpwork3.table_name = new sql_san.tables[] {
        tables3};
            helpwork3.whercandi = null;
            helpwork4.Click_On_Control = null;
            helpwork4.col_text = null;
            helpwork4.column_index = 0;
            columns9.alias_name = null;
            columns9.column_as = null;
            columns9.column_name = "C_CODE";
            columns10.alias_name = null;
            columns10.column_as = null;
            columns10.column_name = "C_NAME";
            helpwork4.columns = new sql_san.columns[] {
        columns9,
        columns10};
            helpwork4.current_control = this.txtCentreTo;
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
            tables4.table_name = "CENTRE";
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
            numberfields1.num_control = this.txtTransFrom;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.TxtTransTo;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtCentreFrom;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtCentreTo;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // rbtnCentreWiseSumm
            // 
            this.rbtnCentreWiseSumm.AutoSize = true;
            this.rbtnCentreWiseSumm.Location = new System.Drawing.Point(15, 146);
            this.rbtnCentreWiseSumm.Name = "rbtnCentreWiseSumm";
            this.san_form1.Setrequiered(this.rbtnCentreWiseSumm, false);
            this.san_form1.Setserial(this.rbtnCentreWiseSumm, 0);
            this.rbtnCentreWiseSumm.Size = new System.Drawing.Size(148, 17);
            this.rbtnCentreWiseSumm.TabIndex = 33;
            this.rbtnCentreWiseSumm.TabStop = true;
            this.rbtnCentreWiseSumm.Text = "Centre Wise Summary";
            this.rbtnCentreWiseSumm.UseVisualStyleBackColor = true;
            // 
            // TransporterReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(880, 461);
            this.Controls.Add(this.p_main);
            this.Name = "TransporterReport";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "TransporterReport";
            this.Load += new System.EventHandler(this.TransporterReport_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DateTimePicker dtpDateTo;
        private System.Windows.Forms.DateTimePicker dtpDateFrom;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCentreFrom;
        private System.Windows.Forms.TextBox txtTransFrom;
        private System.Windows.Forms.TextBox txtCentreTo;
        private System.Windows.Forms.TextBox TxtTransTo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.RadioButton rbDeatils;
        private System.Windows.Forms.RadioButton rbTransWiseSummary;
        private System.Windows.Forms.RadioButton rbtnTruckNoWiseSummary;
        private System.Windows.Forms.RadioButton rbtnCentreWiseSumm;
    }
}