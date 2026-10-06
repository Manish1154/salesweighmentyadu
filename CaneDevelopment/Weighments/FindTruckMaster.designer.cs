namespace CaneDevelopment.Master
{
    partial class FindTruckMaster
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
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel2 = new System.Windows.Forms.Panel();
            this.information_panel2 = new sql_san.information_panel();
            this.txtTranname = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtTranCode = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.gv_display = new System.Windows.Forms.DataGridView();
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.information_panel2.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_display)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 28);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel2);
            this.splitContainer1.Panel1.Controls.Add(this.flowLayoutPanel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.gv_display);
            this.splitContainer1.Size = new System.Drawing.Size(1061, 521);
            this.splitContainer1.SplitterDistance = 123;
            this.splitContainer1.TabIndex = 8;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.information_panel2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel2.Location = new System.Drawing.Point(0, 29);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1061, 94);
            this.panel2.TabIndex = 1;
            // 
            // information_panel2
            // 
            this.information_panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.information_panel2.AutoScroll = true;
            this.information_panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.information_panel2.Controls.Add(this.txtTranname);
            this.information_panel2.Controls.Add(this.label2);
            this.information_panel2.Controls.Add(this.txtTranCode);
            this.information_panel2.Controls.Add(this.label5);
            this.information_panel2.Controls.Add(this.txtCode);
            this.information_panel2.Controls.Add(this.label4);
            this.information_panel2.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.information_panel2.head_background = System.Drawing.Color.Gray;
            this.information_panel2.head_font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.information_panel2.head_forecolor = System.Drawing.Color.White;
            this.information_panel2.head_height = 20;
            this.information_panel2.head_in_centre = false;
            this.information_panel2.head_text = "Quick Search";
            this.information_panel2.Location = new System.Drawing.Point(3, 0);
            this.information_panel2.Name = "information_panel2";
            this.information_panel2.Size = new System.Drawing.Size(1058, 98);
            this.information_panel2.TabIndex = 1;
            // 
            // txtTranname
            // 
            this.txtTranname.Location = new System.Drawing.Point(592, 42);
            this.txtTranname.MaxLength = 100;
            this.txtTranname.Name = "txtTranname";
            this.txtTranname.Size = new System.Drawing.Size(100, 26);
            this.txtTranname.TabIndex = 10;
            this.txtTranname.TextChanged += new System.EventHandler(this.txtTranname_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(460, 46);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(126, 18);
            this.label2.TabIndex = 9;
            this.label2.Text = "Transporter Name :";
            // 
            // txtTranCode
            // 
            this.txtTranCode.Location = new System.Drawing.Point(341, 42);
            this.txtTranCode.MaxLength = 100;
            this.txtTranCode.Name = "txtTranCode";
            this.txtTranCode.Size = new System.Drawing.Size(100, 26);
            this.txtTranCode.TabIndex = 8;
            this.txtTranCode.TextChanged += new System.EventHandler(this.txtTranname_TextChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(214, 46);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(121, 18);
            this.label5.TabIndex = 7;
            this.label5.Text = "Transporter Code :";
            // 
            // txtCode
            // 
            this.txtCode.Location = new System.Drawing.Point(95, 42);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(100, 26);
            this.txtCode.TabIndex = 6;
            this.txtCode.TextChanged += new System.EventHandler(this.txtTranname_TextChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(17, 46);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 18);
            this.label4.TabIndex = 5;
            this.label4.Text = "Truck No. :";
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.button1);
            this.flowLayoutPanel1.Controls.Add(this.button2);
            this.flowLayoutPanel1.Controls.Add(this.button3);
            this.flowLayoutPanel1.Controls.Add(this.button4);
            this.flowLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(1061, 29);
            this.flowLayoutPanel1.TabIndex = 5;
            this.flowLayoutPanel1.Text = "flowLayoutPanel1";
            // 
            // button1
            // 
            this.button1.Image = global::CaneDevelopment.Properties.Resources.folder_modernist_add;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(3, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 22);
            this.button1.TabIndex = 0;
            this.button1.Text = "&Add New";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.Click += new System.EventHandler(this.toolStripButton1_Click);
            // 
            // button2
            // 
            this.button2.Image = global::CaneDevelopment.Properties.Resources.folder_modernist_stuffed_edit;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(85, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(47, 22);
            this.button2.TabIndex = 1;
            this.button2.Text = "&Edit";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.Click += new System.EventHandler(this.toolStripButton2_Click);
            // 
            // button3
            // 
            this.button3.Image = global::CaneDevelopment.Properties.Resources.Erase;
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(138, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(60, 22);
            this.button3.TabIndex = 2;
            this.button3.Text = "&Delete";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button3.Click += new System.EventHandler(this.toolStripButton3_Click);
            // 
            // button4
            // 
            this.button4.Image = global::CaneDevelopment.Properties.Resources.refresh;
            this.button4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button4.Location = new System.Drawing.Point(204, 3);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(66, 22);
            this.button4.TabIndex = 3;
            this.button4.Text = "&Refresh";
            this.button4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button4.Click += new System.EventHandler(this.toolStripButton4_Click);
            // 
            // gv_display
            // 
            this.gv_display.AllowUserToAddRows = false;
            this.gv_display.AllowUserToOrderColumns = true;
            this.gv_display.AllowUserToResizeRows = false;
            this.gv_display.BackgroundColor = System.Drawing.SystemColors.Control;
            this.gv_display.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_display.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gv_display.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_display.Location = new System.Drawing.Point(0, 0);
            this.gv_display.Name = "gv_display";
            this.gv_display.RowHeadersVisible = false;
            this.gv_display.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.gv_display.Size = new System.Drawing.Size(1061, 394);
            this.gv_display.TabIndex = 0;
            this.gv_display.UserDeletingRow += new System.Windows.Forms.DataGridViewRowCancelEventHandler(this.gv_display_UserDeletingRow);
            this.gv_display.DoubleClick += new System.EventHandler(this.gv_display_DoubleClick);
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // FindTruckMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1061, 549);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FindTruckMaster";
            this.Text = "FindTruckMaster";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.FindTruckMaster_FormClosed);
            this.Load += new System.EventHandler(this.FindTruckMaster_Load);
            this.Controls.SetChildIndex(this.splitContainer1, 0);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.information_panel2.ResumeLayout(false);
            this.information_panel2.PerformLayout();
            this.flowLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gv_display)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;  
        private System.Windows.Forms.Panel panel2;  
        private sql_san.information_panel information_panel2;  
        private System.Windows.Forms.TextBox txtTranCode;  
        private System.Windows.Forms.Label label5;  
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTranname;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView gv_display;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;  
    }
}