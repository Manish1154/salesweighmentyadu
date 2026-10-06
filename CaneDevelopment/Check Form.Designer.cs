namespace CaneDevelopment
{
    partial class Check_Form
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
            this.button1 = new System.Windows.Forms.Button();
            this.txtB1 = new System.Windows.Forms.TextBox();
            this.txtB2 = new System.Windows.Forms.TextBox();
            this.txtB3 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(100, 111);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(104, 38);
            this.button1.TabIndex = 0;
            this.button1.Text = "Print";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtB1
            // 
            this.txtB1.Location = new System.Drawing.Point(12, 26);
            this.txtB1.Name = "txtB1";
            this.txtB1.Size = new System.Drawing.Size(86, 20);
            this.txtB1.TabIndex = 1;
            // 
            // txtB2
            // 
            this.txtB2.Location = new System.Drawing.Point(118, 26);
            this.txtB2.Name = "txtB2";
            this.txtB2.Size = new System.Drawing.Size(86, 20);
            this.txtB2.TabIndex = 2;
            // 
            // txtB3
            // 
            this.txtB3.Location = new System.Drawing.Point(224, 26);
            this.txtB3.Name = "txtB3";
            this.txtB3.Size = new System.Drawing.Size(86, 20);
            this.txtB3.TabIndex = 3;
            // 
            // Check_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(316, 262);
            this.Controls.Add(this.txtB3);
            this.Controls.Add(this.txtB2);
            this.Controls.Add(this.txtB1);
            this.Controls.Add(this.button1);
            this.Name = "Check_Form";
            this.Text = "Check_Form";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtB1;
        private System.Windows.Forms.TextBox txtB2;
        private System.Windows.Forms.TextBox txtB3;
    }
}