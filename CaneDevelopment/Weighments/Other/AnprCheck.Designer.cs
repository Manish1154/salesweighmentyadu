namespace CaneDevelopment.Weighments
{
    partial class AnprCheck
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AnprCheck));
            this.btnExit = new CaneDevelopment.Delete();
            this.btnProceed = new CaneDevelopment.Savebtn();
            this.txtVeh2 = new System.Windows.Forms.TextBox();
            this.cbWmntType = new System.Windows.Forms.ComboBox();
            this.lblTokenDate = new System.Windows.Forms.Label();
            this.txtVeh1 = new System.Windows.Forms.TextBox();
            this.lblTokenNo = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.videoView1 = new LibVLCSharp.WinForms.VideoView();
            this.videoView2 = new LibVLCSharp.WinForms.VideoView();
            this.savebtn1 = new CaneDevelopment.Savebtn();
            this.lblVeh1 = new System.Windows.Forms.Label();
            this.lblVeh2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView2)).BeginInit();
            this.SuspendLayout();
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Image = ((System.Drawing.Image)(resources.GetObject("btnExit.Image")));
            this.btnExit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.Location = new System.Drawing.Point(327, 198);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btnExit.Size = new System.Drawing.Size(100, 38);
            this.btnExit.TabIndex = 171;
            this.btnExit.TabStop = false;
            this.btnExit.Text = "&Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnProceed
            // 
            this.btnProceed.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProceed.Image = ((System.Drawing.Image)(resources.GetObject("btnProceed.Image")));
            this.btnProceed.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnProceed.Location = new System.Drawing.Point(189, 198);
            this.btnProceed.Name = "btnProceed";
            this.btnProceed.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.btnProceed.Size = new System.Drawing.Size(100, 38);
            this.btnProceed.TabIndex = 170;
            this.btnProceed.Text = "&Proceed";
            this.btnProceed.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnProceed.UseVisualStyleBackColor = true;
            this.btnProceed.Click += new System.EventHandler(this.btnProceed_Click);
            // 
            // txtVeh2
            // 
            this.txtVeh2.BackColor = System.Drawing.Color.White;
            this.txtVeh2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVeh2.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVeh2.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtVeh2.Location = new System.Drawing.Point(373, 114);
            this.txtVeh2.MaxLength = 10;
            this.txtVeh2.Name = "txtVeh2";
            this.txtVeh2.Size = new System.Drawing.Size(139, 24);
            this.txtVeh2.TabIndex = 165;
            // 
            // cbWmntType
            // 
            this.cbWmntType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbWmntType.Font = new System.Drawing.Font("Calibri", 12F, System.Drawing.FontStyle.Bold);
            this.cbWmntType.FormattingEnabled = true;
            this.cbWmntType.Items.AddRange(new object[] {
            "Outward",
            "Inward"});
            this.cbWmntType.Location = new System.Drawing.Point(129, 67);
            this.cbWmntType.Name = "cbWmntType";
            this.cbWmntType.Size = new System.Drawing.Size(104, 27);
            this.cbWmntType.TabIndex = 169;
            this.cbWmntType.SelectedIndexChanged += new System.EventHandler(this.cbWmntType_SelectedIndexChanged);
            // 
            // lblTokenDate
            // 
            this.lblTokenDate.AutoSize = true;
            this.lblTokenDate.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblTokenDate.Location = new System.Drawing.Point(271, 118);
            this.lblTokenDate.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenDate.Name = "lblTokenDate";
            this.lblTokenDate.Size = new System.Drawing.Size(97, 17);
            this.lblTokenDate.TabIndex = 167;
            this.lblTokenDate.Text = "VehicleNo Back";
            // 
            // txtVeh1
            // 
            this.txtVeh1.BackColor = System.Drawing.Color.White;
            this.txtVeh1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtVeh1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.txtVeh1.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.txtVeh1.Location = new System.Drawing.Point(129, 114);
            this.txtVeh1.MaxLength = 12;
            this.txtVeh1.Name = "txtVeh1";
            this.txtVeh1.Size = new System.Drawing.Size(128, 24);
            this.txtVeh1.TabIndex = 164;
            // 
            // lblTokenNo
            // 
            this.lblTokenNo.AutoSize = true;
            this.lblTokenNo.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.lblTokenNo.Location = new System.Drawing.Point(20, 118);
            this.lblTokenNo.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblTokenNo.Name = "lblTokenNo";
            this.lblTokenNo.Size = new System.Drawing.Size(101, 17);
            this.lblTokenNo.TabIndex = 166;
            this.lblTokenNo.Text = "VehicleNo Front";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Calibri", 10F, System.Drawing.FontStyle.Bold);
            this.label23.Location = new System.Drawing.Point(37, 72);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(76, 17);
            this.label23.TabIndex = 168;
            this.label23.Text = "Counter No";
            // 
            // videoView1
            // 
            this.videoView1.BackColor = System.Drawing.Color.Black;
            this.videoView1.Location = new System.Drawing.Point(567, 43);
            this.videoView1.MediaPlayer = null;
            this.videoView1.Name = "videoView1";
            this.videoView1.Size = new System.Drawing.Size(761, 340);
            this.videoView1.TabIndex = 172;
            this.videoView1.Text = "videoView1";
            // 
            // videoView2
            // 
            this.videoView2.BackColor = System.Drawing.Color.Black;
            this.videoView2.Location = new System.Drawing.Point(567, 393);
            this.videoView2.MediaPlayer = null;
            this.videoView2.Name = "videoView2";
            this.videoView2.Size = new System.Drawing.Size(761, 340);
            this.videoView2.TabIndex = 172;
            this.videoView2.Text = "videoView1";
            // 
            // savebtn1
            // 
            this.savebtn1.Font = new System.Drawing.Font("Calibri", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savebtn1.Image = ((System.Drawing.Image)(resources.GetObject("savebtn1.Image")));
            this.savebtn1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.savebtn1.Location = new System.Drawing.Point(60, 198);
            this.savebtn1.Name = "savebtn1";
            this.savebtn1.Padding = new System.Windows.Forms.Padding(7, 0, 7, 0);
            this.savebtn1.Size = new System.Drawing.Size(100, 38);
            this.savebtn1.TabIndex = 173;
            this.savebtn1.Text = "&Refresh";
            this.savebtn1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.savebtn1.UseVisualStyleBackColor = true;
            this.savebtn1.Click += new System.EventHandler(this.savebtn1_Click);
            // 
            // lblVeh1
            // 
            this.lblVeh1.AutoSize = true;
            this.lblVeh1.Location = new System.Drawing.Point(129, 145);
            this.lblVeh1.Name = "lblVeh1";
            this.lblVeh1.Size = new System.Drawing.Size(0, 13);
            this.lblVeh1.TabIndex = 174;
            this.lblVeh1.Visible = false;
            // 
            // lblVeh2
            // 
            this.lblVeh2.AutoSize = true;
            this.lblVeh2.Location = new System.Drawing.Point(370, 145);
            this.lblVeh2.Name = "lblVeh2";
            this.lblVeh2.Size = new System.Drawing.Size(0, 13);
            this.lblVeh2.TabIndex = 175;
            this.lblVeh2.Visible = false;
            // 
            // AnprCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(1360, 745);
            this.Controls.Add(this.lblVeh2);
            this.Controls.Add(this.lblVeh1);
            this.Controls.Add(this.savebtn1);
            this.Controls.Add(this.videoView2);
            this.Controls.Add(this.videoView1);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnProceed);
            this.Controls.Add(this.txtVeh2);
            this.Controls.Add(this.cbWmntType);
            this.Controls.Add(this.lblTokenDate);
            this.Controls.Add(this.txtVeh1);
            this.Controls.Add(this.lblTokenNo);
            this.Controls.Add(this.label23);
            this.Name = "AnprCheck";
            this.Text = "ANPR Check";
            this.Load += new System.EventHandler(this.PrintImg_Load);
            this.Controls.SetChildIndex(this.label23, 0);
            this.Controls.SetChildIndex(this.lblTokenNo, 0);
            this.Controls.SetChildIndex(this.txtVeh1, 0);
            this.Controls.SetChildIndex(this.lblTokenDate, 0);
            this.Controls.SetChildIndex(this.cbWmntType, 0);
            this.Controls.SetChildIndex(this.txtVeh2, 0);
            this.Controls.SetChildIndex(this.btnProceed, 0);
            this.Controls.SetChildIndex(this.btnExit, 0);
            this.Controls.SetChildIndex(this.videoView1, 0);
            this.Controls.SetChildIndex(this.videoView2, 0);
            this.Controls.SetChildIndex(this.savebtn1, 0);
            this.Controls.SetChildIndex(this.lblVeh1, 0);
            this.Controls.SetChildIndex(this.lblVeh2, 0);
            ((System.ComponentModel.ISupportInitialize)(this.videoView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.videoView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Delete btnExit;
        private Savebtn btnProceed;
        private System.Windows.Forms.TextBox txtVeh2;
        private System.Windows.Forms.ComboBox cbWmntType;
        private System.Windows.Forms.Label lblTokenDate;
        private System.Windows.Forms.TextBox txtVeh1;
        private System.Windows.Forms.Label lblTokenNo;
        private System.Windows.Forms.Label label23;
        private LibVLCSharp.WinForms.VideoView videoView1;
        private LibVLCSharp.WinForms.VideoView videoView2;
        private Savebtn savebtn1;
        private System.Windows.Forms.Label lblVeh1;
        private System.Windows.Forms.Label lblVeh2;
    }
}