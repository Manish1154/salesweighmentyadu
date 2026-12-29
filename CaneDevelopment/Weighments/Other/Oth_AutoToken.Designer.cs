namespace CaneDevelopment.Weighments.Other
{
    partial class Oth_AutoToken
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlMain = new System.Windows.Forms.Panel();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlForm = new System.Windows.Forms.Panel();
            this.grpAutoTokenDetails = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.txtVehicleNo = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtUHFID = new System.Windows.Forms.TextBox();
            this.btnReadUHF = new System.Windows.Forms.Button();
            this.btnClearUHF = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.cbItem = new System.Windows.Forms.ComboBox();
            this.chkEnabled = new System.Windows.Forms.CheckBox();
            this.pnlGridButtonsContainer = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.pnlGrid = new System.Windows.Forms.Panel();
            this.dgvAutoToken = new System.Windows.Forms.DataGridView();
            this.ColID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColVehicleNo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColUHFID = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColItemCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColCreatedDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColCreatedBy = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTotal = new System.Windows.Forms.Label();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);

            // Suspend Layout
            this.pnlMain.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.pnlForm.SuspendLayout();
            this.grpAutoTokenDetails.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.pnlGridButtonsContainer.SuspendLayout();
            this.pnlButtons.SuspendLayout();
            this.pnlGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAutoToken)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();

            // pnlMain
            this.pnlMain.BackColor = System.Drawing.Color.Black;
            this.pnlMain.Controls.Add(this.pnlGridButtonsContainer);
            this.pnlMain.Controls.Add(this.pnlForm);
            this.pnlMain.Controls.Add(this.pnlHeader);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(1000, 800);
            this.pnlMain.TabIndex = 0;

            // pnlHeader
            this.pnlHeader.BackColor = System.Drawing.Color.DarkBlue;
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(10);
            this.pnlHeader.Size = new System.Drawing.Size(1000, 50);
            this.pnlHeader.TabIndex = 0;

            // lblTitle
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Calibri", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(10, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Auto Token Management";

            // pnlForm
            this.pnlForm.BackColor = System.Drawing.Color.White;
            this.pnlForm.Controls.Add(this.grpAutoTokenDetails);
            this.pnlForm.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlForm.Location = new System.Drawing.Point(0, 50);
            this.pnlForm.Name = "pnlForm";
            this.pnlForm.Padding = new System.Windows.Forms.Padding(10);
            this.pnlForm.Size = new System.Drawing.Size(1000, 200);
            this.pnlForm.TabIndex = 1;

            // grpAutoTokenDetails
            this.grpAutoTokenDetails.Controls.Add(this.pnlButtons);
            this.grpAutoTokenDetails.Controls.Add(this.tableLayoutPanel1);
            this.grpAutoTokenDetails.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpAutoTokenDetails.Font = new System.Drawing.Font("Calibri", 11F, System.Drawing.FontStyle.Bold);
            this.grpAutoTokenDetails.ForeColor = System.Drawing.Color.Black;
            this.grpAutoTokenDetails.Location = new System.Drawing.Point(10, 10);
            this.grpAutoTokenDetails.Name = "grpAutoTokenDetails";
            this.grpAutoTokenDetails.Padding = new System.Windows.Forms.Padding(15);
            this.grpAutoTokenDetails.Size = new System.Drawing.Size(980, 180);
            this.grpAutoTokenDetails.TabIndex = 0;
            this.grpAutoTokenDetails.TabStop = false;
            this.grpAutoTokenDetails.Text = "Auto Token Details";

            // tableLayoutPanel1
            this.tableLayoutPanel1.ColumnCount = 6;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.66F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.68F));
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtVehicleNo, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label4, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.txtUHFID, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnReadUHF, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.btnClearUHF, 2, 2);
            this.tableLayoutPanel1.Controls.Add(this.label3, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.cbItem, 3, 1);
            this.tableLayoutPanel1.Controls.Add(this.chkEnabled, 4, 1);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(15, 30);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 3;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 35F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(950, 135);
            this.tableLayoutPanel1.TabIndex = 8;

            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(5, 0);
            this.label2.Name = "label2";
            this.label2.Text = "Vehicle No *";

            this.txtVehicleNo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVehicleNo.Font = new System.Drawing.Font("Calibri", 11F);
            this.txtVehicleNo.Location = new System.Drawing.Point(5, 23);
            this.txtVehicleNo.MaxLength = 30;
            this.txtVehicleNo.Name = "txtVehicleNo";
            this.txtVehicleNo.Size = new System.Drawing.Size(150, 25);
            this.txtVehicleNo.TabIndex = 1;

            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(163, 0);
            this.label4.Name = "label4";
            this.label4.Text = "UHF ID *";

            this.txtUHFID.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtUHFID.Font = new System.Drawing.Font("Calibri", 11F);
            this.txtUHFID.Location = new System.Drawing.Point(163, 23);
            this.txtUHFID.MaxLength = 50;
            this.txtUHFID.Name = "txtUHFID";
            this.txtUHFID.Size = new System.Drawing.Size(150, 25);
            this.txtUHFID.TabIndex = 2;

            this.btnReadUHF.BackColor = System.Drawing.Color.Green;
            this.btnReadUHF.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnReadUHF.ForeColor = System.Drawing.Color.White;
            this.btnReadUHF.Location = new System.Drawing.Point(321, 23);
            this.btnReadUHF.Name = "btnReadUHF";
            this.btnReadUHF.Size = new System.Drawing.Size(140, 30);
            this.btnReadUHF.Text = "Read UHF";
            this.btnReadUHF.UseVisualStyleBackColor = false;
            this.btnReadUHF.Click += new System.EventHandler(this.btnReadUHF_Click);

            this.btnClearUHF.BackColor = System.Drawing.Color.Orange;
            this.btnClearUHF.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnClearUHF.ForeColor = System.Drawing.Color.White;
            this.btnClearUHF.Location = new System.Drawing.Point(321, 58);
            this.btnClearUHF.Name = "btnClearUHF";
            this.btnClearUHF.Size = new System.Drawing.Size(140, 30);
            this.btnClearUHF.Text = "Clear UHF";
            this.btnClearUHF.UseVisualStyleBackColor = false;
            this.btnClearUHF.Click += new System.EventHandler(this.btnClearUHF_Click);

            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(479, 0);
            this.label3.Name = "label3";
            this.label3.Text = "Item Code *";

            this.cbItem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbItem.Font = new System.Drawing.Font("Calibri", 11F);
            this.cbItem.FormattingEnabled = true;
            this.cbItem.Location = new System.Drawing.Point(479, 23);
            this.cbItem.Name = "cbItem";
            this.cbItem.Size = new System.Drawing.Size(150, 27);
            this.cbItem.TabIndex = 3;

            this.chkEnabled.AutoSize = true;
            this.chkEnabled.Checked = true;
            this.chkEnabled.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEnabled.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.chkEnabled.Location = new System.Drawing.Point(637, 25);
            this.chkEnabled.Name = "chkEnabled";
            this.chkEnabled.Text = "Is Enabled";
            this.chkEnabled.UseVisualStyleBackColor = true;
            this.chkEnabled.TabIndex = 4;

            // pnlButtons
            this.pnlButtons.Controls.Add(this.btnSave);
            this.pnlButtons.Controls.Add(this.btnClear);
            this.pnlButtons.Controls.Add(this.btnDelete);
            this.pnlButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlButtons.Location = new System.Drawing.Point(15, 125);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Padding = new System.Windows.Forms.Padding(5);
            this.pnlButtons.Size = new System.Drawing.Size(950, 40);
            this.pnlButtons.TabIndex = 1;

            this.btnSave.BackColor = System.Drawing.Color.Green;
            this.btnSave.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(5, 5);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnClear.BackColor = System.Drawing.Color.Orange;
            this.btnClear.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(90, 5);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(80, 30);
            this.btnClear.Text = "Clear";
            this.btnClear.UseVisualStyleBackColor = false;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);

            this.btnDelete.BackColor = System.Drawing.Color.Red;
            this.btnDelete.Enabled = false;
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.Location = new System.Drawing.Point(175, 5);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // pnlGridButtonsContainer
            this.pnlGridButtonsContainer.BackColor = System.Drawing.Color.White;
            this.pnlGridButtonsContainer.Controls.Add(this.pnlGrid);
            this.pnlGridButtonsContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGridButtonsContainer.Location = new System.Drawing.Point(0, 250);
            this.pnlGridButtonsContainer.Name = "pnlGridButtonsContainer";
            this.pnlGridButtonsContainer.Padding = new System.Windows.Forms.Padding(10);
            this.pnlGridButtonsContainer.Size = new System.Drawing.Size(1000, 550);
            this.pnlGridButtonsContainer.TabIndex = 2;

            // pnlGrid
            this.pnlGrid.Controls.Add(this.dgvAutoToken);
            this.pnlGrid.Controls.Add(this.lblTotal);
            this.pnlGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlGrid.Location = new System.Drawing.Point(10, 10);
            this.pnlGrid.Name = "pnlGrid";
            this.pnlGrid.Size = new System.Drawing.Size(980, 530);
            this.pnlGrid.TabIndex = 0;

            // dgvAutoToken
            this.dgvAutoToken.AllowUserToAddRows = false;
            this.dgvAutoToken.AllowUserToDeleteRows = false;
            this.dgvAutoToken.AutoGenerateColumns = false;
            this.dgvAutoToken.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvAutoToken.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            this.dgvAutoToken.BackgroundColor = System.Drawing.Color.White;
            this.dgvAutoToken.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dgvAutoToken.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvAutoToken.Location = new System.Drawing.Point(0, 0);
            this.dgvAutoToken.Name = "dgvAutoToken";
            this.dgvAutoToken.ReadOnly = true;
            this.dgvAutoToken.RowHeadersVisible = false;
            this.dgvAutoToken.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvAutoToken.Size = new System.Drawing.Size(980, 505);
            this.dgvAutoToken.TabIndex = 0;
            this.dgvAutoToken.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvAutoToken_CellDoubleClick);

            // DataGridViewColumns
            this.ColID.DataPropertyName = "AT_ID";
            this.ColID.Name = "ColID";
            this.ColID.HeaderText = "ID";
            this.ColVehicleNo.DataPropertyName = "AT_VEHICLE_NO";
            this.ColVehicleNo.Name = "ColVehicleNo";
            this.ColVehicleNo.HeaderText = "Vehicle No";
            this.ColUHFID.DataPropertyName = "AT_UHF_ID";
            this.ColUHFID.Name = "ColUHFID";
            this.ColUHFID.HeaderText = "UHF ID";
            this.ColItemCode.DataPropertyName = "AT_ITEM_DISPLAY";
            this.ColItemCode.Name = "ColItemCode";
            this.ColItemCode.HeaderText = "Item";
            this.ColItemCode.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.ColEnabled.DataPropertyName = "AT_ENABLED";
            this.ColEnabled.Name = "ColEnabled";
            this.ColEnabled.HeaderText = "Enabled";
            this.ColCreatedDate.DataPropertyName = "AT_CREATED_DATE";
            this.ColCreatedDate.Name = "ColCreatedDate";
            this.ColCreatedDate.HeaderText = "Created Date";
            this.ColCreatedBy.DataPropertyName = "AT_CREATED_BY";
            this.ColCreatedBy.Name = "ColCreatedBy";
            this.ColCreatedBy.HeaderText = "Created By";
            this.dgvAutoToken.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.ColID, this.ColVehicleNo, this.ColUHFID, this.ColItemCode,
                this.ColEnabled, this.ColCreatedDate, this.ColCreatedBy
            });

            // lblTotal
            this.lblTotal.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.lblTotal.AutoSize = true;
            this.lblTotal.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(850, 510);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Text = "Total Records: 0";

            // errorProvider1
            this.errorProvider1.ContainerControl = this;

            // san_form1
            this.san_form1.current_form = this;
            this.san_form1.is_closeonescape = true;

            // Oth_AutoToken
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 800);
            this.Controls.Add(this.pnlMain);
            this.Name = "Oth_AutoToken";
            this.Text = "Auto Token Management";
            this.Load += new System.EventHandler(this.Oth_AutoToken_Load);

            // Resume Layout
            this.pnlMain.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.pnlForm.ResumeLayout(false);
            this.grpAutoTokenDetails.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.pnlGridButtonsContainer.ResumeLayout(false);
            this.pnlButtons.ResumeLayout(false);
            this.pnlGrid.ResumeLayout(false);
            this.pnlGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvAutoToken)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlMain;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlForm;
        private System.Windows.Forms.GroupBox grpAutoTokenDetails;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.TextBox txtVehicleNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtUHFID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cbItem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chkEnabled;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Panel pnlGridButtonsContainer;
        private System.Windows.Forms.Panel pnlGrid;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.DataGridView dgvAutoToken;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColVehicleNo;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColUHFID;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColItemCode;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ColEnabled;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCreatedDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColCreatedBy;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.Button btnReadUHF;
        private System.Windows.Forms.Button btnClearUHF;
    }
}
