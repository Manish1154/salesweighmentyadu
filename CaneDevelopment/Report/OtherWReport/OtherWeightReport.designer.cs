namespace CaneDevelopment.Report
{
    partial class OtherWeightReport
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
            this.txtItemFrom = new System.Windows.Forms.TextBox();
            this.txtItemTo = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.GrpBoxEnquiry = new System.Windows.Forms.GroupBox();
            this.cbCancel = new System.Windows.Forms.CheckBox();
            this.cbReportdt = new System.Windows.Forms.CheckBox();
            this.cbReportType = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cbSelectItem = new System.Windows.Forms.ComboBox();
            this.lblSelectItem = new System.Windows.Forms.Label();
            this.txtDoNumber = new System.Windows.Forms.TextBox();
            this.lblDoNumber = new System.Windows.Forms.Label();
            this.cbWtType = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dtpToDDate = new System.Windows.Forms.DateTimePicker();
            this.dtpfromDDate = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.san_form1 = new sql_san.san_form(this.components);
            this.button1 = new System.Windows.Forms.Button();
            this.p_main.SuspendLayout();
            this.GrpBoxEnquiry.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtItemFrom
            // 
            this.txtItemFrom.Location = new System.Drawing.Point(150, 41);
            this.txtItemFrom.MaxLength = 6;
            this.txtItemFrom.Name = "txtItemFrom";
            this.san_form1.Setrequiered(this.txtItemFrom, false);
            this.san_form1.Setserial(this.txtItemFrom, 0);
            this.txtItemFrom.Size = new System.Drawing.Size(95, 23);
            this.txtItemFrom.TabIndex = 1;
            this.txtItemFrom.Text = "0";
            this.txtItemFrom.Click += new System.EventHandler(this.txtItemTo_Click);
            this.txtItemFrom.Leave += new System.EventHandler(this.txtItemFrom_Leave);
            // 
            // txtItemTo
            // 
            this.txtItemTo.Location = new System.Drawing.Point(291, 41);
            this.txtItemTo.MaxLength = 6;
            this.txtItemTo.Name = "txtItemTo";
            this.san_form1.Setrequiered(this.txtItemTo, false);
            this.san_form1.Setserial(this.txtItemTo, 0);
            this.txtItemTo.Size = new System.Drawing.Size(95, 23);
            this.txtItemTo.TabIndex = 2;
            this.txtItemTo.Text = "999999";
            this.txtItemTo.Click += new System.EventHandler(this.txtItemTo_Click);
            this.txtItemTo.Leave += new System.EventHandler(this.txtItemTo_Leave);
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
            this.p_main.Size = new System.Drawing.Size(401, 351);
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
            this.label3.Size = new System.Drawing.Size(229, 24);
            this.label3.TabIndex = 49;
            this.label3.Text = "Other Weightment Report";
            // 
            // GrpBoxEnquiry
            // 
            this.GrpBoxEnquiry.BackColor = System.Drawing.SystemColors.Control;
            this.GrpBoxEnquiry.Controls.Add(this.txtDoNumber);
            this.GrpBoxEnquiry.Controls.Add(this.lblDoNumber);
            this.GrpBoxEnquiry.Controls.Add(this.cbCancel);
            this.GrpBoxEnquiry.Controls.Add(this.cbReportdt);
            this.GrpBoxEnquiry.Controls.Add(this.cbReportType);
            this.GrpBoxEnquiry.Controls.Add(this.label6);
            this.GrpBoxEnquiry.Controls.Add(this.cbSelectItem);
            this.GrpBoxEnquiry.Controls.Add(this.lblSelectItem);
            this.GrpBoxEnquiry.Controls.Add(this.cbWtType);
            this.GrpBoxEnquiry.Controls.Add(this.label5);
            this.GrpBoxEnquiry.Controls.Add(this.txtItemTo);
            this.GrpBoxEnquiry.Controls.Add(this.txtItemFrom);
            this.GrpBoxEnquiry.Controls.Add(this.dtpToDDate);
            this.GrpBoxEnquiry.Controls.Add(this.dtpfromDDate);
            this.GrpBoxEnquiry.Controls.Add(this.label2);
            this.GrpBoxEnquiry.Controls.Add(this.label4);
            this.GrpBoxEnquiry.Controls.Add(this.lblFromDate);
            this.GrpBoxEnquiry.Controls.Add(this.lblToDate);
            this.GrpBoxEnquiry.Controls.Add(this.btnExit);
            this.GrpBoxEnquiry.Controls.Add(this.button1);
            this.GrpBoxEnquiry.Controls.Add(this.btnProcess);
            this.GrpBoxEnquiry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.GrpBoxEnquiry.Location = new System.Drawing.Point(2, 44);
            this.GrpBoxEnquiry.Name = "GrpBoxEnquiry";
            this.san_form1.Setrequiered(this.GrpBoxEnquiry, false);
            this.san_form1.Setserial(this.GrpBoxEnquiry, 0);
            this.GrpBoxEnquiry.Size = new System.Drawing.Size(398, 302);
            this.GrpBoxEnquiry.TabIndex = 0;
            this.GrpBoxEnquiry.TabStop = false;
            // 
            // cbCancel
            // 
            this.cbCancel.AutoSize = true;
            this.cbCancel.Location = new System.Drawing.Point(248, 188);
            this.cbCancel.Name = "cbCancel";
            this.san_form1.Setrequiered(this.cbCancel, false);
            this.san_form1.Setserial(this.cbCancel, 0);
            this.cbCancel.Size = new System.Drawing.Size(103, 19);
            this.cbCancel.TabIndex = 9;
            this.cbCancel.Text = "Include Cancel";
            this.cbCancel.UseVisualStyleBackColor = true;
            // 
            // cbReportdt
            // 
            this.cbReportdt.AutoSize = true;
            this.cbReportdt.Location = new System.Drawing.Point(149, 187);
            this.cbReportdt.Name = "cbReportdt";
            this.san_form1.Setrequiered(this.cbReportdt, false);
            this.san_form1.Setserial(this.cbReportdt, 0);
            this.cbReportdt.Size = new System.Drawing.Size(93, 19);
            this.cbReportdt.TabIndex = 8;
            this.cbReportdt.Text = "Report Date";
            this.cbReportdt.UseVisualStyleBackColor = true;
            // 
            // cbReportType
            // 
            this.cbReportType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbReportType.FormattingEnabled = true;
            this.cbReportType.Items.AddRange(new object[] {
            "Token No wise Ladger",
            "Item wise Ladger",
            "Pending Weighment Detail",
            "Date/Item wise Detail",
            "Date/Item wise Summary"});
            this.cbReportType.Location = new System.Drawing.Point(149, 98);
            this.cbReportType.Name = "cbReportType";
            this.san_form1.Setrequiered(this.cbReportType, false);
            this.san_form1.Setserial(this.cbReportType, 0);
            this.cbReportType.Size = new System.Drawing.Size(236, 23);
            this.cbReportType.TabIndex = 5;
            this.cbReportType.SelectedIndexChanged += new System.EventHandler(this.cbReportType_SelectedIndexChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(62, 102);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(81, 15);
            this.label6.TabIndex = 49;
            this.label6.Text = "Report Type :";
            //
            // cbSelectItem
            //
            this.cbSelectItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSelectItem.DropDownWidth = 400;
            this.cbSelectItem.FormattingEnabled = true;
            this.cbSelectItem.Location = new System.Drawing.Point(149, 127);
            this.cbSelectItem.Name = "cbSelectItem";
            this.cbSelectItem.Size = new System.Drawing.Size(236, 23);
            this.cbSelectItem.TabIndex = 6;
            this.cbSelectItem.Visible = false;
            //
            // lblSelectItem
            //
            this.lblSelectItem.AutoSize = true;
            this.lblSelectItem.Location = new System.Drawing.Point(68, 131);
            this.lblSelectItem.Name = "lblSelectItem";
            this.lblSelectItem.Size = new System.Drawing.Size(75, 15);
            this.lblSelectItem.Text = "Select Item :";
            this.lblSelectItem.Visible = false;
            //
            // txtDoNumber
            //
            this.txtDoNumber.Location = new System.Drawing.Point(149, 156);
            this.txtDoNumber.Name = "txtDoNumber";
            this.san_form1.Setrequiered(this.txtDoNumber, false);
            this.san_form1.Setserial(this.txtDoNumber, 0);
            this.txtDoNumber.Size = new System.Drawing.Size(236, 23);
            this.txtDoNumber.TabIndex = 7;
            //
            // lblDoNumber
            //
            this.lblDoNumber.AutoSize = true;
            this.lblDoNumber.Location = new System.Drawing.Point(68, 160);
            this.lblDoNumber.Name = "lblDoNumber";
            this.lblDoNumber.Text = "DO Number :";
            // 
            // cbWtType
            // 
            this.cbWtType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWtType.FormattingEnabled = true;
            this.cbWtType.Items.AddRange(new object[] {
            "All",
            "Inward",
            "Outward"});
            this.cbWtType.Location = new System.Drawing.Point(150, 12);
            this.cbWtType.Name = "cbWtType";
            this.san_form1.Setrequiered(this.cbWtType, false);
            this.san_form1.Setserial(this.cbWtType, 0);
            this.cbWtType.Size = new System.Drawing.Size(236, 23);
            this.cbWtType.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(30, 16);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(113, 15);
            this.label5.TabIndex = 49;
            this.label5.Text = "Weightment Type :";
            // 
            // dtpToDDate
            // 
            this.dtpToDDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDDate.Location = new System.Drawing.Point(291, 70);
            this.dtpToDDate.Name = "dtpToDDate";
            this.san_form1.Setrequiered(this.dtpToDDate, false);
            this.san_form1.Setserial(this.dtpToDDate, 0);
            this.dtpToDDate.Size = new System.Drawing.Size(95, 23);
            this.dtpToDDate.TabIndex = 4;
            // 
            // dtpfromDDate
            // 
            this.dtpfromDDate.CustomFormat = "dd/MM/yyyy";
            this.dtpfromDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfromDDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpfromDDate.Location = new System.Drawing.Point(150, 70);
            this.dtpfromDDate.Name = "dtpfromDDate";
            this.san_form1.Setrequiered(this.dtpfromDDate, false);
            this.san_form1.Setserial(this.dtpfromDDate, 0);
            this.dtpfromDDate.Size = new System.Drawing.Size(95, 23);
            this.dtpfromDDate.TabIndex = 3;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(68, 74);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(75, 15);
            this.label2.TabIndex = 45;
            this.label2.Text = "Date  From :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(265, 74);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(19, 15);
            this.label4.TabIndex = 46;
            this.label4.Text = "To";
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFromDate.Location = new System.Drawing.Point(71, 45);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.san_form1.Setrequiered(this.lblFromDate, false);
            this.san_form1.Setserial(this.lblFromDate, 0);
            this.lblFromDate.Size = new System.Drawing.Size(72, 15);
            this.lblFromDate.TabIndex = 1;
            this.lblFromDate.Text = "Item From :";
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblToDate.Location = new System.Drawing.Point(265, 45);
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
            this.btnExit.Location = new System.Drawing.Point(216, 213);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnExit, false);
            this.san_form1.Setserial(this.btnExit, 0);
            this.btnExit.Size = new System.Drawing.Size(96, 32);
            this.btnExit.TabIndex = 11;
            this.btnExit.Text = "&Exit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnProcess
            // 
            this.btnProcess.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnProcess.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnProcess.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProcess.Location = new System.Drawing.Point(74, 213);
            this.btnProcess.Margin = new System.Windows.Forms.Padding(4);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnProcess, false);
            this.san_form1.Setserial(this.btnProcess, 0);
            this.btnProcess.Size = new System.Drawing.Size(96, 32);
            this.btnProcess.TabIndex = 10;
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
            numberfields1.num_control = this.txtItemFrom;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtItemTo;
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
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(146, 253);
            this.button1.Margin = new System.Windows.Forms.Padding(4);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(138, 32);
            this.button1.TabIndex = 12;
            this.button1.Text = "Export In Excel";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // OtherWeightReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(540, 439);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "OtherWeightReport";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Other Weightment Report";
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
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.DateTimePicker dtpToDDate;
        private System.Windows.Forms.DateTimePicker dtpfromDDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.TextBox txtItemTo;
        private System.Windows.Forms.TextBox txtItemFrom;
        private System.Windows.Forms.ComboBox cbWtType;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbReportType;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cbSelectItem;
        private System.Windows.Forms.Label lblSelectItem;
        private System.Windows.Forms.TextBox txtDoNumber;
        private System.Windows.Forms.Label lblDoNumber;
        private System.Windows.Forms.CheckBox cbReportdt;
        private System.Windows.Forms.CheckBox cbCancel;
        private System.Windows.Forms.Button button1;
    }
}