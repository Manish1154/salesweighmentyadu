namespace CMS.Reports
{
    partial class CentreWiseMillPurchiSrno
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
            this.txtCentreTo = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCentreFrom = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(133, 101);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 0;
            this.button1.Text = "Process";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // txtCentreTo
            // 
            this.txtCentreTo.BackColor = System.Drawing.SystemColors.Window;
            this.txtCentreTo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreTo.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCentreTo.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCentreTo.Location = new System.Drawing.Point(227, 58);
            this.txtCentreTo.MaxLength = 5;
            this.txtCentreTo.Name = "txtCentreTo";
            this.txtCentreTo.Size = new System.Drawing.Size(75, 23);
            this.txtCentreTo.TabIndex = 92;
            this.txtCentreTo.Text = "99999";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(167, 62);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 14);
            this.label5.TabIndex = 94;
            this.label5.Text = "Center To:";
            // 
            // txtCentreFrom
            // 
            this.txtCentreFrom.BackColor = System.Drawing.SystemColors.Window;
            this.txtCentreFrom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCentreFrom.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtCentreFrom.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtCentreFrom.Location = new System.Drawing.Point(82, 58);
            this.txtCentreFrom.MaxLength = 5;
            this.txtCentreFrom.Name = "txtCentreFrom";
            this.txtCentreFrom.Size = new System.Drawing.Size(75, 23);
            this.txtCentreFrom.TabIndex = 91;
            this.txtCentreFrom.Text = "0";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Calibri", 9F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(10, 62);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(71, 14);
            this.label7.TabIndex = 93;
            this.label7.Text = "Center Form:";
            // 
            // CentreWiseMillPurchiSrno
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(341, 159);
            this.Controls.Add(this.txtCentreTo);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtCentreFrom);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.button1);
            this.Name = "CentreWiseMillPurchiSrno";
            this.Text = "Centre Wise Mill Purchi Srno";
            this.Load += new System.EventHandler(this.CentreWiseMillPurchiSrno_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox txtCentreTo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCentreFrom;
        private System.Windows.Forms.Label label7;
    }
}