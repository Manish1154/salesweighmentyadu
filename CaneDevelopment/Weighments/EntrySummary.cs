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
    public partial class EntrySummary : Form
    {
         int TotPurchy = 0;
         decimal TotGross= 0;
         decimal TotTate = 0;
         decimal TotJoona = 0;
         decimal TotNet = 0;
         double TotPurchyAmount = 0;
        public EntrySummary()
        {
            InitializeComponent();
        }
        public EntrySummary(int TotPurchy,decimal TotGross,decimal TotTate,decimal TotJoona,decimal TotNet,double TotPurchyAmount)
        {
           this.TotPurchy=TotPurchy;
           this.TotGross=TotPurchy;
           this.TotTate=TotTate;
           this.TotJoona=TotJoona;
           this.TotNet=TotNet;
           this.TotPurchyAmount = TotPurchyAmount;
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();   
        }

        private void EntrySummary_Load(object sender, EventArgs e)
        {
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            rtbData.Text = "";
            string d = "Total No Of Purchy Feeded=" + TotPurchy+"\n";
            d += "Total Gross Weight=" + TotGross + "\n";
            d += "Total Tare Weight=" + TotTate + "\n";
            d += "Total Joona Weight=" + TotJoona + "\n";
            d += "Total Net Weight=" + TotNet + "\n";
            d += "Total Purchy Amount=" + TotPurchyAmount + "\n";
            rtbData.Text = d;
        }
    }
}
