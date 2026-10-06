namespace CaneDevelopment.Activities
{
    partial class CaneReceipt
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
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            sql_san.numberfields numberfields6 = new sql_san.numberfields();
            sql_san.numberfields numberfields7 = new sql_san.numberfields();
            this.txtCeterCode = new System.Windows.Forms.TextBox();
            this.txtEarlyPurchyFrom = new System.Windows.Forms.TextBox();
            this.txtEarlyPurchyTill = new System.Windows.Forms.TextBox();
            this.txtGenralPurchyFrom = new System.Windows.Forms.TextBox();
            this.txtGenralPurchyTill = new System.Windows.Forms.TextBox();
            this.txtRejectedPurchyFrom = new System.Windows.Forms.TextBox();
            this.txtRejectedPurchyTill = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.chkBorderCode = new System.Windows.Forms.CheckBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.txtCenterName = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCeterCode
            // 
            this.txtCeterCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCeterCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCeterCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCeterCode.Location = new System.Drawing.Point(72, 19);
            this.txtCeterCode.Name = "txtCeterCode";
            this.san_form1.Setrequiered(this.txtCeterCode, false);
            this.san_form1.Setserial(this.txtCeterCode, 0);
            this.txtCeterCode.Size = new System.Drawing.Size(62, 23);
            this.txtCeterCode.TabIndex = 0;
            this.txtCeterCode.TextChanged += new System.EventHandler(this.txtCeterCode_TextChanged);
            // 
            // txtEarlyPurchyFrom
            // 
            this.txtEarlyPurchyFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEarlyPurchyFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtEarlyPurchyFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEarlyPurchyFrom.Location = new System.Drawing.Point(120, 26);
            this.txtEarlyPurchyFrom.Name = "txtEarlyPurchyFrom";
            this.san_form1.Setrequiered(this.txtEarlyPurchyFrom, false);
            this.san_form1.Setserial(this.txtEarlyPurchyFrom, 0);
            this.txtEarlyPurchyFrom.Size = new System.Drawing.Size(85, 23);
            this.txtEarlyPurchyFrom.TabIndex = 0;
            this.txtEarlyPurchyFrom.Leave += new System.EventHandler(this.txtEarlyPurchyFrom_Leave);
            // 
            // txtEarlyPurchyTill
            // 
            this.txtEarlyPurchyTill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEarlyPurchyTill.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtEarlyPurchyTill.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEarlyPurchyTill.Location = new System.Drawing.Point(250, 26);
            this.txtEarlyPurchyTill.Name = "txtEarlyPurchyTill";
            this.san_form1.Setrequiered(this.txtEarlyPurchyTill, false);
            this.san_form1.Setserial(this.txtEarlyPurchyTill, 0);
            this.txtEarlyPurchyTill.Size = new System.Drawing.Size(84, 23);
            this.txtEarlyPurchyTill.TabIndex = 1;
            this.txtEarlyPurchyTill.TextChanged += new System.EventHandler(this.txtEarlyPurchyTill_TextChanged);
            this.txtEarlyPurchyTill.Leave += new System.EventHandler(this.txtEarlyPurchyTill_Leave);
            // 
            // txtGenralPurchyFrom
            // 
            this.txtGenralPurchyFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenralPurchyFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGenralPurchyFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenralPurchyFrom.Location = new System.Drawing.Point(120, 24);
            this.txtGenralPurchyFrom.Name = "txtGenralPurchyFrom";
            this.san_form1.Setrequiered(this.txtGenralPurchyFrom, false);
            this.san_form1.Setserial(this.txtGenralPurchyFrom, 0);
            this.txtGenralPurchyFrom.Size = new System.Drawing.Size(85, 23);
            this.txtGenralPurchyFrom.TabIndex = 0;
            this.txtGenralPurchyFrom.Leave += new System.EventHandler(this.txtGenralPurchyFrom_Leave);
            // 
            // txtGenralPurchyTill
            // 
            this.txtGenralPurchyTill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGenralPurchyTill.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGenralPurchyTill.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGenralPurchyTill.Location = new System.Drawing.Point(250, 24);
            this.txtGenralPurchyTill.Name = "txtGenralPurchyTill";
            this.san_form1.Setrequiered(this.txtGenralPurchyTill, false);
            this.san_form1.Setserial(this.txtGenralPurchyTill, 0);
            this.txtGenralPurchyTill.Size = new System.Drawing.Size(84, 23);
            this.txtGenralPurchyTill.TabIndex = 1;
            this.txtGenralPurchyTill.TextChanged += new System.EventHandler(this.txtGenralPurchyTill_TextChanged);
            this.txtGenralPurchyTill.Leave += new System.EventHandler(this.txtGenralPurchyTill_Leave);
            // 
            // txtRejectedPurchyFrom
            // 
            this.txtRejectedPurchyFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRejectedPurchyFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRejectedPurchyFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRejectedPurchyFrom.Location = new System.Drawing.Point(120, 23);
            this.txtRejectedPurchyFrom.Name = "txtRejectedPurchyFrom";
            this.san_form1.Setrequiered(this.txtRejectedPurchyFrom, false);
            this.san_form1.Setserial(this.txtRejectedPurchyFrom, 0);
            this.txtRejectedPurchyFrom.Size = new System.Drawing.Size(85, 23);
            this.txtRejectedPurchyFrom.TabIndex = 0;
            this.txtRejectedPurchyFrom.Leave += new System.EventHandler(this.txtRejectedPurchyFrom_Leave);
            // 
            // txtRejectedPurchyTill
            // 
            this.txtRejectedPurchyTill.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRejectedPurchyTill.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRejectedPurchyTill.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRejectedPurchyTill.Location = new System.Drawing.Point(250, 23);
            this.txtRejectedPurchyTill.Name = "txtRejectedPurchyTill";
            this.san_form1.Setrequiered(this.txtRejectedPurchyTill, false);
            this.san_form1.Setserial(this.txtRejectedPurchyTill, 0);
            this.txtRejectedPurchyTill.Size = new System.Drawing.Size(84, 23);
            this.txtRejectedPurchyTill.TabIndex = 1;
            this.txtRejectedPurchyTill.TextChanged += new System.EventHandler(this.txtRejectedPurchyTill_TextChanged);
            this.txtRejectedPurchyTill.Leave += new System.EventHandler(this.txtRejectedPurchyTill_Leave);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.chkBorderCode);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.txtCenterName);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.txtCeterCode);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Location = new System.Drawing.Point(12, 34);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(358, 320);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // chkBorderCode
            // 
            this.chkBorderCode.AutoSize = true;
            this.chkBorderCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.chkBorderCode.Location = new System.Drawing.Point(16, 239);
            this.chkBorderCode.Name = "chkBorderCode";
            this.san_form1.Setrequiered(this.chkBorderCode, false);
            this.san_form1.Setserial(this.chkBorderCode, 0);
            this.chkBorderCode.Size = new System.Drawing.Size(98, 19);
            this.chkBorderCode.TabIndex = 9;
            this.chkBorderCode.Text = "Border Code ";
            this.chkBorderCode.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(237, 266);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(81, 38);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "&EXIT";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // txtCenterName
            // 
            this.txtCenterName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCenterName.Enabled = false;
            this.txtCenterName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCenterName.Location = new System.Drawing.Point(140, 19);
            this.txtCenterName.Name = "txtCenterName";
            this.san_form1.Setrequiered(this.txtCenterName, false);
            this.san_form1.Setserial(this.txtCenterName, 0);
            this.txtCenterName.Size = new System.Drawing.Size(197, 23);
            this.txtCenterName.TabIndex = 1;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(32, 266);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(95, 38);
            this.button1.TabIndex = 5;
            this.button1.TabStop = false;
            this.button1.Text = "&REFRESH";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(144, 266);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(76, 38);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "&SAVE";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.label7);
            this.groupBox4.Controls.Add(this.txtRejectedPurchyTill);
            this.groupBox4.Controls.Add(this.label6);
            this.groupBox4.Controls.Add(this.txtRejectedPurchyFrom);
            this.groupBox4.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox4.Location = new System.Drawing.Point(6, 174);
            this.groupBox4.Name = "groupBox4";
            this.san_form1.Setrequiered(this.groupBox4, false);
            this.san_form1.Setserial(this.groupBox4, 0);
            this.groupBox4.Size = new System.Drawing.Size(342, 57);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "REJECTED";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(7, 27);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(104, 15);
            this.label7.TabIndex = 10;
            this.label7.Text = "Challan No From :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(213, 27);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(32, 15);
            this.label6.TabIndex = 8;
            this.label6.Text = "Till  :";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txtGenralPurchyTill);
            this.groupBox3.Controls.Add(this.label4);
            this.groupBox3.Controls.Add(this.txtGenralPurchyFrom);
            this.groupBox3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox3.Location = new System.Drawing.Point(6, 111);
            this.groupBox3.Name = "groupBox3";
            this.san_form1.Setrequiered(this.groupBox3, false);
            this.san_form1.Setserial(this.groupBox3, 0);
            this.groupBox3.Size = new System.Drawing.Size(342, 57);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "GENRAL";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(7, 28);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(104, 15);
            this.label5.TabIndex = 10;
            this.label5.Text = "Challan No From :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(213, 28);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(32, 15);
            this.label4.TabIndex = 8;
            this.label4.Text = "Till  :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.txtEarlyPurchyTill);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtEarlyPurchyFrom);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(6, 48);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(342, 57);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "EARLY";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(7, 30);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(104, 15);
            this.label8.TabIndex = 9;
            this.label8.Text = "Challan No From :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(213, 30);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(32, 15);
            this.label3.TabIndex = 8;
            this.label3.Text = "Till  :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(16, 23);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(52, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Center :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(9, 26);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(83, 15);
            this.label1.TabIndex = 6;
            this.label1.Text = "Purchy From :";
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
            columns1.column_name = "c_code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "c_name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtCeterCode;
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
            tables1.table_name = "Centre";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtCeterCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtEarlyPurchyFrom;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtEarlyPurchyTill;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtGenralPurchyFrom;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtGenralPurchyTill;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            numberfields6.num_control = this.txtRejectedPurchyFrom;
            numberfields6.num_type = sql_san.san_form.numbertype.number;
            numberfields7.num_control = this.txtRejectedPurchyTill;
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // CaneReceipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(433, 376);
            this.Controls.Add(this.groupBox1);
            this.Name = "CaneReceipt";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Cane Receipt Stationary";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.CaneReceipt_FormClosed);
            this.Load += new System.EventHandler(this.CaneReceipt_Load);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtCenterName;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtEarlyPurchyTill;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtEarlyPurchyFrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCeterCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtRejectedPurchyTill;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtRejectedPurchyFrom;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.TextBox txtGenralPurchyTill;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtGenralPurchyFrom;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.CheckBox chkBorderCode;
        private UserManagement.UserActions userActions1;
    }
}