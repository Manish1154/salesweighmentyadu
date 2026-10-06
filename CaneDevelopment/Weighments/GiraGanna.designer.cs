namespace CaneDevelopment.Report
{
    partial class GiraGanna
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
            sql_san.numberfields numberfields3 = new sql_san.numberfields();
            sql_san.numberfields numberfields4 = new sql_san.numberfields();
            this.txtchallan = new System.Windows.Forms.TextBox();
            this.txtapplicationno = new System.Windows.Forms.TextBox();
            this.txtaddweight = new System.Windows.Forms.TextBox();
            this.txtapprovedbyCode = new System.Windows.Forms.TextBox();
            this.p_main = new System.Windows.Forms.Panel();
            this.GrpBoxEnquiry = new System.Windows.Forms.GroupBox();
            this.txtfinalWt = new System.Windows.Forms.TextBox();
            this.txtapprovedbyName = new System.Windows.Forms.TextBox();
            this.txtgrossweight = new System.Windows.Forms.TextBox();
            this.txttruck = new System.Windows.Forms.TextBox();
            this.lblapprovedby = new System.Windows.Forms.Label();
            this.lblapplication = new System.Windows.Forms.Label();
            this.lbltruck = new System.Windows.Forms.Label();
            this.lbladdweight = new System.Windows.Forms.Label();
            this.lblgrossweight = new System.Windows.Forms.Label();
            this.lblcentre = new System.Windows.Forms.Label();
            this.txtcentre = new System.Windows.Forms.TextBox();
            this.lblchallan = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnProcess = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.label2 = new System.Windows.Forms.Label();
            this.p_main.SuspendLayout();
            this.GrpBoxEnquiry.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtchallan
            // 
            this.txtchallan.Location = new System.Drawing.Point(109, 39);
            this.txtchallan.MaxLength = 9;
            this.txtchallan.Name = "txtchallan";
            this.san_form1.Setrequiered(this.txtchallan, false);
            this.san_form1.Setserial(this.txtchallan, 0);
            this.txtchallan.Size = new System.Drawing.Size(100, 23);
            this.txtchallan.TabIndex = 56;
            this.txtchallan.TextChanged += new System.EventHandler(this.txtchallan_TextChanged);
            this.txtchallan.Leave += new System.EventHandler(this.txtchallan_Leave);
            // 
            // txtapplicationno
            // 
            this.txtapplicationno.Location = new System.Drawing.Point(597, 76);
            this.txtapplicationno.MaxLength = 9;
            this.txtapplicationno.Name = "txtapplicationno";
            this.san_form1.Setrequiered(this.txtapplicationno, false);
            this.san_form1.Setserial(this.txtapplicationno, 0);
            this.txtapplicationno.Size = new System.Drawing.Size(141, 23);
            this.txtapplicationno.TabIndex = 73;
            // 
            // txtaddweight
            // 
            this.txtaddweight.Location = new System.Drawing.Point(273, 76);
            this.txtaddweight.MaxLength = 6;
            this.txtaddweight.Name = "txtaddweight";
            this.san_form1.Setrequiered(this.txtaddweight, false);
            this.san_form1.Setserial(this.txtaddweight, 0);
            this.txtaddweight.Size = new System.Drawing.Size(63, 23);
            this.txtaddweight.TabIndex = 71;
            this.txtaddweight.TextChanged += new System.EventHandler(this.txtaddweight_TextChanged);
            // 
            // txtapprovedbyCode
            // 
            this.txtapprovedbyCode.Location = new System.Drawing.Point(109, 112);
            this.txtapprovedbyCode.MaxLength = 6;
            this.txtapprovedbyCode.Name = "txtapprovedbyCode";
            this.san_form1.Setrequiered(this.txtapprovedbyCode, false);
            this.san_form1.Setserial(this.txtapprovedbyCode, 0);
            this.txtapprovedbyCode.Size = new System.Drawing.Size(59, 23);
            this.txtapprovedbyCode.TabIndex = 75;
            this.txtapprovedbyCode.TextChanged += new System.EventHandler(this.txtapprovedbyCode_TextChanged);
            this.txtapprovedbyCode.DoubleClick += new System.EventHandler(this.txtapprovedbyCode_DoubleClick);
            this.txtapprovedbyCode.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtapprovedbyCode_KeyDown);
            this.txtapprovedbyCode.Leave += new System.EventHandler(this.txtapprovedbyCode_Leave);
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Controls.Add(this.GrpBoxEnquiry);
            this.p_main.Controls.Add(this.label3);
            this.p_main.Location = new System.Drawing.Point(50, 71);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(780, 245);
            this.p_main.TabIndex = 8;
            // 
            // GrpBoxEnquiry
            // 
            this.GrpBoxEnquiry.BackColor = System.Drawing.SystemColors.Control;
            this.GrpBoxEnquiry.Controls.Add(this.label2);
            this.GrpBoxEnquiry.Controls.Add(this.txtfinalWt);
            this.GrpBoxEnquiry.Controls.Add(this.txtapprovedbyCode);
            this.GrpBoxEnquiry.Controls.Add(this.txtapprovedbyName);
            this.GrpBoxEnquiry.Controls.Add(this.txtapplicationno);
            this.GrpBoxEnquiry.Controls.Add(this.txtgrossweight);
            this.GrpBoxEnquiry.Controls.Add(this.txtaddweight);
            this.GrpBoxEnquiry.Controls.Add(this.txttruck);
            this.GrpBoxEnquiry.Controls.Add(this.lblapprovedby);
            this.GrpBoxEnquiry.Controls.Add(this.lblapplication);
            this.GrpBoxEnquiry.Controls.Add(this.lbltruck);
            this.GrpBoxEnquiry.Controls.Add(this.lbladdweight);
            this.GrpBoxEnquiry.Controls.Add(this.lblgrossweight);
            this.GrpBoxEnquiry.Controls.Add(this.lblcentre);
            this.GrpBoxEnquiry.Controls.Add(this.txtcentre);
            this.GrpBoxEnquiry.Controls.Add(this.txtchallan);
            this.GrpBoxEnquiry.Controls.Add(this.lblchallan);
            this.GrpBoxEnquiry.Controls.Add(this.btnExit);
            this.GrpBoxEnquiry.Controls.Add(this.btnProcess);
            this.GrpBoxEnquiry.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.GrpBoxEnquiry.Location = new System.Drawing.Point(3, 3);
            this.GrpBoxEnquiry.Name = "GrpBoxEnquiry";
            this.san_form1.Setrequiered(this.GrpBoxEnquiry, false);
            this.san_form1.Setserial(this.GrpBoxEnquiry, 0);
            this.GrpBoxEnquiry.Size = new System.Drawing.Size(774, 238);
            this.GrpBoxEnquiry.TabIndex = 0;
            this.GrpBoxEnquiry.TabStop = false;
            // 
            // txtfinalWt
            // 
            this.txtfinalWt.Enabled = false;
            this.txtfinalWt.Location = new System.Drawing.Point(424, 76);
            this.txtfinalWt.MaxLength = 6;
            this.txtfinalWt.Name = "txtfinalWt";
            this.san_form1.Setrequiered(this.txtfinalWt, false);
            this.san_form1.Setserial(this.txtfinalWt, 0);
            this.txtfinalWt.Size = new System.Drawing.Size(79, 23);
            this.txtfinalWt.TabIndex = 76;
            // 
            // txtapprovedbyName
            // 
            this.txtapprovedbyName.Enabled = false;
            this.txtapprovedbyName.Location = new System.Drawing.Point(174, 112);
            this.txtapprovedbyName.Name = "txtapprovedbyName";
            this.san_form1.Setrequiered(this.txtapprovedbyName, false);
            this.san_form1.Setserial(this.txtapprovedbyName, 0);
            this.txtapprovedbyName.Size = new System.Drawing.Size(194, 23);
            this.txtapprovedbyName.TabIndex = 74;
            // 
            // txtgrossweight
            // 
            this.txtgrossweight.Enabled = false;
            this.txtgrossweight.Location = new System.Drawing.Point(109, 76);
            this.txtgrossweight.Name = "txtgrossweight";
            this.san_form1.Setrequiered(this.txtgrossweight, false);
            this.san_form1.Setserial(this.txtgrossweight, 0);
            this.txtgrossweight.Size = new System.Drawing.Size(67, 23);
            this.txtgrossweight.TabIndex = 72;
            // 
            // txttruck
            // 
            this.txttruck.Enabled = false;
            this.txttruck.Location = new System.Drawing.Point(597, 39);
            this.txttruck.Name = "txttruck";
            this.san_form1.Setrequiered(this.txttruck, false);
            this.san_form1.Setserial(this.txttruck, 0);
            this.txttruck.Size = new System.Drawing.Size(141, 23);
            this.txttruck.TabIndex = 70;
            // 
            // lblapprovedby
            // 
            this.lblapprovedby.AutoSize = true;
            this.lblapprovedby.Location = new System.Drawing.Point(29, 116);
            this.lblapprovedby.Name = "lblapprovedby";
            this.san_form1.Setrequiered(this.lblapprovedby, false);
            this.san_form1.Setserial(this.lblapprovedby, 0);
            this.lblapprovedby.Size = new System.Drawing.Size(77, 15);
            this.lblapprovedby.TabIndex = 68;
            this.lblapprovedby.Text = "Approved By";
            // 
            // lblapplication
            // 
            this.lblapplication.AutoSize = true;
            this.lblapplication.Location = new System.Drawing.Point(507, 80);
            this.lblapplication.Name = "lblapplication";
            this.san_form1.Setrequiered(this.lblapplication, false);
            this.san_form1.Setserial(this.lblapplication, 0);
            this.lblapplication.Size = new System.Drawing.Size(87, 15);
            this.lblapplication.TabIndex = 67;
            this.lblapplication.Text = "Application No";
            // 
            // lbltruck
            // 
            this.lbltruck.AutoSize = true;
            this.lbltruck.Location = new System.Drawing.Point(559, 43);
            this.lbltruck.Name = "lbltruck";
            this.san_form1.Setrequiered(this.lbltruck, false);
            this.san_form1.Setserial(this.lbltruck, 0);
            this.lbltruck.Size = new System.Drawing.Size(35, 15);
            this.lbltruck.TabIndex = 66;
            this.lbltruck.Text = "Truck";
            // 
            // lbladdweight
            // 
            this.lbladdweight.AutoSize = true;
            this.lbladdweight.Location = new System.Drawing.Point(191, 80);
            this.lbladdweight.Name = "lbladdweight";
            this.san_form1.Setrequiered(this.lbladdweight, false);
            this.san_form1.Setserial(this.lbladdweight, 0);
            this.lbladdweight.Size = new System.Drawing.Size(78, 15);
            this.lbladdweight.TabIndex = 65;
            this.lbladdweight.Text = "Add  Weight ";
            // 
            // lblgrossweight
            // 
            this.lblgrossweight.AutoSize = true;
            this.lblgrossweight.Location = new System.Drawing.Point(24, 80);
            this.lblgrossweight.Name = "lblgrossweight";
            this.san_form1.Setrequiered(this.lblgrossweight, false);
            this.san_form1.Setserial(this.lblgrossweight, 0);
            this.lblgrossweight.Size = new System.Drawing.Size(83, 15);
            this.lblgrossweight.TabIndex = 64;
            this.lblgrossweight.Text = "Gross Weight ";
            // 
            // lblcentre
            // 
            this.lblcentre.AutoSize = true;
            this.lblcentre.Location = new System.Drawing.Point(262, 43);
            this.lblcentre.Name = "lblcentre";
            this.san_form1.Setrequiered(this.lblcentre, false);
            this.san_form1.Setserial(this.lblcentre, 0);
            this.lblcentre.Size = new System.Drawing.Size(48, 15);
            this.lblcentre.TabIndex = 63;
            this.lblcentre.Text = "Centre ";
            // 
            // txtcentre
            // 
            this.txtcentre.Enabled = false;
            this.txtcentre.Location = new System.Drawing.Point(316, 39);
            this.txtcentre.Name = "txtcentre";
            this.txtcentre.ReadOnly = true;
            this.san_form1.Setrequiered(this.txtcentre, false);
            this.san_form1.Setserial(this.txtcentre, 0);
            this.txtcentre.Size = new System.Drawing.Size(218, 23);
            this.txtcentre.TabIndex = 62;
            // 
            // lblchallan
            // 
            this.lblchallan.AutoSize = true;
            this.lblchallan.Location = new System.Drawing.Point(43, 43);
            this.lblchallan.Name = "lblchallan";
            this.san_form1.Setrequiered(this.lblchallan, false);
            this.san_form1.Setserial(this.lblchallan, 0);
            this.lblchallan.Size = new System.Drawing.Size(65, 15);
            this.lblchallan.TabIndex = 55;
            this.lblchallan.Text = "Challan No";
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.btnExit.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(368, 179);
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
            this.btnProcess.Location = new System.Drawing.Point(265, 179);
            this.btnProcess.Margin = new System.Windows.Forms.Padding(4);
            this.btnProcess.Name = "btnProcess";
            this.btnProcess.Padding = new System.Windows.Forms.Padding(10, 0, 10, 0);
            this.san_form1.Setrequiered(this.btnProcess, false);
            this.san_form1.Setserial(this.btnProcess, 0);
            this.btnProcess.Size = new System.Drawing.Size(96, 32);
            this.btnProcess.TabIndex = 5;
            this.btnProcess.Text = "&Sync.Wt";
            this.btnProcess.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProcess.UseVisualStyleBackColor = true;
            this.btnProcess.Click += new System.EventHandler(this.btnProcess_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 13F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.SystemColors.Control;
            this.label3.Location = new System.Drawing.Point(11, 6);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(0, 22);
            this.label3.TabIndex = 49;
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
            numberfields1.num_control = this.txtchallan;
            numberfields1.num_type = sql_san.san_form.numbertype.number;
            numberfields2.num_control = this.txtapplicationno;
            numberfields2.num_type = sql_san.san_form.numbertype.number;
            numberfields3.num_control = this.txtaddweight;
            numberfields3.num_type = sql_san.san_form.numbertype.weight;
            numberfields4.num_control = this.txtapprovedbyCode;
            numberfields4.num_type = sql_san.san_form.numbertype.number;
            this.san_form1.num_fields = new sql_san.numberfields[] {
        numberfields1,
        numberfields2,
        numberfields3,
        numberfields4};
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(341, 80);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(81, 15);
            this.label2.TabIndex = 77;
            this.label2.Text = "Final  Weight ";
            // 
            // GiraGanna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(894, 403);
            this.Controls.Add(this.p_main);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "GiraGanna";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Gira Ganna Report";
            this.Load += new System.EventHandler(this.PresssMudBookingReport_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.GrpBoxEnquiry.ResumeLayout(false);
            this.GrpBoxEnquiry.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox GrpBoxEnquiry;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnProcess;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.TextBox txtchallan;
        private System.Windows.Forms.Label lblchallan;
        private System.Windows.Forms.Label lblapplication;
        private System.Windows.Forms.Label lbltruck;
        private System.Windows.Forms.Label lbladdweight;
        private System.Windows.Forms.Label lblgrossweight;
        private System.Windows.Forms.Label lblcentre;
        private System.Windows.Forms.TextBox txtcentre;
        private System.Windows.Forms.TextBox txtapprovedbyCode;
        private System.Windows.Forms.TextBox txtapprovedbyName;
        private System.Windows.Forms.TextBox txtapplicationno;
        private System.Windows.Forms.TextBox txtgrossweight;
        private System.Windows.Forms.TextBox txtaddweight;
        private System.Windows.Forms.TextBox txttruck;
        private System.Windows.Forms.Label lblapprovedby;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.TextBox txtfinalWt;
        private System.Windows.Forms.Label label2;
    }
}