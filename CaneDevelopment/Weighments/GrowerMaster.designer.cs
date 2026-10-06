namespace CaneDevelopment.Master
{
    partial class GrowerMaster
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
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.panel2 = new System.Windows.Forms.Panel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.gv_dispaly = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtgrowernamesearch = new System.Windows.Forms.TextBox();
            this.txtgrowercodesearch = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtvillnamesearch = new System.Windows.Forms.TextBox();
            this.txtvillcodesearch = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.p_main = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.panel2.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.p_main.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 18F, ((System.Drawing.FontStyle)(((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic) 
                | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(157, 27);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(153, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Mode Master ";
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Control;
            this.panel2.Controls.Add(this.groupBox2);
            this.panel2.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(843, 473);
            this.panel2.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.button2);
            this.groupBox2.Controls.Add(this.groupBox1);
            this.groupBox2.Controls.Add(this.gv_dispaly);
            this.groupBox2.Location = new System.Drawing.Point(3, 15);
            this.groupBox2.Name = "groupBox2";
            this.san_form1.Setrequiered(this.groupBox2, false);
            this.san_form1.Setserial(this.groupBox2, 0);
            this.groupBox2.Size = new System.Drawing.Size(837, 455);
            this.groupBox2.TabIndex = 0;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Grower Master";
            // 
            // gv_dispaly
            // 
            this.gv_dispaly.AllowUserToResizeRows = false;
            this.gv_dispaly.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
            this.gv_dispaly.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gv_dispaly.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.gv_dispaly.Location = new System.Drawing.Point(0, 215);
            this.gv_dispaly.Name = "gv_dispaly";
            this.san_form1.Setrequiered(this.gv_dispaly, false);
            this.gv_dispaly.RowHeadersVisible = false;
            this.gv_dispaly.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.san_form1.Setserial(this.gv_dispaly, 0);
            this.gv_dispaly.Size = new System.Drawing.Size(837, 240);
            this.gv_dispaly.TabIndex = 67;
            this.gv_dispaly.DoubleClick += new System.EventHandler(this.gv_dispaly_DoubleClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.txtvillcodesearch);
            this.groupBox1.Controls.Add(this.txtvillnamesearch);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.txtgrowercodesearch);
            this.groupBox1.Controls.Add(this.txtgrowernamesearch);
            this.groupBox1.Location = new System.Drawing.Point(116, 22);
            this.groupBox1.Name = "groupBox1";
            this.san_form1.Setrequiered(this.groupBox1, false);
            this.san_form1.Setserial(this.groupBox1, 0);
            this.groupBox1.Size = new System.Drawing.Size(317, 148);
            this.groupBox1.TabIndex = 70;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Search";
            // 
            // txtgrowernamesearch
            // 
            this.txtgrowernamesearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrowernamesearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgrowernamesearch.Location = new System.Drawing.Point(163, 99);
            this.txtgrowernamesearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgrowernamesearch.MaxLength = 20;
            this.txtgrowernamesearch.Name = "txtgrowernamesearch";
            this.san_form1.Setrequiered(this.txtgrowernamesearch, false);
            this.san_form1.Setserial(this.txtgrowernamesearch, 0);
            this.txtgrowernamesearch.Size = new System.Drawing.Size(111, 23);
            this.txtgrowernamesearch.TabIndex = 1;
            this.txtgrowernamesearch.TextChanged += new System.EventHandler(this.txtgrowernamesearch_TextChanged);
            // 
            // txtgrowercodesearch
            // 
            this.txtgrowercodesearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtgrowercodesearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtgrowercodesearch.Location = new System.Drawing.Point(41, 99);
            this.txtgrowercodesearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtgrowercodesearch.MaxLength = 9;
            this.txtgrowercodesearch.Name = "txtgrowercodesearch";
            this.san_form1.Setrequiered(this.txtgrowercodesearch, false);
            this.san_form1.Setserial(this.txtgrowercodesearch, 0);
            this.txtgrowercodesearch.Size = new System.Drawing.Size(114, 23);
            this.txtgrowercodesearch.TabIndex = 0;
            this.txtgrowercodesearch.TextChanged += new System.EventHandler(this.txtgrowercodesearch_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(55, 78);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(87, 15);
            this.label3.TabIndex = 73;
            this.label3.Text = "Grower Code :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(172, 78);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(92, 15);
            this.label4.TabIndex = 72;
            this.label4.Text = "Grower Name :";
            // 
            // txtvillnamesearch
            // 
            this.txtvillnamesearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillnamesearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillnamesearch.Location = new System.Drawing.Point(163, 45);
            this.txtvillnamesearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillnamesearch.MaxLength = 20;
            this.txtvillnamesearch.Name = "txtvillnamesearch";
            this.san_form1.Setrequiered(this.txtvillnamesearch, false);
            this.san_form1.Setserial(this.txtvillnamesearch, 0);
            this.txtvillnamesearch.Size = new System.Drawing.Size(111, 23);
            this.txtvillnamesearch.TabIndex = 75;
            this.txtvillnamesearch.TextChanged += new System.EventHandler(this.txtvillnamesearch_TextChanged);
            // 
            // txtvillcodesearch
            // 
            this.txtvillcodesearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtvillcodesearch.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtvillcodesearch.Location = new System.Drawing.Point(41, 45);
            this.txtvillcodesearch.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtvillcodesearch.MaxLength = 9;
            this.txtvillcodesearch.Name = "txtvillcodesearch";
            this.san_form1.Setrequiered(this.txtvillcodesearch, false);
            this.san_form1.Setserial(this.txtvillcodesearch, 0);
            this.txtvillcodesearch.Size = new System.Drawing.Size(114, 23);
            this.txtvillcodesearch.TabIndex = 74;
            this.txtvillcodesearch.TextChanged += new System.EventHandler(this.txtvillcodesearch_TextChanged);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(58, 24);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(81, 15);
            this.label7.TabIndex = 77;
            this.label7.Text = "Village Code :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(175, 24);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(86, 15);
            this.label5.TabIndex = 76;
            this.label5.Text = "Village Name :";
            // 
            // button2
            // 
            this.button2.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.button2.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(254, 177);
            this.button2.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(8, 0, 1, 0);
            this.san_form1.Setrequiered(this.button2, false);
            this.san_form1.Setserial(this.button2, 0);
            this.button2.Size = new System.Drawing.Size(60, 35);
            this.button2.TabIndex = 71;
            this.button2.Text = "&Exit";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // p_main
            // 
            this.p_main.BackColor = System.Drawing.Color.White;
            this.p_main.Controls.Add(this.panel2);
            this.p_main.Location = new System.Drawing.Point(38, 60);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(849, 479);
            this.p_main.TabIndex = 40;
            // 
            // GrowerMaster
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 14F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(928, 569);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GrowerMaster";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Grower Master";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.ModeOfSupply_FormClosed);
            this.Load += new System.EventHandler(this.VillageMaster_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.panel2.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gv_dispaly)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.p_main.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label1;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private UserManagement.UserActions userActions1;
        private System.Windows.Forms.Panel p_main;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtvillcodesearch;
        private System.Windows.Forms.TextBox txtvillnamesearch;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtgrowercodesearch;
        private System.Windows.Forms.TextBox txtgrowernamesearch;
        private System.Windows.Forms.DataGridView gv_dispaly;
    }
}