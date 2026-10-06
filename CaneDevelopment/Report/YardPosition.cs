using CaneDevelopment.Reports;
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Report
{
    public partial class YardPosition : SForm
    {
        public YardPosition()
        {
            InitializeComponent();
        }
         int pageNo=0;
        private void button1_Click(object sender, EventArgs e)
        {
            //StringBuilder strb = new StringBuilder();
            //StringBuilder strb2 = new StringBuilder();
            //DataTable Set = new DataWork().getdataset("Select  CONVERT(char(11),S_SeasonStartDate, 120) as CropDate,S_SGT_Cd from Season").Tables[0];
            //string GateCode = Set.Rows[0]["S_SGT_Cd"].ToString();
            //string CropDate = Set.Rows[0]["CropDate"].ToString();
           // string date = dtpFrom.Value.ToString("MM/dd/yyyy");
            //TimeSpan CropDay = Convert.ToDateTime(dtpFrom.Value.ToString("yyyy/MM/dd")) - Convert.ToDateTime(CropDate);
            //DataTable dt = new DataWork().getdataset("Select c_code,c_name,(Select isnull(COUNT(*),0) from TToken where tt_CenterCode=c_code)Token,(Select isnull(COUNT(*),0) from TGross where tg_center_code=c_code)Gross,(Select isnull(COUNT(*),0) from TTare where tt_center=c_code and Cast(tt_date as date)='" + date + "')OnDateCount,(Select isnull(sum(tt_tareWeight),0) from TTare where tt_center=c_code and Cast(tt_date as date)='" + date + "')OnDateSum,(Select isnull(COUNT(*),0) from TTare where tt_center=c_code and Cast(tt_date as date)<='" + date + "')Tare,(Select isnull(sum(tt_tareWeight),0) from TTare where tt_center=c_code and Cast(tt_date as date)<='" + date + "')Tare from  Centre where c_code in(Select  ST_CODE from St_Receipt where ST_FLAG=1)").Tables[0];
            //DataTable Hed = new DataWork().getdataset("Select UnitName , CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate ,CONVERT(nvarchar,GETDATE(), 111) as Season from Unit").Tables[0];
            //strb.Append("           " + Hed.Rows[0]["UnitName"].ToString() + "         ");
            //strb.Append(VibrantLib.print.Printtolpt.crlf);
            //strb.Append("                                      DAILY CRUSHING REPORT         ");
            //strb.Append(VibrantLib.print.Printtolpt.crlf);
            //strb.Append("Print Date  :" + Hed.Rows[0]["CurDate"].ToString().PadRight(10) + "    From " + dtpFrom.Text.PadRight(10) + "                      Page No.:" + pageNo + "");
            //strb.Append(VibrantLib.print.Printtolpt.crlf);
            //strb.Append("Season      :" + Convert.ToDateTime(CropDate).ToString("yyyy") + " - " + Convert.ToDateTime(CropDate).AddYears(1).ToString("yyyy") + "              Crop Day: " + (CropDay.Days + 1) + "");
            //strb.Append(VibrantLib.print.Printtolpt.crlf);
            //strb.Append("=======================================================================================");
            //strb.Append("Centre Code  ".ToString().PadRight(20) + "Before".ToString().PadRight(7)+ "On Date".ToString().PadRight(25));
            //strb.Append("\f\r\n");
            //if (dt.Rows.Count > 0 )
            //{
            //    try
            //    {
            //        FileStream fs2 = new FileStream("YardPosition.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
            //        fs2.SetLength(0);
            //        StreamWriter sr2 = new StreamWriter(fs2);
            //        sr2.Write(strb);
            //        sr2.Close();
            //        fs2.Close();
            //        //System.Diagnostics.Process.Start("CrushingReport.txt");
            //        //VibrantLib.print.Printtolpt.Print(strb.ToString());
            //        frmTextReport frm = new frmTextReport("CrushingReport.txt", strb.ToString());
            //        frm.ShowDialog();
            //    }
            //    catch (Exception ex)
            //    {

            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Date Not Found");
            //}
            //Cursor.Current = Cursors.Default;
            string date = dtpFrom.Value.ToString("MM/dd/yyyy");
            StringBuilder strb = new StringBuilder();
            string Hed = new DataWork().gettextdata("Select UnitName from Unit");
            strb.Append("Select '" + Hed + "'Head,'" + date + "'date, c_code,c_name,(Select isnull(COUNT(*),0) from TToken where tt_CenterCode=c_code)Token,(Select isnull(COUNT(*),0) from TGross where tg_center_code=c_code)Gross,(Select isnull(COUNT(*),0) from TTare where tt_center=c_code and Cast(tt_date as date)='" + date + "')OnDateCount,(Select isnull(sum(tt_netWeight),0) from TTare where tt_center=c_code and Cast(tt_date as date)='" + date + "')OnDateSum,(Select isnull(COUNT(*),0) from TTare where tt_center=c_code and Cast(tt_date as date)<='" + date + "')TodateCount,(Select isnull(sum(tt_netWeight),0) from TTare where tt_center=c_code and Cast(tt_date as date)<='" + date + "')TodateSum from  Centre where c_code in(Select  ST_CODE from St_Receipt where ST_FLAG=1)");
            DataTable dt = new DataWork().getdataset(strb.ToString()).Tables[0];          
            if (dt.Rows.Count > 0)
            {
                string fileName = "YardPosition.txt";
                //CaneDevelopment.Report.cr_Report.DailyCrushRep CrReport = new CaneDevelopment.Report.cr_Report.DailyCrushRep();
                //CrReport.SetDataSource(dt);
                //CrReport.Export(ReportSettings.SetReportRowCol(70, 15, fileName));
                //frmprint frprint = new frmprint();
                //frprint.crreportviewer.ReportSource = CrReport;
                //frprint.FileName = fileName;
                //frprint.ShowDialog();
                Cursor.Current = Cursors.Default;
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }


        }

        private void YardPosition_Load(object sender, EventArgs e)
        {

        }
    }
}
