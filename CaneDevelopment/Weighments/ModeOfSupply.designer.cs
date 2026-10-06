namespace CaneDevelopment.Master
{
    partial class ModeOfSupply
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;  

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed;   otherwise, false.</param>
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
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            sql_san.numberfields numberfields5 = new sql_san.numberfields();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.txtStdWeight = new System.Windows.Forms.TextBox();
            this.txtCartPurchy = new System.Windows.Forms.TextBox();
            this.txtMaxGrossWeight = new System.Windows.Forms.TextBox();
            this.txtMinSupWeight = new System.Windows.Forms.TextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtMinTareWt = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtMinGrossWT = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDiscri = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtHinName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtCode
            // 
            this.txtCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCode.Location = new System.Drawing.Point(106, 39);
            this.txtCode.Name = "txtCode";
            this.san_form1.Setrequiered(this.txtCode, false);
            this.san_form1.Setserial(this.txtCode, 0);
            this.txtCode.Size = new System.Drawing.Size(58, 23);
            this.txtCode.TabIndex = 0;
            this.txtCode.Click += new System.EventHandler(this.txtMinSupWeight_Click);
            this.txtCode.TextChanged += new System.EventHandler(this.txtCode_TextChanged);
            this.txtCode.Leave += new System.EventHandler(this.txtCode_Leave);
            // 
            // txtStdWeight
            // 
            this.txtStdWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStdWeight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtStdWeight.Location = new System.Drawing.Point(106, 89);
            this.txtStdWeight.Name = "txtStdWeight";
            this.san_form1.Setrequiered(this.txtStdWeight, false);
            this.san_form1.Setserial(this.txtStdWeight, 0);
            this.txtStdWeight.Size = new System.Drawing.Size(58, 23);
            this.txtStdWeight.TabIndex = 3;
            this.txtStdWeight.Click += new System.EventHandler(this.txtMinSupWeight_Click);
            // 
            // txtCartPurchy
            // 
            this.txtCartPurchy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCartPurchy.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCartPurchy.Location = new System.Drawing.Point(265, 89);
            this.txtCartPurchy.Name = "txtCartPurchy";
            this.san_form1.Setrequiered(this.txtCartPurchy, false);
            this.san_form1.Setserial(this.txtCartPurchy, 0);
            this.txtCartPurchy.Size = new System.Drawing.Size(58, 23);
            this.txtCartPurchy.TabIndex = 4;
            this.txtCartPurchy.Click += new System.EventHandler(this.txtMinSupWeight_Click);
            // 
            // txtMaxGrossWeight
            // 
            this.txtMaxGrossWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMaxGrossWeight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMaxGrossWeight.Location = new System.Drawing.Point(265, 114);
            this.txtMaxGrossWeight.Name = "txtMaxGrossWeight";
            this.san_form1.Setrequiered(this.txtMaxGrossWeight, false);
            this.san_form1.Setserial(this.txtMaxGrossWeight, 0);
            this.txtMaxGrossWeight.Size = new System.Drawing.Size(58, 23);
            this.txtMaxGrossWeight.TabIndex = 6;
            this.txtMaxGrossWeight.Click += new System.EventHandler(this.txtMinSupWeight_Click);
            // 
            // txtMinSupWeight
            // 
            this.txtMinSupWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMinSupWeight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMinSupWeight.Location = new System.Drawing.Point(106, 139);
            this.txtMinSupWeight.Name = "txtMinSupWeight";
            this.san_form1.Setrequiered(this.txtMinSupWeight, false);
            this.san_form1.Setserial(this.txtMinSupWeight, 0);
            this.txtMinSupWeight.Size = new System.Drawing.Size(58, 23);
            this.txtMinSupWeight.TabIndex = 7;
            this.txtMinSupWeight.Click += new System.EventHandler(this.txtMinSupWeight_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.txtMinTareWt);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.txtMinGrossWT);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.txtDiscri);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.txtHinName);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.button2);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.txtName);
            this.panel1.Controls.Add(this.txtMinSupWeight);
            this.panel1.Controls.Add(this.txtCartPurchy);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.txtMaxGrossWeight);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtStdWeight);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtCode);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(4, 4);
            this.panel1.Name = "panel1";
            this.san_form1.Setrequiered(this.panel1, false);
            this.san_form1.Setserial(this.panel1, 0);
            this.panel1.Size = new System.Drawing.Size(347, 271);
            this.panel1.TabIndex = 0;
            // 
            // txtMinTareWt
            // 
            this.txtMinTareWt.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMinTareWt.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMinTareWt.Location = new System.Drawing.Point(265, 139);
            this.txtMinTareWt.Name = "txtMinTareWt";
            this.san_form1.Setrequiered(this.txtMinTareWt, false);
            this.san_form1.Setserial(this.txtMinTareWt, 0);
            this.txtMinTareWt.Size = new System.Drawing.Size(58, 23);
            this.txtMinTareWt.TabIndex = 8;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(175, 143);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(87, 15);
            this.label9.TabIndex = 29;
            this.label9.Text = "Min Tare Wgt :";
            // 
            // txtMinGrossWT
            // 
            this.txtMinGrossWT.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMinGrossWT.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtMinGrossWT.Location = new System.Drawing.Point(106, 114);
            this.txtMinGrossWT.Name = "txtMinGrossWT";
            this.san_form1.Setrequiered(this.txtMinGrossWT, false);
            this.san_form1.Setserial(this.txtMinGrossWT, 0);
            this.txtMinGrossWT.Size = new System.Drawing.Size(58, 23);
            this.txtMinGrossWT.TabIndex = 5;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(5, 118);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(94, 15);
            this.label8.TabIndex = 27;
            this.label8.Text = "Min Gross Wgt :";
            // 
            // txtDiscri
            // 
            this.txtDiscri.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDiscri.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDiscri.Location = new System.Drawing.Point(106, 164);
            this.txtDiscri.Multiline = true;
            this.txtDiscri.Name = "txtDiscri";
            this.san_form1.Setrequiered(this.txtDiscri, false);
            this.san_form1.Setserial(this.txtDiscri, 0);
            this.txtDiscri.Size = new System.Drawing.Size(217, 57);
            this.txtDiscri.TabIndex = 9;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(23, 187);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(76, 15);
            this.label10.TabIndex = 26;
            this.label10.Text = "Description :";
            // 
            // txtHinName
            // 
            this.txtHinName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHinName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtHinName.Location = new System.Drawing.Point(106, 64);
            this.txtHinName.Name = "txtHinName";
            this.san_form1.Setrequiered(this.txtHinName, false);
            this.san_form1.Setserial(this.txtHinName, 0);
            this.txtHinName.Size = new System.Drawing.Size(217, 23);
            this.txtHinName.TabIndex = 2;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(21, 68);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(78, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Hindi Name :";
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(204, 225);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(87, 38);
            this.button2.TabIndex = 11;
            this.button2.Text = "&DELETE";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button1.Image = global::CaneDevelopment.Properties.Resources.check;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(111, 225);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(87, 38);
            this.button1.TabIndex = 10;
            this.button1.Text = "&SAVE";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtName.Location = new System.Drawing.Point(167, 39);
            this.txtName.Name = "txtName";
            this.san_form1.Setrequiered(this.txtName, false);
            this.san_form1.Setserial(this.txtName, 0);
            this.txtName.Size = new System.Drawing.Size(156, 23);
            this.txtName.TabIndex = 1;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(15, 143);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(84, 15);
            this.label7.TabIndex = 1;
            this.label7.Text = "Min Sup Wgt :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(185, 93);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(77, 15);
            this.label5.TabIndex = 1;
            this.label5.Text = "Cart Purchy :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(166, 118);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(96, 15);
            this.label6.TabIndex = 1;
            this.label6.Text = "Max Gross Wgt :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(11, 93);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(88, 15);
            this.label4.TabIndex = 1;
            this.label4.Text = "Std Wgt (Qtls):";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(22, 43);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(77, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Mode Code :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 18F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(108, 5);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(178, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mode Of Supply ";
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
            numberfields1.num_control = this.txtCode;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtStdWeight;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtCartPurchy;
            numberfields3.num_type = sql_san.san_form.numbertype.number;
            numberfields4.num_control = this.txtMaxGrossWeight;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            numberfields5.num_control = this.txtMinSupWeight;
            numberfields5.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4,
        numberfields5};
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
            // ModeOfSupply
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.button2;
            this.ClientSize = new System.Drawing.Size(359, 281);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ModeOfSupply";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ModeOfSupply";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.ModeOfSupply_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;  
        private System.Windows.Forms.Label label1;  
        private System.Windows.Forms.TextBox txtName;  
        private System.Windows.Forms.TextBox txtCode;  
        private System.Windows.Forms.Label label2;  
        private System.Windows.Forms.Button button2;  
        private System.Windows.Forms.Button button1;  
        private sql_san.san_form san_form1;  
        private System.Windows.Forms.TextBox txtHinName;  
        private System.Windows.Forms.Label label3;  
        private System.Windows.Forms.TextBox txtDiscri;  
        private System.Windows.Forms.Label label10;  
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox txtMinSupWeight;
        private System.Windows.Forms.TextBox txtCartPurchy;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtMaxGrossWeight;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtStdWeight;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMinTareWt;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtMinGrossWT;
        private System.Windows.Forms.Label label8;
        private UserManagement.UserActions userActions1;  
    }
}