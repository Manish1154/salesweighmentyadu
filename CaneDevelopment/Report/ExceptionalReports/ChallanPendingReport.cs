using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class ChallanPendingReport : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public ChallanPendingReport()
        {
            InitializeComponent();
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = Constr.getDateTime();
            dtpfromDDate.Value = dtCur.AddDays(-5);
            dtpToDDate.Value = dtCur;                        
        }
        public string CentrePendingReport_Head(int pageNo)
        {
            StringBuilder strb = new StringBuilder();
            DateTime date = DateTime.Now;
            string DATE1 = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            string Header = GWControl.UNIT_NAME; //season.GetUnitName(Session["Factory"].ToString());
            string SEASON = GWControl.SEASON; //season.GetSeasonYear(Session["Factory"].ToString());
            strb.Append("\r\n");
            if (pageNo > 0)
                strb.Append("\f\r\n");
            strb.Append("\r\n");
            strb.Append("".PadRight(37) + GWControl.HeaderName + "" + Header + "");
            strb.Append("\r\n");
            strb.Append("".PadRight(37) + " Truck Transit Report                   ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtpToDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("Sno.  CentreCode/CenterName        Challanno      TruckNo  ClerkCode   ClerkName          DeparturerDateTime     ");
            strb.Append("\r\n");
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            DataTable Set = ERS.PendingReportCentrewise(txtCentrefrom.Text.Trim(), txtCentreTo.Text.Trim(), dtpfromDDate.Value, dtpToDDate.Value);

            if (Set != null && Set.Rows.Count > 0)
            {
                StringBuilder strb = new StringBuilder();
                Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                //decimal TotalGross = 0, TotalTare = 0;
                // Call REport column Header
                strb.Append(CentrePendingReport_Head(pageNo));
                // End Report column Header
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    string CentreCode = alig.PutLeft(Set.Rows[a]["cch_centre"].ToString().Trim(), ' ', 12);
                    string CenterName = alig.PutRight(Set.Rows[a]["c_name"].ToString().Trim(), ' ', 15);
                    string Challanno = alig.PutLeft(Set.Rows[a]["cch_challan_no"].ToString().Trim(), ' ', 8);
                    string TruckNo = alig.PutLeft(Set.Rows[a]["CCH_TRUCK_NO"].ToString().Trim(), ' ', 12);
                    string ClerkCode = alig.PutRight(Set.Rows[a]["CL_CODE"].ToString().Trim(), ' ', 6);
                    string ClerkName = alig.PutRight(Set.Rows[a]["CL_NAME"].ToString().Trim(), ' ', 18);
                    string DeparturerDateTime = alig.PutLeft(Set.Rows[a]["CCH_CNT_DEP_DT"].ToString().Trim(), ' ', 16);

                    srno++; row += 2;
                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + "" + CentreCode + " " + CenterName + "    " + Challanno + " " + TruckNo + "  " + ClerkCode + "      " + ClerkName + "   " + DeparturerDateTime);
                    strb.Append("\r\n");
                    strb.Append("\r\n");

                    if (row > 50)
                    {
                        row = 0;
                        pageNo++;
                        // Call REport column Header
                        strb.Append(CentrePendingReport_Head(pageNo));
                        // End Report column Header
                    }
                }


                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("Challan Pending Report.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        frmTextReport frm = new frmTextReport("Challan Pending Report.txt", strb.ToString());
                        frm.ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("No Data Found");
            }
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

