namespace CaneDevelopment.Weighments
{
    partial class RecieptCancel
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
            this.txtEntrChallanNo = new System.Windows.Forms.TextBox();
            this.p_main = new sql_san.information_panel();
            this.label2 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox10 = new System.Windows.Forms.GroupBox();
            this.dtpCDate = new System.Windows.Forms.MaskedTextBox();
            this.label57 = new System.Windows.Forms.Label();
            this.txtCShift = new System.Windows.Forms.TextBox();
            this.label58 = new System.Windows.Forms.Label();
            this.lblCGrossWt = new System.Windows.Forms.Label();
            this.txtGrassWeight = new System.Windows.Forms.TextBox();
            this.groupBox11 = new System.Windows.Forms.GroupBox();
            this.label60 = new System.Windows.Forms.Label();
            this.ArrivalTime = new System.Windows.Forms.MaskedTextBox();
            this.label61 = new System.Windows.Forms.Label();
            this.dtpArrivalDate = new System.Windows.Forms.MaskedTextBox();
            this.txtDriverName = new System.Windows.Forms.TextBox();
            this.label62 = new System.Windows.Forms.Label();
            this.label63 = new System.Windows.Forms.Label();
            this.txtCaneType = new System.Windows.Forms.ComboBox();
            this.txtBillano = new System.Windows.Forms.TextBox();
            this.txtCenterClerkName = new System.Windows.Forms.TextBox();
            this.txtCenterClerkCode = new System.Windows.Forms.TextBox();
            this.label64 = new System.Windows.Forms.Label();
            this.txtBorderCode = new System.Windows.Forms.TextBox();
            this.label65 = new System.Windows.Forms.Label();
            this.dtpDTime = new System.Windows.Forms.MaskedTextBox();
            this.label66 = new System.Windows.Forms.Label();
            this.dtpCDDate = new System.Windows.Forms.MaskedTextBox();
            this.label67 = new System.Windows.Forms.Label();
            this.txtLoaderName = new System.Windows.Forms.TextBox();
            this.txtLoaderCode = new System.Windows.Forms.TextBox();
            this.label68 = new System.Windows.Forms.Label();
            this.txtTransportName = new System.Windows.Forms.TextBox();
            this.txtTransCode = new System.Windows.Forms.TextBox();
            this.label69 = new System.Windows.Forms.Label();
            this.label70 = new System.Windows.Forms.Label();
            this.txtCCenterName = new System.Windows.Forms.TextBox();
            this.txtCCenterCode = new System.Windows.Forms.TextBox();
            this.label71 = new System.Windows.Forms.Label();
            this.txtTruckNo = new System.Windows.Forms.TextBox();
            this.label72 = new System.Windows.Forms.Label();
            this.txtChallanNo = new System.Windows.Forms.TextBox();
            this.label73 = new System.Windows.Forms.Label();
            this.txtJoonaWeight = new System.Windows.Forms.TextBox();
            this.lblCNetWt = new System.Windows.Forms.Label();
            this.txtNetWeight = new System.Windows.Forms.TextBox();
            this.lblCJoonWt = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.panel2.SuspendLayout();
            this.groupBox10.SuspendLayout();
            this.groupBox11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtEntrChallanNo
            // 
            this.txtEntrChallanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEntrChallanNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtEntrChallanNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtEntrChallanNo.Location = new System.Drawing.Point(210, 38);
            this.txtEntrChallanNo.Name = "txtEntrChallanNo";
            this.san_form1.Setrequiered(this.txtEntrChallanNo, false);
            this.san_form1.Setserial(this.txtEntrChallanNo, 0);
            this.txtEntrChallanNo.Size = new System.Drawing.Size(136, 23);
            this.txtEntrChallanNo.TabIndex = 7;
            // 
            // p_main
            // 
            this.p_main.AutoScroll = true;
            this.p_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_main.Controls.Add(this.txtEntrChallanNo);
            this.p_main.Controls.Add(this.label2);
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Controls.Add(this.button1);
            this.p_main.Controls.Add(this.btnCancel);
            this.p_main.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.p_main.head_background = System.Drawing.Color.Black;
            this.p_main.head_font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_forecolor = System.Drawing.Color.White;
            this.p_main.head_height = 30;
            this.p_main.head_in_centre = false;
            this.p_main.head_text = "Reciept Weghment Cancel ";
            this.p_main.Location = new System.Drawing.Point(119, 34);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(603, 492);
            this.p_main.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(132, 42);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(72, 15);
            this.label2.TabIndex = 8;
            this.label2.Text = "Chalan No. :";
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.Transparent;
            this.panel2.Controls.Add(this.groupBox10);
            this.panel2.Controls.Add(this.lblCGrossWt);
            this.panel2.Controls.Add(this.txtGrassWeight);
            this.panel2.Controls.Add(this.groupBox11);
            this.panel2.Controls.Add(this.txtJoonaWeight);
            this.panel2.Controls.Add(this.lblCNetWt);
            this.panel2.Controls.Add(this.txtNetWeight);
            this.panel2.Controls.Add(this.lblCJoonWt);
            this.panel2.Enabled = false;
            this.panel2.Location = new System.Drawing.Point(18, 67);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(565, 350);
            this.panel2.TabIndex = 3;
            // 
            // groupBox10
            // 
            this.groupBox10.Controls.Add(this.dtpCDate);
            this.groupBox10.Controls.Add(this.label57);
            this.groupBox10.Controls.Add(this.txtCShift);
            this.groupBox10.Controls.Add(this.label58);
            this.groupBox10.Enabled = false;
            this.groupBox10.Location = new System.Drawing.Point(8, 8);
            this.groupBox10.Name = "groupBox10";
            this.san_form1.Setrequiered(this.groupBox10, false);
            this.san_form1.Setserial(this.groupBox10, 0);
            this.groupBox10.Size = new System.Drawing.Size(545, 52);
            this.groupBox10.TabIndex = 0;
            this.groupBox10.TabStop = false;
            // 
            // dtpCDate
            // 
            this.dtpCDate.BackColor = System.Drawing.Color.White;
            this.dtpCDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpCDate.Enabled = false;
            this.dtpCDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCDate.Location = new System.Drawing.Point(332, 17);
            this.dtpCDate.Mask = "00/00/0000";
            this.dtpCDate.Name = "dtpCDate";
            this.san_form1.Setrequiered(this.dtpCDate, false);
            this.san_form1.Setserial(this.dtpCDate, 0);
            this.dtpCDate.Size = new System.Drawing.Size(82, 23);
            this.dtpCDate.TabIndex = 2;
            this.dtpCDate.ValidatingType = typeof(System.DateTime);
            // 
            // label57
            // 
            this.label57.AutoSize = true;
            this.label57.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label57.Location = new System.Drawing.Point(254, 21);
            this.label57.Name = "label57";
            this.san_form1.Setrequiered(this.label57, false);
            this.san_form1.Setserial(this.label57, 0);
            this.label57.Size = new System.Drawing.Size(72, 15);
            this.label57.TabIndex = 7;
            this.label57.Text = "Token Date:";
            // 
            // txtCShift
            // 
            this.txtCShift.BackColor = System.Drawing.Color.White;
            this.txtCShift.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCShift.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCShift.Enabled = false;
            this.txtCShift.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCShift.Location = new System.Drawing.Point(165, 17);
            this.txtCShift.Name = "txtCShift";
            this.san_form1.Setrequiered(this.txtCShift, false);
            this.san_form1.Setserial(this.txtCShift, 0);
            this.txtCShift.Size = new System.Drawing.Size(62, 23);
            this.txtCShift.TabIndex = 1;
            // 
            // label58
            // 
            this.label58.AutoSize = true;
            this.label58.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label58.Location = new System.Drawing.Point(109, 21);
            this.label58.Name = "label58";
            this.san_form1.Setrequiered(this.label58, false);
            this.san_form1.Setserial(this.label58, 0);
            this.label58.Size = new System.Drawing.Size(35, 15);
            this.label58.TabIndex = 6;
            this.label58.Text = "Shift:";
            // 
            // lblCGrossWt
            // 
            this.lblCGrossWt.AutoSize = true;
            this.lblCGrossWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCGrossWt.Location = new System.Drawing.Point(18, 294);
            this.lblCGrossWt.Name = "lblCGrossWt";
            this.san_form1.Setrequiered(this.lblCGrossWt, false);
            this.san_form1.Setserial(this.lblCGrossWt, 0);
            this.lblCGrossWt.Size = new System.Drawing.Size(84, 15);
            this.lblCGrossWt.TabIndex = 38;
            this.lblCGrossWt.Text = "Gross Weight:";
            this.lblCGrossWt.Visible = false;
            // 
            // txtGrassWeight
            // 
            this.txtGrassWeight.BackColor = System.Drawing.Color.White;
            this.txtGrassWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGrassWeight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtGrassWeight.Enabled = false;
            this.txtGrassWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtGrassWeight.Location = new System.Drawing.Point(111, 290);
            this.txtGrassWeight.Name = "txtGrassWeight";
            this.san_form1.Setrequiered(this.txtGrassWeight, false);
            this.san_form1.Setserial(this.txtGrassWeight, 0);
            this.txtGrassWeight.Size = new System.Drawing.Size(122, 23);
            this.txtGrassWeight.TabIndex = 10;
            this.txtGrassWeight.Text = "0.00";
            this.txtGrassWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtGrassWeight.Visible = false;
            // 
            // groupBox11
            // 
            this.groupBox11.Controls.Add(this.label60);
            this.groupBox11.Controls.Add(this.ArrivalTime);
            this.groupBox11.Controls.Add(this.label61);
            this.groupBox11.Controls.Add(this.dtpArrivalDate);
            this.groupBox11.Controls.Add(this.txtDriverName);
            this.groupBox11.Controls.Add(this.label62);
            this.groupBox11.Controls.Add(this.label63);
            this.groupBox11.Controls.Add(this.txtCaneType);
            this.groupBox11.Controls.Add(this.txtBillano);
            this.groupBox11.Controls.Add(this.txtCenterClerkName);
            this.groupBox11.Controls.Add(this.txtCenterClerkCode);
            this.groupBox11.Controls.Add(this.label64);
            this.groupBox11.Controls.Add(this.txtBorderCode);
            this.groupBox11.Controls.Add(this.label65);
            this.groupBox11.Controls.Add(this.dtpDTime);
            this.groupBox11.Controls.Add(this.label66);
            this.groupBox11.Controls.Add(this.dtpCDDate);
            this.groupBox11.Controls.Add(this.label67);
            this.groupBox11.Controls.Add(this.txtLoaderName);
            this.groupBox11.Controls.Add(this.txtLoaderCode);
            this.groupBox11.Controls.Add(this.label68);
            this.groupBox11.Controls.Add(this.txtTransportName);
            this.groupBox11.Controls.Add(this.txtTransCode);
            this.groupBox11.Controls.Add(this.label69);
            this.groupBox11.Controls.Add(this.label70);
            this.groupBox11.Controls.Add(this.txtCCenterName);
            this.groupBox11.Controls.Add(this.txtCCenterCode);
            this.groupBox11.Controls.Add(this.label71);
            this.groupBox11.Controls.Add(this.txtTruckNo);
            this.groupBox11.Controls.Add(this.label72);
            this.groupBox11.Controls.Add(this.txtChallanNo);
            this.groupBox11.Controls.Add(this.label73);
            this.groupBox11.Location = new System.Drawing.Point(7, 56);
            this.groupBox11.Name = "groupBox11";
            this.san_form1.Setrequiered(this.groupBox11, false);
            this.san_form1.Setserial(this.groupBox11, 0);
            this.groupBox11.Size = new System.Drawing.Size(545, 231);
            this.groupBox11.TabIndex = 0;
            this.groupBox11.TabStop = false;
            // 
            // label60
            // 
            this.label60.AutoSize = true;
            this.label60.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label60.Location = new System.Drawing.Point(277, 206);
            this.label60.Name = "label60";
            this.san_form1.Setrequiered(this.label60, false);
            this.san_form1.Setserial(this.label60, 0);
            this.label60.Size = new System.Drawing.Size(76, 15);
            this.label60.TabIndex = 34;
            this.label60.Text = "Arrival Date:";
            // 
            // ArrivalTime
            // 
            this.ArrivalTime.BackColor = System.Drawing.Color.White;
            this.ArrivalTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.ArrivalTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ArrivalTime.Location = new System.Drawing.Point(495, 202);
            this.ArrivalTime.Mask = "90:00";
            this.ArrivalTime.Name = "ArrivalTime";
            this.san_form1.Setrequiered(this.ArrivalTime, false);
            this.san_form1.Setserial(this.ArrivalTime, 0);
            this.ArrivalTime.Size = new System.Drawing.Size(38, 23);
            this.ArrivalTime.TabIndex = 33;
            this.ArrivalTime.ValidatingType = typeof(System.DateTime);
            // 
            // label61
            // 
            this.label61.AutoSize = true;
            this.label61.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label61.Location = new System.Drawing.Point(451, 206);
            this.label61.Name = "label61";
            this.san_form1.Setrequiered(this.label61, false);
            this.san_form1.Setserial(this.label61, 0);
            this.label61.Size = new System.Drawing.Size(38, 15);
            this.label61.TabIndex = 31;
            this.label61.Text = "Time:";
            // 
            // dtpArrivalDate
            // 
            this.dtpArrivalDate.BackColor = System.Drawing.Color.White;
            this.dtpArrivalDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpArrivalDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpArrivalDate.Location = new System.Drawing.Point(360, 202);
            this.dtpArrivalDate.Mask = "00/00/0000";
            this.dtpArrivalDate.Name = "dtpArrivalDate";
            this.san_form1.Setrequiered(this.dtpArrivalDate, false);
            this.san_form1.Setserial(this.dtpArrivalDate, 0);
            this.dtpArrivalDate.Size = new System.Drawing.Size(70, 23);
            this.dtpArrivalDate.TabIndex = 32;
            this.dtpArrivalDate.ValidatingType = typeof(System.DateTime);
            // 
            // txtDriverName
            // 
            this.txtDriverName.BackColor = System.Drawing.Color.White;
            this.txtDriverName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDriverName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtDriverName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDriverName.Location = new System.Drawing.Point(108, 143);
            this.txtDriverName.MaxLength = 50;
            this.txtDriverName.Name = "txtDriverName";
            this.san_form1.Setrequiered(this.txtDriverName, false);
            this.san_form1.Setserial(this.txtDriverName, 0);
            this.txtDriverName.Size = new System.Drawing.Size(424, 23);
            this.txtDriverName.TabIndex = 6;
            // 
            // label62
            // 
            this.label62.AutoSize = true;
            this.label62.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label62.Location = new System.Drawing.Point(13, 147);
            this.label62.Name = "label62";
            this.san_form1.Setrequiered(this.label62, false);
            this.san_form1.Setserial(this.label62, 0);
            this.label62.Size = new System.Drawing.Size(84, 15);
            this.label62.TabIndex = 30;
            this.label62.Text = "Driver Name :";
            // 
            // label63
            // 
            this.label63.AutoSize = true;
            this.label63.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label63.Location = new System.Drawing.Point(17, 69);
            this.label63.Name = "label63";
            this.san_form1.Setrequiered(this.label63, false);
            this.san_form1.Setserial(this.label63, 0);
            this.label63.Size = new System.Drawing.Size(80, 15);
            this.label63.TabIndex = 28;
            this.label63.Text = "Center Clerk:";
            // 
            // txtCaneType
            // 
            this.txtCaneType.BackColor = System.Drawing.Color.White;
            this.txtCaneType.Enabled = false;
            this.txtCaneType.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCaneType.FormattingEnabled = true;
            this.txtCaneType.Items.AddRange(new object[] {
            "Early",
            "General\t",
            "Rejected"});
            this.txtCaneType.Location = new System.Drawing.Point(108, 170);
            this.txtCaneType.Name = "txtCaneType";
            this.san_form1.Setrequiered(this.txtCaneType, false);
            this.san_form1.Setserial(this.txtCaneType, 0);
            this.txtCaneType.Size = new System.Drawing.Size(122, 26);
            this.txtCaneType.TabIndex = 7;
            // 
            // txtBillano
            // 
            this.txtBillano.BackColor = System.Drawing.Color.White;
            this.txtBillano.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBillano.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBillano.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBillano.Location = new System.Drawing.Point(292, 172);
            this.txtBillano.MaxLength = 10;
            this.txtBillano.Name = "txtBillano";
            this.san_form1.Setrequiered(this.txtBillano, false);
            this.san_form1.Setserial(this.txtBillano, 0);
            this.txtBillano.Size = new System.Drawing.Size(76, 23);
            this.txtBillano.TabIndex = 8;
            // 
            // txtCenterClerkName
            // 
            this.txtCenterClerkName.BackColor = System.Drawing.Color.White;
            this.txtCenterClerkName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterClerkName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCenterClerkName.Enabled = false;
            this.txtCenterClerkName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCenterClerkName.Location = new System.Drawing.Point(198, 65);
            this.txtCenterClerkName.Name = "txtCenterClerkName";
            this.san_form1.Setrequiered(this.txtCenterClerkName, false);
            this.san_form1.Setserial(this.txtCenterClerkName, 0);
            this.txtCenterClerkName.Size = new System.Drawing.Size(334, 23);
            this.txtCenterClerkName.TabIndex = 27;
            // 
            // txtCenterClerkCode
            // 
            this.txtCenterClerkCode.BackColor = System.Drawing.Color.White;
            this.txtCenterClerkCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterClerkCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCenterClerkCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCenterClerkCode.Location = new System.Drawing.Point(108, 65);
            this.txtCenterClerkCode.MaxLength = 6;
            this.txtCenterClerkCode.Name = "txtCenterClerkCode";
            this.san_form1.Setrequiered(this.txtCenterClerkCode, false);
            this.san_form1.Setserial(this.txtCenterClerkCode, 0);
            this.txtCenterClerkCode.Size = new System.Drawing.Size(82, 23);
            this.txtCenterClerkCode.TabIndex = 3;
            // 
            // label64
            // 
            this.label64.AutoSize = true;
            this.label64.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label64.Location = new System.Drawing.Point(236, 176);
            this.label64.Name = "label64";
            this.san_form1.Setrequiered(this.label64, false);
            this.san_form1.Setserial(this.label64, 0);
            this.label64.Size = new System.Drawing.Size(52, 15);
            this.label64.TabIndex = 24;
            this.label64.Text = "Billa No:";
            // 
            // txtBorderCode
            // 
            this.txtBorderCode.BackColor = System.Drawing.Color.White;
            this.txtBorderCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBorderCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtBorderCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtBorderCode.Location = new System.Drawing.Point(457, 172);
            this.txtBorderCode.MaxLength = 10;
            this.txtBorderCode.Name = "txtBorderCode";
            this.san_form1.Setrequiered(this.txtBorderCode, false);
            this.san_form1.Setserial(this.txtBorderCode, 0);
            this.txtBorderCode.Size = new System.Drawing.Size(76, 23);
            this.txtBorderCode.TabIndex = 9;
            this.txtBorderCode.Visible = false;
            // 
            // label65
            // 
            this.label65.AutoSize = true;
            this.label65.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label65.Location = new System.Drawing.Point(372, 176);
            this.label65.Name = "label65";
            this.san_form1.Setrequiered(this.label65, false);
            this.san_form1.Setserial(this.label65, 0);
            this.label65.Size = new System.Drawing.Size(80, 15);
            this.label65.TabIndex = 22;
            this.label65.Text = "Border Code:";
            this.label65.Visible = false;
            // 
            // dtpDTime
            // 
            this.dtpDTime.BackColor = System.Drawing.Color.White;
            this.dtpDTime.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpDTime.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDTime.Location = new System.Drawing.Point(231, 202);
            this.dtpDTime.Mask = "90:00";
            this.dtpDTime.Name = "dtpDTime";
            this.san_form1.Setrequiered(this.dtpDTime, false);
            this.san_form1.Setserial(this.dtpDTime, 0);
            this.dtpDTime.Size = new System.Drawing.Size(35, 23);
            this.dtpDTime.TabIndex = 11;
            this.dtpDTime.ValidatingType = typeof(System.DateTime);
            // 
            // label66
            // 
            this.label66.AutoSize = true;
            this.label66.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label66.Location = new System.Drawing.Point(187, 206);
            this.label66.Name = "label66";
            this.san_form1.Setrequiered(this.label66, false);
            this.san_form1.Setserial(this.label66, 0);
            this.label66.Size = new System.Drawing.Size(38, 15);
            this.label66.TabIndex = 10;
            this.label66.Text = "Time:";
            // 
            // dtpCDDate
            // 
            this.dtpCDDate.BackColor = System.Drawing.Color.White;
            this.dtpCDDate.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dtpCDDate.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpCDDate.Location = new System.Drawing.Point(108, 202);
            this.dtpCDDate.Mask = "00/00/0000";
            this.dtpCDDate.Name = "dtpCDDate";
            this.san_form1.Setrequiered(this.dtpCDDate, false);
            this.san_form1.Setserial(this.dtpCDDate, 0);
            this.dtpCDDate.Size = new System.Drawing.Size(70, 23);
            this.dtpCDDate.TabIndex = 10;
            this.dtpCDDate.ValidatingType = typeof(System.DateTime);
            // 
            // label67
            // 
            this.label67.AutoSize = true;
            this.label67.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label67.Location = new System.Drawing.Point(11, 206);
            this.label67.Name = "label67";
            this.san_form1.Setrequiered(this.label67, false);
            this.san_form1.Setserial(this.label67, 0);
            this.label67.Size = new System.Drawing.Size(86, 15);
            this.label67.TabIndex = 15;
            this.label67.Text = "Dispatch Date:";
            // 
            // txtLoaderName
            // 
            this.txtLoaderName.BackColor = System.Drawing.Color.White;
            this.txtLoaderName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoaderName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtLoaderName.Enabled = false;
            this.txtLoaderName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoaderName.Location = new System.Drawing.Point(198, 117);
            this.txtLoaderName.Name = "txtLoaderName";
            this.san_form1.Setrequiered(this.txtLoaderName, false);
            this.san_form1.Setserial(this.txtLoaderName, 0);
            this.txtLoaderName.Size = new System.Drawing.Size(334, 23);
            this.txtLoaderName.TabIndex = 13;
            // 
            // txtLoaderCode
            // 
            this.txtLoaderCode.BackColor = System.Drawing.Color.White;
            this.txtLoaderCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLoaderCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtLoaderCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLoaderCode.Location = new System.Drawing.Point(108, 117);
            this.txtLoaderCode.MaxLength = 6;
            this.txtLoaderCode.Name = "txtLoaderCode";
            this.san_form1.Setrequiered(this.txtLoaderCode, false);
            this.san_form1.Setserial(this.txtLoaderCode, 0);
            this.txtLoaderCode.Size = new System.Drawing.Size(82, 23);
            this.txtLoaderCode.TabIndex = 5;
            // 
            // label68
            // 
            this.label68.AutoSize = true;
            this.label68.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label68.Location = new System.Drawing.Point(13, 121);
            this.label68.Name = "label68";
            this.san_form1.Setrequiered(this.label68, false);
            this.san_form1.Setserial(this.label68, 0);
            this.label68.Size = new System.Drawing.Size(84, 15);
            this.label68.TabIndex = 11;
            this.label68.Text = "Loader Cont. :";
            // 
            // txtTransportName
            // 
            this.txtTransportName.BackColor = System.Drawing.Color.White;
            this.txtTransportName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransportName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTransportName.Enabled = false;
            this.txtTransportName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransportName.Location = new System.Drawing.Point(198, 91);
            this.txtTransportName.Name = "txtTransportName";
            this.san_form1.Setrequiered(this.txtTransportName, false);
            this.san_form1.Setserial(this.txtTransportName, 0);
            this.txtTransportName.Size = new System.Drawing.Size(334, 23);
            this.txtTransportName.TabIndex = 9;
            // 
            // txtTransCode
            // 
            this.txtTransCode.BackColor = System.Drawing.Color.White;
            this.txtTransCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTransCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTransCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTransCode.Location = new System.Drawing.Point(108, 91);
            this.txtTransCode.MaxLength = 6;
            this.txtTransCode.Name = "txtTransCode";
            this.san_form1.Setrequiered(this.txtTransCode, false);
            this.san_form1.Setserial(this.txtTransCode, 0);
            this.txtTransCode.Size = new System.Drawing.Size(82, 23);
            this.txtTransCode.TabIndex = 4;
            // 
            // label69
            // 
            this.label69.AutoSize = true;
            this.label69.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label69.Location = new System.Drawing.Point(3, 95);
            this.label69.Name = "label69";
            this.san_form1.Setrequiered(this.label69, false);
            this.san_form1.Setserial(this.label69, 0);
            this.label69.Size = new System.Drawing.Size(94, 15);
            this.label69.TabIndex = 7;
            this.label69.Text = "Transport Code:";
            // 
            // label70
            // 
            this.label70.AutoSize = true;
            this.label70.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label70.Location = new System.Drawing.Point(30, 176);
            this.label70.Name = "label70";
            this.san_form1.Setrequiered(this.label70, false);
            this.san_form1.Setserial(this.label70, 0);
            this.label70.Size = new System.Drawing.Size(67, 15);
            this.label70.TabIndex = 13;
            this.label70.Text = "Cane Type:";
            // 
            // txtCCenterName
            // 
            this.txtCCenterName.BackColor = System.Drawing.Color.White;
            this.txtCCenterName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCCenterName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCCenterName.Enabled = false;
            this.txtCCenterName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCCenterName.Location = new System.Drawing.Point(198, 38);
            this.txtCCenterName.Name = "txtCCenterName";
            this.san_form1.Setrequiered(this.txtCCenterName, false);
            this.san_form1.Setserial(this.txtCCenterName, 0);
            this.txtCCenterName.Size = new System.Drawing.Size(334, 23);
            this.txtCCenterName.TabIndex = 5;
            // 
            // txtCCenterCode
            // 
            this.txtCCenterCode.BackColor = System.Drawing.Color.White;
            this.txtCCenterCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCCenterCode.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCCenterCode.Enabled = false;
            this.txtCCenterCode.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCCenterCode.Location = new System.Drawing.Point(108, 38);
            this.txtCCenterCode.Name = "txtCCenterCode";
            this.san_form1.Setrequiered(this.txtCCenterCode, false);
            this.san_form1.Setserial(this.txtCCenterCode, 0);
            this.txtCCenterCode.Size = new System.Drawing.Size(82, 23);
            this.txtCCenterCode.TabIndex = 2;
            // 
            // label71
            // 
            this.label71.AutoSize = true;
            this.label71.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label71.Location = new System.Drawing.Point(17, 42);
            this.label71.Name = "label71";
            this.san_form1.Setrequiered(this.label71, false);
            this.san_form1.Setserial(this.label71, 0);
            this.label71.Size = new System.Drawing.Size(80, 15);
            this.label71.TabIndex = 3;
            this.label71.Text = "Center Code:";
            // 
            // txtTruckNo
            // 
            this.txtTruckNo.BackColor = System.Drawing.Color.White;
            this.txtTruckNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtTruckNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtTruckNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTruckNo.Location = new System.Drawing.Point(393, 11);
            this.txtTruckNo.MaxLength = 15;
            this.txtTruckNo.Name = "txtTruckNo";
            this.san_form1.Setrequiered(this.txtTruckNo, false);
            this.san_form1.Setserial(this.txtTruckNo, 0);
            this.txtTruckNo.Size = new System.Drawing.Size(139, 23);
            this.txtTruckNo.TabIndex = 1;
            // 
            // label72
            // 
            this.label72.AutoSize = true;
            this.label72.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label72.Location = new System.Drawing.Point(322, 15);
            this.label72.Name = "label72";
            this.san_form1.Setrequiered(this.label72, false);
            this.san_form1.Setserial(this.label72, 0);
            this.label72.Size = new System.Drawing.Size(58, 15);
            this.label72.TabIndex = 8;
            this.label72.Text = "Truck No:";
            // 
            // txtChallanNo
            // 
            this.txtChallanNo.BackColor = System.Drawing.Color.White;
            this.txtChallanNo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtChallanNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtChallanNo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtChallanNo.Location = new System.Drawing.Point(108, 11);
            this.txtChallanNo.MaxLength = 10;
            this.txtChallanNo.Name = "txtChallanNo";
            this.san_form1.Setrequiered(this.txtChallanNo, false);
            this.san_form1.Setserial(this.txtChallanNo, 0);
            this.txtChallanNo.Size = new System.Drawing.Size(82, 23);
            this.txtChallanNo.TabIndex = 0;
            // 
            // label73
            // 
            this.label73.AutoSize = true;
            this.label73.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label73.Location = new System.Drawing.Point(28, 15);
            this.label73.Name = "label73";
            this.san_form1.Setrequiered(this.label73, false);
            this.san_form1.Setserial(this.label73, 0);
            this.label73.Size = new System.Drawing.Size(69, 15);
            this.label73.TabIndex = 0;
            this.label73.Text = "Challan No:";
            // 
            // txtJoonaWeight
            // 
            this.txtJoonaWeight.BackColor = System.Drawing.Color.White;
            this.txtJoonaWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtJoonaWeight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtJoonaWeight.Enabled = false;
            this.txtJoonaWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtJoonaWeight.Location = new System.Drawing.Point(337, 290);
            this.txtJoonaWeight.Name = "txtJoonaWeight";
            this.san_form1.Setrequiered(this.txtJoonaWeight, false);
            this.san_form1.Setserial(this.txtJoonaWeight, 0);
            this.txtJoonaWeight.Size = new System.Drawing.Size(122, 23);
            this.txtJoonaWeight.TabIndex = 11;
            this.txtJoonaWeight.Text = "0.00";
            this.txtJoonaWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtJoonaWeight.Visible = false;
            // 
            // lblCNetWt
            // 
            this.lblCNetWt.AutoSize = true;
            this.lblCNetWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCNetWt.Location = new System.Drawing.Point(26, 323);
            this.lblCNetWt.Name = "lblCNetWt";
            this.san_form1.Setrequiered(this.lblCNetWt, false);
            this.san_form1.Setserial(this.lblCNetWt, 0);
            this.lblCNetWt.Size = new System.Drawing.Size(75, 15);
            this.lblCNetWt.TabIndex = 19;
            this.lblCNetWt.Text = "Net Weight:";
            this.lblCNetWt.Visible = false;
            // 
            // txtNetWeight
            // 
            this.txtNetWeight.BackColor = System.Drawing.Color.White;
            this.txtNetWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtNetWeight.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtNetWeight.Enabled = false;
            this.txtNetWeight.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNetWeight.Location = new System.Drawing.Point(110, 319);
            this.txtNetWeight.Name = "txtNetWeight";
            this.san_form1.Setrequiered(this.txtNetWeight, false);
            this.san_form1.Setserial(this.txtNetWeight, 0);
            this.txtNetWeight.Size = new System.Drawing.Size(122, 23);
            this.txtNetWeight.TabIndex = 12;
            this.txtNetWeight.Text = "0.00";
            this.txtNetWeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtNetWeight.Visible = false;
            // 
            // lblCJoonWt
            // 
            this.lblCJoonWt.AutoSize = true;
            this.lblCJoonWt.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCJoonWt.Location = new System.Drawing.Point(243, 295);
            this.lblCJoonWt.Name = "lblCJoonWt";
            this.san_form1.Setrequiered(this.lblCJoonWt, false);
            this.san_form1.Setserial(this.lblCJoonWt, 0);
            this.lblCJoonWt.Size = new System.Drawing.Size(85, 15);
            this.lblCJoonWt.TabIndex = 15;
            this.lblCJoonWt.Text = "Joona Weight:";
            this.lblCJoonWt.Visible = false;
            // 
            // button1
            // 
            this.button1.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(276, 425);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(12, 0, 1, 0);
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(116, 44);
            this.button1.TabIndex = 2;
            this.button1.Text = "EXIT";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnCancel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCancel.Location = new System.Drawing.Point(137, 425);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Padding = new System.Windows.Forms.Padding(12, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnCancel, false);
            this.san_form1.Setserial(this.btnCancel, 0);
            this.btnCancel.Size = new System.Drawing.Size(116, 44);
            this.btnCancel.TabIndex = 1;
            this.btnCancel.Text = "Token Cancel";
            this.btnCancel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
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
            numberfields1.num_control = this.txtEntrChallanNo;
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
            // errorProvider1
            // 
            this.errorProvider1.ContainerControl = this;
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // RecieptCancel
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(918, 746);
            this.Controls.Add(this.p_main);
            this.Name = "RecieptCancel";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "Reciept Cancel";
            this.Load += new System.EventHandler(this.RecieptCancel_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.groupBox10.ResumeLayout(false);
            this.groupBox10.PerformLayout();
            this.groupBox11.ResumeLayout(false);
            this.groupBox11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private sql_san.information_panel p_main;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnCancel;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.TextBox txtEntrChallanNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox10;
        private System.Windows.Forms.MaskedTextBox dtpCDate;
        private System.Windows.Forms.Label label57;
        private System.Windows.Forms.TextBox txtCShift;
        private System.Windows.Forms.Label label58;
        private System.Windows.Forms.Label lblCGrossWt;
        private System.Windows.Forms.TextBox txtGrassWeight;
        private System.Windows.Forms.GroupBox groupBox11;
        private System.Windows.Forms.Label label60;
        private System.Windows.Forms.MaskedTextBox ArrivalTime;
        private System.Windows.Forms.Label label61;
        private System.Windows.Forms.MaskedTextBox dtpArrivalDate;
        private System.Windows.Forms.TextBox txtDriverName;
        private System.Windows.Forms.Label label62;
        private System.Windows.Forms.Label label63;
        private System.Windows.Forms.ComboBox txtCaneType;
        private System.Windows.Forms.TextBox txtBillano;
        private System.Windows.Forms.TextBox txtCenterClerkName;
        private System.Windows.Forms.TextBox txtCenterClerkCode;
        private System.Windows.Forms.Label label64;
        private System.Windows.Forms.TextBox txtBorderCode;
        private System.Windows.Forms.Label label65;
        private System.Windows.Forms.MaskedTextBox dtpDTime;
        private System.Windows.Forms.Label label66;
        private System.Windows.Forms.MaskedTextBox dtpCDDate;
        private System.Windows.Forms.Label label67;
        private System.Windows.Forms.TextBox txtLoaderName;
        private System.Windows.Forms.TextBox txtLoaderCode;
        private System.Windows.Forms.Label label68;
        private System.Windows.Forms.TextBox txtTransportName;
        private System.Windows.Forms.TextBox txtTransCode;
        private System.Windows.Forms.Label label69;
        private System.Windows.Forms.Label label70;
        private System.Windows.Forms.TextBox txtCCenterName;
        private System.Windows.Forms.TextBox txtCCenterCode;
        private System.Windows.Forms.Label label71;
        private System.Windows.Forms.TextBox txtTruckNo;
        private System.Windows.Forms.Label label72;
        private System.Windows.Forms.TextBox txtChallanNo;
        private System.Windows.Forms.Label label73;
        private System.Windows.Forms.TextBox txtJoonaWeight;
        private System.Windows.Forms.Label lblCNetWt;
        private System.Windows.Forms.TextBox txtNetWeight;
        private System.Windows.Forms.Label lblCJoonWt;
    }
}