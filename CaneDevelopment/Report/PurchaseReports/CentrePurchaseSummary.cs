using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class CentrePurchaseSummary : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public CentrePurchaseSummary()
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
            //txtweight.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=209", Constr.constr);
            //cbWtType.SelectedIndex = 0;
        }
        public string CentrePurchaseSummary_Head(int pageNo, DateTime dtFrom, DateTime dtTo, int type)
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
            if(type==0)
            {
                strb.Append("".PadRight(5) + "  Centre Cane Purchase Summary (Weighment Centre Wise)  Uttar Pradesh              ");
            }
            if (type == 1)
            {
                strb.Append("".PadRight(5) + "  Centre Cane Purchase Summary (Weighment Centre Wise)  Bihar             ");
            }
            else
            {
                strb.Append("".PadRight(5) + "  Centre Cane Purchase Summary (Weighment Centre Wise)  Utter Pradesh And Bihar             ");
            }
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtpToDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("=======================================================================================================================================");
            strb.Append("\r\n");
            strb.Append(" Centre/Union                         Early      General     Rejected        Burnt      Total Qty.        Tot.Amt.");
            strb.Append("\r\n");
            strb.Append("=======================================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            processReport(txtcentrefrom.Text, txtcentreto.Text, dtpfromDDate.Value, dtpToDDate.Value,ddltype.SelectedIndex, true);
        }
        public int processReport(string CentFrom, string CentTo, DateTime dtFrom, DateTime dtTo, int type, bool IsForm)
        {
            int ReportStatus = 0;
            //double weight = 0;
            //double.TryParse(timediff, out weight);
            string centre = ""; string society = "";decimal early = 0, genral = 0, reject = 0, burnt = 0, total = 0, totalamo = 0;
            DataTable Set = ERS.CentrePurchaseSummary(CentFrom, CentTo, dtFrom, dtTo,type);

            if (Set != null && Set.Rows.Count > 0)
            {
                StringBuilder strb = new StringBuilder();
                Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                //decimal TotalGross = 0, TotalTare = 0;
                // Call REport column Header
                strb.Append(CentrePurchaseSummary_Head(pageNo,  dtFrom,  dtTo,  type));
                // End Report column Header
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    if (a > 0)
                    {
                        if (society != Set.Rows[a]["M_SOC"].ToString())
                        {
                            society = "";
                        }
                        if (CentFrom != Set.Rows[a]["M_CENTRE"].ToString())
                        {
                            strb.Append("".PadLeft(5) + "Weighment Centre Total -->"+ early.ToString("0.00").PadLeft(12)+""+ genral.ToString("0.00").PadLeft(13)+"" + reject.ToString("0.00").PadLeft(13)+"" + burnt.ToString("0.00").PadLeft(13)+"" + total.ToString("0.00").PadLeft(16)+"" + totalamo.ToString("0.00").PadLeft(16));
                            strb.Append("\r\n");
                             CentFrom = ""; society = "";
                        }
                        strb.Append("\r\n");
                    }

                    if (Set.Rows.Count > 0)
                    {
                        string CentreName = alig.PutRight(Set.Rows[a]["C_NAME"].ToString().Trim(), ' ', 15);
                        string CenterCode = alig.PutLeft(Set.Rows[a]["M_CENTRE"].ToString().Trim(), ' ', 5);
                        string SocietyName = alig.PutRight(Set.Rows[a]["SO_NAME"].ToString().Trim(), ' ', 15);
                        string SocietyCode = alig.PutLeft(Set.Rows[a]["M_SOC"].ToString().Trim(), ' ', 5);
                        string IndentCentre = alig.PutLeft(Set.Rows[a]["M_IND_CN"].ToString().Trim(), ' ', 5);
                        string EARLY = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["EARLY"].ToString()).ToString("0.00").Trim(), ' ', 12);
                        string GENRAL = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["GENRAL"].ToString()).ToString("0.00").Trim(), ' ', 12);
                        string REJECTED = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["REJECTED"].ToString()).ToString("0.00").Trim(), ' ', 12);
                        string BURNT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["BURNT"].ToString()).ToString("0.00").Trim(), ' ', 12);
                        string TOTAL = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["TOTAL"].ToString()).ToString("0.00").Trim(), ' ', 15);
                        string TOTALAMOUNT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["TOTALAMOUNT"].ToString()).ToString("0.00").Trim(), ' ', 15);

                        row += 2;
                        if (centre != CenterCode)
                        {
                            strb.Append("".PadLeft(1) + " " + CenterCode + " " + CentreName);
                            strb.Append("\r\n");
                            centre = CenterCode;

                        }
                        if (society != SocietyCode)
                        {
                            strb.Append("".PadLeft(1) + " " + SocietyCode + " " + SocietyName);
                            strb.Append("\r\n");
                            society = SocietyCode;

                        }
                        strb.Append("".PadLeft(4) + "Indent Centre" + IndentCentre + "         " + EARLY + " " + GENRAL + " " + REJECTED + " " + BURNT + " " + TOTAL + " " + TOTALAMOUNT);
                        strb.Append("\r\n");
                        early += Convert.ToDecimal(Set.Rows[a]["EARLY"].ToString());
                        genral += Convert.ToDecimal(Set.Rows[a]["GENRAL"].ToString());
                        reject += Convert.ToDecimal(Set.Rows[a]["REJECTED"].ToString());
                        burnt += Convert.ToDecimal(Set.Rows[a]["BURNT"].ToString());
                        total += Convert.ToDecimal(Set.Rows[a]["TOTAL"].ToString());
                        totalamo += Convert.ToDecimal(Set.Rows[a]["TOTALAMOUNT"].ToString());
                     
                        //strb.Append("".PadLeft(1) + " " + CenterCode + " " + CentreName);
                        //strb.Append("\r\n");
                        //strb.Append("".PadLeft(4) + "Indent Centre" + IndentCentre + " " + EARLY + " " + GENRAL + " " + REJECTED + " " + BURNT + " " + TOTAL + " " + TOTALAMOUNT);
                        //strb.Append("\r\n");
                        //strb.Append("".PadLeft(1) + " " + SocietyCode + " " + SocietyName);
                        //strb.Append("\r\n");
                        //strb.Append("".PadLeft(4) + "Weighment Centre Total --> ");
                        //strb.Append("\r\n");
                        //strb.Append("\r\n");
                    }
                    }
                strb.Append("\r\n");
                strb.Append("=======================================================================================================================================");
                strb.Append("\r\n");
                strb.Append("".PadLeft(5) + "State Total Weighment --> " + early.ToString("0.00").PadLeft(12) + "" + genral.ToString("0.00").PadLeft(13) + "" + reject.ToString("0.00").PadLeft(13) + "" + burnt.ToString("0.00").PadLeft(13) + "" + total.ToString("0.00").PadLeft(16) + "" + totalamo.ToString("0.00").PadLeft(16));
                strb.Append("\r\n");
                strb.Append("=======================================================================================================================================");
                if (row > 50)
                    {
                        row = 0;
                        pageNo++;
                        // Call REport column Header
                        strb.Append(CentrePurchaseSummary_Head(pageNo,  dtFrom,  dtTo,  type));
                        // End Report column Header
                    }
                
                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("Centre Cane Purchase Summary(Weighment Centre Wise).txt ", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("Centre Cane Purchase Summary (Weighment Centre Wise" , strb.ToString());
                            frm.ShowDialog();
                        }
                    }
                    catch (Exception ex)
                    {
                        if (IsForm)
                            MessageBox.Show(ex.Message);
                    }
                }
            }
            else
            {
                if (IsForm)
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

