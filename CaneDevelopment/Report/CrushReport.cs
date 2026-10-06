using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Report
{
    public partial class CrushReport : SForm
    {
        VibrantLib.Classes.Weighment.GatePurchase objGP = new VibrantLib.Classes.Weighment.GatePurchase();
        public CrushReport()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            string data = objGP.get_text_data("Select MAX(M_DATE) from MILL_PUR where M_CENTRE in(293)");
            string time = objGP.get_text_data("SELECT LTRIM(RIGHT(CONVERT(VARCHAR(20), GETDATE(), 100), 7)) AS Time");
            DateTime date1;
            DateTime.TryParse(data, out date1);
            dtDate.Value = date1;
            dtpTime.Text = time;
            GetData();
        }

        private void GetData()
        {
            lblPToken.Text = "Token Gate Trolly-" + objGP.get_text_data("Select sum(case when T_ModSupp not in(4,5) then 1 else 0 end) from Token") + "  Centre Trolly-" + objGP.get_text_data("Select sum(case when T_ModSupp  in(4) then 1 else 0 end) from Token");
            lbRToken.Text = "Token Centre Trucks-" + objGP.get_text_data("Select COUNT(*)  from TToken");
            lbPGross.Text = "Yard Gate Trolly -" + objGP.get_text_data("Select sum(case when G_ModSupp not  in(4,5) then 1 else 0 end) from Gross") + " Centre Trolly-" + objGP.get_text_data("Select sum(case when G_ModSupp  in(4) then 1 else 0 end) from Gross");            
            lbRGross.Text = "Yard Centre Trucks-" + objGP.get_text_data("Select COUNT(*)  from TGross");
            string Total = objGP.get_text_data("Select (Select SUM(M_FinalWt) from MILL_PUR where M_CENTRE in(293) and Cast(M_DATE as date)='" + dtDate.Value.ToString("MM/dd/yyyy") + "')+(Select SUM(tt_netWeight) from TTare where Cast(tt_date as date)='" + dtDate.Value.ToString("MM/dd/yyyy") + "')");
            lbTodayCruss.Text = "On Date Purchase :- " + objGP.get_text_data("Select SUM(M_FinalWt) from MILL_PUR where M_CENTRE in(293) and Cast(M_DATE as date)='" + dtDate.Value.ToString("MM/dd/yyyy") + "'") + " Reciept :- " + objGP.get_text_data("Select SUM(tt_netWeight) from TTare where Cast(tt_date as date)='" + dtDate.Value.ToString("MM/dd/yyyy") + "'") + " Total:-" + Total;
            lbOnDateCruss.Text = "ToDate Purchase:- " + objGP.get_text_data("Select SUM(M_FinalWt) from MILL_PUR where M_CENTRE in(293)") + " Reciept -: " + objGP.get_text_data("Select SUM(tt_netWeight)  from TTare") + " Total Crush:- " + objGP.get_text_data("select (Select SUM(M_FinalWt) from MILL_PUR where M_CENTRE in(293) )+ (Select SUM(tt_netWeight)  from TTare) ");

        }

        private void CrushReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            GetData();
            timer1.Start();
            string data = objGP.get_text_data("Select MAX(M_DATE) from MILL_PUR where M_CENTRE in(293)");
            DateTime date1;
            DateTime.TryParse(data, out date1);
            dtDate.Value = date1;
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string data = objGP.get_text_data("Select MAX(M_DATE) from MILL_PUR where M_CENTRE in(293)");
            DateTime date1;
            DateTime.TryParse(data, out date1);
            dtDate.Value = date1;
            GetData(); 

        }

        private void dtDate_ValueChanged(object sender, EventArgs e)
        {           
            GetData(); 
        }
    }
}
