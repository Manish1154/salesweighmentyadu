using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace sql_san
{
    public class information_panel : Panel
    {
        private int headheight = 30;

        private Color headbg = Color.Gray;

        private Color headfore = Color.Black;

        private string headtext = "Heading";

        private System.Drawing.Font headfont;

        private bool headincentre = false;

        private IContainer components = null;

        private Label lbl_heading;

        public Panel panel_heading;

        [Category("information panel")]
        [DisplayName("Head Background")]
        public Color head_background
        {
            get
            {
                return this.headbg;
            }
            set
            {
                this.headbg = value;
                this.panel_heading.BackColor = value;
            }
        }

        [Category("information panel")]
        [DisplayName("Head Font")]
        public System.Drawing.Font head_font
        {
            get
            {
                return this.headfont;
            }
            set
            {
                this.headfont = value;
                this.lbl_heading.Font = value;
            }
        }

        [Category("information panel")]
        [DisplayName("Head Forecolor")]
        public Color head_forecolor
        {
            get
            {
                return this.headfore;
            }
            set
            {
                this.headfore = value;
                this.panel_heading.ForeColor = value;
            }
        }

        [Category("information panel")]
        [DisplayName("Head Height")]
        public int head_height
        {
            get
            {
                return this.headheight;
            }
            set
            {
                this.headheight = value;
                this.panel_heading.Height = value;
            }
        }

        [Category("information panel")]
        [DisplayName("Head In Centre")]
        public bool head_in_centre
        {
            get
            {
                return this.headincentre;
            }
            set
            {
                this.headincentre = value;
                if (!this.headincentre)
                {
                    this.lbl_heading.Location = new Point(10, 0);
                }
                else
                {
                    (new works()).SetInCenter(this.panel_heading, this.lbl_heading);
                }
            }
        }

        [Category("information panel")]
        [DisplayName("Head Text")]
        public string head_text
        {
            get
            {
                return this.headtext;
            }
            set
            {
                this.headtext = value;
                this.lbl_heading.Text = value;
            }
        }

        public information_panel()
        {
            this.InitializeComponent();
            if (!this.headincentre)
            {
                this.lbl_heading.Location = new Point(10, 0);
            }
            else
            {
                (new works()).SetInCenter(this.panel_heading, this.lbl_heading);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if ((!disposing ? false : this.components != null))
            {
                this.components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panel_heading = new Panel();
            this.lbl_heading = new Label();
            this.panel_heading.SuspendLayout();
            base.SuspendLayout();
            this.panel_heading.BackColor = Color.FromArgb(64, 64, 64);
            this.panel_heading.Controls.Add(this.lbl_heading);
            this.panel_heading.Dock = DockStyle.Top;
            this.panel_heading.Font = new System.Drawing.Font("Magneto", 12f, FontStyle.Bold, GraphicsUnit.Point, 0);
            this.panel_heading.Location = new Point(0, 0);
            this.panel_heading.Name = "panel_heading";
            this.panel_heading.Size = new System.Drawing.Size(200, 30);
            this.panel_heading.TabIndex = 0;
            this.lbl_heading.AutoSize = true;
            this.lbl_heading.Name = "lbl_heading";
            this.lbl_heading.Size = new System.Drawing.Size(77, 20);
            this.lbl_heading.TabIndex = 0;
            this.lbl_heading.Text = "heading";
            this.AutoScroll = true;
            base.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            base.Controls.Add(this.panel_heading);
            this.panel_heading.ResumeLayout(false);
            this.panel_heading.PerformLayout();
            base.ResumeLayout(false);
        }
    }
}