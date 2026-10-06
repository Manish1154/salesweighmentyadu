namespace CaneDevelopment.Weighments
{
    partial class Pressmud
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
            this.txtMobile = new System.Windows.Forms.TextBox();
            this.txtBookQty = new System.Windows.Forms.TextBox();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.p_main1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CmbTokenType = new System.Windows.Forms.ComboBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.dtpDelvDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.txtIfsc = new System.Windows.Forms.TextBox();
            this.txtGroFather = new System.Windows.Forms.TextBox();
            this.txtBankName = new System.Windows.Forms.TextBox();
            this.txtGroName = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtGrowerMobile = new System.Windows.Forms.TextBox();
            this.txtQueQty = new System.Windows.Forms.TextBox();
            this.txtAvailQty = new System.Windows.Forms.TextBox();
            this.txtMaxQty = new System.Windows.Forms.TextBox();
            this.txtSoc = new System.Windows.Forms.TextBox();
            this.txtAdharno = new System.Windows.Forms.TextBox();
            this.txtSurveyArea = new System.Windows.Forms.TextBox();
            this.txtCla = new System.Windows.Forms.TextBox();
            this.txtSuplly = new System.Windows.Forms.TextBox();
            this.txtLeftQty = new System.Windows.Forms.TextBox();
            this.txtBQuota = new System.Windows.Forms.TextBox();
            this.txtBankAccount = new System.Windows.Forms.TextBox();
            this.txtBankCode = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.lbldtValue7 = new System.Windows.Forms.Label();
            this.lbldt7 = new System.Windows.Forms.Label();
            this.lbldtValue6 = new System.Windows.Forms.Label();
            this.lbldt6 = new System.Windows.Forms.Label();
            this.lbldtValue5 = new System.Windows.Forms.Label();
            this.lbldt5 = new System.Windows.Forms.Label();
            this.lbldtValue4 = new System.Windows.Forms.Label();
            this.lbldt4 = new System.Windows.Forms.Label();
            this.lbldtValue3 = new System.Windows.Forms.Label();
            this.lbldt3 = new System.Windows.Forms.Label();
            this.lbldtValue2 = new System.Windows.Forms.Label();
            this.lbldt2 = new System.Windows.Forms.Label();
            this.lbldtValue1 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.lbldt1 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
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
            this.txtVill.Location = new System.Drawing.Point(65, 20);
            this.txtVill.MaxLength = 6;
            this.txtVill.Name = "txtVill";
            this.san_form1.Setrequiered(this.txtVill, false);
            this.san_form1.Setserial(this.txtVill, 0);
            this.txtVill.Size = new System.Drawing.Size(74, 23);
            this.txtVill.TabIndex = 0;
            this.txtVill.TextChanged += new System.EventHandler(this.txtVill_TextChanged);
            this.txtVill.DoubleClick += new System.EventHandler(this.txtVill_DoubleClick);
            this.txtVill.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVill_KeyDown);
            this.txtVill.Leave += new System.EventHandler(this.txtVill_Leave);
            // 
            // txtGroCode
            // 
            this.txtGroCode.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtGroCode.Location = new System.Drawing.Point(65, 46);
            this.txtGroCode.MaxLength = 6;
            this.txtGroCode.Name = "txtGroCode";
            this.san_form1.Setrequiered(this.txtGroCode, false);
            this.san_form1.Setserial(this.txtGroCode, 0);
            this.txtGroCode.Size = new System.Drawing.Size(74, 23);
            this.txtGroCode.TabIndex = 4;
            this.txtGroCode.TextChanged += new System.EventHandler(this.txtGroCode_TextChanged);
            this.txtGroCode.DoubleClick += new System.EventHandler(this.txtGroCode_DoubleClick);
            this.txtGroCode.Enter += new System.EventHandler(this.txtGroCode_Enter);
            this.txtGroCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtGroCode_KeyDown);
            this.txtGroCode.Leave += new System.EventHandler(this.txtGroCode_Leave);
            // 
            // txtMobile
            // 
            this.txtMobile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtMobile.Location = new System.Drawing.Point(65, 155);
            this.txtMobile.MaxLength = 10;
            this.txtMobile.Name = "txtMobile";
            this.san_form1.Setrequiered(this.txtMobile, false);
            this.san_form1.Setserial(this.txtMobile, 0);
            this.txtMobile.Size = new System.Drawing.Size(184, 23);
            this.txtMobile.TabIndex = 21;
            // 
            // txtBookQty
            // 
            this.txtBookQty.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtBookQty.Location = new System.Drawing.Point(559, 155);
            this.txtBookQty.MaxLength = 5;
            this.txtBookQty.Name = "txtBookQty";
            this.san_form1.Setrequiered(this.txtBookQty, false);
            this.san_form1.Setserial(this.txtBookQty, 0);
            this.txtBookQty.Size = new System.Drawing.Size(55, 23);
            this.txtBookQty.TabIndex = 23;
            this.txtBookQty.Leave += new System.EventHandler(this.txtBookQty_Leave);
            // 
            // txtVillName
            // 
            this.txtVillName.BackColor = System.Drawing.Color.White;
            this.txtVillName.Location = new System.Drawing.Point(140, 20);
            this.txtVillName.MaxLength = 100;
            this.txtVillName.Name = "txtVillName";
            this.txtVillName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(175, 23);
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
            this.p_main1.Size = new System.Drawing.Size(781, 534);
            this.p_main1.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.lblStatus);
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.gv_dispaly);
            this.panel2.Controls.Add(this.lbldtValue7);
            this.panel2.Controls.Add(this.lbldt7);
            this.panel2.Controls.Add(this.lbldtValue6);
            this.panel2.Controls.Add(this.lbldt6);
            this.panel2.Controls.Add(this.lbldtValue5);
            this.panel2.Controls.Add(this.lbldt5);
            this.panel2.Controls.Add(this.lbldtValue4);
            this.panel2.Controls.Add(this.lbldt4);
            this.panel2.Controls.Add(this.lbldtValue3);
            this.panel2.Controls.Add(this.lbldt3);
            this.panel2.Controls.Add(this.lbldtValue2);
            this.panel2.Controls.Add(this.lbldt2);
            this.panel2.Controls.Add(this.lbldtValue1);
            this.panel2.Controls.Add(this.label22);
            this.panel2.Controls.Add(this.lbldt1);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(774, 527);
            this.panel2.TabIndex = 0;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(8, 504);
            this.lblStatus.Name = "lblStatus";
            this.san_form1.Setrequiered(this.lblStatus, false);
            this.san_form1.Setserial(this.lblStatus, 0);
            this.lblStatus.Size = new System.Drawing.Size(289, 15);
            this.lblStatus.TabIndex = 40;
            this.lblStatus.Text = "Booking Status: OnDate:50/1500    Todate:80/5625\r\n";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.CmbTokenType);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.dateTimePicker1);
            this.groupBox1.Controls.Add(this.dtpDelvDate);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label21);
            this.groupBox1.Controls.Add(this.label17);
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label18);
            this.groupBox1.Controls.Add(this.label24);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.txtIfsc);
            this.groupBox1.Controls.Add(this.txtGroFather);
            this.groupBox1.Controls.Add(this.txtBankName);
            this.groupBox1.Controls.Add(this.txtGroName);
            this.groupBox1.Controls.Add(this.label20);
            this.groupBox1.Controls.Add(this.txtVillName);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtGrowerMobile);
            this.groupBox1.Controls.Add(this.txtQueQty);
            this.groupBox1.Controls.Add(this.txtAvailQty);
            this.groupBox1.Controls.Add(this.txtMaxQty);
            this.groupBox1.Controls.Add(this.txtSoc);
            this.groupBox1.Controls.Add(this.txtAdharno);
            this.groupBox1.Controls.Add(this.txtSurveyArea);
            this.groupBox1.Controls.Add(this.txtCla);
            this.groupBox1.Controls.Add(this.txtSuplly);
            this.groupBox1.Controls.Add(this.txtBookQty);
            this.groupBox1.Controls.Add(this.txtLeftQty);
            this.groupBox1.Controls.Add(this.txtMobile);
            this.groupBox1.Controls.Add(this.txtBQuota);
            this.groupBox1.Controls.Add(this.txtBankAccount);
            this.groupBox1.Controls.Add(this.txtBankCode);
            this.groupBox1.Controls.Add(this.txtGroCode);
            this.groupBox1.Controls.Add(this.txtVill);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.label19);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Location = new System.Drawing.Point(4, 3);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(763, 243);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "PRESS MUD TOKEN ISSUANCE ";
            // 
            // CmbTokenType
            // 
            this.CmbTokenType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CmbTokenType.FormattingEnabled = true;
            this.CmbTokenType.Items.AddRange(new object[] {
            "Normal",
            "FOC"});
            this.CmbTokenType.Location = new System.Drawing.Point(678, 155);
            this.CmbTokenType.Name = "CmbTokenType";
            this.san_form1.Setrequiered(this.CmbTokenType, false);
            this.san_form1.Setserial(this.CmbTokenType, 0);
            this.CmbTokenType.Size = new System.Drawing.Size(79, 23);
            this.CmbTokenType.TabIndex = 24;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(279, 195);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 27;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            this.dateTimePicker1.Enabled = false;
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(648, 20);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.san_form1.Setrequiered(this.dateTimePicker1, false);
            this.san_form1.Setserial(this.dateTimePicker1, 0);
            this.dateTimePicker1.Size = new System.Drawing.Size(109, 23);
            this.dateTimePicker1.TabIndex = 3;
            // 
            // dtpDelvDate
            // 
            this.dtpDelvDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDelvDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDelvDate.Location = new System.Drawing.Point(340, 155);
            this.dtpDelvDate.Name = "dtpDelvDate";
            this.san_form1.Setrequiered(this.dtpDelvDate, false);
            this.san_form1.Setserial(this.dtpDelvDate, 0);
            this.dtpDelvDate.Size = new System.Drawing.Size(105, 23);
            this.dtpDelvDate.TabIndex = 22;
            this.dtpDelvDate.ValueChanged += new System.EventHandler(this.dtpDelvDate_ValueChanged);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(318, 77);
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
            this.label21.Location = new System.Drawing.Point(583, 50);
            this.label21.Name = "label21";
            this.san_form1.Setrequiered(this.label21, false);
            this.san_form1.Setserial(this.label21, 0);
            this.label21.Size = new System.Drawing.Size(58, 15);
            this.label21.TabIndex = 39;
            this.label21.Text = "Mob.No :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(409, 132);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(111, 15);
            this.label17.TabIndex = 39;
            this.label17.Text = "In Que Qty/Token :";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(271, 132);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(63, 15);
            this.label16.TabIndex = 39;
            this.label16.Text = "Avail Qty :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(131, 132);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(60, 15);
            this.label12.TabIndex = 39;
            this.label12.Text = "Max Qty :";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(329, 50);
            this.label23.Name = "label23";
            this.san_form1.Setrequiered(this.label23, false);
            this.san_form1.Setserial(this.label23, 0);
            this.label23.Size = new System.Drawing.Size(50, 15);
            this.label23.TabIndex = 39;
            this.label23.Text = "Father :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(329, 24);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(53, 15);
            this.label4.TabIndex = 39;
            this.label4.Text = "Society :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(256, 104);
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
            this.label18.Location = new System.Drawing.Point(463, 159);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(84, 15);
            this.label18.TabIndex = 39;
            this.label18.Text = "Book Qty (Q) :";
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(619, 159);
            this.label24.Name = "label24";
            this.san_form1.Setrequiered(this.label24, false);
            this.san_form1.Setserial(this.label24, 0);
            this.label24.Size = new System.Drawing.Size(58, 15);
            this.label24.TabIndex = 39;
            this.label24.Text = "TokType :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(621, 132);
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
            this.label14.Location = new System.Drawing.Point(624, 104);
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
            this.label13.Location = new System.Drawing.Point(569, 77);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(72, 15);
            this.label13.TabIndex = 39;
            this.label13.Text = "BQuota(Q) :";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(65, 195);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(13, 0, 13, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 25;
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
            this.button3.Location = new System.Drawing.Point(172, 195);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button3, false);
            this.san_form1.Setserial(this.button3, 0);
            this.button3.Size = new System.Drawing.Size(90, 32);
            this.button3.TabIndex = 26;
            this.button3.Text = "NEW";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtIfsc
            // 
            this.txtIfsc.BackColor = System.Drawing.Color.White;
            this.txtIfsc.Location = new System.Drawing.Point(389, 73);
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
            this.txtGroFather.Location = new System.Drawing.Point(389, 46);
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
            this.txtBankName.Location = new System.Drawing.Point(140, 73);
            this.txtBankName.MaxLength = 100;
            this.txtBankName.Name = "txtBankName";
            this.txtBankName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBankName, false);
            this.san_form1.Setserial(this.txtBankName, 0);
            this.txtBankName.Size = new System.Drawing.Size(175, 23);
            this.txtBankName.TabIndex = 9;
            this.txtBankName.TabStop = false;
            // 
            // txtGroName
            // 
            this.txtGroName.BackColor = System.Drawing.Color.White;
            this.txtGroName.Location = new System.Drawing.Point(140, 46);
            this.txtGroName.MaxLength = 100;
            this.txtGroName.Name = "txtGroName";
            this.txtGroName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGroName, false);
            this.san_form1.Setserial(this.txtGroName, 0);
            this.txtGroName.Size = new System.Drawing.Size(175, 23);
            this.txtGroName.TabIndex = 5;
            this.txtGroName.TabStop = false;
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(601, 24);
            this.label20.Name = "label20";
            this.san_form1.Setrequiered(this.label20, false);
            this.san_form1.Setserial(this.label20, 0);
            this.label20.Size = new System.Drawing.Size(40, 15);
            this.label20.TabIndex = 9;
            this.label20.Text = "Date :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(268, 159);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(66, 15);
            this.label6.TabIndex = 9;
            this.label6.Text = "Delv.Date :";
            // 
            // txtGrowerMobile
            // 
            this.txtGrowerMobile.BackColor = System.Drawing.Color.White;
            this.txtGrowerMobile.Location = new System.Drawing.Point(648, 46);
            this.txtGrowerMobile.MaxLength = 10;
            this.txtGrowerMobile.Name = "txtGrowerMobile";
            this.txtGrowerMobile.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGrowerMobile, false);
            this.san_form1.Setserial(this.txtGrowerMobile, 0);
            this.txtGrowerMobile.Size = new System.Drawing.Size(109, 23);
            this.txtGrowerMobile.TabIndex = 7;
            this.txtGrowerMobile.TabStop = false;
            // 
            // txtQueQty
            // 
            this.txtQueQty.BackColor = System.Drawing.Color.White;
            this.txtQueQty.Location = new System.Drawing.Point(531, 128);
            this.txtQueQty.MaxLength = 10;
            this.txtQueQty.Name = "txtQueQty";
            this.txtQueQty.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtQueQty, false);
            this.san_form1.Setserial(this.txtQueQty, 0);
            this.txtQueQty.Size = new System.Drawing.Size(83, 23);
            this.txtQueQty.TabIndex = 19;
            this.txtQueQty.TabStop = false;
            // 
            // txtAvailQty
            // 
            this.txtAvailQty.BackColor = System.Drawing.Color.White;
            this.txtAvailQty.Location = new System.Drawing.Point(340, 128);
            this.txtAvailQty.MaxLength = 10;
            this.txtAvailQty.Name = "txtAvailQty";
            this.txtAvailQty.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtAvailQty, false);
            this.san_form1.Setserial(this.txtAvailQty, 0);
            this.txtAvailQty.Size = new System.Drawing.Size(55, 23);
            this.txtAvailQty.TabIndex = 18;
            this.txtAvailQty.TabStop = false;
            // 
            // txtMaxQty
            // 
            this.txtMaxQty.BackColor = System.Drawing.Color.White;
            this.txtMaxQty.Location = new System.Drawing.Point(194, 128);
            this.txtMaxQty.MaxLength = 10;
            this.txtMaxQty.Name = "txtMaxQty";
            this.txtMaxQty.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtMaxQty, false);
            this.san_form1.Setserial(this.txtMaxQty, 0);
            this.txtMaxQty.Size = new System.Drawing.Size(55, 23);
            this.txtMaxQty.TabIndex = 17;
            this.txtMaxQty.TabStop = false;
            // 
            // txtSoc
            // 
            this.txtSoc.BackColor = System.Drawing.Color.White;
            this.txtSoc.Location = new System.Drawing.Point(389, 20);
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
            this.txtAdharno.Location = new System.Drawing.Point(340, 100);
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
            this.txtSurveyArea.Location = new System.Drawing.Point(697, 128);
            this.txtSurveyArea.MaxLength = 10;
            this.txtSurveyArea.Name = "txtSurveyArea";
            this.txtSurveyArea.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtSurveyArea, false);
            this.san_form1.Setserial(this.txtSurveyArea, 0);
            this.txtSurveyArea.Size = new System.Drawing.Size(60, 23);
            this.txtSurveyArea.TabIndex = 20;
            this.txtSurveyArea.TabStop = false;
            // 
            // txtCla
            // 
            this.txtCla.BackColor = System.Drawing.Color.White;
            this.txtCla.Location = new System.Drawing.Point(567, 100);
            this.txtCla.MaxLength = 10;
            this.txtCla.Name = "txtCla";
            this.txtCla.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtCla, false);
            this.san_form1.Setserial(this.txtCla, 0);
            this.txtCla.Size = new System.Drawing.Size(47, 23);
            this.txtCla.TabIndex = 14;
            this.txtCla.TabStop = false;
            // 
            // txtSuplly
            // 
            this.txtSuplly.BackColor = System.Drawing.Color.White;
            this.txtSuplly.Location = new System.Drawing.Point(697, 100);
            this.txtSuplly.MaxLength = 10;
            this.txtSuplly.Name = "txtSuplly";
            this.txtSuplly.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtSuplly, false);
            this.san_form1.Setserial(this.txtSuplly, 0);
            this.txtSuplly.Size = new System.Drawing.Size(60, 23);
            this.txtSuplly.TabIndex = 15;
            this.txtSuplly.TabStop = false;
            // 
            // txtLeftQty
            // 
            this.txtLeftQty.BackColor = System.Drawing.Color.White;
            this.txtLeftQty.Location = new System.Drawing.Point(65, 128);
            this.txtLeftQty.MaxLength = 10;
            this.txtLeftQty.Name = "txtLeftQty";
            this.txtLeftQty.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtLeftQty, false);
            this.san_form1.Setserial(this.txtLeftQty, 0);
            this.txtLeftQty.Size = new System.Drawing.Size(55, 23);
            this.txtLeftQty.TabIndex = 16;
            this.txtLeftQty.TabStop = false;
            // 
            // txtBQuota
            // 
            this.txtBQuota.BackColor = System.Drawing.Color.White;
            this.txtBQuota.Location = new System.Drawing.Point(648, 73);
            this.txtBQuota.MaxLength = 10;
            this.txtBQuota.Name = "txtBQuota";
            this.txtBQuota.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBQuota, false);
            this.san_form1.Setserial(this.txtBQuota, 0);
            this.txtBQuota.Size = new System.Drawing.Size(109, 23);
            this.txtBQuota.TabIndex = 11;
            this.txtBQuota.TabStop = false;
            // 
            // txtBankAccount
            // 
            this.txtBankAccount.BackColor = System.Drawing.Color.White;
            this.txtBankAccount.Location = new System.Drawing.Point(65, 100);
            this.txtBankAccount.MaxLength = 10;
            this.txtBankAccount.Name = "txtBankAccount";
            this.txtBankAccount.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBankAccount, false);
            this.san_form1.Setserial(this.txtBankAccount, 0);
            this.txtBankAccount.Size = new System.Drawing.Size(184, 23);
            this.txtBankAccount.TabIndex = 12;
            this.txtBankAccount.TabStop = false;
            // 
            // txtBankCode
            // 
            this.txtBankCode.BackColor = System.Drawing.Color.White;
            this.txtBankCode.Location = new System.Drawing.Point(65, 73);
            this.txtBankCode.MaxLength = 10;
            this.txtBankCode.Name = "txtBankCode";
            this.txtBankCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtBankCode, false);
            this.san_form1.Setserial(this.txtBankCode, 0);
            this.txtBankCode.Size = new System.Drawing.Size(74, 23);
            this.txtBankCode.TabIndex = 8;
            this.txtBankCode.TabStop = false;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(480, 104);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(81, 15);
            this.label15.TabIndex = 39;
            this.label15.Text = "Cult.Land(H) :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(1, 132);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(58, 15);
            this.label11.TabIndex = 39;
            this.label11.Text = "Left Qty :";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(4, 159);
            this.label19.Name = "label19";
            this.san_form1.Setrequiered(this.label19, false);
            this.san_form1.Setserial(this.label19, 0);
            this.label19.Size = new System.Drawing.Size(55, 15);
            this.label19.TabIndex = 39;
            this.label19.Text = "MobNo :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(1, 104);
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
            this.label8.Location = new System.Drawing.Point(19, 77);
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
            this.label7.Location = new System.Drawing.Point(3, 50);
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
            this.label5.Location = new System.Drawing.Point(12, 24);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(47, 15);
            this.label5.TabIndex = 39;
            this.label5.Text = "Village:";
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToAddRows = false;
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(4, 328);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(752, 163);
            this.gv_dispaly.TabIndex = 1;
            this.gv_dispaly.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.gv_dispaly_UserDeletingRow);
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick_1);
            // 
            // lbldtValue7
            // 
            this.lbldtValue7.AutoSize = true;
            this.lbldtValue7.Location = new System.Drawing.Point(630, 299);
            this.lbldtValue7.Name = "lbldtValue7";
            this.san_form1.Setrequiered(this.lbldtValue7, false);
            this.san_form1.Setserial(this.lbldtValue7, 0);
            this.lbldtValue7.Size = new System.Drawing.Size(84, 15);
            this.lbldtValue7.TabIndex = 39;
            this.lbldtValue7.Text = "Book Qty (Q) :";
            // 
            // lbldt7
            // 
            this.lbldt7.AutoSize = true;
            this.lbldt7.Location = new System.Drawing.Point(630, 278);
            this.lbldt7.Name = "lbldt7";
            this.san_form1.Setrequiered(this.lbldt7, false);
            this.san_form1.Setserial(this.lbldt7, 0);
            this.lbldt7.Size = new System.Drawing.Size(84, 15);
            this.lbldt7.TabIndex = 39;
            this.lbldt7.Text = "Book Qty (Q) :";
            // 
            // lbldtValue6
            // 
            this.lbldtValue6.AutoSize = true;
            this.lbldtValue6.Location = new System.Drawing.Point(528, 299);
            this.lbldtValue6.Name = "lbldtValue6";
            this.san_form1.Setrequiered(this.lbldtValue6, false);
            this.san_form1.Setserial(this.lbldtValue6, 0);
            this.lbldtValue6.Size = new System.Drawing.Size(84, 15);
            this.lbldtValue6.TabIndex = 39;
            this.lbldtValue6.Text = "Book Qty (Q) :";
            // 
            // lbldt6
            // 
            this.lbldt6.AutoSize = true;
            this.lbldt6.Location = new System.Drawing.Point(528, 278);
            this.lbldt6.Name = "lbldt6";
            this.san_form1.Setrequiered(this.lbldt6, false);
            this.san_form1.Setserial(this.lbldt6, 0);
            this.lbldt6.Size = new System.Drawing.Size(84, 15);
            this.lbldt6.TabIndex = 39;
            this.lbldt6.Text = "Book Qty (Q) :";
            // 
            // lbldtValue5
            // 
            this.lbldtValue5.AutoSize = true;
            this.lbldtValue5.Location = new System.Drawing.Point(426, 299);
            this.lbldtValue5.Name = "lbldtValue5";
            this.san_form1.Setrequiered(this.lbldtValue5, false);
            this.san_form1.Setserial(this.lbldtValue5, 0);
            this.lbldtValue5.Size = new System.Drawing.Size(84, 15);
            this.lbldtValue5.TabIndex = 39;
            this.lbldtValue5.Text = "Book Qty (Q) :";
            // 
            // lbldt5
            // 
            this.lbldt5.AutoSize = true;
            this.lbldt5.Location = new System.Drawing.Point(426, 278);
            this.lbldt5.Name = "lbldt5";
            this.san_form1.Setrequiered(this.lbldt5, false);
            this.san_form1.Setserial(this.lbldt5, 0);
            this.lbldt5.Size = new System.Drawing.Size(84, 15);
            this.lbldt5.TabIndex = 39;
            this.lbldt5.Text = "Book Qty (Q) :";
            // 
            // lbldtValue4
            // 
            this.lbldtValue4.AutoSize = true;
            this.lbldtValue4.Location = new System.Drawing.Point(324, 299);
            this.lbldtValue4.Name = "lbldtValue4";
            this.san_form1.Setrequiered(this.lbldtValue4, false);
            this.san_form1.Setserial(this.lbldtValue4, 0);
            this.lbldtValue4.Size = new System.Drawing.Size(84, 15);
            this.lbldtValue4.TabIndex = 39;
            this.lbldtValue4.Text = "Book Qty (Q) :";
            // 
            // lbldt4
            // 
            this.lbldt4.AutoSize = true;
            this.lbldt4.Location = new System.Drawing.Point(324, 278);
            this.lbldt4.Name = "lbldt4";
            this.san_form1.Setrequiered(this.lbldt4, false);
            this.san_form1.Setserial(this.lbldt4, 0);
            this.lbldt4.Size = new System.Drawing.Size(84, 15);
            this.lbldt4.TabIndex = 39;
            this.lbldt4.Text = "Book Qty (Q) :";
            // 
            // lbldtValue3
            // 
            this.lbldtValue3.AutoSize = true;
            this.lbldtValue3.Location = new System.Drawing.Point(222, 299);
            this.lbldtValue3.Name = "lbldtValue3";
            this.san_form1.Setrequiered(this.lbldtValue3, false);
            this.san_form1.Setserial(this.lbldtValue3, 0);
            this.lbldtValue3.Size = new System.Drawing.Size(84, 15);
            this.lbldtValue3.TabIndex = 39;
            this.lbldtValue3.Text = "Book Qty (Q) :";
            // 
            // lbldt3
            // 
            this.lbldt3.AutoSize = true;
            this.lbldt3.Location = new System.Drawing.Point(222, 278);
            this.lbldt3.Name = "lbldt3";
            this.san_form1.Setrequiered(this.lbldt3, false);
            this.san_form1.Setserial(this.lbldt3, 0);
            this.lbldt3.Size = new System.Drawing.Size(84, 15);
            this.lbldt3.TabIndex = 39;
            this.lbldt3.Text = "Book Qty (Q) :";
            // 
            // lbldtValue2
            // 
            this.lbldtValue2.AutoSize = true;
            this.lbldtValue2.Location = new System.Drawing.Point(120, 299);
            this.lbldtValue2.Name = "lbldtValue2";
            this.san_form1.Setrequiered(this.lbldtValue2, false);
            this.san_form1.Setserial(this.lbldtValue2, 0);
            this.lbldtValue2.Size = new System.Drawing.Size(84, 15);
            this.lbldtValue2.TabIndex = 39;
            this.lbldtValue2.Text = "Book Qty (Q) :";
            // 
            // lbldt2
            // 
            this.lbldt2.AutoSize = true;
            this.lbldt2.Location = new System.Drawing.Point(120, 278);
            this.lbldt2.Name = "lbldt2";
            this.san_form1.Setrequiered(this.lbldt2, false);
            this.san_form1.Setserial(this.lbldt2, 0);
            this.lbldt2.Size = new System.Drawing.Size(84, 15);
            this.lbldt2.TabIndex = 39;
            this.lbldt2.Text = "Book Qty (Q) :";
            // 
            // lbldtValue1
            // 
            this.lbldtValue1.AutoSize = true;
            this.lbldtValue1.Location = new System.Drawing.Point(18, 299);
            this.lbldtValue1.Name = "lbldtValue1";
            this.san_form1.Setrequiered(this.lbldtValue1, false);
            this.san_form1.Setserial(this.lbldtValue1, 0);
            this.lbldtValue1.Size = new System.Drawing.Size(84, 15);
            this.lbldtValue1.TabIndex = 39;
            this.lbldtValue1.Text = "Book Qty (Q) :";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(18, 254);
            this.label22.Name = "label22";
            this.san_form1.Setrequiered(this.label22, false);
            this.san_form1.Setserial(this.label22, 0);
            this.label22.Size = new System.Drawing.Size(129, 15);
            this.label22.TabIndex = 39;
            this.label22.Text = "Press Mud Availablilty ";
            // 
            // lbldt1
            // 
            this.lbldt1.AutoSize = true;
            this.lbldt1.Location = new System.Drawing.Point(18, 278);
            this.lbldt1.Name = "lbldt1";
            this.san_form1.Setrequiered(this.lbldt1, false);
            this.san_form1.Setserial(this.lbldt1, 0);
            this.lbldt1.Size = new System.Drawing.Size(84, 15);
            this.lbldt1.TabIndex = 39;
            this.lbldt1.Text = "Book Qty (Q) :";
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
            numberfields3.num_control = this.txtMobile;
            numberfields3.num_type = sql_san.san_form.numbertype.mobile;
            numberfields4.num_control = this.txtBookQty;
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
            // Pressmud
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(968, 666);
            this.Controls.Add(this.p_main1);
            this.Name = "Pressmud";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "PRESS MUD TOKEN ISSUANCE ";
            this.Load += new System.EventHandler(this.ParameterSetting_Load);
            this.Controls.SetChildIndex(this.p_main1, 0);
            this.p_main1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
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
        private System.Windows.Forms.DateTimePicker dtpDelvDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtIfsc;
        private System.Windows.Forms.TextBox txtGroFather;
        private System.Windows.Forms.TextBox txtBankName;
        private System.Windows.Forms.TextBox txtGroName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtBankCode;
        private System.Windows.Forms.TextBox txtGroCode;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtQueQty;
        private System.Windows.Forms.TextBox txtAvailQty;
        private System.Windows.Forms.TextBox txtMaxQty;
        private System.Windows.Forms.TextBox txtSoc;
        private System.Windows.Forms.TextBox txtAdharno;
        private System.Windows.Forms.TextBox txtCla;
        private System.Windows.Forms.TextBox txtSuplly;
        private System.Windows.Forms.TextBox txtBookQty;
        private System.Windows.Forms.TextBox txtLeftQty;
        private System.Windows.Forms.TextBox txtMobile;
        private System.Windows.Forms.TextBox txtBQuota;
        private System.Windows.Forms.TextBox txtBankAccount;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSurveyArea;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtGrowerMobile;
        private System.Windows.Forms.Label lbldtValue7;
        private System.Windows.Forms.Label lbldt7;
        private System.Windows.Forms.Label lbldtValue6;
        private System.Windows.Forms.Label lbldt6;
        private System.Windows.Forms.Label lbldtValue5;
        private System.Windows.Forms.Label lbldt5;
        private System.Windows.Forms.Label lbldtValue4;
        private System.Windows.Forms.Label lbldt4;
        private System.Windows.Forms.Label lbldtValue3;
        private System.Windows.Forms.Label lbldt3;
        private System.Windows.Forms.Label lbldtValue2;
        private System.Windows.Forms.Label lbldt2;
        private System.Windows.Forms.Label lbldtValue1;
        private System.Windows.Forms.Label lbldt1;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox CmbTokenType;
        private System.Windows.Forms.Label label24;
    }
}