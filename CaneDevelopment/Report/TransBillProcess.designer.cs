namespace CaneDevelopment.Activities
{
    partial class TransBillProcess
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
            this.label14 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cbFinal = new System.Windows.Forms.CheckBox();
            this.mtbDateTo = new System.Windows.Forms.MaskedTextBox();
            this.mtbDateFrom = new System.Windows.Forms.MaskedTextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtCentreFrom = new System.Windows.Forms.TextBox();
            this.txtTransFrom = new System.Windows.Forms.TextBox();
            this.txtCentreTo = new System.Windows.Forms.TextBox();
            this.TxtTransTo = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.label14);
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(334, 114);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(337, 196);
            this.p_main.TabIndex = 0;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.Location = new System.Drawing.Point(59, 0);
            this.label14.Name = "label14";
            this.san_form1.Setrequiered(this.label14, false);
            this.san_form1.Setserial(this.label14, 0);
            this.label14.Size = new System.Drawing.Size(207, 26);
            this.label14.TabIndex = 29;
            this.label14.Text = "Transport Bill Payment";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.cbFinal);
            this.panel2.Controls.Add(this.mtbDateTo);
            this.panel2.Controls.Add(this.mtbDateFrom);
            this.panel2.Controls.Add(this.label16);
            this.panel2.Controls.Add(this.label15);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txtCentreFrom);
            this.panel2.Controls.Add(this.txtTransFrom);
            this.panel2.Controls.Add(this.txtCentreTo);
            this.panel2.Controls.Add(this.TxtTransTo);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.lblStatus);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 32);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(332, 161);
            this.panel2.TabIndex = 0;
            // 
            // cbFinal
            // 
            this.cbFinal.AutoSize = true;
            this.cbFinal.CheckAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.cbFinal.Location = new System.Drawing.Point(44, 86);
            this.cbFinal.Name = "cbFinal";
            this.san_form1.Setrequiered(this.cbFinal, false);
            this.san_form1.Setserial(this.cbFinal, 0);
            this.cbFinal.Size = new System.Drawing.Size(87, 17);
            this.cbFinal.TabIndex = 6;
            this.cbFinal.Text = "Is Final :   ";
            this.cbFinal.UseVisualStyleBackColor = true;
            // 
            // mtbDateTo
            // 
            this.mtbDateTo.BackColor = System.Drawing.Color.White;
            this.mtbDateTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mtbDateTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.mtbDateTo.Location = new System.Drawing.Point(220, 61);
            this.mtbDateTo.Mask = "00/00/0000";
            this.mtbDateTo.Name = "mtbDateTo";
            this.san_form1.Setrequiered(this.mtbDateTo, false);
            this.san_form1.Setserial(this.mtbDateTo, 0);
            this.mtbDateTo.Size = new System.Drawing.Size(71, 23);
            this.mtbDateTo.TabIndex = 5;
            this.mtbDateTo.ValidatingType = typeof(System.DateTime);
            this.mtbDateTo.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtbDateTo_MaskInputRejected);
            this.mtbDateTo.Leave += new System.EventHandler(this.mtbDateTo_Leave);
            // 
            // mtbDateFrom
            // 
            this.mtbDateFrom.BackColor = System.Drawing.Color.White;
            this.mtbDateFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mtbDateFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.mtbDateFrom.Location = new System.Drawing.Point(106, 61);
            this.mtbDateFrom.Mask = "00/00/0000";
            this.mtbDateFrom.Name = "mtbDateFrom";
            this.san_form1.Setrequiered(this.mtbDateFrom, false);
            this.san_form1.Setserial(this.mtbDateFrom, 0);
            this.mtbDateFrom.Size = new System.Drawing.Size(71, 23);
            this.mtbDateFrom.TabIndex = 4;
            this.mtbDateFrom.ValidatingType = typeof(System.DateTime);
            this.mtbDateFrom.Leave += new System.EventHandler(this.mtbDateFrom_Leave);
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.Location = new System.Drawing.Point(184, 40);
            this.label16.Name = "label16";
            this.san_form1.Setrequiered(this.label16, false);
            this.san_form1.Setserial(this.label16, 0);
            this.label16.Size = new System.Drawing.Size(30, 13);
            this.label16.TabIndex = 29;
            this.label16.Text = "To :";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.Location = new System.Drawing.Point(15, 40);
            this.label15.Name = "label15";
            this.san_form1.Setrequiered(this.label15, false);
            this.san_form1.Setserial(this.label15, 0);
            this.label15.Size = new System.Drawing.Size(85, 13);
            this.label15.TabIndex = 27;
            this.label15.Text = "Centre Code :";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(16, 14);
            this.label13.Name = "label13";
            this.san_form1.Setrequiered(this.label13, false);
            this.san_form1.Setserial(this.label13, 0);
            this.label13.Size = new System.Drawing.Size(84, 13);
            this.label13.TabIndex = 0;
            this.label13.Text = "Trans. Code :";
            // 
            // txtCentreFrom
            // 
            this.txtCentreFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCentreFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCentreFrom.Location = new System.Drawing.Point(106, 35);
            this.txtCentreFrom.MaxLength = 4;
            this.txtCentreFrom.Name = "txtCentreFrom";
            this.san_form1.Setrequiered(this.txtCentreFrom, false);
            this.san_form1.Setserial(this.txtCentreFrom, 0);
            this.txtCentreFrom.Size = new System.Drawing.Size(71, 23);
            this.txtCentreFrom.TabIndex = 2;
            this.txtCentreFrom.Text = "0";
            this.txtCentreFrom.Click += new System.EventHandler(this.txtCentreTo_Click);
            this.txtCentreFrom.Leave += new System.EventHandler(this.txtCentreFrom_Leave);
            // 
            // txtTransFrom
            // 
            this.txtTransFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTransFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransFrom.Location = new System.Drawing.Point(106, 9);
            this.txtTransFrom.MaxLength = 4;
            this.txtTransFrom.Name = "txtTransFrom";
            this.san_form1.Setrequiered(this.txtTransFrom, false);
            this.san_form1.Setserial(this.txtTransFrom, 0);
            this.txtTransFrom.Size = new System.Drawing.Size(71, 23);
            this.txtTransFrom.TabIndex = 0;
            this.txtTransFrom.Text = "0";
            this.txtTransFrom.Click += new System.EventHandler(this.txtCentreTo_Click);
            this.txtTransFrom.Leave += new System.EventHandler(this.txtTransFrom_Leave);
            // 
            // txtCentreTo
            // 
            this.txtCentreTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCentreTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCentreTo.Location = new System.Drawing.Point(220, 35);
            this.txtCentreTo.MaxLength = 4;
            this.txtCentreTo.Name = "txtCentreTo";
            this.san_form1.Setrequiered(this.txtCentreTo, false);
            this.san_form1.Setserial(this.txtCentreTo, 0);
            this.txtCentreTo.Size = new System.Drawing.Size(71, 23);
            this.txtCentreTo.TabIndex = 3;
            this.txtCentreTo.Text = "9999";
            this.txtCentreTo.Click += new System.EventHandler(this.txtCentreTo_Click);
            this.txtCentreTo.Leave += new System.EventHandler(this.txtCentreTo_Leave);
            // 
            // TxtTransTo
            // 
            this.TxtTransTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.TxtTransTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.TxtTransTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TxtTransTo.Location = new System.Drawing.Point(220, 9);
            this.TxtTransTo.MaxLength = 4;
            this.TxtTransTo.Name = "TxtTransTo";
            this.san_form1.Setrequiered(this.TxtTransTo, false);
            this.san_form1.Setserial(this.TxtTransTo, 0);
            this.TxtTransTo.Size = new System.Drawing.Size(71, 23);
            this.TxtTransTo.TabIndex = 1;
            this.TxtTransTo.Text = "9999";
            this.TxtTransTo.Click += new System.EventHandler(this.txtCentreTo_Click);
            this.TxtTransTo.Leave += new System.EventHandler(this.TxtTransTo_Leave);
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(106, 107);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(141, 38);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "&PROCESS";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(184, 14);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(30, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "To :";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.Location = new System.Drawing.Point(118, 299);
            this.lblStatus.Name = "lblStatus";
            this.san_form1.Setrequiered(this.lblStatus, false);
            this.san_form1.Setserial(this.lblStatus, 0);
            this.lblStatus.Size = new System.Drawing.Size(0, 13);
            this.lblStatus.TabIndex = 23;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(27, 65);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(73, 13);
            this.label4.TabIndex = 7;
            this.label4.Text = "Date From :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(184, 65);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(30, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "To :";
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // TransBillProcess
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(995, 561);
            this.Controls.Add(this.p_main);
            this.Name = "TransBillProcess";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "TransBillProcess";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.TransBillProcess_FormClosed);
            this.Load += new System.EventHandler(this.TransBillProcess_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtCentreFrom;
        private System.Windows.Forms.TextBox txtTransFrom;
        private System.Windows.Forms.TextBox txtCentreTo;
        private System.Windows.Forms.TextBox TxtTransTo;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.MaskedTextBox mtbDateTo;
        private System.Windows.Forms.MaskedTextBox mtbDateFrom;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.CheckBox cbFinal;
    }
}