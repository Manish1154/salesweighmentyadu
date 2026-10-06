namespace CaneDevelopment.Weighments.Other
{
    partial class Dalmia_Oth_GatePass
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
            this.txtPressMudRef = new System.Windows.Forms.TextBox();
            this.p_main1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblLastTruck = new System.Windows.Forms.Label();
            this.lblLastItem = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.lblLastWtype = new System.Windows.Forms.Label();
            this.lblLastToken = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.txtToken = new System.Windows.Forms.TextBox();
            this.txtTruckNo = new System.Windows.Forms.TextBox();
            this.cbWtType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cbCompany = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cbItem = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.p_main1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPressMudRef
            // 
            this.txtPressMudRef.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtPressMudRef.Location = new System.Drawing.Point(140, 137);
            this.txtPressMudRef.MaxLength = 9;
            this.txtPressMudRef.Name = "txtPressMudRef";
            this.san_form1.Setrequiered(this.txtPressMudRef, false);
            this.san_form1.Setserial(this.txtPressMudRef, 0);
            this.txtPressMudRef.Size = new System.Drawing.Size(117, 23);
            this.txtPressMudRef.TabIndex = 4;
            this.txtPressMudRef.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTruckNo_KeyPress);
            this.txtPressMudRef.Leave += new System.EventHandler(this.txtPressMudRef_Leave);
            // 
            // p_main1
            // 
            this.p_main1.BackColor = System.Drawing.Color.Black;
            this.p_main1.Controls.Add(this.panel2);
            this.p_main1.Location = new System.Drawing.Point(12, 34);
            this.p_main1.Name = "p_main1";
            this.san_form1.Setrequiered(this.p_main1, false);
            this.san_form1.Setserial(this.p_main1, 0);
            this.p_main1.Size = new System.Drawing.Size(494, 337);
            this.p_main1.TabIndex = 1;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox5);
            this.panel2.Controls.Add(this.txtToken);
            this.panel2.Controls.Add(this.txtPressMudRef);
            this.panel2.Controls.Add(this.txtTruckNo);
            this.panel2.Controls.Add(this.cbWtType);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.cbCompany);
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.cbItem);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.btnDelete);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.btnSave);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(485, 331);
            this.panel2.TabIndex = 0;
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblLastTruck);
            this.groupBox5.Controls.Add(this.lblLastItem);
            this.groupBox5.Controls.Add(this.label34);
            this.groupBox5.Controls.Add(this.label31);
            this.groupBox5.Controls.Add(this.lblLastWtype);
            this.groupBox5.Controls.Add(this.lblLastToken);
            this.groupBox5.Controls.Add(this.label32);
            this.groupBox5.Controls.Add(this.label33);
            this.groupBox5.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.groupBox5.Location = new System.Drawing.Point(3, 249);
            this.groupBox5.Name = "groupBox5";
            this.san_form1.Setrequiered(this.groupBox5, false);
            this.san_form1.Setserial(this.groupBox5, 0);
            this.groupBox5.Size = new System.Drawing.Size(364, 75);
            this.groupBox5.TabIndex = 63;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "LAST TOKEN DETAILS";
            // 
            // lblLastTruck
            // 
            this.lblLastTruck.AutoSize = true;
            this.lblLastTruck.Location = new System.Drawing.Point(254, 41);
            this.lblLastTruck.Name = "lblLastTruck";
            this.san_form1.Setrequiered(this.lblLastTruck, false);
            this.san_form1.Setserial(this.lblLastTruck, 0);
            this.lblLastTruck.Size = new System.Drawing.Size(0, 15);
            this.lblLastTruck.TabIndex = 54;
            // 
            // lblLastItem
            // 
            this.lblLastItem.AutoSize = true;
            this.lblLastItem.Location = new System.Drawing.Point(254, 20);
            this.lblLastItem.Name = "lblLastItem";
            this.san_form1.Setrequiered(this.lblLastItem, false);
            this.san_form1.Setserial(this.lblLastItem, 0);
            this.lblLastItem.Size = new System.Drawing.Size(0, 15);
            this.lblLastItem.TabIndex = 54;
            // 
            // label34
            // 
            this.label34.AutoSize = true;
            this.label34.Location = new System.Drawing.Point(198, 41);
            this.label34.Name = "label34";
            this.san_form1.Setrequiered(this.label34, false);
            this.san_form1.Setserial(this.label34, 0);
            this.label34.Size = new System.Drawing.Size(49, 15);
            this.label34.TabIndex = 55;
            this.label34.Text = "TRUCK :";
            // 
            // label31
            // 
            this.label31.AutoSize = true;
            this.label31.Location = new System.Drawing.Point(207, 20);
            this.label31.Name = "label31";
            this.san_form1.Setrequiered(this.label31, false);
            this.san_form1.Setserial(this.label31, 0);
            this.label31.Size = new System.Drawing.Size(40, 15);
            this.label31.TabIndex = 55;
            this.label31.Text = "ITEM :";
            // 
            // lblLastWtype
            // 
            this.lblLastWtype.AutoSize = true;
            this.lblLastWtype.Location = new System.Drawing.Point(82, 41);
            this.lblLastWtype.Name = "lblLastWtype";
            this.san_form1.Setrequiered(this.lblLastWtype, false);
            this.san_form1.Setserial(this.lblLastWtype, 0);
            this.lblLastWtype.Size = new System.Drawing.Size(0, 15);
            this.lblLastWtype.TabIndex = 53;
            // 
            // lblLastToken
            // 
            this.lblLastToken.AutoSize = true;
            this.lblLastToken.Location = new System.Drawing.Point(82, 20);
            this.lblLastToken.Name = "lblLastToken";
            this.san_form1.Setrequiered(this.lblLastToken, false);
            this.san_form1.Setserial(this.lblLastToken, 0);
            this.lblLastToken.Size = new System.Drawing.Size(0, 15);
            this.lblLastToken.TabIndex = 53;
            // 
            // label32
            // 
            this.label32.AutoSize = true;
            this.label32.Location = new System.Drawing.Point(25, 41);
            this.label32.Name = "label32";
            this.san_form1.Setrequiered(this.label32, false);
            this.san_form1.Setserial(this.label32, 0);
            this.label32.Size = new System.Drawing.Size(52, 15);
            this.label32.TabIndex = 53;
            this.label32.Text = "WTYPE :";
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(5, 20);
            this.label33.Name = "label33";
            this.san_form1.Setrequiered(this.label33, false);
            this.san_form1.Setserial(this.label33, 0);
            this.label33.Size = new System.Drawing.Size(72, 15);
            this.label33.TabIndex = 53;
            this.label33.Text = "TOKEN NO :";
            // 
            // txtToken
            // 
            this.txtToken.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.txtToken.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToken.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Bold);
            this.txtToken.Location = new System.Drawing.Point(140, 166);
            this.txtToken.MaxLength = 9;
            this.txtToken.Name = "txtToken";
            this.txtToken.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtToken, false);
            this.san_form1.Setserial(this.txtToken, 0);
            this.txtToken.Size = new System.Drawing.Size(117, 25);
            this.txtToken.TabIndex = 5;
            this.txtToken.TabStop = false;
            // 
            // txtTruckNo
            // 
            this.txtTruckNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTruckNo.Location = new System.Drawing.Point(140, 107);
            this.txtTruckNo.MaxLength = 12;
            this.txtTruckNo.Name = "txtTruckNo";
            this.san_form1.Setrequiered(this.txtTruckNo, false);
            this.san_form1.Setserial(this.txtTruckNo, 0);
            this.txtTruckNo.Size = new System.Drawing.Size(117, 23);
            this.txtTruckNo.TabIndex = 3;
            this.txtTruckNo.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTruckNo_KeyPress);
            // 
            // cbWtType
            // 
            this.cbWtType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWtType.FormattingEnabled = true;
            this.cbWtType.Items.AddRange(new object[] {
            "Outward",
            "Inward"});
            this.cbWtType.Location = new System.Drawing.Point(140, 77);
            this.cbWtType.Name = "cbWtType";
            this.san_form1.Setrequiered(this.cbWtType, false);
            this.san_form1.Setserial(this.cbWtType, 0);
            this.cbWtType.Size = new System.Drawing.Size(216, 23);
            this.cbWtType.TabIndex = 2;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(37, 170);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(95, 15);
            this.label4.TabIndex = 39;
            this.label4.Text = "Token Number :";
            // 
            // cbCompany
            // 
            this.cbCompany.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbCompany.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.cbCompany.FormattingEnabled = true;
            this.cbCompany.Location = new System.Drawing.Point(140, 19);
            this.cbCompany.Name = "cbCompany";
            this.san_form1.Setrequiered(this.cbCompany, false);
            this.san_form1.Setserial(this.cbCompany, 0);
            this.cbCompany.Size = new System.Drawing.Size(274, 23);
            this.cbCompany.TabIndex = 0;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(19, 141);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(113, 15);
            this.label7.TabIndex = 39;
            this.label7.Text = "PressMud Ref. No. :";
            // 
            // cbItem
            // 
            this.cbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbItem.FormattingEnabled = true;
            this.cbItem.Location = new System.Drawing.Point(140, 48);
            this.cbItem.Name = "cbItem";
            this.san_form1.Setrequiered(this.cbItem, false);
            this.san_form1.Setserial(this.cbItem, 0);
            this.cbItem.Size = new System.Drawing.Size(216, 23);
            this.cbItem.TabIndex = 1;
            this.cbItem.SelectedIndexChanged += new System.EventHandler(this.cbItem_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(41, 111);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(91, 15);
            this.label3.TabIndex = 39;
            this.label3.Text = "Truck Number :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(19, 81);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(113, 15);
            this.label2.TabIndex = 39;
            this.label2.Text = "Weightment Type :";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(67, 23);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(65, 15);
            this.label6.TabIndex = 39;
            this.label6.Text = "Company :";
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(237, 210);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(90, 32);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(15, 52);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(117, 15);
            this.label5.TabIndex = 39;
            this.label5.Text = "Store Weightment :";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(140, 210);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(13, 0, 13, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(90, 32);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "&Save";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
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
            numberfields1.num_control = this.txtPressMudRef;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1};
            this.san_form1.start_control = null;
            this.san_form1.StringFields = null;
            this.san_form1.submit_button = null;
            this.san_form1.TabControl = null;
            this.san_form1.table_list = null;
            this.san_form1.update_work = null;
            // 
            // Oth_GatePass
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1298, 605);
            this.Controls.Add(this.p_main1);
            this.Name = "Oth_GatePass";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Gate Pass";
            this.Load += new System.EventHandler(this.Oth_GatePass_Load);
            this.Controls.SetChildIndex(this.p_main1, 0);
            this.p_main1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.ComboBox cbItem;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cbWtType;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtTruckNo;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtToken;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ComboBox cbCompany;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label lblLastTruck;
        private System.Windows.Forms.Label lblLastItem;
        private System.Windows.Forms.Label label34;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label lblLastWtype;
        private System.Windows.Forms.Label lblLastToken;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.TextBox txtPressMudRef;
        private System.Windows.Forms.Label label7;
    }
}