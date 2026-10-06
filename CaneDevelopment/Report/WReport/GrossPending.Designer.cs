namespace CaneDevelopment.Report
{
    partial class GrossPending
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
            this.p_main = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.GrpBoxEnquiry = new System.Windows.Forms.GroupBox();
            this.cmbMode = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.dtpToDate = new System.Windows.Forms.DateTimePicker();
            this.dtpfromDate = new System.Windows.Forms.DateTimePicker();
            this.lblFromDate = new System.Windows.Forms.Label();
            this.lblToDate = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.p_main.SuspendLayout();
            this.GrpBoxEnquiry.SuspendLayout();
            this.SuspendLayout();
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.label3);
            this.p_main.Controls.Add(this.GrpBoxEnquiry);
            this.p_main.Location = new System.Drawing.Point(18, 35);
            this.p_main.Name = "p_main";
            this.p_main.Size = new System.Drawing.Size(405, 277);
            this.p_main.TabIndex = 6;
            this.p_main.Paint += new System.Windows.Forms.PaintEventHandler(this.p_main_Paint);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(116, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 24);
            this.label3.TabIndex = 49;
            this.label3.Text = "Gross Pending Report";
            // 
            // GrpBoxEnquiry
            // 
            this.GrpBoxEnquiry.BackColor = System.Drawing.SystemColors.Control;
            this.GrpBoxEnquiry.Controls.Add(this.cmbMode);
            this.GrpBoxEnquiry.Controls.Add(this.label2);
            this.GrpBoxEnquiry.Controls.Add(this.dtpToDate);
            this.GrpBoxEnquiry.Controls.Add(this.dtpfromDate);
            this.GrpBoxEnquiry.Controls.Add(this.lblFromDate);
            this.GrpBoxEnquiry.Controls.Add(this.lblToDate);
            this.GrpBoxEnquiry.Controls.Add(this.btnExit);
            this.GrpBoxEnquiry.Controls.Add(this.btnProcess);
            this.GrpBoxEnquiry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.GrpBoxEnquiry.Location = new System.Drawing.Point(2, 46);
            this.GrpBoxEnquiry.Name = "GrpBoxEnquiry";
            this.GrpBoxEnquiry.Size = new System.Drawing.Size(402, 229);
            this.GrpBoxEnquiry.TabIndex = 0;
            this.GrpBoxEnquiry.TabStop = false;
            // 
            // cmbMode
            // 
            this.cmbMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbMode.FormattingEnabled = true;
            this.cmbMode.Items.AddRange(new object[] {
            "Select Mode",
            "1- Cart",
            "2- Trolley",
            "3- Tractor Cart"});
            this.cmbMode.Location = new System.Drawing.Point(285, 53);
            this.cmbMode.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.cmbMode.Name = "cmbMode";
            this.cmbMode.Size = new System.Drawing.Size(102, 23);
            this.cmbMode.TabIndex = 48;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(236, 55);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 15);
            this.label2.TabIndex = 47;
            this.label2.Text = "Mode  ";
            // 
            // dtpToDate
            // 
            this.dtpToDate.CustomFormat = "dd-MM-yyyy";
            this.dtpToDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpToDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpToDate.Location = new System.Drawing.Point(284, 26);
            this.dtpToDate.Name = "dtpToDate";
            this.dtpToDate.Size = new System.Drawing.Size(103, 23);
            this.dtpToDate.TabIndex = 44;
            // 
            // dtpfromDate
            // 
            this.dtpfromDate.CustomFormat = "dd-MM-yyyy";
            this.dtpfromDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpfromDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpfromDate.Location = new System.Drawing.Point(84, 26);
            this.dtpfromDate.Name = "dtpfromDate";
            this.dtpfromDate.Size = new System.Drawing.Size(103, 23);
            this.dtpfromDate.TabIndex = 43;
            // 
            // lblFromDate
            // 
            this.lblFromDate.AutoSize = true;
            this.lblFromDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblFromDate.Location = new System.Drawing.Point(14, 28);
            this.lblFromDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblFromDate.Name = "lblFromDate";
            this.lblFromDate.Size = new System.Drawing.Size(68, 15);
            this.lblFromDate.TabIndex = 1;
            this.lblFromDate.Text = "From Date ";
            // 
            // lblToDate
            // 
            this.lblToDate.AutoSize = true;
            this.lblToDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.lblToDate.Location = new System.Drawing.Point(232, 28);
            this.lblToDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblToDate.Name = "lblToDate";
            this.lblToDate.Size = new System.Drawing.Size(48, 15);
            this.lblToDate.TabIndex = 10;
            this.lblToDate.Text = "To Date";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExit.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(205, 162);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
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
            this.btnProcess.Location = new System.Drawing.Point(100, 162);
            this.btnProcess.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.btnProcess.Size = new System.Drawing.Size(96, 32);
            this.btnProcess.TabIndex = 16;
            this.btnProcess.Text = "&Process";
            this.btnProcess.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // GrossPending
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(446, 332);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "GrossPending";
            this.Text = "Gate Cane Gross Pending Report";
            this.Load += new System.EventHandler(this.GrossPending_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.GrpBoxEnquiry.ResumeLayout(false);
            this.GrpBoxEnquiry.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.GroupBox GrpBoxEnquiry;
        private System.Windows.Forms.Label lblFromDate;
        private System.Windows.Forms.Label lblToDate;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnProcess;
        private System.Windows.Forms.DateTimePicker dtpToDate;
        private System.Windows.Forms.DateTimePicker dtpfromDate;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbMode;
    }
}