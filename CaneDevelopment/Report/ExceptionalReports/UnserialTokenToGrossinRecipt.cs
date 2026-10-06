using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class UnserialTokenToGrossinRecipt : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public UnserialTokenToGrossinRecipt()
        {
            InitializeComponent();
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = Constr.getDateTime();
            dtpfromDDate.Value = dtCur;
            dtpToDDate.Value = dtCur;
            dtpToDDate.Value = dtpToDDate.Value.AddMonths(1);
            //txttimediff.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=105", Constr.constr);
            //cbWtType.SelectedIndex = 0;
        }
        public string ReciptwiseHeader(int pageNo, DateTime dtFrom, DateTime dtTo)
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
            strb.Append("".PadRight(10) + "Unserial Token To Gross in case of Recipt                     ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(65) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("==============================================================================================================================================");
            strb.Append("\r\n");
            strb.Append(" Sno.  CentreCode/Name            TruckNo         ChallanNo    TareDate  Time  Remarks");
            strb.Append("\r\n");
            strb.Append("==============================================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            processReport(dtpfromDDate.Value, dtpToDDate.Value, true);
        }

        public int processReport(DateTime dtFrom, DateTime dtTo, bool IsForm)
        {
            int ReportStatus = 0;
            StringBuilder strb = new StringBuilder();
            Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; int count = 0;
            //decimal TotalGross = 0, TotalTare = 0;
            // Call REport column Header
            strb.Append(ReciptwiseHeader(pageNo,  dtFrom,  dtTo));

            DataTable Set = ERS.UnserialTokengrossRecipt(dtFrom, dtTo);
            if (Set.Rows.Count > 0)
            {
                count = 1; row += 1;
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    string CENTRECODE = alig.PutLeft(Set.Rows[a]["CENTRECODE"].ToString().Trim(), ' ', 6);
                    string CENTRENAME = alig.PutRight(Set.Rows[a]["CENTRENAME"].ToString().Trim(), ' ', 15);
                    string TRUCKNO = alig.PutRight(Set.Rows[a]["TRUCKNO"].ToString().Trim(), ' ', 12);
                    string CHALLANNO = alig.PutLeft(Set.Rows[a]["CHALLANNO"].ToString().Trim(), ' ', 12);
                    DateTime TAREDATE = DateTime.Parse(Set.Rows[a]["TAREDATE"].ToString());
                    string REMARK = alig.PutRight(Set.Rows[a]["REMARK"].ToString().Trim(), ' ', 70);
                    srno++; row += 2;
                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "      " + CENTRECODE + " " + CENTRENAME + " " + TRUCKNO + " " + CHALLANNO + "  " + TAREDATE.ToString("dd/MM/yyyy HH:mm") + "  " + REMARK);
                    strb.Append("\r\n");
                    if (row > 50)
                    {
                        row = 0;
                        pageNo++;
                        // Call REport column Header
                        strb.Append(ReciptwiseHeader(pageNo,  dtFrom,  dtTo));
                        // End Report column Header
                    }
                }
            }


            if (Set.Rows.Count > 0)
            {
                try
                {
                    FileStream fs = new FileStream("Unserial Token To Gross in case of Recipt.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    fs.SetLength(0);
                    StreamWriter sw = new StreamWriter(fs);
                    sw.Write(strb);
                    sw.Close();
                    fs.Close();
                    if (IsForm)
                    {
                        frmTextReport frm = new frmTextReport("Unserial Token To Gross in case of Recipt.txt", strb.ToString());
                        frm.ShowDialog();
                    }
                }
                catch (Exception ex)
                {
                    if(IsForm)
                    MessageBox.Show(ex.Message);
                }
            }
            if (count == 0)
            {
                if(IsForm)
                MessageBox.Show("Data Not Found");
            }
            return ReportStatus;

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

