namespace CaneDevelopment.Weighment.Other
{
    partial class CardReissuance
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
            this.txtTokenNo = new System.Windows.Forms.TextBox();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.txtManualToken = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtNarration = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label24 = new System.Windows.Forms.Label();
            this.cbWeightmentType = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.lblTareWeight = new System.Windows.Forms.Label();
            this.lblGrossWeight = new System.Windows.Forms.Label();
            this.txtTWeight = new System.Windows.Forms.TextBox();
            this.txtTruck = new System.Windows.Forms.TextBox();
            this.txtGWeight = new System.Windows.Forms.TextBox();
            this.txtPartyName = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtPartyCode = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panl1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.san_form1 = new sql_san.san_form(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_cardpunch = new System.Windows.Forms.Button();
            this.lblError = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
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
            // txtManualToken
            // 
            this.txtManualToken.BackColor = System.Drawing.Color.White;
            this.txtManualToken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtManualToken.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtManualToken.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtManualToken.Location = new System.Drawing.Point(533, 125);
            this.txtManualToken.MaxLength = 9;
            this.txtManualToken.Name = "txtManualToken";
            this.txtManualToken.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtManualToken, false);
            this.san_form1.Setserial(this.txtManualToken, 0);
            this.txtManualToken.Size = new System.Drawing.Size(107, 23);
            this.txtManualToken.TabIndex = 10;
            this.txtManualToken.TabStop = false;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.SystemColors.Control;
            this.groupBox1.Controls.Add(this.btn_cardpunch);
            this.groupBox1.Controls.Add(this.txtDriverName);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.txtNarration);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.txtAddress);
            this.groupBox1.Controls.Add(this.label25);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.txtManualToken);
            this.groupBox1.Controls.Add(this.label24);
            this.groupBox1.Controls.Add(this.cbWeightmentType);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.lblTareWeight);
            this.groupBox1.Controls.Add(this.lblGrossWeight);
            this.groupBox1.Controls.Add(this.txtTWeight);
            this.groupBox1.Controls.Add(this.txtTruck);
            this.groupBox1.Controls.Add(this.txtGWeight);
            this.groupBox1.Controls.Add(this.txtPartyName);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.txtItemName);
            this.groupBox1.Controls.Add(this.txtPartyCode);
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
            // txtDriverName
            // 
            this.txtDriverName.BackColor = System.Drawing.Color.White;
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDriverName.Location = new System.Drawing.Point(133, 181);
            this.txtDriverName.Name = "txtDriverName";
            this.txtDriverName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtDriverName, false);
            this.san_form1.Setserial(this.txtDriverName, 0);
            this.txtDriverName.Size = new System.Drawing.Size(271, 23);
            this.txtDriverName.TabIndex = 12;
            this.txtDriverName.TabStop = false;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(43, 185);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(81, 15);
            this.label11.TabIndex = 84;
            this.label11.Text = "DriverName :";
            // 
            // txtNarration
            // 
            this.txtNarration.BackColor = System.Drawing.Color.White;
            this.txtNarration.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNarration.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNarration.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNarration.Location = new System.Drawing.Point(133, 154);
            this.txtNarration.Name = "txtNarration";
            this.txtNarration.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtNarration, false);
            this.san_form1.Setserial(this.txtNarration, 0);
            this.txtNarration.Size = new System.Drawing.Size(271, 23);
            this.txtNarration.TabIndex = 11;
            this.txtNarration.TabStop = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(57, 158);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 84;
            this.label2.Text = "Narration :";
            // 
            // txtAddress
            // 
            this.txtAddress.BackColor = System.Drawing.Color.White;
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAddress.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtAddress.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAddress.Location = new System.Drawing.Point(133, 125);
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtAddress, false);
            this.san_form1.Setserial(this.txtAddress, 0);
            this.txtAddress.Size = new System.Drawing.Size(271, 23);
            this.txtAddress.TabIndex = 9;
            this.txtAddress.TabStop = false;
            // 
            // label25
            // 
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label25.Location = new System.Drawing.Point(66, 129);
            this.label25.Name = "label25";
            this.san_form1.Setrequiered(this.label25, false);
            this.san_form1.Setserial(this.label25, 0);
            this.label25.Size = new System.Drawing.Size(58, 15);
            this.label25.TabIndex = 84;
            this.label25.Text = "Address :";
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(327, 220);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(114, 50);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.TabStop = false;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(438, 129);
            this.label24.Name = "label24";
            this.san_form1.Setrequiered(this.label24, false);
            this.san_form1.Setserial(this.label24, 0);
            this.label24.Size = new System.Drawing.Size(89, 15);
            this.label24.TabIndex = 79;
            this.label24.Text = "Manual Token :";
            // 
            // cbWeightmentType
            // 
            this.cbWeightmentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWeightmentType.Enabled = false;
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
            this.label23.Location = new System.Drawing.Point(14, 46);
            this.label23.Name = "label23";
            this.san_form1.Setrequiered(this.label23, false);
            this.san_form1.Setserial(this.label23, 0);
            this.label23.Size = new System.Drawing.Size(110, 15);
            this.label23.TabIndex = 61;
            this.label23.Text = "Weightment Type:";
            // 
            // lblTareWeight
            // 
            this.lblTareWeight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTareWeight.AutoSize = true;
            this.lblTareWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblTareWeight.Location = new System.Drawing.Point(424, 102);
            this.lblTareWeight.Name = "lblTareWeight";
            this.san_form1.Setrequiered(this.lblTareWeight, false);
            this.lblTareWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.san_form1.Setserial(this.lblTareWeight, 0);
            this.lblTareWeight.Size = new System.Drawing.Size(103, 15);
            this.lblTareWeight.TabIndex = 21;
            this.lblTareWeight.Text = "Tare  Weight (Q) :";
            this.lblTareWeight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblGrossWeight
            // 
            this.lblGrossWeight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblGrossWeight.AutoSize = true;
            this.lblGrossWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblGrossWeight.Location = new System.Drawing.Point(420, 74);
            this.lblGrossWeight.Name = "lblGrossWeight";
            this.san_form1.Setrequiered(this.lblGrossWeight, false);
            this.lblGrossWeight.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.san_form1.Setserial(this.lblGrossWeight, 0);
            this.lblGrossWeight.Size = new System.Drawing.Size(107, 15);
            this.lblGrossWeight.TabIndex = 21;
            this.lblGrossWeight.Text = "Gross Weight (Q) :";
            this.lblGrossWeight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtTWeight
            // 
            this.txtTWeight.BackColor = System.Drawing.Color.White;
            this.txtTWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtTWeight.Location = new System.Drawing.Point(533, 98);
            this.txtTWeight.Name = "txtTWeight";
            this.txtTWeight.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtTWeight, false);
            this.san_form1.Setserial(this.txtTWeight, 0);
            this.txtTWeight.Size = new System.Drawing.Size(107, 23);
            this.txtTWeight.TabIndex = 8;
            this.txtTWeight.TabStop = false;
            // 
            // txtTruck
            // 
            this.txtTruck.BackColor = System.Drawing.Color.White;
            this.txtTruck.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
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
            // txtGWeight
            // 
            this.txtGWeight.BackColor = System.Drawing.Color.White;
            this.txtGWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.txtGWeight.Location = new System.Drawing.Point(533, 70);
            this.txtGWeight.Name = "txtGWeight";
            this.txtGWeight.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtGWeight, false);
            this.san_form1.Setserial(this.txtGWeight, 0);
            this.txtGWeight.Size = new System.Drawing.Size(107, 23);
            this.txtGWeight.TabIndex = 5;
            this.txtGWeight.TabStop = false;
            // 
            // txtPartyName
            // 
            this.txtPartyName.BackColor = System.Drawing.Color.White;
            this.txtPartyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPartyName.Location = new System.Drawing.Point(206, 98);
            this.txtPartyName.Name = "txtPartyName";
            this.txtPartyName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtPartyName, false);
            this.san_form1.Setserial(this.txtPartyName, 0);
            this.txtPartyName.Size = new System.Drawing.Size(198, 23);
            this.txtPartyName.TabIndex = 7;
            this.txtPartyName.TabStop = false;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(84, 102);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(40, 15);
            this.label9.TabIndex = 20;
            this.label9.Text = "Party:";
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
            // txtPartyCode
            // 
            this.txtPartyCode.BackColor = System.Drawing.Color.White;
            this.txtPartyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPartyCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPartyCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPartyCode.Location = new System.Drawing.Point(133, 98);
            this.txtPartyCode.MaxLength = 6;
            this.txtPartyCode.Name = "txtPartyCode";
            this.txtPartyCode.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtPartyCode, false);
            this.san_form1.Setserial(this.txtPartyCode, 0);
            this.txtPartyCode.Size = new System.Drawing.Size(70, 23);
            this.txtPartyCode.TabIndex = 6;
            this.txtPartyCode.TabStop = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(87, 74);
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
            this.label5.Location = new System.Drawing.Point(466, 17);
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
            this.label3.Location = new System.Drawing.Point(62, 17);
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
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1};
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
            this.panel2.Size = new System.Drawing.Size(1204, 717);
            this.panel2.TabIndex = 13;
            this.panel2.Paint += new System.Windows.Forms.PaintEventHandler(this.panel2_Paint);
            // 
            // btn_cardpunch
            // 
            this.btn_cardpunch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cardpunch.Image = global::CaneDevelopment.Properties.Resources._080;
            this.btn_cardpunch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cardpunch.Location = new System.Drawing.Point(167, 220);
            this.btn_cardpunch.Name = "btn_cardpunch";
            this.san_form1.Setrequiered(this.btn_cardpunch, false);
            this.san_form1.Setserial(this.btn_cardpunch, 0);
            this.btn_cardpunch.Size = new System.Drawing.Size(114, 50);
            this.btn_cardpunch.TabIndex = 14;
            this.btn_cardpunch.Text = "Reissuance";
            this.btn_cardpunch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_cardpunch.UseVisualStyleBackColor = true;
            this.btn_cardpunch.Click += new System.EventHandler(this.btn_cardpunch_Click);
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
            // CardReissuance
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1204, 745);
            this.Controls.Add(this.panel2);
            this.Name = "CardReissuance";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Card Reissuance";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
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
        private System.Windows.Forms.TextBox txtPartyName;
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
        private System.Windows.Forms.TextBox txtManualToken;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtNarration;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbWeightmentType;
        private System.Windows.Forms.TextBox txtPartyCode;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblTareWeight;
        private System.Windows.Forms.Label lblGrossWeight;
        private System.Windows.Forms.TextBox txtTWeight;
        private System.Windows.Forms.TextBox txtTruck;
        private System.Windows.Forms.Button btn_cardpunch;
    }
}