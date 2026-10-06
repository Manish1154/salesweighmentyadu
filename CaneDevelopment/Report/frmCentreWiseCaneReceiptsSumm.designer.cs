namespace CaneDevelopment.Reports.Centre
{
    partial class frmCenWisCaneRecSumm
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
            sql_san.tables tables2 = new sql_san.tables();
            sql_san.helpwork helpwork3 = new sql_san.helpwork();
            sql_san.columns columns5 = new sql_san.columns();
            sql_san.columns columns6 = new sql_san.columns();
            sql_san.tables tables3 = new sql_san.tables();
            sql_san.helpwork helpwork4 = new sql_san.helpwork();
            sql_san.columns columns7 = new sql_san.columns();
            sql_san.columns columns8 = new sql_san.columns();
            sql_san.tables tables4 = new sql_san.tables();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            this.txtSocietyFrom = new System.Windows.Forms.TextBox();
            this.txtSocietyTo = new System.Windows.Forms.TextBox();
            this.txtCenterFrom = new System.Windows.Forms.TextBox();
            this.txtCenterTo = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.rbtnTranCenSumm = new System.Windows.Forms.RadioButton();
            this.rbtnCentreWiseSummary = new System.Windows.Forms.RadioButton();
            this.rbtnCentreTranWise = new System.Windows.Forms.RadioButton();
            this.rbtnCentreWise = new System.Windows.Forms.RadioButton();
            this.chkAtGate = new System.Windows.Forms.RadioButton();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label28 = new System.Windows.Forms.Label();
            this.progressBar1 = new System.Windows.Forms.ProgressBar();
            this.label13 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtSocietyFrom
            // 
            this.txtSocietyFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSocietyFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSocietyFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSocietyFrom.Location = new System.Drawing.Point(106, 21);
            this.txtSocietyFrom.MaxLength = 2;
            this.txtSocietyFrom.Name = "txtSocietyFrom";
            this.san_form1.Setrequiered(this.txtSocietyFrom, false);
            this.san_form1.Setserial(this.txtSocietyFrom, 0);
            this.txtSocietyFrom.Size = new System.Drawing.Size(57, 23);
            this.txtSocietyFrom.TabIndex = 0;
            this.txtSocietyFrom.Text = "0";
            this.txtSocietyFrom.Leave += new System.EventHandler(this.txtSocietyFrom_Leave);
            // 
            // txtSocietyTo
            // 
            this.txtSocietyTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSocietyTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSocietyTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSocietyTo.Location = new System.Drawing.Point(226, 21);
            this.txtSocietyTo.MaxLength = 2;
            this.txtSocietyTo.Name = "txtSocietyTo";
            this.san_form1.Setrequiered(this.txtSocietyTo, false);
            this.san_form1.Setserial(this.txtSocietyTo, 0);
            this.txtSocietyTo.Size = new System.Drawing.Size(85, 23);
            this.txtSocietyTo.TabIndex = 1;
            this.txtSocietyTo.Text = "99";
            this.txtSocietyTo.Leave += new System.EventHandler(this.txtSocietyTo_Leave);
            // 
            // txtCenterFrom
            // 
            this.txtCenterFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCenterFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCenterFrom.Location = new System.Drawing.Point(106, 49);
            this.txtCenterFrom.MaxLength = 3;
            this.txtCenterFrom.Name = "txtCenterFrom";
            this.san_form1.Setrequiered(this.txtCenterFrom, false);
            this.san_form1.Setserial(this.txtCenterFrom, 0);
            this.txtCenterFrom.Size = new System.Drawing.Size(57, 23);
            this.txtCenterFrom.TabIndex = 2;
            this.txtCenterFrom.Text = "0";
            this.txtCenterFrom.Leave += new System.EventHandler(this.txtCenterFrom_Leave);
            // 
            // txtCenterTo
            // 
            this.txtCenterTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCenterTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCenterTo.Location = new System.Drawing.Point(226, 49);
            this.txtCenterTo.MaxLength = 3;
            this.txtCenterTo.Name = "txtCenterTo";
            this.san_form1.Setrequiered(this.txtCenterTo, false);
            this.san_form1.Setserial(this.txtCenterTo, 0);
            this.txtCenterTo.Size = new System.Drawing.Size(85, 23);
            this.txtCenterTo.TabIndex = 3;
            this.txtCenterTo.Text = "999";
            this.txtCenterTo.Leave += new System.EventHandler(this.txtCenterTo_Leave);
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Controls.Add(this.label14);
            this.p_main.Location = new System.Drawing.Point(64, 34);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(341, 284);
            this.p_main.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.rbtnTranCenSumm);
            this.panel2.Controls.Add(this.rbtnCentreWiseSummary);
            this.panel2.Controls.Add(this.rbtnCentreTranWise);
            this.panel2.Controls.Add(this.rbtnCentreWise);
            this.panel2.Controls.Add(this.chkAtGate);
            this.panel2.Controls.Add(this.dtpToDate);
            this.panel2.Controls.Add(this.label17);
            this.panel2.Controls.Add(this.dtpDate);
            this.panel2.Controls.Add(this.label28);
            this.panel2.Controls.Add(this.progressBar1);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txtSocietyFrom);
            this.panel2.Controls.Add(this.txtSocietyTo);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblStatus);
            this.panel2.Controls.Add(this.txtCenterFrom);
            this.panel2.Controls.Add(this.txtCenterTo);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 41);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(333, 240);
            this.panel2.TabIndex = 0;
            // 
            // rbtnTranCenSumm
            // 
            this.rbtnTranCenSumm.AutoSize = true;
            this.rbtnTranCenSumm.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.rbtnTranCenSumm.Location = new System.Drawing.Point(10, 163);
            this.rbtnTranCenSumm.Name = "rbtnTranCenSumm";
            this.san_form1.Setrequiered(this.rbtnTranCenSumm, false);
            this.san_form1.Setserial(this.rbtnTranCenSumm, 0);
            this.rbtnTranCenSumm.Size = new System.Drawing.Size(161, 19);
            this.rbtnTranCenSumm.TabIndex = 9;
            this.rbtnTranCenSumm.TabStop = true;
            this.rbtnTranCenSumm.Text = "Tran. && Cen. Wise Summ.";
            this.rbtnTranCenSumm.UseVisualStyleBackColor = true;
            // 
            // rbtnCentreWiseSummary
            // 
            this.rbtnCentreWiseSummary.AutoSize = true;
            this.rbtnCentreWiseSummary.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.rbtnCentreWiseSummary.Location = new System.Drawing.Point(10, 145);
            this.rbtnCentreWiseSummary.Name = "rbtnCentreWiseSummary";
            this.san_form1.Setrequiered(this.rbtnCentreWiseSummary, false);
            this.san_form1.Setserial(this.rbtnCentreWiseSummary, 0);
            this.rbtnCentreWiseSummary.Size = new System.Drawing.Size(148, 19);
            this.rbtnCentreWiseSummary.TabIndex = 8;
            this.rbtnCentreWiseSummary.TabStop = true;
            this.rbtnCentreWiseSummary.Text = "Centre Wise Summary";
            this.rbtnCentreWiseSummary.UseVisualStyleBackColor = true;
            // 
            // rbtnCentreTranWise
            // 
            this.rbtnCentreTranWise.AutoSize = true;
            this.rbtnCentreTranWise.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.rbtnCentreTranWise.Location = new System.Drawing.Point(10, 126);
            this.rbtnCentreTranWise.Name = "rbtnCentreTranWise";
            this.san_form1.Setrequiered(this.rbtnCentreTranWise, false);
            this.san_form1.Setserial(this.rbtnCentreTranWise, 0);
            this.rbtnCentreTranWise.Size = new System.Drawing.Size(167, 19);
            this.rbtnCentreTranWise.TabIndex = 7;
            this.rbtnCentreTranWise.TabStop = true;
            this.rbtnCentreTranWise.Text = "Transpoter && Centre Wise";
            this.rbtnCentreTranWise.UseVisualStyleBackColor = true;
            // 
            // rbtnCentreWise
            // 
            this.rbtnCentreWise.AutoSize = true;
            this.rbtnCentreWise.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.rbtnCentreWise.Location = new System.Drawing.Point(10, 107);
            this.rbtnCentreWise.Name = "rbtnCentreWise";
            this.san_form1.Setrequiered(this.rbtnCentreWise, false);
            this.san_form1.Setserial(this.rbtnCentreWise, 0);
            this.rbtnCentreWise.Size = new System.Drawing.Size(93, 19);
            this.rbtnCentreWise.TabIndex = 6;
            this.rbtnCentreWise.TabStop = true;
            this.rbtnCentreWise.Text = "Centre Wise";
            this.rbtnCentreWise.UseVisualStyleBackColor = true;
            this.rbtnCentreWise.CheckedChanged += new System.EventHandler(this.rbtnCentreWise_CheckedChanged);
            // 
            // chkAtGate
            // 
            this.chkAtGate.AutoSize = true;
            this.chkAtGate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.chkAtGate.Location = new System.Drawing.Point(197, 126);
            this.chkAtGate.Name = "chkAtGate";
            this.san_form1.Setrequiered(this.chkAtGate, false);
            this.san_form1.Setserial(this.chkAtGate, 0);
            this.chkAtGate.Size = new System.Drawing.Size(122, 19);
            this.chkAtGate.TabIndex = 9;
            this.chkAtGate.TabStop = true;
            this.chkAtGate.Text = "AT Gate Summary";
            this.chkAtGate.UseVisualStyleBackColor = true;
            this.chkAtGate.Visible = false;
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(221, 79);
            this.dtpToDate.Name = "dtpToDate";
            this.san_form1.Setrequiered(this.dtpToDate, false);
            this.san_form1.Setserial(this.dtpToDate, 0);
            this.dtpToDate.Size = new System.Drawing.Size(90, 23);
            this.dtpToDate.TabIndex = 5;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.Location = new System.Drawing.Point(181, 83);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(26, 15);
            this.label17.TabIndex = 32;
            this.label17.Text = "To :";
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(82, 79);
            this.dtpDate.Name = "dtpDate";
            this.san_form1.Setrequiered(this.dtpDate, false);
            this.san_form1.Setserial(this.dtpDate, 0);
            this.dtpDate.Size = new System.Drawing.Size(90, 23);
            this.dtpDate.TabIndex = 4;
            // 
            // label28
            // 
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label28.Location = new System.Drawing.Point(4, 83);
            this.label28.Name = "label28";
            this.san_form1.Setrequiered(this.label28, false);
            this.san_form1.Setserial(this.label28, 0);
            this.label28.Size = new System.Drawing.Size(72, 15);
            this.label28.TabIndex = 30;
            this.label28.Text = "From Date :";
            // 
            // progressBar1
            // 
            this.progressBar1.Location = new System.Drawing.Point(6, 205);
            this.progressBar1.Name = "progressBar1";
            this.san_form1.Setrequiered(this.progressBar1, false);
            this.san_form1.Setserial(this.progressBar1, 0);
            this.progressBar1.Size = new System.Drawing.Size(322, 23);
            this.progressBar1.TabIndex = 11;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(16, 26);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(82, 15);
            this.label13.TabIndex = 27;
            this.label13.Text = "Society From:";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(178, 158);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(141, 38);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "&PROCESS";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(183, 26);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(26, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "To:";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(118, 176);
            this.lblStatus.Name = "lblStatus";
            this.san_form1.Setrequiered(this.lblStatus, false);
            this.san_form1.Setserial(this.lblStatus, 0);
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 23;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(21, 54);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(81, 15);
            this.label6.TabIndex = 11;
            this.label6.Text = "Center From:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(183, 54);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(26, 13);
            this.label5.TabIndex = 12;
            this.label5.Text = "To:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(101, 12);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(149, 26);
            this.label14.TabIndex = 29;
            this.label14.Text = "Centre Receipts";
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
            columns1.column_name = "so_code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "so_name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtSocietyFrom;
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
            tables1.table_name = "Society";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            helpwork2.Click_On_Control = null;
            helpwork2.col_text = null;
            helpwork2.column_index = 0;
            columns3.alias_name = null;
            columns3.column_as = null;
            columns3.column_name = "so_code";
            columns4.alias_name = null;
            columns4.column_as = null;
            columns4.column_name = "so_name";
            helpwork2.columns = new sql_san.columns[] {
        columns3,
        columns4};
            helpwork2.current_control = this.txtSocietyTo;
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
            tables2.table_name = "Society";
            helpwork2.table_name = new sql_san.tables[] {
        tables2};
            helpwork2.whercandi = null;
            helpwork3.Click_On_Control = null;
            helpwork3.col_text = null;
            helpwork3.column_index = 0;
            columns5.alias_name = null;
            columns5.column_as = null;
            columns5.column_name = "C_Code";
            columns6.alias_name = null;
            columns6.column_as = null;
            columns6.column_name = "C_Name";
            helpwork3.columns = new sql_san.columns[] {
        columns5,
        columns6};
            helpwork3.current_control = this.txtCenterFrom;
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
            tables3.table_name = "Centre";
            helpwork3.table_name = new sql_san.tables[] {
        tables3};
            helpwork3.whercandi = null;
            helpwork4.Click_On_Control = null;
            helpwork4.col_text = null;
            helpwork4.column_index = 0;
            columns7.alias_name = null;
            columns7.column_as = null;
            columns7.column_name = "C_Code";
            columns8.alias_name = null;
            columns8.column_as = null;
            columns8.column_name = "C_Name";
            helpwork4.columns = new sql_san.columns[] {
        columns7,
        columns8};
            helpwork4.current_control = this.txtCenterTo;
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
            numberfields1.num_control = this.txtCenterFrom;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtCenterTo;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtSocietyFrom;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtSocietyTo;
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
            // frmCenWisCaneRecSumm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(490, 330);
            this.Controls.Add(this.p_main);
            this.Name = "frmCenWisCaneRecSumm";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Centre Receipts";
            this.Load += new System.EventHandler(this.FRMGROSSTOTAREDIFF_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ProgressBar progressBar1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtSocietyFrom;
        private System.Windows.Forms.TextBox txtSocietyTo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtCenterFrom;
        private System.Windows.Forms.TextBox txtCenterTo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label28;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.RadioButton chkAtGate;
        private System.Windows.Forms.RadioButton rbtnCentreWiseSummary;
        private System.Windows.Forms.RadioButton rbtnCentreTranWise;
        private System.Windows.Forms.RadioButton rbtnCentreWise;
        private System.Windows.Forms.RadioButton rbtnTranCenSumm;
    }
}