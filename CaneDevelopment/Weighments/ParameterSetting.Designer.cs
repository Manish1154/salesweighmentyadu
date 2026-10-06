namespace CaneDevelopment.Weighments
{
    partial class ParameterSetting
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
            this.txtconid = new System.Windows.Forms.TextBox();
            this.txtconvalue = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.cbParameterType = new System.Windows.Forms.ComboBox();
            this.txtSearchDesc = new System.Windows.Forms.TextBox();
            this.btnDelete = new System.Windows.Forms.Button();
            this.cbIsActive = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.txtStandard = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbAll = new System.Windows.Forms.CheckBox();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtconid
            // 
            this.txtconid.Location = new System.Drawing.Point(124, 27);
            this.txtconid.MaxLength = 5;
            this.txtconid.Name = "txtconid";
            this.san_form1.Setrequiered(this.txtconid, false);
            this.san_form1.Setserial(this.txtconid, 0);
            this.txtconid.Size = new System.Drawing.Size(100, 23);
            this.txtconid.TabIndex = 0;
            this.txtconid.Leave += new System.EventHandler(this.txtconid_Leave);
            // 
            // txtconvalue
            // 
            this.txtconvalue.Location = new System.Drawing.Point(124, 53);
            this.txtconvalue.MaxLength = 12;
            this.txtconvalue.Name = "txtconvalue";
            this.san_form1.Setrequiered(this.txtconvalue, false);
            this.san_form1.Setserial(this.txtconvalue, 0);
            this.txtconvalue.Size = new System.Drawing.Size(153, 23);
            this.txtconvalue.TabIndex = 1;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(60, 45);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(765, 421);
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
            this.panel2.Size = new System.Drawing.Size(759, 415);
            this.panel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.cbParameterType);
            this.groupBox1.Controls.Add(this.txtSearchDesc);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.cbIsActive);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.txtDescription);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.txtStandard);
            this.groupBox1.Controls.Add(this.txtconvalue);
            this.groupBox1.Controls.Add(this.txtconid);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.cbAll);
            this.groupBox1.Location = new System.Drawing.Point(4, 3);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(752, 183);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Set Control Param";
            // 
            // cbParameterType
            // 
            this.cbParameterType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbParameterType.FormattingEnabled = true;
            this.cbParameterType.Items.AddRange(new object[] {
            "ALL",
            "PURCHASE  TOKEN",
            "CENTRE  TOKEN",
            "PURCHASE  GROSS",
            "CENTRE  GROSS",
            "PURCHASE  TARE",
            "CENTRE  TARE",
            "ADDITIONAL",
            "PRESS MUD",
            "OTHER WIGHTMENT",
            "PURCHY PORTING"});
            this.cbParameterType.Location = new System.Drawing.Point(547, 127);
            this.cbParameterType.Name = "cbParameterType";
            this.san_form1.Setrequiered(this.cbParameterType, false);
            this.san_form1.Setserial(this.cbParameterType, 0);
            this.cbParameterType.Size = new System.Drawing.Size(172, 23);
            this.cbParameterType.TabIndex = 8;
            this.cbParameterType.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // txtSearchDesc
            // 
            this.txtSearchDesc.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtSearchDesc.Location = new System.Drawing.Point(547, 155);
            this.txtSearchDesc.MaxLength = 50;
            this.txtSearchDesc.Name = "txtSearchDesc";
            this.san_form1.Setrequiered(this.txtSearchDesc, false);
            this.san_form1.Setserial(this.txtSearchDesc, 0);
            this.txtSearchDesc.Size = new System.Drawing.Size(172, 23);
            this.txtSearchDesc.TabIndex = 43;
            this.txtSearchDesc.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(323, 138);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // cbIsActive
            // 
            this.cbIsActive.AutoSize = true;
            this.cbIsActive.Location = new System.Drawing.Point(124, 112);
            this.cbIsActive.Name = "cbIsActive";
            this.san_form1.Setrequiered(this.cbIsActive, false);
            this.san_form1.Setserial(this.cbIsActive, 0);
            this.cbIsActive.Size = new System.Drawing.Size(71, 19);
            this.cbIsActive.TabIndex = 4;
            this.cbIsActive.Text = "Is Active";
            this.cbIsActive.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(426, 159);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(115, 15);
            this.label8.TabIndex = 41;
            this.label8.Text = "Search Description :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(439, 131);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(102, 15);
            this.label6.TabIndex = 41;
            this.label6.Text = "Parameter Type :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(47, 31);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(69, 15);
            this.label5.TabIndex = 39;
            this.label5.Text = "Control ID :";
            // 
            // txtDescription
            // 
            this.txtDescription.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDescription.Location = new System.Drawing.Point(124, 78);
            this.txtDescription.MaxLength = 100;
            this.txtDescription.Name = "txtDescription";
            this.san_form1.Setrequiered(this.txtDescription, false);
            this.san_form1.Setserial(this.txtDescription, 0);
            this.txtDescription.Size = new System.Drawing.Size(622, 23);
            this.txtDescription.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 30);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(0, 15);
            this.label4.TabIndex = 37;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(128, 138);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(13, 0, 13, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 5;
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
            this.button3.Location = new System.Drawing.Point(226, 138);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button3, false);
            this.san_form1.Setserial(this.button3, 0);
            this.button3.Size = new System.Drawing.Size(90, 32);
            this.button3.TabIndex = 6;
            this.button3.Text = "NEW";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtStandard
            // 
            this.txtStandard.Location = new System.Drawing.Point(389, 53);
            this.txtStandard.MaxLength = 12;
            this.txtStandard.Name = "txtStandard";
            this.san_form1.Setrequiered(this.txtStandard, false);
            this.san_form1.Setserial(this.txtStandard, 0);
            this.txtStandard.Size = new System.Drawing.Size(136, 23);
            this.txtStandard.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(40, 84);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(76, 15);
            this.label3.TabIndex = 9;
            this.label3.Text = "Description :";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(288, 57);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(96, 15);
            this.label7.TabIndex = 8;
            this.label7.Text = "Standard Value :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 57);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(88, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "Control Value :";
            // 
            // cbAll
            // 
            this.cbAll.AutoSize = true;
            this.cbAll.Location = new System.Drawing.Point(547, 106);
            this.cbAll.Name = "cbAll";
            this.san_form1.Setrequiered(this.cbAll, false);
            this.san_form1.Setserial(this.cbAll, 0);
            this.cbAll.Size = new System.Drawing.Size(40, 19);
            this.cbAll.TabIndex = 42;
            this.cbAll.Text = "All";
            this.cbAll.UseVisualStyleBackColor = true;
            this.cbAll.CheckedChanged += new System.EventHandler(this.cbAll_CheckedChanged);
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(4, 192);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(752, 220);
            this.gv_dispaly.TabIndex = 4;
            this.gv_dispaly.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.gv_dispaly_UserDeletingRow);
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick_1);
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
            numberfields1.num_control = this.txtconid;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtconvalue;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2};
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
            // ParameterSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(968, 666);
            this.Controls.Add(this.p_main);
            this.Name = "ParameterSetting";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "ParameterSetting";
            this.Load += new System.EventHandler(this.ParameterSetting_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView gv_dispaly;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private sql_san.san_form san_form1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtconvalue;
        private System.Windows.Forms.TextBox txtconid;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbParameterType;
        private System.Windows.Forms.CheckBox cbIsActive;
        private System.Windows.Forms.CheckBox cbAll;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtStandard;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtSearchDesc;
        private System.Windows.Forms.Label label8;
    }
}