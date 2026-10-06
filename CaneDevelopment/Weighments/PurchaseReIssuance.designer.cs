namespace CaneDevelopment.Enquiry
{
    partial class PurchaseReIssuance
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
            this.txtIndNo = new System.Windows.Forms.TextBox();
            this.btn_cardpunch = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.txtCounterNo = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtShift = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtct = new System.Windows.Forms.TextBox();
            this.txtCaneCateg = new System.Windows.Forms.TextBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.panel9 = new System.Windows.Forms.Panel();
            this.information_panel1 = new sql_san.information_panel();
            this.lblWt = new System.Windows.Forms.Label();
            this.lblGrossSlip = new System.Windows.Forms.Label();
            this.lblGrWt = new System.Windows.Forms.Label();
            this.txtGGrossWt = new System.Windows.Forms.TextBox();
            this.txtJoonaWt = new System.Windows.Forms.TextBox();
            this.lblNetWt = new System.Windows.Forms.Label();
            this.txtNetWt = new System.Windows.Forms.TextBox();
            this.lblJoonaWt = new System.Windows.Forms.Label();
            this.txtMillPurNo = new System.Windows.Forms.TextBox();
            this.lblMillPurNo = new System.Windows.Forms.Label();
            this.txtGrossSlipNo = new System.Windows.Forms.TextBox();
            this.CmbCaneCategory = new System.Windows.Forms.ComboBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtPlantID = new System.Windows.Forms.TextBox();
            this.txtPlantName = new System.Windows.Forms.TextBox();
            this.txtTrollyNo = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtCenterCode = new System.Windows.Forms.TextBox();
            this.CmbCaneQuality = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dtpD = new System.Windows.Forms.DateTimePicker();
            this.txtCenterName = new System.Windows.Forms.TextBox();
            this.txtVarietyCode = new System.Windows.Forms.TextBox();
            this.txtTokenNo = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtHologramNo = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtBillNo = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtVarietyName = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtModeOfSupp = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtSuppName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtSoHo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.txtVillCode = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtIndent = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.lblGTGT = new System.Windows.Forms.Label();
            this.label41 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.panel9.SuspendLayout();
            this.information_panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtIndNo
            // 
            this.txtIndNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtIndNo.Location = new System.Drawing.Point(77, 19);
            this.txtIndNo.MaxLength = 15;
            this.txtIndNo.Name = "txtIndNo";
            this.san_form1.Setrequiered(this.txtIndNo, false);
            this.san_form1.Setserial(this.txtIndNo, 0);
            this.txtIndNo.Size = new System.Drawing.Size(118, 23);
            this.txtIndNo.TabIndex = 0;
            this.txtIndNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtIndNo_KeyPress);
            this.txtIndNo.Leave += new System.EventHandler(this.txtIndNo_Leave);
            // 
            // btn_cardpunch
            // 
            this.btn_cardpunch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cardpunch.Image = global::CaneDevelopment.Properties.Resources._080;
            this.btn_cardpunch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cardpunch.Location = new System.Drawing.Point(317, 11);
            this.btn_cardpunch.Name = "btn_cardpunch";
            this.san_form1.Setrequiered(this.btn_cardpunch, false);
            this.san_form1.Setserial(this.btn_cardpunch, 0);
            this.btn_cardpunch.Size = new System.Drawing.Size(94, 50);
            this.btn_cardpunch.TabIndex = 1;
            this.btn_cardpunch.TabStop = false;
            this.btn_cardpunch.Text = "Reissue";
            this.btn_cardpunch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_cardpunch.UseVisualStyleBackColor = true;
            this.btn_cardpunch.Click += new System.EventHandler(this.btn_cardpunch_Click);
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Controls.Add(this.txtct);
            this.panel3.Controls.Add(this.txtCaneCateg);
            this.panel3.Controls.Add(this.groupBox3);
            this.panel3.Enabled = false;
            this.panel3.Location = new System.Drawing.Point(16, 120);
            this.panel3.Name = "panel3";
            this.san_form1.Setrequiered(this.panel3, false);
            this.san_form1.Setserial(this.panel3, 0);
            this.panel3.Size = new System.Drawing.Size(474, 532);
            this.panel3.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.dtpDate);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtCounterNo);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtShift);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(3, 12);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(453, 55);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "dd/MM/yyyy";
            this.dtpDate.Enabled = false;
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(347, 22);
            this.dtpDate.Name = "dtpDate";
            this.san_form1.Setrequiered(this.dtpDate, false);
            this.san_form1.Setserial(this.dtpDate, 0);
            this.dtpDate.Size = new System.Drawing.Size(92, 23);
            this.dtpDate.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(301, 26);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(40, 15);
            this.label4.TabIndex = 20;
            this.label4.Text = "Date :";
            // 
            // txtCounterNo
            // 
            this.txtCounterNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCounterNo.Enabled = false;
            this.txtCounterNo.Location = new System.Drawing.Point(199, 22);
            this.txtCounterNo.Name = "txtCounterNo";
            this.san_form1.Setrequiered(this.txtCounterNo, false);
            this.san_form1.Setserial(this.txtCounterNo, 0);
            this.txtCounterNo.Size = new System.Drawing.Size(77, 23);
            this.txtCounterNo.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(115, 26);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 18;
            this.label3.Text = "Counter No. :";
            // 
            // txtShift
            // 
            this.txtShift.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtShift.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtShift.Enabled = false;
            this.txtShift.Location = new System.Drawing.Point(71, 22);
            this.txtShift.Name = "txtShift";
            this.san_form1.Setrequiered(this.txtShift, false);
            this.san_form1.Setserial(this.txtShift, 0);
            this.txtShift.Size = new System.Drawing.Size(37, 23);
            this.txtShift.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 26);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(38, 15);
            this.label2.TabIndex = 16;
            this.label2.Text = "Shift :";
            // 
            // txtct
            // 
            this.txtct.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtct.Location = new System.Drawing.Point(145, 498);
            this.txtct.Name = "txtct";
            this.san_form1.Setrequiered(this.txtct, false);
            this.san_form1.Setserial(this.txtct, 0);
            this.txtct.Size = new System.Drawing.Size(63, 20);
            this.txtct.TabIndex = 12;
            this.txtct.Visible = false;
            // 
            // txtCaneCateg
            // 
            this.txtCaneCateg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCaneCateg.Location = new System.Drawing.Point(32, 499);
            this.txtCaneCateg.Name = "txtCaneCateg";
            this.san_form1.Setrequiered(this.txtCaneCateg, false);
            this.san_form1.Setserial(this.txtCaneCateg, 0);
            this.txtCaneCateg.Size = new System.Drawing.Size(63, 20);
            this.txtCaneCateg.TabIndex = 11;
            this.txtCaneCateg.Visible = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.panel9);
            this.groupBox3.Controls.Add(this.lblGrossSlip);
            this.groupBox3.Controls.Add(this.lblGrWt);
            this.groupBox3.Controls.Add(this.txtGGrossWt);
            this.groupBox3.Controls.Add(this.txtJoonaWt);
            this.groupBox3.Controls.Add(this.lblNetWt);
            this.groupBox3.Controls.Add(this.txtNetWt);
            this.groupBox3.Controls.Add(this.lblJoonaWt);
            this.groupBox3.Controls.Add(this.txtMillPurNo);
            this.groupBox3.Controls.Add(this.lblMillPurNo);
            this.groupBox3.Controls.Add(this.txtGrossSlipNo);
            this.groupBox3.Controls.Add(this.CmbCaneCategory);
            this.groupBox3.Controls.Add(this.label19);
            this.groupBox3.Controls.Add(this.txtPlantID);
            this.groupBox3.Controls.Add(this.txtPlantName);
            this.groupBox3.Controls.Add(this.txtTrollyNo);
            this.groupBox3.Controls.Add(this.label18);
            this.groupBox3.Controls.Add(this.txtCenterCode);
            this.groupBox3.Controls.Add(this.CmbCaneQuality);
            this.groupBox3.Controls.Add(this.label6);
            this.groupBox3.Controls.Add(this.dtpD);
            this.groupBox3.Controls.Add(this.txtCenterName);
            this.groupBox3.Controls.Add(this.txtVarietyCode);
            this.groupBox3.Controls.Add(this.txtTokenNo);
            this.groupBox3.Controls.Add(this.label17);
            this.groupBox3.Controls.Add(this.txtHologramNo);
            this.groupBox3.Controls.Add(this.label16);
            this.groupBox3.Controls.Add(this.txtBillNo);
            this.groupBox3.Controls.Add(this.label15);
            this.groupBox3.Controls.Add(this.txtVarietyName);
            this.groupBox3.Controls.Add(this.label14);
            this.groupBox3.Controls.Add(this.label13);
            this.groupBox3.Controls.Add(this.txtModeOfSupp);
            this.groupBox3.Controls.Add(this.label12);
            this.groupBox3.Controls.Add(this.txtSuppName);
            this.groupBox3.Controls.Add(this.label11);
            this.groupBox3.Controls.Add(this.txtSoHo);
            this.groupBox3.Controls.Add(this.label8);
            this.groupBox3.Controls.Add(this.txtGrowerCode);
            this.groupBox3.Controls.Add(this.label7);
            this.groupBox3.Controls.Add(this.txtGrowerName);
            this.groupBox3.Controls.Add(this.txtVillCode);
            this.groupBox3.Controls.Add(this.label5);
            this.groupBox3.Controls.Add(this.txtVillName);
            this.groupBox3.Controls.Add(this.label10);
            this.groupBox3.Controls.Add(this.txtIndent);
            this.groupBox3.Controls.Add(this.label9);
            this.groupBox3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox3.Location = new System.Drawing.Point(1, 68);
            this.groupBox3.Name = "groupBox3";
            this.san_form1.Setrequiered(this.groupBox3, false);
            this.san_form1.Setserial(this.groupBox3, 0);
            this.groupBox3.Size = new System.Drawing.Size(455, 425);
            this.groupBox3.TabIndex = 0;
            this.groupBox3.TabStop = false;
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.White;
            this.panel9.Controls.Add(this.information_panel1);
            this.panel9.Location = new System.Drawing.Point(239, 335);
            this.panel9.Name = "panel9";
            this.san_form1.Setrequiered(this.panel9, false);
            this.san_form1.Setserial(this.panel9, 0);
            this.panel9.Size = new System.Drawing.Size(193, 73);
            this.panel9.TabIndex = 51;
            this.panel9.Visible = false;
            // 
            // information_panel1
            // 
            this.information_panel1.AutoScroll = true;
            this.information_panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.information_panel1.Controls.Add(this.lblWt);
            this.information_panel1.head_background = System.Drawing.Color.Black;
            this.information_panel1.head_font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.information_panel1.head_forecolor = System.Drawing.Color.White;
            this.information_panel1.head_height = 15;
            this.information_panel1.head_in_centre = false;
            this.information_panel1.head_text = "Heading";
            this.information_panel1.Location = new System.Drawing.Point(6, 3);
            this.information_panel1.Name = "information_panel1";
            this.san_form1.Setrequiered(this.information_panel1, false);
            this.san_form1.Setserial(this.information_panel1, 0);
            this.information_panel1.Size = new System.Drawing.Size(186, 68);
            this.information_panel1.TabIndex = 64;
            // 
            // lblWt
            // 
            this.lblWt.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblWt.AutoSize = true;
            this.lblWt.BackColor = System.Drawing.Color.Transparent;
            this.lblWt.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold);
            this.lblWt.ForeColor = System.Drawing.Color.Red;
            this.lblWt.Location = new System.Drawing.Point(49, 22);
            this.lblWt.Name = "lblWt";
            this.san_form1.Setrequiered(this.lblWt, false);
            this.san_form1.Setserial(this.lblWt, 0);
            this.lblWt.Size = new System.Drawing.Size(0, 39);
            this.lblWt.TabIndex = 45;
            this.lblWt.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblGrossSlip
            // 
            this.lblGrossSlip.AutoSize = true;
            this.lblGrossSlip.Location = new System.Drawing.Point(18, 307);
            this.lblGrossSlip.Name = "lblGrossSlip";
            this.san_form1.Setrequiered(this.lblGrossSlip, false);
            this.san_form1.Setserial(this.lblGrossSlip, 0);
            this.lblGrossSlip.Size = new System.Drawing.Size(85, 15);
            this.lblGrossSlip.TabIndex = 63;
            this.lblGrossSlip.Text = "GrossSlip No. :";
            this.lblGrossSlip.Visible = false;
            // 
            // lblGrWt
            // 
            this.lblGrWt.AutoSize = true;
            this.lblGrWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrWt.Location = new System.Drawing.Point(19, 335);
            this.lblGrWt.Name = "lblGrWt";
            this.san_form1.Setrequiered(this.lblGrWt, false);
            this.san_form1.Setserial(this.lblGrWt, 0);
            this.lblGrWt.Size = new System.Drawing.Size(84, 15);
            this.lblGrWt.TabIndex = 62;
            this.lblGrWt.Text = "Gross Weight:";
            this.lblGrWt.Visible = false;
            // 
            // txtGGrossWt
            // 
            this.txtGGrossWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGGrossWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGGrossWt.Enabled = false;
            this.txtGGrossWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGGrossWt.Location = new System.Drawing.Point(108, 331);
            this.txtGGrossWt.Name = "txtGGrossWt";
            this.san_form1.Setrequiered(this.txtGGrossWt, false);
            this.san_form1.Setserial(this.txtGGrossWt, 0);
            this.txtGGrossWt.Size = new System.Drawing.Size(96, 23);
            this.txtGGrossWt.TabIndex = 57;
            this.txtGGrossWt.Text = "0.00";
            this.txtGGrossWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGGrossWt.Visible = false;
            // 
            // txtJoonaWt
            // 
            this.txtJoonaWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJoonaWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtJoonaWt.Enabled = false;
            this.txtJoonaWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtJoonaWt.Location = new System.Drawing.Point(108, 356);
            this.txtJoonaWt.Name = "txtJoonaWt";
            this.san_form1.Setrequiered(this.txtJoonaWt, false);
            this.san_form1.Setserial(this.txtJoonaWt, 0);
            this.txtJoonaWt.Size = new System.Drawing.Size(96, 23);
            this.txtJoonaWt.TabIndex = 58;
            this.txtJoonaWt.Text = "0.00";
            this.txtJoonaWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtJoonaWt.Visible = false;
            // 
            // lblNetWt
            // 
            this.lblNetWt.AutoSize = true;
            this.lblNetWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetWt.Location = new System.Drawing.Point(28, 385);
            this.lblNetWt.Name = "lblNetWt";
            this.san_form1.Setrequiered(this.lblNetWt, false);
            this.san_form1.Setserial(this.lblNetWt, 0);
            this.lblNetWt.Size = new System.Drawing.Size(75, 15);
            this.lblNetWt.TabIndex = 61;
            this.lblNetWt.Text = "Net Weight:";
            this.lblNetWt.Visible = false;
            // 
            // txtNetWt
            // 
            this.txtNetWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNetWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNetWt.Enabled = false;
            this.txtNetWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNetWt.Location = new System.Drawing.Point(108, 381);
            this.txtNetWt.Name = "txtNetWt";
            this.san_form1.Setrequiered(this.txtNetWt, false);
            this.san_form1.Setserial(this.txtNetWt, 0);
            this.txtNetWt.Size = new System.Drawing.Size(96, 23);
            this.txtNetWt.TabIndex = 59;
            this.txtNetWt.Text = "0.00";
            this.txtNetWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtNetWt.Visible = false;
            // 
            // lblJoonaWt
            // 
            this.lblJoonaWt.AutoSize = true;
            this.lblJoonaWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJoonaWt.Location = new System.Drawing.Point(18, 360);
            this.lblJoonaWt.Name = "lblJoonaWt";
            this.san_form1.Setrequiered(this.lblJoonaWt, false);
            this.san_form1.Setserial(this.lblJoonaWt, 0);
            this.lblJoonaWt.Size = new System.Drawing.Size(85, 15);
            this.lblJoonaWt.TabIndex = 60;
            this.lblJoonaWt.Text = "Joona Weight:";
            this.lblJoonaWt.Visible = false;
            // 
            // txtMillPurNo
            // 
            this.txtMillPurNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMillPurNo.Enabled = false;
            this.txtMillPurNo.Location = new System.Drawing.Point(316, 303);
            this.txtMillPurNo.Name = "txtMillPurNo";
            this.san_form1.Setrequiered(this.txtMillPurNo, false);
            this.san_form1.Setserial(this.txtMillPurNo, 0);
            this.txtMillPurNo.Size = new System.Drawing.Size(116, 23);
            this.txtMillPurNo.TabIndex = 55;
            this.txtMillPurNo.Visible = false;
            // 
            // lblMillPurNo
            // 
            this.lblMillPurNo.AutoSize = true;
            this.lblMillPurNo.Location = new System.Drawing.Point(230, 307);
            this.lblMillPurNo.Name = "lblMillPurNo";
            this.san_form1.Setrequiered(this.lblMillPurNo, false);
            this.san_form1.Setserial(this.lblMillPurNo, 0);
            this.lblMillPurNo.Size = new System.Drawing.Size(80, 15);
            this.lblMillPurNo.TabIndex = 56;
            this.lblMillPurNo.Text = "Mill Pur. No. :";
            this.lblMillPurNo.Visible = false;
            // 
            // txtGrossSlipNo
            // 
            this.txtGrossSlipNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossSlipNo.Enabled = false;
            this.txtGrossSlipNo.Location = new System.Drawing.Point(108, 303);
            this.txtGrossSlipNo.Name = "txtGrossSlipNo";
            this.san_form1.Setrequiered(this.txtGrossSlipNo, false);
            this.san_form1.Setserial(this.txtGrossSlipNo, 0);
            this.txtGrossSlipNo.Size = new System.Drawing.Size(116, 23);
            this.txtGrossSlipNo.TabIndex = 53;
            this.txtGrossSlipNo.Visible = false;
            // 
            // CmbCaneCategory
            // 
            this.CmbCaneCategory.Enabled = false;
            this.CmbCaneCategory.FormattingEnabled = true;
            this.CmbCaneCategory.Location = new System.Drawing.Point(107, 174);
            this.CmbCaneCategory.Name = "CmbCaneCategory";
            this.san_form1.Setrequiered(this.CmbCaneCategory, false);
            this.san_form1.Setserial(this.CmbCaneCategory, 0);
            this.CmbCaneCategory.Size = new System.Drawing.Size(112, 23);
            this.CmbCaneCategory.TabIndex = 5;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(16, 203);
            this.label19.Name = "label19";
            this.san_form1.Setrequiered(this.label19, false);
            this.san_form1.Setserial(this.label19, 0);
            this.label19.Size = new System.Drawing.Size(87, 15);
            this.label19.TabIndex = 52;
            this.label19.Text = "Plant/Ratoon :";
            // 
            // txtPlantID
            // 
            this.txtPlantID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlantID.Location = new System.Drawing.Point(108, 199);
            this.txtPlantID.MaxLength = 2;
            this.txtPlantID.Name = "txtPlantID";
            this.san_form1.Setrequiered(this.txtPlantID, false);
            this.san_form1.Setserial(this.txtPlantID, 0);
            this.txtPlantID.Size = new System.Drawing.Size(47, 23);
            this.txtPlantID.TabIndex = 7;
            // 
            // txtPlantName
            // 
            this.txtPlantName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlantName.Enabled = false;
            this.txtPlantName.Location = new System.Drawing.Point(157, 199);
            this.txtPlantName.Name = "txtPlantName";
            this.san_form1.Setrequiered(this.txtPlantName, false);
            this.san_form1.Setserial(this.txtPlantName, 0);
            this.txtPlantName.Size = new System.Drawing.Size(275, 23);
            this.txtPlantName.TabIndex = 51;
            // 
            // txtTrollyNo
            // 
            this.txtTrollyNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrollyNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTrollyNo.Location = new System.Drawing.Point(108, 253);
            this.txtTrollyNo.MaxLength = 100;
            this.txtTrollyNo.Name = "txtTrollyNo";
            this.san_form1.Setrequiered(this.txtTrollyNo, false);
            this.san_form1.Setserial(this.txtTrollyNo, 0);
            this.txtTrollyNo.Size = new System.Drawing.Size(116, 23);
            this.txtTrollyNo.TabIndex = 9;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(38, 257);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(65, 15);
            this.label18.TabIndex = 49;
            this.label18.Text = "Trolly No. :";
            // 
            // txtCenterCode
            // 
            this.txtCenterCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterCode.Enabled = false;
            this.txtCenterCode.Location = new System.Drawing.Point(108, 48);
            this.txtCenterCode.Name = "txtCenterCode";
            this.san_form1.Setrequiered(this.txtCenterCode, false);
            this.san_form1.Setserial(this.txtCenterCode, 0);
            this.txtCenterCode.Size = new System.Drawing.Size(47, 23);
            this.txtCenterCode.TabIndex = 0;
            // 
            // CmbCaneQuality
            // 
            this.CmbCaneQuality.FormattingEnabled = true;
            this.CmbCaneQuality.Location = new System.Drawing.Point(316, 174);
            this.CmbCaneQuality.Name = "CmbCaneQuality";
            this.san_form1.Setrequiered(this.CmbCaneQuality, false);
            this.san_form1.Setserial(this.CmbCaneQuality, 0);
            this.CmbCaneQuality.Size = new System.Drawing.Size(116, 23);
            this.CmbCaneQuality.TabIndex = 6;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(51, 51);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(52, 15);
            this.label6.TabIndex = 14;
            this.label6.Text = "Centre :";
            // 
            // dtpD
            // 
            this.dtpD.CustomFormat = "dd/MM/yyyy";
            this.dtpD.Enabled = false;
            this.dtpD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpD.Location = new System.Drawing.Point(328, 22);
            this.dtpD.Name = "dtpD";
            this.san_form1.Setrequiered(this.dtpD, false);
            this.san_form1.Setserial(this.dtpD, 0);
            this.dtpD.Size = new System.Drawing.Size(92, 23);
            this.dtpD.TabIndex = 1;
            // 
            // txtCenterName
            // 
            this.txtCenterName.BackColor = System.Drawing.Color.White;
            this.txtCenterName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterName.Enabled = false;
            this.txtCenterName.Location = new System.Drawing.Point(157, 48);
            this.txtCenterName.Name = "txtCenterName";
            this.san_form1.Setrequiered(this.txtCenterName, false);
            this.san_form1.Setserial(this.txtCenterName, 0);
            this.txtCenterName.Size = new System.Drawing.Size(275, 23);
            this.txtCenterName.TabIndex = 13;
            // 
            // txtVarietyCode
            // 
            this.txtVarietyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyCode.Location = new System.Drawing.Point(108, 228);
            this.txtVarietyCode.MaxLength = 3;
            this.txtVarietyCode.Name = "txtVarietyCode";
            this.san_form1.Setrequiered(this.txtVarietyCode, false);
            this.san_form1.Setserial(this.txtVarietyCode, 0);
            this.txtVarietyCode.Size = new System.Drawing.Size(47, 23);
            this.txtVarietyCode.TabIndex = 8;
            // 
            // txtTokenNo
            // 
            this.txtTokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenNo.Enabled = false;
            this.txtTokenNo.Location = new System.Drawing.Point(316, 278);
            this.txtTokenNo.Name = "txtTokenNo";
            this.san_form1.Setrequiered(this.txtTokenNo, false);
            this.san_form1.Setserial(this.txtTokenNo, 0);
            this.txtTokenNo.Size = new System.Drawing.Size(116, 23);
            this.txtTokenNo.TabIndex = 12;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(242, 282);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(68, 15);
            this.label17.TabIndex = 46;
            this.label17.Text = "Token No. :";
            // 
            // txtHologramNo
            // 
            this.txtHologramNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHologramNo.Location = new System.Drawing.Point(108, 278);
            this.txtHologramNo.MaxLength = 10;
            this.txtHologramNo.Name = "txtHologramNo";
            this.san_form1.Setrequiered(this.txtHologramNo, false);
            this.san_form1.Setserial(this.txtHologramNo, 0);
            this.txtHologramNo.Size = new System.Drawing.Size(116, 23);
            this.txtHologramNo.TabIndex = 11;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(0, 282);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(103, 15);
            this.label16.TabIndex = 44;
            this.label16.Text = "Kachha TokenNo :";
            // 
            // txtBillNo
            // 
            this.txtBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillNo.Location = new System.Drawing.Point(316, 253);
            this.txtBillNo.MaxLength = 10;
            this.txtBillNo.Name = "txtBillNo";
            this.san_form1.Setrequiered(this.txtBillNo, false);
            this.san_form1.Setserial(this.txtBillNo, 0);
            this.txtBillNo.Size = new System.Drawing.Size(116, 23);
            this.txtBillNo.TabIndex = 10;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(249, 257);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(61, 15);
            this.label15.TabIndex = 42;
            this.label15.Text = "Card No. :";
            // 
            // txtVarietyName
            // 
            this.txtVarietyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyName.Enabled = false;
            this.txtVarietyName.Location = new System.Drawing.Point(157, 228);
            this.txtVarietyName.Name = "txtVarietyName";
            this.san_form1.Setrequiered(this.txtVarietyName, false);
            this.san_form1.Setserial(this.txtVarietyName, 0);
            this.txtVarietyName.Size = new System.Drawing.Size(275, 23);
            this.txtVarietyName.TabIndex = 8;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(50, 232);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(53, 15);
            this.label14.TabIndex = 40;
            this.label14.Text = "Variety :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(226, 178);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(83, 15);
            this.label13.TabIndex = 38;
            this.label13.Text = "Cane Quality :";
            // 
            // txtModeOfSupp
            // 
            this.txtModeOfSupp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeOfSupp.Enabled = false;
            this.txtModeOfSupp.Location = new System.Drawing.Point(108, 148);
            this.txtModeOfSupp.Name = "txtModeOfSupp";
            this.san_form1.Setrequiered(this.txtModeOfSupp, false);
            this.san_form1.Setserial(this.txtModeOfSupp, 0);
            this.txtModeOfSupp.Size = new System.Drawing.Size(47, 23);
            this.txtModeOfSupp.TabIndex = 4;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(4, 152);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(99, 15);
            this.label12.TabIndex = 35;
            this.label12.Text = "Mode of Supply :";
            // 
            // txtSuppName
            // 
            this.txtSuppName.BackColor = System.Drawing.Color.White;
            this.txtSuppName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuppName.Enabled = false;
            this.txtSuppName.Location = new System.Drawing.Point(157, 148);
            this.txtSuppName.Name = "txtSuppName";
            this.san_form1.Setrequiered(this.txtSuppName, false);
            this.san_form1.Setserial(this.txtSuppName, 0);
            this.txtSuppName.Size = new System.Drawing.Size(275, 23);
            this.txtSuppName.TabIndex = 34;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(10, 178);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(93, 15);
            this.label11.TabIndex = 32;
            this.label11.Text = "Cane Category :";
            // 
            // txtSoHo
            // 
            this.txtSoHo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoHo.Enabled = false;
            this.txtSoHo.Location = new System.Drawing.Point(108, 123);
            this.txtSoHo.Name = "txtSoHo";
            this.san_form1.Setrequiered(this.txtSoHo, false);
            this.san_form1.Setserial(this.txtSoHo, 0);
            this.txtSoHo.Size = new System.Drawing.Size(324, 23);
            this.txtSoHo.TabIndex = 3;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(46, 127);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(57, 15);
            this.label8.TabIndex = 30;
            this.label8.Text = "S/o,H/o :";
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.Location = new System.Drawing.Point(108, 98);
            this.txtGrowerCode.MaxLength = 6;
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(47, 23);
            this.txtGrowerCode.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(16, 101);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(87, 15);
            this.label7.TabIndex = 28;
            this.label7.Text = "Grower Code :";
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BackColor = System.Drawing.Color.White;
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Location = new System.Drawing.Point(157, 98);
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(275, 23);
            this.txtGrowerName.TabIndex = 27;
            // 
            // txtVillCode
            // 
            this.txtVillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillCode.Enabled = false;
            this.txtVillCode.Location = new System.Drawing.Point(108, 73);
            this.txtVillCode.Name = "txtVillCode";
            this.san_form1.Setrequiered(this.txtVillCode, false);
            this.san_form1.Setserial(this.txtVillCode, 0);
            this.txtVillCode.Size = new System.Drawing.Size(47, 23);
            this.txtVillCode.TabIndex = 2;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(22, 76);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 25;
            this.label5.Text = "Village Code :";
            // 
            // txtVillName
            // 
            this.txtVillName.BackColor = System.Drawing.Color.White;
            this.txtVillName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillName.Enabled = false;
            this.txtVillName.Location = new System.Drawing.Point(157, 73);
            this.txtVillName.Name = "txtVillName";
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(275, 23);
            this.txtVillName.TabIndex = 24;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(244, 26);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(79, 15);
            this.label10.TabIndex = 22;
            this.label10.Text = "Indent Date :";
            // 
            // txtIndent
            // 
            this.txtIndent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndent.Location = new System.Drawing.Point(108, 22);
            this.txtIndent.MaxLength = 11;
            this.txtIndent.Name = "txtIndent";
            this.san_form1.Setrequiered(this.txtIndent, false);
            this.san_form1.Setserial(this.txtIndent, 0);
            this.txtIndent.Size = new System.Drawing.Size(93, 23);
            this.txtIndent.TabIndex = 0;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(31, 26);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(72, 15);
            this.label9.TabIndex = 14;
            this.label9.Text = "Indent No. :";
            // 
            // lblGTGT
            // 
            this.lblGTGT.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGTGT.AutoSize = true;
            this.lblGTGT.BackColor = System.Drawing.Color.Transparent;
            this.lblGTGT.Font = new System.Drawing.Font("Calibri", 20F, System.Drawing.FontStyle.Bold);
            this.lblGTGT.Location = new System.Drawing.Point(235, 14);
            this.lblGTGT.Name = "lblGTGT";
            this.san_form1.Setrequiered(this.lblGTGT, false);
            this.san_form1.Setserial(this.lblGTGT, 0);
            this.lblGTGT.Size = new System.Drawing.Size(0, 33);
            this.lblGTGT.TabIndex = 46;
            this.lblGTGT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label41.Location = new System.Drawing.Point(7, 23);
            this.label41.Name = "label41";
            this.san_form1.Setrequiered(this.label41, false);
            this.san_form1.Setserial(this.label41, 0);
            this.label41.Size = new System.Drawing.Size(66, 15);
            this.label41.TabIndex = 16;
            this.label41.Text = "Indent No:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 307);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(85, 15);
            this.label1.TabIndex = 54;
            this.label1.Text = "GrossSlip No. :";
            this.label1.Visible = false;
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
            this.san_form1.is_closeonescape = false;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtIndNo;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1};
            this.san_form1.start_control = this.txtIndent;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtIndNo);
            this.groupBox1.Controls.Add(this.btn_cardpunch);
            this.groupBox1.Controls.Add(this.label41);
            this.groupBox1.Controls.Add(this.lblGTGT);
            this.groupBox1.Location = new System.Drawing.Point(16, 35);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(470, 67);
            this.groupBox1.TabIndex = 47;
            this.groupBox1.TabStop = false;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // PurchaseReIssuance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1250, 729);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel3);
            this.Name = "PurchaseReIssuance";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "PurchaseReissuance";
            this.Load += new System.EventHandler(this.WeighmentsEnquiry_Load);
            this.Controls.SetChildIndex(this.panel3, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.information_panel1.ResumeLayout(false);
            this.information_panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCounterNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtShift;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtct;
        private System.Windows.Forms.TextBox txtCaneCateg;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ComboBox CmbCaneCategory;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtPlantID;
        private System.Windows.Forms.TextBox txtPlantName;
        private System.Windows.Forms.TextBox txtTrollyNo;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtCenterCode;
        private System.Windows.Forms.ComboBox CmbCaneQuality;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.DateTimePicker dtpD;
        private System.Windows.Forms.TextBox txtCenterName;
        private System.Windows.Forms.TextBox txtVarietyCode;
        private System.Windows.Forms.TextBox txtTokenNo;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtHologramNo;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtBillNo;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtVarietyName;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtModeOfSupp;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtSuppName;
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
        private System.Windows.Forms.TextBox txtIndNo;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Panel panel9;
        private System.Windows.Forms.Label lblWt;
        private System.Windows.Forms.Label lblGTGT;
        private System.Windows.Forms.TextBox txtMillPurNo;
        private System.Windows.Forms.Label lblMillPurNo;
        private System.Windows.Forms.TextBox txtGrossSlipNo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblGrWt;
        private System.Windows.Forms.TextBox txtGGrossWt;
        private System.Windows.Forms.TextBox txtJoonaWt;
        private System.Windows.Forms.Label lblNetWt;
        private System.Windows.Forms.TextBox txtNetWt;
        private System.Windows.Forms.Label lblJoonaWt;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.Label lblGrossSlip;
        private System.Windows.Forms.Button btn_cardpunch;
        private System.Windows.Forms.Timer timer1;
        private sql_san.information_panel information_panel1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}