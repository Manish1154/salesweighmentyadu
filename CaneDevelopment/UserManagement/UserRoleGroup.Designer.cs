namespace CaneDevelopment.UserManagement
{
    partial class UserRoleGroup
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UserRoleGroup));
            this.btnSwift = new System.Windows.Forms.Button();
            this.infoActionDiscription = new sql_san.information_panel();
            this.lblDiscription = new System.Windows.Forms.Label();
            this.headinglabel1 = new VibrantLib.Controls.headinglabel();
            this.headinglabel4 = new VibrantLib.Controls.headinglabel();
            this.btnSave = new CaneDevelopment.Savebtn();
            this.label1 = new System.Windows.Forms.Label();
            this.txtUserGroup = new System.Windows.Forms.TextBox();
            this.p_main = new sql_san.information_panel();
            this.savebtn1 = new CaneDevelopment.Savebtn();
            this.treegroupactions = new System.Windows.Forms.TreeView();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.headinglabel3 = new VibrantLib.Controls.headinglabel();
            this.listRoleGroup = new System.Windows.Forms.ListBox();
            this.treeUserAction = new System.Windows.Forms.TreeView();
            this.treeActions = new System.Windows.Forms.TreeView();
            this.headinglabel2 = new VibrantLib.Controls.headinglabel();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.san_form1 = new sql_san.san_form(this.components);
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.infoActionDiscription.SuspendLayout();
            this.p_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnSwift
            // 
            this.btnSwift.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSwift.Image = global::CaneDevelopment.Properties.Resources._142;
            this.btnSwift.Location = new System.Drawing.Point(386, 238);
            this.btnSwift.Name = "btnSwift";
            this.san_form1.Setrequiered(this.btnSwift, false);
            this.san_form1.Setserial(this.btnSwift, 0);
            this.btnSwift.Size = new System.Drawing.Size(54, 41);
            this.btnSwift.TabIndex = 3;
            this.btnSwift.UseVisualStyleBackColor = true;
            this.btnSwift.Click += new System.EventHandler(this.btnSwift_Click);
            // 
            // infoActionDiscription
            // 
            this.infoActionDiscription.AutoScroll = true;
            this.infoActionDiscription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.infoActionDiscription.Controls.Add(this.lblDiscription);
            this.infoActionDiscription.head_background = System.Drawing.Color.Black;
            this.infoActionDiscription.head_font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.infoActionDiscription.head_forecolor = System.Drawing.Color.White;
            this.infoActionDiscription.head_height = 20;
            this.infoActionDiscription.head_in_centre = false;
            this.infoActionDiscription.head_text = "Action Discription";
            this.infoActionDiscription.Location = new System.Drawing.Point(142, 429);
            this.infoActionDiscription.Name = "infoActionDiscription";
            this.san_form1.Setrequiered(this.infoActionDiscription, false);
            this.san_form1.Setserial(this.infoActionDiscription, 0);
            this.infoActionDiscription.Size = new System.Drawing.Size(244, 107);
            this.infoActionDiscription.TabIndex = 5;
            // 
            // lblDiscription
            // 
            this.lblDiscription.AutoSize = true;
            this.lblDiscription.Location = new System.Drawing.Point(8, 26);
            this.lblDiscription.Name = "lblDiscription";
            this.san_form1.Setrequiered(this.lblDiscription, false);
            this.san_form1.Setserial(this.lblDiscription, 0);
            this.lblDiscription.Size = new System.Drawing.Size(65, 15);
            this.lblDiscription.TabIndex = 1;
            this.lblDiscription.Text = "Discription";
            // 
            // headinglabel1
            // 
            this.headinglabel1.AutoSize = true;
            this.headinglabel1.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headinglabel1.Location = new System.Drawing.Point(236, 67);
            this.headinglabel1.Name = "headinglabel1";
            this.san_form1.Setrequiered(this.headinglabel1, false);
            this.san_form1.Setserial(this.headinglabel1, 0);
            this.headinglabel1.Size = new System.Drawing.Size(63, 26);
            this.headinglabel1.TabIndex = 6;
            this.headinglabel1.Text = "Menu";
            // 
            // headinglabel4
            // 
            this.headinglabel4.AutoSize = true;
            this.headinglabel4.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headinglabel4.Location = new System.Drawing.Point(502, 67);
            this.headinglabel4.Name = "headinglabel4";
            this.san_form1.Setrequiered(this.headinglabel4, false);
            this.san_form1.Setserial(this.headinglabel4, 0);
            this.headinglabel4.Size = new System.Drawing.Size(121, 26);
            this.headinglabel4.TabIndex = 9;
            this.headinglabel4.Text = "User Actions";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Image = ((System.Drawing.Image)(resources.GetObject("btnSave.Image")));
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(487, 498);
            this.btnSave.Name = "btnSave";
            this.btnSave.Padding = new System.Windows.Forms.Padding(17, 0, 7, 0);
            this.san_form1.Setrequiered(this.btnSave, false);
            this.san_form1.Setserial(this.btnSave, 0);
            this.btnSave.Size = new System.Drawing.Size(168, 38);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Save User Group";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(190, 40);
            this.label1.Name = "label1";
            this.san_form1.Setrequiered(this.label1, false);
            this.san_form1.Setserial(this.label1, 0);
            this.label1.Size = new System.Drawing.Size(135, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Enter User Group :";
            // 
            // txtUserGroup
            // 
            this.txtUserGroup.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtUserGroup.Location = new System.Drawing.Point(325, 38);
            this.txtUserGroup.Name = "txtUserGroup";
            this.san_form1.Setrequiered(this.txtUserGroup, false);
            this.san_form1.Setserial(this.txtUserGroup, 0);
            this.txtUserGroup.Size = new System.Drawing.Size(166, 22);
            this.txtUserGroup.TabIndex = 13;
            // 
            // p_main
            // 
            this.p_main.AutoScroll = true;
            this.p_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_main.Controls.Add(this.savebtn1);
            this.p_main.Controls.Add(this.treegroupactions);
            this.p_main.Controls.Add(this.headinglabel3);
            this.p_main.Controls.Add(this.listRoleGroup);
            this.p_main.Controls.Add(this.treeUserAction);
            this.p_main.Controls.Add(this.treeActions);
            this.p_main.Controls.Add(this.txtUserGroup);
            this.p_main.Controls.Add(this.label1);
            this.p_main.Controls.Add(this.btnSave);
            this.p_main.Controls.Add(this.headinglabel4);
            this.p_main.Controls.Add(this.btnSwift);
            this.p_main.Controls.Add(this.infoActionDiscription);
            this.p_main.Controls.Add(this.headinglabel1);
            this.p_main.Controls.Add(this.headinglabel2);
            this.p_main.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_background = System.Drawing.Color.Black;
            this.p_main.head_font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_forecolor = System.Drawing.Color.White;
            this.p_main.head_height = 25;
            this.p_main.head_in_centre = false;
            this.p_main.head_text = "User Role Group Form";
            this.p_main.Location = new System.Drawing.Point(12, 43);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(1154, 544);
            this.p_main.TabIndex = 14;
            // 
            // savebtn1
            // 
            this.savebtn1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebtn1.Image = global::CaneDevelopment.Properties.Resources.new_small;
            this.savebtn1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.savebtn1.Location = new System.Drawing.Point(497, 34);
            this.savebtn1.Name = "savebtn1";
            this.savebtn1.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.san_form1.Setrequiered(this.savebtn1, false);
            this.san_form1.Setserial(this.savebtn1, 0);
            this.savebtn1.Size = new System.Drawing.Size(79, 30);
            this.savebtn1.TabIndex = 20;
            this.savebtn1.Text = "New";
            this.savebtn1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.savebtn1.UseVisualStyleBackColor = true;
            this.savebtn1.Click += new System.EventHandler(this.savebtn1_Click);
            // 
            // treegroupactions
            // 
            this.treegroupactions.ImageIndex = 0;
            this.treegroupactions.ImageList = this.imageList1;
            this.treegroupactions.Location = new System.Drawing.Point(689, 99);
            this.treegroupactions.Name = "treegroupactions";
            this.san_form1.Setrequiered(this.treegroupactions, false);
            this.treegroupactions.SelectedImageIndex = 0;
            this.san_form1.Setserial(this.treegroupactions, 0);
            this.treegroupactions.Size = new System.Drawing.Size(460, 440);
            this.treegroupactions.TabIndex = 19;
            this.treegroupactions.KeyDown += new System.Windows.Forms.KeyEventHandler(this.treegroupactions_KeyDown);
            // 
            // imageList1
            // 
            this.imageList1.ImageStream = ((System.Windows.Forms.ImageListStreamer)(resources.GetObject("imageList1.ImageStream")));
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            this.imageList1.Images.SetKeyName(0, "045.png");
            this.imageList1.Images.SetKeyName(1, "047.png");
            this.imageList1.Images.SetKeyName(2, "AddEntry.ico");
            // 
            // headinglabel3
            // 
            this.headinglabel3.AutoSize = true;
            this.headinglabel3.Font = new System.Drawing.Font("Calibri", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headinglabel3.Location = new System.Drawing.Point(870, 67);
            this.headinglabel3.Name = "headinglabel3";
            this.san_form1.Setrequiered(this.headinglabel3, false);
            this.san_form1.Setserial(this.headinglabel3, 0);
            this.headinglabel3.Size = new System.Drawing.Size(134, 26);
            this.headinglabel3.TabIndex = 18;
            this.headinglabel3.Text = "Group Actions";
            // 
            // listRoleGroup
            // 
            this.listRoleGroup.FormattingEnabled = true;
            this.listRoleGroup.ItemHeight = 15;
            this.listRoleGroup.Location = new System.Drawing.Point(3, 67);
            this.listRoleGroup.Name = "listRoleGroup";
            this.san_form1.Setrequiered(this.listRoleGroup, false);
            this.san_form1.Setserial(this.listRoleGroup, 0);
            this.listRoleGroup.Size = new System.Drawing.Size(134, 469);
            this.listRoleGroup.TabIndex = 16;
            this.listRoleGroup.SelectedIndexChanged += new System.EventHandler(this.listRoleGroup_SelectedIndexChanged);
            // 
            // treeUserAction
            // 
            this.treeUserAction.ImageIndex = 0;
            this.treeUserAction.ImageList = this.imageList1;
            this.treeUserAction.Location = new System.Drawing.Point(439, 99);
            this.treeUserAction.Name = "treeUserAction";
            this.san_form1.Setrequiered(this.treeUserAction, false);
            this.treeUserAction.SelectedImageIndex = 0;
            this.san_form1.Setserial(this.treeUserAction, 0);
            this.treeUserAction.Size = new System.Drawing.Size(244, 393);
            this.treeUserAction.TabIndex = 15;
            // 
            // treeActions
            // 
            this.treeActions.ImageIndex = 0;
            this.treeActions.ImageList = this.imageList1;
            this.treeActions.Location = new System.Drawing.Point(142, 99);
            this.treeActions.Name = "treeActions";
            this.san_form1.Setrequiered(this.treeActions, false);
            this.treeActions.SelectedImageIndex = 0;
            this.san_form1.Setserial(this.treeActions, 0);
            this.treeActions.Size = new System.Drawing.Size(244, 324);
            this.treeActions.TabIndex = 14;
            this.treeActions.AfterSelect += new System.Windows.Forms.TreeViewEventHandler(this.treeActions_AfterSelect);
            // 
            // headinglabel2
            // 
            this.headinglabel2.AutoSize = true;
            this.headinglabel2.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.headinglabel2.Location = new System.Drawing.Point(27, 45);
            this.headinglabel2.Name = "headinglabel2";
            this.san_form1.Setrequiered(this.headinglabel2, false);
            this.san_form1.Setserial(this.headinglabel2, 0);
            this.headinglabel2.Size = new System.Drawing.Size(92, 19);
            this.headinglabel2.TabIndex = 17;
            this.headinglabel2.Text = "Role Groups";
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
            this.san_form1.helplist = null;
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
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // UserRoleGroup
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1200, 599);
            this.Controls.Add(this.p_main);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.MinimumSize = new System.Drawing.Size(838, 480);
            this.Name = "UserRoleGroup";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "UserRoleGroup";
            this.Load += new System.EventHandler(this.UserRoleGroup_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.infoActionDiscription.ResumeLayout(false);
            this.infoActionDiscription.PerformLayout();
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnSwift;
        private sql_san.information_panel infoActionDiscription;
        private System.Windows.Forms.Label lblDiscription;
        private VibrantLib.Controls.headinglabel headinglabel1;
        private VibrantLib.Controls.headinglabel headinglabel4;
        private Savebtn btnSave;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtUserGroup;
        private sql_san.information_panel p_main;
        private System.Windows.Forms.TreeView treeUserAction;
        private System.Windows.Forms.TreeView treeActions;
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private VibrantLib.Controls.headinglabel headinglabel2;
        private System.Windows.Forms.ListBox listRoleGroup;
        private sql_san.san_form san_form1;
        private UserActions userActions1;
        private VibrantLib.Controls.headinglabel headinglabel3;
        private System.Windows.Forms.TreeView treegroupactions;
        private Savebtn savebtn1;
    }
}