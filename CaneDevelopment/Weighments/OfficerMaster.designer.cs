namespace CaneDevelopment.Master
{
    partial class OfficerMaster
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
            this.txtOfficerCode = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.ChkActive = new System.Windows.Forms.CheckBox();
            this.button2 = new System.Windows.Forms.Button();
            this.btnsave = new System.Windows.Forms.Button();
            this.txtOfficerName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtOfficerCode
            // 
            this.txtOfficerCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOfficerCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtOfficerCode.Location = new System.Drawing.Point(152, 25);
            this.txtOfficerCode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtOfficerCode.Name = "txtOfficerCode";
            this.san_form1.Setrequiered(this.txtOfficerCode, false);
            this.san_form1.Setserial(this.txtOfficerCode, 0);
            this.txtOfficerCode.Size = new System.Drawing.Size(66, 23);
            this.txtOfficerCode.TabIndex = 0;
            this.txtOfficerCode.TextChanged += new System.EventHandler(this.txtOfficerCode_TextChanged);
            this.txtOfficerCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtCentreCode_KeyDown);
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
            columns1.column_name = "SAP_EMP_CD";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "SAP_EMP_NM";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtOfficerCode;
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
            tables1.table_name = "SAP_EMP_MAST";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtOfficerCode;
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
            this.groupBox2.Controls.Add(this.gv_dispaly);
            this.groupBox2.Controls.Add(this.ChkActive);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.btnsave);
            this.groupBox2.Controls.Add(this.txtOfficerName);
            this.groupBox2.Controls.Add(this.txtOfficerCode);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(455, 266);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Officer Master";
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(-6, 133);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(461, 136);
            this.gv_dispaly.TabIndex = 67;
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick);
            // 
            // ChkActive
            // 
            this.ChkActive.AutoSize = true;
            this.ChkActive.Location = new System.Drawing.Point(152, 60);
            this.ChkActive.Name = "ChkActive";
            this.san_form1.Setrequiered(this.ChkActive, false);
            this.san_form1.Setserial(this.ChkActive, 0);
            this.ChkActive.Size = new System.Drawing.Size(71, 19);
            this.ChkActive.TabIndex = 66;
            this.ChkActive.Text = "Is Active";
            this.ChkActive.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(242, 91);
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
            // btnsave
            // 
            this.btnsave.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnsave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnsave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnsave.Location = new System.Drawing.Point(152, 91);
            this.btnsave.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.btnsave.Name = "btnsave";
            this.btnsave.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.san_form1.Setrequiered(this.btnsave, false);
            this.san_form1.Setserial(this.btnsave, 0);
            this.btnsave.Size = new System.Drawing.Size(86, 35);
            this.btnsave.TabIndex = 7;
            this.btnsave.Text = "Save";
            this.btnsave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnsave.UseVisualStyleBackColor = true;
            this.btnsave.Click += new System.EventHandler(this.btnsave_Click);
            // 
            // txtOfficerName
            // 
            this.txtOfficerName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtOfficerName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtOfficerName.Location = new System.Drawing.Point(222, 25);
            this.txtOfficerName.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtOfficerName.Name = "txtOfficerName";
            this.san_form1.Setrequiered(this.txtOfficerName, false);
            this.san_form1.Setserial(this.txtOfficerName, 0);
            this.txtOfficerName.Size = new System.Drawing.Size(157, 23);
            this.txtOfficerName.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(66, 29);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(82, 15);
            this.label2.TabIndex = 64;
            this.label2.Text = "Officer Code :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // OfficerMaster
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
            this.Name = "OfficerMaster";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Officer Master";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.OfficerMaster_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).EndInit();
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
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btnsave;
        private System.Windows.Forms.TextBox txtOfficerName;
        private System.Windows.Forms.TextBox txtOfficerCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox ChkActive;
        private System.Windows.Forms.DataGridView gv_dispaly;
    }
}