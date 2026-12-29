namespace MandiWeighment.Forms
{
    partial class MandiWeighmentForm
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.Label lblLiveWeight;
        private System.Windows.Forms.Label lblIndicator;
        private System.Windows.Forms.Label lblWeightTitle;
        private System.Windows.Forms.Label lblGrossTitle;
        private System.Windows.Forms.Label lblTareTitle;
        private System.Windows.Forms.Label lblNetTitle;
        private System.Windows.Forms.Label lblGrossUnit;
        private System.Windows.Forms.Label lblTareUnit;
        private System.Windows.Forms.Label lblNetUnit;
        private System.Windows.Forms.Label lblSlipTitle;
        private System.Windows.Forms.Label lblGrossDateTitle;
        private System.Windows.Forms.Label lblTareDateTitle;
        private System.Windows.Forms.Label lblVehicleTypeTitle;
        private System.Windows.Forms.Label lblVehicleNoTitle;
        private System.Windows.Forms.Label lblCustomerTitle;
        private System.Windows.Forms.Label lblMaterialTitle;
        private System.Windows.Forms.Label lblReceiverTitle;
        private System.Windows.Forms.Label lblGateEntryTitle;
        private System.Windows.Forms.Label lblAnprStatus;
        private System.Windows.Forms.RadioButton rbGross;
        private System.Windows.Forms.RadioButton rbTare;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.TextBox txtTare;
        private System.Windows.Forms.TextBox txtNet;
        private System.Windows.Forms.TextBox txtSlip;
        private System.Windows.Forms.TextBox txtGrossDate;
        private System.Windows.Forms.TextBox txtTareDate;
        private System.Windows.Forms.TextBox txtVehicleType;
        private System.Windows.Forms.TextBox txtVehicleNo;
        private System.Windows.Forms.TextBox txtCustomer;
        private System.Windows.Forms.TextBox txtMaterial;
        private System.Windows.Forms.TextBox txtReceiver;
        private System.Windows.Forms.TextBox txtGateEntry;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnPending;
        private System.Windows.Forms.Timer weightTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblLiveWeight = new System.Windows.Forms.Label();
            this.lblIndicator = new System.Windows.Forms.Label();
            this.lblWeightTitle = new System.Windows.Forms.Label();
            this.lblGrossTitle = new System.Windows.Forms.Label();
            this.lblTareTitle = new System.Windows.Forms.Label();
            this.lblNetTitle = new System.Windows.Forms.Label();
            this.lblGrossUnit = new System.Windows.Forms.Label();
            this.lblTareUnit = new System.Windows.Forms.Label();
            this.lblNetUnit = new System.Windows.Forms.Label();
            this.lblSlipTitle = new System.Windows.Forms.Label();
            this.lblGrossDateTitle = new System.Windows.Forms.Label();
            this.lblTareDateTitle = new System.Windows.Forms.Label();
            this.lblVehicleTypeTitle = new System.Windows.Forms.Label();
            this.lblVehicleNoTitle = new System.Windows.Forms.Label();
            this.lblCustomerTitle = new System.Windows.Forms.Label();
            this.lblMaterialTitle = new System.Windows.Forms.Label();
            this.lblReceiverTitle = new System.Windows.Forms.Label();
            this.lblGateEntryTitle = new System.Windows.Forms.Label();
            this.lblAnprStatus = new System.Windows.Forms.Label();
            this.rbGross = new System.Windows.Forms.RadioButton();
            this.rbTare = new System.Windows.Forms.RadioButton();
            this.txtGross = new System.Windows.Forms.TextBox();
            this.txtTare = new System.Windows.Forms.TextBox();
            this.txtNet = new System.Windows.Forms.TextBox();
            this.txtSlip = new System.Windows.Forms.TextBox();
            this.txtGrossDate = new System.Windows.Forms.TextBox();
            this.txtTareDate = new System.Windows.Forms.TextBox();
            this.txtVehicleType = new System.Windows.Forms.TextBox();
            this.txtVehicleNo = new System.Windows.Forms.TextBox();
            this.txtCustomer = new System.Windows.Forms.TextBox();
            this.txtMaterial = new System.Windows.Forms.TextBox();
            this.txtReceiver = new System.Windows.Forms.TextBox();
            this.txtGateEntry = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnPending = new System.Windows.Forms.Button();
            this.weightTimer = new System.Windows.Forms.Timer(this.components);
            this.SuspendLayout();
            //
            // Live indicator
            //
            this.lblLiveWeight.BackColor = System.Drawing.Color.Navy;
            this.lblLiveWeight.ForeColor = System.Drawing.Color.Yellow;
            this.lblLiveWeight.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblLiveWeight.Location = new System.Drawing.Point(25, 45);
            this.lblLiveWeight.Size = new System.Drawing.Size(365, 75);
            this.lblLiveWeight.Text = "-- kg";
            this.lblLiveWeight.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.lblIndicator.AutoSize = true;
            this.lblIndicator.ForeColor = System.Drawing.Color.DarkRed;
            this.lblIndicator.Location = new System.Drawing.Point(25, 125);
            this.lblIndicator.Text = "Indicator not connected";
            this.rbGross.Location = new System.Drawing.Point(25, 158);
            this.rbGross.Text = "Gross";
            this.rbGross.Checked = true;
            this.rbTare.Location = new System.Drawing.Point(130, 158);
            this.rbTare.Text = "Tare";
            this.rbGross.CheckedChanged += new System.EventHandler(this.WeightMode_CheckedChanged);
            this.rbTare.CheckedChanged += new System.EventHandler(this.WeightMode_CheckedChanged);
            //
            // Weight and transaction details
            //
            this.txtGross.Location = new System.Drawing.Point(150, 195);
            this.txtTare.Location = new System.Drawing.Point(150, 230);
            this.txtNet.Location = new System.Drawing.Point(150, 265);
            this.txtGross.Size = new System.Drawing.Size(160, 25);
            this.txtTare.Size = new System.Drawing.Size(160, 25);
            this.txtNet.Size = new System.Drawing.Size(160, 25);
            this.txtGross.ReadOnly = true;
            this.txtTare.ReadOnly = true;
            this.txtNet.ReadOnly = true;
            this.txtSlip.Location = new System.Drawing.Point(550, 195);
            this.txtGrossDate.Location = new System.Drawing.Point(550, 230);
            this.txtTareDate.Location = new System.Drawing.Point(550, 265);
            this.txtSlip.Size = new System.Drawing.Size(200, 25);
            this.txtGrossDate.Size = new System.Drawing.Size(200, 25);
            this.txtTareDate.Size = new System.Drawing.Size(200, 25);
            this.txtSlip.ReadOnly = true;
            this.txtGrossDate.ReadOnly = true;
            this.txtTareDate.ReadOnly = true;
            //
            // Vehicle and party details
            //
            this.txtVehicleType.Location = new System.Drawing.Point(150, 320);
            this.txtVehicleNo.Location = new System.Drawing.Point(150, 355);
            this.txtCustomer.Location = new System.Drawing.Point(150, 390);
            this.txtMaterial.Location = new System.Drawing.Point(150, 425);
            this.txtReceiver.Location = new System.Drawing.Point(150, 460);
            this.txtGateEntry.Location = new System.Drawing.Point(150, 495);
            this.txtVehicleType.Size = new System.Drawing.Size(300, 25);
            this.txtVehicleNo.Size = new System.Drawing.Size(300, 25);
            this.txtCustomer.Size = new System.Drawing.Size(300, 25);
            this.txtMaterial.Size = new System.Drawing.Size(300, 25);
            this.txtReceiver.Size = new System.Drawing.Size(300, 25);
            this.txtGateEntry.Size = new System.Drawing.Size(300, 25);
            this.txtVehicleType.MaxLength = 100;
            this.txtVehicleNo.MaxLength = 50;
            this.txtCustomer.MaxLength = 200;
            this.txtMaterial.MaxLength = 200;
            this.txtReceiver.MaxLength = 200;
            this.txtGateEntry.MaxLength = 100;
            //
            // Actions
            //
            this.btnPending.Location = new System.Drawing.Point(665, 65);
            this.btnPending.Size = new System.Drawing.Size(160, 45);
            this.btnPending.Text = "Pending Transactions";
            this.btnPending.Click += new System.EventHandler(this.btnPending_Click);
            this.btnPrint.Location = new System.Drawing.Point(150, 555);
            this.btnSave.Location = new System.Drawing.Point(255, 555);
            this.btnRefresh.Location = new System.Drawing.Point(360, 555);
            this.btnExit.Location = new System.Drawing.Point(465, 555);
            this.btnPrint.Size = new System.Drawing.Size(95, 34);
            this.btnSave.Size = new System.Drawing.Size(95, 34);
            this.btnRefresh.Size = new System.Drawing.Size(95, 34);
            this.btnExit.Size = new System.Drawing.Size(95, 34);
            this.btnPrint.Text = "Print";
            this.btnSave.Text = "Save";
            this.btnRefresh.Text = "Refresh";
            this.btnExit.Text = "Exit";
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            this.weightTimer.Interval = 100;
            this.weightTimer.Tick += new System.EventHandler(this.weightTimer_Tick);
            this.lblWeightTitle.AutoSize = true;
            this.lblWeightTitle.Location = new System.Drawing.Point(25, 15);
            this.lblWeightTitle.Text = "Weight";
            this.lblGrossTitle.AutoSize = true;
            this.lblGrossTitle.Location = new System.Drawing.Point(25, 198);
            this.lblGrossTitle.Text = "Gross Weight";
            this.lblTareTitle.AutoSize = true;
            this.lblTareTitle.Location = new System.Drawing.Point(25, 233);
            this.lblTareTitle.Text = "Tare Weight";
            this.lblNetTitle.AutoSize = true;
            this.lblNetTitle.Location = new System.Drawing.Point(25, 268);
            this.lblNetTitle.Text = "Net Weight";
            this.lblGrossUnit.AutoSize = true;
            this.lblGrossUnit.Location = new System.Drawing.Point(320, 198);
            this.lblGrossUnit.Text = "kg";
            this.lblTareUnit.AutoSize = true;
            this.lblTareUnit.Location = new System.Drawing.Point(320, 233);
            this.lblTareUnit.Text = "kg";
            this.lblNetUnit.AutoSize = true;
            this.lblNetUnit.Location = new System.Drawing.Point(320, 268);
            this.lblNetUnit.Text = "kg";
            this.lblSlipTitle.AutoSize = true;
            this.lblSlipTitle.Location = new System.Drawing.Point(420, 198);
            this.lblSlipTitle.Text = "Slip No";
            this.lblGrossDateTitle.AutoSize = true;
            this.lblGrossDateTitle.Location = new System.Drawing.Point(420, 233);
            this.lblGrossDateTitle.Text = "Gross Date";
            this.lblTareDateTitle.AutoSize = true;
            this.lblTareDateTitle.Location = new System.Drawing.Point(420, 268);
            this.lblTareDateTitle.Text = "Tare Date";
            this.lblVehicleTypeTitle.AutoSize = true;
            this.lblVehicleTypeTitle.Location = new System.Drawing.Point(25, 323);
            this.lblVehicleTypeTitle.Text = "Vehicle Type";
            this.lblVehicleNoTitle.AutoSize = true;
            this.lblVehicleNoTitle.Location = new System.Drawing.Point(25, 358);
            this.lblVehicleNoTitle.Text = "Vehicle No";
            this.lblCustomerTitle.AutoSize = true;
            this.lblCustomerTitle.Location = new System.Drawing.Point(25, 393);
            this.lblCustomerTitle.Text = "Customer";
            this.lblMaterialTitle.AutoSize = true;
            this.lblMaterialTitle.Location = new System.Drawing.Point(25, 428);
            this.lblMaterialTitle.Text = "Material";
            this.lblReceiverTitle.AutoSize = true;
            this.lblReceiverTitle.Location = new System.Drawing.Point(25, 463);
            this.lblReceiverTitle.Text = "Receiver";
            this.lblGateEntryTitle.AutoSize = true;
            this.lblGateEntryTitle.Location = new System.Drawing.Point(25, 498);
            this.lblGateEntryTitle.Text = "Entry Gate No";
            this.lblAnprStatus.Location = new System.Drawing.Point(475, 320);
            this.lblAnprStatus.Size = new System.Drawing.Size(350, 195);
            this.lblAnprStatus.Text = "ANPR: not enabled";
            //
            // MandiWeighmentForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(1180, 630);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(700, 500);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mandi Weighment";
            this.Controls.Add(this.lblLiveWeight);
            this.Controls.Add(this.lblIndicator);
            this.Controls.Add(this.rbGross);
            this.Controls.Add(this.rbTare);
            this.Controls.Add(this.txtGross);
            this.Controls.Add(this.txtTare);
            this.Controls.Add(this.txtNet);
            this.Controls.Add(this.txtSlip);
            this.Controls.Add(this.txtGrossDate);
            this.Controls.Add(this.txtTareDate);
            this.Controls.Add(this.txtVehicleType);
            this.Controls.Add(this.txtVehicleNo);
            this.Controls.Add(this.txtCustomer);
            this.Controls.Add(this.txtMaterial);
            this.Controls.Add(this.txtReceiver);
            this.Controls.Add(this.txtGateEntry);
            this.Controls.Add(this.btnPending);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.lblWeightTitle);
            this.Controls.Add(this.lblGrossTitle);
            this.Controls.Add(this.lblTareTitle);
            this.Controls.Add(this.lblNetTitle);
            this.Controls.Add(this.lblGrossUnit);
            this.Controls.Add(this.lblTareUnit);
            this.Controls.Add(this.lblNetUnit);
            this.Controls.Add(this.lblSlipTitle);
            this.Controls.Add(this.lblGrossDateTitle);
            this.Controls.Add(this.lblTareDateTitle);
            this.Controls.Add(this.lblVehicleTypeTitle);
            this.Controls.Add(this.lblVehicleNoTitle);
            this.Controls.Add(this.lblCustomerTitle);
            this.Controls.Add(this.lblMaterialTitle);
            this.Controls.Add(this.lblReceiverTitle);
            this.Controls.Add(this.lblGateEntryTitle);
            this.Controls.Add(this.lblAnprStatus);
            this.Load += new System.EventHandler(this.MandiWeighmentForm_Load);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MandiWeighmentForm_FormClosing);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

    }
}
