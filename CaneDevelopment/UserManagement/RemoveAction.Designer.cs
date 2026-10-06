namespace CaneDevelopment.UserManagement
{
    partial class RemoveAction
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RemoveAction));
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.delete1 = new CaneDevelopment.Delete();
            this.txtActionName2 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.chkIsSaveButton = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioWillEnable = new System.Windows.Forms.RadioButton();
            this.radioWillVisible = new System.Windows.Forms.RadioButton();
            this.label7 = new System.Windows.Forms.Label();
            this.txtActionName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtControl = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(132, 4);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(175, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "Remove Action Form";
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.AutoScroll = true;
            this.panel1.Controls.Add(this.delete1);
            this.panel1.Controls.Add(this.txtActionName2);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.chkIsSaveButton);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.txtActionName);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.txtControl);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(446, 281);
            this.panel1.TabIndex = 2;
            // 
            // delete1
            // 
            this.delete1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete1.Image = ((System.Drawing.Image)(resources.GetObject("delete1.Image")));
            this.delete1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.delete1.Location = new System.Drawing.Point(160, 221);
            this.delete1.Name = "delete1";
            this.delete1.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.delete1.Size = new System.Drawing.Size(147, 38);
            this.delete1.TabIndex = 21;
            this.delete1.Text = "Remove Action";
            this.delete1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.delete1.UseVisualStyleBackColor = true;
            this.delete1.Click += new System.EventHandler(this.delete1_Click);
            // 
            // txtActionName2
            // 
            this.txtActionName2.Enabled = false;
            this.txtActionName2.Location = new System.Drawing.Point(137, 94);
            this.txtActionName2.Name = "txtActionName2";
            this.txtActionName2.Size = new System.Drawing.Size(238, 26);
            this.txtActionName2.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(31, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 18);
            this.label2.TabIndex = 20;
            this.label2.Text = "Action Name 2";
            // 
            // chkIsSaveButton
            // 
            this.chkIsSaveButton.AutoSize = true;
            this.chkIsSaveButton.Enabled = false;
            this.chkIsSaveButton.Location = new System.Drawing.Point(96, 183);
            this.chkIsSaveButton.Name = "chkIsSaveButton";
            this.chkIsSaveButton.Size = new System.Drawing.Size(114, 22);
            this.chkIsSaveButton.TabIndex = 4;
            this.chkIsSaveButton.Text = "Is Save Button";
            this.chkIsSaveButton.UseVisualStyleBackColor = true;
            this.chkIsSaveButton.CheckedChanged += new System.EventHandler(this.chkIsSaveButton_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioWillEnable);
            this.groupBox1.Controls.Add(this.radioWillVisible);
            this.groupBox1.Location = new System.Drawing.Point(31, 114);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(362, 41);
            this.groupBox1.TabIndex = 3;
            this.groupBox1.TabStop = false;
            // 
            // radioWillEnable
            // 
            this.radioWillEnable.AutoSize = true;
            this.radioWillEnable.Enabled = false;
            this.radioWillEnable.Location = new System.Drawing.Point(192, 14);
            this.radioWillEnable.Name = "radioWillEnable";
            this.radioWillEnable.Size = new System.Drawing.Size(164, 22);
            this.radioWillEnable.TabIndex = 1;
            this.radioWillEnable.Text = "Will Enable True/False";
            this.radioWillEnable.UseVisualStyleBackColor = true;
            // 
            // radioWillVisible
            // 
            this.radioWillVisible.AutoSize = true;
            this.radioWillVisible.Checked = true;
            this.radioWillVisible.Enabled = false;
            this.radioWillVisible.Location = new System.Drawing.Point(6, 14);
            this.radioWillVisible.Name = "radioWillVisible";
            this.radioWillVisible.Size = new System.Drawing.Size(165, 22);
            this.radioWillVisible.TabIndex = 0;
            this.radioWillVisible.TabStop = true;
            this.radioWillVisible.Text = "Will Visible True/False";
            this.radioWillVisible.UseVisualStyleBackColor = true;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(8, 158);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(406, 23);
            this.label7.TabIndex = 15;
            this.label7.Text = "____________________________________________";
            // 
            // txtActionName
            // 
            this.txtActionName.Enabled = false;
            this.txtActionName.Location = new System.Drawing.Point(137, 62);
            this.txtActionName.Name = "txtActionName";
            this.txtActionName.Size = new System.Drawing.Size(238, 26);
            this.txtActionName.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(41, 66);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(87, 18);
            this.label6.TabIndex = 9;
            this.label6.Text = "Action Name";
            // 
            // txtControl
            // 
            this.txtControl.Enabled = false;
            this.txtControl.Location = new System.Drawing.Point(137, 30);
            this.txtControl.Name = "txtControl";
            this.txtControl.Size = new System.Drawing.Size(238, 26);
            this.txtControl.TabIndex = 0;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(34, 34);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 18);
            this.label5.TabIndex = 4;
            this.label5.Text = "Control Name";
            // 
            // RemoveAction
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(470, 299);
            this.Controls.Add(this.panel1);
            this.Name = "RemoveAction";
            this.Text = "RemoveAction";
            this.Load += new System.EventHandler(this.RemoveAction_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.CheckBox chkIsSaveButton;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioWillEnable;
        private System.Windows.Forms.RadioButton radioWillVisible;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox txtActionName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtControl;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtActionName2;
        private System.Windows.Forms.Label label2;
        private Delete delete1;
    }
}