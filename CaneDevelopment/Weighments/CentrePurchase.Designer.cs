namespace CaneDevelopment.Weighments
{
    partial class CentrePurchase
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CentrePurchase));
            sql_san.helpwork helpwork1 = new sql_san.helpwork();
            sql_san.columns columns1 = new sql_san.columns();
            sql_san.columns columns2 = new sql_san.columns();
            sql_san.tables tables1 = new sql_san.tables();
            sql_san.where where1 = new sql_san.where();
            sql_san.helpwork helpwork2 = new sql_san.helpwork();
            sql_san.columns columns3 = new sql_san.columns();
            sql_san.columns columns4 = new sql_san.columns();
            sql_san.tables tables2 = new sql_san.tables();
            sql_san.where where2 = new sql_san.where();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            sql_san.numberfields numberfields6 = new sql_san.numberfields();
            sql_san.numberfields numberfields7 = new sql_san.numberfields();
            sql_san.numberfields numberfields8 = new sql_san.numberfields();
            sql_san.numberfields numberfields9 = new sql_san.numberfields();
            sql_san.numberfields numberfields10 = new sql_san.numberfields();
            sql_san.numberfields numberfields11 = new sql_san.numberfields();
            sql_san.numberfields numberfields12 = new sql_san.numberfields();
            sql_san.numberfields numberfields13 = new sql_san.numberfields();
            this.txtClerkCode = new System.Windows.Forms.TextBox();
            this.txtVarietyCode = new System.Windows.Forms.TextBox();
            this.lblCaneType = new System.Windows.Forms.Label();
            this.txtCenterCode = new System.Windows.Forms.TextBox();
            this.txtMillPurchyNo = new System.Windows.Forms.TextBox();
            this.txtIndentNo = new System.Windows.Forms.TextBox();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.txtGrossWt = new System.Windows.Forms.TextBox();
            this.txtTareWt = new System.Windows.Forms.TextBox();
            this.txtFinalWt = new System.Windows.Forms.TextBox();
            this.txtPurchyAmount = new System.Windows.Forms.TextBox();
            this.txtModeOfSupp = new System.Windows.Forms.TextBox();
            this.txtVillCode = new System.Windows.Forms.TextBox();
            this.txtJoonaWt = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnExit = new CaneDevelopment.Delete();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.mtbDate = new System.Windows.Forms.MaskedTextBox();
            this.txtClerkName = new System.Windows.Forms.TextBox();
            this.txtShift = new System.Windows.Forms.TextBox();
            this.txtCenterName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnList = new CaneDevelopment.Savebtn();
            this.btnProceed = new CaneDevelopment.Savebtn();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtVarietyName = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cbCateg = new System.Windows.Forms.ComboBox();
            this.txtSuppName = new System.Windows.Forms.TextBox();
            this.txtSoHo = new System.Windows.Forms.TextBox();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.label22 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtClerkCode
            // 
            this.txtClerkCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClerkCode.Location = new System.Drawing.Point(237, 38);
            this.txtClerkCode.MaxLength = 5;
            this.txtClerkCode.Name = "txtClerkCode";
            this.san_form1.Setrequiered(this.txtClerkCode, false);
            this.san_form1.Setserial(this.txtClerkCode, 0);
            this.txtClerkCode.Size = new System.Drawing.Size(58, 23);
            this.txtClerkCode.TabIndex = 5;
            this.txtClerkCode.Click += new System.EventHandler(this.txtFinalWt_Click);
            this.txtClerkCode.TextChanged += new System.EventHandler(this.txtClerkCode_TextChanged);
            // 
            // txtVarietyCode
            // 
            this.txtVarietyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyCode.Location = new System.Drawing.Point(284, 137);
            this.txtVarietyCode.MaxLength = 3;
            this.txtVarietyCode.Name = "txtVarietyCode";
            this.san_form1.Setrequiered(this.txtVarietyCode, false);
            this.san_form1.Setserial(this.txtVarietyCode, 0);
            this.txtVarietyCode.Size = new System.Drawing.Size(37, 23);
            this.txtVarietyCode.TabIndex = 10;
            this.txtVarietyCode.TextChanged += new System.EventHandler(this.txtVarietyCode_TextChanged);
            // 
            // lblCaneType
            // 
            this.lblCaneType.AutoSize = true;
            this.lblCaneType.Location = new System.Drawing.Point(286, 212);
            this.lblCaneType.Name = "lblCaneType";
            this.san_form1.Setrequiered(this.lblCaneType, false);
            this.san_form1.Setserial(this.lblCaneType, 0);
            this.lblCaneType.Size = new System.Drawing.Size(0, 15);
            this.lblCaneType.TabIndex = 17;
            this.lblCaneType.Visible = false;
            // 
            // txtCenterCode
            // 
            this.txtCenterCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterCode.Location = new System.Drawing.Point(108, 13);
            this.txtCenterCode.MaxLength = 3;
            this.txtCenterCode.Name = "txtCenterCode";
            this.san_form1.Setrequiered(this.txtCenterCode, false);
            this.san_form1.Setserial(this.txtCenterCode, 0);
            this.txtCenterCode.Size = new System.Drawing.Size(37, 23);
            this.txtCenterCode.TabIndex = 0;
            this.txtCenterCode.Click += new System.EventHandler(this.txtFinalWt_Click);
            this.txtCenterCode.TextChanged += new System.EventHandler(this.txtCenterCode_TextChanged);
            this.txtCenterCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCenterCode_KeyDown);
            // 
            // txtMillPurchyNo
            // 
            this.txtMillPurchyNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMillPurchyNo.Location = new System.Drawing.Point(108, 12);
            this.txtMillPurchyNo.MaxLength = 12;
            this.txtMillPurchyNo.Name = "txtMillPurchyNo";
            this.san_form1.Setrequiered(this.txtMillPurchyNo, false);
            this.san_form1.Setserial(this.txtMillPurchyNo, 0);
            this.txtMillPurchyNo.Size = new System.Drawing.Size(94, 23);
            this.txtMillPurchyNo.TabIndex = 0;
            this.txtMillPurchyNo.Click += new System.EventHandler(this.txtFinalWt_Click);
            this.txtMillPurchyNo.TextChanged += new System.EventHandler(this.txtMillPurchyNo_TextChanged);
            this.txtMillPurchyNo.Leave += new System.EventHandler(this.txtMillPurchyNo_Leave);
            // 
            // txtIndentNo
            // 
            this.txtIndentNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndentNo.Location = new System.Drawing.Point(297, 12);
            this.txtIndentNo.MaxLength = 12;
            this.txtIndentNo.Name = "txtIndentNo";
            this.san_form1.Setrequiered(this.txtIndentNo, false);
            this.san_form1.Setserial(this.txtIndentNo, 0);
            this.txtIndentNo.Size = new System.Drawing.Size(98, 23);
            this.txtIndentNo.TabIndex = 1;
            this.txtIndentNo.Click += new System.EventHandler(this.txtFinalWt_Click);
            this.txtIndentNo.TextChanged += new System.EventHandler(this.txtIndentNo_TextChanged);
            this.txtIndentNo.Leave += new System.EventHandler(this.txtIndentNo_Leave);
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.Location = new System.Drawing.Point(108, 62);
            this.txtGrowerCode.MaxLength = 6;
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(94, 23);
            this.txtGrowerCode.TabIndex = 4;
            this.txtGrowerCode.Click += new System.EventHandler(this.txtFinalWt_Click);
            this.txtGrowerCode.TextChanged += new System.EventHandler(this.txtGrowerCode_TextChanged);
            this.txtGrowerCode.Leave += new System.EventHandler(this.txtGrowerCode_Leave);
            // 
            // txtGrossWt
            // 
            this.txtGrossWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossWt.Location = new System.Drawing.Point(108, 162);
            this.txtGrossWt.MaxLength = 5;
            this.txtGrossWt.Name = "txtGrossWt";
            this.san_form1.Setrequiered(this.txtGrossWt, false);
            this.san_form1.Setserial(this.txtGrossWt, 0);
            this.txtGrossWt.Size = new System.Drawing.Size(94, 23);
            this.txtGrossWt.TabIndex = 12;
            this.txtGrossWt.Click += new System.EventHandler(this.txtFinalWt_Click);
            this.txtGrossWt.TextChanged += new System.EventHandler(this.txtGrossWt_TextChanged);
            this.txtGrossWt.Leave += new System.EventHandler(this.txtGrossWt_Leave);
            // 
            // txtTareWt
            // 
            this.txtTareWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareWt.Location = new System.Drawing.Point(284, 162);
            this.txtTareWt.MaxLength = 5;
            this.txtTareWt.Name = "txtTareWt";
            this.san_form1.Setrequiered(this.txtTareWt, false);
            this.san_form1.Setserial(this.txtTareWt, 0);
            this.txtTareWt.Size = new System.Drawing.Size(111, 23);
            this.txtTareWt.TabIndex = 13;
            this.txtTareWt.Click += new System.EventHandler(this.txtFinalWt_Click);
            this.txtTareWt.Leave += new System.EventHandler(this.txtTareWt_Leave);
            // 
            // txtFinalWt
            // 
            this.txtFinalWt.BackColor = System.Drawing.Color.White;
            this.txtFinalWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFinalWt.Enabled = false;
            this.txtFinalWt.Location = new System.Drawing.Point(284, 187);
            this.txtFinalWt.MaxLength = 5;
            this.txtFinalWt.Name = "txtFinalWt";
            this.san_form1.Setrequiered(this.txtFinalWt, false);
            this.san_form1.Setserial(this.txtFinalWt, 0);
            this.txtFinalWt.Size = new System.Drawing.Size(111, 23);
            this.txtFinalWt.TabIndex = 15;
            this.txtFinalWt.Click += new System.EventHandler(this.txtFinalWt_Click);
            // 
            // txtPurchyAmount
            // 
            this.txtPurchyAmount.BackColor = System.Drawing.Color.White;
            this.txtPurchyAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPurchyAmount.Enabled = false;
            this.txtPurchyAmount.Location = new System.Drawing.Point(108, 212);
            this.txtPurchyAmount.Name = "txtPurchyAmount";
            this.san_form1.Setrequiered(this.txtPurchyAmount, false);
            this.san_form1.Setserial(this.txtPurchyAmount, 0);
            this.txtPurchyAmount.Size = new System.Drawing.Size(94, 23);
            this.txtPurchyAmount.TabIndex = 16;
            // 
            // txtModeOfSupp
            // 
            this.txtModeOfSupp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeOfSupp.Enabled = false;
            this.txtModeOfSupp.Location = new System.Drawing.Point(108, 112);
            this.txtModeOfSupp.Name = "txtModeOfSupp";
            this.san_form1.Setrequiered(this.txtModeOfSupp, false);
            this.san_form1.Setserial(this.txtModeOfSupp, 0);
            this.txtModeOfSupp.Size = new System.Drawing.Size(94, 23);
            this.txtModeOfSupp.TabIndex = 7;
            // 
            // txtVillCode
            // 
            this.txtVillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillCode.Enabled = false;
            this.txtVillCode.Location = new System.Drawing.Point(108, 37);
            this.txtVillCode.MaxLength = 5;
            this.txtVillCode.Name = "txtVillCode";
            this.san_form1.Setrequiered(this.txtVillCode, false);
            this.san_form1.Setserial(this.txtVillCode, 0);
            this.txtVillCode.Size = new System.Drawing.Size(94, 23);
            this.txtVillCode.TabIndex = 2;
            // 
            // txtJoonaWt
            // 
            this.txtJoonaWt.BackColor = System.Drawing.Color.White;
            this.txtJoonaWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJoonaWt.Enabled = false;
            this.txtJoonaWt.Location = new System.Drawing.Point(108, 187);
            this.txtJoonaWt.MaxLength = 5;
            this.txtJoonaWt.Name = "txtJoonaWt";
            this.san_form1.Setrequiered(this.txtJoonaWt, false);
            this.san_form1.Setserial(this.txtJoonaWt, 0);
            this.txtJoonaWt.Size = new System.Drawing.Size(94, 23);
            this.txtJoonaWt.TabIndex = 14;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Controls.Add(this.label14);
            this.p_main.Location = new System.Drawing.Point(118, 72);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(828, 510);
            this.p_main.TabIndex = 4;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox3);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 32);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(822, 475);
            this.panel2.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btnExit);
            this.groupBox3.Controls.Add(this.groupBox1);
            this.groupBox3.Controls.Add(this.btnList);
            this.groupBox3.Controls.Add(this.btnProceed);
            this.groupBox3.Controls.Add(this.groupBox2);
            this.groupBox3.Location = new System.Drawing.Point(175, 13);
            this.groupBox3.Name = "groupBox3";
            this.san_form1.Setrequiered(this.groupBox3, false);
            this.san_form1.Setserial(this.groupBox3, 0);
            this.groupBox3.Size = new System.Drawing.Size(448, 368);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(308, 322);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(78, 38);
            this.btnExit.TabIndex = 4;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "&Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.mtbDate);
            this.groupBox1.Controls.Add(this.txtClerkCode);
            this.groupBox1.Controls.Add(this.txtClerkName);
            this.groupBox1.Controls.Add(this.txtShift);
            this.groupBox1.Controls.Add(this.txtCenterCode);
            this.groupBox1.Controls.Add(this.txtCenterName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(24, 9);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(416, 68);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // mtbDate
            // 
            this.mtbDate.BackColor = System.Drawing.Color.White;
            this.mtbDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mtbDate.Location = new System.Drawing.Point(297, 13);
            this.mtbDate.Mask = "00/00/0000";
            this.mtbDate.Name = "mtbDate";
            this.san_form1.Setrequiered(this.mtbDate, false);
            this.san_form1.Setserial(this.mtbDate, 0);
            this.mtbDate.Size = new System.Drawing.Size(98, 23);
            this.mtbDate.TabIndex = 2;
            this.mtbDate.ValidatingType = typeof(System.DateTime);
            this.mtbDate.Leave += new System.EventHandler(this.mtbDate_Leave);
            // 
            // txtClerkName
            // 
            this.txtClerkName.BackColor = System.Drawing.Color.White;
            this.txtClerkName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtClerkName.Enabled = false;
            this.txtClerkName.Location = new System.Drawing.Point(297, 38);
            this.txtClerkName.Name = "txtClerkName";
            this.san_form1.Setrequiered(this.txtClerkName, false);
            this.san_form1.Setserial(this.txtClerkName, 0);
            this.txtClerkName.Size = new System.Drawing.Size(98, 23);
            this.txtClerkName.TabIndex = 6;
            // 
            // txtShift
            // 
            this.txtShift.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtShift.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtShift.Location = new System.Drawing.Point(108, 38);
            this.txtShift.MaxLength = 1;
            this.txtShift.Name = "txtShift";
            this.san_form1.Setrequiered(this.txtShift, false);
            this.san_form1.Setserial(this.txtShift, 0);
            this.txtShift.Size = new System.Drawing.Size(37, 23);
            this.txtShift.TabIndex = 3;
            this.txtShift.Text = "A";
            // 
            // txtCenterName
            // 
            this.txtCenterName.BackColor = System.Drawing.Color.White;
            this.txtCenterName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterName.Enabled = false;
            this.txtCenterName.Location = new System.Drawing.Point(147, 13);
            this.txtCenterName.Name = "txtCenterName";
            this.san_form1.Setrequiered(this.txtCenterName, false);
            this.san_form1.Setserial(this.txtCenterName, 0);
            this.txtCenterName.Size = new System.Drawing.Size(101, 23);
            this.txtCenterName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(71, 42);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(38, 15);
            this.label2.TabIndex = 4;
            this.label2.Text = "Shift :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(57, 17);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(52, 15);
            this.label18.TabIndex = 14;
            this.label18.Text = "Centre :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(157, 42);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(83, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Centre Clerk :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(258, 17);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(40, 15);
            this.label4.TabIndex = 2;
            this.label4.Text = "Date :";
            // 
            // btnList
            // 
            this.btnList.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnList.Image = ((System.Drawing.Image)(resources.GetObject("btnList.Image")));
            this.btnList.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnList.Location = new System.Drawing.Point(171, 322);
            this.btnList.Name = "btnList";
            this.btnList.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnList, false);
            this.san_form1.Setserial(this.btnList, 0);
            this.btnList.Size = new System.Drawing.Size(104, 38);
            this.btnList.TabIndex = 3;
            this.btnList.Text = "&Summary";
            this.btnList.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnList.UseVisualStyleBackColor = true;
            this.btnList.Click += new System.EventHandler(this.btnList_Click);
            // 
            // btnProceed
            // 
            this.btnProceed.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProceed.Image = ((System.Drawing.Image)(resources.GetObject("btnProceed.Image")));
            this.btnProceed.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProceed.Location = new System.Drawing.Point(49, 322);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnProceed, false);
            this.san_form1.Setserial(this.btnProceed, 0);
            this.btnProceed.Size = new System.Drawing.Size(78, 38);
            this.btnProceed.TabIndex = 2;
            this.btnProceed.Text = "&Save";
            this.btnProceed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProceed.UseVisualStyleBackColor = true;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lblCaneType);
            this.groupBox2.Controls.Add(this.txtVarietyCode);
            this.groupBox2.Controls.Add(this.txtVarietyName);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.cbCateg);
            this.groupBox2.Controls.Add(this.txtPurchyAmount);
            this.groupBox2.Controls.Add(this.txtFinalWt);
            this.groupBox2.Controls.Add(this.txtJoonaWt);
            this.groupBox2.Controls.Add(this.txtMillPurchyNo);
            this.groupBox2.Controls.Add(this.txtTareWt);
            this.groupBox2.Controls.Add(this.txtGrossWt);
            this.groupBox2.Controls.Add(this.txtModeOfSupp);
            this.groupBox2.Controls.Add(this.txtSuppName);
            this.groupBox2.Controls.Add(this.txtSoHo);
            this.groupBox2.Controls.Add(this.txtGrowerCode);
            this.groupBox2.Controls.Add(this.txtGrowerName);
            this.groupBox2.Controls.Add(this.txtVillCode);
            this.groupBox2.Controls.Add(this.txtVillName);
            this.groupBox2.Controls.Add(this.txtIndentNo);
            this.groupBox2.Controls.Add(this.label22);
            this.groupBox2.Controls.Add(this.label19);
            this.groupBox2.Controls.Add(this.label17);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label20);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(24, 70);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(416, 246);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // txtVarietyName
            // 
            this.txtVarietyName.BackColor = System.Drawing.Color.White;
            this.txtVarietyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyName.Enabled = false;
            this.txtVarietyName.Location = new System.Drawing.Point(323, 137);
            this.txtVarietyName.Name = "txtVarietyName";
            this.san_form1.Setrequiered(this.txtVarietyName, false);
            this.san_form1.Setserial(this.txtVarietyName, 0);
            this.txtVarietyName.Size = new System.Drawing.Size(72, 23);
            this.txtVarietyName.TabIndex = 11;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(233, 141);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(53, 15);
            this.label10.TabIndex = 57;
            this.label10.Text = "Variety :";
            // 
            // cbCateg
            // 
            this.cbCateg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCateg.FormattingEnabled = true;
            this.cbCateg.Location = new System.Drawing.Point(108, 137);
            this.cbCateg.Name = "cbCateg";
            this.san_form1.Setrequiered(this.cbCateg, false);
            this.san_form1.Setserial(this.cbCateg, 0);
            this.cbCateg.Size = new System.Drawing.Size(95, 23);
            this.cbCateg.TabIndex = 9;
            this.cbCateg.SelectedIndexChanged += new System.EventHandler(this.cbCateg_SelectedIndexChanged);
            // 
            // txtSuppName
            // 
            this.txtSuppName.BackColor = System.Drawing.Color.White;
            this.txtSuppName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuppName.Enabled = false;
            this.txtSuppName.Location = new System.Drawing.Point(204, 112);
            this.txtSuppName.Name = "txtSuppName";
            this.san_form1.Setrequiered(this.txtSuppName, false);
            this.san_form1.Setserial(this.txtSuppName, 0);
            this.txtSuppName.Size = new System.Drawing.Size(191, 23);
            this.txtSuppName.TabIndex = 8;
            // 
            // txtSoHo
            // 
            this.txtSoHo.BackColor = System.Drawing.Color.White;
            this.txtSoHo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoHo.Enabled = false;
            this.txtSoHo.Location = new System.Drawing.Point(108, 87);
            this.txtSoHo.Name = "txtSoHo";
            this.san_form1.Setrequiered(this.txtSoHo, false);
            this.san_form1.Setserial(this.txtSoHo, 0);
            this.txtSoHo.Size = new System.Drawing.Size(287, 23);
            this.txtSoHo.TabIndex = 6;
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BackColor = System.Drawing.Color.White;
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Location = new System.Drawing.Point(204, 62);
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(191, 23);
            this.txtGrowerName.TabIndex = 5;
            // 
            // txtVillName
            // 
            this.txtVillName.BackColor = System.Drawing.Color.White;
            this.txtVillName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillName.Enabled = false;
            this.txtVillName.Location = new System.Drawing.Point(204, 37);
            this.txtVillName.Name = "txtVillName";
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(191, 23);
            this.txtVillName.TabIndex = 3;
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(226, 16);
            this.label22.Name = "label22";
            this.san_form1.Setrequiered(this.label22, false);
            this.san_form1.Setserial(this.label22, 0);
            this.label22.Size = new System.Drawing.Size(72, 15);
            this.label22.TabIndex = 14;
            this.label22.Text = "Indent No. :";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(208, 191);
            this.label19.Name = "label19";
            this.san_form1.Setrequiered(this.label19, false);
            this.san_form1.Setserial(this.label19, 0);
            this.label19.Size = new System.Drawing.Size(78, 15);
            this.label19.TabIndex = 52;
            this.label19.Text = "Net Weight :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(13, 16);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(96, 15);
            this.label17.TabIndex = 48;
            this.label17.Text = "Mill Purchy No. :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(22, 166);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(87, 15);
            this.label13.TabIndex = 38;
            this.label13.Text = "Gross Weight :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(10, 116);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(99, 15);
            this.label12.TabIndex = 35;
            this.label12.Text = "Mode of Supply :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(16, 141);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(93, 15);
            this.label11.TabIndex = 32;
            this.label11.Text = "Cane Category :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(52, 91);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(57, 15);
            this.label8.TabIndex = 30;
            this.label8.Text = "S/o,H/o :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(22, 66);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(87, 15);
            this.label7.TabIndex = 28;
            this.label7.Text = "Grower Code :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(28, 41);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(81, 15);
            this.label9.TabIndex = 25;
            this.label9.Text = "Village Code :";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(31, 216);
            this.label20.Name = "label20";
            this.san_form1.Setrequiered(this.label20, false);
            this.san_form1.Setserial(this.label20, 0);
            this.label20.Size = new System.Drawing.Size(78, 15);
            this.label20.TabIndex = 54;
            this.label20.Text = "Purchy Amt :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 191);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(88, 15);
            this.label5.TabIndex = 50;
            this.label5.Text = "Joona Weight :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(226, 166);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(60, 15);
            this.label6.TabIndex = 46;
            this.label6.Text = "Tare Wt. :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(325, 1);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(153, 26);
            this.label14.TabIndex = 29;
            this.label14.Text = "Centre Purchase";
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
            columns1.column_name = "U_Code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "u_name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtClerkCode;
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
            tables1.table_name = "Users";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            where1.alias_name = null;
            where1.candition = sql_san.where.where_condition.no;
            where1.col_variable = null;
            where1.column_name = "u_centre_login";
            where1.control_data = null;
            where1.data_from = sql_san.where.da_from.Text;
            where1.dgv_column = 0;
            where1.dgv_row = 0;
            where1.is_date_time = false;
            where1.Text = "1";
            where1.wdgv = null;
            helpwork1.whercandi = new sql_san.where[] {
        where1};
            helpwork2.Click_On_Control = null;
            helpwork2.col_text = null;
            helpwork2.column_index = 0;
            columns3.alias_name = null;
            columns3.column_as = null;
            columns3.column_name = "vr_code";
            columns4.alias_name = null;
            columns4.column_as = null;
            columns4.column_name = "vr_name";
            helpwork2.columns = new sql_san.columns[] {
        columns3,
        columns4};
            helpwork2.current_control = this.txtVarietyCode;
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
            tables2.table_name = "Variety";
            helpwork2.table_name = new sql_san.tables[] {
        tables2};
            where2.alias_name = null;
            where2.candition = sql_san.where.where_condition.no;
            where2.col_variable = null;
            where2.column_name = "vr_Cane_Type";
            where2.control_data = this.lblCaneType;
            where2.data_from = sql_san.where.da_from.Control;
            where2.dgv_column = 0;
            where2.dgv_row = 0;
            where2.is_date_time = false;
            where2.Text = null;
            where2.wdgv = null;
            helpwork2.whercandi = new sql_san.where[] {
        where2};
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1,
        helpwork2};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtCenterCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtClerkCode;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtMillPurchyNo;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtIndentNo;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtGrowerCode;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            numberfields6.num_control = this.txtGrossWt;
            numberfields6.num_type = sql_san.san_form.numbertype.money;
            numberfields7.num_control = this.txtTareWt;
            numberfields7.num_type = sql_san.san_form.numbertype.money;
            numberfields8.num_control = this.txtFinalWt;
            numberfields8.num_type = sql_san.san_form.numbertype.money;
            numberfields9.num_control = this.txtPurchyAmount;
            numberfields9.num_type = sql_san.san_form.numbertype.money;
            numberfields10.num_control = this.txtModeOfSupp;
            numberfields10.num_type = sql_san.san_form.numbertype.number;
            numberfields11.num_control = this.txtVillCode;
            numberfields11.num_type = sql_san.san_form.numbertype.number;
            numberfields12.num_control = this.txtJoonaWt;
            numberfields12.num_type = sql_san.san_form.numbertype.money;
            numberfields13.num_control = this.txtVarietyCode;
            numberfields13.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4,
        numberfields5,
        numberfields6,
        numberfields7,
        numberfields8,
        numberfields9,
        numberfields10,
        numberfields11,
        numberfields12,
        numberfields13};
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
            // CentrePurchase
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1013, 661);
            this.Controls.Add(this.p_main);
            this.Name = "CentrePurchase";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "CentrePurchase";
            this.Load += new System.EventHandler(this.CentrePurchase_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox3;
        private Delete btnExit;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtClerkCode;
        private System.Windows.Forms.TextBox txtClerkName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtShift;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCenterCode;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtCenterName;
        private Savebtn btnProceed;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtPurchyAmount;
        private System.Windows.Forms.TextBox txtFinalWt;
        private System.Windows.Forms.TextBox txtJoonaWt;
        private System.Windows.Forms.TextBox txtMillPurchyNo;
        private System.Windows.Forms.TextBox txtTareWt;
        private System.Windows.Forms.TextBox txtGrossWt;
        private System.Windows.Forms.TextBox txtModeOfSupp;
        private System.Windows.Forms.TextBox txtSuppName;
        private System.Windows.Forms.TextBox txtSoHo;
        private System.Windows.Forms.TextBox txtGrowerCode;
        private System.Windows.Forms.TextBox txtGrowerName;
        private System.Windows.Forms.TextBox txtVillCode;
        private System.Windows.Forms.TextBox txtVillName;
        private System.Windows.Forms.TextBox txtIndentNo;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.MaskedTextBox mtbDate;
        private System.Windows.Forms.ComboBox cbCateg;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.TextBox txtVarietyCode;
        private System.Windows.Forms.TextBox txtVarietyName;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label lblCaneType;
        private Savebtn btnList;
    }
}