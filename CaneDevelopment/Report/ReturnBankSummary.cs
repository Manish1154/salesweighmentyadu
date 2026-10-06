using CaneDevelopment.Reports;
using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Report
{
    public partial class ReturnBankSummary : SForm
    {
        VibrantLib.Classes.PaymentCheckList obj = new VibrantLib.Classes.PaymentCheckList();
        public ReturnBankSummary()
        {
            InitializeComponent();
        }

        private void ReturnBankSummary_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            DataSet ds = obj.getReturnBankSummaryReport(dtpDate.Value);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                //string FileName = "ReturnBankSummary.txt";
                //CaneDevelopment.Report.cr_Report.RptReturnBankSummary crBankSummary = new CaneDevelopment.Report.cr_Report.RptReturnBankSummary();
                //crBankSummary.SetDataSource(ds.Tables[0]);
                //crBankSummary.Export(ReportSettings.SetReportRowCol(70, 15, FileName));
                //frmprint frprint = new frmprint();
                //frprint.crreportviewer.ReportSource = crBankSummary;
                //frprint.FileName = FileName;
                //frprint.ShowDialog();
                //Cursor.Current = Cursors.Default;
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DataSet ds = null;
            string file = "";

            file = "ReturnGrowerPaySummary.txt";
            ds = obj.getReturnGrowerSummaryReport(dtpDate.Value);
            if (ds != null && ds.Tables[0].Rows.Count > 0)
            {
                //string FileName = "GrowerPaySummary.txt";                   
                string FileName = file;

                //CaneDevelopment.Report.cr_Report.rptReturnGrowerSummaryListUnionBank crBankSummary = new CaneDevelopment.Report.cr_Report.rptReturnGrowerSummaryListUnionBank();
                //crBankSummary.SetDataSource(ds.Tables[0]);
                //crBankSummary.Export(ReportSettings.SetReportRowCol(70, 15, FileName));
                //frmprint frprint = new frmprint();
                //frprint.crreportviewer.ReportSource = crBankSummary;
                //frprint.FileName = FileName;
                //frprint.ShowDialog();
                //Cursor.Current = Cursors.Default;               
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            //DataSet ds = obj.getReturnBankAdviceReport(dtpDate.Value);
            //string FileName = "ReturnBankAdvice.txt";
            //CaneDevelopment.Report.cr_Report.cr_ReturnBankAdvice crBankSummary = new CaneDevelopment.Report.cr_Report.cr_ReturnBankAdvice();
            //crBankSummary.SetDataSource(ds.Tables[0]);
            //crBankSummary.Export(ReportSettings.SetReportRowCol(70, 15, FileName));
            //frmprint frprint = new frmprint();
            //frprint.crreportviewer.ReportSource = crBankSummary;
            //frprint.FileName = FileName;
            //frprint.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {

            SqlDataReader dr = null;
            string file = "";

            file = "ReturnCDDATAUbi.txt";
            dr = obj.getReturnCDDATA(dtpDate.Value);
            if (dr.HasRows)
            {
                StringBuilder strb = new StringBuilder();
                while (dr.Read())
                {
                    strb.Append(dr[0].ToString());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                }
                FileStream fs2 = new FileStream(file, FileMode.OpenOrCreate, FileAccess.ReadWrite);
                fs2.SetLength(0);
                StreamWriter sr2 = new StreamWriter(fs2);
                sr2.Write(strb.ToString());
                sr2.Close();
                fs2.Close();
                dr.Close();
                System.Diagnostics.Process.Start("ReturnCDDATAUbi.txt");
            }
        }
    }
}
