namespace CaneDevelopment.UserManagement
{
    partial class UserRole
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserRole));
            sql_san.helpwork helpwork1 = new sql_san.helpwork();
            sql_san.columns columns1 = new sql_san.columns();
            sql_san.columns columns2 = new sql_san.columns();
            sql_san.tables tables1 = new sql_san.tables();
            sql_san.helpwork helpwork2 = new sql_san.helpwork();
            sql_san.columns columns3 = new sql_san.columns();
            sql_san.tables tables2 = new sql_san.tables();
            this.txtUserCode = new System.Windows.Forms.TextBox();
            this.txtRoleGroup = new System.Windows.Forms.TextBox();
            this.p_main = new sql_san.information_panel();
            this.treeUserRoles = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.label3 = new System.Windows.Forms.Label();
            this.chkAllowCreateAction = new System.Windows.Forms.CheckBox();
            this.treeUserAction = new System.Windows.Forms.TreeView();
            this.treeMenuActions = new System.Windows.Forms.TreeView();
            this.label8 = new System.Windows.Forms.Label();
            this.btnSave = new CaneDevelopment.Savebtn();
            this.information_panel2 = new sql_san.information_panel();
            this.lblDiscription = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.btnTransfer = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.p_main.SuspendLayout();
            this.information_panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // txtUserCode
            // 
            this.txtUserCode.Location = new System.Drawing.Point(273, 41);
            this.txtUserCode.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserCode.Name = "txtUserCode";
            this.san_form1.Setrequiered(this.txtUserCode, false);
            this.san_form1.Setserial(this.txtUserCode, 0);
            this.txtUserCode.Size = new System.Drawing.Size(42, 22);
            this.txtUserCode.TabIndex = 4;
            this.txtUserCode.TextChanged += new System.EventHandler(this.txtUserCode_TextChanged);
            this.txtUserCode.Leave += new System.EventHandler(this.txtUserCode_Leave);
            // 
            // txtRoleGroup
            // 
            this.txtRoleGroup.Location = new System.Drawing.Point(273, 71);
            this.txtRoleGroup.Margin = new System.Windows.Forms.Padding(4);
            this.txtRoleGroup.Name = "txtRoleGroup";
            this.san_form1.Setrequiered(this.txtRoleGroup, false);
            this.san_form1.Setserial(this.txtRoleGroup, 0);
            this.txtRoleGroup.Size = new System.Drawing.Size(231, 22);
            this.txtRoleGroup.TabIndex = 6;
            this.txtRoleGroup.Leave += new System.EventHandler(this.txtRoleGroup_Leave);
            // 
            // p_main
            // 
            this.p_main.AutoScroll = true;
            this.p_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_main.Controls.Add(this.treeUserRoles);
            this.p_main.Controls.Add(this.label3);
            this.p_main.Controls.Add(this.chkAllowCreateAction);
            this.p_main.Controls.Add(this.treeUserAction);
            this.p_main.Controls.Add(this.treeMenuActions);
            this.p_main.Controls.Add(this.label8);
            this.p_main.Controls.Add(this.btnSave);
            this.p_main.Controls.Add(this.information_panel2);
            this.p_main.Controls.Add(this.label7);
            this.p_main.Controls.Add(this.btnTransfer);
            this.p_main.Controls.Add(this.label4);
            this.p_main.Controls.Add(this.txtRoleGroup);
            this.p_main.Controls.Add(this.txtUserName);
            this.p_main.Controls.Add(this.txtUserCode);
            this.p_main.Controls.Add(this.label2);
            this.p_main.head_background = System.Drawing.Color.Black;
            this.p_main.head_font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.p_main.head_forecolor = System.Drawing.Color.White;
            this.p_main.head_height = 25;
            this.p_main.head_in_centre = false;
            this.p_main.head_text = "User Role";
            this.p_main.Location = new System.Drawing.Point(13, 35);
            this.p_main.Margin = new System.Windows.Forms.Padding(4);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(1107, 560);
            this.p_main.TabIndex = 0;
            this.p_main.Paint += new System.Windows.Forms.PaintEventHandler(this.p_main_Paint);
            // 
            // treeUserRoles
            // 
            this.treeUserRoles.ImageIndex = 0;
            this.treeUserRoles.ImageList = this.imageList1;
            this.treeUserRoles.Location = new System.Drawing.Point(737, 114);
            this.treeUserRoles.Name = "treeUserRoles";
            this.san_form1.Setrequiered(this.treeUserRoles, false);
            this.treeUserRoles.SelectedImageIndex = 0;
            this.san_form1.Setserial(this.treeUserRoles, 0);
            this.treeUserRoles.Size = new System.Drawing.Size(365, 440);
            this.treeUserRoles.TabIndex = 26;
            this.treeUserRoles.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeUserRoles_AfterSelect);
            this.treeUserRoles.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treeUserRoles_KeyDown);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "045.png");
            this.imageList1.Images.SetKeyName(1, "047.png");
            this.imageList1.Images.SetKeyName(2, "AddEntry.ico");
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(909, 95);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(87, 16);
            this.label3.TabIndex = 25;
            this.label3.Text = "Old Actions";
            // 
            // chkAllowCreateAction
            // 
            this.chkAllowCreateAction.AutoSize = true;
            this.chkAllowCreateAction.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkAllowCreateAction.Location = new System.Drawing.Point(567, 45);
            this.chkAllowCreateAction.Name = "chkAllowCreateAction";
            this.san_form1.Setrequiered(this.chkAllowCreateAction, false);
            this.san_form1.Setserial(this.chkAllowCreateAction, 0);
            this.chkAllowCreateAction.Size = new System.Drawing.Size(230, 23);
            this.chkAllowCreateAction.TabIndex = 23;
            this.chkAllowCreateAction.Text = "Allow To Create More Actions";
            this.chkAllowCreateAction.UseVisualStyleBackColor = true;
            // 
            // treeUserAction
            // 
            this.treeUserAction.ImageIndex = 0;
            this.treeUserAction.ImageList = this.imageList1;
            this.treeUserAction.Location = new System.Drawing.Point(451, 114);
            this.treeUserAction.Name = "treeUserAction";
            this.san_form1.Setrequiered(this.treeUserAction, false);
            this.treeUserAction.SelectedImageIndex = 0;
            this.san_form1.Setserial(this.treeUserAction, 0);
            this.treeUserAction.Size = new System.Drawing.Size(280, 392);
            this.treeUserAction.TabIndex = 22;
            // 
            // treeMenuActions
            // 
            this.treeMenuActions.ImageIndex = 0;
            this.treeMenuActions.ImageList = this.imageList1;
            this.treeMenuActions.Location = new System.Drawing.Point(5, 114);
            this.treeMenuActions.Name = "treeMenuActions";
            this.san_form1.Setrequiered(this.treeMenuActions, false);
            this.treeMenuActions.SelectedImageIndex = 0;
            this.san_form1.Setserial(this.treeMenuActions, 0);
            this.treeMenuActions.Size = new System.Drawing.Size(395, 332);
            this.treeMenuActions.TabIndex = 21;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(218, 44);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.san_form1.Setrequiered(this.label8, false);
            this.san_form1.Setserial(this.label8, 0);
            this.label8.Size = new System.Drawing.Size(49, 16);
            this.label8.TabIndex = 20;
            this.label8.Text = "User :";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(504, 512);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(17, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(199, 36);
            this.btnSave.TabIndex = 19;
            this.btnSave.Text = "Save User Role";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // information_panel2
            // 
            this.information_panel2.AutoScroll = true;
            this.information_panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.information_panel2.Controls.Add(this.lblDiscription);
            this.information_panel2.head_background = System.Drawing.Color.Black;
            this.information_panel2.head_font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.information_panel2.head_forecolor = System.Drawing.Color.White;
            this.information_panel2.head_height = 20;
            this.information_panel2.head_in_centre = false;
            this.information_panel2.head_text = "Action Discription";
            this.information_panel2.Location = new System.Drawing.Point(5, 449);
            this.information_panel2.Name = "information_panel2";
            this.san_form1.Setrequiered(this.information_panel2, false);
            this.san_form1.Setserial(this.information_panel2, 0);
            this.information_panel2.Size = new System.Drawing.Size(395, 107);
            this.information_panel2.TabIndex = 18;
            // 
            // lblDiscription
            // 
            this.lblDiscription.AutoSize = true;
            this.lblDiscription.Location = new System.Drawing.Point(8, 26);
            this.lblDiscription.Name = "lblDiscription";
            this.san_form1.Setrequiered(this.lblDiscription, false);
            this.san_form1.Setserial(this.lblDiscription, 0);
            this.lblDiscription.Size = new System.Drawing.Size(71, 16);
            this.lblDiscription.TabIndex = 1;
            this.lblDiscription.Text = "Discription";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(534, 95);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.san_form1.Setrequiered(this.label7, false);
            this.san_form1.Setserial(this.label7, 0);
            this.label7.Size = new System.Drawing.Size(96, 16);
            this.label7.TabIndex = 17;
            this.label7.Text = "User Actions";
            // 
            // btnTransfer
            // 
            this.btnTransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTransfer.Image = global::CaneDevelopment.Properties.Resources._142;
            this.btnTransfer.Location = new System.Drawing.Point(406, 274);
            this.btnTransfer.Name = "btnTransfer";
            this.san_form1.Setrequiered(this.btnTransfer, false);
            this.san_form1.Setserial(this.btnTransfer, 0);
            this.btnTransfer.Size = new System.Drawing.Size(42, 41);
            this.btnTransfer.TabIndex = 15;
            this.btnTransfer.UseVisualStyleBackColor = true;
            this.btnTransfer.Click += new System.EventHandler(this.button1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(73, 95);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(53, 16);
            this.label4.TabIndex = 9;
            this.label4.Text = "Menus";
            // 
            // txtUserName
            // 
            this.txtUserName.Location = new System.Drawing.Point(323, 41);
            this.txtUserName.Margin = new System.Windows.Forms.Padding(4);
            this.txtUserName.Name = "txtUserName";
            this.san_form1.Setrequiered(this.txtUserName, false);
            this.san_form1.Setserial(this.txtUserName, 0);
            this.txtUserName.Size = new System.Drawing.Size(181, 22);
            this.txtUserName.TabIndex = 5;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(170, 74);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(95, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Role Group :";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(96, 50);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(41, 16);
            this.label1.TabIndex = 1;
            this.label1.Text = "User";
            // 
            // san_form1
            // 
            this.san_form1.check_exist = null;
            this.san_form1.current_form = this;
            this.san_form1.delete_work = null;
            this.san_form1.DirectFormFill = null;
            this.san_form1.fill_formgrid = null;
            this.san_form1.form_validation = null;
            helpwork1.Click_On_Control = null;
            helpwork1.col_text = null;
            helpwork1.column_index = 0;
            columns1.alias_name = null;
            columns1.column_as = null;
            columns1.column_name = "u_code";
            columns2.alias_name = null;
            columns2.column_as = null;
            columns2.column_name = "u_name";
            helpwork1.columns = new sql_san.columns[] {
        columns1,
        columns2};
            helpwork1.current_control = this.txtUserCode;
            helpwork1.custom_list = null;
            helpwork1.Default_key = false;
            helpwork1.fill_control = null;
            helpwork1.group_by = null;
            helpwork1.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork1.Next_control = null;
            helpwork1.On_key = System.Windows.Forms.Keys.F1;
            helpwork1.order_by = null;
            helpwork1.search_on_index = 1;
            helpwork1.sql_con = 0;
            tables1.alias_name = null;
            tables1.on_column = null;
            tables1.on_palias = null;
            tables1.on_pcolumn = null;
            tables1.table_name = "users";
            helpwork1.table_name = new sql_san.tables[] {
        tables1};
            helpwork1.whercandi = null;
            helpwork2.Click_On_Control = null;
            helpwork2.col_text = null;
            helpwork2.column_index = 0;
            columns3.alias_name = null;
            columns3.column_as = null;
            columns3.column_name = "groupname";
            helpwork2.columns = new sql_san.columns[] {
        columns3};
            helpwork2.current_control = this.txtRoleGroup;
            helpwork2.custom_list = null;
            helpwork2.Default_key = false;
            helpwork2.fill_control = null;
            helpwork2.group_by = null;
            helpwork2.Help_Show_On = sql_san.helpwork.HelpShowOn.none;
            helpwork2.Next_control = null;
            helpwork2.On_key = System.Windows.Forms.Keys.F1;
            helpwork2.order_by = null;
            helpwork2.search_on_index = 0;
            helpwork2.sql_con = 0;
            tables2.alias_name = null;
            tables2.on_column = null;
            tables2.on_palias = null;
            tables2.on_pcolumn = null;
            tables2.table_name = "actiongroup";
            helpwork2.table_name = new sql_san.tables[] {
        tables2};
            helpwork2.whercandi = null;
            this.san_form1.helplist = new sql_san.helpwork[] {
        helpwork1,
        helpwork2};
            this.san_form1.is_closeonescape = true;
            this.san_form1.mdichildcalls = null;
            this.san_form1.mdiparent = null;
            this.san_form1.num_fields = null;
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
            // UserRole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1186, 729);
            this.Controls.Add(this.p_main);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "UserRole";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "UserRole";
            this.Load += new System.EventHandler(this.UserRole_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            this.information_panel2.ResumeLayout(false);
            this.information_panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private sql_san.information_panel p_main;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtRoleGroup;
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtUserCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnTransfer;
        private System.Windows.Forms.Label label7;
        private sql_san.information_panel information_panel2;
        private System.Windows.Forms.Label lblDiscription;
        private Savebtn btnSave;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TreeView treeUserAction;
        private System.Windows.Forms.TreeView treeMenuActions;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.CheckBox chkAllowCreateAction;
        private UserActions userActions1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TreeView treeUserRoles;
    }
}