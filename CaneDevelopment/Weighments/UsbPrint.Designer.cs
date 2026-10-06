namespace CaneDevelopment.Weighments
{
    partial class UsbPrint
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
            this.txtMprno = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printDialog1 = new System.Windows.Forms.PrintDialog();
            this.san_form1 = new sql_san.san_form(this.components);
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.txtTareSlipNo = new System.Windows.Forms.TextBox();
            this.button3 = new System.Windows.Forms.Button();
            this.gbUSBPrint = new System.Windows.Forms.GroupBox();
            this.txtTxtMillpur = new System.Windows.Forms.TextBox();
            this.TXTTRUCK = new System.Windows.Forms.TextBox();
            this.button4 = new System.Windows.Forms.Button();
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.gbUSBPrint.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtMprno
            // 
            this.txtMprno.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMprno.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMprno.Location = new System.Drawing.Point(32, 32);
            this.txtMprno.Name = "txtMprno";
            this.san_form1.Setrequiered(this.txtMprno, false);
            this.san_form1.Setserial(this.txtMprno, 0);
            this.txtMprno.Size = new System.Drawing.Size(100, 23);
            this.txtMprno.TabIndex = 1;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.txtMprno);
            this.groupBox1.Location = new System.Drawing.Point(6, 19);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(200, 100);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Purchase";
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(43, 61);
            this.button1.Name = "button1";
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 2;
            this.button1.Text = "Print";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printDialog1
            // 
            this.printDialog1.UseEXDialog = true;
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
            this.san_form1.is_closeonescape = false;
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
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.txtTareSlipNo);
            this.groupBox2.Location = new System.Drawing.Point(212, 19);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(200, 100);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Centre";
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(43, 61);
            this.button2.Name = "button2";
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 2;
            this.button2.Text = "Print";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // txtTareSlipNo
            // 
            this.txtTareSlipNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTareSlipNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTareSlipNo.Location = new System.Drawing.Point(32, 32);
            this.txtTareSlipNo.Name = "txtTareSlipNo";
            this.san_form1.Setrequiered(this.txtTareSlipNo, false);
            this.san_form1.Setserial(this.txtTareSlipNo, 0);
            this.txtTareSlipNo.Size = new System.Drawing.Size(100, 23);
            this.txtTareSlipNo.TabIndex = 1;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(490, 114);
            this.button3.Name = "button3";
            this.san_form1.Setrequiered(this.button3, false);
            this.san_form1.Setserial(this.button3, 0);
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 4;
            this.button3.Text = "MILL";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // gbUSBPrint
            // 
            this.gbUSBPrint.Controls.Add(this.groupBox1);
            this.gbUSBPrint.Controls.Add(this.groupBox2);
            this.gbUSBPrint.Location = new System.Drawing.Point(12, 34);
            this.gbUSBPrint.Name = "gbUSBPrint";
            this.san_form1.Setrequiered(this.gbUSBPrint, false);
            this.san_form1.Setserial(this.gbUSBPrint, 0);
            this.gbUSBPrint.Size = new System.Drawing.Size(431, 131);
            this.gbUSBPrint.TabIndex = 5;
            this.gbUSBPrint.TabStop = false;
            this.gbUSBPrint.Text = "USB Print";
            this.gbUSBPrint.Visible = false;
            // 
            // txtTxtMillpur
            // 
            this.txtTxtMillpur.Location = new System.Drawing.Point(478, 87);
            this.txtTxtMillpur.Name = "txtTxtMillpur";
            this.san_form1.Setrequiered(this.txtTxtMillpur, false);
            this.san_form1.Setserial(this.txtTxtMillpur, 0);
            this.txtTxtMillpur.Size = new System.Drawing.Size(100, 20);
            this.txtTxtMillpur.TabIndex = 6;
            // 
            // TXTTRUCK
            // 
            this.TXTTRUCK.Location = new System.Drawing.Point(600, 85);
            this.TXTTRUCK.Name = "TXTTRUCK";
            this.san_form1.Setrequiered(this.TXTTRUCK, false);
            this.san_form1.Setserial(this.TXTTRUCK, 0);
            this.TXTTRUCK.Size = new System.Drawing.Size(100, 20);
            this.TXTTRUCK.TabIndex = 8;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(612, 112);
            this.button4.Name = "button4";
            this.san_form1.Setrequiered(this.button4, false);
            this.san_form1.Setserial(this.button4, 0);
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 7;
            this.button4.Text = "TRUCK";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // UsbPrint
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(765, 435);
            this.Controls.Add(this.TXTTRUCK);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.txtTxtMillpur);
            this.Controls.Add(this.gbUSBPrint);
            this.Controls.Add(this.button3);
            this.Name = "UsbPrint";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "UsbPrint";
            this.Load += new System.EventHandler(this.UsbPrint_Load);
            this.Controls.SetChildIndex(this.button3, 0);
            this.Controls.SetChildIndex(this.gbUSBPrint, 0);
            this.Controls.SetChildIndex(this.txtTxtMillpur, 0);
            this.Controls.SetChildIndex(this.button4, 0);
            this.Controls.SetChildIndex(this.TXTTRUCK, 0);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.gbUSBPrint.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtMprno;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private sql_san.san_form san_form1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintDialog printDialog1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox txtTareSlipNo;
        private System.Windows.Forms.Button button3;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.GroupBox gbUSBPrint;
        private System.Windows.Forms.TextBox txtTxtMillpur;
        private System.Windows.Forms.TextBox TXTTRUCK;
        private System.Windows.Forms.Button button4;
    }
}