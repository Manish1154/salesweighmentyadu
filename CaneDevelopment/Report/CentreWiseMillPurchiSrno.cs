using CMS.Class.Report;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CMS.Reports
{
    public partial class CentreWiseMillPurchiSrno : Form
    {
        CMS.Class.Report.CentreWiseMill obj = new Class.Report.CentreWiseMill();
        public CentreWiseMillPurchiSrno()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

          //  if (txtCentreFrom.Text.Trim().Length > 0 && txtCentreTo.Text.Trim().Length > 0)
          //{
          //    DataSet ds = obj.getCenterWiseMillPurchyNo(txtCentreFrom.Text.Trim(), txtCentreTo.Text.Trim());
          //    if (ds != null && ds.Tables[0].Rows.Count > 0)
          //    {

          //        string FileName = "CenterWiseMillPurchy.txt";
          //        Reports.process.indent.reports.MillPurchyNo crMillPurchyNo = new process.indent.reports.MillPurchyNo();
          //        ReportSettings.ReportOpenExport(FileName, crMillPurchyNo, ds.Tables[0]);
          //    }
          //    else
          //    {
          //        MessageBox.Show("Data Not Found");
          //    }
          //}
        }

        private void CentreWiseMillPurchiSrno_Load(object sender, EventArgs e)
        {

        }
    }
}
