namespace CaneDevelopment.Activities
{
    partial class PurchyCancel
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
            sql_san.helpwork helpwork2 = new sql_san.helpwork();
            sql_san.columns columns3 = new sql_san.columns();
            sql_san.columns columns4 = new sql_san.columns();
            sql_san.columns columns5 = new sql_san.columns();
            sql_san.tables tables2 = new sql_san.tables();
            sql_san.where where1 = new sql_san.where();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            this.txtVillageCode = new System.Windows.Forms.TextBox();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.txtPurchyNo = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rblCancel = new System.Windows.Forms.RadioButton();
            this.rblJamaJari = new System.Windows.Forms.RadioButton();
            this.mtbCancelDate = new System.Windows.Forms.MaskedTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.mtbBringingDate = new System.Windows.Forms.MaskedTextBox();
            this.label15 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCol = new System.Windows.Forms.TextBox();
            this.txtFtn = new System.Windows.Forms.TextBox();
            this.txtSocietyName = new System.Windows.Forms.TextBox();
            this.txtVillageName = new System.Windows.Forms.TextBox();
            this.txtSocietyCode = new System.Windows.Forms.TextBox();
            this.txtFatherName = new System.Windows.Forms.TextBox();
            this.txtModeName = new System.Windows.Forms.TextBox();
            this.txtModeCode = new System.Windows.Forms.TextBox();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtVillageCode
            // 
            this.txtVillageCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillageCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVillageCode.Enabled = false;
            this.txtVillageCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVillageCode.Location = new System.Drawing.Point(124, 73);
            this.txtVillageCode.MaxLength = 4;
            this.txtVillageCode.Name = "txtVillageCode";
            this.san_form1.Setrequiered(this.txtVillageCode, false);
            this.san_form1.Setserial(this.txtVillageCode, 0);
            this.txtVillageCode.Size = new System.Drawing.Size(57, 23);
            this.txtVillageCode.TabIndex = 2;
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrowerCode.Enabled = false;
            this.txtGrowerCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGrowerCode.Location = new System.Drawing.Point(124, 102);
            this.txtGrowerCode.MaxLength = 5;
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(57, 23);
            this.txtGrowerCode.TabIndex = 4;
            // 
            // txtPurchyNo
            // 
            this.txtPurchyNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPurchyNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPurchyNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPurchyNo.Location = new System.Drawing.Point(124, 16);
            this.txtPurchyNo.MaxLength = 11;
            this.txtPurchyNo.Name = "txtPurchyNo";
            this.san_form1.Setrequiered(this.txtPurchyNo, false);
            this.san_form1.Setserial(this.txtPurchyNo, 0);
            this.txtPurchyNo.Size = new System.Drawing.Size(105, 23);
            this.txtPurchyNo.TabIndex = 2;
            this.txtPurchyNo.TextChanged += new System.EventHandler(this.txtPurchyNo_TextChanged);
            this.txtPurchyNo.Leave += new System.EventHandler(this.txtPurchyNo_Leave);
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.label14);
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(130, 60);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(375, 428);
            this.p_main.TabIndex = 1;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(94, 8);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(230, 26);
            this.label14.TabIndex = 29;
            this.label14.Text = "Purchy Cancel / Jama Jari";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.mtbCancelDate);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.mtbBringingDate);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txtCol);
            this.panel2.Controls.Add(this.txtFtn);
            this.panel2.Controls.Add(this.txtSocietyName);
            this.panel2.Controls.Add(this.txtVillageName);
            this.panel2.Controls.Add(this.txtPurchyNo);
            this.panel2.Controls.Add(this.txtSocietyCode);
            this.panel2.Controls.Add(this.txtVillageCode);
            this.panel2.Controls.Add(this.txtFatherName);
            this.panel2.Controls.Add(this.txtModeName);
            this.panel2.Controls.Add(this.txtModeCode);
            this.panel2.Controls.Add(this.txtGrowerName);
            this.panel2.Controls.Add(this.txtGrowerCode);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(3, 41);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(369, 384);
            this.panel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.rblCancel);
            this.groupBox1.Controls.Add(this.rblJamaJari);
            this.groupBox1.Location = new System.Drawing.Point(70, 271);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(272, 47);
            this.groupBox1.TabIndex = 30;
            this.groupBox1.TabStop = false;
            // 
            // rblCancel
            // 
            this.rblCancel.AutoSize = true;
            this.rblCancel.Checked = true;
            this.rblCancel.Location = new System.Drawing.Point(19, 16);
            this.rblCancel.Name = "rblCancel";
            this.san_form1.Setrequiered(this.rblCancel, false);
            this.san_form1.Setserial(this.rblCancel, 0);
            this.rblCancel.Size = new System.Drawing.Size(112, 22);
            this.rblCancel.TabIndex = 29;
            this.rblCancel.TabStop = true;
            this.rblCancel.Text = "Cancel Purchy";
            this.rblCancel.UseVisualStyleBackColor = true;
            // 
            // rblJamaJari
            // 
            this.rblJamaJari.AutoSize = true;
            this.rblJamaJari.Location = new System.Drawing.Point(137, 16);
            this.rblJamaJari.Name = "rblJamaJari";
            this.san_form1.Setrequiered(this.rblJamaJari, false);
            this.san_form1.Setserial(this.rblJamaJari, 0);
            this.rblJamaJari.Size = new System.Drawing.Size(81, 22);
            this.rblJamaJari.TabIndex = 29;
            this.rblJamaJari.Text = "Jama Jari";
            this.rblJamaJari.UseVisualStyleBackColor = true;
            this.rblJamaJari.Visible = false;
            // 
            // mtbCancelDate
            // 
            this.mtbCancelDate.BackColor = System.Drawing.Color.White;
            this.mtbCancelDate.Enabled = false;
            this.mtbCancelDate.Location = new System.Drawing.Point(124, 248);
            this.mtbCancelDate.Mask = "00/00/0000";
            this.mtbCancelDate.Name = "mtbCancelDate";
            this.san_form1.Setrequiered(this.mtbCancelDate, false);
            this.san_form1.Setserial(this.mtbCancelDate, 0);
            this.mtbCancelDate.Size = new System.Drawing.Size(87, 26);
            this.mtbCancelDate.TabIndex = 9;
            this.mtbCancelDate.ValidatingType = typeof(System.DateTime);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(33, 254);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(85, 13);
            this.label9.TabIndex = 28;
            this.label9.Text = "Cancel Date :";
            // 
            // mtbBringingDate
            // 
            this.mtbBringingDate.BackColor = System.Drawing.Color.White;
            this.mtbBringingDate.Enabled = false;
            this.mtbBringingDate.Location = new System.Drawing.Point(124, 216);
            this.mtbBringingDate.Mask = "00/00/0000";
            this.mtbBringingDate.Name = "mtbBringingDate";
            this.san_form1.Setrequiered(this.mtbBringingDate, false);
            this.san_form1.Setserial(this.mtbBringingDate, 0);
            this.mtbBringingDate.Size = new System.Drawing.Size(87, 26);
            this.mtbBringingDate.TabIndex = 9;
            this.mtbBringingDate.ValidatingType = typeof(System.DateTime);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(26, 222);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(92, 13);
            this.label15.TabIndex = 28;
            this.label15.Text = "Bringing Date :";
            // 
            // btnDelete
            // 
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(187, 333);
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
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(172, 190);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(33, 13);
            this.label7.TabIndex = 27;
            this.label7.Text = "Col :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(85, 189);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 27;
            this.label5.Text = "Ftn :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(15, 162);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(103, 13);
            this.label3.TabIndex = 27;
            this.label3.Text = "Mode of Supply :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(17, 20);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(101, 13);
            this.label6.TabIndex = 27;
            this.label6.Text = "Purchy Number :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(28, 46);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(90, 13);
            this.label8.TabIndex = 27;
            this.label8.Text = "Society Code :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(32, 75);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(86, 13);
            this.label13.TabIndex = 27;
            this.label13.Text = "Village Code :";
            // 
            // txtCol
            // 
            this.txtCol.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCol.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCol.Enabled = false;
            this.txtCol.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCol.Location = new System.Drawing.Point(211, 187);
            this.txtCol.MaxLength = 2;
            this.txtCol.Name = "txtCol";
            this.san_form1.Setrequiered(this.txtCol, false);
            this.san_form1.Setserial(this.txtCol, 0);
            this.txtCol.Size = new System.Drawing.Size(38, 23);
            this.txtCol.TabIndex = 8;
            // 
            // txtFtn
            // 
            this.txtFtn.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFtn.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFtn.Enabled = false;
            this.txtFtn.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFtn.Location = new System.Drawing.Point(124, 187);
            this.txtFtn.MaxLength = 2;
            this.txtFtn.Name = "txtFtn";
            this.san_form1.Setrequiered(this.txtFtn, false);
            this.san_form1.Setserial(this.txtFtn, 0);
            this.txtFtn.Size = new System.Drawing.Size(38, 23);
            this.txtFtn.TabIndex = 8;
            // 
            // txtSocietyName
            // 
            this.txtSocietyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSocietyName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSocietyName.Enabled = false;
            this.txtSocietyName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSocietyName.Location = new System.Drawing.Point(187, 44);
            this.txtSocietyName.MaxLength = 4;
            this.txtSocietyName.Name = "txtSocietyName";
            this.san_form1.Setrequiered(this.txtSocietyName, false);
            this.san_form1.Setserial(this.txtSocietyName, 0);
            this.txtSocietyName.Size = new System.Drawing.Size(158, 23);
            this.txtSocietyName.TabIndex = 3;
            // 
            // txtVillageName
            // 
            this.txtVillageName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillageName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVillageName.Enabled = false;
            this.txtVillageName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtVillageName.Location = new System.Drawing.Point(187, 73);
            this.txtVillageName.MaxLength = 4;
            this.txtVillageName.Name = "txtVillageName";
            this.san_form1.Setrequiered(this.txtVillageName, false);
            this.san_form1.Setserial(this.txtVillageName, 0);
            this.txtVillageName.Size = new System.Drawing.Size(158, 23);
            this.txtVillageName.TabIndex = 3;
            // 
            // txtSocietyCode
            // 
            this.txtSocietyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSocietyCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSocietyCode.Enabled = false;
            this.txtSocietyCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSocietyCode.Location = new System.Drawing.Point(124, 44);
            this.txtSocietyCode.MaxLength = 4;
            this.txtSocietyCode.Name = "txtSocietyCode";
            this.san_form1.Setrequiered(this.txtSocietyCode, false);
            this.san_form1.Setserial(this.txtSocietyCode, 0);
            this.txtSocietyCode.Size = new System.Drawing.Size(57, 23);
            this.txtSocietyCode.TabIndex = 2;
            // 
            // txtFatherName
            // 
            this.txtFatherName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFatherName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtFatherName.Enabled = false;
            this.txtFatherName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtFatherName.Location = new System.Drawing.Point(124, 129);
            this.txtFatherName.MaxLength = 5;
            this.txtFatherName.Name = "txtFatherName";
            this.san_form1.Setrequiered(this.txtFatherName, false);
            this.san_form1.Setserial(this.txtFatherName, 0);
            this.txtFatherName.Size = new System.Drawing.Size(221, 23);
            this.txtFatherName.TabIndex = 6;
            // 
            // txtModeName
            // 
            this.txtModeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtModeName.Enabled = false;
            this.txtModeName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModeName.Location = new System.Drawing.Point(187, 158);
            this.txtModeName.MaxLength = 5;
            this.txtModeName.Name = "txtModeName";
            this.san_form1.Setrequiered(this.txtModeName, false);
            this.san_form1.Setserial(this.txtModeName, 0);
            this.txtModeName.Size = new System.Drawing.Size(158, 23);
            this.txtModeName.TabIndex = 5;
            // 
            // txtModeCode
            // 
            this.txtModeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtModeCode.Enabled = false;
            this.txtModeCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtModeCode.Location = new System.Drawing.Point(124, 158);
            this.txtModeCode.MaxLength = 5;
            this.txtModeCode.Name = "txtModeCode";
            this.san_form1.Setrequiered(this.txtModeCode, false);
            this.san_form1.Setserial(this.txtModeCode, 0);
            this.txtModeCode.Size = new System.Drawing.Size(57, 23);
            this.txtModeCode.TabIndex = 4;
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGrowerName.Location = new System.Drawing.Point(187, 102);
            this.txtGrowerName.MaxLength = 5;
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(158, 23);
            this.txtGrowerName.TabIndex = 5;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(70, 333);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(111, 38);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "&PROCESS";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(31, 131);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(87, 13);
            this.label4.TabIndex = 4;
            this.label4.Text = "Father Name :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 104);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(88, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Grower Code :";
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
            columns1.column_name = "V_code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "v_name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtVillageCode;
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
            tables1.table_name = "Village";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            helpwork2.Click_On_Control = null;
            helpwork2.col_text = null;
            helpwork2.column_index = 0;
            columns3.alias_name = null;
            columns3.column_as = null;
            columns3.column_name = "g_code";
            columns4.alias_name = null;
            columns4.column_as = null;
            columns4.column_name = "g_name";
            columns5.alias_name = null;
            columns5.column_as = null;
            columns5.column_name = "g_father";
            helpwork2.columns = new sql_san.columns[] {
        columns3,
        columns4,
        columns5};
            helpwork2.current_control = this.txtGrowerCode;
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
            tables2.table_name = "grower";
            helpwork2.table_name = new sql_san.tables[] {
        tables2};
            where1.alias_name = null;
            where1.candition = sql_san.where.where_condition.no;
            where1.col_variable = null;
            where1.column_name = "g_vill";
            where1.control_data = this.txtVillageCode;
            where1.data_from = sql_san.where.da_from.Control;
            where1.dgv_column = 0;
            where1.dgv_row = 0;
            where1.is_date_time = false;
            where1.Text = null;
            where1.wdgv = null;
            helpwork2.whercandi = new sql_san.where[] {
        where1};
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1,
        helpwork2};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtPurchyNo;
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
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // PurchyCancel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(635, 517);
            this.Controls.Add(this.p_main);
            this.Name = "PurchyCancel";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Purchy Cancel / Jama Jari";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PurchyCancel_FormClosed);
            this.Load += new System.EventHandler(this.PurchyCancel_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.MaskedTextBox mtbBringingDate;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtFtn;
        private System.Windows.Forms.TextBox txtVillageName;
        private System.Windows.Forms.TextBox txtVillageCode;
        private System.Windows.Forms.TextBox txtFatherName;
        private System.Windows.Forms.TextBox txtGrowerName;
        private System.Windows.Forms.TextBox txtGrowerCode;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtCol;
        private System.Windows.Forms.TextBox txtSocietyName;
        private System.Windows.Forms.TextBox txtPurchyNo;
        private System.Windows.Forms.TextBox txtSocietyCode;
        private System.Windows.Forms.TextBox txtModeName;
        private System.Windows.Forms.TextBox txtModeCode;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.MaskedTextBox mtbCancelDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.RadioButton rblJamaJari;
        private System.Windows.Forms.RadioButton rblCancel;
        private System.Windows.Forms.GroupBox groupBox1;
        private UserManagement.UserActions userActions1;
    }
}