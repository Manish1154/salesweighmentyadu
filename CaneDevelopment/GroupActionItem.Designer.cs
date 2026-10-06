namespace CaneDevelopment
{
    partial class GroupActionItem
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMenu = new System.Windows.Forms.Label();
            this.lblForm = new System.Windows.Forms.Label();
            this.lblAction = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblMenu
            // 
            this.lblMenu.AutoSize = true;
            this.lblMenu.Location = new System.Drawing.Point(0, 0);
            this.lblMenu.Name = "lblMenu";
            this.lblMenu.Size = new System.Drawing.Size(100, 23);
            this.lblMenu.TabIndex = 0;
            this.lblMenu.Text = "label1";
            // 
            // lblForm
            // 
            this.lblForm.AutoSize = true;
            this.lblForm.Location = new System.Drawing.Point(0, 10);
            this.lblForm.Name = "lblForm";
            this.lblForm.Size = new System.Drawing.Size(100, 23);
            this.lblForm.TabIndex = 0;
            this.lblForm.Text = "label1";
            // 
            // lblAction
            // 
            this.lblAction.AutoSize = true;
            this.lblAction.Location = new System.Drawing.Point(0, 20);
            this.lblAction.Name = "lblAction";
            this.lblAction.Size = new System.Drawing.Size(100, 23);
            this.lblAction.TabIndex = 0;
            this.lblAction.Text = "label1";
            // 
            // GroupActionItem
            // 
            this.Size = new System.Drawing.Size(100, 35);
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.Label lblMenu;
        public System.Windows.Forms.Label lblForm;
        public System.Windows.Forms.Label lblAction;
    }
}
