namespace CaneDevelopment.Weighments.Other
{
    partial class OtherWeighmentBackup
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.TextBox txtDoNumber;
        private System.Windows.Forms.TextBox txtTokenNumber;
        private System.Windows.Forms.DataGridView resultsGrid;
        private System.Windows.Forms.TableLayoutPanel detailsLayout;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.TextBox txtDetailToken;
        private System.Windows.Forms.TextBox txtDetailDo;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.TextBox txtItem;
        private System.Windows.Forms.TextBox txtTruck;
        private System.Windows.Forms.TextBox txtSupplier;
        private System.Windows.Forms.TextBox txtType;
        private System.Windows.Forms.TextBox txtTokenDate;
        private System.Windows.Forms.TextBox txtTokenUser;
        private System.Windows.Forms.TextBox txtGrossDate;
        private System.Windows.Forms.TextBox txtGrossUser;
        private System.Windows.Forms.TextBox txtGross;
        private System.Windows.Forms.TextBox txtTareDate;
        private System.Windows.Forms.TextBox txtTareUser;
        private System.Windows.Forms.TextBox txtTare;
        private System.Windows.Forms.TextBox txtNet;
        private System.Windows.Forms.TextBox txtStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.p_main = new System.Windows.Forms.Panel();
            this.txtDoNumber = new System.Windows.Forms.TextBox();
            this.txtTokenNumber = new System.Windows.Forms.TextBox();
            this.resultsGrid = new System.Windows.Forms.DataGridView();
            this.detailsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.btnBackup = new System.Windows.Forms.Button();
            System.Windows.Forms.Label title = new System.Windows.Forms.Label();
            System.Windows.Forms.Label doLabel = new System.Windows.Forms.Label();
            System.Windows.Forms.Label tokenLabel = new System.Windows.Forms.Label();
            System.Windows.Forms.Button searchButton = new System.Windows.Forms.Button();
            System.Windows.Forms.Button exitButton = new System.Windows.Forms.Button();
            System.Windows.Forms.GroupBox searchGroup = new System.Windows.Forms.GroupBox();
            System.Windows.Forms.GroupBox detailsGroup = new System.Windows.Forms.GroupBox();
            this.p_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).BeginInit();
            this.SuspendLayout();
            //
            // p_main
            //
            this.p_main.BackColor = System.Drawing.Color.Black;
            this.p_main.Location = new System.Drawing.Point(12, 12);
            this.p_main.Name = "p_main";
            this.p_main.Size = new System.Drawing.Size(960, 674);
            this.p_main.Controls.Add(title);
            this.p_main.Controls.Add(searchGroup);
            this.p_main.Controls.Add(this.resultsGrid);
            this.p_main.Controls.Add(detailsGroup);
            this.p_main.Controls.Add(this.btnBackup);
            this.p_main.Controls.Add(exitButton);
            //
            // title
            //
            title.AutoSize = true;
            title.Font = new System.Drawing.Font("Calibri", 15F, System.Drawing.FontStyle.Bold);
            title.ForeColor = System.Drawing.Color.White;
            title.Location = new System.Drawing.Point(330, 10);
            title.Text = "Other Weighment Backup";
            //
            // searchGroup
            //
            searchGroup.BackColor = System.Drawing.SystemColors.Control;
            searchGroup.Location = new System.Drawing.Point(12, 44);
            searchGroup.Size = new System.Drawing.Size(936, 70);
            searchGroup.Text = "Search";
            searchGroup.Controls.Add(doLabel);
            searchGroup.Controls.Add(this.txtDoNumber);
            searchGroup.Controls.Add(tokenLabel);
            searchGroup.Controls.Add(this.txtTokenNumber);
            searchGroup.Controls.Add(searchButton);
            doLabel.AutoSize = true;
            doLabel.Location = new System.Drawing.Point(14, 30);
            doLabel.Text = "DO Number";
            this.txtDoNumber.Location = new System.Drawing.Point(101, 26);
            this.txtDoNumber.MaxLength = 12;
            this.txtDoNumber.Size = new System.Drawing.Size(180, 24);
            this.txtDoNumber.TextChanged += new System.EventHandler(this.SearchChanged);
            tokenLabel.AutoSize = true;
            tokenLabel.Location = new System.Drawing.Point(310, 30);
            tokenLabel.Text = "Token Number";
            this.txtTokenNumber.Location = new System.Drawing.Point(414, 26);
            this.txtTokenNumber.MaxLength = 11;
            this.txtTokenNumber.Size = new System.Drawing.Size(160, 24);
            this.txtTokenNumber.TextChanged += new System.EventHandler(this.SearchChanged);
            searchButton.Location = new System.Drawing.Point(615, 23);
            searchButton.Size = new System.Drawing.Size(100, 30);
            searchButton.Text = "Search";
            searchButton.Click += new System.EventHandler(this.Search_Click);
            //
            // resultsGrid
            //
            this.resultsGrid.AllowUserToAddRows = false;
            this.resultsGrid.AllowUserToDeleteRows = false;
            this.resultsGrid.AutoGenerateColumns = false;
            this.resultsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.resultsGrid.Location = new System.Drawing.Point(12, 123);
            this.resultsGrid.MultiSelect = false;
            this.resultsGrid.Name = "resultsGrid";
            this.resultsGrid.ReadOnly = true;
            this.resultsGrid.RowHeadersVisible = false;
            this.resultsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.resultsGrid.Size = new System.Drawing.Size(936, 145);
            this.resultsGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "OTH_NO", HeaderText = "Token Number" });
            this.resultsGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "OTHER_IGP", HeaderText = "DO Number" });
            this.resultsGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "OTH_TRUCK", HeaderText = "Truck Number" });
            this.resultsGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "TOKEN_DATE", HeaderText = "Token Date" });
            this.resultsGrid.Columns.Add(new System.Windows.Forms.DataGridViewTextBoxColumn { DataPropertyName = "IT_DESC", HeaderText = "Item" });
            this.resultsGrid.SelectionChanged += new System.EventHandler(this.ResultsGrid_SelectionChanged);
            //
            // detailsGroup
            //
            detailsGroup.BackColor = System.Drawing.SystemColors.Control;
            detailsGroup.Location = new System.Drawing.Point(12, 278);
            detailsGroup.Size = new System.Drawing.Size(936, 335);
            detailsGroup.Text = "Selected Weighment";
            detailsGroup.Controls.Add(this.detailsLayout);
            this.detailsLayout.ColumnCount = 4;
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16F));
            this.detailsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 34F));
            this.detailsLayout.Location = new System.Drawing.Point(10, 23);
            this.detailsLayout.Size = new System.Drawing.Size(916, 300);
            this.detailsLayout.RowCount = 9;
            for (int row = 0; row < 9; row++)
                this.detailsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F / 9F));
            AddDetail("Token Number", out this.txtDetailToken, 0, 0);
            AddDetail("DO Number", out this.txtDetailDo, 2, 0);
            AddDetail("Item Code", out this.txtItemCode, 0, 1);
            AddDetail("Item", out this.txtItem, 2, 1);
            AddDetail("Truck Number", out this.txtTruck, 0, 2);
            AddDetail("Supplier", out this.txtSupplier, 2, 2);
            AddDetail("Weighment Type", out this.txtType, 0, 3);
            AddDetail("Token Date", out this.txtTokenDate, 2, 3);
            AddDetail("Token Operator", out this.txtTokenUser, 0, 4);
            AddDetail("Gross Date", out this.txtGrossDate, 2, 4);
            AddDetail("Gross Operator", out this.txtGrossUser, 0, 5);
            AddDetail("Gross Weight", out this.txtGross, 2, 5);
            AddDetail("Tare Date", out this.txtTareDate, 0, 6);
            AddDetail("Tare Operator", out this.txtTareUser, 2, 6);
            AddDetail("Tare Weight", out this.txtTare, 0, 7);
            AddDetail("Net Weight", out this.txtNet, 2, 7);
            AddDetail("Status", out this.txtStatus, 0, 8);
            //
            // buttons
            //
            this.btnBackup.Enabled = false;
            this.btnBackup.BackColor = System.Drawing.SystemColors.Control;
            this.btnBackup.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnBackup.UseVisualStyleBackColor = true;
            this.btnBackup.Location = new System.Drawing.Point(345, 624);
            this.btnBackup.Size = new System.Drawing.Size(120, 35);
            this.btnBackup.Text = "BackUP";
            this.btnBackup.Click += new System.EventHandler(this.Backup_Click);
            exitButton.Location = new System.Drawing.Point(485, 624);
            exitButton.BackColor = System.Drawing.SystemColors.Control;
            exitButton.ForeColor = System.Drawing.SystemColors.ControlText;
            exitButton.UseVisualStyleBackColor = true;
            exitButton.Size = new System.Drawing.Size(120, 35);
            exitButton.Text = "Exit";
            exitButton.Click += new System.EventHandler(this.Exit_Click);
            //
            // OtherWeighmentBackup
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 700);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Calibri", 10F);
            this.Name = "OtherWeighmentBackup";
            this.Text = "Other Weighment Backup";
            ((System.ComponentModel.ISupportInitialize)(this.resultsGrid)).EndInit();
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.ResumeLayout(false);
        }

        private void AddDetail(string caption, out System.Windows.Forms.TextBox textBox, int column, int row)
        {
            System.Windows.Forms.Label label = new System.Windows.Forms.Label();
            label.Text = caption;
            label.AutoSize = true;
            label.Anchor = System.Windows.Forms.AnchorStyles.Left;
            textBox = new System.Windows.Forms.TextBox();
            textBox.Enabled = false;
            textBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailsLayout.Controls.Add(label, column, row);
            this.detailsLayout.Controls.Add(textBox, column + 1, row);
        }
    }
}
