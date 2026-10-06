namespace CaneDevelopment.Weighment.Other
{
    partial class ENQ_NonEx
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
            this.txtTokenNo = new System.Windows.Forms.TextBox();
            this.txtTWeight = new System.Windows.Forms.TextBox();
            this.txtGWeight = new System.Windows.Forms.TextBox();
            this.txtDriverMobile = new System.Windows.Forms.TextBox();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.cbWeightmentType = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lblTareWeight = new System.Windows.Forms.Label();
            this.lblGrossWeight = new System.Windows.Forms.Label();
            this.txtFinalWt = new System.Windows.Forms.TextBox();
            this.txtTruck = new System.Windows.Forms.TextBox();
            this.txtPartyName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTranspoter = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtPartyCode = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtTrans = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panl1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.san_form1 = new sql_san.san_form(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.lblError = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.lblDateFormat = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.txtTareTime = new System.Windows.Forms.TextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.txtTareDT = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtGrossTime = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.txtGrossDT = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.panl1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTokenNo
            // 
            this.txtTokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTokenNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTokenNo.Location = new System.Drawing.Point(133, 13);
            this.txtTokenNo.MaxLength = 13;
            this.txtTokenNo.Name = "txtTokenNo";
            this.san_form1.Setrequiered(this.txtTokenNo, false);
            this.san_form1.Setserial(this.txtTokenNo, 0);
            this.txtTokenNo.Size = new System.Drawing.Size(148, 23);
            this.txtTokenNo.TabIndex = 0;
            this.txtTokenNo.TextChanged += new System.EventHandler(this.txtTokenNo_TextChanged);
            this.txtTokenNo.DoubleClick += new System.EventHandler(this.txtTokenNo_DoubleClick);
            this.txtTokenNo.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTokenNo_KeyDown);
            this.txtTokenNo.Leave += new System.EventHandler(this.txtTokenNo_Leave);
            // 
            // txtTWeight
            // 
            this.txtTWeight.BackColor = System.Drawing.Color.White;
            this.txtTWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTWeight.Location = new System.Drawing.Point(533, 98);
            this.txtTWeight.MaxLength = 6;
            this.txtTWeight.Name = "txtTWeight";
            this.san_form1.Setrequiered(this.txtTWeight, false);
            this.san_form1.Setserial(this.txtTWeight, 0);
            this.txtTWeight.Size = new System.Drawing.Size(107, 23);
            this.txtTWeight.TabIndex = 8;
            this.txtTWeight.TabStop = false;
            this.txtTWeight.TextChanged += new System.EventHandler(this.txtTWeight_TextChanged);
            // 
            // txtGWeight
            // 
            this.txtGWeight.BackColor = System.Drawing.Color.White;
            this.txtGWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGWeight.Location = new System.Drawing.Point(533, 70);
            this.txtGWeight.MaxLength = 6;
            this.txtGWeight.Name = "txtGWeight";
            this.san_form1.Setrequiered(this.txtGWeight, false);
            this.san_form1.Setserial(this.txtGWeight, 0);
            this.txtGWeight.Size = new System.Drawing.Size(107, 23);
            this.txtGWeight.TabIndex = 5;
            this.txtGWeight.TabStop = false;
            this.txtGWeight.TextChanged += new System.EventHandler(this.txtGWeight_TextChanged);
            // 
            // txtDriverMobile
            // 
            this.txtDriverMobile.BackColor = System.Drawing.Color.White;
            this.txtDriverMobile.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverMobile.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverMobile.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDriverMobile.Location = new System.Drawing.Point(497, 182);
            this.txtDriverMobile.MaxLength = 10;
            this.txtDriverMobile.Name = "txtDriverMobile";
            this.txtDriverMobile.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtDriverMobile, false);
            this.san_form1.Setserial(this.txtDriverMobile, 0);
            this.txtDriverMobile.Size = new System.Drawing.Size(143, 23);
            this.txtDriverMobile.TabIndex = 13;
            // 
            // txtItemCode
            // 
            this.txtItemCode.BackColor = System.Drawing.Color.White;
            this.txtItemCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItemCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemCode.Location = new System.Drawing.Point(133, 70);
            this.txtItemCode.MaxLength = 6;
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtItemCode, false);
            this.san_form1.Setserial(this.txtItemCode, 0);
            this.txtItemCode.Size = new System.Drawing.Size(70, 23);
            this.txtItemCode.TabIndex = 3;
            this.txtItemCode.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.label16);
            this.groupBox1.Controls.Add(this.txtTareTime);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.txtTareDT);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.txtGrossTime);
            this.groupBox1.Controls.Add(this.label13);
            this.groupBox1.Controls.Add(this.txtGrossDT);
            this.groupBox1.Controls.Add(this.lblDateFormat);
            this.groupBox1.Controls.Add(this.txtAddress);
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.txtDriverMobile);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.txtDriverName);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.cbWeightmentType);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.lblTareWeight);
            this.groupBox1.Controls.Add(this.lblGrossWeight);
            this.groupBox1.Controls.Add(this.txtFinalWt);
            this.groupBox1.Controls.Add(this.txtTWeight);
            this.groupBox1.Controls.Add(this.txtTruck);
            this.groupBox1.Controls.Add(this.txtGWeight);
            this.groupBox1.Controls.Add(this.txtPartyName);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtTranspoter);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtPartyCode);
            this.groupBox1.Controls.Add(this.txtItemName);
            this.groupBox1.Controls.Add(this.txtTrans);
            this.groupBox1.Controls.Add(this.txtItemCode);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtTokenNo);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Location = new System.Drawing.Point(7, 5);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(648, 327);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAddress.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtAddress.Location = new System.Drawing.Point(133, 153);
            this.txtAddress.MaxLength = 25;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtAddress, false);
            this.san_form1.Setserial(this.txtAddress, 0);
            this.txtAddress.Size = new System.Drawing.Size(271, 23);
            this.txtAddress.TabIndex = 11;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label25.Location = new System.Drawing.Point(45, 157);
            this.label25.Name = "label25";
            this.san_form1.Setrequiered(this.label25, false);
            this.san_form1.Setserial(this.label25, 0);
            this.label25.Size = new System.Drawing.Size(83, 15);
            this.label25.TabIndex = 143;
            this.label25.Text = "DESTINATION:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(415, 186);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(76, 15);
            this.label4.TabIndex = 84;
            this.label4.Text = "DriverMob. :";
            // 
            // txtDriverName
            // 
            this.txtDriverName.BackColor = System.Drawing.Color.White;
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDriverName.Location = new System.Drawing.Point(134, 182);
            this.txtDriverName.MaxLength = 30;
            this.txtDriverName.Name = "txtDriverName";
            this.txtDriverName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtDriverName, false);
            this.san_form1.Setserial(this.txtDriverName, 0);
            this.txtDriverName.Size = new System.Drawing.Size(272, 23);
            this.txtDriverName.TabIndex = 12;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(47, 186);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(81, 15);
            this.label11.TabIndex = 84;
            this.label11.Text = "DriverName :";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(206, 285);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(131, 26);
            this.button1.TabIndex = 14;
            this.button1.Text = "Verify && Update";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(379, 285);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(95, 26);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.TabStop = false;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // cbWeightmentType
            // 
            this.cbWeightmentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWeightmentType.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbWeightmentType.FormattingEnabled = true;
            this.cbWeightmentType.Items.AddRange(new object[] {
            "Outward",
            "Inward"});
            this.cbWeightmentType.Location = new System.Drawing.Point(133, 40);
            this.cbWeightmentType.Name = "cbWeightmentType";
            this.san_form1.Setrequiered(this.cbWeightmentType, false);
            this.san_form1.Setserial(this.cbWeightmentType, 0);
            this.cbWeightmentType.Size = new System.Drawing.Size(148, 26);
            this.cbWeightmentType.TabIndex = 2;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label23.Location = new System.Drawing.Point(18, 46);
            this.label23.Name = "label23";
            this.san_form1.Setrequiered(this.label23, false);
            this.san_form1.Setserial(this.label23, 0);
            this.label23.Size = new System.Drawing.Size(110, 15);
            this.label23.TabIndex = 61;
            this.label23.Text = "Weightment Type:";
            // 
            // label6
            // 
            this.label6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(443, 135);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.label6.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(81, 15);
            this.label6.TabIndex = 21;
            this.label6.Text = "Net  Weight :";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblTareWeight
            // 
            this.lblTareWeight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTareWeight.AutoSize = true;
            this.lblTareWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTareWeight.Location = new System.Drawing.Point(443, 102);
            this.lblTareWeight.Name = "lblTareWeight";
            this.san_form1.Setrequiered(this.lblTareWeight, false);
            this.lblTareWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.san_form1.Setserial(this.lblTareWeight, 0);
            this.lblTareWeight.Size = new System.Drawing.Size(83, 15);
            this.lblTareWeight.TabIndex = 21;
            this.lblTareWeight.Text = "Tare  Weight :";
            this.lblTareWeight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGrossWeight
            // 
            this.lblGrossWeight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGrossWeight.AutoSize = true;
            this.lblGrossWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGrossWeight.Location = new System.Drawing.Point(439, 74);
            this.lblGrossWeight.Name = "lblGrossWeight";
            this.san_form1.Setrequiered(this.lblGrossWeight, false);
            this.lblGrossWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.san_form1.Setserial(this.lblGrossWeight, 0);
            this.lblGrossWeight.Size = new System.Drawing.Size(87, 15);
            this.lblGrossWeight.TabIndex = 21;
            this.lblGrossWeight.Text = "Gross Weight :";
            this.lblGrossWeight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtFinalWt
            // 
            this.txtFinalWt.BackColor = System.Drawing.Color.White;
            this.txtFinalWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFinalWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtFinalWt.Location = new System.Drawing.Point(533, 131);
            this.txtFinalWt.Name = "txtFinalWt";
            this.txtFinalWt.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtFinalWt, false);
            this.san_form1.Setserial(this.txtFinalWt, 0);
            this.txtFinalWt.Size = new System.Drawing.Size(107, 23);
            this.txtFinalWt.TabIndex = 8;
            this.txtFinalWt.TabStop = false;
            // 
            // txtTruck
            // 
            this.txtTruck.BackColor = System.Drawing.Color.White;
            this.txtTruck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTruck.Enabled = false;
            this.txtTruck.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTruck.Location = new System.Drawing.Point(533, 13);
            this.txtTruck.Name = "txtTruck";
            this.txtTruck.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTruck, false);
            this.san_form1.Setserial(this.txtTruck, 0);
            this.txtTruck.Size = new System.Drawing.Size(107, 23);
            this.txtTruck.TabIndex = 1;
            this.txtTruck.TabStop = false;
            // 
            // txtPartyName
            // 
            this.txtPartyName.BackColor = System.Drawing.Color.White;
            this.txtPartyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPartyName.Location = new System.Drawing.Point(207, 127);
            this.txtPartyName.Name = "txtPartyName";
            this.txtPartyName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtPartyName, false);
            this.san_form1.Setserial(this.txtPartyName, 0);
            this.txtPartyName.Size = new System.Drawing.Size(198, 23);
            this.txtPartyName.TabIndex = 10;
            this.txtPartyName.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(63, 131);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(65, 15);
            this.label2.TabIndex = 20;
            this.label2.Text = "Customer:";
            // 
            // txtTranspoter
            // 
            this.txtTranspoter.BackColor = System.Drawing.Color.White;
            this.txtTranspoter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTranspoter.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTranspoter.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTranspoter.Location = new System.Drawing.Point(206, 98);
            this.txtTranspoter.Name = "txtTranspoter";
            this.txtTranspoter.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTranspoter, false);
            this.san_form1.Setserial(this.txtTranspoter, 0);
            this.txtTranspoter.Size = new System.Drawing.Size(198, 23);
            this.txtTranspoter.TabIndex = 7;
            this.txtTranspoter.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(58, 102);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(70, 15);
            this.label9.TabIndex = 20;
            this.label9.Text = "Transpoter:";
            // 
            // txtPartyCode
            // 
            this.txtPartyCode.BackColor = System.Drawing.Color.White;
            this.txtPartyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPartyCode.Location = new System.Drawing.Point(134, 127);
            this.txtPartyCode.MaxLength = 6;
            this.txtPartyCode.Name = "txtPartyCode";
            this.txtPartyCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtPartyCode, false);
            this.san_form1.Setserial(this.txtPartyCode, 0);
            this.txtPartyCode.Size = new System.Drawing.Size(70, 23);
            this.txtPartyCode.TabIndex = 9;
            this.txtPartyCode.TextChanged += new System.EventHandler(this.txtPartyCode_TextChanged);
            this.txtPartyCode.DoubleClick += new System.EventHandler(this.txtPartyCode_DoubleClick);
            this.txtPartyCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPartyCode_KeyDown);
            this.txtPartyCode.Leave += new System.EventHandler(this.txtPartyCode_Leave);
            // 
            // txtItemName
            // 
            this.txtItemName.BackColor = System.Drawing.Color.White;
            this.txtItemName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtItemName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtItemName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtItemName.Location = new System.Drawing.Point(206, 70);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtItemName, false);
            this.san_form1.Setserial(this.txtItemName, 0);
            this.txtItemName.Size = new System.Drawing.Size(199, 23);
            this.txtItemName.TabIndex = 4;
            this.txtItemName.TabStop = false;
            // 
            // txtTrans
            // 
            this.txtTrans.BackColor = System.Drawing.Color.White;
            this.txtTrans.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTrans.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTrans.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTrans.Location = new System.Drawing.Point(133, 98);
            this.txtTrans.MaxLength = 6;
            this.txtTrans.Name = "txtTrans";
            this.txtTrans.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTrans, false);
            this.san_form1.Setserial(this.txtTrans, 0);
            this.txtTrans.Size = new System.Drawing.Size(70, 23);
            this.txtTrans.TabIndex = 6;
            this.txtTrans.TextChanged += new System.EventHandler(this.txtTrans_TextChanged);
            this.txtTrans.DoubleClick += new System.EventHandler(this.txtTrans_DoubleClick);
            this.txtTrans.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTrans_KeyDown);
            this.txtTrans.Leave += new System.EventHandler(this.txtTrans_Leave);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(91, 74);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(37, 15);
            this.label7.TabIndex = 14;
            this.label7.Text = "Item:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(465, 17);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(61, 15);
            this.label5.TabIndex = 10;
            this.label5.Text = "Truck No.:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(66, 17);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(62, 15);
            this.label3.TabIndex = 6;
            this.label3.Text = "Token No:";
            // 
            // panl1
            // 
            this.panl1.Controls.Add(this.groupBox1);
            this.panl1.Location = new System.Drawing.Point(15, 19);
            this.panl1.Name = "panl1";
            this.san_form1.Setrequiered(this.panl1, false);
            this.san_form1.Setserial(this.panl1, 0);
            this.panl1.Size = new System.Drawing.Size(662, 335);
            this.panl1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Black;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(175, 1);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(211, 20);
            this.label1.TabIndex = 9;
            this.label1.Text = "Centre Gross Weighment";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Location = new System.Drawing.Point(43, 10);
            this.panel1.Name = "panel1";
            this.san_form1.Setrequiered(this.panel1, false);
            this.san_form1.Setserial(this.panel1, 0);
            this.panel1.Size = new System.Drawing.Size(551, 30);
            this.panel1.TabIndex = 10;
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
            numberfields1.num_control = this.txtTokenNo;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtTWeight;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtGWeight;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblError);
            this.panel2.Controls.Add(this.panl1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 28);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(892, 549);
            this.panel2.TabIndex = 13;
            // 
            // lblError
            // 
            this.lblError.AutoSize = true;
            this.lblError.Font = new System.Drawing.Font("Calibri", 13F, System.Drawing.FontStyle.Bold);
            this.lblError.ForeColor = System.Drawing.Color.Red;
            this.lblError.Location = new System.Drawing.Point(22, 4);
            this.lblError.Name = "lblError";
            this.san_form1.Setrequiered(this.lblError, false);
            this.san_form1.Setserial(this.lblError, 0);
            this.lblError.Size = new System.Drawing.Size(0, 22);
            this.lblError.TabIndex = 58;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // lblDateFormat
            // 
            this.lblDateFormat.AutoSize = true;
            this.lblDateFormat.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblDateFormat.Location = new System.Drawing.Point(293, 19);
            this.lblDateFormat.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblDateFormat.Name = "lblDateFormat";
            this.san_form1.Setrequiered(this.lblDateFormat, false);
            this.san_form1.Setserial(this.lblDateFormat, 0);
            this.lblDateFormat.Size = new System.Drawing.Size(167, 17);
            this.lblDateFormat.TabIndex = 144;
            this.lblDateFormat.Text = "Date Format : dd-MM-yyyy";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label16.Location = new System.Drawing.Point(274, 240);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(64, 17);
            this.label16.TabIndex = 152;
            this.label16.Text = "Tare Time";
            // 
            // txtTareTime
            // 
            this.txtTareTime.BackColor = System.Drawing.Color.White;
            this.txtTareTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTareTime.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTareTime.Location = new System.Drawing.Point(343, 236);
            this.txtTareTime.MaxLength = 4;
            this.txtTareTime.Name = "txtTareTime";
            this.san_form1.Setrequiered(this.txtTareTime, false);
            this.san_form1.Setserial(this.txtTareTime, 0);
            this.txtTareTime.Size = new System.Drawing.Size(106, 24);
            this.txtTareTime.TabIndex = 148;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label15.Location = new System.Drawing.Point(69, 240);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(64, 17);
            this.label15.TabIndex = 151;
            this.label15.Text = "Tare Date";
            // 
            // txtTareDT
            // 
            this.txtTareDT.BackColor = System.Drawing.Color.White;
            this.txtTareDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareDT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTareDT.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtTareDT.Location = new System.Drawing.Point(133, 236);
            this.txtTareDT.MaxLength = 10;
            this.txtTareDT.Name = "txtTareDT";
            this.san_form1.Setrequiered(this.txtTareDT, false);
            this.san_form1.Setserial(this.txtTareDT, 0);
            this.txtTareDT.Size = new System.Drawing.Size(106, 24);
            this.txtTareDT.TabIndex = 147;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(261, 213);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(73, 17);
            this.label14.TabIndex = 150;
            this.label14.Text = "Gross Time";
            // 
            // txtGrossTime
            // 
            this.txtGrossTime.BackColor = System.Drawing.Color.White;
            this.txtGrossTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossTime.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrossTime.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtGrossTime.Location = new System.Drawing.Point(343, 209);
            this.txtGrossTime.MaxLength = 4;
            this.txtGrossTime.Name = "txtGrossTime";
            this.san_form1.Setrequiered(this.txtGrossTime, false);
            this.san_form1.Setserial(this.txtGrossTime, 0);
            this.txtGrossTime.Size = new System.Drawing.Size(106, 24);
            this.txtGrossTime.TabIndex = 146;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(60, 213);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(73, 17);
            this.label13.TabIndex = 149;
            this.label13.Text = "Gross Date";
            // 
            // txtGrossDT
            // 
            this.txtGrossDT.BackColor = System.Drawing.Color.White;
            this.txtGrossDT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrossDT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrossDT.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtGrossDT.Location = new System.Drawing.Point(133, 209);
            this.txtGrossDT.MaxLength = 10;
            this.txtGrossDT.Name = "txtGrossDT";
            this.san_form1.Setrequiered(this.txtGrossDT, false);
            this.san_form1.Setserial(this.txtGrossDT, 0);
            this.txtGrossDT.Size = new System.Drawing.Size(106, 24);
            this.txtGrossDT.TabIndex = 145;
            // 
            // ENQ_NonEx
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(892, 577);
            this.Controls.Add(this.panel2);
            this.Name = "ENQ_NonEx";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "ENQ_NonEx";
            this.Load += new System.EventHandler(this.GrossWeighment_Load);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panl1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTokenNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtTranspoter;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtGWeight;
        private System.Windows.Forms.Panel panl1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.ComboBox cbWeightmentType;
        private System.Windows.Forms.TextBox txtTrans;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTareWeight;
        private System.Windows.Forms.Label lblGrossWeight;
        private System.Windows.Forms.TextBox txtTWeight;
        private System.Windows.Forms.TextBox txtTruck;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtDriverMobile;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtPartyName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPartyCode;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtFinalWt;
        private System.Windows.Forms.Label lblDateFormat;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TextBox txtTareTime;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.TextBox txtTareDT;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtGrossTime;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtGrossDT;
    }
}