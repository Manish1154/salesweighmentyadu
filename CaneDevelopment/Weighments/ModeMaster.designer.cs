namespace CaneDevelopment.Master
{
    partial class ModeMaster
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
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            sql_san.numberfields numberfields6 = new sql_san.numberfields();
            sql_san.numberfields numberfields7 = new sql_san.numberfields();
            this.txtModeCode = new System.Windows.Forms.TextBox();
            this.txtmingrwt = new System.Windows.Forms.TextBox();
            this.txtmaxgrwt = new System.Windows.Forms.TextBox();
            this.txtmintarewt = new System.Windows.Forms.TextBox();
            this.txtmaxtarewt = new System.Windows.Forms.TextBox();
            this.txtminnetwt = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtModeName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.txtmaxnetwt = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtModeCode
            // 
            this.txtModeCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtModeCode.Location = new System.Drawing.Point(152, 54);
            this.txtModeCode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtModeCode.Name = "txtModeCode";
            this.san_form1.Setrequiered(this.txtModeCode, false);
            this.san_form1.Setserial(this.txtModeCode, 0);
            this.txtModeCode.Size = new System.Drawing.Size(66, 23);
            this.txtModeCode.TabIndex = 0;
            this.txtModeCode.TextChanged += new System.EventHandler(this.txtModeCode_TextChanged);
            this.txtModeCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtModeCode_KeyDown);
            this.txtModeCode.Leave += new System.EventHandler(this.txtModeCode_Leave);
            // 
            // txtmingrwt
            // 
            this.txtmingrwt.BackColor = System.Drawing.Color.Khaki;
            this.txtmingrwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmingrwt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmingrwt.Location = new System.Drawing.Point(152, 82);
            this.txtmingrwt.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmingrwt.Name = "txtmingrwt";
            this.san_form1.Setrequiered(this.txtmingrwt, false);
            this.san_form1.Setserial(this.txtmingrwt, 0);
            this.txtmingrwt.Size = new System.Drawing.Size(66, 23);
            this.txtmingrwt.TabIndex = 2;
            // 
            // txtmaxgrwt
            // 
            this.txtmaxgrwt.BackColor = System.Drawing.Color.Khaki;
            this.txtmaxgrwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmaxgrwt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmaxgrwt.Location = new System.Drawing.Point(318, 82);
            this.txtmaxgrwt.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmaxgrwt.Name = "txtmaxgrwt";
            this.san_form1.Setrequiered(this.txtmaxgrwt, false);
            this.san_form1.Setserial(this.txtmaxgrwt, 0);
            this.txtmaxgrwt.Size = new System.Drawing.Size(61, 23);
            this.txtmaxgrwt.TabIndex = 3;
            // 
            // txtmintarewt
            // 
            this.txtmintarewt.BackColor = System.Drawing.Color.Khaki;
            this.txtmintarewt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmintarewt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmintarewt.Location = new System.Drawing.Point(152, 111);
            this.txtmintarewt.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmintarewt.Name = "txtmintarewt";
            this.san_form1.Setrequiered(this.txtmintarewt, false);
            this.san_form1.Setserial(this.txtmintarewt, 0);
            this.txtmintarewt.Size = new System.Drawing.Size(66, 23);
            this.txtmintarewt.TabIndex = 4;
            // 
            // txtmaxtarewt
            // 
            this.txtmaxtarewt.BackColor = System.Drawing.Color.Khaki;
            this.txtmaxtarewt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmaxtarewt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmaxtarewt.Location = new System.Drawing.Point(318, 111);
            this.txtmaxtarewt.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmaxtarewt.Name = "txtmaxtarewt";
            this.san_form1.Setrequiered(this.txtmaxtarewt, false);
            this.san_form1.Setserial(this.txtmaxtarewt, 0);
            this.txtmaxtarewt.Size = new System.Drawing.Size(61, 23);
            this.txtmaxtarewt.TabIndex = 5;
            // 
            // txtminnetwt
            // 
            this.txtminnetwt.BackColor = System.Drawing.Color.Khaki;
            this.txtminnetwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtminnetwt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtminnetwt.Location = new System.Drawing.Point(152, 140);
            this.txtminnetwt.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtminnetwt.Name = "txtminnetwt";
            this.san_form1.Setrequiered(this.txtminnetwt, false);
            this.san_form1.Setserial(this.txtminnetwt, 0);
            this.txtminnetwt.Size = new System.Drawing.Size(66, 23);
            this.txtminnetwt.TabIndex = 6;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 18F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(157, 27);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(153, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mode Master ";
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
            columns1.column_name = "Md_Code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "Md_Name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtModeCode;
            helpwork1.custom_list = null;
            helpwork1.Default_key = false;
            helpwork1.fill_control = null;
            helpwork1.group_by = null;
            helpwork1.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork1.Next_control = null;
            helpwork1.On_key = System.Windows.Forms.Keys.F1;
            helpwork1.order_by = null;
            helpwork1.search_on_index = 0;
            helpwork1.sql_con = 0;
            tables1.alias_name = null;
            tables1.on_column = null;
            tables1.on_palias = null;
            tables1.on_pcolumn = null;
            tables1.table_name = "Vib_Modes";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtModeCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtmingrwt;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtmaxgrwt;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtmintarewt;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtmaxtarewt;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            numberfields6.num_control = this.txtminnetwt;
            numberfields6.num_type = sql_san.san_form.numbertype.number;
            numberfields7.num_control = this.txtmaxnetwt;
            numberfields7.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4,
        numberfields5,
        numberfields6,
        numberfields7};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(230, 103);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(467, 280);
            this.p_main.TabIndex = 40;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(461, 274);
            this.panel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtmaxnetwt);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtminnetwt);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtmaxtarewt);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.txtmingrwt);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.txtModeName);
            this.groupBox2.Controls.Add(this.txtmintarewt);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.txtmaxgrwt);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtModeCode);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(455, 266);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Mode Master";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(65, 144);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(85, 15);
            this.label3.TabIndex = 69;
            this.label3.Text = "Min Net Wgt :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(226, 115);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(89, 15);
            this.label9.TabIndex = 67;
            this.label9.Text = "Max Tare Wgt :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(56, 86);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(94, 15);
            this.label8.TabIndex = 66;
            this.label8.Text = "Min Gross Wgt :";
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(242, 175);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(8, 0, 1, 0);
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(60, 35);
            this.button2.TabIndex = 65;
            this.button2.Text = "&Exit";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(152, 175);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(86, 35);
            this.button1.TabIndex = 7;
            this.button1.Text = "&Update";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtModeName
            // 
            this.txtModeName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtModeName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtModeName.Location = new System.Drawing.Point(222, 54);
            this.txtModeName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtModeName.Name = "txtModeName";
            this.txtModeName.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtModeName, false);
            this.san_form1.Setserial(this.txtModeName, 0);
            this.txtModeName.Size = new System.Drawing.Size(157, 23);
            this.txtModeName.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(63, 115);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(87, 15);
            this.label7.TabIndex = 63;
            this.label7.Text = "Min Tare Wgt :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(219, 86);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(96, 15);
            this.label6.TabIndex = 62;
            this.label6.Text = "Max Gross Wgt :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(73, 58);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(77, 15);
            this.label2.TabIndex = 64;
            this.label2.Text = "Mode Code :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // txtmaxnetwt
            // 
            this.txtmaxnetwt.BackColor = System.Drawing.Color.Khaki;
            this.txtmaxnetwt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmaxnetwt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmaxnetwt.Location = new System.Drawing.Point(318, 141);
            this.txtmaxnetwt.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmaxnetwt.MaxLength = 999;
            this.txtmaxnetwt.Name = "txtmaxnetwt";
            this.san_form1.Setrequiered(this.txtmaxnetwt, false);
            this.san_form1.Setserial(this.txtmaxnetwt, 0);
            this.txtmaxnetwt.Size = new System.Drawing.Size(61, 23);
            this.txtmaxnetwt.TabIndex = 70;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(228, 145);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(87, 15);
            this.label4.TabIndex = 71;
            this.label4.Text = "Max Net Wgt :";
            // 
            // ModeMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(928, 450);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModeMaster";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mode Master";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.ModeMaster_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtminnetwt;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtmaxtarewt;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtmingrwt;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtModeName;
        private System.Windows.Forms.TextBox txtmintarewt;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtmaxgrwt;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtModeCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtmaxnetwt;
        private System.Windows.Forms.Label label4;
    }
}