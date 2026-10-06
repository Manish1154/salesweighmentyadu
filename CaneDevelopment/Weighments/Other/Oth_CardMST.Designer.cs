namespace CaneDevelopment.Weighments.Other
{
    partial class Oth_CardMST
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
            this.txtPressMudRef = new System.Windows.Forms.TextBox();
            this.txtDriverMobile = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblCardNo = new System.Windows.Forms.Label();
            this.btn_cardpunch = new System.Windows.Forms.Button();
            this.txtPartyCode = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtNarration = new System.Windows.Forms.TextBox();
            this.label17 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtSupOneTime = new System.Windows.Forms.TextBox();
            this.txtPartyName = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtLicenseNo = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtDL = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtTrans = new System.Windows.Forms.TextBox();
            this.txtTransOneTime = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtTranspoter = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cbVehicleType = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtChallanwt = new System.Windows.Forms.TextBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTruckNo = new System.Windows.Forms.TextBox();
            this.cbWtType = new System.Windows.Forms.ComboBox();
            this.cbGate = new System.Windows.Forms.ComboBox();
            this.cbItem = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.LblLastGateIN = new System.Windows.Forms.Label();
            this.cbActive = new System.Windows.Forms.CheckBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPressMudRef
            // 
            this.txtPressMudRef.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPressMudRef.Location = new System.Drawing.Point(153, 589);
            this.txtPressMudRef.MaxLength = 9;
            this.txtPressMudRef.Name = "txtPressMudRef";
            this.san_form1.Setrequiered(this.txtPressMudRef, false);
            this.san_form1.Setserial(this.txtPressMudRef, 0);
            this.txtPressMudRef.Size = new System.Drawing.Size(134, 20);
            this.txtPressMudRef.TabIndex = 8;
            this.txtPressMudRef.Visible = false;
            this.txtPressMudRef.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTruckNo_KeyPress);
            // 
            // txtDriverMobile
            // 
            this.txtDriverMobile.BackColor = System.Drawing.Color.White;
            this.txtDriverMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverMobile.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverMobile.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtDriverMobile.Location = new System.Drawing.Point(556, 111);
            this.txtDriverMobile.MaxLength = 10;
            this.txtDriverMobile.Name = "txtDriverMobile";
            this.san_form1.Setrequiered(this.txtDriverMobile, false);
            this.san_form1.Setserial(this.txtDriverMobile, 0);
            this.txtDriverMobile.Size = new System.Drawing.Size(144, 23);
            this.txtDriverMobile.TabIndex = 10;
            this.txtDriverMobile.TextChanged += new System.EventHandler(this.txtDriverMobile_TextChanged);
            this.txtDriverMobile.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDriverMobile_KeyDown);
            this.txtDriverMobile.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDriverMobile_KeyPress);
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(12, 34);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(924, 396);
            this.p_main.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.comboBox1);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cbActive);
            this.panel2.Controls.Add(this.lblCardNo);
            this.panel2.Controls.Add(this.btn_cardpunch);
            this.panel2.Controls.Add(this.txtPartyCode);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.txtNarration);
            this.panel2.Controls.Add(this.label17);
            this.panel2.Controls.Add(this.txtAddress);
            this.panel2.Controls.Add(this.label25);
            this.panel2.Controls.Add(this.txtSupOneTime);
            this.panel2.Controls.Add(this.txtPartyName);
            this.panel2.Controls.Add(this.label18);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Controls.Add(this.txtLicenseNo);
            this.panel2.Controls.Add(this.label14);
            this.panel2.Controls.Add(this.txtDL);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.txtTrans);
            this.panel2.Controls.Add(this.txtTransOneTime);
            this.panel2.Controls.Add(this.label19);
            this.panel2.Controls.Add(this.txtTranspoter);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.cbVehicleType);
            this.panel2.Controls.Add(this.label12);
            this.panel2.Controls.Add(this.txtChallanwt);
            this.panel2.Controls.Add(this.label21);
            this.panel2.Controls.Add(this.txtDriverMobile);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.txtDriverName);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Controls.Add(this.txtTruckNo);
            this.panel2.Controls.Add(this.cbWtType);
            this.panel2.Controls.Add(this.cbGate);
            this.panel2.Controls.Add(this.cbItem);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(918, 390);
            this.panel2.TabIndex = 0;
            // 
            // lblCardNo
            // 
            this.lblCardNo.AutoSize = true;
            this.lblCardNo.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.lblCardNo.Location = new System.Drawing.Point(696, 57);
            this.lblCardNo.Name = "lblCardNo";
            this.san_form1.Setrequiered(this.lblCardNo, false);
            this.san_form1.Setserial(this.lblCardNo, 0);
            this.lblCardNo.Size = new System.Drawing.Size(0, 19);
            this.lblCardNo.TabIndex = 145;
            // 
            // btn_cardpunch
            // 
            this.btn_cardpunch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cardpunch.Image = global::CaneDevelopment.Properties.Resources._080;
            this.btn_cardpunch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cardpunch.Location = new System.Drawing.Point(723, 5);
            this.btn_cardpunch.Name = "btn_cardpunch";
            this.san_form1.Setrequiered(this.btn_cardpunch, false);
            this.san_form1.Setserial(this.btn_cardpunch, 0);
            this.btn_cardpunch.Size = new System.Drawing.Size(130, 50);
            this.btn_cardpunch.TabIndex = 144;
            this.btn_cardpunch.Text = "Punch Card To\r\n Card Reader";
            this.btn_cardpunch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_cardpunch.UseVisualStyleBackColor = true;
            this.btn_cardpunch.Click += new System.EventHandler(this.btn_cardpunch_Click);
            // 
            // txtPartyCode
            // 
            this.txtPartyCode.BackColor = System.Drawing.Color.White;
            this.txtPartyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtPartyCode.Location = new System.Drawing.Point(138, 191);
            this.txtPartyCode.MaxLength = 6;
            this.txtPartyCode.Name = "txtPartyCode";
            this.txtPartyCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtPartyCode, false);
            this.san_form1.Setserial(this.txtPartyCode, 0);
            this.txtPartyCode.Size = new System.Drawing.Size(70, 23);
            this.txtPartyCode.TabIndex = 15;
            this.txtPartyCode.TextChanged += new System.EventHandler(this.txtPartyCode_TextChanged);
            this.txtPartyCode.DoubleClick += new System.EventHandler(this.txtPartyCode_DoubleClick);
            this.txtPartyCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPartyCode_KeyDown);
            this.txtPartyCode.Leave += new System.EventHandler(this.txtPartyCode_Leave);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(457, 273);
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
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(360, 273);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(13, 0, 13, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 21;
            this.btnSave.Text = "&Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtNarration
            // 
            this.txtNarration.BackColor = System.Drawing.Color.White;
            this.txtNarration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNarration.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNarration.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtNarration.Location = new System.Drawing.Point(138, 218);
            this.txtNarration.MaxLength = 50;
            this.txtNarration.Name = "txtNarration";
            this.san_form1.Setrequiered(this.txtNarration, false);
            this.san_form1.Setserial(this.txtNarration, 0);
            this.txtNarration.Size = new System.Drawing.Size(274, 23);
            this.txtNarration.TabIndex = 18;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label17.Location = new System.Drawing.Point(78, 222);
            this.label17.Name = "label17";
            this.san_form1.Setrequiered(this.label17, false);
            this.san_form1.Setserial(this.label17, 0);
            this.label17.Size = new System.Drawing.Size(56, 15);
            this.label17.TabIndex = 143;
            this.label17.Text = "Remark :";
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAddress.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtAddress.Location = new System.Drawing.Point(556, 164);
            this.txtAddress.MaxLength = 25;
            this.txtAddress.Name = "txtAddress";
            this.san_form1.Setrequiered(this.txtAddress, false);
            this.san_form1.Setserial(this.txtAddress, 0);
            this.txtAddress.Size = new System.Drawing.Size(312, 23);
            this.txtAddress.TabIndex = 14;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label25.Location = new System.Drawing.Point(420, 168);
            this.label25.Name = "label25";
            this.san_form1.Setrequiered(this.label25, false);
            this.san_form1.Setserial(this.label25, 0);
            this.label25.Size = new System.Drawing.Size(132, 15);
            this.label25.TabIndex = 141;
            this.label25.Text = "SOURCE/DESTINATION:";
            // 
            // txtSupOneTime
            // 
            this.txtSupOneTime.BackColor = System.Drawing.Color.White;
            this.txtSupOneTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSupOneTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSupOneTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtSupOneTime.Location = new System.Drawing.Point(557, 191);
            this.txtSupOneTime.MaxLength = 50;
            this.txtSupOneTime.Name = "txtSupOneTime";
            this.san_form1.Setrequiered(this.txtSupOneTime, false);
            this.san_form1.Setserial(this.txtSupOneTime, 0);
            this.txtSupOneTime.Size = new System.Drawing.Size(311, 23);
            this.txtSupOneTime.TabIndex = 17;
            // 
            // txtPartyName
            // 
            this.txtPartyName.BackColor = System.Drawing.Color.White;
            this.txtPartyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyName.Enabled = false;
            this.txtPartyName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtPartyName.Location = new System.Drawing.Point(212, 191);
            this.txtPartyName.MaxLength = 30;
            this.txtPartyName.Name = "txtPartyName";
            this.san_form1.Setrequiered(this.txtPartyName, false);
            this.san_form1.Setserial(this.txtPartyName, 0);
            this.txtPartyName.Size = new System.Drawing.Size(203, 23);
            this.txtPartyName.TabIndex = 16;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label18.Location = new System.Drawing.Point(424, 195);
            this.label18.Name = "label18";
            this.san_form1.Setrequiered(this.label18, false);
            this.san_form1.Setserial(this.label18, 0);
            this.label18.Size = new System.Drawing.Size(129, 15);
            this.label18.TabIndex = 139;
            this.label18.Text = "SUPP./CUST. OneTime:";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label16.Location = new System.Drawing.Point(8, 195);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(127, 15);
            this.label16.TabIndex = 139;
            this.label16.Text = "SUPPLIER/CUSTOMER:";
            // 
            // txtLicenseNo
            // 
            this.txtLicenseNo.BackColor = System.Drawing.Color.White;
            this.txtLicenseNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLicenseNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtLicenseNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtLicenseNo.Location = new System.Drawing.Point(138, 32);
            this.txtLicenseNo.MaxLength = 30;
            this.txtLicenseNo.Name = "txtLicenseNo";
            this.txtLicenseNo.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtLicenseNo, false);
            this.san_form1.Setserial(this.txtLicenseNo, 0);
            this.txtLicenseNo.Size = new System.Drawing.Size(274, 23);
            this.txtLicenseNo.TabIndex = 2;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(61, 36);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(73, 15);
            this.label14.TabIndex = 136;
            this.label14.Text = "License No :";
            // 
            // txtDL
            // 
            this.txtDL.BackColor = System.Drawing.Color.White;
            this.txtDL.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDL.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDL.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtDL.Location = new System.Drawing.Point(138, 138);
            this.txtDL.MaxLength = 30;
            this.txtDL.Name = "txtDL";
            this.san_form1.Setrequiered(this.txtDL, false);
            this.san_form1.Setserial(this.txtDL, 0);
            this.txtDL.Size = new System.Drawing.Size(274, 23);
            this.txtDL.TabIndex = 11;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(69, 142);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(65, 15);
            this.label10.TabIndex = 132;
            this.label10.Text = "Driver DL :";
            // 
            // txtTrans
            // 
            this.txtTrans.BackColor = System.Drawing.Color.White;
            this.txtTrans.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrans.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTrans.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTrans.Location = new System.Drawing.Point(138, 84);
            this.txtTrans.MaxLength = 9;
            this.txtTrans.Name = "txtTrans";
            this.san_form1.Setrequiered(this.txtTrans, false);
            this.san_form1.Setserial(this.txtTrans, 0);
            this.txtTrans.Size = new System.Drawing.Size(70, 23);
            this.txtTrans.TabIndex = 6;
            this.txtTrans.TextChanged += new System.EventHandler(this.txtTrans_TextChanged);
            this.txtTrans.DoubleClick += new System.EventHandler(this.txtTrans_DoubleClick);
            this.txtTrans.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTrans_KeyDown);
            this.txtTrans.Leave += new System.EventHandler(this.txtTrans_Leave);
            // 
            // txtTransOneTime
            // 
            this.txtTransOneTime.BackColor = System.Drawing.Color.White;
            this.txtTransOneTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransOneTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTransOneTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTransOneTime.Location = new System.Drawing.Point(556, 84);
            this.txtTransOneTime.MaxLength = 50;
            this.txtTransOneTime.Name = "txtTransOneTime";
            this.san_form1.Setrequiered(this.txtTransOneTime, false);
            this.san_form1.Setserial(this.txtTransOneTime, 0);
            this.txtTransOneTime.Size = new System.Drawing.Size(312, 23);
            this.txtTransOneTime.TabIndex = 8;
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label19.Location = new System.Drawing.Point(429, 88);
            this.label19.Name = "label19";
            this.san_form1.Setrequiered(this.label19, false);
            this.san_form1.Setserial(this.label19, 0);
            this.label19.Size = new System.Drawing.Size(123, 15);
            this.label19.TabIndex = 132;
            this.label19.Text = "Transpoter OneTime:";
            // 
            // txtTranspoter
            // 
            this.txtTranspoter.BackColor = System.Drawing.Color.White;
            this.txtTranspoter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTranspoter.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTranspoter.Enabled = false;
            this.txtTranspoter.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTranspoter.Location = new System.Drawing.Point(212, 84);
            this.txtTranspoter.MaxLength = 30;
            this.txtTranspoter.Name = "txtTranspoter";
            this.san_form1.Setrequiered(this.txtTranspoter, false);
            this.san_form1.Setserial(this.txtTranspoter, 0);
            this.txtTranspoter.Size = new System.Drawing.Size(203, 23);
            this.txtTranspoter.TabIndex = 7;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(61, 88);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(73, 15);
            this.label9.TabIndex = 132;
            this.label9.Text = "Transpoter :";
            // 
            // cbVehicleType
            // 
            this.cbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbVehicleType.FormattingEnabled = true;
            this.cbVehicleType.Location = new System.Drawing.Point(138, 164);
            this.cbVehicleType.Name = "cbVehicleType";
            this.san_form1.Setrequiered(this.cbVehicleType, false);
            this.san_form1.Setserial(this.cbVehicleType, 0);
            this.cbVehicleType.Size = new System.Drawing.Size(273, 23);
            this.cbVehicleType.TabIndex = 13;
            this.cbVehicleType.SelectedIndexChanged += new System.EventHandler(this.cbVehicleType_SelectedIndexChanged);
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(53, 168);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(82, 15);
            this.label12.TabIndex = 129;
            this.label12.Text = "Vehicle Type :";
            this.label12.Click += new System.EventHandler(this.label12_Click);
            // 
            // txtChallanwt
            // 
            this.txtChallanwt.BackColor = System.Drawing.Color.White;
            this.txtChallanwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChallanwt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtChallanwt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtChallanwt.Location = new System.Drawing.Point(557, 218);
            this.txtChallanwt.MaxLength = 5;
            this.txtChallanwt.Name = "txtChallanwt";
            this.san_form1.Setrequiered(this.txtChallanwt, false);
            this.san_form1.Setserial(this.txtChallanwt, 0);
            this.txtChallanwt.Size = new System.Drawing.Size(94, 23);
            this.txtChallanwt.TabIndex = 19;
            this.txtChallanwt.TextChanged += new System.EventHandler(this.txtChallanwt_TextChanged);
            this.txtChallanwt.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtDriverMobile_KeyDown);
            this.txtChallanwt.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDriverMobile_KeyPress);
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label21.Location = new System.Drawing.Point(460, 222);
            this.label21.Name = "label21";
            this.san_form1.Setrequiered(this.label21, false);
            this.san_form1.Setserial(this.label21, 0);
            this.label21.Size = new System.Drawing.Size(93, 15);
            this.label21.TabIndex = 109;
            this.label21.Text = "ChallanWeight :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(466, 115);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(86, 15);
            this.label8.TabIndex = 109;
            this.label8.Text = "DriverMobile :";
            // 
            // txtDriverName
            // 
            this.txtDriverName.BackColor = System.Drawing.Color.White;
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtDriverName.Location = new System.Drawing.Point(138, 111);
            this.txtDriverName.MaxLength = 30;
            this.txtDriverName.Name = "txtDriverName";
            this.san_form1.Setrequiered(this.txtDriverName, false);
            this.san_form1.Setserial(this.txtDriverName, 0);
            this.txtDriverName.Size = new System.Drawing.Size(274, 23);
            this.txtDriverName.TabIndex = 9;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(53, 115);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(81, 15);
            this.label11.TabIndex = 109;
            this.label11.Text = "DriverName :";
            // 
            // txtTruckNo
            // 
            this.txtTruckNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTruckNo.Location = new System.Drawing.Point(556, 138);
            this.txtTruckNo.MaxLength = 10;
            this.txtTruckNo.Name = "txtTruckNo";
            this.san_form1.Setrequiered(this.txtTruckNo, false);
            this.san_form1.Setserial(this.txtTruckNo, 0);
            this.txtTruckNo.Size = new System.Drawing.Size(152, 23);
            this.txtTruckNo.TabIndex = 12;
            this.txtTruckNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTruckNo_KeyPress);
            // 
            // cbWtType
            // 
            this.cbWtType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWtType.Enabled = false;
            this.cbWtType.FormattingEnabled = true;
            this.cbWtType.Items.AddRange(new object[] {
            "Outward",
            "Inward"});
            this.cbWtType.Location = new System.Drawing.Point(556, 32);
            this.cbWtType.Name = "cbWtType";
            this.san_form1.Setrequiered(this.cbWtType, false);
            this.san_form1.Setserial(this.cbWtType, 0);
            this.cbWtType.Size = new System.Drawing.Size(144, 23);
            this.cbWtType.TabIndex = 3;
            // 
            // cbGate
            // 
            this.cbGate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbGate.FormattingEnabled = true;
            this.cbGate.Items.AddRange(new object[] {
            "GATE – 1",
            "GATE – 2"});
            this.cbGate.Location = new System.Drawing.Point(138, 58);
            this.cbGate.Name = "cbGate";
            this.san_form1.Setrequiered(this.cbGate, false);
            this.san_form1.Setserial(this.cbGate, 0);
            this.cbGate.Size = new System.Drawing.Size(144, 23);
            this.cbGate.TabIndex = 5;
            this.cbGate.SelectedIndexChanged += new System.EventHandler(this.cbItem_SelectedIndexChanged);
            // 
            // cbItem
            // 
            this.cbItem.FormattingEnabled = true;
            this.cbItem.Location = new System.Drawing.Point(138, 4);
            this.cbItem.Name = "cbItem";
            this.san_form1.Setrequiered(this.cbItem, false);
            this.san_form1.Setserial(this.cbItem, 0);
            this.cbItem.Size = new System.Drawing.Size(312, 23);
            this.cbItem.TabIndex = 1;
            this.cbItem.SelectedIndexChanged += new System.EventHandler(this.cbItem_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(475, 142);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(77, 15);
            this.label3.TabIndex = 39;
            this.label3.Text = "Vehicle NO. :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(439, 36);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(113, 15);
            this.label2.TabIndex = 39;
            this.label2.Text = "Weightment Type :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(94, 62);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(40, 15);
            this.label15.TabIndex = 39;
            this.label15.Text = "Gate :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(74, 8);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(60, 15);
            this.label5.TabIndex = 39;
            this.label5.Text = "Material :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(32, 593);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(103, 13);
            this.label7.TabIndex = 39;
            this.label7.Text = "PressMud Ref. No. :";
            this.label7.Visible = false;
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
            this.san_form1.num_fields = new sql_san.numberfields[0];
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // LblLastGateIN
            // 
            this.LblLastGateIN.AutoSize = true;
            this.LblLastGateIN.BackColor = System.Drawing.Color.Lime;
            this.LblLastGateIN.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.LblLastGateIN.Location = new System.Drawing.Point(20, 499);
            this.LblLastGateIN.Name = "LblLastGateIN";
            this.san_form1.Setrequiered(this.LblLastGateIN, false);
            this.san_form1.Setserial(this.LblLastGateIN, 0);
            this.LblLastGateIN.Size = new System.Drawing.Size(0, 18);
            this.LblLastGateIN.TabIndex = 151;
            // 
            // cbActive
            // 
            this.cbActive.AutoSize = true;
            this.cbActive.Location = new System.Drawing.Point(700, 222);
            this.cbActive.Name = "cbActive";
            this.san_form1.Setrequiered(this.cbActive, false);
            this.san_form1.Setserial(this.cbActive, 0);
            this.cbActive.Size = new System.Drawing.Size(68, 19);
            this.cbActive.TabIndex = 146;
            this.cbActive.Text = "IsActive";
            this.cbActive.UseVisualStyleBackColor = true;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(138, 244);
            this.comboBox1.Name = "comboBox1";
            this.san_form1.Setrequiered(this.comboBox1, false);
            this.san_form1.Setserial(this.comboBox1, 0);
            this.comboBox1.Size = new System.Drawing.Size(273, 23);
            this.comboBox1.TabIndex = 147;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(51, 248);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(83, 15);
            this.label4.TabIndex = 148;
            this.label4.Text = "Ref. Material :";
            // 
            // Oth_CardMST
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1366, 745);
            this.Controls.Add(this.LblLastGateIN);
            this.Controls.Add(this.p_main);
            this.Controls.Add(this.txtPressMudRef);
            this.Controls.Add(this.label7);
            this.Name = "Oth_CardMST";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Gate Pass";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Oth_GatePass_FormClosing);
            this.Load += new System.EventHandler(this.Oth_GatePass_Load);
            this.Controls.SetChildIndex(this.label7, 0);
            this.Controls.SetChildIndex(this.txtPressMudRef, 0);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.Controls.SetChildIndex(this.LblLastGateIN, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cbItem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbWtType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTruckNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.TextBox txtPressMudRef;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtDriverMobile;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cbVehicleType;
        private System.Windows.Forms.TextBox txtTranspoter;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtDL;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtLicenseNo;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cbGate;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTrans;
        private System.Windows.Forms.TextBox txtPartyName;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtPartyCode;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtNarration;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox txtSupOneTime;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtTransOneTime;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtChallanwt;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label LblLastGateIN;
        private System.Windows.Forms.Button btn_cardpunch;
        private System.Windows.Forms.Label lblCardNo;
        private System.Windows.Forms.CheckBox cbActive;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Label label4;
    }
}