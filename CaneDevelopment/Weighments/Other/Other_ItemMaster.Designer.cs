namespace CaneDevelopment.Weighments
{
    partial class Other_ItemMaster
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
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtScardNumber = new System.Windows.Forms.TextBox();
            this.CbExcisableType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.cblicense = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbIGP = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbWeightmentType = new System.Windows.Forms.ComboBox();
            this.label23 = new System.Windows.Forms.Label();
            this.CbIsSugar = new System.Windows.Forms.CheckBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.txtVibName = new System.Windows.Forms.TextBox();
            this.txtVibCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCode
            // 
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.Location = new System.Drawing.Point(124, 22);
            this.txtCode.MaxLength = 10;
            this.txtCode.Name = "txtCode";
            this.san_form1.Setrequiered(this.txtCode, false);
            this.san_form1.Setserial(this.txtCode, 0);
            this.txtCode.Size = new System.Drawing.Size(74, 23);
            this.txtCode.TabIndex = 0;
            this.txtCode.Leave += new System.EventHandler(this.txtconid_Leave);
            // 
            // txtName
            // 
            this.txtName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtName.Location = new System.Drawing.Point(201, 22);
            this.txtName.MaxLength = 100;
            this.txtName.Name = "txtName";
            this.san_form1.Setrequiered(this.txtName, false);
            this.san_form1.Setserial(this.txtName, 0);
            this.txtName.Size = new System.Drawing.Size(227, 23);
            this.txtName.TabIndex = 1;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(60, 45);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(765, 385);
            this.p_main.TabIndex = 0;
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
            this.panel2.Size = new System.Drawing.Size(759, 376);
            this.panel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.CbExcisableType);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.cblicense);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.cbIGP);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.cbWeightmentType);
            this.groupBox1.Controls.Add(this.label23);
            this.groupBox1.Controls.Add(this.CbIsSugar);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.txtName);
            this.groupBox1.Controls.Add(this.txtCode);
            this.groupBox1.Location = new System.Drawing.Point(4, 3);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(752, 168);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Item Master";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtScardNumber);
            this.groupBox2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(474, 106);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(263, 56);
            this.groupBox2.TabIndex = 9;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Search";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(5, 24);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(52, 18);
            this.label6.TabIndex = 10;
            this.label6.Text = "Name :";
            // 
            // txtScardNumber
            // 
            this.txtScardNumber.Location = new System.Drawing.Point(63, 20);
            this.txtScardNumber.MaxLength = 8;
            this.txtScardNumber.Name = "txtScardNumber";
            this.san_form1.Setrequiered(this.txtScardNumber, false);
            this.san_form1.Setserial(this.txtScardNumber, 0);
            this.txtScardNumber.Size = new System.Drawing.Size(162, 26);
            this.txtScardNumber.TabIndex = 0;
            this.txtScardNumber.TextChanged += new System.EventHandler(this.txtScardNumber_TextChanged);
            // 
            // CbExcisableType
            // 
            this.CbExcisableType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CbExcisableType.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CbExcisableType.FormattingEnabled = true;
            this.CbExcisableType.Items.AddRange(new object[] {
            "Non-Excisable",
            "Excisable"});
            this.CbExcisableType.Location = new System.Drawing.Point(546, 20);
            this.CbExcisableType.Name = "CbExcisableType";
            this.san_form1.Setrequiered(this.CbExcisableType, false);
            this.san_form1.Setserial(this.CbExcisableType, 0);
            this.CbExcisableType.Size = new System.Drawing.Size(148, 26);
            this.CbExcisableType.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(452, 26);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(88, 15);
            this.label3.TabIndex = 63;
            this.label3.Text = "Excisable Type:";
            // 
            // cblicense
            // 
            this.cblicense.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cblicense.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cblicense.FormattingEnabled = true;
            this.cblicense.Location = new System.Drawing.Point(437, 50);
            this.cblicense.Name = "cblicense";
            this.san_form1.Setrequiered(this.cblicense, false);
            this.san_form1.Setserial(this.cblicense, 0);
            this.cblicense.Size = new System.Drawing.Size(260, 26);
            this.cblicense.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(380, 56);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(51, 15);
            this.label4.TabIndex = 63;
            this.label4.Text = "License:";
            // 
            // cbIGP
            // 
            this.cbIGP.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbIGP.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbIGP.FormattingEnabled = true;
            this.cbIGP.Items.AddRange(new object[] {
            "Yes",
            "No"});
            this.cbIGP.Location = new System.Drawing.Point(124, 79);
            this.cbIGP.Name = "cbIGP";
            this.san_form1.Setrequiered(this.cbIGP, false);
            this.san_form1.Setserial(this.cbIGP, 0);
            this.cbIGP.Size = new System.Drawing.Size(148, 26);
            this.cbIGP.TabIndex = 5;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(32, 85);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(85, 15);
            this.label7.TabIndex = 63;
            this.label7.Text = "DO No Check :";
            // 
            // cbWeightmentType
            // 
            this.cbWeightmentType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWeightmentType.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbWeightmentType.FormattingEnabled = true;
            this.cbWeightmentType.Items.AddRange(new object[] {
            "Outward",
            "Inward"});
            this.cbWeightmentType.Location = new System.Drawing.Point(124, 50);
            this.cbWeightmentType.Name = "cbWeightmentType";
            this.san_form1.Setrequiered(this.cbWeightmentType, false);
            this.san_form1.Setserial(this.cbWeightmentType, 0);
            this.cbWeightmentType.Size = new System.Drawing.Size(148, 26);
            this.cbWeightmentType.TabIndex = 3;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label23.Location = new System.Drawing.Point(7, 56);
            this.label23.Name = "label23";
            this.san_form1.Setrequiered(this.label23, false);
            this.san_form1.Setserial(this.label23, 0);
            this.label23.Size = new System.Drawing.Size(110, 15);
            this.label23.TabIndex = 63;
            this.label23.Text = "Weightment Type:";
            // 
            // CbIsSugar
            // 
            this.CbIsSugar.AutoSize = true;
            this.CbIsSugar.Location = new System.Drawing.Point(437, 82);
            this.CbIsSugar.Name = "CbIsSugar";
            this.san_form1.Setrequiered(this.CbIsSugar, false);
            this.san_form1.Setserial(this.CbIsSugar, 0);
            this.CbIsSugar.Size = new System.Drawing.Size(96, 19);
            this.CbIsSugar.TabIndex = 3;
            this.CbIsSugar.Text = "Is Sugar Item";
            this.CbIsSugar.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(338, 112);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 8;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(75, 26);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(42, 15);
            this.label5.TabIndex = 39;
            this.label5.Text = "Code :";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(124, 112);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(13, 0, 13, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 6;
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
            this.button3.Location = new System.Drawing.Point(222, 112);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button3, false);
            this.san_form1.Setserial(this.button3, 0);
            this.button3.Size = new System.Drawing.Size(90, 32);
            this.button3.TabIndex = 7;
            this.button3.Text = "NEW";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToAddRows = false;
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(4, 177);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(752, 195);
            this.gv_dispaly.TabIndex = 1;
            this.gv_dispaly.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.gv_dispaly_UserDeletingRow);
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick_1);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(858, 344);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(56, 13);
            this.label2.TabIndex = 39;
            this.label2.Text = "Vib Code :";
            this.label2.Visible = false;
            // 
            // txtVibName
            // 
            this.txtVibName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVibName.Enabled = false;
            this.txtVibName.Location = new System.Drawing.Point(1004, 341);
            this.txtVibName.MaxLength = 100;
            this.txtVibName.Name = "txtVibName";
            this.san_form1.Setrequiered(this.txtVibName, false);
            this.san_form1.Setserial(this.txtVibName, 0);
            this.txtVibName.Size = new System.Drawing.Size(227, 20);
            this.txtVibName.TabIndex = 5;
            this.txtVibName.Visible = false;
            // 
            // txtVibCode
            // 
            this.txtVibCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVibCode.Location = new System.Drawing.Point(927, 340);
            this.txtVibCode.MaxLength = 10;
            this.txtVibCode.Name = "txtVibCode";
            this.san_form1.Setrequiered(this.txtVibCode, false);
            this.san_form1.Setserial(this.txtVibCode, 0);
            this.txtVibCode.Size = new System.Drawing.Size(74, 20);
            this.txtVibCode.TabIndex = 4;
            this.txtVibCode.Visible = false;
            this.txtVibCode.TextChanged += new System.EventHandler(this.txtVibCode_TextChanged);
            this.txtVibCode.DoubleClick += new System.EventHandler(this.txtVibCode_DoubleClick);
            this.txtVibCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtVibCode_KeyDown);
            this.txtVibCode.Leave += new System.EventHandler(this.txtVibCode_Leave);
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
            numberfields1.num_control = this.txtCode;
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
            // Other_ItemMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(968, 666);
            this.Controls.Add(this.p_main);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtVibCode);
            this.Controls.Add(this.txtVibName);
            this.Name = "Other_ItemMaster";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Item Master";
            this.Load += new System.EventHandler(this.ParameterSetting_Load);
            this.Controls.SetChildIndex(this.txtVibName, 0);
            this.Controls.SetChildIndex(this.txtVibCode, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView gv_dispaly;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private sql_san.san_form san_form1;      
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.CheckBox CbIsSugar;
        private System.Windows.Forms.ComboBox cbWeightmentType;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtVibName;
        private System.Windows.Forms.TextBox txtVibCode;
        private System.Windows.Forms.ComboBox CbExcisableType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cblicense;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtScardNumber;
        private System.Windows.Forms.ComboBox cbIGP;
        private System.Windows.Forms.Label label7;
    }
}