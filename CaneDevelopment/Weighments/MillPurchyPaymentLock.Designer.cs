namespace CaneDevelopment.Weighments
{
    partial class MillPurchyPaymentLock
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
            this.txtReasonCode = new System.Windows.Forms.TextBox();
            this.txtMillPurNo = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cbLock = new System.Windows.Forms.CheckBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtReasonName = new System.Windows.Forms.TextBox();
            this.txtgrowerFather = new System.Windows.Forms.TextBox();
            this.txtDate = new System.Windows.Forms.TextBox();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.txtNetWeight = new System.Windows.Forms.TextBox();
            this.txtIndentNo = new System.Windows.Forms.TextBox();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.chPPayLock = new System.Windows.Forms.CheckBox();
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtReasonCode
            // 
            this.txtReasonCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReasonCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtReasonCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReasonCode.Location = new System.Drawing.Point(180, 196);
            this.txtReasonCode.MaxLength = 50;
            this.txtReasonCode.Name = "txtReasonCode";
            this.san_form1.Setrequiered(this.txtReasonCode, false);
            this.san_form1.Setserial(this.txtReasonCode, 0);
            this.txtReasonCode.Size = new System.Drawing.Size(42, 23);
            this.txtReasonCode.TabIndex = 7;
            this.txtReasonCode.TextChanged += new System.EventHandler(this.txtReasonCode_TextChanged);
            // 
            // txtMillPurNo
            // 
            this.txtMillPurNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMillPurNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMillPurNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMillPurNo.Location = new System.Drawing.Point(112, 22);
            this.txtMillPurNo.MaxLength = 50;
            this.txtMillPurNo.Name = "txtMillPurNo";
            this.san_form1.Setrequiered(this.txtMillPurNo, false);
            this.san_form1.Setserial(this.txtMillPurNo, 0);
            this.txtMillPurNo.Size = new System.Drawing.Size(113, 23);
            this.txtMillPurNo.TabIndex = 0;
            this.txtMillPurNo.TextChanged += new System.EventHandler(this.txtMillPurNo_TextChanged);
            this.txtMillPurNo.Leave += new System.EventHandler(this.txtMillPurNo_Leave);
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.label14);
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(118, 51);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(431, 340);
            this.p_main.TabIndex = 4;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(153, 10);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(133, 26);
            this.label14.TabIndex = 29;
            this.label14.Text = "Payment Lock";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.chPPayLock);
            this.panel2.Controls.Add(this.cbLock);
            this.panel2.Controls.Add(this.button1);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txtReasonName);
            this.panel2.Controls.Add(this.txtgrowerFather);
            this.panel2.Controls.Add(this.txtDate);
            this.panel2.Controls.Add(this.txtReasonCode);
            this.panel2.Controls.Add(this.txtGrowerName);
            this.panel2.Controls.Add(this.txtAmount);
            this.panel2.Controls.Add(this.txtNetWeight);
            this.panel2.Controls.Add(this.txtIndentNo);
            this.panel2.Controls.Add(this.txtMillPurNo);
            this.panel2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(3, 41);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(424, 291);
            this.panel2.TabIndex = 0;
            // 
            // cbLock
            // 
            this.cbLock.AutoSize = true;
            this.cbLock.Location = new System.Drawing.Point(112, 196);
            this.cbLock.Name = "cbLock";
            this.san_form1.Setrequiered(this.cbLock, false);
            this.san_form1.Setserial(this.cbLock, 0);
            this.cbLock.Size = new System.Drawing.Size(54, 22);
            this.cbLock.TabIndex = 31;
            this.cbLock.Text = "Lock";
            this.cbLock.UseVisualStyleBackColor = true;
            this.cbLock.CheckedChanged += new System.EventHandler(this.cbLock_CheckedChanged);
            // 
            // button1
            // 
            this.button1.Image = global::CaneDevelopment.Properties.Resources.application_osx_remove;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(205, 238);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(88, 38);
            this.button1.TabIndex = 10;
            this.button1.Text = "&Clear";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(299, 238);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(87, 38);
            this.btnDelete.TabIndex = 11;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(89, 238);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(110, 38);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "&PROCESS";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(64, 56);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(42, 13);
            this.label3.TabIndex = 30;
            this.label3.Text = "Date :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(15, 201);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(91, 13);
            this.label7.TabIndex = 30;
            this.label7.Text = "Reason Code :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(15, 85);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(91, 13);
            this.label2.TabIndex = 30;
            this.label2.Text = "Grower Name :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(6, 172);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(100, 13);
            this.label6.TabIndex = 29;
            this.label6.Text = "Purchy Amount :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(27, 143);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(79, 13);
            this.label5.TabIndex = 29;
            this.label5.Text = "Net Weight :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(35, 114);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 29;
            this.label4.Text = "Indent No :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(9, 27);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(97, 13);
            this.label13.TabIndex = 29;
            this.label13.Text = "Mill Purchy No :";
            // 
            // txtReasonName
            // 
            this.txtReasonName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtReasonName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtReasonName.Enabled = false;
            this.txtReasonName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtReasonName.Location = new System.Drawing.Point(228, 196);
            this.txtReasonName.MaxLength = 50;
            this.txtReasonName.Name = "txtReasonName";
            this.san_form1.Setrequiered(this.txtReasonName, false);
            this.san_form1.Setserial(this.txtReasonName, 0);
            this.txtReasonName.Size = new System.Drawing.Size(158, 23);
            this.txtReasonName.TabIndex = 8;
            // 
            // txtgrowerFather
            // 
            this.txtgrowerFather.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrowerFather.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgrowerFather.Enabled = false;
            this.txtgrowerFather.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtgrowerFather.Location = new System.Drawing.Point(256, 80);
            this.txtgrowerFather.MaxLength = 50;
            this.txtgrowerFather.Name = "txtgrowerFather";
            this.san_form1.Setrequiered(this.txtgrowerFather, false);
            this.san_form1.Setserial(this.txtgrowerFather, 0);
            this.txtgrowerFather.Size = new System.Drawing.Size(158, 23);
            this.txtgrowerFather.TabIndex = 3;
            // 
            // txtDate
            // 
            this.txtDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDate.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDate.Enabled = false;
            this.txtDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDate.Location = new System.Drawing.Point(112, 51);
            this.txtDate.MaxLength = 50;
            this.txtDate.Name = "txtDate";
            this.san_form1.Setrequiered(this.txtDate, false);
            this.san_form1.Setserial(this.txtDate, 0);
            this.txtDate.Size = new System.Drawing.Size(113, 23);
            this.txtDate.TabIndex = 1;
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGrowerName.Location = new System.Drawing.Point(112, 80);
            this.txtGrowerName.MaxLength = 50;
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(138, 23);
            this.txtGrowerName.TabIndex = 2;
            // 
            // txtAmount
            // 
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAmount.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAmount.Enabled = false;
            this.txtAmount.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmount.Location = new System.Drawing.Point(112, 167);
            this.txtAmount.MaxLength = 50;
            this.txtAmount.Name = "txtAmount";
            this.san_form1.Setrequiered(this.txtAmount, false);
            this.san_form1.Setserial(this.txtAmount, 0);
            this.txtAmount.Size = new System.Drawing.Size(56, 23);
            this.txtAmount.TabIndex = 6;
            // 
            // txtNetWeight
            // 
            this.txtNetWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNetWeight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNetWeight.Enabled = false;
            this.txtNetWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNetWeight.Location = new System.Drawing.Point(112, 138);
            this.txtNetWeight.MaxLength = 50;
            this.txtNetWeight.Name = "txtNetWeight";
            this.san_form1.Setrequiered(this.txtNetWeight, false);
            this.san_form1.Setserial(this.txtNetWeight, 0);
            this.txtNetWeight.Size = new System.Drawing.Size(56, 23);
            this.txtNetWeight.TabIndex = 5;
            // 
            // txtIndentNo
            // 
            this.txtIndentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndentNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtIndentNo.Enabled = false;
            this.txtIndentNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIndentNo.Location = new System.Drawing.Point(112, 109);
            this.txtIndentNo.MaxLength = 50;
            this.txtIndentNo.Name = "txtIndentNo";
            this.san_form1.Setrequiered(this.txtIndentNo, false);
            this.san_form1.Setserial(this.txtIndentNo, 0);
            this.txtIndentNo.Size = new System.Drawing.Size(113, 23);
            this.txtIndentNo.TabIndex = 4;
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
            columns1.column_name = "re_code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "re_name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtReasonCode;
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
            tables1.table_name = "reason";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtMillPurNo;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtReasonCode;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // chPPayLock
            // 
            this.chPPayLock.AutoSize = true;
            this.chPPayLock.Location = new System.Drawing.Point(299, 21);
            this.chPPayLock.Name = "chPPayLock";
            this.san_form1.Setrequiered(this.chPPayLock, false);
            this.san_form1.Setserial(this.chPPayLock, 0);
            this.chPPayLock.Size = new System.Drawing.Size(84, 22);
            this.chPPayLock.TabIndex = 32;
            this.chPPayLock.Text = "PPayLock";
            this.chPPayLock.UseVisualStyleBackColor = true;
            // 
            // MillPurchyPaymentLock
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(681, 465);
            this.Controls.Add(this.p_main);
            this.Name = "MillPurchyPaymentLock";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "MillPurchyPaymentLock";
            this.Load += new System.EventHandler(this.MillPurchyPaymentLock_Load);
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
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtMillPurNo;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtReasonName;
        private System.Windows.Forms.TextBox txtgrowerFather;
        private System.Windows.Forms.TextBox txtDate;
        private System.Windows.Forms.TextBox txtReasonCode;
        private System.Windows.Forms.TextBox txtGrowerName;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.TextBox txtNetWeight;
        private System.Windows.Forms.TextBox txtIndentNo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.CheckBox cbLock;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.CheckBox chPPayLock;
    }
}