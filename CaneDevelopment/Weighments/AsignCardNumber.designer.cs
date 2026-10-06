namespace CaneDevelopment.Master
{
    partial class AsignCardNumber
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AsignCardNumber));
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            this.txt_cardnumber = new System.Windows.Forms.TextBox();
            this.txtScardNumber = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.btnDelete = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label3 = new System.Windows.Forms.Label();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_cardpunched = new System.Windows.Forms.Label();
            this.gv_display = new System.Windows.Forms.DataGridView();
            this.btn_save = new CaneDevelopment.Savebtn();
            this.btn_cardpunch = new System.Windows.Forms.Button();
            this.headinglabel1 = new VibrantLib.Controls.headinglabel();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_display)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_cardnumber
            // 
            this.txt_cardnumber.Location = new System.Drawing.Point(105, 75);
            this.txt_cardnumber.MaxLength = 8;
            this.txt_cardnumber.Name = "txt_cardnumber";
            this.san_form1.Setrequiered(this.txt_cardnumber, false);
            this.san_form1.Setserial(this.txt_cardnumber, 0);
            this.txt_cardnumber.Size = new System.Drawing.Size(120, 23);
            this.txt_cardnumber.TabIndex = 0;
            this.txt_cardnumber.Leave += new System.EventHandler(this.txt_cardnumber_Leave);
            // 
            // txtScardNumber
            // 
            this.txtScardNumber.Location = new System.Drawing.Point(105, 20);
            this.txtScardNumber.MaxLength = 8;
            this.txtScardNumber.Name = "txtScardNumber";
            this.san_form1.Setrequiered(this.txtScardNumber, false);
            this.san_form1.Setserial(this.txtScardNumber, 0);
            this.txtScardNumber.Size = new System.Drawing.Size(120, 26);
            this.txtScardNumber.TabIndex = 0;
            this.txtScardNumber.TextChanged += new System.EventHandler(this.txtScardNumber_TextChanged);
            this.txtScardNumber.Leave += new System.EventHandler(this.txt_cardnumber_Leave);
            // 
            // p_main
            // 
            this.p_main.Controls.Add(this.btnDelete);
            this.p_main.Controls.Add(this.groupBox1);
            this.p_main.Controls.Add(this.comboBox1);
            this.p_main.Controls.Add(this.label2);
            this.p_main.Controls.Add(this.lbl_cardpunched);
            this.p_main.Controls.Add(this.gv_display);
            this.p_main.Controls.Add(this.btn_save);
            this.p_main.Controls.Add(this.btn_cardpunch);
            this.p_main.Controls.Add(this.txt_cardnumber);
            this.p_main.Controls.Add(this.headinglabel1);
            this.p_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_main.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.Location = new System.Drawing.Point(0, 28);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(549, 562);
            this.p_main.TabIndex = 0;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(291, 160);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 41;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtScardNumber);
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(25, 204);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(263, 56);
            this.groupBox1.TabIndex = 9;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 24);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(94, 18);
            this.label3.TabIndex = 10;
            this.label3.Text = "CardNumber :";
            // 
            // comboBox1
            // 
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(104, 131);
            this.comboBox1.Name = "comboBox1";
            this.san_form1.Setrequiered(this.comboBox1, false);
            this.san_form1.Setserial(this.comboBox1, 0);
            this.comboBox1.Size = new System.Drawing.Size(121, 23);
            this.comboBox1.TabIndex = 8;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(57, 134);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(44, 15);
            this.label2.TabIndex = 7;
            this.label2.Text = "Mode :";
            // 
            // lbl_cardpunched
            // 
            this.lbl_cardpunched.AutoSize = true;
            this.lbl_cardpunched.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cardpunched.ForeColor = System.Drawing.Color.Red;
            this.lbl_cardpunched.Location = new System.Drawing.Point(102, 101);
            this.lbl_cardpunched.Name = "lbl_cardpunched";
            this.san_form1.Setrequiered(this.lbl_cardpunched, false);
            this.san_form1.Setserial(this.lbl_cardpunched, 0);
            this.lbl_cardpunched.Size = new System.Drawing.Size(82, 18);
            this.lbl_cardpunched.TabIndex = 6;
            this.lbl_cardpunched.Text = "Card Numer";
            // 
            // gv_display
            // 
            this.gv_display.AllowUserToAddRows = false;
            this.gv_display.AllowUserToResizeRows = false;
            this.gv_display.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_display.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.gv_display.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_display.Location = new System.Drawing.Point(0, 266);
            this.gv_display.Name = "gv_display";
            this.san_form1.Setrequiered(this.gv_display, false);
            this.gv_display.RowHeadersVisible = false;
            this.gv_display.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_display, 0);
            this.gv_display.Size = new System.Drawing.Size(549, 296);
            this.gv_display.TabIndex = 5;
            this.gv_display.TabStop = false;
            this.gv_display.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.gv_display_UserDeletingRow);
            this.gv_display.DoubleClick += new System.EventHandler(this.gv_display_DoubleClick);
            // 
            // btn_save
            // 
            this.btn_save.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.Image = ((System.Drawing.Image)(resources.GetObject("btn_save.Image")));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_save.Location = new System.Drawing.Point(105, 160);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btn_save, false);
            this.san_form1.Setserial(this.btn_save, 0);
            this.btn_save.Size = new System.Drawing.Size(169, 38);
            this.btn_save.TabIndex = 2;
            this.btn_save.Text = "Save Card Number";
            this.btn_save.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_cardpunch
            // 
            this.btn_cardpunch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cardpunch.Image = global::CaneDevelopment.Properties.Resources._080;
            this.btn_cardpunch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cardpunch.Location = new System.Drawing.Point(231, 48);
            this.btn_cardpunch.Name = "btn_cardpunch";
            this.san_form1.Setrequiered(this.btn_cardpunch, false);
            this.san_form1.Setserial(this.btn_cardpunch, 0);
            this.btn_cardpunch.Size = new System.Drawing.Size(130, 50);
            this.btn_cardpunch.TabIndex = 1;
            this.btn_cardpunch.Text = "Punch Card To\r\n Card Reader";
            this.btn_cardpunch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_cardpunch.UseVisualStyleBackColor = true;
            this.btn_cardpunch.Click += new System.EventHandler(this.btn_cardpunch_Click);
            // 
            // headinglabel1
            // 
            this.headinglabel1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.headinglabel1.AutoSize = true;
            this.headinglabel1.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headinglabel1.Location = new System.Drawing.Point(163, 10);
            this.headinglabel1.Name = "headinglabel1";
            this.san_form1.Setrequiered(this.headinglabel1, false);
            this.san_form1.Setserial(this.headinglabel1, 0);
            this.headinglabel1.Size = new System.Drawing.Size(218, 26);
            this.headinglabel1.TabIndex = 0;
            this.headinglabel1.Text = "Smart Card Initialization";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 79);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(78, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Card Numer :";
            // 
            // san_form1
            // 
            this.san_form1.check_exist = null;
            this.san_form1.current_form = this;
            this.san_form1.delete_work = null;
            this.san_form1.DirectFormFill = null;
            this.san_form1.fill_formgrid = null;
            this.san_form1.form_validation = null;
            this.san_form1.helplist = null;
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            numberfields1.num_control = this.txt_cardnumber;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtScardNumber;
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // AsignCardNumber
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(549, 590);
            this.Controls.Add(this.p_main);
            this.Name = "AsignCardNumber";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Asign Card Number";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.AsignCardNumber_FormClosed);
            this.Load += new System.EventHandler(this.AsignCardNumber_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_display)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private VibrantLib.Controls.headinglabel headinglabel1;
        private System.Windows.Forms.Button btn_cardpunch;
        private System.Windows.Forms.TextBox txt_cardnumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView gv_display;
        private Savebtn btn_save;
        private System.Windows.Forms.Label lbl_cardpunched;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtScardNumber;
        private System.Windows.Forms.Button btnDelete;
    }
}