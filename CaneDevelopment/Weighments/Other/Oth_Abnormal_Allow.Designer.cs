namespace CaneDevelopment.Weighments.Other
{
    partial class Oth_Abnormal_Allow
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            sql_san.numberfields numberfields1 = new sql_san.numberfields();
            sql_san.numberfields numberfields2 = new sql_san.numberfields();
            this.txtAppBy = new System.Windows.Forms.TextBox();
            this.txtDocNo = new System.Windows.Forms.TextBox();
            this.txtDetails = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.txtAppName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblSugarWeightLabel = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.txtReason = new System.Windows.Forms.TextBox();
            this.txtDateTime = new System.Windows.Forms.TextBox();
            this.txtCentre = new System.Windows.Forms.TextBox();
            this.txtSugarDiff = new System.Windows.Forms.TextBox();
            this.txtRefNo = new System.Windows.Forms.TextBox();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.txtCounterNo = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtAppBy
            // 
            this.txtAppBy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAppBy.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.txtAppBy.Location = new System.Drawing.Point(585, 95);
            this.txtAppBy.MaxLength = 9;
            this.txtAppBy.Name = "txtAppBy";
            this.san_form1.Setrequiered(this.txtAppBy, false);
            this.san_form1.Setserial(this.txtAppBy, 0);
            this.txtAppBy.Size = new System.Drawing.Size(64, 27);
            this.txtAppBy.TabIndex = 8;
            this.txtAppBy.TextChanged += new System.EventHandler(this.txtAppBy_TextChanged);
            this.txtAppBy.DoubleClick += new System.EventHandler(this.txtAppBy_DoubleClick);
            this.txtAppBy.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtAppBy_KeyDown);
            this.txtAppBy.Leave += new System.EventHandler(this.txtAppBy_Leave);
            // 
            // txtDocNo
            // 
            this.txtDocNo.BackColor = System.Drawing.Color.White;
            this.txtDocNo.Enabled = false;
            this.txtDocNo.Location = new System.Drawing.Point(121, 27);
            this.txtDocNo.MaxLength = 5;
            this.txtDocNo.Name = "txtDocNo";
            this.san_form1.Setrequiered(this.txtDocNo, false);
            this.san_form1.Setserial(this.txtDocNo, 0);
            this.txtDocNo.Size = new System.Drawing.Size(123, 27);
            this.txtDocNo.TabIndex = 0;
            // 
            // txtDetails
            // 
            this.txtDetails.BackColor = System.Drawing.Color.White;
            this.txtDetails.Enabled = false;
            this.txtDetails.Location = new System.Drawing.Point(320, 27);
            this.txtDetails.MaxLength = 12;
            this.txtDetails.Name = "txtDetails";
            this.san_form1.Setrequiered(this.txtDetails, false);
            this.san_form1.Setserial(this.txtDetails, 0);
            this.txtDetails.Size = new System.Drawing.Size(402, 27);
            this.txtDetails.TabIndex = 1;
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(6, 6);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(1165, 563);
            this.p_main.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox1);
            this.panel2.Controls.Add(this.gv_dispaly);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(1156, 556);
            this.panel2.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btnDelete);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtAppBy);
            this.groupBox1.Controls.Add(this.txtAppName);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label11);
            this.groupBox1.Controls.Add(this.lblSugarWeightLabel);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label8);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.btnSave);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.txtReason);
            this.groupBox1.Controls.Add(this.txtDetails);
            this.groupBox1.Controls.Add(this.txtDateTime);
            this.groupBox1.Controls.Add(this.txtCentre);
            this.groupBox1.Controls.Add(this.txtSugarDiff);
            this.groupBox1.Controls.Add(this.txtRefNo);
            this.groupBox1.Controls.Add(this.txtRemark);
            this.groupBox1.Controls.Add(this.txtCounterNo);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.txtDocNo);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(4, 3);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(1142, 173);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Allow Abnormal";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(509, 129);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(130, 32);
            this.button1.TabIndex = 15;
            this.button1.Text = "&Disapprove";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(396, 129);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(96, 32);
            this.btnDelete.TabIndex = 14;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(477, 99);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(102, 19);
            this.label3.TabIndex = 42;
            this.label3.Text = "Approved By:";
            // 
            // txtAppName
            // 
            this.txtAppName.BackColor = System.Drawing.Color.White;
            this.txtAppName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtAppName.Enabled = false;
            this.txtAppName.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.txtAppName.Location = new System.Drawing.Point(651, 95);
            this.txtAppName.Name = "txtAppName";
            this.san_form1.Setrequiered(this.txtAppName, false);
            this.san_form1.Setserial(this.txtAppName, 0);
            this.txtAppName.Size = new System.Drawing.Size(197, 27);
            this.txtAppName.TabIndex = 9;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(754, 66);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(82, 19);
            this.label7.TabIndex = 39;
            this.label7.Text = "DateTime :";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(480, 66);
            this.label11.Name = "label11";
            this.san_form1.Setrequiered(this.label11, false);
            this.san_form1.Setserial(this.label11, 0);
            this.label11.Size = new System.Drawing.Size(54, 19);
            this.label11.TabIndex = 39;
            this.label11.Text = "Truck :";
            // 
            // lblSugarWeightLabel
            // 
            this.lblSugarWeightLabel.AutoSize = true;
            this.lblSugarWeightLabel.Location = new System.Drawing.Point(860, 99);
            this.lblSugarWeightLabel.Name = "lblSugarWeightLabel";
            this.san_form1.Setrequiered(this.lblSugarWeightLabel, false);
            this.san_form1.Setserial(this.lblSugarWeightLabel, 0);
            this.lblSugarWeightLabel.Size = new System.Drawing.Size(80, 19);
            this.lblSugarWeightLabel.TabIndex = 39;
            this.lblSugarWeightLabel.Text = "SugarDiff :";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(248, 66);
            this.label9.Name = "label9";
            this.san_form1.Setrequiered(this.label9, false);
            this.san_form1.Setserial(this.label9, 0);
            this.label9.Size = new System.Drawing.Size(66, 19);
            this.label9.TabIndex = 39;
            this.label9.Text = "Ref. No :";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(47, 99);
            this.label10.Name = "label10";
            this.san_form1.Setrequiered(this.label10, false);
            this.san_form1.Setserial(this.label10, 0);
            this.label10.Size = new System.Drawing.Size(69, 19);
            this.label10.TabIndex = 39;
            this.label10.Text = "Remark :";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(18, 66);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(98, 19);
            this.label8.TabIndex = 39;
            this.label8.Text = "Counter NO :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(4, 31);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(112, 19);
            this.label5.TabIndex = 39;
            this.label5.Text = "Document No :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(33, 31);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(0, 19);
            this.label4.TabIndex = 37;
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = global::CaneDevelopment.Properties.Resources.check;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(161, 129);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(13, 0, 13, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(105, 32);
            this.btnSave.TabIndex = 12;
            this.btnSave.Text = "&Approve";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Image = global::CaneDevelopment.Properties.Resources.refresh;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(283, 129);
            this.button3.Margin = new System.Windows.Forms.Padding(4);
            this.button3.Name = "button3";
            this.button3.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.button3, false);
            this.san_form1.Setserial(this.button3, 0);
            this.button3.Size = new System.Drawing.Size(96, 32);
            this.button3.TabIndex = 13;
            this.button3.Text = "Refresh";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // txtReason
            // 
            this.txtReason.BackColor = System.Drawing.Color.White;
            this.txtReason.Enabled = false;
            this.txtReason.Location = new System.Drawing.Point(806, 27);
            this.txtReason.MaxLength = 12;
            this.txtReason.Name = "txtReason";
            this.san_form1.Setrequiered(this.txtReason, false);
            this.san_form1.Setserial(this.txtReason, 0);
            this.txtReason.Size = new System.Drawing.Size(327, 27);
            this.txtReason.TabIndex = 2;
            // 
            // txtDateTime
            // 
            this.txtDateTime.BackColor = System.Drawing.Color.White;
            this.txtDateTime.Enabled = false;
            this.txtDateTime.Location = new System.Drawing.Point(845, 62);
            this.txtDateTime.MaxLength = 5;
            this.txtDateTime.Name = "txtDateTime";
            this.san_form1.Setrequiered(this.txtDateTime, false);
            this.san_form1.Setserial(this.txtDateTime, 0);
            this.txtDateTime.Size = new System.Drawing.Size(288, 27);
            this.txtDateTime.TabIndex = 6;
            // 
            // txtCentre
            // 
            this.txtCentre.BackColor = System.Drawing.Color.White;
            this.txtCentre.Enabled = false;
            this.txtCentre.Location = new System.Drawing.Point(539, 62);
            this.txtCentre.MaxLength = 5;
            this.txtCentre.Name = "txtCentre";
            this.san_form1.Setrequiered(this.txtCentre, false);
            this.san_form1.Setserial(this.txtCentre, 0);
            this.txtCentre.Size = new System.Drawing.Size(183, 27);
            this.txtCentre.TabIndex = 5;
            // 
            // txtSugarDiff
            // 
            this.txtSugarDiff.BackColor = System.Drawing.Color.White;
            this.txtSugarDiff.Location = new System.Drawing.Point(946, 95);
            this.txtSugarDiff.MaxLength = 5;
            this.txtSugarDiff.Name = "txtSugarDiff";
            this.san_form1.Setrequiered(this.txtSugarDiff, false);
            this.san_form1.Setserial(this.txtSugarDiff, 0);
            this.txtSugarDiff.Size = new System.Drawing.Size(82, 27);
            this.txtSugarDiff.TabIndex = 10;
            // 
            // txtRefNo
            // 
            this.txtRefNo.BackColor = System.Drawing.Color.White;
            this.txtRefNo.Enabled = false;
            this.txtRefNo.Location = new System.Drawing.Point(320, 62);
            this.txtRefNo.MaxLength = 5;
            this.txtRefNo.Name = "txtRefNo";
            this.san_form1.Setrequiered(this.txtRefNo, false);
            this.san_form1.Setserial(this.txtRefNo, 0);
            this.txtRefNo.Size = new System.Drawing.Size(139, 27);
            this.txtRefNo.TabIndex = 4;
            // 
            // txtRemark
            // 
            this.txtRemark.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtRemark.Location = new System.Drawing.Point(121, 95);
            this.txtRemark.MaxLength = 50;
            this.txtRemark.Name = "txtRemark";
            this.san_form1.Setrequiered(this.txtRemark, false);
            this.san_form1.Setserial(this.txtRemark, 0);
            this.txtRemark.Size = new System.Drawing.Size(338, 27);
            this.txtRemark.TabIndex = 7;
            this.txtRemark.Leave += new System.EventHandler(this.txtRemark_Leave);
            // 
            // txtCounterNo
            // 
            this.txtCounterNo.BackColor = System.Drawing.Color.White;
            this.txtCounterNo.Enabled = false;
            this.txtCounterNo.Location = new System.Drawing.Point(121, 62);
            this.txtCounterNo.MaxLength = 5;
            this.txtCounterNo.Name = "txtCounterNo";
            this.san_form1.Setrequiered(this.txtCounterNo, false);
            this.san_form1.Setserial(this.txtCounterNo, 0);
            this.txtCounterNo.Size = new System.Drawing.Size(123, 27);
            this.txtCounterNo.TabIndex = 3;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(734, 31);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(66, 19);
            this.label6.TabIndex = 8;
            this.label6.Text = "Reason :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(257, 31);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(57, 19);
            this.label2.TabIndex = 8;
            this.label2.Text = "Detail :";
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToAddRows = false;
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(4, 182);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gv_dispaly.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(1142, 370);
            this.gv_dispaly.TabIndex = 4;
            this.gv_dispaly.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.gv_dispaly_CellFormatting);
            this.gv_dispaly.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.gv_dispaly_UserDeletingRow);
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick_1);
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(100, 23);
            this.label1.TabIndex = 0;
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
            numberfields1.num_control = this.txtAppBy;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtSugarDiff;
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
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.tabControl1.Location = new System.Drawing.Point(12, 34);
            this.tabControl1.Name = "tabControl1";
            this.san_form1.Setrequiered(this.tabControl1, false);
            this.tabControl1.SelectedIndex = 0;
            this.san_form1.Setserial(this.tabControl1, 0);
            this.tabControl1.Size = new System.Drawing.Size(1315, 622);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.p_main);
            this.tabPage1.Location = new System.Drawing.Point(4, 24);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.san_form1.Setrequiered(this.tabPage1, false);
            this.san_form1.Setserial(this.tabPage1, 0);
            this.tabPage1.Size = new System.Drawing.Size(1307, 594);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "Abnormal Allow";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            this.tabPage2.Location = new System.Drawing.Point(4, 24);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.san_form1.Setrequiered(this.tabPage2, false);
            this.san_form1.Setserial(this.tabPage2, 0);
            this.tabPage2.Size = new System.Drawing.Size(1307, 594);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Allow Parameter";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // timer1
            // 
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Oth_Abnormal_Allow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1366, 745);
            this.Controls.Add(this.tabControl1);
            this.Name = "Oth_Abnormal_Allow";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Allow Abnormal Other";
            this.Load += new System.EventHandler(this.ParameterSetting_Load);
            this.Controls.SetChildIndex(this.tabControl1, 0);
            this.p_main.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView gv_dispaly;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private sql_san.san_form san_form1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtDetails;
        private System.Windows.Forms.TextBox txtDocNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtDateTime;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtAppBy;
        private System.Windows.Forms.TextBox txtAppName;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtRefNo;
        private System.Windows.Forms.TextBox txtCounterNo;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtCentre;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtReason;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label lblSugarWeightLabel;
        private System.Windows.Forms.TextBox txtSugarDiff;
    }
}