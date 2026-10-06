using CaneDevelopment.Reports;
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
    public partial class WieghtmentSheet : SForm
    {
        public WieghtmentSheet()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Report.WeightmentSheet objWeightmentSheet = new VibrantLib.Classes.Report.WeightmentSheet();
        private void btnSave_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            DataSet ds = objWeightmentSheet.get_Report_Data(dtpDate.Value, dtpToDate.Value);
            if (ds.Tables[0].Rows.Count > 0)
            {               
                if (ds != null && ds.Tables[0].Rows.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    string FileName = "Date Wise Purchase.txt";
                    //Report.cr_Report.Cr_Wsheet CrReport = new Report.cr_Report.Cr_Wsheet();                   
                    //CrReport.SetDataSource(ds.Tables[0]);
                    //CrReport.Export(ReportSettings.SetReportRowCol(70, 15, FileName));                   
                    //frmprint frprint = new frmprint();
                    //frprint.crreportviewer.ReportSource = CrReport;
                    //frprint.FileName = FileName;
                    //frprint.ShowDialog();
                    Cursor.Current = Cursors.Default;                   
               
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                }
                
            }
            Cursor.Current = Cursors.Default;
        }
    }
}
