namespace CaneDevelopment.Weighments
{
    partial class PressmudSpecial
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
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            this.txtVill = new System.Windows.Forms.TextBox();
            this.txtGroCode = new System.Windows.Forms.TextBox();
            this.txtBookQty = new System.Windows.Forms.TextBox();
            this.txtAppByCode = new System.Windows.Forms.TextBox();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.p_main1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.txtIfsc = new System.Windows.Forms.TextBox();
            this.txtGroFather = new System.Windows.Forms.TextBox();
            this.txtBankName = new System.Windows.Forms.TextBox();
            this.txtAppByName = new System.Windows.Forms.TextBox();
            this.txtGroName = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtGrowerMobile = new System.Windows.Forms.TextBox();
            this.txtSoc = new System.Windows.Forms.TextBox();
            this.txtAdharno = new System.Windows.Forms.TextBox();
            this.txtSurveyArea = new System.Windows.Forms.TextBox();
            this.txtCla = new System.Windows.Forms.TextBox();
            this.txtSuplly = new System.Windows.Forms.TextBox();
            this.txtBQuota = new System.Windows.Forms.TextBox();
            this.txtBankAccount = new System.Windows.Forms.TextBox();
            this.txtBankCode = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.label11 = new System.Windows.Forms.Label();
            this.p_main1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtVill
            // 
            this.txtVill.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtVill.Location = new System.Drawing.Point(62, 20);
            this.txtVill.MaxLength = 6;
            this.txtVill.Name = "txtVill";
            this.san_form1.Setrequiered(this.txtVill, false);
            this.san_form1.Setserial(this.txtVill, 0);
            this.txtVill.Size = new System.Drawing.Size(64, 23);
            this.txtVill.TabIndex = 0;
            this.txtVill.TextChanged += new System.EventHandler(this.txtVill_TextChanged);
            this.txtVill.DoubleClick += new System.EventHandler(this.txtVill_DoubleClick);
            this.txtVill.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVill_KeyDown);
            this.txtVill.Leave += new System.EventHandler(this.txtVill_Leave);
            // 
            // txtGroCode
            // 
            this.txtGroCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtGroCode.Location = new System.Drawing.Point(62, 46);
            this.txtGroCode.MaxLength = 6;
            this.txtGroCode.Name = "txtGroCode";
            this.san_form1.Setrequiered(this.txtGroCode, false);
            this.san_form1.Setserial(this.txtGroCode, 0);
            this.txtGroCode.Size = new System.Drawing.Size(64, 23);
            this.txtGroCode.TabIndex = 4;
            this.txtGroCode.TextChanged += new System.EventHandler(this.txtGroCode_TextChanged);
            this.txtGroCode.DoubleClick += new System.EventHandler(this.txtGroCode_DoubleClick);
            this.txtGroCode.Enter += new System.EventHandler(this.txtGroCode_Enter);
            this.txtGroCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGroCode_KeyDown);
            this.txtGroCode.Leave += new System.EventHandler(this.txtGroCode_Leave);
            // 
            // txtBookQty
            // 
            this.txtBookQty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtBookQty.Location = new System.Drawing.Point(62, 129);
            this.txtBookQty.MaxLength = 5;
            this.txtBookQty.Name = "txtBookQty";
            this.san_form1.Setrequiered(this.txtBookQty, false);
            this.san_form1.Setserial(this.txtBookQty, 0);
            this.txtBookQty.Size = new System.Drawing.Size(79, 23);
            this.txtBookQty.TabIndex = 16;
            // 
            // txtAppByCode
            // 
            this.txtAppByCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtAppByCode.Location = new System.Drawing.Point(220, 129);
            this.txtAppByCode.MaxLength = 6;
            this.txtAppByCode.Name = "txtAppByCode";
            this.san_form1.Setrequiered(this.txtAppByCode, false);
            this.san_form1.Setserial(this.txtAppByCode, 0);
            this.txtAppByCode.Size = new System.Drawing.Size(74, 23);
            this.txtAppByCode.TabIndex = 17;
            this.txtAppByCode.TextChanged += new System.EventHandler(this.txtAppByCode_TextChanged);
            this.txtAppByCode.DoubleClick += new System.EventHandler(this.txtAppByCode_DoubleClick);
            this.txtAppByCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAppByCode_KeyDown);
            this.txtAppByCode.Leave += new System.EventHandler(this.txtAppByCode_Leave);
            // 
            // txtVillName
            // 
            this.txtVillName.BackColor = System.Drawing.Color.White;
            this.txtVillName.Location = new System.Drawing.Point(129, 20);
            this.txtVillName.MaxLength = 100;
            this.txtVillName.Name = "txtVillName";
            this.txtVillName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(185, 23);
            this.txtVillName.TabIndex = 1;
            this.txtVillName.TabStop = false;
            // 
            // p_main1
            // 
            this.p_main1.BackColor = System.Drawing.Color.Black;
            this.p_main1.Controls.Add(this.panel2);
            this.p_main1.Location = new System.Drawing.Point(6, 34);
            this.p_main1.Name = "p_main1";
            this.san_form1.Setrequiered(this.p_main1, false);
            this.san_form1.Setserial(this.p_main1, 0);
            this.p_main1.Size = new System.Drawing.Size(781, 404);
            this.p_main1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.gv_dispaly);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(774, 395);
            this.panel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.txtIfsc);
            this.groupBox1.Controls.Add(this.txtGroFather);
            this.groupBox1.Controls.Add(this.txtBankName);
            this.groupBox1.Controls.Add(this.txtAppByName);
            this.groupBox1.Controls.Add(this.txtGroName);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.txtVillName);
            this.groupBox1.Controls.Add(this.txtGrowerMobile);
            this.groupBox1.Controls.Add(this.txtSoc);
            this.groupBox1.Controls.Add(this.txtAdharno);
            this.groupBox1.Controls.Add(this.txtSurveyArea);
            this.groupBox1.Controls.Add(this.txtCla);
            this.groupBox1.Controls.Add(this.txtSuplly);
            this.groupBox1.Controls.Add(this.txtBookQty);
            this.groupBox1.Controls.Add(this.txtBQuota);
            this.groupBox1.Controls.Add(this.txtBankAccount);
            this.groupBox1.Controls.Add(this.txtAppByCode);
            this.groupBox1.Controls.Add(this.txtBankCode);
            this.groupBox1.Controls.Add(this.txtGroCode);
            this.groupBox1.Controls.Add(this.txtVill);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Location = new System.Drawing.Point(4, 3);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(763, 215);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PRESS MUD SPECIAL";
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(276, 171);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 22;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            this.dateTimePicker1.Enabled = false;
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(640, 20);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.san_form1.Setrequiered(this.dateTimePicker1, false);
            this.san_form1.Setserial(this.dateTimePicker1, 0);
            this.dateTimePicker1.Size = new System.Drawing.Size(108, 23);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(317, 77);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(64, 15);
            this.label9.TabIndex = 39;
            this.label9.Text = "IFSC Code:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(579, 50);
            this.label21.Name = "label21";
            this.san_form1.Setrequiered(this.label21, false);
            this.san_form1.Setserial(this.label21, 0);
            this.label21.Size = new System.Drawing.Size(55, 15);
            this.label21.TabIndex = 39;
            this.label21.Text = "MobNo :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(328, 24);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(53, 15);
            this.label4.TabIndex = 39;
            this.label4.Text = "Society :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(158, 133);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(52, 15);
            this.label6.TabIndex = 39;
            this.label6.Text = "App.By :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(254, 104);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(78, 15);
            this.label10.TabIndex = 39;
            this.label10.Text = "Aadhaar No :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(6, 133);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(54, 15);
            this.label18.TabIndex = 39;
            this.label18.Text = "Qty (Q) :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(490, 133);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(70, 15);
            this.label3.TabIndex = 39;
            this.label3.Text = "Survey (H) :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(623, 104);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(67, 15);
            this.label14.TabIndex = 39;
            this.label14.Text = "Supply(Q) :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(562, 77);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(72, 15);
            this.label13.TabIndex = 39;
            this.label13.Text = "BQuota(Q) :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(2, 104);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(58, 15);
            this.label2.TabIndex = 39;
            this.label2.Text = "Account :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(20, 77);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(40, 15);
            this.label8.TabIndex = 39;
            this.label8.Text = "Bank :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(4, 50);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(56, 15);
            this.label7.TabIndex = 39;
            this.label7.Text = "Grower :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(13, 24);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(47, 15);
            this.label5.TabIndex = 39;
            this.label5.Text = "Village:";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(62, 171);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(13, 0, 13, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 20;
            this.btnSave.Text = "&Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Image = global::CaneDevelopment.Properties.Resources.new_small;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(169, 171);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button3, false);
            this.san_form1.Setserial(this.button3, 0);
            this.button3.Size = new System.Drawing.Size(90, 32);
            this.button3.TabIndex = 21;
            this.button3.Text = "NEW";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtIfsc
            // 
            this.txtIfsc.BackColor = System.Drawing.Color.White;
            this.txtIfsc.Location = new System.Drawing.Point(388, 73);
            this.txtIfsc.MaxLength = 100;
            this.txtIfsc.Name = "txtIfsc";
            this.txtIfsc.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtIfsc, false);
            this.san_form1.Setserial(this.txtIfsc, 0);
            this.txtIfsc.Size = new System.Drawing.Size(172, 23);
            this.txtIfsc.TabIndex = 10;
            this.txtIfsc.TabStop = false;
            // 
            // txtGroFather
            // 
            this.txtGroFather.BackColor = System.Drawing.Color.White;
            this.txtGroFather.Location = new System.Drawing.Point(388, 46);
            this.txtGroFather.MaxLength = 100;
            this.txtGroFather.Name = "txtGroFather";
            this.txtGroFather.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGroFather, false);
            this.san_form1.Setserial(this.txtGroFather, 0);
            this.txtGroFather.Size = new System.Drawing.Size(172, 23);
            this.txtGroFather.TabIndex = 6;
            this.txtGroFather.TabStop = false;
            // 
            // txtBankName
            // 
            this.txtBankName.BackColor = System.Drawing.Color.White;
            this.txtBankName.Location = new System.Drawing.Point(129, 73);
            this.txtBankName.MaxLength = 100;
            this.txtBankName.Name = "txtBankName";
            this.txtBankName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBankName, false);
            this.san_form1.Setserial(this.txtBankName, 0);
            this.txtBankName.Size = new System.Drawing.Size(185, 23);
            this.txtBankName.TabIndex = 9;
            this.txtBankName.TabStop = false;
            // 
            // txtAppByName
            // 
            this.txtAppByName.BackColor = System.Drawing.Color.White;
            this.txtAppByName.Location = new System.Drawing.Point(297, 129);
            this.txtAppByName.MaxLength = 100;
            this.txtAppByName.Name = "txtAppByName";
            this.txtAppByName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtAppByName, false);
            this.san_form1.Setserial(this.txtAppByName, 0);
            this.txtAppByName.Size = new System.Drawing.Size(175, 23);
            this.txtAppByName.TabIndex = 18;
            this.txtAppByName.TabStop = false;
            // 
            // txtGroName
            // 
            this.txtGroName.BackColor = System.Drawing.Color.White;
            this.txtGroName.Location = new System.Drawing.Point(129, 46);
            this.txtGroName.MaxLength = 100;
            this.txtGroName.Name = "txtGroName";
            this.txtGroName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGroName, false);
            this.san_form1.Setserial(this.txtGroName, 0);
            this.txtGroName.Size = new System.Drawing.Size(185, 23);
            this.txtGroName.TabIndex = 5;
            this.txtGroName.TabStop = false;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(594, 24);
            this.label20.Name = "label20";
            this.san_form1.Setrequiered(this.label20, false);
            this.san_form1.Setserial(this.label20, 0);
            this.label20.Size = new System.Drawing.Size(40, 15);
            this.label20.TabIndex = 9;
            this.label20.Text = "Date :";
            // 
            // txtGrowerMobile
            // 
            this.txtGrowerMobile.BackColor = System.Drawing.Color.White;
            this.txtGrowerMobile.Location = new System.Drawing.Point(640, 46);
            this.txtGrowerMobile.MaxLength = 10;
            this.txtGrowerMobile.Name = "txtGrowerMobile";
            this.txtGrowerMobile.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGrowerMobile, false);
            this.san_form1.Setserial(this.txtGrowerMobile, 0);
            this.txtGrowerMobile.Size = new System.Drawing.Size(108, 23);
            this.txtGrowerMobile.TabIndex = 7;
            this.txtGrowerMobile.TabStop = false;
            // 
            // txtSoc
            // 
            this.txtSoc.BackColor = System.Drawing.Color.White;
            this.txtSoc.Location = new System.Drawing.Point(388, 20);
            this.txtSoc.MaxLength = 10;
            this.txtSoc.Name = "txtSoc";
            this.txtSoc.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtSoc, false);
            this.san_form1.Setserial(this.txtSoc, 0);
            this.txtSoc.Size = new System.Drawing.Size(172, 23);
            this.txtSoc.TabIndex = 2;
            this.txtSoc.TabStop = false;
            // 
            // txtAdharno
            // 
            this.txtAdharno.BackColor = System.Drawing.Color.White;
            this.txtAdharno.Location = new System.Drawing.Point(339, 100);
            this.txtAdharno.MaxLength = 10;
            this.txtAdharno.Name = "txtAdharno";
            this.txtAdharno.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtAdharno, false);
            this.san_form1.Setserial(this.txtAdharno, 0);
            this.txtAdharno.Size = new System.Drawing.Size(133, 23);
            this.txtAdharno.TabIndex = 13;
            this.txtAdharno.TabStop = false;
            // 
            // txtSurveyArea
            // 
            this.txtSurveyArea.BackColor = System.Drawing.Color.White;
            this.txtSurveyArea.Location = new System.Drawing.Point(564, 129);
            this.txtSurveyArea.MaxLength = 10;
            this.txtSurveyArea.Name = "txtSurveyArea";
            this.txtSurveyArea.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtSurveyArea, false);
            this.san_form1.Setserial(this.txtSurveyArea, 0);
            this.txtSurveyArea.Size = new System.Drawing.Size(57, 23);
            this.txtSurveyArea.TabIndex = 19;
            this.txtSurveyArea.TabStop = false;
            // 
            // txtCla
            // 
            this.txtCla.BackColor = System.Drawing.Color.White;
            this.txtCla.Location = new System.Drawing.Point(564, 100);
            this.txtCla.MaxLength = 10;
            this.txtCla.Name = "txtCla";
            this.txtCla.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCla, false);
            this.san_form1.Setserial(this.txtCla, 0);
            this.txtCla.Size = new System.Drawing.Size(57, 23);
            this.txtCla.TabIndex = 14;
            this.txtCla.TabStop = false;
            // 
            // txtSuplly
            // 
            this.txtSuplly.BackColor = System.Drawing.Color.White;
            this.txtSuplly.Location = new System.Drawing.Point(696, 100);
            this.txtSuplly.MaxLength = 10;
            this.txtSuplly.Name = "txtSuplly";
            this.txtSuplly.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtSuplly, false);
            this.san_form1.Setserial(this.txtSuplly, 0);
            this.txtSuplly.Size = new System.Drawing.Size(51, 23);
            this.txtSuplly.TabIndex = 15;
            this.txtSuplly.TabStop = false;
            // 
            // txtBQuota
            // 
            this.txtBQuota.BackColor = System.Drawing.Color.White;
            this.txtBQuota.Location = new System.Drawing.Point(640, 73);
            this.txtBQuota.MaxLength = 10;
            this.txtBQuota.Name = "txtBQuota";
            this.txtBQuota.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBQuota, false);
            this.san_form1.Setserial(this.txtBQuota, 0);
            this.txtBQuota.Size = new System.Drawing.Size(107, 23);
            this.txtBQuota.TabIndex = 11;
            this.txtBQuota.TabStop = false;
            // 
            // txtBankAccount
            // 
            this.txtBankAccount.BackColor = System.Drawing.Color.White;
            this.txtBankAccount.Location = new System.Drawing.Point(62, 100);
            this.txtBankAccount.MaxLength = 10;
            this.txtBankAccount.Name = "txtBankAccount";
            this.txtBankAccount.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBankAccount, false);
            this.san_form1.Setserial(this.txtBankAccount, 0);
            this.txtBankAccount.Size = new System.Drawing.Size(146, 23);
            this.txtBankAccount.TabIndex = 12;
            this.txtBankAccount.TabStop = false;
            // 
            // txtBankCode
            // 
            this.txtBankCode.BackColor = System.Drawing.Color.White;
            this.txtBankCode.Location = new System.Drawing.Point(62, 73);
            this.txtBankCode.MaxLength = 10;
            this.txtBankCode.Name = "txtBankCode";
            this.txtBankCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBankCode, false);
            this.san_form1.Setserial(this.txtBankCode, 0);
            this.txtBankCode.Size = new System.Drawing.Size(64, 23);
            this.txtBankCode.TabIndex = 8;
            this.txtBankCode.TabStop = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(479, 104);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(81, 15);
            this.label15.TabIndex = 39;
            this.label15.Text = "Cult.Land(H) :";
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToAddRows = false;
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(4, 227);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(763, 163);
            this.gv_dispaly.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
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
            numberfields1.num_control = this.txtVill;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtGroCode;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtBookQty;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtAppByCode;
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
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(331, 50);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(50, 15);
            this.label11.TabIndex = 39;
            this.label11.Text = "Father :";
            // 
            // PressmudSpecial
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(968, 666);
            this.Controls.Add(this.p_main1);
            this.Name = "PressmudSpecial";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "PRESS MUD SPECIAL";
            this.Load += new System.EventHandler(this.ParameterSetting_Load);
            this.Controls.SetChildIndex(this.p_main1, 0);
            this.p_main1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView gv_dispaly;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private sql_san.san_form san_form1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtVillName;
        private System.Windows.Forms.TextBox txtVill;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtIfsc;
        private System.Windows.Forms.TextBox txtGroFather;
        private System.Windows.Forms.TextBox txtBankName;
        private System.Windows.Forms.TextBox txtGroName;
        private System.Windows.Forms.TextBox txtBankCode;
        private System.Windows.Forms.TextBox txtGroCode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSoc;
        private System.Windows.Forms.TextBox txtAdharno;
        private System.Windows.Forms.TextBox txtCla;
        private System.Windows.Forms.TextBox txtSuplly;
        private System.Windows.Forms.TextBox txtBookQty;
        private System.Windows.Forms.TextBox txtBQuota;
        private System.Windows.Forms.TextBox txtBankAccount;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSurveyArea;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtGrowerMobile;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtAppByName;
        private System.Windows.Forms.TextBox txtAppByCode;
        private System.Windows.Forms.Label label11;
    }
}