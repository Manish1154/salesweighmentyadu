namespace CaneDevelopment.Report
{
    partial class CrushReport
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
            this.lblPToken = new System.Windows.Forms.Label();
            this.lbRToken = new System.Windows.Forms.Label();
            this.lbPGross = new System.Windows.Forms.Label();
            this.lbRGross = new System.Windows.Forms.Label();
            this.lbTodayCruss = new System.Windows.Forms.Label();
            this.lbOnDateCruss = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.dtDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.dtpTime = new System.Windows.Forms.DateTimePicker();
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // lblPToken
            // 
            this.lblPToken.AutoSize = true;
            this.lblPToken.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lblPToken.Location = new System.Drawing.Point(45, 35);
            this.lblPToken.Name = "lblPToken";
            this.san_form1.Setrequiered(this.lblPToken, false);
            this.san_form1.Setserial(this.lblPToken, 0);
            this.lblPToken.Size = new System.Drawing.Size(64, 25);
            this.lblPToken.TabIndex = 0;
            this.lblPToken.Text = "label1";
            // 
            // lbRToken
            // 
            this.lbRToken.AutoSize = true;
            this.lbRToken.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lbRToken.Location = new System.Drawing.Point(45, 77);
            this.lbRToken.Name = "lbRToken";
            this.san_form1.Setrequiered(this.lbRToken, false);
            this.san_form1.Setserial(this.lbRToken, 0);
            this.lbRToken.Size = new System.Drawing.Size(64, 25);
            this.lbRToken.TabIndex = 1;
            this.lbRToken.Text = "label1";
            // 
            // lbPGross
            // 
            this.lbPGross.AutoSize = true;
            this.lbPGross.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lbPGross.Location = new System.Drawing.Point(45, 115);
            this.lbPGross.Name = "lbPGross";
            this.san_form1.Setrequiered(this.lbPGross, false);
            this.san_form1.Setserial(this.lbPGross, 0);
            this.lbPGross.Size = new System.Drawing.Size(64, 25);
            this.lbPGross.TabIndex = 2;
            this.lbPGross.Text = "label1";
            // 
            // lbRGross
            // 
            this.lbRGross.AutoSize = true;
            this.lbRGross.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lbRGross.Location = new System.Drawing.Point(45, 152);
            this.lbRGross.Name = "lbRGross";
            this.san_form1.Setrequiered(this.lbRGross, false);
            this.san_form1.Setserial(this.lbRGross, 0);
            this.lbRGross.Size = new System.Drawing.Size(64, 25);
            this.lbRGross.TabIndex = 3;
            this.lbRGross.Text = "label1";
            // 
            // lbTodayCruss
            // 
            this.lbTodayCruss.AutoSize = true;
            this.lbTodayCruss.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lbTodayCruss.Location = new System.Drawing.Point(45, 186);
            this.lbTodayCruss.Name = "lbTodayCruss";
            this.san_form1.Setrequiered(this.lbTodayCruss, false);
            this.san_form1.Setserial(this.lbTodayCruss, 0);
            this.lbTodayCruss.Size = new System.Drawing.Size(64, 25);
            this.lbTodayCruss.TabIndex = 4;
            this.lbTodayCruss.Text = "label1";
            // 
            // lbOnDateCruss
            // 
            this.lbOnDateCruss.AutoSize = true;
            this.lbOnDateCruss.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.lbOnDateCruss.Location = new System.Drawing.Point(45, 227);
            this.lbOnDateCruss.Name = "lbOnDateCruss";
            this.san_form1.Setrequiered(this.lbOnDateCruss, false);
            this.san_form1.Setserial(this.lbOnDateCruss, 0);
            this.lbOnDateCruss.Size = new System.Drawing.Size(64, 25);
            this.lbOnDateCruss.TabIndex = 5;
            this.lbOnDateCruss.Text = "label1";
            // 
            // timer1
            // 
            this.timer1.Interval = 5000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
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
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(433, 276);
            this.button1.Name = "button1";
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 6;
            this.button1.Text = "Refresh";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // dtDate
            // 
            this.dtDate.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDate.Location = new System.Drawing.Point(222, 275);
            this.dtDate.Name = "dtDate";
            this.san_form1.Setrequiered(this.dtDate, false);
            this.san_form1.Setserial(this.dtDate, 0);
            this.dtDate.Size = new System.Drawing.Size(92, 26);
            this.dtDate.TabIndex = 7;
            this.dtDate.ValueChanged += new System.EventHandler(this.dtDate_ValueChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(174, 278);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(37, 18);
            this.label2.TabIndex = 8;
            this.label2.Text = "Date";
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // dtpTime
            // 
            this.dtpTime.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTime.Format = System.Windows.Forms.DateTimePickerFormat.Time;
            this.dtpTime.Location = new System.Drawing.Point(317, 275);
            this.dtpTime.Name = "dtpTime";
            this.san_form1.Setrequiered(this.dtpTime, false);
            this.san_form1.Setserial(this.dtpTime, 0);
            this.dtpTime.Size = new System.Drawing.Size(96, 26);
            this.dtpTime.TabIndex = 9;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // CrushReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(883, 343);
            this.Controls.Add(this.dtpTime);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dtDate);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.lbOnDateCruss);
            this.Controls.Add(this.lbTodayCruss);
            this.Controls.Add(this.lbRGross);
            this.Controls.Add(this.lbPGross);
            this.Controls.Add(this.lbRToken);
            this.Controls.Add(this.lblPToken);
            this.Name = "CrushReport";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "CrushReport";
            this.Load += new System.EventHandler(this.CrushReport_Load);
            this.Controls.SetChildIndex(this.lblPToken, 0);
            this.Controls.SetChildIndex(this.lbRToken, 0);
            this.Controls.SetChildIndex(this.lbPGross, 0);
            this.Controls.SetChildIndex(this.lbRGross, 0);
            this.Controls.SetChildIndex(this.lbTodayCruss, 0);
            this.Controls.SetChildIndex(this.lbOnDateCruss, 0);
            this.Controls.SetChildIndex(this.button1, 0);
            this.Controls.SetChildIndex(this.dtDate, 0);
            this.Controls.SetChildIndex(this.label2, 0);
            this.Controls.SetChildIndex(this.dtpTime, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPToken;
        private System.Windows.Forms.Label lbRToken;
        private System.Windows.Forms.Label lbPGross;
        private System.Windows.Forms.Label lbRGross;
        private System.Windows.Forms.Label lbTodayCruss;
        private System.Windows.Forms.Label lbOnDateCruss;
        private System.Windows.Forms.Timer timer1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DateTimePicker dtDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DateTimePicker dtpTime;
    }
}