namespace CaneDevelopment.Weighments
{
    partial class TokenVideoForm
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
          
            this.userActions1 = new CaneDevelopment.UserManagement.UserActions(this.components);
            this.SuspendLayout();
            
            // 
            // userActions1
            // 
            this.userActions1.CurrentForm = this;
            // 
            // TokenVideoForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(605, 468);
           
            this.Name = "TokenVideoForm";
            this.Text = "VideoForm";
            this.Load += new System.EventHandler(this.TokenVideoForm_Load);
            this.ResumeLayout(false);

        }

        #endregion

       
        private UserManagement.UserActions userActions1;
    }
}