namespace CaneDevelopment.UserManagement
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.stextbox1 = new sql_san.stextbox();
            this.stextbox2 = new sql_san.stextbox();
            this.stextbox3 = new sql_san.stextbox();
            this.stextbox4 = new sql_san.stextbox();
            this.stextbox5 = new sql_san.stextbox();
            this.san_form1 = new sql_san.san_form(this.components);
            this.savebtn2 = new CaneDevelopment.Savebtn();
            this.savebtn1 = new CaneDevelopment.Savebtn();
            this.stextbox6 = new sql_san.stextbox();
            this.stextbox7 = new sql_san.stextbox();
            this.stextbox8 = new sql_san.stextbox();
            this.stextbox9 = new sql_san.stextbox();
            this.stextbox10 = new sql_san.stextbox();
            this.savebtn3 = new CaneDevelopment.Savebtn();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.SuspendLayout();
            // 
            // stextbox1
            // 
            this.stextbox1.help_control = null;
            this.stextbox1.Location = new System.Drawing.Point(153, 49);
            this.stextbox1.Name = "stextbox1";
            this.san_form1.Setrequiered(this.stextbox1, false);
            this.san_form1.Setserial(this.stextbox1, 0);
            this.stextbox1.Size = new System.Drawing.Size(57, 20);
            this.stextbox1.TabIndex = 0;
            this.stextbox1.KeyDown += new System.Windows.Forms.KeyEventHandler(this.stextbox1_KeyDown);
            this.stextbox1.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.stextbox1_KeyPress);
            this.stextbox1.Leave += new System.EventHandler(this.stextbox1_Leave);
            // 
            // stextbox2
            // 
            this.stextbox2.help_control = null;
            this.stextbox2.Location = new System.Drawing.Point(153, 75);
            this.stextbox2.Name = "stextbox2";
            this.san_form1.Setrequiered(this.stextbox2, false);
            this.san_form1.Setserial(this.stextbox2, 0);
            this.stextbox2.Size = new System.Drawing.Size(57, 20);
            this.stextbox2.TabIndex = 1;
            this.stextbox2.Leave += new System.EventHandler(this.stextbox2_Leave);
            // 
            // stextbox3
            // 
            this.stextbox3.help_control = null;
            this.stextbox3.Location = new System.Drawing.Point(212, 49);
            this.stextbox3.Name = "stextbox3";
            this.san_form1.Setrequiered(this.stextbox3, false);
            this.san_form1.Setserial(this.stextbox3, 0);
            this.stextbox3.Size = new System.Drawing.Size(236, 20);
            this.stextbox3.TabIndex = 2;
            // 
            // stextbox4
            // 
            this.stextbox4.help_control = null;
            this.stextbox4.Location = new System.Drawing.Point(212, 75);
            this.stextbox4.Name = "stextbox4";
            this.san_form1.Setrequiered(this.stextbox4, false);
            this.san_form1.Setserial(this.stextbox4, 0);
            this.stextbox4.Size = new System.Drawing.Size(236, 20);
            this.stextbox4.TabIndex = 3;
            // 
            // stextbox5
            // 
            this.stextbox5.help_control = null;
            this.stextbox5.Location = new System.Drawing.Point(212, 101);
            this.stextbox5.Name = "stextbox5";
            this.san_form1.Setrequiered(this.stextbox5, false);
            this.san_form1.Setserial(this.stextbox5, 0);
            this.stextbox5.Size = new System.Drawing.Size(236, 20);
            this.stextbox5.TabIndex = 4;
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
            this.san_form1.num_fields = null;
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // savebtn2
            // 
            this.savebtn2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebtn2.Image = ((System.Drawing.Image)(resources.GetObject("savebtn2.Image")));
            this.savebtn2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.savebtn2.Location = new System.Drawing.Point(228, 271);
            this.savebtn2.Name = "savebtn2";
            this.savebtn2.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.savebtn2, false);
            this.san_form1.Setserial(this.savebtn2, 0);
            this.savebtn2.Size = new System.Drawing.Size(96, 38);
            this.savebtn2.TabIndex = 7;
            this.savebtn2.Text = "&UPDATE";
            this.savebtn2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.savebtn2.UseVisualStyleBackColor = true;
            this.savebtn2.Click += new System.EventHandler(this.savebtn2_Click);
            // 
            // savebtn1
            // 
            this.savebtn1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebtn1.Image = ((System.Drawing.Image)(resources.GetObject("savebtn1.Image")));
            this.savebtn1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.savebtn1.Location = new System.Drawing.Point(114, 271);
            this.savebtn1.Name = "savebtn1";
            this.savebtn1.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.savebtn1, false);
            this.san_form1.Setserial(this.savebtn1, 0);
            this.savebtn1.Size = new System.Drawing.Size(84, 38);
            this.savebtn1.TabIndex = 6;
            this.savebtn1.Text = "&SAVE";
            this.savebtn1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.savebtn1.UseVisualStyleBackColor = true;
            this.savebtn1.Click += new System.EventHandler(this.savebtn1_Click);
            // 
            // stextbox6
            // 
            this.stextbox6.help_control = null;
            this.stextbox6.Location = new System.Drawing.Point(212, 182);
            this.stextbox6.Name = "stextbox6";
            this.san_form1.Setrequiered(this.stextbox6, false);
            this.san_form1.Setserial(this.stextbox6, 0);
            this.stextbox6.Size = new System.Drawing.Size(236, 20);
            this.stextbox6.TabIndex = 12;
            // 
            // stextbox7
            // 
            this.stextbox7.help_control = null;
            this.stextbox7.Location = new System.Drawing.Point(212, 156);
            this.stextbox7.Name = "stextbox7";
            this.san_form1.Setrequiered(this.stextbox7, false);
            this.san_form1.Setserial(this.stextbox7, 0);
            this.stextbox7.Size = new System.Drawing.Size(236, 20);
            this.stextbox7.TabIndex = 11;
            // 
            // stextbox8
            // 
            this.stextbox8.help_control = null;
            this.stextbox8.Location = new System.Drawing.Point(212, 130);
            this.stextbox8.Name = "stextbox8";
            this.san_form1.Setrequiered(this.stextbox8, false);
            this.san_form1.Setserial(this.stextbox8, 0);
            this.stextbox8.Size = new System.Drawing.Size(236, 20);
            this.stextbox8.TabIndex = 10;
            // 
            // stextbox9
            // 
            this.stextbox9.help_control = null;
            this.stextbox9.Location = new System.Drawing.Point(153, 156);
            this.stextbox9.Name = "stextbox9";
            this.san_form1.Setrequiered(this.stextbox9, false);
            this.san_form1.Setserial(this.stextbox9, 0);
            this.stextbox9.Size = new System.Drawing.Size(57, 20);
            this.stextbox9.TabIndex = 9;
            // 
            // stextbox10
            // 
            this.stextbox10.help_control = null;
            this.stextbox10.Location = new System.Drawing.Point(153, 130);
            this.stextbox10.Name = "stextbox10";
            this.san_form1.Setrequiered(this.stextbox10, false);
            this.san_form1.Setserial(this.stextbox10, 0);
            this.stextbox10.Size = new System.Drawing.Size(57, 20);
            this.stextbox10.TabIndex = 8;
            // 
            // savebtn3
            // 
            this.savebtn3.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebtn3.Image = ((System.Drawing.Image)(resources.GetObject("savebtn3.Image")));
            this.savebtn3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.savebtn3.Location = new System.Drawing.Point(342, 271);
            this.savebtn3.Name = "savebtn3";
            this.savebtn3.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.savebtn3, false);
            this.san_form1.Setserial(this.savebtn3, 0);
            this.savebtn3.Size = new System.Drawing.Size(84, 38);
            this.savebtn3.TabIndex = 13;
            this.savebtn3.Text = "&DELETE";
            this.savebtn3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.savebtn3.UseVisualStyleBackColor = true;
            this.savebtn3.Click += new System.EventHandler(this.savebtn3_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CustomFormat = "dd/MM/yyyy";
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(171, 226);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.san_form1.Setrequiered(this.dateTimePicker1, false);
            this.san_form1.Setserial(this.dateTimePicker1, 0);
            this.dateTimePicker1.Size = new System.Drawing.Size(121, 20);
            this.dateTimePicker1.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(661, 333);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.savebtn3);
            this.Controls.Add(this.stextbox6);
            this.Controls.Add(this.stextbox7);
            this.Controls.Add(this.stextbox8);
            this.Controls.Add(this.stextbox9);
            this.Controls.Add(this.stextbox10);
            this.Controls.Add(this.savebtn2);
            this.Controls.Add(this.savebtn1);
            this.Controls.Add(this.stextbox5);
            this.Controls.Add(this.stextbox4);
            this.Controls.Add(this.stextbox3);
            this.Controls.Add(this.stextbox2);
            this.Controls.Add(this.stextbox1);
            this.Name = "Form1";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Controls.SetChildIndex(this.stextbox1, 0);
            this.Controls.SetChildIndex(this.stextbox2, 0);
            this.Controls.SetChildIndex(this.stextbox3, 0);
            this.Controls.SetChildIndex(this.stextbox4, 0);
            this.Controls.SetChildIndex(this.stextbox5, 0);
            this.Controls.SetChildIndex(this.savebtn1, 0);
            this.Controls.SetChildIndex(this.savebtn2, 0);
            this.Controls.SetChildIndex(this.stextbox10, 0);
            this.Controls.SetChildIndex(this.stextbox9, 0);
            this.Controls.SetChildIndex(this.stextbox8, 0);
            this.Controls.SetChildIndex(this.stextbox7, 0);
            this.Controls.SetChildIndex(this.stextbox6, 0);
            this.Controls.SetChildIndex(this.savebtn3, 0);
            this.Controls.SetChildIndex(this.dateTimePicker1, 0);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private sql_san.stextbox stextbox1;
        private sql_san.stextbox stextbox2;
        private sql_san.stextbox stextbox3;
        private sql_san.stextbox stextbox4;
        private sql_san.stextbox stextbox5;
        private sql_san.san_form san_form1;
        private Savebtn savebtn1;
        private Savebtn savebtn2;
        private Savebtn savebtn3;
        private sql_san.stextbox stextbox6;
        private sql_san.stextbox stextbox7;
        private sql_san.stextbox stextbox8;
        private sql_san.stextbox stextbox9;
        private sql_san.stextbox stextbox10;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
    }
}