namespace CaneDevelopment.Master
{
    partial class VillageMaster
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
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            this.txtvillagecode = new System.Windows.Forms.TextBox();
            this.txtshifthourstart = new System.Windows.Forms.TextBox();
            this.txtshifthourend = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtvillcodesearch = new System.Windows.Forms.TextBox();
            this.txtvillnamesearch = new System.Windows.Forms.TextBox();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.label8 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtvillagename = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtvillagecode
            // 
            this.txtvillagecode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillagecode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillagecode.Enabled = false;
            this.txtvillagecode.Location = new System.Drawing.Point(218, 23);
            this.txtvillagecode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillagecode.Name = "txtvillagecode";
            this.san_form1.Setrequiered(this.txtvillagecode, false);
            this.san_form1.Setserial(this.txtvillagecode, 0);
            this.txtvillagecode.Size = new System.Drawing.Size(66, 23);
            this.txtvillagecode.TabIndex = 0;
            this.txtvillagecode.TextChanged += new System.EventHandler(this.txtvillagecode_TextChanged);
            // 
            // txtshifthourstart
            // 
            this.txtshifthourstart.BackColor = System.Drawing.Color.Khaki;
            this.txtshifthourstart.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtshifthourstart.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtshifthourstart.Location = new System.Drawing.Point(218, 51);
            this.txtshifthourstart.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtshifthourstart.MaxLength = 4;
            this.txtshifthourstart.Name = "txtshifthourstart";
            this.san_form1.Setrequiered(this.txtshifthourstart, false);
            this.san_form1.Setserial(this.txtshifthourstart, 0);
            this.txtshifthourstart.Size = new System.Drawing.Size(66, 23);
            this.txtshifthourstart.TabIndex = 2;
            // 
            // txtshifthourend
            // 
            this.txtshifthourend.BackColor = System.Drawing.Color.Khaki;
            this.txtshifthourend.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtshifthourend.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtshifthourend.Location = new System.Drawing.Point(384, 51);
            this.txtshifthourend.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtshifthourend.MaxLength = 4;
            this.txtshifthourend.Name = "txtshifthourend";
            this.san_form1.Setrequiered(this.txtshifthourend, false);
            this.san_form1.Setserial(this.txtshifthourend, 0);
            this.txtshifthourend.Size = new System.Drawing.Size(61, 23);
            this.txtshifthourend.TabIndex = 3;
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
            this.san_form1.helplist = new sql_san.helpwork[0];
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txtvillagecode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtvillcodesearch;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtshifthourstart;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtshifthourend;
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
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(223, 73);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(550, 325);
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
            this.panel2.Size = new System.Drawing.Size(544, 319);
            this.panel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.gv_dispaly);
            this.groupBox2.Controls.Add(this.txtshifthourstart);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.button1);
            this.groupBox2.Controls.Add(this.txtvillagename);
            this.groupBox2.Controls.Add(this.txtshifthourend);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.txtvillagecode);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(538, 313);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Village Master";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtvillcodesearch);
            this.groupBox1.Controls.Add(this.txtvillnamesearch);
            this.groupBox1.Location = new System.Drawing.Point(27, 82);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(251, 75);
            this.groupBox1.TabIndex = 70;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(138, 21);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(86, 15);
            this.label4.TabIndex = 72;
            this.label4.Text = "Village Name :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 21);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(81, 15);
            this.label3.TabIndex = 73;
            this.label3.Text = "Village Code :";
            // 
            // txtvillcodesearch
            // 
            this.txtvillcodesearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillcodesearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillcodesearch.Location = new System.Drawing.Point(9, 42);
            this.txtvillcodesearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillcodesearch.MaxLength = 9;
            this.txtvillcodesearch.Name = "txtvillcodesearch";
            this.san_form1.Setrequiered(this.txtvillcodesearch, false);
            this.san_form1.Setserial(this.txtvillcodesearch, 0);
            this.txtvillcodesearch.Size = new System.Drawing.Size(114, 23);
            this.txtvillcodesearch.TabIndex = 0;
            this.txtvillcodesearch.TextChanged += new System.EventHandler(this.txtvillcodesearch_TextChanged);
            // 
            // txtvillnamesearch
            // 
            this.txtvillnamesearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillnamesearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillnamesearch.Location = new System.Drawing.Point(127, 42);
            this.txtvillnamesearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillnamesearch.MaxLength = 20;
            this.txtvillnamesearch.Name = "txtvillnamesearch";
            this.san_form1.Setrequiered(this.txtvillnamesearch, false);
            this.san_form1.Setserial(this.txtvillnamesearch, 0);
            this.txtvillnamesearch.Size = new System.Drawing.Size(111, 23);
            this.txtvillnamesearch.TabIndex = 1;
            this.txtvillnamesearch.TextChanged += new System.EventHandler(this.txtvillnamesearch_TextChanged);
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(-3, 169);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(541, 144);
            this.gv_dispaly.TabIndex = 67;
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(118, 55);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(96, 15);
            this.label8.TabIndex = 66;
            this.label8.Text = "Shift hour start :";
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(378, 93);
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
            this.button1.Location = new System.Drawing.Point(288, 93);
            this.button1.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(86, 35);
            this.button1.TabIndex = 4;
            this.button1.Text = "&Update";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtvillagename
            // 
            this.txtvillagename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillagename.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillagename.Location = new System.Drawing.Point(288, 23);
            this.txtvillagename.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillagename.Name = "txtvillagename";
            this.txtvillagename.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtvillagename, false);
            this.san_form1.Setserial(this.txtvillagename, 0);
            this.txtvillagename.Size = new System.Drawing.Size(157, 23);
            this.txtvillagename.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(290, 55);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(91, 15);
            this.label6.TabIndex = 62;
            this.label6.Text = "Shift hour end :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(133, 27);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(81, 15);
            this.label2.TabIndex = 64;
            this.label2.Text = "Village Code :";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // VillageMaster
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
            this.Name = "VillageMaster";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Village Master";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.VillageMaster_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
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
        private System.Windows.Forms.TextBox txtshifthourstart;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtvillagename;
        private System.Windows.Forms.TextBox txtshifthourend;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtvillagecode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gv_dispaly;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtvillcodesearch;
        private System.Windows.Forms.TextBox txtvillnamesearch;
    }
}