namespace CaneDevelopment.UserManagement
{
    partial class ChangePassword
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
            this.p_main = new sql_san.information_panel();
            this.lblConformPasswordError = new System.Windows.Forms.Label();
            this.lblNewPasswordError = new System.Windows.Forms.Label();
            this.pbNewPassword = new System.Windows.Forms.PictureBox();
            this.pbConformPassword = new System.Windows.Forms.PictureBox();
            this.pbMobileNumber = new System.Windows.Forms.PictureBox();
            this.pbOldPassword = new System.Windows.Forms.PictureBox();
            this.tUserName = new System.Windows.Forms.TextBox();
            this.tConformPassword = new System.Windows.Forms.TextBox();
            this.tNewPassword = new System.Windows.Forms.TextBox();
            this.tMobileNumber = new System.Windows.Forms.TextBox();
            this.tOldPassword = new System.Windows.Forms.TextBox();
            this.tUserID = new System.Windows.Forms.TextBox();
            this.btnChangePassword = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.san_form1 = new sql_san.san_form(this.components);
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.p_main.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbNewPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConformPassword)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMobileNumber)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbOldPassword)).BeginInit();
            this.SuspendLayout();
            // 
            // p_main
            // 
            this.p_main.AutoScroll = true;
            this.p_main.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.p_main.Controls.Add(this.lblConformPasswordError);
            this.p_main.Controls.Add(this.lblNewPasswordError);
            this.p_main.Controls.Add(this.pbNewPassword);
            this.p_main.Controls.Add(this.pbConformPassword);
            this.p_main.Controls.Add(this.pbMobileNumber);
            this.p_main.Controls.Add(this.pbOldPassword);
            this.p_main.Controls.Add(this.tUserName);
            this.p_main.Controls.Add(this.tConformPassword);
            this.p_main.Controls.Add(this.tNewPassword);
            this.p_main.Controls.Add(this.tMobileNumber);
            this.p_main.Controls.Add(this.tOldPassword);
            this.p_main.Controls.Add(this.tUserID);
            this.p_main.Controls.Add(this.btnChangePassword);
            this.p_main.Controls.Add(this.label6);
            this.p_main.Controls.Add(this.label5);
            this.p_main.Controls.Add(this.label4);
            this.p_main.Controls.Add(this.label3);
            this.p_main.Controls.Add(this.label2);
            this.p_main.Font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_background = System.Drawing.Color.Black;
            this.p_main.head_font = new System.Drawing.Font("Arial Narrow", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.p_main.head_forecolor = System.Drawing.Color.White;
            this.p_main.head_height = 25;
            this.p_main.head_in_centre = false;
            this.p_main.head_text = "User Change Password";
            this.p_main.Location = new System.Drawing.Point(83, 54);
            this.p_main.Name = "p_main";
            this.san_form1.Setrequiered(this.p_main, false);
            this.san_form1.Setserial(this.p_main, 0);
            this.p_main.Size = new System.Drawing.Size(521, 259);
            this.p_main.TabIndex = 1;
            // 
            // lblConformPasswordError
            // 
            this.lblConformPasswordError.AutoSize = true;
            this.lblConformPasswordError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConformPasswordError.ForeColor = System.Drawing.Color.DarkRed;
            this.lblConformPasswordError.Location = new System.Drawing.Point(201, 199);
            this.lblConformPasswordError.Name = "lblConformPasswordError";
            this.san_form1.Setrequiered(this.lblConformPasswordError, false);
            this.san_form1.Setserial(this.lblConformPasswordError, 0);
            this.lblConformPasswordError.Size = new System.Drawing.Size(0, 16);
            this.lblConformPasswordError.TabIndex = 18;
            // 
            // lblNewPasswordError
            // 
            this.lblNewPasswordError.AutoSize = true;
            this.lblNewPasswordError.Font = new System.Drawing.Font("Arial", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPasswordError.ForeColor = System.Drawing.Color.DarkRed;
            this.lblNewPasswordError.Location = new System.Drawing.Point(201, 155);
            this.lblNewPasswordError.Name = "lblNewPasswordError";
            this.san_form1.Setrequiered(this.lblNewPasswordError, false);
            this.san_form1.Setserial(this.lblNewPasswordError, 0);
            this.lblNewPasswordError.Size = new System.Drawing.Size(0, 16);
            this.lblNewPasswordError.TabIndex = 17;
            // 
            // pbNewPassword
            // 
            this.pbNewPassword.Location = new System.Drawing.Point(354, 129);
            this.pbNewPassword.Name = "pbNewPassword";
            this.san_form1.Setrequiered(this.pbNewPassword, false);
            this.san_form1.Setserial(this.pbNewPassword, 0);
            this.pbNewPassword.Size = new System.Drawing.Size(28, 21);
            this.pbNewPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbNewPassword.TabIndex = 16;
            this.pbNewPassword.TabStop = false;
            this.toolTip1.SetToolTip(this.pbNewPassword, "New Password and Conform Password Matched");
            // 
            // pbConformPassword
            // 
            this.pbConformPassword.Location = new System.Drawing.Point(354, 174);
            this.pbConformPassword.Name = "pbConformPassword";
            this.san_form1.Setrequiered(this.pbConformPassword, false);
            this.san_form1.Setserial(this.pbConformPassword, 0);
            this.pbConformPassword.Size = new System.Drawing.Size(28, 21);
            this.pbConformPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbConformPassword.TabIndex = 15;
            this.pbConformPassword.TabStop = false;
            this.toolTip1.SetToolTip(this.pbConformPassword, "New Password and Conform Password Matched");
            // 
            // pbMobileNumber
            // 
            this.pbMobileNumber.Location = new System.Drawing.Point(354, 102);
            this.pbMobileNumber.Name = "pbMobileNumber";
            this.san_form1.Setrequiered(this.pbMobileNumber, false);
            this.san_form1.Setserial(this.pbMobileNumber, 0);
            this.pbMobileNumber.Size = new System.Drawing.Size(28, 21);
            this.pbMobileNumber.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbMobileNumber.TabIndex = 14;
            this.pbMobileNumber.TabStop = false;
            this.toolTip1.SetToolTip(this.pbMobileNumber, "Mobile Number Currect");
            // 
            // pbOldPassword
            // 
            this.pbOldPassword.Location = new System.Drawing.Point(354, 74);
            this.pbOldPassword.Name = "pbOldPassword";
            this.san_form1.Setrequiered(this.pbOldPassword, false);
            this.san_form1.Setserial(this.pbOldPassword, 0);
            this.pbOldPassword.Size = new System.Drawing.Size(28, 21);
            this.pbOldPassword.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pbOldPassword.TabIndex = 13;
            this.pbOldPassword.TabStop = false;
            this.toolTip1.SetToolTip(this.pbOldPassword, "Old Password Currect");
            // 
            // tUserName
            // 
            this.tUserName.Enabled = false;
            this.tUserName.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tUserName.Location = new System.Drawing.Point(276, 45);
            this.tUserName.Name = "tUserName";
            this.san_form1.Setrequiered(this.tUserName, false);
            this.san_form1.Setserial(this.tUserName, 0);
            this.tUserName.Size = new System.Drawing.Size(193, 23);
            this.tUserName.TabIndex = 12;
            // 
            // tConformPassword
            // 
            this.tConformPassword.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tConformPassword.Location = new System.Drawing.Point(201, 173);
            this.tConformPassword.Name = "tConformPassword";
            this.tConformPassword.PasswordChar = '*';
            this.san_form1.Setrequiered(this.tConformPassword, false);
            this.san_form1.Setserial(this.tConformPassword, 0);
            this.tConformPassword.Size = new System.Drawing.Size(146, 23);
            this.tConformPassword.TabIndex = 11;
            this.tConformPassword.Leave += new System.EventHandler(this.tConformPassword_Leave);
            // 
            // tNewPassword
            // 
            this.tNewPassword.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tNewPassword.Location = new System.Drawing.Point(201, 129);
            this.tNewPassword.Name = "tNewPassword";
            this.tNewPassword.PasswordChar = '*';
            this.san_form1.Setrequiered(this.tNewPassword, false);
            this.san_form1.Setserial(this.tNewPassword, 0);
            this.tNewPassword.Size = new System.Drawing.Size(146, 23);
            this.tNewPassword.TabIndex = 10;
            this.tNewPassword.Leave += new System.EventHandler(this.tNedPassword_Leave);
            // 
            // tMobileNumber
            // 
            this.tMobileNumber.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tMobileNumber.Location = new System.Drawing.Point(201, 101);
            this.tMobileNumber.Name = "tMobileNumber";
            this.san_form1.Setrequiered(this.tMobileNumber, false);
            this.san_form1.Setserial(this.tMobileNumber, 0);
            this.tMobileNumber.Size = new System.Drawing.Size(146, 23);
            this.tMobileNumber.TabIndex = 9;
            this.tMobileNumber.Leave += new System.EventHandler(this.tMobileNumber_Leave);
            // 
            // tOldPassword
            // 
            this.tOldPassword.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tOldPassword.Location = new System.Drawing.Point(201, 73);
            this.tOldPassword.Name = "tOldPassword";
            this.tOldPassword.PasswordChar = '*';
            this.san_form1.Setrequiered(this.tOldPassword, false);
            this.san_form1.Setserial(this.tOldPassword, 0);
            this.tOldPassword.Size = new System.Drawing.Size(146, 23);
            this.tOldPassword.TabIndex = 8;
            this.tOldPassword.Leave += new System.EventHandler(this.tOldPassword_Leave);
            // 
            // tUserID
            // 
            this.tUserID.Enabled = false;
            this.tUserID.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tUserID.Location = new System.Drawing.Point(201, 45);
            this.tUserID.Name = "tUserID";
            this.san_form1.Setrequiered(this.tUserID, false);
            this.san_form1.Setserial(this.tUserID, 0);
            this.tUserID.Size = new System.Drawing.Size(74, 23);
            this.tUserID.TabIndex = 7;
            // 
            // btnChangePassword
            // 
            this.btnChangePassword.Location = new System.Drawing.Point(169, 225);
            this.btnChangePassword.Name = "btnChangePassword";
            this.san_form1.Setrequiered(this.btnChangePassword, false);
            this.san_form1.Setserial(this.btnChangePassword, 0);
            this.btnChangePassword.Size = new System.Drawing.Size(192, 29);
            this.btnChangePassword.TabIndex = 6;
            this.btnChangePassword.Text = "Change My Password";
            this.btnChangePassword.UseVisualStyleBackColor = true;
            this.btnChangePassword.Click += new System.EventHandler(this.btnChangePassword_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(46, 102);
            this.label6.Name = "label6";
            this.san_form1.Setrequiered(this.label6, false);
            this.san_form1.Setserial(this.label6, 0);
            this.label6.Size = new System.Drawing.Size(149, 20);
            this.label6.TabIndex = 5;
            this.label6.Text = "Enter Mobile Number :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(60, 174);
            this.label5.Name = "label5";
            this.san_form1.Setrequiered(this.label5, false);
            this.san_form1.Setserial(this.label5, 0);
            this.label5.Size = new System.Drawing.Size(135, 20);
            this.label5.TabIndex = 4;
            this.label5.Text = "Conform Password :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(89, 130);
            this.label4.Name = "label4";
            this.san_form1.Setrequiered(this.label4, false);
            this.san_form1.Setserial(this.label4, 0);
            this.label4.Size = new System.Drawing.Size(106, 20);
            this.label4.TabIndex = 3;
            this.label4.Text = "New Password :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(92, 74);
            this.label3.Name = "label3";
            this.san_form1.Setrequiered(this.label3, false);
            this.san_form1.Setserial(this.label3, 0);
            this.label3.Size = new System.Drawing.Size(103, 20);
            this.label3.TabIndex = 2;
            this.label3.Text = "Old Password :";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(133, 46);
            this.label2.Name = "label2";
            this.san_form1.Setrequiered(this.label2, false);
            this.san_form1.Setserial(this.label2, 0);
            this.label2.Size = new System.Drawing.Size(62, 20);
            this.label2.TabIndex = 1;
            this.label2.Text = "User ID :";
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
            // ChangePassword
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(678, 369);
            this.Controls.Add(this.p_main);
            this.Name = "ChangePassword";
            this.san_form1.Setrequiered(this, false);
            this.san_form1.Setserial(this, 0);
            this.Text = "ChangePassword";
            this.Load += new System.EventHandler(this.ChangePassword_Load);
            this.Controls.SetChildIndex(this.p_main, 0);
            this.p_main.ResumeLayout(false);
            this.p_main.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbNewPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbConformPassword)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbMobileNumber)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbOldPassword)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private sql_san.information_panel p_main;
        private System.Windows.Forms.TextBox tConformPassword;
        private System.Windows.Forms.TextBox tNewPassword;
        private System.Windows.Forms.TextBox tMobileNumber;
        private System.Windows.Forms.TextBox tOldPassword;
        private System.Windows.Forms.TextBox tUserID;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private sql_san.san_form san_form1;
        private System.Windows.Forms.TextBox tUserName;
        private System.Windows.Forms.PictureBox pbConformPassword;
        private System.Windows.Forms.ToolTip toolTip1;
        private System.Windows.Forms.PictureBox pbMobileNumber;
        private System.Windows.Forms.PictureBox pbOldPassword;
        private System.Windows.Forms.PictureBox pbNewPassword;
        private System.Windows.Forms.Label lblConformPasswordError;
        private System.Windows.Forms.Label lblNewPasswordError;
    }
}