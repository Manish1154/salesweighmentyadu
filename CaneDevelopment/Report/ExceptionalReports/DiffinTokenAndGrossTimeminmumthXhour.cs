using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class DiffinTokenAndGrossTimeminmumthXhour : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public DiffinTokenAndGrossTimeminmumthXhour()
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
            txttimediff.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=52", Constr.constr);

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
            strb.Append("".PadRight(10) + "Difference in Token and Gross time is less than define Hour  in case of Gate Purchase                     ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("===================================================================================================================================");
            strb.Append("\r\n");
            strb.Append(" Sno. VillCode GrowerCode and Name           Indent No.         Token  Token Date  Time       Gross  AbnormalDatetime   Time  ");
            strb.Append("\r\n");
            strb.Append("                        FATHERNAME                             Number                          Slip                     Diff. ");
            strb.Append("\r\n");
            strb.Append("                                                                                                                        HH:MM ");
            strb.Append("\r\n");
            strb.Append("===================================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            processReport(dtpfromDDate.Value, dtpToDDate.Value,txttimediff.Text, true);
        }
        public int processReport(DateTime dtFrom, DateTime dtTo, string timediff, bool IsForm)
        {
            int ReportStatus = 0;
            StringBuilder strb = new StringBuilder();
            Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; int count = 0;
            //decimal TotalGross = 0, TotalTare = 0;
            // Call REport column Header
            strb.Append(MillPurWiseHead(pageNo,  dtFrom,  dtTo));
            // End Report column Header
            DataTable Set = ERS.GrosswisetokenandGrtimediffmin(dtFrom, dtTo, timediff);
            if (Set.Rows.Count > 0)
            {
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    count = 1; row += 1;
                    string VILLAGECODE = alig.PutLeft(Set.Rows[a]["VILLAGECODE"].ToString().Trim(), ' ', 5);
                    string GROWERCODE = alig.PutLeft(Set.Rows[a]["GROWERCODE"].ToString().Trim(), ' ', 5);
                    string GROWERNAME = alig.PutRight(Set.Rows[a]["GROWERNAME"].ToString().Trim(), ' ', 15);
                    string FATHERNAME = alig.PutRight(Set.Rows[a]["FATHERNAME"].ToString().Trim(), ' ', 15);
                    string INDENTNO = alig.PutLeft(Set.Rows[a]["INDENTNO"].ToString().Trim(), ' ', 15);
                    string TOKENNO = alig.PutLeft(Set.Rows[a]["TOKENNO"].ToString().Trim(), ' ', 12);
                    DateTime TOKENDATETIME = DateTime.Parse(Set.Rows[a]["TOKENDATETIME"].ToString());
                    string GROSSSILP = alig.PutLeft(Set.Rows[a]["GROSSSILP"].ToString().Trim(), ' ', 10);
                    DateTime ABNORMALDATETIME = DateTime.Parse(Set.Rows[a]["ABNORMALDATETIME"].ToString());
                    string TIMEDIFFINMIN = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["TIMEDIFFINMIN"].ToString()).ToString("0.00").Trim(), ' ', 5);
                    srno++; row += 2;
                    strb.Append("\r\n");
                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "  " + VILLAGECODE + "  " + GROWERCODE + "   " + GROWERNAME + "   " + INDENTNO + "  " + TOKENNO + "  " + TOKENDATETIME.ToString("dd/MM/yyyy HH:mm") + "  " + GROSSSILP + "  " + ABNORMALDATETIME.ToString("dd/MM/yyyy HH:mm") + "   " + TIMEDIFFINMIN);
                    strb.Append("\r\n");
                    strb.Append("".PadLeft(21) + " " + FATHERNAME);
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
            DataTable SET = ERS.MillpurwiseTokenandGrtimediffmin(dtFrom, dtTo, txttimediff.Text);
            if (SET.Rows.Count > 0)
            {
                for (int a = 0; a < SET.Rows.Count; a++)
                {
                    count = 1; row += 1;
                    string VILLAGECODE = alig.PutLeft(SET.Rows[0]["VILLAGECODE"].ToString().Trim(), ' ', 5);
                    string GROWERCODE = alig.PutLeft(SET.Rows[0]["GROWERCODE"].ToString().Trim(), ' ', 5);
                    string GROWERNAME = alig.PutRight(SET.Rows[0]["GROWERNAME"].ToString().Trim(), ' ', 15);
                    string FATHERNAME = alig.PutRight(SET.Rows[0]["FATHERNAME"].ToString().Trim(), ' ', 15);
                    string INDENTNO = alig.PutLeft(SET.Rows[0]["INDENTNO"].ToString().Trim(), ' ', 15);
                    string TOKENNO = alig.PutLeft(SET.Rows[0]["TOKENNO"].ToString().Trim(), ' ', 12);
                    DateTime TOKENDATETIME = DateTime.Parse(SET.Rows[0]["TOKENDATETIME"].ToString());
                    string GROSSSILP = alig.PutLeft(SET.Rows[0]["GROSSSILP"].ToString().Trim(), ' ', 10);
                    DateTime ABNORMALDATETIME = DateTime.Parse(SET.Rows[0]["ABNORMALDATETIME"].ToString());
                    string TIMEDIFFINMIN = alig.PutLeft(Convert.ToDecimal(SET.Rows[0]["TIMEDIFFINMIN"].ToString()).ToString("0.00").Trim(), ' ', 5);
                    srno++; row += 2;
                    strb.Append("\r\n");
                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "  " + VILLAGECODE + "  " + GROWERCODE + "   " + GROWERNAME + "   " + INDENTNO + "  " + TOKENNO + "  " + TOKENDATETIME.ToString("dd/MM/yyyy HH:mm")+ "  " + GROSSSILP + "  " + ABNORMALDATETIME.ToString("dd/MM/yyyy HH:mm") + "   " + TIMEDIFFINMIN);
                    strb.Append("\r\n");
                    strb.Append("".PadLeft(21) + " " + FATHERNAME);
                    strb.Append("\r\n");
                    if (row > 50)
                    {
                        row = 0;
                        pageNo++;
                        // Call REport column Header
                        strb.Append(MillPurWiseHead(pageNo,dtFrom,dtTo));
                        // End Report column Header
                    }
                }

                if (Set.Rows.Count > 0 || SET.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("Difference in Token and Gross time is less than define Hour  in case of Gate Purchase.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("Difference in Token and Gross time is less than define Hour  in case of Gate Purchase.txt", strb.ToString());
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
            if (count == 0)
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

