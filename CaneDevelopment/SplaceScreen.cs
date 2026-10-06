using System;  
using System.Collections.Generic;  
using System.ComponentModel;  
using System.Data;  
using System.Drawing;  
using System.Linq;  
using System.Text;  
using System.Windows.Forms;using VibrantLib;  

namespace CaneDevelopment
{
    public partial class SplaceScreen : Form
    {
        public SplaceScreen()
        {
            InitializeComponent();  
        }

        private void SplaceScreen_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LimeGreen;  
            this.TransparencyKey = Color.LimeGreen;  
            this.Opacity = .10;  
        }
        bool isvisble = true;  
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (this.Opacity >= 1)
            {
                isvisble = false;  
            }
            if (isvisble)
            {
                this.Opacity = this.Opacity + .03;  
            }
            else
            {
                this.Opacity = this.Opacity - .03;  
            }
        }
    }
}
