namespace CaneDevelopment.Weighments
{
    partial class CancelForm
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
            this.txtIndent = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.CmbCaneCategory = new System.Windows.Forms.ComboBox();
            this.dtpD = new System.Windows.Forms.DateTimePicker();
            this.txtFinalWeight = new System.Windows.Forms.TextBox();
            this.txtJoonaWeight = new System.Windows.Forms.TextBox();
            this.txtTareWeight = new System.Windows.Forms.TextBox();
            this.txtGrosswt = new System.Windows.Forms.TextBox();
            this.txtVarietyCode = new System.Windows.Forms.TextBox();
            this.txtVarietyName = new System.Windows.Forms.TextBox();
            this.txtModeOfSupp = new System.Windows.Forms.TextBox();
            this.txtSuppName = new System.Windows.Forms.TextBox();
            this.txtSoHo = new System.Windows.Forms.TextBox();
            this.txtGrowerCode = new System.Windows.Forms.TextBox();
            this.txtGrowerName = new System.Windows.Forms.TextBox();
            this.txtVillCode = new System.Windows.Forms.TextBox();
            this.txtVillName = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtTokenNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnCancel = new System.Windows.Forms.Button();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new sql_san.information_panel();
            this.button1 = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.groupBox2.SuspendLayout();
            this.p_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtIndent
            // 
            this.txtIndent.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIndent.Location = new System.Drawing.Point(109, 15);
            this.txtIndent.Name = "txtIndent";
            this.san_form1.Setrequiered(this.txtIndent, false);
            this.san_form1.Setserial(this.txtIndent, 0);
            this.txtIndent.Size = new System.Drawing.Size(108, 23);
            this.txtIndent.TabIndex = 0;
            this.txtIndent.TextChanged += new System.EventHandler(this.txtIndent_TextChanged);
            this.txtIndent.Leave += new System.EventHandler(this.txtIndent_Leave);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtIndent);
            this.groupBox2.Controls.Add(this.CmbCaneCategory);
            this.groupBox2.Controls.Add(this.dtpD);
            this.groupBox2.Controls.Add(this.txtFinalWeight);
            this.groupBox2.Controls.Add(this.txtJoonaWeight);
            this.groupBox2.Controls.Add(this.txtTareWeight);
            this.groupBox2.Controls.Add(this.txtGrosswt);
            this.groupBox2.Controls.Add(this.txtVarietyCode);
            this.groupBox2.Controls.Add(this.txtVarietyName);
            this.groupBox2.Controls.Add(this.txtModeOfSupp);
            this.groupBox2.Controls.Add(this.txtSuppName);
            this.groupBox2.Controls.Add(this.txtSoHo);
            this.groupBox2.Controls.Add(this.txtGrowerCode);
            this.groupBox2.Controls.Add(this.txtGrowerName);
            this.groupBox2.Controls.Add(this.txtVillCode);
            this.groupBox2.Controls.Add(this.txtVillName);
            this.groupBox2.Controls.Add(this.label13);
            this.groupBox2.Controls.Add(this.lblStatus);
            this.groupBox2.Controls.Add(this.label10);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtTokenNo);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label14);
            this.groupBox2.Controls.Add(this.label12);
            this.groupBox2.Controls.Add(this.label11);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(3, 23);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(413, 276);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            // 
            // CmbCaneCategory
            // 
            this.CmbCaneCategory.BackColor = System.Drawing.Color.White;
            this.CmbCaneCategory.Enabled = false;
            this.CmbCaneCategory.FormattingEnabled = true;
            this.CmbCaneCategory.Location = new System.Drawing.Point(109, 191);
            this.CmbCaneCategory.Name = "CmbCaneCategory";
            this.san_form1.Setrequiered(this.CmbCaneCategory, false);
            this.san_form1.Setserial(this.CmbCaneCategory, 0);
            this.CmbCaneCategory.Size = new System.Drawing.Size(248, 23);
            this.CmbCaneCategory.TabIndex = 12;
            // 
            // dtpD
            // 
            this.dtpD.CustomFormat = "dd/MM/yyyy";
            this.dtpD.Enabled = false;
            this.dtpD.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpD.Location = new System.Drawing.Point(268, 41);
            this.dtpD.Name = "dtpD";
            this.san_form1.Setrequiered(this.dtpD, false);
            this.san_form1.Setserial(this.dtpD, 0);
            this.dtpD.Size = new System.Drawing.Size(89, 23);
            this.dtpD.TabIndex = 2;
            // 
            // txtFinalWeight
            // 
            this.txtFinalWeight.BackColor = System.Drawing.Color.White;
            this.txtFinalWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFinalWeight.Enabled = false;
            this.txtFinalWeight.Location = new System.Drawing.Point(274, 241);
            this.txtFinalWeight.Name = "txtFinalWeight";
            this.san_form1.Setrequiered(this.txtFinalWeight, false);
            this.san_form1.Setserial(this.txtFinalWeight, 0);
            this.txtFinalWeight.Size = new System.Drawing.Size(83, 23);
            this.txtFinalWeight.TabIndex = 16;
            // 
            // txtJoonaWeight
            // 
            this.txtJoonaWeight.BackColor = System.Drawing.Color.White;
            this.txtJoonaWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJoonaWeight.Enabled = false;
            this.txtJoonaWeight.Location = new System.Drawing.Point(109, 241);
            this.txtJoonaWeight.Name = "txtJoonaWeight";
            this.san_form1.Setrequiered(this.txtJoonaWeight, false);
            this.san_form1.Setserial(this.txtJoonaWeight, 0);
            this.txtJoonaWeight.Size = new System.Drawing.Size(83, 23);
            this.txtJoonaWeight.TabIndex = 15;
            // 
            // txtTareWeight
            // 
            this.txtTareWeight.BackColor = System.Drawing.Color.White;
            this.txtTareWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareWeight.Enabled = false;
            this.txtTareWeight.Location = new System.Drawing.Point(274, 216);
            this.txtTareWeight.Name = "txtTareWeight";
            this.san_form1.Setrequiered(this.txtTareWeight, false);
            this.san_form1.Setserial(this.txtTareWeight, 0);
            this.txtTareWeight.Size = new System.Drawing.Size(83, 23);
            this.txtTareWeight.TabIndex = 14;
            // 
            // txtGrosswt
            // 
            this.txtGrosswt.BackColor = System.Drawing.Color.White;
            this.txtGrosswt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrosswt.Enabled = false;
            this.txtGrosswt.Location = new System.Drawing.Point(109, 216);
            this.txtGrosswt.Name = "txtGrosswt";
            this.san_form1.Setrequiered(this.txtGrosswt, false);
            this.san_form1.Setserial(this.txtGrosswt, 0);
            this.txtGrosswt.Size = new System.Drawing.Size(83, 23);
            this.txtGrosswt.TabIndex = 13;
            // 
            // txtVarietyCode
            // 
            this.txtVarietyCode.BackColor = System.Drawing.Color.White;
            this.txtVarietyCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyCode.Enabled = false;
            this.txtVarietyCode.Location = new System.Drawing.Point(109, 166);
            this.txtVarietyCode.Name = "txtVarietyCode";
            this.san_form1.Setrequiered(this.txtVarietyCode, false);
            this.san_form1.Setserial(this.txtVarietyCode, 0);
            this.txtVarietyCode.Size = new System.Drawing.Size(54, 23);
            this.txtVarietyCode.TabIndex = 10;
            // 
            // txtVarietyName
            // 
            this.txtVarietyName.BackColor = System.Drawing.Color.White;
            this.txtVarietyName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVarietyName.Enabled = false;
            this.txtVarietyName.Location = new System.Drawing.Point(166, 166);
            this.txtVarietyName.Name = "txtVarietyName";
            this.san_form1.Setrequiered(this.txtVarietyName, false);
            this.san_form1.Setserial(this.txtVarietyName, 0);
            this.txtVarietyName.Size = new System.Drawing.Size(191, 23);
            this.txtVarietyName.TabIndex = 11;
            // 
            // txtModeOfSupp
            // 
            this.txtModeOfSupp.BackColor = System.Drawing.Color.White;
            this.txtModeOfSupp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeOfSupp.Enabled = false;
            this.txtModeOfSupp.Location = new System.Drawing.Point(109, 141);
            this.txtModeOfSupp.Name = "txtModeOfSupp";
            this.san_form1.Setrequiered(this.txtModeOfSupp, false);
            this.san_form1.Setserial(this.txtModeOfSupp, 0);
            this.txtModeOfSupp.Size = new System.Drawing.Size(54, 23);
            this.txtModeOfSupp.TabIndex = 8;
            // 
            // txtSuppName
            // 
            this.txtSuppName.BackColor = System.Drawing.Color.White;
            this.txtSuppName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSuppName.Enabled = false;
            this.txtSuppName.Location = new System.Drawing.Point(167, 141);
            this.txtSuppName.Name = "txtSuppName";
            this.san_form1.Setrequiered(this.txtSuppName, false);
            this.san_form1.Setserial(this.txtSuppName, 0);
            this.txtSuppName.Size = new System.Drawing.Size(190, 23);
            this.txtSuppName.TabIndex = 9;
            // 
            // txtSoHo
            // 
            this.txtSoHo.BackColor = System.Drawing.Color.White;
            this.txtSoHo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSoHo.Enabled = false;
            this.txtSoHo.Location = new System.Drawing.Point(109, 116);
            this.txtSoHo.Name = "txtSoHo";
            this.san_form1.Setrequiered(this.txtSoHo, false);
            this.san_form1.Setserial(this.txtSoHo, 0);
            this.txtSoHo.Size = new System.Drawing.Size(248, 23);
            this.txtSoHo.TabIndex = 7;
            // 
            // txtGrowerCode
            // 
            this.txtGrowerCode.BackColor = System.Drawing.Color.White;
            this.txtGrowerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerCode.Enabled = false;
            this.txtGrowerCode.Location = new System.Drawing.Point(109, 91);
            this.txtGrowerCode.Name = "txtGrowerCode";
            this.san_form1.Setrequiered(this.txtGrowerCode, false);
            this.san_form1.Setserial(this.txtGrowerCode, 0);
            this.txtGrowerCode.Size = new System.Drawing.Size(54, 23);
            this.txtGrowerCode.TabIndex = 5;
            // 
            // txtGrowerName
            // 
            this.txtGrowerName.BackColor = System.Drawing.Color.White;
            this.txtGrowerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrowerName.Enabled = false;
            this.txtGrowerName.Location = new System.Drawing.Point(167, 91);
            this.txtGrowerName.Name = "txtGrowerName";
            this.san_form1.Setrequiered(this.txtGrowerName, false);
            this.san_form1.Setserial(this.txtGrowerName, 0);
            this.txtGrowerName.Size = new System.Drawing.Size(190, 23);
            this.txtGrowerName.TabIndex = 6;
            // 
            // txtVillCode
            // 
            this.txtVillCode.BackColor = System.Drawing.Color.White;
            this.txtVillCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillCode.Enabled = false;
            this.txtVillCode.Location = new System.Drawing.Point(109, 66);
            this.txtVillCode.Name = "txtVillCode";
            this.san_form1.Setrequiered(this.txtVillCode, false);
            this.san_form1.Setserial(this.txtVillCode, 0);
            this.txtVillCode.Size = new System.Drawing.Size(54, 23);
            this.txtVillCode.TabIndex = 3;
            // 
            // txtVillName
            // 
            this.txtVillName.BackColor = System.Drawing.Color.White;
            this.txtVillName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVillName.Enabled = false;
            this.txtVillName.Location = new System.Drawing.Point(167, 66);
            this.txtVillName.Name = "txtVillName";
            this.san_form1.Setrequiered(this.txtVillName, false);
            this.san_form1.Setserial(this.txtVillName, 0);
            this.txtVillName.Size = new System.Drawing.Size(190, 23);
            this.txtVillName.TabIndex = 4;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(193, 245);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(82, 15);
            this.label13.TabIndex = 40;
            this.label13.Text = "Final Weight :";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Calibri", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(223, 11);
            this.lblStatus.Name = "lblStatus";
            this.san_form1.Setrequiered(this.lblStatus, false);
            this.san_form1.Setserial(this.lblStatus, 0);
            this.lblStatus.Size = new System.Drawing.Size(0, 29);
            this.lblStatus.TabIndex = 22;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(220, 45);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(47, 15);
            this.label10.TabIndex = 22;
            this.label10.Text = "Dated :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(19, 245);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(88, 15);
            this.label6.TabIndex = 40;
            this.label6.Text = "Joona Weight :";
            // 
            // txtTokenNo
            // 
            this.txtTokenNo.BackColor = System.Drawing.Color.White;
            this.txtTokenNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTokenNo.Enabled = false;
            this.txtTokenNo.Location = new System.Drawing.Point(109, 41);
            this.txtTokenNo.Name = "txtTokenNo";
            this.san_form1.Setrequiered(this.txtTokenNo, false);
            this.san_form1.Setserial(this.txtTokenNo, 0);
            this.txtTokenNo.Size = new System.Drawing.Size(108, 23);
            this.txtTokenNo.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(195, 220);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(80, 15);
            this.label4.TabIndex = 40;
            this.label4.Text = "Tare Weight :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(35, 19);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(72, 15);
            this.label9.TabIndex = 14;
            this.label9.Text = "Indent No. :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(20, 220);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(87, 15);
            this.label3.TabIndex = 40;
            this.label3.Text = "Gross Weight :";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(54, 170);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(53, 15);
            this.label14.TabIndex = 40;
            this.label14.Text = "Variety :";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(8, 145);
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
            this.label11.Location = new System.Drawing.Point(14, 195);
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
            this.label8.Location = new System.Drawing.Point(50, 120);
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
            this.label7.Location = new System.Drawing.Point(20, 95);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(87, 15);
            this.label7.TabIndex = 28;
            this.label7.Text = "Grower Code :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(26, 70);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(81, 15);
            this.label5.TabIndex = 25;
            this.label5.Text = "Village Code :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(45, 45);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(62, 15);
            this.label2.TabIndex = 14;
            this.label2.Text = "Token No:";
            // 
            // btnCancel
            // 
            this.btnCancel.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(60, 316);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Padding = new System.Windows.Forms.Padding(12, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnCancel, false);
            this.san_form1.Setserial(this.btnCancel, 0);
            this.btnCancel.Size = new System.Drawing.Size(116, 44);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Token Cancel";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            numberfields1.num_control = this.txtIndent;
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
            // p_main
            // 
            this.p_main.AutoScroll = true;
            this.p_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_main.Controls.Add(this.groupBox2);
            this.p_main.Controls.Add(this.button1);
            this.p_main.Controls.Add(this.btnCancel);
            this.p_main.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.p_main.head_background = System.Drawing.Color.Black;
            this.p_main.head_font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_forecolor = System.Drawing.Color.White;
            this.p_main.head_height = 30;
            this.p_main.head_in_centre = false;
            this.p_main.head_text = "Cancel Weghment";
            this.p_main.Location = new System.Drawing.Point(96, 34);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(421, 386);
            this.p_main.TabIndex = 5;
            // 
            // button1
            // 
            this.button1.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(199, 316);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(12, 0, 1, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(116, 44);
            this.button1.TabIndex = 2;
            this.button1.Text = "EXIT";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.btnTokenCancel_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // CancelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(847, 537);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.Name = "CancelForm";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Cancel Form";
            this.Load += new System.EventHandler(this.CancelForm_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.p_main.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.ComboBox CmbCaneCategory;
        private System.Windows.Forms.DateTimePicker dtpD;
        private System.Windows.Forms.TextBox txtVarietyCode;
        private System.Windows.Forms.TextBox txtVarietyName;
        private System.Windows.Forms.Label label14;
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
        private System.Windows.Forms.TextBox txtTokenNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtIndent;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Button btnCancel;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.TextBox txtGrosswt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtFinalWeight;
        private System.Windows.Forms.TextBox txtJoonaWeight;
        private System.Windows.Forms.TextBox txtTareWeight;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private sql_san.information_panel p_main;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblStatus;
    }
}