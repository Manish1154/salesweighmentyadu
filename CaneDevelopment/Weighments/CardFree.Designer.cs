namespace CaneDevelopment.Weighments
{
    partial class CardFree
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CardFree));
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            this.txt_cardnumber = new System.Windows.Forms.TextBox();
            this.lbl_cardpunched = new System.Windows.Forms.Label();
            this.btn_save = new CaneDevelopment.Savebtn();
            this.btn_cardpunch = new System.Windows.Forms.Button();
            this.san_form1 = new sql_san.san_form(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txt_cardnumber
            // 
            this.txt_cardnumber.BackColor = System.Drawing.Color.White;
            this.txt_cardnumber.Enabled = false;
            this.txt_cardnumber.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txt_cardnumber.Location = new System.Drawing.Point(80, 97);
            this.txt_cardnumber.MaxLength = 7;
            this.txt_cardnumber.Name = "txt_cardnumber";
            this.san_form1.Setrequiered(this.txt_cardnumber, false);
            this.san_form1.Setserial(this.txt_cardnumber, 0);
            this.txt_cardnumber.Size = new System.Drawing.Size(120, 26);
            this.txt_cardnumber.TabIndex = 9;
            // 
            // lbl_cardpunched
            // 
            this.lbl_cardpunched.AutoSize = true;
            this.lbl_cardpunched.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_cardpunched.ForeColor = System.Drawing.Color.Red;
            this.lbl_cardpunched.Location = new System.Drawing.Point(118, 57);
            this.lbl_cardpunched.Name = "lbl_cardpunched";
            this.san_form1.Setrequiered(this.lbl_cardpunched, false);
            this.san_form1.Setserial(this.lbl_cardpunched, 0);
            this.lbl_cardpunched.Size = new System.Drawing.Size(82, 18);
            this.lbl_cardpunched.TabIndex = 12;
            this.lbl_cardpunched.Text = "Card Numer";
            // 
            // btn_save
            // 
            this.btn_save.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_save.Image = ((System.Drawing.Image)(resources.GetObject("btn_save.Image")));
            this.btn_save.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_save.Location = new System.Drawing.Point(206, 140);
            this.btn_save.Name = "btn_save";
            this.btn_save.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btn_save, false);
            this.san_form1.Setserial(this.btn_save, 0);
            this.btn_save.Size = new System.Drawing.Size(119, 38);
            this.btn_save.TabIndex = 11;
            this.btn_save.Text = "Free Card";
            this.btn_save.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);
            // 
            // btn_cardpunch
            // 
            this.btn_cardpunch.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_cardpunch.Image = global::CaneDevelopment.Properties.Resources._080;
            this.btn_cardpunch.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btn_cardpunch.Location = new System.Drawing.Point(206, 41);
            this.btn_cardpunch.Name = "btn_cardpunch";
            this.san_form1.Setrequiered(this.btn_cardpunch, false);
            this.san_form1.Setserial(this.btn_cardpunch, 0);
            this.btn_cardpunch.Size = new System.Drawing.Size(130, 50);
            this.btn_cardpunch.TabIndex = 10;
            this.btn_cardpunch.Text = "Punch Card To\r\n Card Reader";
            this.btn_cardpunch.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btn_cardpunch.UseVisualStyleBackColor = true;
            this.btn_cardpunch.Click += new System.EventHandler(this.btn_cardpunch_Click);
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(344, 140);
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
            // CardFree
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(519, 188);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lbl_cardpunched);
            this.Controls.Add(this.btn_save);
            this.Controls.Add(this.btn_cardpunch);
            this.Controls.Add(this.txt_cardnumber);
            this.Name = "CardFree";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Card Free";
            this.Load += new System.EventHandler(this.CardFree_Load);
            this.Controls.SetChildIndex(this.txt_cardnumber, 0);
            this.Controls.SetChildIndex(this.btn_cardpunch, 0);
            this.Controls.SetChildIndex(this.btn_save, 0);
            this.Controls.SetChildIndex(this.lbl_cardpunched, 0);
            this.Controls.SetChildIndex(this.btnDelete, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_cardpunched;
        private Savebtn btn_save;
        private System.Windows.Forms.Button btn_cardpunch;
        private sql_san.san_form san_form1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox txt_cardnumber;
        private System.Windows.Forms.Button btnDelete;
    }
}