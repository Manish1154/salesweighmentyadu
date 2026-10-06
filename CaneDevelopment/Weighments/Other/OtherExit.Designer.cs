namespace CaneDevelopment.Weighment
{
    partial class OtherExit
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(OtherExit));
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel3 = new System.Windows.Forms.Panel();
            this.btn_cardpunch = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtCardNo = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.txtTareTime = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtTareDT = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtGrossTime = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtGrossDT = new System.Windows.Forms.TextBox();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtNarration = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtTruck = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTokenDT = new System.Windows.Forms.TextBox();
            this.txtTokenTime = new System.Windows.Forms.TextBox();
            this.txtTokenNo = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtFinalWt = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtGrossWt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTareWt = new System.Windows.Forms.TextBox();
            this.txtPartyName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtPartyCode = new System.Windows.Forms.TextBox();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbWmntType = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.lblTokenTime = new System.Windows.Forms.Label();
            this.lblTokenNo = new System.Windows.Forms.Label();
            this.lblTokenDate = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.panel4 = new System.Windows.Forms.Panel();
            this.lblPort = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.videoView1 = new LibVLCSharp.WinForms.VideoView();
            this.btnExit = new CaneDevelopment.Delete();
            this.btnProceed = new CaneDevelopment.Savebtn();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).BeginInit();
            this.SuspendLayout();
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(39, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(788, 476);
            this.panel2.TabIndex = 1;
            this.panel2.Visible = false;
            // 
            // panel3
            // 
            this.panel3.Controls.Add(this.btn_cardpunch);
            this.panel3.Controls.Add(this.btnExit);
            this.panel3.Controls.Add(this.btnProceed);
            this.panel3.Controls.Add(this.groupBox2);
            this.panel3.Location = new System.Drawing.Point(5, 4);
            this.panel3.Name = "panel3";
            this.san_form1.Setrequiered(this.panel3, false);
            this.san_form1.Setserial(this.panel3, 0);
            this.panel3.Size = new System.Drawing.Size(780, 463);
            this.panel3.TabIndex = 0;
            // 
            // btn_cardpunch
            // 
            this.btn_cardpunch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cardpunch.Image = global::CaneDevelopment.Properties.Resources._080;
            this.btn_cardpunch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cardpunch.Location = new System.Drawing.Point(129, 345);
            this.btn_cardpunch.Name = "btn_cardpunch";
            this.san_form1.Setrequiered(this.btn_cardpunch, false);
            this.san_form1.Setserial(this.btn_cardpunch, 0);
            this.btn_cardpunch.Size = new System.Drawing.Size(109, 50);
            this.btn_cardpunch.TabIndex = 2;
            this.btn_cardpunch.Text = "Read TAG";
            this.btn_cardpunch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_cardpunch.UseVisualStyleBackColor = true;
            this.btn_cardpunch.Click += new System.EventHandler(this.btn_cardpunch_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtCardNo);
            this.groupBox2.Controls.Add(this.label16);
            this.groupBox2.Controls.Add(this.txtTareTime);
            this.groupBox2.Controls.Add(this.label15);
            this.groupBox2.Controls.Add(this.txtTareDT);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.txtGrossTime);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.txtGrossDT);
            this.groupBox2.Controls.Add(this.txtDriverName);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.txtNarration);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtAddress);
            this.groupBox2.Controls.Add(this.label25);
            this.groupBox2.Controls.Add(this.txtTruck);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtTokenDT);
            this.groupBox2.Controls.Add(this.txtTokenTime);
            this.groupBox2.Controls.Add(this.txtTokenNo);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtFinalWt);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.txtGrossWt);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtTareWt);
            this.groupBox2.Controls.Add(this.txtPartyName);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txtItemName);
            this.groupBox2.Controls.Add(this.txtPartyCode);
            this.groupBox2.Controls.Add(this.txtItemCode);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.cbWmntType);
            this.groupBox2.Controls.Add(this.label23);
            this.groupBox2.Controls.Add(this.lblTokenTime);
            this.groupBox2.Controls.Add(this.lblTokenNo);
            this.groupBox2.Controls.Add(this.lblTokenDate);
            this.groupBox2.Enabled = false;
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(6, 11);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(771, 324);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // txtCardNo
            // 
            this.txtCardNo.Location = new System.Drawing.Point(306, 126);
            this.txtCardNo.Name = "txtCardNo";
            this.san_form1.Setrequiered(this.txtCardNo, false);
            this.san_form1.Setserial(this.txtCardNo, 0);
            this.txtCardNo.Size = new System.Drawing.Size(459, 27);
            this.txtCardNo.TabIndex = 162;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label16.Location = new System.Drawing.Point(445, 104);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(64, 17);
            this.label16.TabIndex = 161;
            this.label16.Text = "Tare Time";
            // 
            // txtTareTime
            // 
            this.txtTareTime.BackColor = System.Drawing.Color.White;
            this.txtTareTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTareTime.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTareTime.Location = new System.Drawing.Point(514, 100);
            this.txtTareTime.MaxLength = 4;
            this.txtTareTime.Name = "txtTareTime";
            this.san_form1.Setrequiered(this.txtTareTime, false);
            this.san_form1.Setserial(this.txtTareTime, 0);
            this.txtTareTime.Size = new System.Drawing.Size(106, 24);
            this.txtTareTime.TabIndex = 133;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label15.Location = new System.Drawing.Point(241, 104);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(64, 17);
            this.label15.TabIndex = 160;
            this.label15.Text = "Tare Date";
            // 
            // txtTareDT
            // 
            this.txtTareDT.BackColor = System.Drawing.Color.White;
            this.txtTareDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareDT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTareDT.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTareDT.Location = new System.Drawing.Point(305, 100);
            this.txtTareDT.MaxLength = 10;
            this.txtTareDT.Name = "txtTareDT";
            this.san_form1.Setrequiered(this.txtTareDT, false);
            this.san_form1.Setserial(this.txtTareDT, 0);
            this.txtTareDT.Size = new System.Drawing.Size(106, 24);
            this.txtTareDT.TabIndex = 130;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(436, 78);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(73, 17);
            this.label14.TabIndex = 159;
            this.label14.Text = "Gross Time";
            // 
            // txtGrossTime
            // 
            this.txtGrossTime.BackColor = System.Drawing.Color.White;
            this.txtGrossTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrossTime.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtGrossTime.Location = new System.Drawing.Point(514, 74);
            this.txtGrossTime.MaxLength = 4;
            this.txtGrossTime.Name = "txtGrossTime";
            this.san_form1.Setrequiered(this.txtGrossTime, false);
            this.san_form1.Setserial(this.txtGrossTime, 0);
            this.txtGrossTime.Size = new System.Drawing.Size(106, 24);
            this.txtGrossTime.TabIndex = 128;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(232, 78);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(73, 17);
            this.label13.TabIndex = 158;
            this.label13.Text = "Gross Date";
            // 
            // txtGrossDT
            // 
            this.txtGrossDT.BackColor = System.Drawing.Color.White;
            this.txtGrossDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossDT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrossDT.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtGrossDT.Location = new System.Drawing.Point(305, 74);
            this.txtGrossDT.MaxLength = 10;
            this.txtGrossDT.Name = "txtGrossDT";
            this.san_form1.Setrequiered(this.txtGrossDT, false);
            this.san_form1.Setserial(this.txtGrossDT, 0);
            this.txtGrossDT.Size = new System.Drawing.Size(106, 24);
            this.txtGrossDT.TabIndex = 127;
            // 
            // txtDriverName
            // 
            this.txtDriverName.BackColor = System.Drawing.Color.White;
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverName.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtDriverName.Location = new System.Drawing.Point(115, 261);
            this.txtDriverName.MaxLength = 20;
            this.txtDriverName.Name = "txtDriverName";
            this.san_form1.Setrequiered(this.txtDriverName, false);
            this.san_form1.Setserial(this.txtDriverName, 0);
            this.txtDriverName.Size = new System.Drawing.Size(295, 24);
            this.txtDriverName.TabIndex = 140;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(29, 265);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(78, 17);
            this.label11.TabIndex = 155;
            this.label11.Text = "DriverName";
            // 
            // txtNarration
            // 
            this.txtNarration.BackColor = System.Drawing.Color.White;
            this.txtNarration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNarration.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNarration.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtNarration.Location = new System.Drawing.Point(116, 235);
            this.txtNarration.MaxLength = 30;
            this.txtNarration.Name = "txtNarration";
            this.san_form1.Setrequiered(this.txtNarration, false);
            this.san_form1.Setserial(this.txtNarration, 0);
            this.txtNarration.Size = new System.Drawing.Size(294, 24);
            this.txtNarration.TabIndex = 139;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(42, 239);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(65, 17);
            this.label3.TabIndex = 156;
            this.label3.Text = "Narration";
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAddress.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtAddress.Location = new System.Drawing.Point(116, 209);
            this.txtAddress.MaxLength = 20;
            this.txtAddress.Name = "txtAddress";
            this.san_form1.Setrequiered(this.txtAddress, false);
            this.san_form1.Setserial(this.txtAddress, 0);
            this.txtAddress.Size = new System.Drawing.Size(294, 24);
            this.txtAddress.TabIndex = 138;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label25.Location = new System.Drawing.Point(51, 213);
            this.label25.Name = "label25";
            this.san_form1.Setrequiered(this.label25, false);
            this.san_form1.Setserial(this.label25, 0);
            this.label25.Size = new System.Drawing.Size(56, 17);
            this.label25.TabIndex = 157;
            this.label25.Text = "Address";
            // 
            // txtTruck
            // 
            this.txtTruck.BackColor = System.Drawing.Color.White;
            this.txtTruck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTruck.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTruck.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTruck.Location = new System.Drawing.Point(305, 19);
            this.txtTruck.MaxLength = 12;
            this.txtTruck.Name = "txtTruck";
            this.san_form1.Setrequiered(this.txtTruck, false);
            this.san_form1.Setserial(this.txtTruck, 0);
            this.txtTruck.Size = new System.Drawing.Size(106, 24);
            this.txtTruck.TabIndex = 120;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(241, 23);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(64, 17);
            this.label2.TabIndex = 154;
            this.label2.Text = "Truck No.";
            // 
            // txtTokenDT
            // 
            this.txtTokenDT.BackColor = System.Drawing.Color.White;
            this.txtTokenDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenDT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTokenDT.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTokenDT.Location = new System.Drawing.Point(305, 48);
            this.txtTokenDT.MaxLength = 10;
            this.txtTokenDT.Name = "txtTokenDT";
            this.san_form1.Setrequiered(this.txtTokenDT, false);
            this.san_form1.Setserial(this.txtTokenDT, 0);
            this.txtTokenDT.Size = new System.Drawing.Size(106, 24);
            this.txtTokenDT.TabIndex = 122;
            // 
            // txtTokenTime
            // 
            this.txtTokenTime.BackColor = System.Drawing.Color.White;
            this.txtTokenTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTokenTime.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTokenTime.Location = new System.Drawing.Point(514, 48);
            this.txtTokenTime.MaxLength = 4;
            this.txtTokenTime.Name = "txtTokenTime";
            this.san_form1.Setrequiered(this.txtTokenTime, false);
            this.san_form1.Setserial(this.txtTokenTime, 0);
            this.txtTokenTime.Size = new System.Drawing.Size(106, 24);
            this.txtTokenTime.TabIndex = 123;
            // 
            // txtTokenNo
            // 
            this.txtTokenNo.BackColor = System.Drawing.Color.White;
            this.txtTokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTokenNo.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTokenNo.Location = new System.Drawing.Point(116, 48);
            this.txtTokenNo.MaxLength = 12;
            this.txtTokenNo.Name = "txtTokenNo";
            this.san_form1.Setrequiered(this.txtTokenNo, false);
            this.san_form1.Setserial(this.txtTokenNo, 0);
            this.txtTokenNo.Size = new System.Drawing.Size(106, 24);
            this.txtTokenNo.TabIndex = 121;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(253, 132);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(47, 17);
            this.label8.TabIndex = 153;
            this.label8.Text = "TAG ID";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(30, 132);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(81, 17);
            this.label6.TabIndex = 153;
            this.label6.Text = "Final Weight";
            // 
            // txtFinalWt
            // 
            this.txtFinalWt.BackColor = System.Drawing.Color.White;
            this.txtFinalWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFinalWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFinalWt.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtFinalWt.Location = new System.Drawing.Point(116, 128);
            this.txtFinalWt.MaxLength = 12;
            this.txtFinalWt.Name = "txtFinalWt";
            this.san_form1.Setrequiered(this.txtFinalWt, false);
            this.san_form1.Setserial(this.txtFinalWt, 0);
            this.txtFinalWt.Size = new System.Drawing.Size(106, 24);
            this.txtFinalWt.TabIndex = 135;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(19, 78);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(88, 17);
            this.label5.TabIndex = 152;
            this.label5.Text = "Gross Weight";
            // 
            // txtGrossWt
            // 
            this.txtGrossWt.BackColor = System.Drawing.Color.White;
            this.txtGrossWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrossWt.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtGrossWt.Location = new System.Drawing.Point(116, 74);
            this.txtGrossWt.MaxLength = 12;
            this.txtGrossWt.Name = "txtGrossWt";
            this.san_form1.Setrequiered(this.txtGrossWt, false);
            this.san_form1.Setserial(this.txtGrossWt, 0);
            this.txtGrossWt.Size = new System.Drawing.Size(106, 24);
            this.txtGrossWt.TabIndex = 125;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(28, 104);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(79, 17);
            this.label4.TabIndex = 151;
            this.label4.Text = "Tare Weight";
            // 
            // txtTareWt
            // 
            this.txtTareWt.BackColor = System.Drawing.Color.White;
            this.txtTareWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTareWt.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTareWt.Location = new System.Drawing.Point(116, 100);
            this.txtTareWt.MaxLength = 12;
            this.txtTareWt.Name = "txtTareWt";
            this.san_form1.Setrequiered(this.txtTareWt, false);
            this.san_form1.Setserial(this.txtTareWt, 0);
            this.txtTareWt.Size = new System.Drawing.Size(106, 24);
            this.txtTareWt.TabIndex = 129;
            // 
            // txtPartyName
            // 
            this.txtPartyName.BackColor = System.Drawing.Color.White;
            this.txtPartyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyName.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtPartyName.Location = new System.Drawing.Point(223, 182);
            this.txtPartyName.MaxLength = 50;
            this.txtPartyName.Name = "txtPartyName";
            this.san_form1.Setrequiered(this.txtPartyName, false);
            this.san_form1.Setserial(this.txtPartyName, 0);
            this.txtPartyName.Size = new System.Drawing.Size(187, 24);
            this.txtPartyName.TabIndex = 137;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(68, 186);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(39, 17);
            this.label9.TabIndex = 150;
            this.label9.Text = "Party";
            // 
            // txtItemName
            // 
            this.txtItemName.BackColor = System.Drawing.Color.White;
            this.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItemName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemName.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtItemName.Location = new System.Drawing.Point(223, 156);
            this.txtItemName.MaxLength = 20;
            this.txtItemName.Name = "txtItemName";
            this.san_form1.Setrequiered(this.txtItemName, false);
            this.san_form1.Setserial(this.txtItemName, 0);
            this.txtItemName.Size = new System.Drawing.Size(187, 24);
            this.txtItemName.TabIndex = 132;
            this.txtItemName.TabStop = false;
            // 
            // txtPartyCode
            // 
            this.txtPartyCode.BackColor = System.Drawing.Color.White;
            this.txtPartyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyCode.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtPartyCode.Location = new System.Drawing.Point(116, 182);
            this.txtPartyCode.MaxLength = 10;
            this.txtPartyCode.Name = "txtPartyCode";
            this.san_form1.Setrequiered(this.txtPartyCode, false);
            this.san_form1.Setserial(this.txtPartyCode, 0);
            this.txtPartyCode.Size = new System.Drawing.Size(106, 24);
            this.txtPartyCode.TabIndex = 136;
            // 
            // txtItemCode
            // 
            this.txtItemCode.BackColor = System.Drawing.Color.White;
            this.txtItemCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItemCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemCode.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtItemCode.Location = new System.Drawing.Point(116, 156);
            this.txtItemCode.MaxLength = 6;
            this.txtItemCode.Name = "txtItemCode";
            this.san_form1.Setrequiered(this.txtItemCode, false);
            this.san_form1.Setserial(this.txtItemCode, 0);
            this.txtItemCode.Size = new System.Drawing.Size(106, 24);
            this.txtItemCode.TabIndex = 134;
            this.txtItemCode.TextChanged += new System.EventHandler(this.txtItemCode_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(72, 160);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(35, 17);
            this.label7.TabIndex = 149;
            this.label7.Text = "Item";
            // 
            // cbWmntType
            // 
            this.cbWmntType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWmntType.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.cbWmntType.FormattingEnabled = true;
            this.cbWmntType.Items.AddRange(new object[] {
            "Outward",
            "Inward"});
            this.cbWmntType.Location = new System.Drawing.Point(116, 18);
            this.cbWmntType.Name = "cbWmntType";
            this.san_form1.Setrequiered(this.cbWmntType, false);
            this.san_form1.Setserial(this.cbWmntType, 0);
            this.cbWmntType.Size = new System.Drawing.Size(104, 27);
            this.cbWmntType.TabIndex = 148;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label23.Location = new System.Drawing.Point(24, 23);
            this.label23.Name = "label23";
            this.san_form1.Setrequiered(this.label23, false);
            this.san_form1.Setserial(this.label23, 0);
            this.label23.Size = new System.Drawing.Size(83, 17);
            this.label23.TabIndex = 147;
            this.label23.Text = "Weight Type";
            // 
            // lblTokenTime
            // 
            this.lblTokenTime.AutoSize = true;
            this.lblTokenTime.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblTokenTime.Location = new System.Drawing.Point(434, 52);
            this.lblTokenTime.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenTime.Name = "lblTokenTime";
            this.san_form1.Setrequiered(this.lblTokenTime, false);
            this.san_form1.Setserial(this.lblTokenTime, 0);
            this.lblTokenTime.Size = new System.Drawing.Size(75, 17);
            this.lblTokenTime.TabIndex = 146;
            this.lblTokenTime.Text = "Token Time";
            // 
            // lblTokenNo
            // 
            this.lblTokenNo.AutoSize = true;
            this.lblTokenNo.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblTokenNo.Location = new System.Drawing.Point(12, 52);
            this.lblTokenNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenNo.Name = "lblTokenNo";
            this.san_form1.Setrequiered(this.lblTokenNo, false);
            this.san_form1.Setserial(this.lblTokenNo, 0);
            this.lblTokenNo.Size = new System.Drawing.Size(95, 17);
            this.lblTokenNo.TabIndex = 124;
            this.lblTokenNo.Text = "Token Number";
            // 
            // lblTokenDate
            // 
            this.lblTokenDate.AutoSize = true;
            this.lblTokenDate.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblTokenDate.Location = new System.Drawing.Point(227, 52);
            this.lblTokenDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenDate.Name = "lblTokenDate";
            this.san_form1.Setrequiered(this.lblTokenDate, false);
            this.san_form1.Setserial(this.lblTokenDate, 0);
            this.lblTokenDate.Size = new System.Drawing.Size(78, 17);
            this.lblTokenDate.TabIndex = 126;
            this.lblTokenDate.Text = "Token Date ";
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
            this.san_form1.num_fields = new sql_san.numberfields[0];
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // panel4
            // 
            this.panel4.AutoScroll = true;
            this.panel4.Controls.Add(this.videoView1);
            this.panel4.Controls.Add(this.panel2);
            this.panel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel4.Location = new System.Drawing.Point(0, 28);
            this.panel4.Name = "panel4";
            this.san_form1.Setrequiered(this.panel4, false);
            this.san_form1.Setserial(this.panel4, 0);
            this.panel4.Size = new System.Drawing.Size(1249, 717);
            this.panel4.TabIndex = 4;
            this.panel4.Paint += new System.Windows.Forms.PaintEventHandler(this.panel4_Paint);
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.BackColor = System.Drawing.Color.Black;
            this.lblPort.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.lblPort.ForeColor = System.Drawing.Color.White;
            this.lblPort.Location = new System.Drawing.Point(357, 0);
            this.lblPort.Name = "lblPort";
            this.san_form1.Setrequiered(this.lblPort, false);
            this.san_form1.Setserial(this.lblPort, 0);
            this.lblPort.Size = new System.Drawing.Size(58, 19);
            this.lblPort.TabIndex = 5;
            this.lblPort.Text = "label32";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // videoView1
            // 
            this.videoView1.BackColor = System.Drawing.Color.Black;
            this.videoView1.Location = new System.Drawing.Point(846, 18);
            this.videoView1.MediaPlayer = null;
            this.videoView1.Name = "videoView1";
            this.san_form1.Setrequiered(this.videoView1, false);
            this.san_form1.Setserial(this.videoView1, 0);
            this.videoView1.Size = new System.Drawing.Size(400, 271);
            this.videoView1.TabIndex = 161;
            this.videoView1.Text = "videoView1";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(423, 350);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(100, 38);
            this.btnExit.TabIndex = 1;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "&Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnProceed
            // 
            this.btnProceed.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProceed.Image = ((System.Drawing.Image)(resources.GetObject("btnProceed.Image")));
            this.btnProceed.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProceed.Location = new System.Drawing.Point(285, 350);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnProceed, false);
            this.san_form1.Setserial(this.btnProceed, 0);
            this.btnProceed.Size = new System.Drawing.Size(100, 38);
            this.btnProceed.TabIndex = 0;
            this.btnProceed.Text = "&Proceed";
            this.btnProceed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProceed.UseVisualStyleBackColor = true;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // OtherExit
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1249, 745);
            this.Controls.Add(this.lblPort);
            this.Controls.Add(this.panel4);
            this.Name = "OtherExit";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Gate Exit";
            this.Load += new System.EventHandler(this.PurchaseTokenCaneWeighment_Load);
            this.Controls.SetChildIndex(this.panel4, 0);
            this.Controls.SetChildIndex(this.lblPort, 0);
            this.panel2.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private Delete btnExit;
        private Savebtn btnProceed;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_cardpunch;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtTareTime;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTareDT;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtGrossTime;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtGrossDT;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtNarration;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtTruck;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTokenDT;
        private System.Windows.Forms.TextBox txtTokenTime;
        private System.Windows.Forms.TextBox txtTokenNo;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtFinalWt;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtGrossWt;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTareWt;
        private System.Windows.Forms.TextBox txtPartyName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtPartyCode;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cbWmntType;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label lblTokenTime;
        private System.Windows.Forms.Label lblTokenNo;
        private System.Windows.Forms.Label lblTokenDate;
        private System.Windows.Forms.TextBox txtCardNo;
        private System.Windows.Forms.Label label8;
        private LibVLCSharp.WinForms.VideoView videoView1;
    }
}