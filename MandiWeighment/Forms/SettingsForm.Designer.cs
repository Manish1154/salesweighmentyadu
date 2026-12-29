namespace MandiWeighment.Forms
{
    partial class SettingsForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.GroupBox ftpGroup;
        private System.Windows.Forms.Label urlLabel;
        private System.Windows.Forms.Label userLabel;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.Label warningLabel;
        private System.Windows.Forms.TextBox url;
        private System.Windows.Forms.TextBox user;
        private System.Windows.Forms.TextBox password;
        private System.Windows.Forms.CheckBox tls;
        private System.Windows.Forms.Button test;
        private System.Windows.Forms.Button save;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.ftpGroup = new System.Windows.Forms.GroupBox();
            this.urlLabel = new System.Windows.Forms.Label();
            this.userLabel = new System.Windows.Forms.Label();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.warningLabel = new System.Windows.Forms.Label();
            this.url = new System.Windows.Forms.TextBox();
            this.user = new System.Windows.Forms.TextBox();
            this.password = new System.Windows.Forms.TextBox();
            this.tls = new System.Windows.Forms.CheckBox();
            this.test = new System.Windows.Forms.Button();
            this.save = new System.Windows.Forms.Button();
            this.ftpGroup.SuspendLayout();
            this.SuspendLayout();
            this.ftpGroup.Controls.Add(this.urlLabel);
            this.ftpGroup.Controls.Add(this.userLabel);
            this.ftpGroup.Controls.Add(this.passwordLabel);
            this.ftpGroup.Controls.Add(this.warningLabel);
            this.ftpGroup.Controls.Add(this.url);
            this.ftpGroup.Controls.Add(this.user);
            this.ftpGroup.Controls.Add(this.password);
            this.ftpGroup.Controls.Add(this.tls);
            this.ftpGroup.Controls.Add(this.test);
            this.ftpGroup.Controls.Add(this.save);
            this.ftpGroup.Location = new System.Drawing.Point(12, 12);
            this.ftpGroup.Name = "ftpGroup";
            this.ftpGroup.Size = new System.Drawing.Size(526, 230);
            this.ftpGroup.TabIndex = 0;
            this.ftpGroup.TabStop = false;
            this.ftpGroup.Text = "FTP Configuration";
            this.urlLabel.AutoSize = true;
            this.urlLabel.Location = new System.Drawing.Point(16, 33);
            this.urlLabel.Name = "urlLabel";
            this.urlLabel.Text = "FTP URL";
            this.userLabel.AutoSize = true;
            this.userLabel.Location = new System.Drawing.Point(16, 68);
            this.userLabel.Name = "userLabel";
            this.userLabel.Text = "Username";
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Location = new System.Drawing.Point(16, 103);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Text = "Password";
            this.url.Location = new System.Drawing.Point(120, 30);
            this.url.MaxLength = 2048;
            this.url.Name = "url";
            this.url.Size = new System.Drawing.Size(385, 23);
            this.url.TabIndex = 0;
            this.user.Location = new System.Drawing.Point(120, 65);
            this.user.MaxLength = 256;
            this.user.Name = "user";
            this.user.Size = new System.Drawing.Size(385, 23);
            this.user.TabIndex = 1;
            this.password.Location = new System.Drawing.Point(120, 100);
            this.password.MaxLength = 256;
            this.password.Name = "password";
            this.password.Size = new System.Drawing.Size(385, 23);
            this.password.TabIndex = 2;
            this.password.UseSystemPasswordChar = true;
            this.tls.AutoSize = true;
            this.tls.Checked = true;
            this.tls.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tls.Location = new System.Drawing.Point(120, 132);
            this.tls.Name = "tls";
            this.tls.TabIndex = 3;
            this.tls.Text = "Use explicit FTPS (TLS)";
            this.test.Location = new System.Drawing.Point(120, 160);
            this.test.Name = "test";
            this.test.Size = new System.Drawing.Size(125, 28);
            this.test.TabIndex = 4;
            this.test.Text = "Test connection";
            this.test.Click += new System.EventHandler(this.Test_Click);
            this.save.Location = new System.Drawing.Point(255, 160);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(85, 28);
            this.save.TabIndex = 5;
            this.save.Text = "Save";
            this.save.Click += new System.EventHandler(this.Save_Click);
            this.warningLabel.AutoSize = true;
            this.warningLabel.Location = new System.Drawing.Point(16, 200);
            this.warningLabel.Name = "warningLabel";
            this.warningLabel.Text = "Password is unencrypted in SQL. Plain FTP also sends it unencrypted.";
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 255);
            this.Controls.Add(this.ftpGroup);
            this.Name = "SettingsForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings";
            this.Load += new System.EventHandler(this.Form_Load);
            this.ftpGroup.ResumeLayout(false);
            this.ftpGroup.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
