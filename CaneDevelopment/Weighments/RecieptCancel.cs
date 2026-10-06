using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Weighments
{
    public partial class RecieptCancel : SForm
    {
        public RecieptCancel()
        {
            InitializeComponent();
        }

        private void RecieptCancel_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtEntrChallanNo.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

        }
    }
}
