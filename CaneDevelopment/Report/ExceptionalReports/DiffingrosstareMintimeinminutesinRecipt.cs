using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class DiffingrosstareMintimeinminutesinRecipt : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public DiffingrosstareMintimeinminutesinRecipt()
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
            txttimediff.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=202", Constr.constr);

            //cbWtType.SelectedIndex = 0;
        }
        public string MillPurWiseHead(int pageNo, DateTime dtFrom, DateTime dtTo)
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
            strb.Append("".PadRight(5) + "Difference in Gross and Tare time is less than Define minutes in case of Centre Receipt                 ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("  Sno. Truck Number C_Code/Name               Challan      Gross  Gross Date Time  Gross  Remarks ");
            strb.Append("\r\n");
            strb.Append("                                               Number       Slip                  Weight            ");
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            processReport(dtpfromDDate.Value, dtpToDDate.Value, txttimediff.Text, true);

        }
        public int processReport(DateTime dtFrom, DateTime dtTo, string timediff, bool IsForm)
        {
            int ReportStatus = 0;
            DataTable Set = ERS.ReciptwiseGrossTareMinTimedetails(dtFrom, dtTo, timediff);
            if (Set != null && Set.Rows.Count > 0)
            {
                StringBuilder strb = new StringBuilder();
                Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                //decimal TotalGross = 0, TotalTare = 0;
                // Call REport column Header
                strb.Append(MillPurWiseHead(pageNo,  dtFrom,  dtTo));
                // End Report column Header
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    if (Set.Rows.Count > 0)
                    {
                        string TRUCK = alig.PutLeft(Set.Rows[a]["T_TRUCK"].ToString().Trim(), ' ', 12);
                        string CENTRECODE = alig.PutLeft(Set.Rows[a]["T_CENTRE"].ToString().Trim(), ' ', 5);
                        string CENTRENAME = alig.PutRight(Set.Rows[a]["C_NAME"].ToString().Trim(), ' ', 15);
                        string CHALLANNO = alig.PutLeft(Set.Rows[a]["T_CHALLAN"].ToString().Trim(), ' ', 10);
                        string GROSSSLIP = alig.PutLeft(Set.Rows[a]["T_GETPASS"].ToString().Trim(), ' ', 10);
                        DateTime GROSSDATETIME = DateTime.Parse(Set.Rows[a]["T_GR_DATE_TIME"].ToString());
                        string GROSSWT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["T_GROSS"].ToString()).ToString("0.00").Trim(), ' ', 5);
                        //DateTime TAREDATETIME = DateTime.Parse(Set.Rows[a]["T_TR_DATE_TIME"].ToString());
                        //string TAREWT = alig.PutRight(Set.Rows[a]["T_TARE"].ToString().Trim(), ' ', 5);
                        string REMARKS = alig.PutRight(Set.Rows[a]["AW_FST_REMARKS"].ToString().Trim(), ' ', 70);
                        decimal _tempGross;
                        decimal.TryParse(GROSSWT, out _tempGross);
                        srno++; row += 2;
                        strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "  " + TRUCK + "  " + CENTRECODE + " " + CENTRENAME + " " + CHALLANNO + " " + GROSSSLIP + " " + GROSSDATETIME.ToString("dd/MM/yyyy HH:mm") + "  " + GROSSWT + "  " + REMARKS);
                        strb.Append("\r\n");
                        if (row > 50)
                        {
                            row = 0;
                            pageNo++;
                            // Call REport column Header
                            strb.Append(MillPurWiseHead(pageNo,  dtFrom,  dtTo));
                            // End Report column Header
                        }
                    }
                }
                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("Difference in Gross and Tare time is less than Define minutes in case of Centre Receipt.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("Difference in Gross and Tare time is less than Define minutes in case of Centre Receipt", strb.ToString());
                            frm.ShowDialog();
                        }
                    }
                    catch (Exception ex)
                    {
                        if(IsForm)
                        MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                if(IsForm)
                MessageBox.Show("No Data Found");
            }
            return ReportStatus;
        }


            private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}

