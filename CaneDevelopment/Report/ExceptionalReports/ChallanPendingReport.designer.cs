namespace CaneDevelopment.Report
{
    partial class ChallanPendingReport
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
            this.txtCentrefrom = new System.Windows.Forms.TextBox();
            this.txtCentreTo = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.GrpBoxEnquiry = new System.Windows.Forms.GroupBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpToDDate = new System.Windows.Forms.DateTimePicker();
            this.dtpfromDDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main.SuspendLayout();
            this.GrpBoxEnquiry.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtCentrefrom
            // 
            this.txtCentrefrom.Location = new System.Drawing.Point(137, 41);
            this.txtCentrefrom.MaxLength = 6;
            this.txtCentrefrom.Name = "txtCentrefrom";
            this.san_form1.Setrequiered(this.txtCentrefrom, false);
            this.san_form1.Setserial(this.txtCentrefrom, 0);
            this.txtCentrefrom.Size = new System.Drawing.Size(100, 23);
            this.txtCentrefrom.TabIndex = 56;
            this.txtCentrefrom.Text = "0";
            // 
            // txtCentreTo
            // 
            this.txtCentreTo.Location = new System.Drawing.Point(267, 41);
            this.txtCentreTo.MaxLength = 6;
            this.txtCentreTo.Name = "txtCentreTo";
            this.san_form1.Setrequiered(this.txtCentreTo, false);
            this.san_form1.Setserial(this.txtCentreTo, 0);
            this.txtCentreTo.Size = new System.Drawing.Size(100, 23);
            this.txtCentreTo.TabIndex = 57;
            this.txtCentreTo.Text = "99999";
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.GrpBoxEnquiry);
            this.p_main.Controls.Add(this.label3);
            this.p_main.Location = new System.Drawing.Point(49, 84);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(430, 246);
            this.p_main.TabIndex = 8;
            // 
            // GrpBoxEnquiry
            // 
            this.GrpBoxEnquiry.BackColor = System.Drawing.SystemColors.Control;
            this.GrpBoxEnquiry.Controls.Add(this.label6);
            this.GrpBoxEnquiry.Controls.Add(this.txtCentreTo);
            this.GrpBoxEnquiry.Controls.Add(this.txtCentrefrom);
            this.GrpBoxEnquiry.Controls.Add(this.label5);
            this.GrpBoxEnquiry.Controls.Add(this.dtpToDDate);
            this.GrpBoxEnquiry.Controls.Add(this.dtpfromDDate);
            this.GrpBoxEnquiry.Controls.Add(this.label2);
            this.GrpBoxEnquiry.Controls.Add(this.label4);
            this.GrpBoxEnquiry.Controls.Add(this.btnExit);
            this.GrpBoxEnquiry.Controls.Add(this.btnProcess);
            this.GrpBoxEnquiry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.GrpBoxEnquiry.Location = new System.Drawing.Point(3, 37);
            this.GrpBoxEnquiry.Name = "GrpBoxEnquiry";
            this.san_form1.Setrequiered(this.GrpBoxEnquiry, false);
            this.san_form1.Setserial(this.GrpBoxEnquiry, 0);
            this.GrpBoxEnquiry.Size = new System.Drawing.Size(424, 203);
            this.GrpBoxEnquiry.TabIndex = 0;
            this.GrpBoxEnquiry.TabStop = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(243, 44);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(19, 15);
            this.label6.TabIndex = 58;
            this.label6.Text = "To";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(54, 45);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(77, 15);
            this.label5.TabIndex = 55;
            this.label5.Text = "Centre From";
            // 
            // dtpToDDate
            // 
            this.dtpToDDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDDate.Location = new System.Drawing.Point(267, 67);
            this.dtpToDDate.Name = "dtpToDDate";
            this.san_form1.Setrequiered(this.dtpToDDate, false);
            this.san_form1.Setserial(this.dtpToDDate, 0);
            this.dtpToDDate.Size = new System.Drawing.Size(100, 23);
            this.dtpToDDate.TabIndex = 52;
            // 
            // dtpfromDDate
            // 
            this.dtpfromDDate.CustomFormat = "dd/MM/yyyy";
            this.dtpfromDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfromDDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpfromDDate.Location = new System.Drawing.Point(137, 67);
            this.dtpfromDDate.Name = "dtpfromDDate";
            this.san_form1.Setrequiered(this.dtpfromDDate, false);
            this.san_form1.Setserial(this.dtpfromDDate, 0);
            this.dtpfromDDate.Size = new System.Drawing.Size(100, 23);
            this.dtpfromDDate.TabIndex = 51;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(54, 68);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 53;
            this.label2.Text = "Date  From :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(243, 72);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(19, 15);
            this.label4.TabIndex = 54;
            this.label4.Text = "To";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExit.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(245, 123);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(96, 32);
            this.btnExit.TabIndex = 6;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnProcess.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnProcess.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProcess.Location = new System.Drawing.Point(142, 123);
            this.btnProcess.Margin = new System.Windows.Forms.Padding(4);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnProcess, false);
            this.san_form1.Setserial(this.btnProcess, 0);
            this.btnProcess.Size = new System.Drawing.Size(96, 32);
            this.btnProcess.TabIndex = 5;
            this.btnProcess.Text = "&Process";
            this.btnProcess.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 13F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(148, 6);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(160, 22);
            this.label3.TabIndex = 49;
            this.label3.Text = "Truck Transit Report";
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
            numberfields1.num_control = this.txtCentrefrom;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtCentreTo;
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
            // ChallanPendingReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(540, 377);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ChallanPendingReport";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Truck Transit Report";
            this.Load += new System.EventHandler(this.PresssMudBookingReport_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.GrpBoxEnquiry.ResumeLayout(false);
            this.GrpBoxEnquiry.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox GrpBoxEnquiry;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnProcess;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.TextBox txtCentrefrom;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DateTimePicker dtpToDDate;
        private System.Windows.Forms.DateTimePicker dtpfromDDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCentreTo;
        private System.Windows.Forms.Label label4;
    }
}