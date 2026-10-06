namespace CaneDevelopment
{
    partial class SplaceScreen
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
            this.label3 = new System.Windows.Forms.Label();  
            this.label4 = new System.Windows.Forms.Label();  
            this.timer1 = new System.Windows.Forms.Timer(this.components);  
            this.SuspendLayout();  
            // 
            // label3
            // 
            this.label3.AutoSize = true;  
            this.label3.BackColor = System.Drawing.Color.Transparent;  
            this.label3.Font = new System.Drawing.Font("Calibri", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));  
            this.label3.ForeColor = System.Drawing.Color.White;  
            this.label3.Location = new System.Drawing.Point(127, 226);  
            this.label3.Name = "label3";  
            this.label3.Size = new System.Drawing.Size(236, 46);  
            this.label3.TabIndex = 3;  
            this.label3.Text = "Designed & Develop By \r\nVibrant It Solutions PVT. LTD.";  
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;  
            // 
            // label4
            // 
            this.label4.AutoSize = true;  
            this.label4.BackColor = System.Drawing.Color.Transparent;  
            this.label4.Font = new System.Drawing.Font("Calibri", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));  
            this.label4.ForeColor = System.Drawing.Color.White;  
            this.label4.Location = new System.Drawing.Point(58, 131);  
            this.label4.Name = "label4";  
            this.label4.Size = new System.Drawing.Size(372, 39);  
            this.label4.TabIndex = 2;  
            this.label4.Text = "Cane Development System";  
            // 
            // timer1
            // 
            this.timer1.Enabled = true;  
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);  
            // 
            // SplaceScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);  
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;  
            this.BackgroundImage = global::CaneDevelopment.Properties.Resources.Canefield;  
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;  
            this.ClientSize = new System.Drawing.Size(483, 351);  
            this.Controls.Add(this.label3);  
            this.Controls.Add(this.label4);  
            this.DoubleBuffered = true;  
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;  
            this.Name = "SplaceScreen";  
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;  
            this.Text = "SplaceScreen";  
            this.Load += new System.EventHandler(this.SplaceScreen_Load);  
            this.ResumeLayout(false);  
            this.PerformLayout();  

        }

        #endregion

        private System.Windows.Forms.Label label3;  
        private System.Windows.Forms.Label label4;  
        private System.Windows.Forms.Timer timer1;  
    }
}