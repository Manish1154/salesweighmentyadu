namespace CaneDevelopment.Master
{
    partial class TruckMaster
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;  

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed;   otherwise, false.</param>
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
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            this.txtTransCode = new System.Windows.Forms.TextBox();
            this.txtMinweight = new System.Windows.Forms.TextBox();
            this.txtMaxWeight = new System.Windows.Forms.TextBox();
            this.txtMinTare = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtTransName = new System.Windows.Forms.TextBox();
            this.txtTruckNo = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.chkIslock = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtTransCode
            // 
            this.txtTransCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransCode.Location = new System.Drawing.Point(92, 61);
            this.txtTransCode.Name = "txtTransCode";
            this.san_form1.Setrequiered(this.txtTransCode, false);
            this.san_form1.Setserial(this.txtTransCode, 0);
            this.txtTransCode.Size = new System.Drawing.Size(61, 23);
            this.txtTransCode.TabIndex = 1;
            this.txtTransCode.TextChanged += new System.EventHandler(this.txtTransCode_TextChanged);
            // 
            // txtMinweight
            // 
            this.txtMinweight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMinweight.Location = new System.Drawing.Point(92, 86);
            this.txtMinweight.Name = "txtMinweight";
            this.san_form1.Setrequiered(this.txtMinweight, false);
            this.san_form1.Setserial(this.txtMinweight, 0);
            this.txtMinweight.Size = new System.Drawing.Size(61, 23);
            this.txtMinweight.TabIndex = 3;
            // 
            // txtMaxWeight
            // 
            this.txtMaxWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaxWeight.Location = new System.Drawing.Point(243, 86);
            this.txtMaxWeight.Name = "txtMaxWeight";
            this.san_form1.Setrequiered(this.txtMaxWeight, false);
            this.san_form1.Setserial(this.txtMaxWeight, 0);
            this.txtMaxWeight.Size = new System.Drawing.Size(61, 23);
            this.txtMaxWeight.TabIndex = 4;
            // 
            // txtMinTare
            // 
            this.txtMinTare.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMinTare.Location = new System.Drawing.Point(92, 111);
            this.txtMinTare.Name = "txtMinTare";
            this.san_form1.Setrequiered(this.txtMinTare, false);
            this.san_form1.Setserial(this.txtMinTare, 0);
            this.txtMinTare.Size = new System.Drawing.Size(61, 23);
            this.txtMinTare.TabIndex = 5;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtToken);
            this.panel1.Controls.Add(this.txtMaxWeight);
            this.panel1.Controls.Add(this.txtMinTare);
            this.panel1.Controls.Add(this.txtMinweight);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.txtTransName);
            this.panel1.Controls.Add(this.txtTransCode);
            this.panel1.Controls.Add(this.txtTruckNo);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.chkIslock);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 8);
            this.panel1.Name = "panel1";
            this.san_form1.Setrequiered(this.panel1, false);
            this.san_form1.Setserial(this.panel1, 0);
            this.panel1.Size = new System.Drawing.Size(318, 208);
            this.panel1.TabIndex = 0;
            // 
            // txtToken
            // 
            this.txtToken.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtToken.Location = new System.Drawing.Point(92, 137);
            this.txtToken.Name = "txtToken";
            this.san_form1.Setrequiered(this.txtToken, false);
            this.san_form1.Setserial(this.txtToken, 0);
            this.txtToken.Size = new System.Drawing.Size(61, 23);
            this.txtToken.TabIndex = 7;
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(185, 164);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(87, 38);
            this.button2.TabIndex = 9;
            this.button2.Text = "&DELETE";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(92, 164);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(87, 38);
            this.button1.TabIndex = 8;
            this.button1.Text = "&SAVE";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtTransName
            // 
            this.txtTransName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransName.Enabled = false;
            this.txtTransName.Location = new System.Drawing.Point(156, 61);
            this.txtTransName.Name = "txtTransName";
            this.san_form1.Setrequiered(this.txtTransName, false);
            this.san_form1.Setserial(this.txtTransName, 0);
            this.txtTransName.Size = new System.Drawing.Size(148, 23);
            this.txtTransName.TabIndex = 2;
            // 
            // txtTruckNo
            // 
            this.txtTruckNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTruckNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTruckNo.Location = new System.Drawing.Point(92, 36);
            this.txtTruckNo.Name = "txtTruckNo";
            this.san_form1.Setrequiered(this.txtTruckNo, false);
            this.san_form1.Setserial(this.txtTruckNo, 0);
            this.txtTruckNo.Size = new System.Drawing.Size(212, 23);
            this.txtTruckNo.TabIndex = 0;
            this.txtTruckNo.Leave += new System.EventHandler(this.txtTruckNo_Leave);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(159, 90);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(86, 15);
            this.label7.TabIndex = 35;
            this.label7.Text = "Max.  Weight :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(26, 115);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(67, 15);
            this.label8.TabIndex = 35;
            this.label8.Text = "Min.  Tare :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(16, 141);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(77, 15);
            this.label5.TabIndex = 39;
            this.label5.Text = "Token Code :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 90);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(84, 15);
            this.label4.TabIndex = 35;
            this.label4.Text = "Min.  Weight :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(15, 65);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(78, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Transporter :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(32, 40);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(61, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Truck No :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 18F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(108, 2);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(143, 29);
            this.label6.TabIndex = 40;
            this.label6.Text = "Truck Master";
            // 
            // chkIslock
            // 
            this.chkIslock.AutoSize = true;
            this.chkIslock.Location = new System.Drawing.Point(243, 113);
            this.chkIslock.Name = "chkIslock";
            this.san_form1.Setrequiered(this.chkIslock, false);
            this.san_form1.Setserial(this.chkIslock, 0);
            this.chkIslock.Size = new System.Drawing.Size(44, 19);
            this.chkIslock.TabIndex = 6;
            this.chkIslock.Text = "NO";
            this.chkIslock.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(207, 115);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(38, 15);
            this.label1.TabIndex = 4;
            this.label1.Text = "Lock :";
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
            columns1.column_name = "TR_CODE";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "TR_NAME";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtTransCode;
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
            tables1.table_name = "Transporter";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtTransCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtMinweight;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtMaxWeight;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtMinTare;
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // TruckMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.button2;
            this.ClientSize = new System.Drawing.Size(343, 228);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "TruckMaster";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "TruckMaster";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.TruckMaster_FormClosed);
            this.Load += new System.EventHandler(this.TruckMaster_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;  
        private System.Windows.Forms.Button button2;  
        private System.Windows.Forms.Button button1;  
        private System.Windows.Forms.TextBox txtTransName;  
        private System.Windows.Forms.TextBox txtTransCode;  
        private System.Windows.Forms.Label label3;  
        private System.Windows.Forms.TextBox txtTruckNo;
        private System.Windows.Forms.Label label2;  
        private System.Windows.Forms.TextBox txtMinweight;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.CheckBox chkIslock;
        private System.Windows.Forms.Label label1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox txtToken;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.TextBox txtMaxWeight;
        private System.Windows.Forms.TextBox txtMinTare;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;  
    }
}