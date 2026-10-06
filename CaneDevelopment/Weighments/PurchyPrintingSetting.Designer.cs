namespace CaneDevelopment.Tool
{
    partial class PurchyPrintingSetting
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
            this.txtPurchyLines = new System.Windows.Forms.TextBox();
            this.san_form1 = new sql_san.san_form(this.components);
            this.information_panel1 = new sql_san.information_panel();
            this.btnNewDesign = new CaneDevelopment.Savebtn();
            this.propertyGrid1 = new System.Windows.Forms.PropertyGrid();
            this.listDataColumns = new System.Windows.Forms.ListBox();
            this.p_main1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.headinglabel1 = new VibrantLib.Controls.headinglabel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtpurchyperpage = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btnLoad = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.p_main1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtPurchyLines
            // 
            this.txtPurchyLines.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPurchyLines.Location = new System.Drawing.Point(443, 38);
            this.txtPurchyLines.MaxLength = 2;
            this.txtPurchyLines.Name = "txtPurchyLines";
            this.san_form1.Setrequiered(this.txtPurchyLines, false);
            this.san_form1.Setserial(this.txtPurchyLines, 0);
            this.txtPurchyLines.Size = new System.Drawing.Size(36, 23);
            this.txtPurchyLines.TabIndex = 5;
            this.txtPurchyLines.TextChanged += new System.EventHandler(this.txtPurchyLines_TextChanged);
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
            numberfields1.num_control = this.txtPurchyLines;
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
            // information_panel1
            // 
            this.information_panel1.AllowDrop = true;
            this.information_panel1.AutoScroll = true;
            this.information_panel1.BackColor = System.Drawing.Color.White;
            this.information_panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.information_panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.information_panel1.ForeColor = System.Drawing.Color.Black;
            this.information_panel1.head_background = System.Drawing.Color.Black;
            this.information_panel1.head_font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.information_panel1.head_forecolor = System.Drawing.Color.White;
            this.information_panel1.head_height = 25;
            this.information_panel1.head_in_centre = false;
            this.information_panel1.head_text = "Page Design";
            this.information_panel1.Location = new System.Drawing.Point(200, 0);
            this.information_panel1.Name = "information_panel1";
            this.san_form1.Setrequiered(this.information_panel1, false);
            this.san_form1.Setserial(this.information_panel1, 0);
            this.information_panel1.Size = new System.Drawing.Size(607, 325);
            this.information_panel1.TabIndex = 0;
            this.information_panel1.DragDrop += new System.Windows.Forms.DragEventHandler(this.information_panel1_DragDrop);
            this.information_panel1.DragEnter += new System.Windows.Forms.DragEventHandler(this.information_panel1_DragEnter);
            // 
            // btnNewDesign
            // 
            this.btnNewDesign.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNewDesign.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNewDesign.Image = global::CaneDevelopment.Properties.Resources.document_a4_new;
            this.btnNewDesign.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNewDesign.Location = new System.Drawing.Point(-11, 10);
            this.btnNewDesign.Name = "btnNewDesign";
            this.btnNewDesign.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnNewDesign, false);
            this.san_form1.Setserial(this.btnNewDesign, 0);
            this.btnNewDesign.Size = new System.Drawing.Size(119, 25);
            this.btnNewDesign.TabIndex = 3;
            this.btnNewDesign.Text = "New Design";
            this.btnNewDesign.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNewDesign.UseVisualStyleBackColor = true;
            this.btnNewDesign.Visible = false;
            this.btnNewDesign.Click += new System.EventHandler(this.btnNewDesign_Click);
            // 
            // propertyGrid1
            // 
            this.propertyGrid1.Dock = System.Windows.Forms.DockStyle.Right;
            this.propertyGrid1.LineColor = System.Drawing.SystemColors.ControlDark;
            this.propertyGrid1.Location = new System.Drawing.Point(807, 0);
            this.propertyGrid1.Name = "propertyGrid1";
            this.san_form1.Setrequiered(this.propertyGrid1, false);
            this.san_form1.Setserial(this.propertyGrid1, 0);
            this.propertyGrid1.Size = new System.Drawing.Size(217, 325);
            this.propertyGrid1.TabIndex = 1;
            this.propertyGrid1.PropertyValueChanged += new System.Windows.Forms.PropertyValueChangedEventHandler(this.propertyGrid1_PropertyValueChanged);
            // 
            // listDataColumns
            // 
            this.listDataColumns.AllowDrop = true;
            this.listDataColumns.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listDataColumns.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.listDataColumns.FormattingEnabled = true;
            this.listDataColumns.ItemHeight = 16;
            this.listDataColumns.Location = new System.Drawing.Point(0, 18);
            this.listDataColumns.Name = "listDataColumns";
            this.san_form1.Setrequiered(this.listDataColumns, false);
            this.san_form1.Setserial(this.listDataColumns, 0);
            this.listDataColumns.Size = new System.Drawing.Size(200, 307);
            this.listDataColumns.TabIndex = 2;
            this.listDataColumns.MouseDown += new System.Windows.Forms.MouseEventHandler(this.listDataColumns_MouseDown);
            // 
            // p_main1
            // 
            this.p_main1.Controls.Add(this.information_panel1);
            this.p_main1.Controls.Add(this.panel2);
            this.p_main1.Controls.Add(this.propertyGrid1);
            this.p_main1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.p_main1.Location = new System.Drawing.Point(0, 87);
            this.p_main1.Name = "p_main1";
            this.san_form1.Setrequiered(this.p_main1, false);
            this.san_form1.Setserial(this.p_main1, 0);
            this.p_main1.Size = new System.Drawing.Size(1024, 325);
            this.p_main1.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.listDataColumns);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel2.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.san_form1.Setrequiered(this.panel2, false);
            this.san_form1.Setserial(this.panel2, 0);
            this.panel2.Size = new System.Drawing.Size(200, 325);
            this.panel2.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(200, 18);
            this.label2.TabIndex = 3;
            this.label2.Text = "Field Columns";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // headinglabel1
            // 
            this.headinglabel1.AllowDrop = true;
            this.headinglabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headinglabel1.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headinglabel1.Location = new System.Drawing.Point(10, 10);
            this.headinglabel1.Margin = new System.Windows.Forms.Padding(15);
            this.headinglabel1.Name = "headinglabel1";
            this.san_form1.Setrequiered(this.headinglabel1, false);
            this.san_form1.Setserial(this.headinglabel1, 0);
            this.headinglabel1.Size = new System.Drawing.Size(1004, 39);
            this.headinglabel1.TabIndex = 0;
            this.headinglabel1.Text = "Purchy Format Setting";
            this.headinglabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.headinglabel1.Click += new System.EventHandler(this.headinglabel1_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(347, 41);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(91, 16);
            this.label3.TabIndex = 6;
            this.label3.Text = "Purchy Lines";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(15, 16);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(116, 16);
            this.label4.TabIndex = 8;
            this.label4.Text = "Purchy per page";
            this.label4.Visible = false;
            // 
            // txtpurchyperpage
            // 
            this.txtpurchyperpage.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpurchyperpage.Location = new System.Drawing.Point(133, 13);
            this.txtpurchyperpage.MaxLength = 2;
            this.txtpurchyperpage.Name = "txtpurchyperpage";
            this.san_form1.Setrequiered(this.txtpurchyperpage, false);
            this.san_form1.Setserial(this.txtpurchyperpage, 0);
            this.txtpurchyperpage.Size = new System.Drawing.Size(36, 23);
            this.txtpurchyperpage.TabIndex = 7;
            this.txtpurchyperpage.Visible = false;
            this.txtpurchyperpage.TextChanged += new System.EventHandler(this.txtpurchyperpage_TextChanged);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.button1.Location = new System.Drawing.Point(795, 11);
            this.button1.Name = "button1";
            this.san_form1.Setrequiered(this.button1, false);
            this.san_form1.Setserial(this.button1, 0);
            this.button1.Size = new System.Drawing.Size(119, 25);
            this.button1.TabIndex = 9;
            this.button1.Text = "Save Design";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.Save_Click);
            // 
            // btnLoad
            // 
            this.btnLoad.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnLoad.Location = new System.Drawing.Point(670, 13);
            this.btnLoad.Name = "btnLoad";
            this.san_form1.Setrequiered(this.btnLoad, false);
            this.san_form1.Setserial(this.btnLoad, 0);
            this.btnLoad.Size = new System.Drawing.Size(119, 25);
            this.btnLoad.TabIndex = 9;
            this.btnLoad.Text = "Load Design";
            this.btnLoad.UseVisualStyleBackColor = true;
            this.btnLoad.Click += new System.EventHandler(this.btnLoad_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.Image = global::CaneDevelopment.Properties.Resources.remove;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(235, 13);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Padding = new System.Windows.Forms.Padding(10, 0, 1, 0);
            this.san_form1.Setrequiered(this.btnDelete, false);
            this.san_form1.Setserial(this.btnDelete, 0);
            this.btnDelete.Size = new System.Drawing.Size(119, 25);
            this.btnDelete.TabIndex = 41;
            this.btnDelete.Text = "&Exit";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(200, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "Field Columns";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.AllowDrop = true;
            this.panel1.Controls.Add(this.btnDelete);
            this.panel1.Controls.Add(this.btnLoad);
            this.panel1.Controls.Add(this.button1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.txtpurchyperpage);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.txtPurchyLines);
            this.panel1.Controls.Add(this.btnNewDesign);
            this.panel1.Controls.Add(this.headinglabel1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 28);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(10);
            this.san_form1.Setrequiered(this.panel1, false);
            this.san_form1.Setserial(this.panel1, 0);
            this.panel1.Size = new System.Drawing.Size(1024, 59);
            this.panel1.TabIndex = 4;
            // 
            // PurchyPrintingSetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1024, 412);
            this.Controls.Add(this.p_main1);
            this.Controls.Add(this.panel1);
            this.Name = "PurchyPrintingSetting";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "PurchyPrintingSetting";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.PurchyPrintingSetting_FormClosed);
            this.Load += new System.EventHandler(this.PurchyPrintingSetting_Load);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.p_main1, 0);
            this.p_main1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private sql_san.san_form san_form1;
        private System.Windows.Forms.PropertyGrid propertyGrid1;
        private sql_san.information_panel information_panel1;
        private System.Windows.Forms.Panel p_main1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ListBox listDataColumns;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private VibrantLib.Controls.headinglabel headinglabel1;
        private System.Windows.Forms.Label label2;
        private Savebtn btnNewDesign;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtPurchyLines;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtpurchyperpage;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.Button btnDelete;
    }
}