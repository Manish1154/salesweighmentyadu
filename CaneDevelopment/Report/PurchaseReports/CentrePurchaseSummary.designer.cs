namespace CaneDevelopment.Report
{
    partial class CentrePurchaseSummary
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
            this.GrpBoxEnquiry = new System.Windows.Forms.GroupBox();
            this.txtcentreto = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.ddltype = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.txtcentrefrom = new System.Windows.Forms.TextBox();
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
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.GrpBoxEnquiry);
            this.p_main.Controls.Add(this.label3);
            this.p_main.Location = new System.Drawing.Point(72, 58);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(430, 305);
            this.p_main.TabIndex = 8;
            // 
            // GrpBoxEnquiry
            // 
            this.GrpBoxEnquiry.BackColor = System.Drawing.SystemColors.Control;
            this.GrpBoxEnquiry.Controls.Add(this.txtcentreto);
            this.GrpBoxEnquiry.Controls.Add(this.label5);
            this.GrpBoxEnquiry.Controls.Add(this.ddltype);
            this.GrpBoxEnquiry.Controls.Add(this.label12);
            this.GrpBoxEnquiry.Controls.Add(this.txtcentrefrom);
            this.GrpBoxEnquiry.Controls.Add(this.dtpToDDate);
            this.GrpBoxEnquiry.Controls.Add(this.dtpfromDDate);
            this.GrpBoxEnquiry.Controls.Add(this.label2);
            this.GrpBoxEnquiry.Controls.Add(this.label4);
            this.GrpBoxEnquiry.Controls.Add(this.btnExit);
            this.GrpBoxEnquiry.Controls.Add(this.btnProcess);
            this.GrpBoxEnquiry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.GrpBoxEnquiry.Location = new System.Drawing.Point(3, 39);
            this.GrpBoxEnquiry.Name = "GrpBoxEnquiry";
            this.san_form1.Setrequiered(this.GrpBoxEnquiry, false);
            this.san_form1.Setserial(this.GrpBoxEnquiry, 0);
            this.GrpBoxEnquiry.Size = new System.Drawing.Size(424, 263);
            this.GrpBoxEnquiry.TabIndex = 0;
            this.GrpBoxEnquiry.TabStop = false;
            // 
            // txtcentreto
            // 
            this.txtcentreto.Location = new System.Drawing.Point(232, 84);
            this.txtcentreto.Name = "txtcentreto";
            this.san_form1.Setrequiered(this.txtcentreto, false);
            this.san_form1.Setserial(this.txtcentreto, 0);
            this.txtcentreto.Size = new System.Drawing.Size(70, 23);
            this.txtcentreto.TabIndex = 109;
            this.txtcentreto.Text = "999";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(210, 84);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(19, 15);
            this.label5.TabIndex = 108;
            this.label5.Text = "To";
            // 
            // ddltype
            // 
            this.ddltype.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ddltype.FormattingEnabled = true;
            this.ddltype.Items.AddRange(new object[] {
            "UP",
            "Bihar",
            "UP+Bihar"});
            this.ddltype.Location = new System.Drawing.Point(134, 32);
            this.ddltype.Name = "ddltype";
            this.san_form1.Setrequiered(this.ddltype, false);
            this.san_form1.Setserial(this.ddltype, 0);
            this.ddltype.Size = new System.Drawing.Size(129, 23);
            this.ddltype.TabIndex = 103;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(54, 84);
            this.label12.Name = "label12";
            this.san_form1.Setrequiered(this.label12, false);
            this.san_form1.Setserial(this.label12, 0);
            this.label12.Size = new System.Drawing.Size(77, 15);
            this.label12.TabIndex = 106;
            this.label12.Text = "Centre From";
            // 
            // txtcentrefrom
            // 
            this.txtcentrefrom.Location = new System.Drawing.Point(134, 84);
            this.txtcentrefrom.Name = "txtcentrefrom";
            this.san_form1.Setrequiered(this.txtcentrefrom, false);
            this.san_form1.Setserial(this.txtcentrefrom, 0);
            this.txtcentrefrom.Size = new System.Drawing.Size(70, 23);
            this.txtcentrefrom.TabIndex = 104;
            this.txtcentrefrom.Text = "0";
            // 
            // dtpToDDate
            // 
            this.dtpToDDate.CustomFormat = "dd/MM/yyyy";
            this.dtpToDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDDate.Location = new System.Drawing.Point(263, 136);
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
            this.dtpfromDDate.Location = new System.Drawing.Point(134, 136);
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
            this.label2.Location = new System.Drawing.Point(56, 140);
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
            this.label4.Location = new System.Drawing.Point(238, 141);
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
            this.btnExit.Location = new System.Drawing.Point(232, 182);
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
            this.btnProcess.Location = new System.Drawing.Point(129, 182);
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
            this.label3.Location = new System.Drawing.Point(115, 9);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(210, 22);
            this.label3.TabIndex = 49;
            this.label3.Text = "Centre Purchase Summary";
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
            // CentrePurchaseSummary
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(581, 419);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "CentrePurchaseSummary";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "CentrePurchaseSummary";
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
        private System.Windows.Forms.DateTimePicker dtpToDDate;
        private System.Windows.Forms.DateTimePicker dtpfromDDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox ddltype;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox txtcentrefrom;
        private System.Windows.Forms.TextBox txtcentreto;
    }
}