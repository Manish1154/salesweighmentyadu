namespace CaneDevelopment.Master
{
    partial class Grower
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
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.cbGlock = new System.Windows.Forms.CheckBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtmodecode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtvillagecode = new System.Windows.Forms.TextBox();
            this.txtmodename = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.txtvillagename = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtsocietycode = new System.Windows.Forms.TextBox();
            this.txtgunicode = new System.Windows.Forms.TextBox();
            this.txtgphoneno = new System.Windows.Forms.TextBox();
            this.txtsocietyname = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtgrowerfather = new System.Windows.Forms.TextBox();
            this.txtgrowercode = new System.Windows.Forms.TextBox();
            this.txtgrowername = new System.Windows.Forms.TextBox();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.gv_Millpurdispaly = new System.Windows.Forms.DataGridView();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.gv_Issueddisplay = new System.Windows.Forms.DataGridView();
            this.p_main = new System.Windows.Forms.Panel();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.panel2.SuspendLayout();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Millpurdispaly)).BeginInit();
            this.tabPage3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_Issueddisplay)).BeginInit();
            this.p_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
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
            this.san_form1.num_fields = new sql_san.numberfields[0];
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.tabControl1);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(1144, 577);
            this.panel2.TabIndex = 0;
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Location = new System.Drawing.Point(24, 18);
            this.tabControl1.Name = "tabControl1";
            this.san_form1.Setrequiered(this.tabControl1, false);
            this.tabControl1.SelectedIndex = 0;
            this.san_form1.Setserial(this.tabControl1, 0);
            this.tabControl1.Size = new System.Drawing.Size(1108, 449);
            this.tabControl1.TabIndex = 5;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.cbGlock);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.txtmodecode);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Controls.Add(this.txtvillagecode);
            this.tabPage1.Controls.Add(this.txtmodename);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.txtvillagename);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.txtsocietycode);
            this.tabPage1.Controls.Add(this.txtgunicode);
            this.tabPage1.Controls.Add(this.txtgphoneno);
            this.tabPage1.Controls.Add(this.txtsocietyname);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.txtgrowerfather);
            this.tabPage1.Controls.Add(this.txtgrowercode);
            this.tabPage1.Controls.Add(this.txtgrowername);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.san_form1.Setrequiered(this.tabPage1, false);
            this.san_form1.Setserial(this.tabPage1, 0);
            this.tabPage1.Size = new System.Drawing.Size(892, 327);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "General";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(414, 192);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(84, 15);
            this.label2.TabIndex = 106;
            this.label2.Text = "Unique Code :";
            // 
            // cbGlock
            // 
            this.cbGlock.AutoSize = true;
            this.cbGlock.Location = new System.Drawing.Point(298, 218);
            this.cbGlock.Name = "cbGlock";
            this.san_form1.Setrequiered(this.cbGlock, false);
            this.san_form1.Setserial(this.cbGlock, 0);
            this.cbGlock.Size = new System.Drawing.Size(95, 19);
            this.cbGlock.TabIndex = 105;
            this.cbGlock.Text = "Grower Lock";
            this.cbGlock.UseVisualStyleBackColor = true;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(214, 166);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(77, 15);
            this.label6.TabIndex = 103;
            this.label6.Text = "Mode Code :";
            // 
            // txtmodecode
            // 
            this.txtmodecode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmodecode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmodecode.Location = new System.Drawing.Point(296, 162);
            this.txtmodecode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmodecode.MaxLength = 9;
            this.txtmodecode.Name = "txtmodecode";
            this.san_form1.Setrequiered(this.txtmodecode, false);
            this.san_form1.Setserial(this.txtmodecode, 0);
            this.txtmodecode.Size = new System.Drawing.Size(114, 23);
            this.txtmodecode.TabIndex = 98;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(210, 88);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(81, 15);
            this.label4.TabIndex = 102;
            this.label4.Text = "Village Code :";
            // 
            // txtvillagecode
            // 
            this.txtvillagecode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillagecode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillagecode.Location = new System.Drawing.Point(296, 84);
            this.txtvillagecode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillagecode.MaxLength = 9;
            this.txtvillagecode.Name = "txtvillagecode";
            this.san_form1.Setrequiered(this.txtvillagecode, false);
            this.san_form1.Setserial(this.txtvillagecode, 0);
            this.txtvillagecode.Size = new System.Drawing.Size(114, 23);
            this.txtvillagecode.TabIndex = 97;
            // 
            // txtmodename
            // 
            this.txtmodename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtmodename.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtmodename.Location = new System.Drawing.Point(414, 162);
            this.txtmodename.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtmodename.MaxLength = 20;
            this.txtmodename.Name = "txtmodename";
            this.san_form1.Setrequiered(this.txtmodename, false);
            this.san_form1.Setserial(this.txtmodename, 0);
            this.txtmodename.Size = new System.Drawing.Size(217, 23);
            this.txtmodename.TabIndex = 100;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(207, 62);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(84, 15);
            this.label7.TabIndex = 104;
            this.label7.Text = "Society Code :";
            // 
            // txtvillagename
            // 
            this.txtvillagename.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillagename.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillagename.Location = new System.Drawing.Point(414, 84);
            this.txtvillagename.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillagename.MaxLength = 20;
            this.txtvillagename.Name = "txtvillagename";
            this.san_form1.Setrequiered(this.txtvillagename, false);
            this.san_form1.Setserial(this.txtvillagename, 0);
            this.txtvillagename.Size = new System.Drawing.Size(217, 23);
            this.txtvillagename.TabIndex = 99;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(223, 192);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(68, 15);
            this.label5.TabIndex = 95;
            this.label5.Text = "Phone No :";
            // 
            // txtsocietycode
            // 
            this.txtsocietycode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsocietycode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtsocietycode.Location = new System.Drawing.Point(296, 58);
            this.txtsocietycode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtsocietycode.MaxLength = 9;
            this.txtsocietycode.Name = "txtsocietycode";
            this.san_form1.Setrequiered(this.txtsocietycode, false);
            this.san_form1.Setserial(this.txtsocietycode, 0);
            this.txtsocietycode.Size = new System.Drawing.Size(114, 23);
            this.txtsocietycode.TabIndex = 96;
            // 
            // txtgunicode
            // 
            this.txtgunicode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgunicode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgunicode.Location = new System.Drawing.Point(502, 188);
            this.txtgunicode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgunicode.MaxLength = 9;
            this.txtgunicode.Name = "txtgunicode";
            this.san_form1.Setrequiered(this.txtgunicode, false);
            this.san_form1.Setserial(this.txtgunicode, 0);
            this.txtgunicode.Size = new System.Drawing.Size(129, 23);
            this.txtgunicode.TabIndex = 91;
            // 
            // txtgphoneno
            // 
            this.txtgphoneno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgphoneno.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgphoneno.Location = new System.Drawing.Point(296, 188);
            this.txtgphoneno.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgphoneno.MaxLength = 9;
            this.txtgphoneno.Name = "txtgphoneno";
            this.san_form1.Setrequiered(this.txtgphoneno, false);
            this.san_form1.Setserial(this.txtgphoneno, 0);
            this.txtgphoneno.Size = new System.Drawing.Size(114, 23);
            this.txtgphoneno.TabIndex = 90;
            // 
            // txtsocietyname
            // 
            this.txtsocietyname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtsocietyname.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtsocietyname.Location = new System.Drawing.Point(414, 58);
            this.txtsocietyname.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtsocietyname.MaxLength = 20;
            this.txtsocietyname.Name = "txtsocietyname";
            this.san_form1.Setrequiered(this.txtsocietyname, false);
            this.san_form1.Setserial(this.txtsocietyname, 0);
            this.txtsocietyname.Size = new System.Drawing.Size(217, 23);
            this.txtsocietyname.TabIndex = 101;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(204, 114);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(87, 15);
            this.label3.TabIndex = 94;
            this.label3.Text = "Grower Code :";
            // 
            // txtgrowerfather
            // 
            this.txtgrowerfather.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrowerfather.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgrowerfather.Location = new System.Drawing.Point(296, 136);
            this.txtgrowerfather.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgrowerfather.MaxLength = 20;
            this.txtgrowerfather.Name = "txtgrowerfather";
            this.san_form1.Setrequiered(this.txtgrowerfather, false);
            this.san_form1.Setserial(this.txtgrowerfather, 0);
            this.txtgrowerfather.Size = new System.Drawing.Size(335, 23);
            this.txtgrowerfather.TabIndex = 92;
            // 
            // txtgrowercode
            // 
            this.txtgrowercode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrowercode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgrowercode.Location = new System.Drawing.Point(296, 110);
            this.txtgrowercode.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgrowercode.MaxLength = 9;
            this.txtgrowercode.Name = "txtgrowercode";
            this.san_form1.Setrequiered(this.txtgrowercode, false);
            this.san_form1.Setserial(this.txtgrowercode, 0);
            this.txtgrowercode.Size = new System.Drawing.Size(114, 23);
            this.txtgrowercode.TabIndex = 89;
            // 
            // txtgrowername
            // 
            this.txtgrowername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrowername.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgrowername.Location = new System.Drawing.Point(414, 110);
            this.txtgrowername.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgrowername.MaxLength = 20;
            this.txtgrowername.Name = "txtgrowername";
            this.san_form1.Setrequiered(this.txtgrowername, false);
            this.san_form1.Setserial(this.txtgrowername, 0);
            this.txtgrowername.Size = new System.Drawing.Size(217, 23);
            this.txtgrowername.TabIndex = 93;
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.gv_Millpurdispaly);
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.san_form1.Setrequiered(this.tabPage2, false);
            this.san_form1.Setserial(this.tabPage2, 0);
            this.tabPage2.Size = new System.Drawing.Size(1100, 421);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Millpur";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // gv_Millpurdispaly
            // 
            this.gv_Millpurdispaly.AllowUserToResizeRows = false;
            this.gv_Millpurdispaly.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.gv_Millpurdispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_Millpurdispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_Millpurdispaly.Location = new System.Drawing.Point(3, 3);
            this.gv_Millpurdispaly.Name = "gv_Millpurdispaly";
            this.san_form1.Setrequiered(this.gv_Millpurdispaly, false);
            this.gv_Millpurdispaly.RowHeadersVisible = false;
            this.gv_Millpurdispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_Millpurdispaly, 0);
            this.gv_Millpurdispaly.Size = new System.Drawing.Size(912, 343);
            this.gv_Millpurdispaly.TabIndex = 68;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.gv_Issueddisplay);
            this.tabPage3.Location = new System.Drawing.Point(4, 24);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.san_form1.Setrequiered(this.tabPage3, false);
            this.san_form1.Setserial(this.tabPage3, 0);
            this.tabPage3.Size = new System.Drawing.Size(1100, 421);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Issued";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // gv_Issueddisplay
            // 
            this.gv_Issueddisplay.AllowUserToResizeRows = false;
            this.gv_Issueddisplay.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.gv_Issueddisplay.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_Issueddisplay.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_Issueddisplay.Location = new System.Drawing.Point(5, 5);
            this.gv_Issueddisplay.Name = "gv_Issueddisplay";
            this.san_form1.Setrequiered(this.gv_Issueddisplay, false);
            this.gv_Issueddisplay.RowHeadersVisible = false;
            this.gv_Issueddisplay.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_Issueddisplay, 0);
            this.gv_Issueddisplay.Size = new System.Drawing.Size(712, 316);
            this.gv_Issueddisplay.TabIndex = 69;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.White;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_main.Location = new System.Drawing.Point(0, 28);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(1144, 577);
            this.p_main.TabIndex = 40;
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // Grower
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1144, 605);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Grower";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grower Details";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.GrowerMaster_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.panel2.ResumeLayout(false);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gv_Millpurdispaly)).EndInit();
            this.tabPage3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gv_Issueddisplay)).EndInit();
            this.p_main.ResumeLayout(false);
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
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox cbGlock;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtmodecode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtvillagecode;
        private System.Windows.Forms.TextBox txtmodename;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtvillagename;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtsocietycode;
        private System.Windows.Forms.TextBox txtgunicode;
        private System.Windows.Forms.TextBox txtgphoneno;
        private System.Windows.Forms.TextBox txtsocietyname;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtgrowerfather;
        private System.Windows.Forms.TextBox txtgrowercode;
        private System.Windows.Forms.TextBox txtgrowername;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.DataGridView gv_Millpurdispaly;
        private System.Windows.Forms.DataGridView gv_Issueddisplay;
    }
}