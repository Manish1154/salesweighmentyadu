namespace CaneDevelopment.Enquiry
{
    partial class PurchaseCancel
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
            this.txtIndNo = new System.Windows.Forms.TextBox();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new sql_san.information_panel();
            this.txtTareTime = new System.Windows.Forms.TextBox();
            this.lbltaretime = new System.Windows.Forms.Label();
            this.txtGrossTime = new System.Windows.Forms.TextBox();
            this.lblGrossTime = new System.Windows.Forms.Label();
            this.txtTokenTime = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel9 = new System.Windows.Forms.Panel();
            this.information_panel1 = new sql_san.information_panel();
            this.lblWt = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.txtTrollyNo = new System.Windows.Forms.TextBox();
            this.label41 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.lblGrossSlip = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblGrWt = new System.Windows.Forms.Label();
            this.txtVillCode = new System.Windows.Forms.TextBox();
            this.txtGGrossWt = new System.Windows.Forms.TextBox();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.txtJoonaWt = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.lblNetWt = new System.Windows.Forms.Label();
            this.txtNetWt = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.lblJoonaWt = new System.Windows.Forms.Label();
            this.txtSoHo = new System.Windows.Forms.TextBox();
            this.txtMillPurNo = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.lblMillPurNo = new System.Windows.Forms.Label();
            this.txtSuppName = new System.Windows.Forms.TextBox();
            this.txtGrossSlipNo = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.CmbCaneCategory = new System.Windows.Forms.ComboBox();
            this.txtModeOfSupp = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtPlantID = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtPlantName = new System.Windows.Forms.TextBox();
            this.txtVarietyName = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.txtBillNo = new System.Windows.Forms.TextBox();
            this.txtCenterCode = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.CmbCaneQuality = new System.Windows.Forms.ComboBox();
            this.txtHologramNo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.dtpD = new System.Windows.Forms.DateTimePicker();
            this.txtTokenNo = new System.Windows.Forms.TextBox();
            this.txtCenterName = new System.Windows.Forms.TextBox();
            this.txtVarietyCode = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.p_main.SuspendLayout();
            this.panel9.SuspendLayout();
            this.information_panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtIndNo
            // 
            this.txtIndNo.BackColor = System.Drawing.Color.White;
            this.txtIndNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtIndNo.Location = new System.Drawing.Point(113, 34);
            this.txtIndNo.MaxLength = 15;
            this.txtIndNo.Name = "txtIndNo";
            this.san_form1.Setrequiered(this.txtIndNo, false);
            this.san_form1.Setserial(this.txtIndNo, 0);
            this.txtIndNo.Size = new System.Drawing.Size(118, 23);
            this.txtIndNo.TabIndex = 0;
            this.txtIndNo.Leave += new System.EventHandler(this.txtIndNo_Leave);
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BackColor = System.Drawing.Color.White;
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.Location = new System.Drawing.Point(113, 110);
            this.txtGrowerCode.MaxLength = 9;
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(47, 23);
            this.txtGrowerCode.TabIndex = 5;
            this.txtGrowerCode.TextChanged += new System.EventHandler(this.txtGrowerCode_TextChanged);
            this.txtGrowerCode.Leave += new System.EventHandler(this.txtGrowerCode_Leave);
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
            numberfields2.num_control = this.txtGrowerCode;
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
            // p_main
            // 
            this.p_main.AutoScroll = true;
            this.p_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_main.Controls.Add(this.txtTareTime);
            this.p_main.Controls.Add(this.lbltaretime);
            this.p_main.Controls.Add(this.txtGrossTime);
            this.p_main.Controls.Add(this.lblGrossTime);
            this.p_main.Controls.Add(this.txtTokenTime);
            this.p_main.Controls.Add(this.label3);
            this.p_main.Controls.Add(this.txtIndNo);
            this.p_main.Controls.Add(this.panel9);
            this.p_main.Controls.Add(this.button1);
            this.p_main.Controls.Add(this.txtTrollyNo);
            this.p_main.Controls.Add(this.label41);
            this.p_main.Controls.Add(this.label10);
            this.p_main.Controls.Add(this.btnCancel);
            this.p_main.Controls.Add(this.txtVillName);
            this.p_main.Controls.Add(this.lblGrossSlip);
            this.p_main.Controls.Add(this.label5);
            this.p_main.Controls.Add(this.lblGrWt);
            this.p_main.Controls.Add(this.txtVillCode);
            this.p_main.Controls.Add(this.txtGGrossWt);
            this.p_main.Controls.Add(this.txtGrowerName);
            this.p_main.Controls.Add(this.txtJoonaWt);
            this.p_main.Controls.Add(this.label7);
            this.p_main.Controls.Add(this.lblNetWt);
            this.p_main.Controls.Add(this.txtGrowerCode);
            this.p_main.Controls.Add(this.txtNetWt);
            this.p_main.Controls.Add(this.label8);
            this.p_main.Controls.Add(this.lblJoonaWt);
            this.p_main.Controls.Add(this.txtSoHo);
            this.p_main.Controls.Add(this.txtMillPurNo);
            this.p_main.Controls.Add(this.label11);
            this.p_main.Controls.Add(this.lblMillPurNo);
            this.p_main.Controls.Add(this.txtSuppName);
            this.p_main.Controls.Add(this.txtGrossSlipNo);
            this.p_main.Controls.Add(this.label12);
            this.p_main.Controls.Add(this.CmbCaneCategory);
            this.p_main.Controls.Add(this.txtModeOfSupp);
            this.p_main.Controls.Add(this.label19);
            this.p_main.Controls.Add(this.label13);
            this.p_main.Controls.Add(this.txtPlantID);
            this.p_main.Controls.Add(this.label14);
            this.p_main.Controls.Add(this.txtPlantName);
            this.p_main.Controls.Add(this.txtVarietyName);
            this.p_main.Controls.Add(this.label15);
            this.p_main.Controls.Add(this.label18);
            this.p_main.Controls.Add(this.txtBillNo);
            this.p_main.Controls.Add(this.txtCenterCode);
            this.p_main.Controls.Add(this.label16);
            this.p_main.Controls.Add(this.CmbCaneQuality);
            this.p_main.Controls.Add(this.txtHologramNo);
            this.p_main.Controls.Add(this.label6);
            this.p_main.Controls.Add(this.label17);
            this.p_main.Controls.Add(this.dtpD);
            this.p_main.Controls.Add(this.txtTokenNo);
            this.p_main.Controls.Add(this.txtCenterName);
            this.p_main.Controls.Add(this.txtVarietyCode);
            this.p_main.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.p_main.head_background = System.Drawing.Color.Black;
            this.p_main.head_font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_forecolor = System.Drawing.Color.White;
            this.p_main.head_height = 30;
            this.p_main.head_in_centre = false;
            this.p_main.head_text = "Cancel Weghment";
            this.p_main.Location = new System.Drawing.Point(269, 44);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(475, 550);
            this.p_main.TabIndex = 6;
            // 
            // txtTareTime
            // 
            this.txtTareTime.BackColor = System.Drawing.Color.White;
            this.txtTareTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareTime.Enabled = false;
            this.txtTareTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTareTime.Location = new System.Drawing.Point(113, 468);
            this.txtTareTime.Name = "txtTareTime";
            this.san_form1.Setrequiered(this.txtTareTime, false);
            this.san_form1.Setserial(this.txtTareTime, 0);
            this.txtTareTime.Size = new System.Drawing.Size(324, 23);
            this.txtTareTime.TabIndex = 176;
            this.txtTareTime.Visible = false;
            // 
            // lbltaretime
            // 
            this.lbltaretime.AutoSize = true;
            this.lbltaretime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lbltaretime.Location = new System.Drawing.Point(34, 470);
            this.lbltaretime.Name = "lbltaretime";
            this.san_form1.Setrequiered(this.lbltaretime, false);
            this.san_form1.Setserial(this.lbltaretime, 0);
            this.lbltaretime.Size = new System.Drawing.Size(67, 15);
            this.lbltaretime.TabIndex = 177;
            this.lbltaretime.Text = "Tare Time :";
            this.lbltaretime.Visible = false;
            // 
            // txtGrossTime
            // 
            this.txtGrossTime.BackColor = System.Drawing.Color.White;
            this.txtGrossTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossTime.Enabled = false;
            this.txtGrossTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGrossTime.Location = new System.Drawing.Point(112, 336);
            this.txtGrossTime.Name = "txtGrossTime";
            this.san_form1.Setrequiered(this.txtGrossTime, false);
            this.san_form1.Setserial(this.txtGrossTime, 0);
            this.txtGrossTime.Size = new System.Drawing.Size(324, 23);
            this.txtGrossTime.TabIndex = 176;
            this.txtGrossTime.Visible = false;
            // 
            // lblGrossTime
            // 
            this.lblGrossTime.AutoSize = true;
            this.lblGrossTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGrossTime.Location = new System.Drawing.Point(33, 338);
            this.lblGrossTime.Name = "lblGrossTime";
            this.san_form1.Setrequiered(this.lblGrossTime, false);
            this.san_form1.Setserial(this.lblGrossTime, 0);
            this.lblGrossTime.Size = new System.Drawing.Size(74, 15);
            this.lblGrossTime.TabIndex = 177;
            this.lblGrossTime.Text = "Gross Time :";
            this.lblGrossTime.Visible = false;
            // 
            // txtTokenTime
            // 
            this.txtTokenTime.BackColor = System.Drawing.Color.White;
            this.txtTokenTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenTime.Enabled = false;
            this.txtTokenTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTokenTime.Location = new System.Drawing.Point(113, 311);
            this.txtTokenTime.Name = "txtTokenTime";
            this.san_form1.Setrequiered(this.txtTokenTime, false);
            this.san_form1.Setserial(this.txtTokenTime, 0);
            this.txtTokenTime.Size = new System.Drawing.Size(324, 23);
            this.txtTokenTime.TabIndex = 174;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(32, 315);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(76, 15);
            this.label3.TabIndex = 175;
            this.label3.Text = "Token Time :";
            // 
            // panel9
            // 
            this.panel9.BackColor = System.Drawing.Color.White;
            this.panel9.Controls.Add(this.information_panel1);
            this.panel9.Location = new System.Drawing.Point(244, 388);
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
            // button1
            // 
            this.button1.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(266, 496);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(12, 0, 1, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(116, 44);
            this.button1.TabIndex = 26;
            this.button1.Text = "EXIT";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtTrollyNo
            // 
            this.txtTrollyNo.BackColor = System.Drawing.Color.White;
            this.txtTrollyNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrollyNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTrollyNo.Enabled = false;
            this.txtTrollyNo.Location = new System.Drawing.Point(113, 261);
            this.txtTrollyNo.MaxLength = 100;
            this.txtTrollyNo.Name = "txtTrollyNo";
            this.san_form1.Setrequiered(this.txtTrollyNo, false);
            this.san_form1.Setserial(this.txtTrollyNo, 0);
            this.txtTrollyNo.Size = new System.Drawing.Size(116, 23);
            this.txtTrollyNo.TabIndex = 16;
            // 
            // label41
            // 
            this.label41.AutoSize = true;
            this.label41.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label41.Location = new System.Drawing.Point(43, 38);
            this.label41.Name = "label41";
            this.san_form1.Setrequiered(this.label41, false);
            this.san_form1.Setserial(this.label41, 0);
            this.label41.Size = new System.Drawing.Size(66, 15);
            this.label41.TabIndex = 16;
            this.label41.Text = "Indent No:";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(261, 38);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(79, 15);
            this.label10.TabIndex = 22;
            this.label10.Text = "Indent Date :";
            // 
            // btnCancel
            // 
            this.btnCancel.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(127, 496);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Padding = new System.Windows.Forms.Padding(12, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnCancel, false);
            this.san_form1.Setserial(this.btnCancel, 0);
            this.btnCancel.Size = new System.Drawing.Size(116, 44);
            this.btnCancel.TabIndex = 25;
            this.btnCancel.Text = "Token Cancel";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // txtVillName
            // 
            this.txtVillName.BackColor = System.Drawing.Color.White;
            this.txtVillName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillName.Enabled = false;
            this.txtVillName.Location = new System.Drawing.Point(162, 85);
            this.txtVillName.Name = "txtVillName";
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(275, 23);
            this.txtVillName.TabIndex = 4;
            // 
            // lblGrossSlip
            // 
            this.lblGrossSlip.AutoSize = true;
            this.lblGrossSlip.Location = new System.Drawing.Point(23, 366);
            this.lblGrossSlip.Name = "lblGrossSlip";
            this.san_form1.Setrequiered(this.lblGrossSlip, false);
            this.san_form1.Setserial(this.lblGrossSlip, 0);
            this.lblGrossSlip.Size = new System.Drawing.Size(85, 15);
            this.lblGrossSlip.TabIndex = 63;
            this.lblGrossSlip.Text = "GrossSlip No. :";
            this.lblGrossSlip.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 88);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 25;
            this.label5.Text = "Village Code :";
            // 
            // lblGrWt
            // 
            this.lblGrWt.AutoSize = true;
            this.lblGrWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGrWt.Location = new System.Drawing.Point(24, 394);
            this.lblGrWt.Name = "lblGrWt";
            this.san_form1.Setrequiered(this.lblGrWt, false);
            this.san_form1.Setserial(this.lblGrWt, 0);
            this.lblGrWt.Size = new System.Drawing.Size(84, 15);
            this.lblGrWt.TabIndex = 62;
            this.lblGrWt.Text = "Gross Weight:";
            this.lblGrWt.Visible = false;
            // 
            // txtVillCode
            // 
            this.txtVillCode.BackColor = System.Drawing.Color.White;
            this.txtVillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillCode.Enabled = false;
            this.txtVillCode.Location = new System.Drawing.Point(113, 85);
            this.txtVillCode.Name = "txtVillCode";
            this.san_form1.Setrequiered(this.txtVillCode, false);
            this.san_form1.Setserial(this.txtVillCode, 0);
            this.txtVillCode.Size = new System.Drawing.Size(47, 23);
            this.txtVillCode.TabIndex = 3;
            // 
            // txtGGrossWt
            // 
            this.txtGGrossWt.BackColor = System.Drawing.Color.White;
            this.txtGGrossWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGGrossWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGGrossWt.Enabled = false;
            this.txtGGrossWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGGrossWt.Location = new System.Drawing.Point(113, 390);
            this.txtGGrossWt.Name = "txtGGrossWt";
            this.san_form1.Setrequiered(this.txtGGrossWt, false);
            this.san_form1.Setserial(this.txtGGrossWt, 0);
            this.txtGGrossWt.Size = new System.Drawing.Size(96, 23);
            this.txtGGrossWt.TabIndex = 22;
            this.txtGGrossWt.Text = "0.00";
            this.txtGGrossWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGGrossWt.Visible = false;
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BackColor = System.Drawing.Color.White;
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Location = new System.Drawing.Point(162, 110);
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(275, 23);
            this.txtGrowerName.TabIndex = 6;
            // 
            // txtJoonaWt
            // 
            this.txtJoonaWt.BackColor = System.Drawing.Color.White;
            this.txtJoonaWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJoonaWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtJoonaWt.Enabled = false;
            this.txtJoonaWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtJoonaWt.Location = new System.Drawing.Point(113, 416);
            this.txtJoonaWt.Name = "txtJoonaWt";
            this.san_form1.Setrequiered(this.txtJoonaWt, false);
            this.san_form1.Setserial(this.txtJoonaWt, 0);
            this.txtJoonaWt.Size = new System.Drawing.Size(96, 23);
            this.txtJoonaWt.TabIndex = 23;
            this.txtJoonaWt.Text = "0.00";
            this.txtJoonaWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtJoonaWt.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(21, 113);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(87, 15);
            this.label7.TabIndex = 28;
            this.label7.Text = "Grower Code :";
            // 
            // lblNetWt
            // 
            this.lblNetWt.AutoSize = true;
            this.lblNetWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNetWt.Location = new System.Drawing.Point(33, 446);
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
            this.txtNetWt.BackColor = System.Drawing.Color.White;
            this.txtNetWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNetWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNetWt.Enabled = false;
            this.txtNetWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNetWt.Location = new System.Drawing.Point(113, 442);
            this.txtNetWt.Name = "txtNetWt";
            this.san_form1.Setrequiered(this.txtNetWt, false);
            this.san_form1.Setserial(this.txtNetWt, 0);
            this.txtNetWt.Size = new System.Drawing.Size(96, 23);
            this.txtNetWt.TabIndex = 24;
            this.txtNetWt.Text = "0.00";
            this.txtNetWt.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtNetWt.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(51, 139);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(57, 15);
            this.label8.TabIndex = 30;
            this.label8.Text = "S/o,H/o :";
            // 
            // lblJoonaWt
            // 
            this.lblJoonaWt.AutoSize = true;
            this.lblJoonaWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblJoonaWt.Location = new System.Drawing.Point(23, 420);
            this.lblJoonaWt.Name = "lblJoonaWt";
            this.san_form1.Setrequiered(this.lblJoonaWt, false);
            this.san_form1.Setserial(this.lblJoonaWt, 0);
            this.lblJoonaWt.Size = new System.Drawing.Size(85, 15);
            this.lblJoonaWt.TabIndex = 60;
            this.lblJoonaWt.Text = "Joona Weight:";
            this.lblJoonaWt.Visible = false;
            // 
            // txtSoHo
            // 
            this.txtSoHo.BackColor = System.Drawing.Color.White;
            this.txtSoHo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoHo.Enabled = false;
            this.txtSoHo.Location = new System.Drawing.Point(113, 135);
            this.txtSoHo.Name = "txtSoHo";
            this.san_form1.Setrequiered(this.txtSoHo, false);
            this.san_form1.Setserial(this.txtSoHo, 0);
            this.txtSoHo.Size = new System.Drawing.Size(324, 23);
            this.txtSoHo.TabIndex = 7;
            // 
            // txtMillPurNo
            // 
            this.txtMillPurNo.BackColor = System.Drawing.Color.White;
            this.txtMillPurNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMillPurNo.Enabled = false;
            this.txtMillPurNo.Location = new System.Drawing.Point(321, 362);
            this.txtMillPurNo.Name = "txtMillPurNo";
            this.san_form1.Setrequiered(this.txtMillPurNo, false);
            this.san_form1.Setserial(this.txtMillPurNo, 0);
            this.txtMillPurNo.Size = new System.Drawing.Size(116, 23);
            this.txtMillPurNo.TabIndex = 21;
            this.txtMillPurNo.Visible = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(15, 190);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(93, 15);
            this.label11.TabIndex = 32;
            this.label11.Text = "Cane Category :";
            // 
            // lblMillPurNo
            // 
            this.lblMillPurNo.AutoSize = true;
            this.lblMillPurNo.Location = new System.Drawing.Point(235, 366);
            this.lblMillPurNo.Name = "lblMillPurNo";
            this.san_form1.Setrequiered(this.lblMillPurNo, false);
            this.san_form1.Setserial(this.lblMillPurNo, 0);
            this.lblMillPurNo.Size = new System.Drawing.Size(80, 15);
            this.lblMillPurNo.TabIndex = 56;
            this.lblMillPurNo.Text = "Mill Pur. No. :";
            this.lblMillPurNo.Visible = false;
            // 
            // txtSuppName
            // 
            this.txtSuppName.BackColor = System.Drawing.Color.White;
            this.txtSuppName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuppName.Enabled = false;
            this.txtSuppName.Location = new System.Drawing.Point(162, 160);
            this.txtSuppName.Name = "txtSuppName";
            this.san_form1.Setrequiered(this.txtSuppName, false);
            this.san_form1.Setserial(this.txtSuppName, 0);
            this.txtSuppName.Size = new System.Drawing.Size(275, 23);
            this.txtSuppName.TabIndex = 9;
            // 
            // txtGrossSlipNo
            // 
            this.txtGrossSlipNo.BackColor = System.Drawing.Color.White;
            this.txtGrossSlipNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossSlipNo.Enabled = false;
            this.txtGrossSlipNo.Location = new System.Drawing.Point(113, 362);
            this.txtGrossSlipNo.Name = "txtGrossSlipNo";
            this.san_form1.Setrequiered(this.txtGrossSlipNo, false);
            this.san_form1.Setserial(this.txtGrossSlipNo, 0);
            this.txtGrossSlipNo.Size = new System.Drawing.Size(116, 23);
            this.txtGrossSlipNo.TabIndex = 20;
            this.txtGrossSlipNo.Visible = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(9, 164);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(99, 15);
            this.label12.TabIndex = 35;
            this.label12.Text = "Mode of Supply :";
            // 
            // CmbCaneCategory
            // 
            this.CmbCaneCategory.BackColor = System.Drawing.Color.White;
            this.CmbCaneCategory.Enabled = false;
            this.CmbCaneCategory.FormattingEnabled = true;
            this.CmbCaneCategory.Location = new System.Drawing.Point(112, 186);
            this.CmbCaneCategory.Name = "CmbCaneCategory";
            this.san_form1.Setrequiered(this.CmbCaneCategory, false);
            this.san_form1.Setserial(this.CmbCaneCategory, 0);
            this.CmbCaneCategory.Size = new System.Drawing.Size(112, 23);
            this.CmbCaneCategory.TabIndex = 10;
            // 
            // txtModeOfSupp
            // 
            this.txtModeOfSupp.BackColor = System.Drawing.Color.White;
            this.txtModeOfSupp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeOfSupp.Enabled = false;
            this.txtModeOfSupp.Location = new System.Drawing.Point(113, 160);
            this.txtModeOfSupp.Name = "txtModeOfSupp";
            this.san_form1.Setrequiered(this.txtModeOfSupp, false);
            this.san_form1.Setserial(this.txtModeOfSupp, 0);
            this.txtModeOfSupp.Size = new System.Drawing.Size(47, 23);
            this.txtModeOfSupp.TabIndex = 8;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(21, 215);
            this.label19.Name = "label19";
            this.san_form1.Setrequiered(this.label19, false);
            this.san_form1.Setserial(this.label19, 0);
            this.label19.Size = new System.Drawing.Size(87, 15);
            this.label19.TabIndex = 52;
            this.label19.Text = "Plant/Ratoon :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(231, 190);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(83, 15);
            this.label13.TabIndex = 38;
            this.label13.Text = "Cane Quality :";
            // 
            // txtPlantID
            // 
            this.txtPlantID.BackColor = System.Drawing.Color.White;
            this.txtPlantID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlantID.Enabled = false;
            this.txtPlantID.Location = new System.Drawing.Point(113, 211);
            this.txtPlantID.MaxLength = 2;
            this.txtPlantID.Name = "txtPlantID";
            this.san_form1.Setrequiered(this.txtPlantID, false);
            this.san_form1.Setserial(this.txtPlantID, 0);
            this.txtPlantID.Size = new System.Drawing.Size(47, 23);
            this.txtPlantID.TabIndex = 12;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(55, 240);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(53, 15);
            this.label14.TabIndex = 40;
            this.label14.Text = "Variety :";
            // 
            // txtPlantName
            // 
            this.txtPlantName.BackColor = System.Drawing.Color.White;
            this.txtPlantName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPlantName.Enabled = false;
            this.txtPlantName.Location = new System.Drawing.Point(162, 211);
            this.txtPlantName.Name = "txtPlantName";
            this.san_form1.Setrequiered(this.txtPlantName, false);
            this.san_form1.Setserial(this.txtPlantName, 0);
            this.txtPlantName.Size = new System.Drawing.Size(275, 23);
            this.txtPlantName.TabIndex = 13;
            // 
            // txtVarietyName
            // 
            this.txtVarietyName.BackColor = System.Drawing.Color.White;
            this.txtVarietyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyName.Enabled = false;
            this.txtVarietyName.Location = new System.Drawing.Point(162, 236);
            this.txtVarietyName.Name = "txtVarietyName";
            this.san_form1.Setrequiered(this.txtVarietyName, false);
            this.san_form1.Setserial(this.txtVarietyName, 0);
            this.txtVarietyName.Size = new System.Drawing.Size(275, 23);
            this.txtVarietyName.TabIndex = 15;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(254, 265);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(61, 15);
            this.label15.TabIndex = 42;
            this.label15.Text = "Card No. :";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(43, 265);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(65, 15);
            this.label18.TabIndex = 49;
            this.label18.Text = "Trolly No. :";
            // 
            // txtBillNo
            // 
            this.txtBillNo.BackColor = System.Drawing.Color.White;
            this.txtBillNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillNo.Enabled = false;
            this.txtBillNo.Location = new System.Drawing.Point(321, 261);
            this.txtBillNo.MaxLength = 10;
            this.txtBillNo.Name = "txtBillNo";
            this.san_form1.Setrequiered(this.txtBillNo, false);
            this.san_form1.Setserial(this.txtBillNo, 0);
            this.txtBillNo.Size = new System.Drawing.Size(116, 23);
            this.txtBillNo.TabIndex = 17;
            // 
            // txtCenterCode
            // 
            this.txtCenterCode.BackColor = System.Drawing.Color.White;
            this.txtCenterCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterCode.Enabled = false;
            this.txtCenterCode.Location = new System.Drawing.Point(113, 60);
            this.txtCenterCode.Name = "txtCenterCode";
            this.san_form1.Setrequiered(this.txtCenterCode, false);
            this.san_form1.Setserial(this.txtCenterCode, 0);
            this.txtCenterCode.Size = new System.Drawing.Size(47, 23);
            this.txtCenterCode.TabIndex = 1;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(5, 290);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(103, 15);
            this.label16.TabIndex = 44;
            this.label16.Text = "Kachha TokenNo :";
            // 
            // CmbCaneQuality
            // 
            this.CmbCaneQuality.BackColor = System.Drawing.Color.White;
            this.CmbCaneQuality.Enabled = false;
            this.CmbCaneQuality.FormattingEnabled = true;
            this.CmbCaneQuality.Location = new System.Drawing.Point(321, 186);
            this.CmbCaneQuality.Name = "CmbCaneQuality";
            this.san_form1.Setrequiered(this.CmbCaneQuality, false);
            this.san_form1.Setserial(this.CmbCaneQuality, 0);
            this.CmbCaneQuality.Size = new System.Drawing.Size(116, 23);
            this.CmbCaneQuality.TabIndex = 11;
            // 
            // txtHologramNo
            // 
            this.txtHologramNo.BackColor = System.Drawing.Color.White;
            this.txtHologramNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHologramNo.Enabled = false;
            this.txtHologramNo.Location = new System.Drawing.Point(113, 286);
            this.txtHologramNo.MaxLength = 10;
            this.txtHologramNo.Name = "txtHologramNo";
            this.san_form1.Setrequiered(this.txtHologramNo, false);
            this.san_form1.Setserial(this.txtHologramNo, 0);
            this.txtHologramNo.Size = new System.Drawing.Size(116, 23);
            this.txtHologramNo.TabIndex = 18;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(56, 63);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(52, 15);
            this.label6.TabIndex = 14;
            this.label6.Text = "Centre :";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(247, 290);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(68, 15);
            this.label17.TabIndex = 46;
            this.label17.Text = "Token No. :";
            // 
            // dtpD
            // 
            this.dtpD.CustomFormat = "dd/MM/yyyy";
            this.dtpD.Enabled = false;
            this.dtpD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpD.Location = new System.Drawing.Point(345, 34);
            this.dtpD.Name = "dtpD";
            this.san_form1.Setrequiered(this.dtpD, false);
            this.san_form1.Setserial(this.dtpD, 0);
            this.dtpD.Size = new System.Drawing.Size(92, 23);
            this.dtpD.TabIndex = 1;
            // 
            // txtTokenNo
            // 
            this.txtTokenNo.BackColor = System.Drawing.Color.White;
            this.txtTokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenNo.Enabled = false;
            this.txtTokenNo.Location = new System.Drawing.Point(321, 286);
            this.txtTokenNo.Name = "txtTokenNo";
            this.san_form1.Setrequiered(this.txtTokenNo, false);
            this.san_form1.Setserial(this.txtTokenNo, 0);
            this.txtTokenNo.Size = new System.Drawing.Size(116, 23);
            this.txtTokenNo.TabIndex = 19;
            // 
            // txtCenterName
            // 
            this.txtCenterName.BackColor = System.Drawing.Color.White;
            this.txtCenterName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterName.Enabled = false;
            this.txtCenterName.Location = new System.Drawing.Point(162, 60);
            this.txtCenterName.Name = "txtCenterName";
            this.san_form1.Setrequiered(this.txtCenterName, false);
            this.san_form1.Setserial(this.txtCenterName, 0);
            this.txtCenterName.Size = new System.Drawing.Size(275, 23);
            this.txtCenterName.TabIndex = 2;
            // 
            // txtVarietyCode
            // 
            this.txtVarietyCode.BackColor = System.Drawing.Color.White;
            this.txtVarietyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyCode.Enabled = false;
            this.txtVarietyCode.Location = new System.Drawing.Point(113, 236);
            this.txtVarietyCode.MaxLength = 3;
            this.txtVarietyCode.Name = "txtVarietyCode";
            this.san_form1.Setrequiered(this.txtVarietyCode, false);
            this.san_form1.Setserial(this.txtVarietyCode, 0);
            this.txtVarietyCode.Size = new System.Drawing.Size(47, 23);
            this.txtVarietyCode.TabIndex = 14;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // PurchaseCancel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1250, 729);
            this.Controls.Add(this.p_main);
            this.Name = "PurchaseCancel";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Purchase Cancel";
            this.Load += new System.EventHandler(this.WeighmentsEnquiry_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.panel9.ResumeLayout(false);
            this.information_panel1.ResumeLayout(false);
            this.information_panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.Timer timer1;
        private UserManagement.UserActions userActions1;
        private sql_san.information_panel p_main;
        private System.Windows.Forms.TextBox txtIndNo;
        private System.Windows.Forms.Panel panel9;
        private sql_san.information_panel information_panel1;
        private System.Windows.Forms.Label lblWt;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtTrollyNo;
        private System.Windows.Forms.Label label41;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.TextBox txtVillName;
        private System.Windows.Forms.Label lblGrossSlip;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblGrWt;
        private System.Windows.Forms.TextBox txtVillCode;
        private System.Windows.Forms.TextBox txtGGrossWt;
        private System.Windows.Forms.TextBox txtGrowerName;
        private System.Windows.Forms.TextBox txtJoonaWt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblNetWt;
        private System.Windows.Forms.TextBox txtGrowerCode;
        private System.Windows.Forms.TextBox txtNetWt;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblJoonaWt;
        private System.Windows.Forms.TextBox txtSoHo;
        private System.Windows.Forms.TextBox txtMillPurNo;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblMillPurNo;
        private System.Windows.Forms.TextBox txtSuppName;
        private System.Windows.Forms.TextBox txtGrossSlipNo;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox CmbCaneCategory;
        private System.Windows.Forms.TextBox txtModeOfSupp;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtPlantID;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtPlantName;
        private System.Windows.Forms.TextBox txtVarietyName;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtBillNo;
        private System.Windows.Forms.TextBox txtCenterCode;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.ComboBox CmbCaneQuality;
        private System.Windows.Forms.TextBox txtHologramNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.DateTimePicker dtpD;
        private System.Windows.Forms.TextBox txtTokenNo;
        private System.Windows.Forms.TextBox txtCenterName;
        private System.Windows.Forms.TextBox txtVarietyCode;
        private System.Windows.Forms.TextBox txtTokenTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtGrossTime;
        private System.Windows.Forms.Label lblGrossTime;
        private System.Windows.Forms.TextBox txtTareTime;
        private System.Windows.Forms.Label lbltaretime;
        private System.Windows.Forms.ErrorProvider errorProvider1;
    }
}