namespace CaneDevelopment.Report
{
    partial class PresssMudBookingReport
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
            this.p_main = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.GrpBoxEnquiry = new System.Windows.Forms.GroupBox();
            this.chkLiftedMerge = new System.Windows.Forms.CheckBox();
            this.chkCancleToken = new System.Windows.Forms.CheckBox();
            this.rbtnBoth = new System.Windows.Forms.RadioButton();
            this.rbtnSummary = new System.Windows.Forms.RadioButton();
            this.rbtnDetail = new System.Windows.Forms.RadioButton();
            this.dtpToDDate = new System.Windows.Forms.DateTimePicker();
            this.dtpfromDDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.dtpToBDate = new System.Windows.Forms.DateTimePicker();
            this.dtpfromBDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main.SuspendLayout();
            this.GrpBoxEnquiry.SuspendLayout();
            this.SuspendLayout();
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.label3);
            this.p_main.Controls.Add(this.GrpBoxEnquiry);
            this.p_main.Location = new System.Drawing.Point(91, 75);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(401, 295);
            this.p_main.TabIndex = 8;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(82, 10);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(232, 24);
            this.label3.TabIndex = 49;
            this.label3.Text = "Pressmud  Booking Report";
            // 
            // GrpBoxEnquiry
            // 
            this.GrpBoxEnquiry.BackColor = System.Drawing.SystemColors.Control;
            this.GrpBoxEnquiry.Controls.Add(this.chkLiftedMerge);
            this.GrpBoxEnquiry.Controls.Add(this.chkCancleToken);
            this.GrpBoxEnquiry.Controls.Add(this.rbtnBoth);
            this.GrpBoxEnquiry.Controls.Add(this.rbtnSummary);
            this.GrpBoxEnquiry.Controls.Add(this.rbtnDetail);
            this.GrpBoxEnquiry.Controls.Add(this.dtpToDDate);
            this.GrpBoxEnquiry.Controls.Add(this.dtpfromDDate);
            this.GrpBoxEnquiry.Controls.Add(this.label2);
            this.GrpBoxEnquiry.Controls.Add(this.label4);
            this.GrpBoxEnquiry.Controls.Add(this.dtpToBDate);
            this.GrpBoxEnquiry.Controls.Add(this.dtpfromBDate);
            this.GrpBoxEnquiry.Controls.Add(this.lblFromDate);
            this.GrpBoxEnquiry.Controls.Add(this.lblToDate);
            this.GrpBoxEnquiry.Controls.Add(this.btnExit);
            this.GrpBoxEnquiry.Controls.Add(this.btnProcess);
            this.GrpBoxEnquiry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.GrpBoxEnquiry.Location = new System.Drawing.Point(2, 46);
            this.GrpBoxEnquiry.Name = "GrpBoxEnquiry";
            this.san_form1.Setrequiered(this.GrpBoxEnquiry, false);
            this.san_form1.Setserial(this.GrpBoxEnquiry, 0);
            this.GrpBoxEnquiry.Size = new System.Drawing.Size(398, 246);
            this.GrpBoxEnquiry.TabIndex = 0;
            this.GrpBoxEnquiry.TabStop = false;
            this.GrpBoxEnquiry.Enter += new System.EventHandler(this.GrpBoxEnquiry_Enter);
            // 
            // chkLiftedMerge
            // 
            this.chkLiftedMerge.AutoSize = true;
            this.chkLiftedMerge.Location = new System.Drawing.Point(297, 133);
            this.chkLiftedMerge.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkLiftedMerge.Name = "chkLiftedMerge";
            this.san_form1.Setrequiered(this.chkLiftedMerge, false);
            this.san_form1.Setserial(this.chkLiftedMerge, 0);
            this.chkLiftedMerge.Size = new System.Drawing.Size(57, 19);
            this.chkLiftedMerge.TabIndex = 8;
            this.chkLiftedMerge.Text = "Lifted";
            this.chkLiftedMerge.UseVisualStyleBackColor = true;
            // 
            // chkCancleToken
            // 
            this.chkCancleToken.AutoSize = true;
            this.chkCancleToken.Location = new System.Drawing.Point(137, 133);
            this.chkCancleToken.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.chkCancleToken.Name = "chkCancleToken";
            this.san_form1.Setrequiered(this.chkCancleToken, false);
            this.san_form1.Setserial(this.chkCancleToken, 0);
            this.chkCancleToken.Size = new System.Drawing.Size(96, 19);
            this.chkCancleToken.TabIndex = 7;
            this.chkCancleToken.Text = "Cancel Token";
            this.chkCancleToken.UseVisualStyleBackColor = true;
            // 
            // rbtnBoth
            // 
            this.rbtnBoth.AutoSize = true;
            this.rbtnBoth.Checked = true;
            this.rbtnBoth.Location = new System.Drawing.Point(137, 95);
            this.rbtnBoth.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbtnBoth.Name = "rbtnBoth";
            this.san_form1.Setrequiered(this.rbtnBoth, false);
            this.san_form1.Setserial(this.rbtnBoth, 0);
            this.rbtnBoth.Size = new System.Drawing.Size(51, 19);
            this.rbtnBoth.TabIndex = 4;
            this.rbtnBoth.TabStop = true;
            this.rbtnBoth.Text = "Both";
            this.rbtnBoth.UseVisualStyleBackColor = true;
            // 
            // rbtnSummary
            // 
            this.rbtnSummary.AutoSize = true;
            this.rbtnSummary.Location = new System.Drawing.Point(303, 95);
            this.rbtnSummary.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbtnSummary.Name = "rbtnSummary";
            this.san_form1.Setrequiered(this.rbtnSummary, false);
            this.san_form1.Setserial(this.rbtnSummary, 0);
            this.rbtnSummary.Size = new System.Drawing.Size(77, 19);
            this.rbtnSummary.TabIndex = 6;
            this.rbtnSummary.Text = "Summary";
            this.rbtnSummary.UseVisualStyleBackColor = true;
            // 
            // rbtnDetail
            // 
            this.rbtnDetail.AutoSize = true;
            this.rbtnDetail.Location = new System.Drawing.Point(217, 95);
            this.rbtnDetail.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.rbtnDetail.Name = "rbtnDetail";
            this.san_form1.Setrequiered(this.rbtnDetail, false);
            this.san_form1.Setserial(this.rbtnDetail, 0);
            this.rbtnDetail.Size = new System.Drawing.Size(57, 19);
            this.rbtnDetail.TabIndex = 5;
            this.rbtnDetail.Text = "Detail";
            this.rbtnDetail.UseVisualStyleBackColor = true;
            // 
            // dtpToDDate
            // 
            this.dtpToDDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDDate.Location = new System.Drawing.Point(278, 54);
            this.dtpToDDate.Name = "dtpToDDate";
            this.san_form1.Setrequiered(this.dtpToDDate, false);
            this.san_form1.Setserial(this.dtpToDDate, 0);
            this.dtpToDDate.Size = new System.Drawing.Size(103, 23);
            this.dtpToDDate.TabIndex = 3;
            // 
            // dtpfromDDate
            // 
            this.dtpfromDDate.CustomFormat = "dd/MM/yyyy";
            this.dtpfromDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfromDDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpfromDDate.Location = new System.Drawing.Point(137, 54);
            this.dtpfromDDate.Name = "dtpfromDDate";
            this.san_form1.Setrequiered(this.dtpfromDDate, false);
            this.san_form1.Setserial(this.dtpfromDDate, 0);
            this.dtpfromDDate.Size = new System.Drawing.Size(103, 23);
            this.dtpfromDDate.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(15, 56);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(119, 15);
            this.label2.TabIndex = 45;
            this.label2.Text = "From Delivery Date  ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(252, 56);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(19, 15);
            this.label4.TabIndex = 46;
            this.label4.Text = "To";
            // 
            // dtpToBDate
            // 
            this.dtpToBDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToBDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToBDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToBDate.Location = new System.Drawing.Point(278, 26);
            this.dtpToBDate.Name = "dtpToBDate";
            this.san_form1.Setrequiered(this.dtpToBDate, false);
            this.san_form1.Setserial(this.dtpToBDate, 0);
            this.dtpToBDate.Size = new System.Drawing.Size(103, 23);
            this.dtpToBDate.TabIndex = 1;
            // 
            // dtpfromBDate
            // 
            this.dtpfromBDate.CustomFormat = "dd/MM/yyyy";
            this.dtpfromBDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfromBDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpfromBDate.Location = new System.Drawing.Point(137, 26);
            this.dtpfromBDate.Name = "dtpfromBDate";
            this.san_form1.Setrequiered(this.dtpfromBDate, false);
            this.san_form1.Setserial(this.dtpfromBDate, 0);
            this.dtpfromBDate.Size = new System.Drawing.Size(103, 23);
            this.dtpfromBDate.TabIndex = 0;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFromDate.Location = new System.Drawing.Point(16, 28);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.san_form1.Setrequiered(this.lblFromDate, false);
            this.san_form1.Setserial(this.lblFromDate, 0);
            this.lblFromDate.Size = new System.Drawing.Size(117, 15);
            this.lblFromDate.TabIndex = 1;
            this.lblFromDate.Text = "From Booking Date  ";
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblToDate.Location = new System.Drawing.Point(252, 28);
            this.lblToDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblToDate.Name = "lblToDate";
            this.san_form1.Setrequiered(this.lblToDate, false);
            this.san_form1.Setserial(this.lblToDate, 0);
            this.lblToDate.Size = new System.Drawing.Size(19, 15);
            this.lblToDate.TabIndex = 10;
            this.lblToDate.Text = "To";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExit.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(278, 181);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(96, 32);
            this.btnExit.TabIndex = 17;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnProcess.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnProcess.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProcess.Location = new System.Drawing.Point(136, 181);
            this.btnProcess.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnProcess, false);
            this.san_form1.Setserial(this.btnProcess, 0);
            this.btnProcess.Size = new System.Drawing.Size(96, 32);
            this.btnProcess.TabIndex = 9;
            this.btnProcess.Text = "&Process";
            this.btnProcess.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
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
            // PresssMudBookingReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(540, 439);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "PresssMudBookingReport";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "PresssMud Booking Report";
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
        private System.Windows.Forms.DateTimePicker dtpToBDate;
        private System.Windows.Forms.DateTimePicker dtpfromBDate;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.RadioButton rbtnBoth;
        private System.Windows.Forms.RadioButton rbtnSummary;
        private System.Windows.Forms.RadioButton rbtnDetail;
        private System.Windows.Forms.DateTimePicker dtpToDDate;
        private System.Windows.Forms.DateTimePicker dtpfromDDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.CheckBox chkLiftedMerge;
        private System.Windows.Forms.CheckBox chkCancleToken;
    }
}