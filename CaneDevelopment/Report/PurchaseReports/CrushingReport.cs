using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Report
{

    public partial class CrushingReport : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        decimal Cavg = 0, tsavg = 0, tmavg = 0, tlavg = 0, cntavg = 0;
        int _yardtotal = 0, YardTotal = 0;
        public CrushingReport()
        {
            InitializeComponent();
        }
        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = Constr.getDateTime();
            dtpfromDDate.Value = dtCur;

        }
        public string CrushingReport_Head(int pageNo)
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
            strb.Append("".PadRight(1) + " CrushingReport                     ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtpfromDDate.Value.ToString("dd/MM/yyyy"), ' ', 10) + "  TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("________________________________________________________________________________________________________________________");
            strb.Append("\r\n");
            strb.Append("                                  <------------Today Date---------->         <------------Todate Date---------->");
            strb.Append("\r\n");
            strb.Append("                                   No.       Quantity       Average           No.       Quantity       Average ");
            strb.Append("\r\n");
            strb.Append("________________________________________________________________________________________________________________________");

            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            processReport(dtpfromDDate.Value, true);
        }

        public int processReport(DateTime dtFrom, bool IsForm)
        {
            int ReportStatus = 0;
            StringBuilder strb = new StringBuilder();
            Int32 pageNo = 0; Int32 row = 0;
            //decimal TotalGross = 0, TotalTare = 0;
            // Call REport column Header
            strb.Append(CrushingReport_Head(pageNo));
            // End Report column Header
            DataTable Set = ERS.CrushingmodedeatispurchaseUpToday(dtFrom);
            DataTable Set1 = ERS.CrushingmodedeatispurchaseUpTodate(dtFrom);
            if (Set != null && Set.Rows.Count > 0)
            {
                strb.Append("\r\n");
                strb.Append("Gate Purchase                                         UTTAR PRADESH");
                strb.Append("\r\n");
                int CARTCountt, TROLLYCountt, TROLLY40Countt;
                decimal CARTT, AVGCARTT, TROLLYT,AVGTROLLYT, TROLLY40t, AVGTROLLY40t;
                int.TryParse(Set.Rows[0]["CARTCount"].ToString(), out CARTCountt);
                decimal.TryParse(Set.Rows[0]["CART"].ToString(), out CARTT);
                decimal.TryParse(Set.Rows[0]["AVGCART"].ToString(), out AVGCARTT);
                int.TryParse(Set.Rows[0]["TROLLYCount"].ToString(), out TROLLYCountt);
                decimal.TryParse(Set.Rows[0]["TROLLY"].ToString(), out TROLLYT);
                decimal.TryParse(Set.Rows[0]["AVGTROLLY"].ToString(), out AVGTROLLYT);
                int.TryParse(Set.Rows[0]["TROLLY40Count"].ToString(), out TROLLY40Countt);
                decimal.TryParse(Set.Rows[0]["TROLLY40"].ToString(), out TROLLY40t);
                decimal.TryParse(Set.Rows[0]["AVGTROLLY40"].ToString(), out AVGTROLLY40t);
                //TODAY
                string NOCART = alig.PutLeft(CARTCountt.ToString().Trim(), ' ', 5);
                string CART = alig.PutLeft(CARTT.ToString("0.00").Trim(), ' ', 8);
                string AVGCART = alig.PutLeft(AVGCARTT.ToString("0.00").Trim(), ' ', 8);
                string NOTROLLY = alig.PutLeft(TROLLYCountt.ToString().Trim(), ' ', 5);
                string TROLLY = alig.PutLeft(TROLLYT.ToString("0.00").Trim(), ' ', 8);
                string AVGTROLLY = alig.PutLeft(TROLLYCountt.ToString("0.00").Trim(), ' ', 8);
                string NOTROLLY40 = alig.PutLeft(TROLLY40Countt.ToString().Trim(), ' ', 5);
                string TROLLY40 = alig.PutLeft(TROLLY40t.ToString("0.00").Trim(), ' ', 8);
                string AVGTROLLY40 = alig.PutLeft(AVGTROLLY40t.ToString("0.00").Trim(), ' ', 8);
                //TODATE
                int TCARTCountt, TTROLLYCountt, TTROLLY40Countt;
                decimal TCARTT, TAVGCARTT, TTROLLYT, TAVGTROLLYT, TTROLLY40t, TAVGTROLLY40t;
                int.TryParse(Set1.Rows[0]["CARTCount"].ToString(), out TCARTCountt);
                decimal.TryParse(Set1.Rows[0]["CART"].ToString(), out TCARTT);
                decimal.TryParse(Set1.Rows[0]["AVGCART"].ToString(), out TAVGCARTT);
                int.TryParse(Set1.Rows[0]["TROLLYCount"].ToString(), out TTROLLYCountt);
                decimal.TryParse(Set1.Rows[0]["TROLLY"].ToString(), out TTROLLYT);
                decimal.TryParse(Set1.Rows[0]["AVGTROLLY"].ToString(), out TAVGTROLLYT);
                int.TryParse(Set1.Rows[0]["TROLLY40Count"].ToString(), out TTROLLY40Countt);
                decimal.TryParse(Set1.Rows[0]["TROLLY40"].ToString(), out TTROLLY40t);
                decimal.TryParse(Set1.Rows[0]["AVGTROLLY40"].ToString(), out TAVGTROLLY40t);

                string TNOCART = alig.PutLeft(TCARTCountt.ToString("0.00").Trim(), ' ',5);
                string TCART = alig.PutLeft(TCARTT.ToString("0.00").Trim(), ' ',8);
                string TAVGCART = alig.PutLeft(TAVGCARTT.ToString("0.00").Trim(), ' ',8);
                string TNOTROLLY = alig.PutLeft(TTROLLYCountt.ToString().Trim(), ' ',5);
                string TTROLLY = alig.PutLeft(TTROLLYT.ToString("0.00").Trim(), ' ',8);
                string TAVGTROLLY = alig.PutLeft(TTROLLYCountt.ToString("0.00").Trim(),' ',8);
                string TNOTROLLY40 = alig.PutLeft(TTROLLY40Countt.ToString().Trim(), ' ',5);
                string TTROLLY40 = alig.PutLeft(TTROLLY40t.ToString("0.00").Trim(), ' ',8);
                string TAVGTROLLY40 = alig.PutLeft(TAVGTROLLY40t.ToString("0.00").Trim(), ' ',8);

                strb.Append("\r\n");
                strb.Append("".PadLeft(15) + "    CART->        " + NOCART + "       " + CART + "      " + AVGCART + "         " + TNOCART + "       " + TCART + "      " + TAVGCART);
                strb.Append("\r\n");
                strb.Append("".PadLeft(15) + "  TROLLY->        " + NOTROLLY + "       " + TROLLY + "      " + AVGTROLLY + "         " + TNOTROLLY + "       " + TTROLLY + "      " + TAVGTROLLY);
                strb.Append("\r\n");
                strb.Append("".PadLeft(15) + "TROLLY40->        " + NOTROLLY40 + "       " + TROLLY40 + "      " + AVGTROLLY40 + "         " + TNOTROLLY40 + "       " + TTROLLY40 + "      " + TAVGTROLLY40);
                strb.Append("\r\n");
               
                int TOTALMODE; int TOTALTODATEMODE;
                decimal TOTALQTY; decimal TOTALTODATEQTY;

                TOTALMODE = CARTCountt + TROLLYCountt + TROLLY40Countt;
                TOTALQTY = CARTT + TROLLYT + TROLLY40t;
                TOTALTODATEMODE = TCARTCountt + TTROLLYCountt + TTROLLY40Countt;
                TOTALTODATEQTY = TCARTT + TTROLLYT + TTROLLY40t;
                
                strb.Append("\r\n");
                strb.Append("".PadLeft(15) + "UP TOTAL-> " + TOTALMODE.ToString().PadLeft(12) + "   " + TOTALQTY.ToString("0.00").PadLeft(12)+ "" + TOTALTODATEMODE.ToString("").PadLeft(28) + "   " + TOTALTODATEQTY.ToString("0.00").PadLeft(12));
                strb.Append("\r\n");

                DataTable SET = ERS.CrushingmodedeatispurchaseBiharToday(dtFrom);
                DataTable SET1 = ERS.CrushingmodedeatispurchaseBiharTodate(dtFrom);
                if (SET != null && SET.Rows.Count > 0)
                {
                    strb.Append("\r\n");
                    strb.Append("Gate Purchase                                         BIHAR");
                    strb.Append("\r\n");
                    int BCARTCountt, BTROLLYCountt, BTROLLY40Countt;
                    decimal BCARTt, BAVGCARTt, BTROLLYt, BAVGTROLLYt, BTROLLY40t, BAVGTROLLY40t;
                    int.TryParse(SET.Rows[0]["CARTCount"].ToString(), out BCARTCountt);
                    decimal.TryParse(SET.Rows[0]["CART"].ToString(), out BCARTt);
                    decimal.TryParse(SET.Rows[0]["AVGCART"].ToString(), out BAVGCARTt);
                    int.TryParse(SET.Rows[0]["TROLLYCount"].ToString(), out BTROLLYCountt);
                    decimal.TryParse(SET.Rows[0]["TROLLY"].ToString(), out BTROLLYt);
                    decimal.TryParse(SET.Rows[0]["AVGTROLLY"].ToString(), out BAVGTROLLYt);
                    int.TryParse(SET.Rows[0]["TROLLY40Count"].ToString(), out BTROLLY40Countt);
                    decimal.TryParse(SET.Rows[0]["TROLLY40"].ToString(), out BTROLLY40t);
                    decimal.TryParse(SET.Rows[0]["AVGTROLLY40"].ToString(), out BAVGTROLLY40t);
                    //TODAY
                    string BNOCART = alig.PutLeft(BCARTCountt.ToString().Trim(), ' ', 5);
                    string BCART = alig.PutLeft(BCARTt.ToString("0.00").Trim(), ' ', 8);
                    string BAVGCART = alig.PutLeft(BAVGCARTt.ToString("0.00").Trim(), ' ', 8);
                    string BNOTROLLY = alig.PutLeft(BTROLLYCountt.ToString().Trim(), ' ', 5);
                    string BTROLLY = alig.PutLeft(BTROLLYt.ToString("0.00").Trim(), ' ', 8);
                    string BAVGTROLLY = alig.PutLeft(BAVGTROLLYt.ToString("0.00").Trim(), ' ', 8);
                    string BNOTROLLY40 = alig.PutLeft(BTROLLY40Countt.ToString().Trim(), ' ', 5);
                    string BTROLLY40 = alig.PutLeft(BTROLLY40t.ToString("0.00").Trim(), ' ', 8);
                    string BAVGTROLLY40 = alig.PutLeft(BAVGTROLLY40t.ToString("0.00").Trim(), ' ', 8);
                    //TODATE
                    int TBCARTCountt, TBTROLLYCountt,TBTROLLY40Countt;
                    decimal TBCARTt, TBAVGCARTt, TBTROLLYt, TBAVGTROLLYt, TBTROLLY40t, TBAVGTROLLY40t;
                    int.TryParse(SET1.Rows[0]["CARTCount"].ToString(), out TBCARTCountt);
                    decimal.TryParse(SET1.Rows[0]["CART"].ToString(), out TBCARTt);
                    decimal.TryParse(SET1.Rows[0]["AVGCART"].ToString(), out TBAVGCARTt);
                    int.TryParse(SET1.Rows[0]["TROLLYCount"].ToString(), out TBTROLLYCountt);
                    decimal.TryParse(SET1.Rows[0]["TROLLY"].ToString(), out TBTROLLYt);
                    decimal.TryParse(SET1.Rows[0]["AVGTROLLY"].ToString(), out TBAVGTROLLYt);
                    int.TryParse(SET1.Rows[0]["TROLLY40Count"].ToString(), out TBTROLLY40Countt);
                    decimal.TryParse(SET1.Rows[0]["TROLLY40"].ToString(), out TBTROLLY40t);
                    decimal.TryParse(SET1.Rows[0]["AVGTROLLY40"].ToString(), out TBAVGTROLLY40t);

                    string TBNOCART = alig.PutLeft(TBCARTCountt.ToString().Trim(), ' ', 5);
                    string TBCART = alig.PutLeft(TBCARTt.ToString("0.00").Trim(), ' ', 8);
                    string TBAVGCART = alig.PutLeft(TBAVGCARTt.ToString("0.00").Trim(), ' ', 8);
                    string TBNOTROLLY = alig.PutLeft(TBTROLLYCountt.ToString().Trim(), ' ', 5);
                    string TBTROLLY = alig.PutLeft(TBTROLLYt.ToString("0.00").Trim(), ' ', 8);
                    string TBAVGTROLLY = alig.PutLeft(TBAVGTROLLYt.ToString("0.00").Trim(), ' ', 8);
                    string TBNOTROLLY40 = alig.PutLeft(TBTROLLY40Countt.ToString().Trim(), ' ', 5);
                    string TBTROLLY40 = alig.PutLeft(TBTROLLY40t.ToString("0.00").Trim(), ' ', 8);
                    string TBAVGTROLLY40 = alig.PutLeft(TBAVGTROLLY40t.ToString("0.00").Trim(), ' ', 8);

                    strb.Append("\r\n");
                    strb.Append("".PadLeft(15) + "    CART->        " + BNOCART + "       " + BCART + "      " + BAVGCART + "         " + TBNOCART + "       " + TBCART + "      " + TBAVGCART);
                    strb.Append("\r\n");
                    strb.Append("".PadLeft(15) + "  TROLLY->        " + BNOTROLLY + "       " + BTROLLY + "      " + BAVGTROLLY + "         " + TBNOTROLLY + "       " + TBTROLLY + "      " + TBAVGTROLLY);
                    strb.Append("\r\n");
                    strb.Append("".PadLeft(15) + "TROLLY40->        " + BNOTROLLY40 + "       " + BTROLLY40 + "      " + BAVGTROLLY40 + "         " + TBNOTROLLY40 + "       " + TBTROLLY40 + "      " + TBAVGTROLLY40);
                    strb.Append("\r\n");

                    int BTOTALMODE; int BTOTALTODATEMODE;
                    decimal BTOTALQTY; decimal BTOTALTODATEQTY;

                    BTOTALMODE = BCARTCountt+BTROLLYCountt+BTROLLY40Countt;
                    BTOTALQTY = BCARTt + BTROLLYt + BTROLLY40t; ;
                    BTOTALTODATEMODE = TBCARTCountt + TBTROLLYCountt + TBTROLLY40Countt;
                    BTOTALTODATEQTY = TBCARTt + TBTROLLYt + TBTROLLY40t;

                    strb.Append("\r\n");
                    strb.Append("".PadLeft(12) + "BIHAR TOTAL-> " + BTOTALMODE.ToString().PadLeft(12) + "   " + BTOTALQTY.ToString("0.00").PadLeft(12) + "" + BTOTALTODATEMODE.ToString("").PadLeft(28) + "   " + BTOTALTODATEQTY.ToString("0.00").PadLeft(12));
                    strb.Append("\r\n");
                    #region Percent of Total
                    DataTable SUM1 = ERS.SumofPurchase(dtFrom);
                    decimal PurchaseTodayTotal, PurchaseTodateTotal;
                    decimal.TryParse(SUM1.Rows[0]["TODAY"].ToString(), out PurchaseTodayTotal);
                    decimal.TryParse(SUM1.Rows[0]["TODATE"].ToString(), out PurchaseTodateTotal);

                    DataTable SUM2 = ERS.SumofCentre(dtFrom);
                    decimal CentreTodayTotal, CentreTodateTotal;
                    decimal.TryParse(SUM2.Rows[0]["TODAY"].ToString(), out CentreTodayTotal);
                    decimal.TryParse(SUM2.Rows[0]["TODATE"].ToString(), out CentreTodateTotal);

                    decimal GrandTotalToday, GrandTotalTodate;
                    GrandTotalToday = PurchaseTodayTotal + CentreTodayTotal;
                    GrandTotalTodate = PurchaseTodateTotal + CentreTodateTotal;

                    decimal PercentGateToday, PercentGateTodate;

                    if (GrandTotalToday!=0 && GrandTotalTodate!=0)
                    {
                        PercentGateToday = PurchaseTodayTotal / GrandTotalToday * 100;
                        PercentGateTodate = PurchaseTodateTotal / GrandTotalTodate * 100;
                    }
                    else
                    {
                        PercentGateToday = 0;
                        PercentGateTodate = 0;
                    }

                    decimal PercentCentreToday, PercentCentreTodate;

                    if (GrandTotalToday!=0 && GrandTotalTodate!=0)
                    {
                        PercentCentreToday = CentreTodayTotal / GrandTotalToday * 100;
                        PercentCentreTodate = CentreTodateTotal / GrandTotalTodate * 100;
                    }
                  else
                    {
                        PercentCentreToday = 0;
                        PercentCentreTodate = 0;
                    }
                    #endregion
 
                    decimal TotalGateQty, TotalTodateGateQty;
                    TotalGateQty = BTOTALQTY + TOTALQTY;
                    TotalTodateGateQty = BTOTALTODATEQTY + TOTALTODATEQTY;
                    strb.Append("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                    strb.Append("\r\n");
                    strb.Append("".PadLeft(13) + "GATE TOTAL-> " + TotalGateQty.ToString("0.00").PadLeft(27) + "" + PercentGateToday.ToString("0.00").PadLeft(14) + "" + TotalTodateGateQty.ToString("0.00").PadLeft(29)+"" + PercentGateTodate.ToString("0.00").PadLeft(14));
                    strb.Append("\r\n");
                   
                    DataTable CSET1 = ERS.CrushingmodedeatisRecipttoday(dtFrom);
                    DataTable CSET = ERS.CrushingmodedeatisRecipttodate(dtFrom);
                    if (CSET1 != null && CSET1.Rows.Count > 0)
                    {
                        strb.Append("________________________________________________________________________________________________________________________");
                        strb.Append("\r\n");
                        strb.Append("Centre Recipt                                         UTTAR PRADESH");
                        strb.Append("\r\n");
                        //Today
                        int TRUCK10WCount, TROLLACount;
                        decimal TRUCK10Wt, AVGTRUCK10Wt, TROLLAt, AVGTROLLAt;

                        int.TryParse(CSET1.Rows[0]["TRUCK10WCount"].ToString(), out TRUCK10WCount);
                        decimal.TryParse(CSET1.Rows[0]["TRUCK10W"].ToString(), out TRUCK10Wt);
                        decimal.TryParse(CSET1.Rows[0]["AVGTRUCK10W"].ToString(), out AVGTRUCK10Wt);
                        int.TryParse(CSET1.Rows[0]["TROLLACount"].ToString(), out TROLLACount);
                        decimal.TryParse(CSET1.Rows[0]["TROLLA"].ToString(), out TROLLAt);
                        decimal.TryParse(CSET1.Rows[0]["AVGTROLLA"].ToString(), out AVGTROLLAt);

                        string NOTRUCK10W = alig.PutLeft(TRUCK10WCount.ToString().Trim(), ' ', 5);
                        string TRUCK10W = alig.PutLeft(TRUCK10Wt.ToString("0.00").Trim(), ' ', 8);
                        string AVGTRUCK10W = alig.PutLeft(AVGTRUCK10Wt.ToString("0.00").Trim(), ' ', 8);
                        string NOTROLLA = alig.PutLeft(TROLLACount.ToString().Trim(), ' ', 5);
                        string TROLLA = alig.PutLeft(TROLLAt.ToString("0.00").Trim(), ' ', 8);
                        string AVGTROLLA = alig.PutLeft(AVGTROLLAt.ToString("0.00").Trim(), ' ', 8);
                        //Todate
                        int TTRUCK10WCount, TTROLLACount;
                        decimal TTRUCK10Wt, TAVGTRUCK10Wt, TTROLLAt, TAVGTROLLAt;

                        int.TryParse(CSET.Rows[0]["TRUCK10WCount"].ToString(), out TTRUCK10WCount);
                        decimal.TryParse(CSET.Rows[0]["TRUCK10W"].ToString(), out TTRUCK10Wt);
                        decimal.TryParse(CSET.Rows[0]["AVGTRUCK10W"].ToString(), out TAVGTRUCK10Wt);
                        int.TryParse(CSET.Rows[0]["TROLLACount"].ToString(), out TTROLLACount);
                        decimal.TryParse(CSET.Rows[0]["TROLLA"].ToString(), out TTROLLAt);
                        decimal.TryParse(CSET.Rows[0]["AVGTROLLA"].ToString(), out TAVGTROLLAt);

                        string TNOTRUCK10W = alig.PutLeft(TTRUCK10WCount.ToString().Trim(), ' ', 5);
                        string TTRUCK10W = alig.PutLeft(TTRUCK10Wt.ToString("0.00").Trim(), ' ', 8);
                        string TAVGTRUCK10W = alig.PutLeft(TAVGTRUCK10Wt.ToString("0.00").Trim(), ' ', 8);
                        string TNOTROLLA = alig.PutLeft(TTROLLACount.ToString().Trim(), ' ', 5);
                        string TTROLLA = alig.PutLeft(TTROLLAt.ToString("0.00").Trim(), ' ', 8);
                        string TAVGTROLLA = alig.PutLeft(TAVGTROLLAt.ToString("0.00").Trim(), ' ', 8);
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(12) + "TRUCK (10W)->        " + NOTRUCK10W + "       " + TRUCK10W + "      " + AVGTRUCK10W + "         " + TNOTRUCK10W + "       " + TTRUCK10W + "      " + TAVGTRUCK10W);
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(12) + "     TROLLA->        " + NOTROLLA + "       " + TROLLA + "      " + AVGTROLLA + "         " + TNOTROLLA + "       " + TTROLLA + "      " + TAVGTROLLA);
                        strb.Append("\r\n");

                        int Totalmode, Totaltodatemode;
                        decimal TotalQty, TotaltodateQty;
                        Totalmode = TRUCK10WCount + TROLLACount;
                        Totaltodatemode = TTRUCK10WCount + TTROLLACount;
                        TotalQty = TRUCK10Wt + TROLLAt;
                        TotaltodateQty = TTRUCK10Wt + TTROLLAt;

                        strb.Append("\r\n");
                        strb.Append("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(11) + "CENTRE TOTAL-> " + Totalmode.ToString().PadLeft(12) + "   " + TotalQty.ToString("0.00").PadLeft(12) + "" + PercentCentreToday.ToString("0.00").PadLeft(14) + "" + Totaltodatemode.ToString("").PadLeft(14) + "   " + TotaltodateQty.ToString("0.00").PadLeft(12)+"" + PercentCentreTodate.ToString("0.00").PadLeft(14));
                        strb.Append("\r\n");
                       

                        decimal GTotaltodayQty,GTotaltodateQty;

                        GTotaltodayQty = TotalGateQty+ TotalQty;

                        GTotaltodateQty = TotalTodateGateQty+ TotaltodateQty;

                        strb.Append("________________________________________________________________________________________________________________________");
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(4) + "G R A N D T O T A L-> " + GTotaltodayQty.ToString("0.00").PadLeft(27) + " " + GTotaltodateQty.ToString("0.00").PadLeft(42));
                        strb.Append("\r\n");
                        strb.Append("________________________________________________________________________________________________________________________");
                        strb.Append("\r\n");
                    
                        DataTable SetUp = ERS.UPTODAYWT(dtFrom);
                        decimal UPTODAY;
                        decimal.TryParse(SetUp.Rows[0]["D1"].ToString(), out UPTODAY);
                        string UPTODAYWt = alig.PutLeft(UPTODAY.ToString("0.00").Trim(), ' ', 8);
                        decimal PercentUP;
                        string APercentUP;
                        if (GTotaltodayQty!=0)
                        {
                            PercentUP = UPTODAY / GTotaltodayQty * 100;
                            PercentUP = decimal.Round(PercentUP, 2);
                            APercentUP = alig.PutLeft(PercentUP.ToString().Trim(), ' ', 5);

                        }
                        else
                        {
                            PercentUP = 0;
                            APercentUP = alig.PutLeft(PercentUP.ToString().Trim(), ' ', 5);
                        }

                        DataTable SetUpR = ERS.UPTODAYWTR(dtFrom);
                        decimal UPTODAYR;
                        decimal.TryParse(SetUpR.Rows[0]["D2"].ToString(), out UPTODAYR);
                        string UPTODAYWtr = alig.PutLeft(UPTODAYR.ToString("0.00").Trim(), ' ', 8);
                        decimal PercentUPR;
                        string APercentUPR;
                        if (UPTODAYR!=0 && UPTODAY!=0)
                        {
                            PercentUPR = UPTODAYR / UPTODAY * 100;
                            PercentUPR = decimal.Round(PercentUPR, 2);
                            APercentUPR = alig.PutLeft(PercentUPR.ToString().Trim(), ' ', 5);
                        }
                        else
                        {
                            PercentUPR = 0;
                            APercentUPR = alig.PutLeft(PercentUPR.ToString().Trim(), ' ', 5);
                        }
                       
                        DataTable SetUpA = ERS.UPTODAYWTA(dtFrom);

                        decimal UPTODAYA;
                        decimal.TryParse(SetUpA.Rows[0]["D3"].ToString(), out UPTODAYA);
                        string UPTODAYWta = alig.PutLeft(UPTODAYA.ToString("0.00").Trim(), ' ', 8);

                        decimal PercentUPA;
                        string APercentUPA;
                        if (UPTODAYA!=0 && UPTODAY!=0)
                        {
                            PercentUPA = UPTODAYA / UPTODAY * 100;
                            PercentUPA = decimal.Round(PercentUPA, 2);
                            APercentUPA = alig.PutLeft(PercentUPA.ToString().Trim(), ' ', 5);
                        }
                        else
                        {
                            PercentUPA = 0;
                            APercentUPA = alig.PutLeft(PercentUPA.ToString().Trim(), ' ', 5);
                        }

                        DataTable SetBI = ERS.BIHARTODAYWT(dtFrom);
                        decimal BITODAYA;
                        decimal.TryParse(SetBI.Rows[0]["BIHARTODAYTOTAL"].ToString(), out BITODAYA);
                        string BITODAY = alig.PutLeft(BITODAYA.ToString("0.00").Trim(), ' ', 8);
                        decimal PercentBI;
                        string APercentBI;
                        if (GTotaltodayQty!=0)
                        {
                            PercentBI = BITODAYA / GTotaltodayQty * 100;
                            PercentBI = decimal.Round(PercentBI, 2);
                            APercentBI = alig.PutLeft(PercentBI.ToString().Trim(), ' ', 5);
                        }
                        else
                        {
                            PercentBI = 0;
                            APercentBI = alig.PutLeft(PercentBI.ToString().Trim(), ' ', 5);
                        }

                        DataTable SetUpt = ERS.UPTODATEWT(dtFrom);
                        decimal UPTODATE;
                        decimal.TryParse(SetUpt.Rows[0]["D4"].ToString(), out UPTODATE);
                        string UPTODATEWt = alig.PutLeft(UPTODATE.ToString("0.00").Trim(), ' ', 10);
                        decimal PercentUPT;
                        string APercentUPT;
                        if (GTotaltodateQty!=0)
                        {
                            PercentUPT = UPTODATE / GTotaltodateQty * 100;
                            PercentUPT = decimal.Round(PercentUPT, 2);
                            APercentUPT = alig.PutLeft(PercentUPT.ToString().Trim(), ' ', 5);
                        }
                        else
                        {
                            PercentUPT = 0;
                            APercentUPT = alig.PutLeft(PercentUPT.ToString().Trim(), ' ', 5);
                        }

                        DataTable SetUptR = ERS.UPTODATEWTR(dtFrom);
                        decimal UPTODATER;
                        decimal.TryParse(SetUptR.Rows[0]["D5"].ToString(), out UPTODATER);
                        string UPTODATEWtr = alig.PutLeft(UPTODATER.ToString("0.00").Trim(), ' ', 10);

                        decimal PercentUPTR;
                        string APercentUPTR;
                        if (UPTODATER!=0 && UPTODATE!=0)
                        {
                            PercentUPTR = UPTODATER / UPTODATE * 100;
                            PercentUPTR = decimal.Round(PercentUPTR, 2);
                            APercentUPTR = alig.PutLeft(PercentUPTR.ToString().Trim(), ' ', 5);
                        }
                        else
                        {
                            PercentUPTR = 0;
                            APercentUPTR = alig.PutLeft(PercentUPTR.ToString().Trim(), ' ', 5);
                        }
                       

                        DataTable SetUptA = ERS.UPTODATEWTA(dtFrom);
                        decimal UPTODATEA;
                        decimal.TryParse(SetUptA.Rows[0]["D6"].ToString(), out UPTODATEA);
                        string UPTODATEWta = alig.PutLeft(UPTODATEA.ToString("0.00").Trim(), ' ', 10);

                        decimal PercentUPTA;
                        string APercentUPTA;
                        if (UPTODATEA!=0 && UPTODATE!=0)
                        {
                            PercentUPTA = UPTODATEA / UPTODATE * 100;
                            PercentUPTA = decimal.Round(PercentUPTA, 2);
                            APercentUPTA = alig.PutLeft(PercentUPTA.ToString().Trim(), ' ', 5);
                        }
                        else
                        {
                            PercentUPTA = 0;
                            APercentUPTA = alig.PutLeft(PercentUPTA.ToString().Trim(), ' ', 5);
                        }

                        DataTable SetBIt = ERS.BIHARTODATEWT(dtFrom);
                        decimal BITODATEA;
                        decimal.TryParse(SetBIt.Rows[0]["BIHARTODATETOTAL"].ToString(), out BITODATEA);
                        string BITODATE = alig.PutLeft(BITODATEA.ToString("0.00").Trim(), ' ', 10);
                        decimal PercentBIT;
                        string APercentBIT;
                        if (GTotaltodateQty!=0)
                        {
                            PercentBIT = BITODATEA / GTotaltodateQty * 100;
                            PercentBIT = decimal.Round(PercentBIT, 2);
                            APercentBIT = alig.PutLeft(PercentBIT.ToString().Trim(), ' ', 5);
                        }
                        else
                        {
                            PercentBIT = 0;
                            APercentBIT = alig.PutLeft(PercentBIT.ToString().Trim(), ' ', 5);
                        }
                        strb.Append("\r\n"); 
                        strb.Append("".PadLeft(12) + "  U.P. ----->        " + APercentUP + "       " + UPTODAYWt + "                       " + APercentUPT + "     " + UPTODATEWt );
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(12) + "  U.P.(R) -->        " + APercentUPR + "       " + UPTODAYWtr + "                       " + APercentUPTR + "     " + UPTODATEWtr);
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(12) + "  U.P.(A) -->        " + APercentUPA + "       " + UPTODAYWta + "                       " + APercentUPTA + "     " + UPTODATEWta);
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(12) + "  Bihar   -->        " + APercentBI + "       " + BITODAY + "                       " + APercentBIT + "     " + BITODATE);
                        strb.Append("\r\n");
                        strb.Append("========================================================================================================================");
                        strb.Append("\r\n");

                        DataTable OSOCM = ERS.PURCHASEMILLPURO(dtFrom);
                        DataTable OSOCT = ERS.CENTRETRUCKDATO(dtFrom);

                        decimal PRATAPPUROM, BHATPARRANIOM, BAITALPUROM, DEORIAOM, LARROADOM, BARAHAJOM, BHATANIOM, SALEMPUROM, NONKHARKHUKHUNDUOM, SATRAONOM, RASARAOM, GHOSHIOM,
                                 DHURIAPAROM, ZDCMAIRWAOM, ZDCNEWSIWANOM, ZDCHATHUWAOM, ZDCDHANAHAOM, SASAMUSASUGARMILLAREAOM;

                        decimal.TryParse(OSOCM.Rows[0]["PRATAPPUR"].ToString(), out PRATAPPUROM);
                        decimal.TryParse(OSOCM.Rows[0]["BHATPARRANI"].ToString(), out BHATPARRANIOM);
                        decimal.TryParse(OSOCM.Rows[0]["BAITALPUR"].ToString(), out BAITALPUROM);
                        decimal.TryParse(OSOCM.Rows[0]["DEORIA"].ToString(), out DEORIAOM);
                        decimal.TryParse(OSOCM.Rows[0]["LARROAD"].ToString(), out LARROADOM);
                        decimal.TryParse(OSOCM.Rows[0]["BARAHAJ"].ToString(), out BARAHAJOM);
                        decimal.TryParse(OSOCM.Rows[0]["BHATANI"].ToString(), out BHATANIOM);
                        decimal.TryParse(OSOCM.Rows[0]["SALEMPUR"].ToString(), out SALEMPUROM);
                        decimal.TryParse(OSOCM.Rows[0]["NONKHARKHUKHUNDU"].ToString(), out NONKHARKHUKHUNDUOM);
                        decimal.TryParse(OSOCM.Rows[0]["SATRAON"].ToString(), out SATRAONOM);
                        decimal.TryParse(OSOCM.Rows[0]["RASARA"].ToString(), out RASARAOM);
                        decimal.TryParse(OSOCM.Rows[0]["GHOSHI"].ToString(), out GHOSHIOM);
                        decimal.TryParse(OSOCM.Rows[0]["DHURIAPAR"].ToString(), out DHURIAPAROM);
                        decimal.TryParse(OSOCM.Rows[0]["ZDCMAIRWA"].ToString(), out ZDCMAIRWAOM);
                        decimal.TryParse(OSOCM.Rows[0]["ZDCNEWSIWAN"].ToString(), out ZDCNEWSIWANOM);
                        decimal.TryParse(OSOCM.Rows[0]["ZDCHATHUWA"].ToString(), out ZDCHATHUWAOM);
                        decimal.TryParse(OSOCM.Rows[0]["ZDCDHANAHA"].ToString(), out ZDCDHANAHAOM);
                        decimal.TryParse(OSOCM.Rows[0]["SASAMUSASUGARMILLAREA"].ToString(), out SASAMUSASUGARMILLAREAOM);

                        decimal PRATAPPUROT, BHATPARRANIOT, BAITALPUROT, DEORIAOT, LARROADOT, BARAHAJOT, BHATANIOT, SALEMPUROT, NONKHARKHUKHUNDUOT, SATRAONOT, RASARAOT, GHOSHIOT,
                                DHURIAPAROT, ZDCMAIRWAOT, ZDCNEWSIWANOT, ZDCHATHUWAOT, ZDCDHANAHAOT, SASAMUSASUGARMILLAREAOT;

                        decimal.TryParse(OSOCT.Rows[0]["PRATAPPUR"].ToString(), out PRATAPPUROT);
                        decimal.TryParse(OSOCT.Rows[0]["BHATPARRANI"].ToString(), out BHATPARRANIOT);
                        decimal.TryParse(OSOCT.Rows[0]["BAITALPUR"].ToString(), out BAITALPUROT);
                        decimal.TryParse(OSOCT.Rows[0]["DEORIA"].ToString(), out DEORIAOT);
                        decimal.TryParse(OSOCT.Rows[0]["LARROAD"].ToString(), out LARROADOT);
                        decimal.TryParse(OSOCT.Rows[0]["BARAHAJ"].ToString(), out BARAHAJOT);
                        decimal.TryParse(OSOCT.Rows[0]["BHATANI"].ToString(), out BHATANIOT);
                        decimal.TryParse(OSOCT.Rows[0]["SALEMPUR"].ToString(), out SALEMPUROT);
                        decimal.TryParse(OSOCT.Rows[0]["NONKHARKHUKHUNDU"].ToString(), out NONKHARKHUKHUNDUOT);
                        decimal.TryParse(OSOCT.Rows[0]["SATRAON"].ToString(), out SATRAONOT);
                        decimal.TryParse(OSOCT.Rows[0]["RASARA"].ToString(), out RASARAOT);
                        decimal.TryParse(OSOCT.Rows[0]["GHOSHI"].ToString(), out GHOSHIOT);
                        decimal.TryParse(OSOCT.Rows[0]["DHURIAPAR"].ToString(), out DHURIAPAROT);
                        decimal.TryParse(OSOCT.Rows[0]["ZDCMAIRWA"].ToString(), out ZDCMAIRWAOT);
                        decimal.TryParse(OSOCT.Rows[0]["ZDCNEWSIWAN"].ToString(), out ZDCNEWSIWANOT);
                        decimal.TryParse(OSOCT.Rows[0]["ZDCHATHUWA"].ToString(), out ZDCHATHUWAOT);
                        decimal.TryParse(OSOCT.Rows[0]["ZDCDHANAHA"].ToString(), out ZDCDHANAHAOT);
                        decimal.TryParse(OSOCT.Rows[0]["SASAMUSASUGARMILLAREA"].ToString(), out SASAMUSASUGARMILLAREAOT);

                        decimal TPRATAPPUR, TBHATPARRANI, TBAITALPUR, TDEORIA, TLARROAD, TBARAHAJ, TBHATANI, TSALEMPUR, TNONKHARKHUKHUNDU, TSATRAON, TRASARA, TGHOSHI,
                             TDHURIAPAR, TZDCMAIRWA, TZDCNEWSIWAN, TZDCHATHUWA, TZDCDHANAHA, TSASAMUSASUGARMILLAREA;


                        TPRATAPPUR = PRATAPPUROM + PRATAPPUROT;
                        TBHATPARRANI = BHATPARRANIOM + BHATPARRANIOT;
                        TBAITALPUR = BAITALPUROM + BAITALPUROT;
                        TDEORIA = DEORIAOM + DEORIAOT;
                        TLARROAD = LARROADOM + LARROADOT;
                        TBARAHAJ = BARAHAJOM + BARAHAJOT;
                        TBHATANI = BHATANIOM + BHATANIOT;
                        TSALEMPUR = SALEMPUROM + SALEMPUROT;
                        TNONKHARKHUKHUNDU = NONKHARKHUKHUNDUOM + NONKHARKHUKHUNDUOT;
                        TSATRAON = SATRAONOM + SATRAONOT;
                        TRASARA = RASARAOM + RASARAOT;
                        TGHOSHI = GHOSHIOM + GHOSHIOT;
                        TDHURIAPAR = DHURIAPAROM + DHURIAPAROT;
                        TZDCMAIRWA = ZDCMAIRWAOM + ZDCMAIRWAOT;
                        TZDCNEWSIWAN = ZDCNEWSIWANOM + ZDCNEWSIWANOT;
                        TZDCHATHUWA = ZDCHATHUWAOM + ZDCHATHUWAOT;
                        TZDCDHANAHA = ZDCDHANAHAOM + ZDCDHANAHAOT;
                        TSASAMUSASUGARMILLAREA = SASAMUSASUGARMILLAREAOM + SASAMUSASUGARMILLAREAOT;
                        
                        string OTPRATAPPUR = alig.PutLeft(TPRATAPPUR.ToString("0.00").Trim(), ' ', 10);
                        string OTBHATPARRANI = alig.PutLeft(TBHATPARRANI.ToString("0.00").Trim(), ' ', 10);
                        string OTBAITALPUR = alig.PutLeft(TBAITALPUR.ToString("0.00").Trim(), ' ', 10);
                        string OTDEORIA = alig.PutLeft(TDEORIA.ToString("0.00").Trim(), ' ', 10);
                        string OTLARROAD = alig.PutLeft(TLARROAD.ToString("0.00").Trim(), ' ', 10);
                        string OTBARAHAJ = alig.PutLeft(TBARAHAJ.ToString("0.00").Trim(), ' ', 10);
                        string OTBHATANI = alig.PutLeft(TBHATANI.ToString("0.00").Trim(), ' ', 10);
                        string OTSALEMPUR = alig.PutLeft(TSALEMPUR.ToString("0.00").Trim(), ' ', 10);
                        string OTNONKHARKHUKHUNDU = alig.PutLeft(TNONKHARKHUKHUNDU.ToString("0.00").Trim(), ' ', 10);
                        string OTSATRAON = alig.PutLeft(TSATRAON.ToString("0.00").Trim(), ' ', 10);
                        string OTRASARA = alig.PutLeft(TRASARA.ToString("0.00").Trim(), ' ', 10);
                        string OTGHOSHI = alig.PutLeft(TGHOSHI.ToString("0.00").Trim(), ' ', 10);
                        string OTDHURIAPAR = alig.PutLeft(TDHURIAPAR.ToString("0.00").Trim(), ' ', 10);
                        string OTZDCMAIRWA = alig.PutLeft(TZDCMAIRWA.ToString("0.00").Trim(), ' ', 10);
                        string OTZDCNEWSIWAN = alig.PutLeft(TZDCNEWSIWAN.ToString("0.00").Trim(), ' ', 10);
                        string OTZDCHATHUWA = alig.PutLeft(TZDCHATHUWA.ToString("0.00").Trim(), ' ', 10);
                        string OTZDCDHANAHA = alig.PutLeft(TZDCDHANAHA.ToString("0.00").Trim(), ' ', 10);
                        string OTSASAMUSASUGARMILLAREA = alig.PutLeft(TSASAMUSASUGARMILLAREA.ToString("0.00").Trim(), ' ', 10);

                        DataTable TSOCM = ERS.PURCHASEMILLPURT(dtFrom);
                        DataTable TSOCT = ERS.CENTRETRUCKDATT(dtFrom);

                        decimal PRATAPPURTM, BHATPARRANITM, BAITALPURTM, DEORIATM, LARROADTM, BARAHAJTM, BHATANITM, SALEMPURTM, NONKHARKHUKHUNDUTM, SATRAONTM, RASARATM, GHOSHITM,
                                 DHURIAPARTM, ZDCMAIRWATM, ZDCNEWSIWANTM, ZDCHATHUWATM, ZDCDHANAHATM, SASAMUSASUGARMILLAREATM;

                        decimal.TryParse(TSOCM.Rows[0]["PRATAPPUR"].ToString(), out PRATAPPURTM);
                        decimal.TryParse(TSOCM.Rows[0]["BHATPARRANI"].ToString(), out BHATPARRANITM);
                        decimal.TryParse(TSOCM.Rows[0]["BAITALPUR"].ToString(), out BAITALPURTM);
                        decimal.TryParse(TSOCM.Rows[0]["DEORIA"].ToString(), out DEORIATM);
                        decimal.TryParse(TSOCM.Rows[0]["LARROAD"].ToString(), out LARROADTM);
                        decimal.TryParse(TSOCM.Rows[0]["BARAHAJ"].ToString(), out BARAHAJTM);
                        decimal.TryParse(TSOCM.Rows[0]["BHATANI"].ToString(), out BHATANITM);
                        decimal.TryParse(TSOCM.Rows[0]["SALEMPUR"].ToString(), out SALEMPURTM);
                        decimal.TryParse(TSOCM.Rows[0]["NONKHARKHUKHUNDU"].ToString(), out NONKHARKHUKHUNDUTM);
                        decimal.TryParse(TSOCM.Rows[0]["SATRAON"].ToString(), out SATRAONTM);
                        decimal.TryParse(TSOCM.Rows[0]["RASARA"].ToString(), out RASARATM);
                        decimal.TryParse(TSOCM.Rows[0]["GHOSHI"].ToString(), out GHOSHITM);
                        decimal.TryParse(TSOCM.Rows[0]["DHURIAPAR"].ToString(), out DHURIAPARTM);
                        decimal.TryParse(TSOCM.Rows[0]["ZDCMAIRWA"].ToString(), out ZDCMAIRWATM);
                        decimal.TryParse(TSOCM.Rows[0]["ZDCNEWSIWAN"].ToString(), out ZDCNEWSIWANTM);
                        decimal.TryParse(TSOCM.Rows[0]["ZDCHATHUWA"].ToString(), out ZDCHATHUWATM);
                        decimal.TryParse(TSOCM.Rows[0]["ZDCDHANAHA"].ToString(), out ZDCDHANAHATM);
                        decimal.TryParse(TSOCM.Rows[0]["SASAMUSASUGARMILLAREA"].ToString(), out SASAMUSASUGARMILLAREATM);

                        decimal PRATAPPURTT, BHATPARRANITT, BAITALPURTT, DEORIATT, LARROADTT, BARAHAJTT, BHATANITT, SALEMPURTT, NONKHARKHUKHUNDUTT, SATRAONTT, RASARATT, GHOSHITT,
                                DHURIAPARTT, ZDCMAIRWATT, ZDCNEWSIWANTT, ZDCHATHUWATT, ZDCDHANAHATT, SASAMUSASUGARMILLAREATT;

                        decimal.TryParse(TSOCT.Rows[0]["PRATAPPUR"].ToString(), out PRATAPPURTT);
                        decimal.TryParse(TSOCT.Rows[0]["BHATPARRANI"].ToString(), out BHATPARRANITT);
                        decimal.TryParse(TSOCT.Rows[0]["BAITALPUR"].ToString(), out BAITALPURTT);
                        decimal.TryParse(TSOCT.Rows[0]["DEORIA"].ToString(), out DEORIATT);
                        decimal.TryParse(TSOCT.Rows[0]["LARROAD"].ToString(), out LARROADTT);
                        decimal.TryParse(TSOCT.Rows[0]["BARAHAJ"].ToString(), out BARAHAJTT);
                        decimal.TryParse(TSOCT.Rows[0]["BHATANI"].ToString(), out BHATANITT);
                        decimal.TryParse(TSOCT.Rows[0]["SALEMPUR"].ToString(), out SALEMPURTT);
                        decimal.TryParse(TSOCT.Rows[0]["NONKHARKHUKHUNDU"].ToString(), out NONKHARKHUKHUNDUTT);
                        decimal.TryParse(TSOCT.Rows[0]["SATRAON"].ToString(), out SATRAONTT);
                        decimal.TryParse(TSOCT.Rows[0]["RASARA"].ToString(), out RASARATT);
                        decimal.TryParse(TSOCT.Rows[0]["GHOSHI"].ToString(), out GHOSHITT);
                        decimal.TryParse(TSOCT.Rows[0]["DHURIAPAR"].ToString(), out DHURIAPARTT);
                        decimal.TryParse(TSOCT.Rows[0]["ZDCMAIRWA"].ToString(), out ZDCMAIRWATT);
                        decimal.TryParse(TSOCT.Rows[0]["ZDCNEWSIWAN"].ToString(), out ZDCNEWSIWANTT);
                        decimal.TryParse(TSOCT.Rows[0]["ZDCHATHUWA"].ToString(), out ZDCHATHUWATT);
                        decimal.TryParse(TSOCT.Rows[0]["ZDCDHANAHA"].ToString(), out ZDCDHANAHATT);
                        decimal.TryParse(TSOCT.Rows[0]["SASAMUSASUGARMILLAREA"].ToString(), out SASAMUSASUGARMILLAREATT);

                        decimal TTPRATAPPUR, TTBHATPARRANI, TTBAITALPUR, TTDEORIA, TTLARROAD, TTBARAHAJ, TTBHATANI, TTSALEMPUR, TTNONKHARKHUKHUNDU, TTSATRAON, TTRASARA, TTGHOSHI,
                                TTDHURIAPAR, TTZDCMAIRWA, TTZDCNEWSIWAN, TTZDCHATHUWA, TTZDCDHANAHA, TTSASAMUSASUGARMILLAREA;


                        TTPRATAPPUR = PRATAPPURTM + PRATAPPURTT;
                        TTBHATPARRANI = BHATPARRANITM + BHATPARRANITT;
                        TTBAITALPUR = BAITALPURTM + BAITALPURTT;
                        TTDEORIA = DEORIATM + DEORIATT;
                        TTLARROAD = LARROADTM + LARROADTT;
                        TTBARAHAJ = BARAHAJTM + BARAHAJTT;
                        TTBHATANI = BHATANITM + BHATANITT;
                        TTSALEMPUR = SALEMPURTM + SALEMPURTT;
                        TTNONKHARKHUKHUNDU = NONKHARKHUKHUNDUTM + NONKHARKHUKHUNDUTT;
                        TTSATRAON = SATRAONTM + SATRAONTT;
                        TTRASARA = RASARATM + RASARATT;
                        TTGHOSHI = GHOSHITM + GHOSHITT;
                        TTDHURIAPAR = DHURIAPARTM + DHURIAPARTT;
                        TTZDCMAIRWA = ZDCMAIRWATM + ZDCMAIRWATT;
                        TTZDCNEWSIWAN = ZDCNEWSIWANTM + ZDCNEWSIWANTT;
                        TTZDCHATHUWA = ZDCHATHUWATM + ZDCHATHUWATT;
                        TTZDCDHANAHA = ZDCDHANAHATM + ZDCDHANAHATT;
                        TTSASAMUSASUGARMILLAREA = SASAMUSASUGARMILLAREATM + SASAMUSASUGARMILLAREATT;

                        string STPRATAPPUR = alig.PutLeft(TTPRATAPPUR.ToString("0.00").Trim(), ' ', 12);
                        string STBHATPARRANI = alig.PutLeft(TTBHATPARRANI.ToString("0.00").Trim(), ' ', 12);
                        string STBAITALPUR = alig.PutLeft(TTBAITALPUR.ToString("0.00").Trim(), ' ', 12);
                        string STDEORIA = alig.PutLeft(TTDEORIA.ToString("0.00").Trim(), ' ', 12);
                        string STLARROAD = alig.PutLeft(TTLARROAD.ToString("0.00").Trim(), ' ', 12);
                        string STBARAHAJ = alig.PutLeft(TTBARAHAJ.ToString("0.00").Trim(), ' ', 12);
                        string STBHATANI = alig.PutLeft(TTBHATANI.ToString("0.00").Trim(), ' ', 12);
                        string STSALEMPUR = alig.PutLeft(TTSALEMPUR.ToString("0.00").Trim(), ' ', 12);
                        string STNONKHARKHUKHUNDU = alig.PutLeft(TTNONKHARKHUKHUNDU.ToString("0.00").Trim(), ' ', 12);
                        string STSATRAON = alig.PutLeft(TTSATRAON.ToString("0.00").Trim(), ' ', 12);
                        string STRASARA = alig.PutLeft(TTRASARA.ToString("0.00").Trim(), ' ', 12);
                        string STGHOSHI = alig.PutLeft(TTGHOSHI.ToString("0.00").Trim(), ' ', 12);
                        string STDHURIAPAR = alig.PutLeft(TTDHURIAPAR.ToString("0.00").Trim(), ' ', 12);
                        string STZDCMAIRWA = alig.PutLeft(TTZDCMAIRWA.ToString("0.00").Trim(), ' ', 12);
                        string STZDCNEWSIWAN = alig.PutLeft(TTZDCNEWSIWAN.ToString("0.00").Trim(), ' ', 12);
                        string STZDCHATHUWA = alig.PutLeft(TTZDCHATHUWA.ToString().Trim(), ' ', 12);
                        string STZDCDHANAHA = alig.PutLeft(TTZDCDHANAHA.ToString("0.00").Trim(), ' ', 12);
                        string STSASAMUSASUGARMILLAREA = alig.PutLeft(TTSASAMUSASUGARMILLAREA.ToString("0.00").Trim(), ' ', 12);
                        strb.Append("\r\n");
                        strb.Append("      PRATAPPUR       BHATPARRANI         BAITALPUR            DEORIA           LARROAD           BARAHAJ       BHATANI      ");
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(1) + "O:  " + OTPRATAPPUR + "        " + OTBHATPARRANI + "        " + OTBAITALPUR + "        " + OTDEORIA + "        " + OTLARROAD + "        " + OTBARAHAJ + "    " + OTBHATANI );
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(1) + "T:" + STPRATAPPUR + "      " + STBHATPARRANI + "      " + STBAITALPUR + "      " + STDEORIA + "      " + STLARROAD + "      " + STBARAHAJ + "  " + STBHATANI);
                        strb.Append("\r\n");
                        strb.Append("\r\n");
                        strb.Append("       SALEMPUR  NONKHARKHUKHUNDU           SATRAON            RASARA            DEORIA            GHOSHI     PRATAPPUR   ");
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(1) + "O:  "  + OTSALEMPUR + "        " + OTNONKHARKHUKHUNDU + "        " + OTSATRAON + "        " + OTRASARA + "        " + OTGHOSHI + "        " + OTDHURIAPAR + "    " + OTPRATAPPUR );
                        strb.Append("\r\n"); 
                        strb.Append("".PadLeft(1) + "T:"+ STSALEMPUR+ "      " + STNONKHARKHUKHUNDU+ "      " + STSATRAON + "      " + STRASARA + "      " + STGHOSHI + "      " + STDHURIAPAR + "  " + STPRATAPPUR);
                        strb.Append("\r\n");
                        strb.Append("\r\n");
                        strb.Append("     ZDC MAIRWA      ZDC NEWSIWAN       ZDC HATHUWA       ZDC DHANAHA   SASAMUSASUGARMILLAREA     ");
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(1) + "O:+ " + OTZDCMAIRWA + "        " + OTZDCNEWSIWAN + "        " + OTZDCHATHUWA + "        " + OTZDCDHANAHA + "              " + OTSASAMUSASUGARMILLAREA);
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(1) + "T:" + STZDCMAIRWA + "      " + STZDCNEWSIWAN + "      " + STZDCHATHUWA + "      " + STZDCDHANAHA + "            " + STSASAMUSASUGARMILLAREA);
                        strb.Append("\r\n");
                        strb.Append("========================================================================================================================");
                        strb.Append("\r\n");


                    }
                }
            }
            DataTable PTVTU = ERS.PURCHASETODAYVARIETYTOTALUP(dtFrom);


            decimal MEARLYUPT,MBURNUPT,MGENUPT,MREJUPT;

            decimal.TryParse(PTVTU.Rows[0]["EARLYUP"].ToString(), out MEARLYUPT);
            decimal.TryParse(PTVTU.Rows[0]["BURNTUP"].ToString(), out MBURNUPT);
            decimal.TryParse(PTVTU.Rows[0]["GENUP"].ToString(), out MGENUPT);
            decimal.TryParse(PTVTU.Rows[0]["REJUP"].ToString(), out MREJUPT);

            string GPMEARLYUPT = alig.PutLeft(MEARLYUPT.ToString("0.00").Trim(), ' ', 12);
            string GPBURNUPT = alig.PutLeft(MBURNUPT.ToString("0.00").Trim(), ' ', 12);
            string GPMGENUPT = alig.PutLeft(MGENUPT.ToString("0.00").Trim(), ' ', 12);
            string GPMREJUPT = alig.PutLeft(MREJUPT.ToString("0.00").Trim(), ' ', 12);

            DataTable CTVTU = ERS.CENTREWISETODAYVARIETYTOTALUP(dtFrom);

            decimal TEARLYUPT, TBURNUPT, TGENUPT, TREJUPT;

            decimal.TryParse(CTVTU.Rows[0]["EARLYUP"].ToString(), out TEARLYUPT);
            decimal.TryParse(CTVTU.Rows[0]["BURNTUP"].ToString(), out TBURNUPT);
            decimal.TryParse(CTVTU.Rows[0]["GENUP"].ToString(), out TGENUPT);
            decimal.TryParse(CTVTU.Rows[0]["REJUP"].ToString(), out TREJUPT);

            string CPEARLYUPT = alig.PutLeft(TEARLYUPT.ToString("0.00").Trim(), ' ', 12);
            string CPBURNUPT = alig.PutLeft(TBURNUPT.ToString("0.00").Trim(), ' ', 12);
            string CPGENUPT = alig.PutLeft(TGENUPT.ToString("0.00").Trim(), ' ', 12);
            string CPREJUPT = alig.PutLeft(TREJUPT.ToString("0.00").Trim(), ' ', 12);

            DataTable PTTVTU = ERS.PURCHASETODATEVARIETYTOTALUP(dtFrom);

            decimal MEARLYUPTT, MBURNUPTT, MGENUPTT, MREJUPTT;

            decimal.TryParse(PTTVTU.Rows[0]["EARLYUP"].ToString(), out MEARLYUPTT);
            decimal.TryParse(PTTVTU.Rows[0]["BURNTUP"].ToString(), out MBURNUPTT);
            decimal.TryParse(PTTVTU.Rows[0]["GENUP"].ToString(), out MGENUPTT);
            decimal.TryParse(PTTVTU.Rows[0]["REJUP"].ToString(), out MREJUPTT);

            string GPMEARLYUPTT = alig.PutLeft(MEARLYUPTT.ToString("0.00").Trim(), ' ', 12);
            string GPBURNUPTT = alig.PutLeft(MBURNUPTT.ToString("0.00").Trim(), ' ', 12);
            string GPMGENUPTT = alig.PutLeft(MGENUPTT.ToString("0.00").Trim(), ' ', 12);
            string GPMREJUPTT = alig.PutLeft(MREJUPTT.ToString("0.00").Trim(), ' ', 12);

            DataTable CTTVTU = ERS.CENTREWISETODATEVARIETYTOTALUP(dtFrom);

            decimal TEARLYUPTT, TBURNUPTT, TGENUPTT, TREJUPTT;

            decimal.TryParse(CTTVTU.Rows[0]["EARLYUP"].ToString(), out TEARLYUPTT);
            decimal.TryParse(CTTVTU.Rows[0]["BURNTUP"].ToString(), out TBURNUPTT);
            decimal.TryParse(CTTVTU.Rows[0]["GENUP"].ToString(), out TGENUPTT);
            decimal.TryParse(CTTVTU.Rows[0]["REJUP"].ToString(), out TREJUPTT);

            string CPEARLYUPTT = alig.PutLeft(TEARLYUPTT.ToString("0.00").Trim(), ' ', 12);
            string CPBURNUPTT = alig.PutLeft(TBURNUPTT.ToString("0.00").Trim(), ' ', 12);
            string CPGENUPTT = alig.PutLeft(TGENUPTT.ToString("0.00").Trim(), ' ', 12);
            string CPREJUPTT = alig.PutLeft(TREJUPTT.ToString("0.00").Trim(), ' ', 12);

            decimal TOTALTEARLYUPT, TOTALTBURNUPT, TOTALTGENUPT, TOTALTREJUPT;
            TOTALTEARLYUPT = MEARLYUPT + TEARLYUPT;
            TOTALTBURNUPT = MBURNUPT + TBURNUPT;
            TOTALTGENUPT = MGENUPT + TGENUPT;
            TOTALTREJUPT = MREJUPT + TREJUPT;

            string TOTALEARLYUPT = alig.PutLeft(TOTALTEARLYUPT.ToString("0.00").Trim(), ' ', 12);
            string TOTALBURNUPT = alig.PutLeft(TOTALTBURNUPT.ToString("0.00").Trim(), ' ', 12);
            string TOTALGENUPT = alig.PutLeft(TOTALTGENUPT.ToString("0.00").Trim(), ' ', 12);
            string TOTALREJUPT = alig.PutLeft(TOTALTREJUPT.ToString("0.00").Trim(), ' ', 12);
            decimal TOTALTEARLYUPTT, TOTALTBURNUPTT, TOTALTGENUPTT, TOTALTREJUPTT;

            TOTALTEARLYUPTT = MEARLYUPTT + TEARLYUPTT;
            TOTALTBURNUPTT = MBURNUPTT + TBURNUPTT;
            TOTALTGENUPTT = MGENUPTT + TGENUPTT;
            TOTALTREJUPTT = MREJUPTT + TREJUPTT;

            string TOTALEARLYUPTT = alig.PutLeft(TOTALTEARLYUPTT.ToString("0.00").Trim(), ' ', 12);
            string TOTALBURNUPTT = alig.PutLeft(TOTALTBURNUPTT.ToString("0.00").Trim(), ' ', 12);
            string TOTALGENUPTT = alig.PutLeft(TOTALTGENUPTT.ToString("0.00").Trim(), ' ', 12);
            string TOTALREJUPTT = alig.PutLeft(TOTALTREJUPTT.ToString("0.00").Trim(), ' ', 12);

            decimal UpTotalondateGate, UpTotaltodateGate, UpTotalondateCen, UpTotaltodateCen,UpTotalOndatePurchase,UpTotalTodatePurchase;

            UpTotalondateGate = MEARLYUPT + MBURNUPT + MGENUPT + MREJUPT;
            UpTotaltodateGate = MEARLYUPTT + MBURNUPTT + MGENUPTT + MREJUPTT;
            UpTotalondateCen = TEARLYUPT + TBURNUPT + TGENUPT + TREJUPT;
            UpTotaltodateCen= TEARLYUPTT+ TBURNUPTT + TGENUPTT + TREJUPTT;
            UpTotalOndatePurchase = TOTALTEARLYUPT + TOTALTBURNUPT + TOTALTGENUPT + TOTALTREJUPT;
            UpTotalTodatePurchase = TOTALTEARLYUPTT+ TOTALTBURNUPTT+ TOTALTGENUPTT+ TOTALTREJUPTT;

            string TUpTotalondateGate = alig.PutLeft(UpTotalondateGate.ToString("0.00").Trim(), ' ', 12);
            string TUpTotaltodateGate = alig.PutLeft(UpTotaltodateGate.ToString("0.00").Trim(), ' ', 12);
            string TUpTotalondateCen = alig.PutLeft(UpTotalondateCen.ToString("0.00").Trim(), ' ', 12);
            string TUpTotaltodateCen = alig.PutLeft(UpTotaltodateCen.ToString("0.00").Trim(), ' ', 12);
            string TUpTotalOndatePurchase = alig.PutLeft(UpTotalOndatePurchase.ToString("0.00").Trim(), ' ', 12);
            string TUpTotalTodatePurchase = alig.PutLeft(UpTotalTodatePurchase.ToString("0.00").Trim(), ' ', 12);

            strb.Append("\r\n");
            strb.Append("************************************************************************************************************************");
            strb.Append("\r\n");
            strb.Append("          <------ G A T E  PURCHASE -----><----- C E N T R E PURCHASE-----><------- TOTAL PURCHASE----->   ");
            strb.Append("\r\n");
            strb.Append("          <------Ondate -----------Todate><------- Ondate -------- Todate ><--- Ondate -------- Todate- >");
            strb.Append("\r\n");
            strb.Append("UP");
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Early " + GPMEARLYUPT + "      " + GPMEARLYUPTT + "    " + CPEARLYUPT + "    " + CPEARLYUPTT + " " + TOTALEARLYUPT + "    " + TOTALEARLYUPTT);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Burnt " + GPBURNUPT + "      " + GPBURNUPTT + "    " + CPBURNUPT + "    " + CPBURNUPTT + " " + TOTALBURNUPT + "    " + TOTALBURNUPTT);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Gen   " + GPMGENUPT + "      " + GPMGENUPTT + "    " + CPGENUPT + "    " + CPGENUPTT + " " + TOTALGENUPT + "    " + TOTALGENUPTT);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Rej   " + GPMREJUPT + "      " + GPMREJUPTT + "    " + CPREJUPT + "    " + CPREJUPTT + " " + TOTALREJUPT + "    " + TOTALREJUPTT);
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("".PadLeft(3) + "UP TOTAL" + TUpTotalondateGate + "      " + TUpTotaltodateGate + "    " + TUpTotalondateCen + "    " + TUpTotaltodateCen + " " + TUpTotalOndatePurchase + "    " + TUpTotalTodatePurchase);
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------");

            DataTable PTVTB = ERS.PURCHASETODAYVARIETYTOTALBI(dtFrom);
            decimal MEARLYBIT, MBURNBIT, MGENBIT, MREJBIT;

            decimal.TryParse(PTVTB.Rows[0]["EARLYBI"].ToString(), out MEARLYBIT);
            decimal.TryParse(PTVTB.Rows[0]["BURNTBI"].ToString(), out MBURNBIT);
            decimal.TryParse(PTVTB.Rows[0]["GENBI"].ToString(), out MGENBIT);
            decimal.TryParse(PTVTB.Rows[0]["REJBI"].ToString(), out MREJBIT);

            string GPMEARLYBIT = alig.PutLeft(MEARLYBIT.ToString("0.00").Trim(), ' ', 12);
            string GPBURNBIT = alig.PutLeft(MBURNBIT.ToString("0.00").Trim(), ' ', 12);
            string GPMGENBIT = alig.PutLeft(MGENBIT.ToString("0.00").Trim(), ' ', 12);
            string GPMREJBIT = alig.PutLeft(MREJBIT.ToString("0.00").Trim(), ' ', 12);

            DataTable CTVTB = ERS.CENTREWISETODAYVARIETYTOTALBI(dtFrom);

            decimal TEARLYBIT, TBURNBIT, TGENBIT, TREJBIT;

            decimal.TryParse(CTVTB.Rows[0]["EARLYBI"].ToString(), out TEARLYBIT);
            decimal.TryParse(CTVTB.Rows[0]["BURNTBI"].ToString(), out TBURNBIT);
            decimal.TryParse(CTVTB.Rows[0]["GENBI"].ToString(), out TGENBIT);
            decimal.TryParse(CTVTB.Rows[0]["REJBI"].ToString(), out TREJBIT);

            string CPEARLYBIT = alig.PutLeft(TEARLYBIT.ToString("0.00").Trim(), ' ', 12);
            string CPBURNT = alig.PutLeft(TBURNBIT.ToString("0.00").Trim(), ' ', 12);
            string CPGENBIT = alig.PutLeft(TGENBIT.ToString("0.00").Trim(), ' ', 12);
            string CPREJBIT = alig.PutLeft(TREJBIT.ToString("0.00").Trim(), ' ', 12);

            DataTable PTTVTB = ERS.PURCHASETODATEVARIETYTOTALBI(dtFrom);

            decimal MEARLYBITT, MBURNBITT, MGENBITT, MREJBITT;

            decimal.TryParse(PTTVTB.Rows[0]["EARLYBI"].ToString(), out MEARLYBITT);
            decimal.TryParse(PTTVTB.Rows[0]["BURNTBI"].ToString(), out MBURNBITT);
            decimal.TryParse(PTTVTB.Rows[0]["GENBI"].ToString(), out MGENBITT);
            decimal.TryParse(PTTVTB.Rows[0]["REJBI"].ToString(), out MREJBITT);

            string GPMEARLYBITT = alig.PutLeft(MEARLYBITT.ToString("0.00").Trim(), ' ', 12);
            string GPBURNBITT = alig.PutLeft(MBURNBITT.ToString("0.00").Trim(), ' ', 12);
            string GPMGENBITT = alig.PutLeft(MGENBITT.ToString("0.00").Trim(), ' ', 12);
            string GPMREJBITT = alig.PutLeft(MREJBITT.ToString("0.00").Trim(), ' ', 12);

            DataTable CTTVTB = ERS.CENTREWISETODATEVARIETYTOTALBI(dtFrom);

            decimal TEARLYBITT, TBURNBITT, TGENBITT, TREJBITT;

            decimal.TryParse(CTTVTB.Rows[0]["EARLYBI"].ToString(), out TEARLYBITT);
            decimal.TryParse(CTTVTB.Rows[0]["BURNTBI"].ToString(), out TBURNBITT);
            decimal.TryParse(CTTVTB.Rows[0]["GENBI"].ToString(), out TGENBITT);
            decimal.TryParse(CTTVTB.Rows[0]["REJBI"].ToString(), out TREJBITT);

            string CPEARLYBITT = alig.PutLeft(TEARLYBITT.ToString("0.00").Trim(), ' ', 12);
            string CPBURNBITT = alig.PutLeft(TBURNBITT.ToString("0.00").Trim(), ' ', 12);
            string CPGENBITT = alig.PutLeft(TGENBITT.ToString("0.00").Trim(), ' ', 12);
            string CPREJBITT = alig.PutLeft(TREJBITT.ToString("0.00").Trim(), ' ', 12);

            decimal TOTALTEARLYBIT, TOTALTBURNBIT, TOTALTGENBIT, TOTALTREJBIT;
            TOTALTEARLYBIT = MEARLYBIT + TEARLYBIT;
            TOTALTBURNBIT = MBURNBIT + TBURNBIT;
            TOTALTGENBIT = MGENBIT + TGENBIT;
            TOTALTREJBIT = MREJBIT + TREJBIT;

            string TOTALEARLYBIT = alig.PutLeft(TOTALTEARLYBIT.ToString("0.00").Trim(), ' ', 12);
            string TOTALBURNBIT = alig.PutLeft(TOTALTBURNBIT.ToString("0.00").Trim(), ' ', 12);
            string TOTALGENBIT = alig.PutLeft(TOTALTGENBIT.ToString("0.00").Trim(), ' ', 12);
            string TOTALREJBIT = alig.PutLeft(TOTALTREJBIT.ToString("0.00").Trim(), ' ', 12);
            decimal TOTALTEARLYBITT, TOTALTBURNBITT, TOTALTGENBITT, TOTALTREJBITT;

            TOTALTEARLYBITT = MEARLYBITT + TEARLYBITT;
            TOTALTBURNBITT = MBURNBITT + TBURNBITT;
            TOTALTGENBITT = MGENBITT + TGENBITT;
            TOTALTREJBITT = MREJBITT + TREJBITT;

            string TOTALEARLYBITT = alig.PutLeft(TOTALTEARLYBITT.ToString("0.00").Trim(), ' ', 12);
            string TOTALBURNBITT = alig.PutLeft(TOTALTBURNBITT.ToString("0.00").Trim(), ' ', 12);
            string TOTALGENBITT = alig.PutLeft(TOTALTGENBITT.ToString("0.00").Trim(), ' ', 12);
            string TOTALREJBITT = alig.PutLeft(TOTALTREJBITT.ToString("0.00").Trim(), ' ', 12);

            decimal BITotalondateGate, BITotaltodateGate, BITotalondateCen, BITotaltodateCen, BITotalOndatePurchase, BITotalTodatePurchase;

            BITotalondateGate = MEARLYBIT + MBURNBIT + MGENBIT + MREJBIT;
            BITotaltodateGate = MEARLYBITT + MBURNBITT + MGENBITT + MREJBITT;
            BITotalondateCen = TEARLYBIT + TBURNBIT + TGENBIT + TREJBIT;
            BITotaltodateCen = TEARLYBITT + TBURNBITT + TGENBITT + TREJBITT;
            BITotalOndatePurchase = TOTALTEARLYBIT + TOTALTBURNBIT + TOTALTGENBIT + TOTALTREJBIT;
            BITotalTodatePurchase = TOTALTEARLYBITT + TOTALTBURNBITT + TOTALTGENBITT + TOTALTREJBITT;

            string TBITotalondateGate = alig.PutLeft(BITotalondateGate.ToString("0.00").Trim(), ' ', 12);
            string TBITotaltodateGate = alig.PutLeft(BITotaltodateGate.ToString("0.00").Trim(), ' ', 12);
            string TBITotalondateCen = alig.PutLeft(BITotalondateCen.ToString("0.00").Trim(), ' ', 12);
            string TBITotaltodateCen = alig.PutLeft(BITotaltodateCen.ToString("0.00").Trim(), ' ', 12);
            string TBITotalOndatePurchase = alig.PutLeft(BITotalOndatePurchase.ToString("0.00").Trim(), ' ', 12);
            string TBITotalTodatePurchase = alig.PutLeft(BITotalTodatePurchase.ToString("0.00").Trim(), ' ', 12);
            strb.Append("\r\n");
            strb.Append("BIHAR");
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Early " + GPMEARLYBIT + "      " + GPMEARLYBITT + "    " + CPEARLYBIT + "    " + CPEARLYBITT + " " + TOTALEARLYBIT + "    " + TOTALEARLYBITT);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Burnt " + GPBURNBIT + "      " + GPBURNBITT + "    " + CPBURNBITT + "    " + CPBURNBITT + " " + TOTALBURNBIT + "    " + TOTALBURNBITT);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Gen   " + GPMGENBIT + "      " + GPMGENBITT + "    " + CPGENBIT + "    " + CPGENBITT + " " + TOTALGENBIT + "    " + TOTALGENBITT);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Rej   " + GPMREJBIT + "      " + GPMREJBITT + "    " + CPREJBIT + "    " + CPREJBITT + " " + TOTALREJBIT + "    " + TOTALREJBITT);
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("".PadLeft(0) + "BIHAR TOTAL" + TBITotalondateGate + "      " + TBITotaltodateGate + "    " + TBITotalondateCen + "    " + TBITotaltodateCen + " " + TBITotalOndatePurchase + "    " + TBITotalTodatePurchase);
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------");

            decimal UBMEARLY, UBMBURNT, UBMGEN, UBMREJ;
            UBMEARLY = MEARLYUPT + MEARLYBIT;
            UBMBURNT = MBURNUPT + MBURNBIT;
            UBMGEN = MGENUPT + MGENBIT;
            UBMREJ = MREJUPT + MREJBIT;

            string UBMEARLYA = alig.PutLeft(UBMEARLY.ToString("0.00").Trim(), ' ', 12);
            string UBMBURNTA = alig.PutLeft(UBMBURNT.ToString("0.00").Trim(), ' ', 12);
            string UBMGENA= alig.PutLeft(UBMGEN.ToString("0.00").Trim(), ' ', 12);
            string UBMREJA= alig.PutLeft(UBMREJ.ToString("0.00").Trim(), ' ', 12);

            decimal UBMEARLYT, UBMBURNTT, UBMGENT, UBMREJT;
            UBMEARLYT = MEARLYUPTT + MEARLYBITT;
            UBMBURNTT = MBURNUPTT + MBURNBITT;
            UBMGENT = MGENUPTT + MGENBITT;
            UBMREJT = MREJUPTT + MREJBITT;

            string UBMEARLYAT = alig.PutLeft(UBMEARLYT.ToString("0.00").Trim(), ' ', 12);
            string UBMBURNTAT = alig.PutLeft(UBMBURNTT.ToString("0.00").Trim(), ' ', 12);
            string UBMGENAT = alig.PutLeft(UBMGENT.ToString("0.00").Trim(), ' ', 12);
            string UBMREJAT = alig.PutLeft(UBMREJT.ToString("0.00").Trim(), ' ', 12);

            decimal UBCEARLY, UBCBURNT, UBCGEN, UBCREJ; 
            UBCEARLY = TEARLYUPT + TEARLYBIT;
            UBCBURNT = TBURNUPT + TBURNBIT;
            UBCGEN = TGENUPT + TGENBIT;
            UBCREJ = TREJUPT + TREJBIT;

            string UBCEARLYB = alig.PutLeft(UBCEARLY.ToString("0.00").Trim(), ' ', 12);
            string UBCBURNTB = alig.PutLeft(UBCBURNT.ToString("0.00").Trim(), ' ', 12);
            string UBCGENB = alig.PutLeft(UBCGEN.ToString("0.00").Trim(), ' ', 12);
            string UBCREJB = alig.PutLeft(UBCREJ.ToString("0.00").Trim(), ' ', 12);

            decimal UBCEARLYT, UBCBURNTT, UBCGENT, UBCREJT;
            UBCEARLYT = TEARLYUPTT + TEARLYBITT;
            UBCBURNTT = TBURNUPTT + TBURNBITT;
            UBCGENT = TGENUPTT + TGENBITT;
            UBCREJT = TREJUPTT + TREJBITT;

            string UBCEARLYBT = alig.PutLeft(UBCEARLYT.ToString("0.00").Trim(), ' ', 12);
            string UBCBURNTBT = alig.PutLeft(UBCBURNTT.ToString("0.00").Trim(), ' ', 12);
            string UBCGENBT = alig.PutLeft(UBCGENT.ToString("0.00").Trim(), ' ', 12);
            string UBCREJBT = alig.PutLeft(UBCREJT.ToString("0.00").Trim(), ' ', 12);

            decimal UBOEARLYTT, UBOBURNTTT, UBOGENTT, UBOREJTT; 
            UBOEARLYTT = TOTALTEARLYUPT + TOTALTEARLYBIT;
            UBOBURNTTT = TOTALTBURNUPT + TOTALTBURNBIT;
            UBOGENTT = TOTALTGENUPT + TOTALTGENBIT;
            UBOREJTT = TOTALTREJBIT + TOTALTREJUPT;

            string UBOEARLYC = alig.PutLeft(UBOEARLYTT.ToString("0.00").Trim(), ' ', 12);
            string UBOBURNTC = alig.PutLeft(UBOBURNTTT.ToString("0.00").Trim(), ' ', 12);
            string UBOGENC = alig.PutLeft(UBOGENTT.ToString("0.00").Trim(), ' ', 12);
            string UBOREJC= alig.PutLeft(UBOREJTT.ToString("0.00").Trim(), ' ', 12);

            decimal UBTEARLYTT, UBTBURNTTT, UBTGENTT, UBTREJTT;
            UBTEARLYTT = TOTALTEARLYUPTT + TOTALTEARLYBITT;
            UBTBURNTTT = TOTALTBURNUPTT + TOTALTBURNBITT;
            UBTGENTT = TOTALTGENUPTT + TOTALTGENBITT;
            UBTREJTT = TOTALTREJBITT + TOTALTREJUPTT;

            string UBTEARLYC = alig.PutLeft(UBTEARLYTT.ToString("0.00").Trim(), ' ', 12);
            string UBTBURNTC = alig.PutLeft(UBTBURNTTT.ToString("0.00").Trim(), ' ', 12);
            string UBTGENC = alig.PutLeft(UBTGENTT.ToString("0.00").Trim(), ' ', 12);
            string UBTREJC = alig.PutLeft(UBTREJTT.ToString("0.00").Trim(), ' ', 12);

            decimal UBITotalondateGate, UBITotaltodateGate, UBITotalondateCen, UBITotaltodateCen, UBITotalOndatePurchase, UBITotalTodatePurchase;
            UBITotalondateGate = UpTotalondateGate + BITotalondateGate;
            UBITotaltodateGate = UpTotaltodateGate + BITotaltodateGate;
            UBITotalondateCen = UpTotalondateCen + BITotalondateCen;
            UBITotaltodateCen = UpTotaltodateCen + BITotaltodateCen;
            UBITotalOndatePurchase = UpTotalOndatePurchase + BITotalOndatePurchase;
            UBITotalTodatePurchase = UpTotalTodatePurchase + BITotalTodatePurchase;

            string TUBITotalondateGate = alig.PutLeft(UBITotalondateGate.ToString("0.00").Trim(), ' ', 12);
            string TUBITotaltodateGate = alig.PutLeft(UBITotaltodateGate.ToString("0.00").Trim(), ' ', 12);
            string TUBITotalondateCen = alig.PutLeft(UBITotalondateCen.ToString("0.00").Trim(), ' ', 12);
            string TUBITotaltodateCen = alig.PutLeft(UBITotaltodateCen.ToString("0.00").Trim(), ' ', 12);
            string TUBITotalOndatePurchase = alig.PutLeft(UBITotalOndatePurchase.ToString("0.00").Trim(), ' ', 12);
            string TUBITotalTodatePurchase = alig.PutLeft(UBITotalTodatePurchase.ToString("0.00").Trim(), ' ', 12);

            strb.Append("\r\n");
            strb.Append("UP+BIHAR");
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Early " + UBMEARLYA + "      " + UBMEARLYAT + "    " + UBCEARLYB + "    " + UBCEARLYBT + " " + UBOEARLYC + "    " + UBTEARLYC);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Burnt " + UBMBURNTA + "      " + UBMBURNTAT + "    " + UBCBURNTB + "    " + UBCBURNTBT + " " + UBOBURNTC + "    " + UBTBURNTC);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Gen   " + UBMGENA + "      " + UBMGENAT + "    " + UBCGENB + "    " + UBCGENBT + " " + UBOGENC + "    " + UBTGENC);
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "Rej   " + UBMREJA + "      " + UBMREJAT + "    " + UBCREJB + "    " + UBCREJBT + " " + UBOREJC + "    " + UBTREJC);
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("".PadLeft(3) + "UP+BIHAR" + TUBITotalondateGate + "      " + TUBITotaltodateGate + "    " + TUBITotalondateCen + "    " + TUBITotaltodateCen + " " + TUBITotalOndatePurchase + "    " + TUBITotalTodatePurchase);
            strb.Append("\r\n");
            strb.Append("-------------------------------------------------------------------------------------------------------------------------");

            DataTable COT = ERS.CENTREOPRATEDTODATE(dtFrom);
            DataTable COO = ERS.CENTREOPRATEDONDATE(dtFrom);
            DataTable COTROLLA = ERS.CENTREONDATETROLLA(dtFrom);
            DataTable CTTROLLA = ERS.CENTRETODATETROLLA(dtFrom);
            DataTable COTRUCK = ERS.CENTREONDATETRUCK(dtFrom);
            DataTable CTTRUCK = ERS.CENTRETODATETRUCK(dtFrom);
            DataTable SWCO = ERS.SimilarWtCaseONdate(dtFrom);
            DataTable SWCT = ERS.SimilarWtCaseTOdate(dtFrom);

            string OPCENTRETO = alig.PutLeft(COT.Rows[0]["OPCENTRE"].ToString().Trim(), ' ', 12);
            string OPCENTREON = alig.PutLeft(COO.Rows[0]["OPCENTRE"].ToString().Trim(), ' ', 12);
            string TROLLAON = alig.PutLeft(COTROLLA.Rows[0]["TROLLA"].ToString().Trim(), ' ', 12);
            string TROLLATO = alig.PutLeft(CTTROLLA.Rows[0]["TROLLA"].ToString().Trim(), ' ', 12);
            string TRUCKON = alig.PutLeft(COTRUCK.Rows[0]["TRUCK"].ToString().Trim(), ' ', 12);
            string TRUCKTO = alig.PutLeft(CTTRUCK.Rows[0]["TRUCK"].ToString().Trim(), ' ', 12);
            string SimilarWtON = alig.PutLeft(SWCO.Rows[0]["SimilarWt"].ToString().Trim(), ' ', 12);
            string SimilarWtTO = alig.PutLeft(SWCT.Rows[0]["SimilarWt"].ToString().Trim(), ' ', 12);

            strb.Append("\r\n");
            strb.Append("".PadLeft(1) + "  Centre Operated-> " + OPCENTREON + "      " + OPCENTRETO);
            strb.Append("\r\n");
            strb.Append("".PadLeft(1) + "    No Of Trucks -> " + TROLLAON + "      " + TROLLATO);
            strb.Append("\r\n");
            strb.Append("".PadLeft(1) + " No Trolly/Trolla-> " + TRUCKON + "      " + TRUCKTO);
            strb.Append("\r\n");
            strb.Append("".PadLeft(1) + "  Similar Wt Case-> " + SimilarWtON + "      " + SimilarWtTO);
            strb.Append("\r\n");

                int _yardtotal = 0, YardTotal=0;
                decimal avgvalue = 0, totalavg = 0;
           
                DataTable dt = ERS.GetYardbalance();
                if (dt.Rows.Count > 0)
                {
                    for (int a = 0; a < dt.Rows.Count; a++)
                    {

                        if (dt.Rows[a]["TK_MODE"].ToString() == "1")
                        {
                        int.TryParse(dt.Rows[a]["NOF"].ToString(), out YardTotal);
                            avgvalue = YardTotal * Cavg;

                        }
                        else if (dt.Rows[a]["TK_MODE"].ToString() == "2")
                        {
                        int.TryParse(dt.Rows[a]["NOF"].ToString(), out YardTotal);
                        avgvalue = YardTotal * tsavg;

                        }
                        else if (dt.Rows[a]["TK_MODE"].ToString() == "3")
                        {
                        int.TryParse(dt.Rows[a]["NOF"].ToString(), out YardTotal);
                        avgvalue = YardTotal * tmavg;
                        }
                        else
                        {
                        int.TryParse(dt.Rows[a]["NOF"].ToString(), out YardTotal);
                        avgvalue = YardTotal * tlavg;
                        }

                        _yardtotal = _yardtotal + YardTotal;
                        totalavg = totalavg + avgvalue;
                    }

                }
                string Yardcnt = OracleDb.get_String("select count(*) as Nof from vib_t_token ", Constr.constr);//where tt_cnt in (select c_code from vib_centre where c_alloted =1)");
                int.TryParse(Yardcnt, out YardTotal);
                ///avg centre
                avgvalue = YardTotal * cntavg;
                Yardcnt = avgvalue.ToString("0.00");
                totalavg = totalavg + avgvalue;
                _yardtotal = _yardtotal + YardTotal;
                Yardcnt = _yardtotal.ToString();
                ///avg total
                Yardcnt = totalavg.ToString("0.00");
               strb.Append("".PadLeft(5) + "Yard Balance -> " + Yardcnt.ToString().PadLeft(12));

            DataTable TKPU = ERS.TokenBalancePurchaseUP(dtFrom);
            DataTable TKCU = ERS.TokenBalanceCentreUP(dtFrom);

            int cartpu, trolly40pu, trolly60pu, truck1pu, truck10wpu, trollapu, truckpu, cartcu, trolly40cu, trolly60cu, truck1cu, truck10wcu, trollacu, truckcu;

                int.TryParse(TKPU.Rows[0]["CART"].ToString(), out cartpu);
            int.TryParse(TKPU.Rows[0]["TROLLEY40"].ToString(), out trolly40pu);
            int.TryParse(TKPU.Rows[0]["TROLLEY60"].ToString(), out trolly60pu);
            int.TryParse(TKPU.Rows[0]["TRUCK"].ToString(), out truck1pu);
            int.TryParse(TKPU.Rows[0]["TRUCK10W"].ToString(), out truck10wpu);
            int.TryParse(TKPU.Rows[0]["TROLLA"].ToString(), out trollapu);
            int.TryParse(TKPU.Rows[0]["TRUCK"].ToString(), out truckpu);
            int.TryParse(TKCU.Rows[0]["CART"].ToString(), out cartcu);
            int.TryParse(TKCU.Rows[0]["TROLLEY40"].ToString(), out trolly40cu);
            int.TryParse(TKCU.Rows[0]["TROLLEY60"].ToString(), out trolly60cu);
            int.TryParse(TKCU.Rows[0]["TRUCK"].ToString(), out truck1cu);
            int.TryParse(TKCU.Rows[0]["TRUCK10W"].ToString(), out truck10wcu);
            int.TryParse(TKCU.Rows[0]["TROLLA"].ToString(), out trollacu);
            int.TryParse(TKCU.Rows[0]["TRUCK"].ToString(), out truckcu);

            int cartpcu, trolly40pcu, trolly60pcu, truck1pcu, truck10wpcu, trollapcu, truckpcu;

            strb.Append("\r\n");
            strb.Append("\r\n");
            strb.Append("========================================================================================================================");
            strb.Append("\r\n");
            strb.Append("B A L A N C E - T O K E N");
            strb.Append("\r\n");
            strb.Append("-------------------------");
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "UP->");
            strb.Append("\r\n");

            cartpcu = cartpu + cartcu;
            if (cartpcu>0)
            {
                string CARTPCU = alig.PutLeft(cartpcu.ToString("").Trim(), ' ', 12);
                strb.Append("\r\n");
                strb.Append("".PadLeft(8) + "CART      " + CARTPCU);
                strb.Append("\r\n");
            }
            trolly40pcu = trolly40pu + trolly40cu;
            if (trolly40pcu>0)
            {
                string TROLLEY40PCU = alig.PutLeft(trolly40pcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLEY40 " + TROLLEY40PCU);
                strb.Append("\r\n");
            }
            trolly60pcu = trolly60pu + trolly60cu;
            if (trolly60pcu>0)
            {
                string TROLLEY60PCU = alig.PutLeft(trolly60pcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLEY60 " + TROLLEY60PCU);
                strb.Append("\r\n");
            }
            truck1pcu = truck1pu + truck1cu;
            if (truck1pcu>0)
            {
                string TRUCK1PCU = alig.PutLeft(truck1pcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK1    " + TRUCK1PCU);
                strb.Append("\r\n");
            }
            truck10wpcu = truck10wpu + truck10wcu;
            if (truck10wpcu>0)
            {
                string TRUCK10WPCU = alig.PutLeft(truck10wpcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK10W  " + TRUCK10WPCU);
                strb.Append("\r\n");
            }
            trollapcu = trollapu + trollacu;
            if (trollapcu>0)
            {
                string TROLLAPCU = alig.PutLeft(trollapcu.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLA    " + TROLLAPCU);
                strb.Append("\r\n");

            }
            truckpcu = truckpu + truckcu;
            if (truckpcu>0)
            {
                string TRUCKPCU = alig.PutLeft(truckpcu.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK     " + TRUCKPCU);
                strb.Append("\r\n");
            }

            DataTable TKPB = ERS.TokenBalancePurchaseBI(dtFrom);
            DataTable TKCB = ERS.TokenBalanceCentreBI(dtFrom);

            strb.Append("\r\n");
            strb.Append("".PadLeft(2) + "BIHAR->");
            strb.Append("\r\n");


            int cartpb, trolly40pb, trolly60pb, truck1pb, truck10wpb, trollapb, truckpb, cartcb, trolly40cb, trolly60cb, truck1cb, truck10wcb, trollacb, truckcb;

            int.TryParse(TKPB.Rows[0]["CART"].ToString(), out cartpb);
            int.TryParse(TKPB.Rows[0]["TROLLEY40"].ToString(), out trolly40pb);
            int.TryParse(TKPB.Rows[0]["TROLLEY60"].ToString(), out trolly60pb);
            int.TryParse(TKPB.Rows[0]["TRUCK"].ToString(), out truck1pb);
            int.TryParse(TKPB.Rows[0]["TRUCK10W"].ToString(), out truck10wpb);
            int.TryParse(TKPB.Rows[0]["TROLLA"].ToString(), out trollapb);
            int.TryParse(TKPB.Rows[0]["TRUCK"].ToString(), out truckpb);
            int.TryParse(TKCB.Rows[0]["CART"].ToString(), out cartcb);
            int.TryParse(TKCB.Rows[0]["TROLLEY40"].ToString(), out trolly40cb);
            int.TryParse(TKCB.Rows[0]["TROLLEY60"].ToString(), out trolly60cb);
            int.TryParse(TKCB.Rows[0]["TRUCK"].ToString(), out truck1cb);
            int.TryParse(TKCB.Rows[0]["TRUCK10W"].ToString(), out truck10wcb);
            int.TryParse(TKCB.Rows[0]["TROLLA"].ToString(), out trollacb);
            int.TryParse(TKCB.Rows[0]["TRUCK"].ToString(), out truckcb);

            int cartpcb, trolly40pcb, trolly60pcb, truck1pcb, truck10wpcb, trollapcb, truckpcb;

            cartpcb = cartpb + cartcb;
            if (cartpcb>0)
            {
                string CARTPCB = alig.PutLeft(cartpcb.ToString("00").Trim(), ' ', 12);
                strb.Append("\r\n");
                strb.Append("".PadLeft(8) + "CART      " + CARTPCB);
                strb.Append("\r\n");
            }
            trolly40pcb = trolly40pb + trolly40cb;
            if (trolly40pcb>0)
            {
                string TROLLEY40PCB = alig.PutLeft(trolly40pcb.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLEY40 " + TROLLEY40PCB);
                strb.Append("\r\n");
            }
            trolly60pcb = trolly60pb + trolly60cb;
            if (trolly60pcb>0)
            {
                string TROLLEY60PCB = alig.PutLeft(trolly60pcb.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLEY60 " + TROLLEY60PCB);
                strb.Append("\r\n");
            }
            truck1pcb = truck1pb + truck1cb;
            if (truck1pcb>0)
            {
                string TRUCK1PCB = alig.PutLeft(truck1pcb.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK1    " + TRUCK1PCB);
                strb.Append("\r\n");
            }
            truck10wpcb = truck10wpb + truck10wcb;
            if (truck10wpcb>0)
            {
                string TRUCK10WPCB = alig.PutLeft(truck10wpcb.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK10   " + TRUCK10WPCB);
                strb.Append("\r\n");
            }
            trollapcb = trollapb + trollacb;
            if (trollapcb>0)
            {
                string TROLLAPCB = alig.PutLeft(trollapcb.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLA    " + TROLLAPCB);
                strb.Append("\r\n");
            }
            truckpcb = truckpu + truckcu;
            if (truckpcb>0)
            {
                string TRUCKPCB = alig.PutLeft(truckpcb.ToString("00").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK     " + TRUCKPCB);
                strb.Append("\r\n");
            }
            
            DataTable WPU = ERS.WatingdongaPurchaseUP(dtFrom);
            DataTable WCP = ERS.WatingdongaCentreUP(dtFrom);

            int cartwpu, trolly40wpu, trolly60wpu, truck1wpu, truck10wwpu, trollawpu, truckwpu, cartwcu, trolly40wcu, trolly60wcu, truck1wcu, truck10wwcu, trollawcu, truckwcu;

            int.TryParse(WPU.Rows[0]["CART"].ToString(), out cartwpu);
            int.TryParse(WPU.Rows[0]["TROLLEY40"].ToString(), out trolly40wpu);
            int.TryParse(WPU.Rows[0]["TROLLEY60"].ToString(), out trolly60wpu);
            int.TryParse(WPU.Rows[0]["TRUCK"].ToString(), out truck1wpu);
            int.TryParse(WPU.Rows[0]["TRUCK10W"].ToString(), out truck10wwpu);
            int.TryParse(WPU.Rows[0]["TROLLA"].ToString(), out trollawpu);
            int.TryParse(WPU.Rows[0]["TRUCK"].ToString(), out truckwpu);
            int.TryParse(WCP.Rows[0]["CART"].ToString(), out cartwcu);
            int.TryParse(WCP.Rows[0]["TROLLEY40"].ToString(), out trolly40wcu);
            int.TryParse(WCP.Rows[0]["TROLLEY60"].ToString(), out trolly60wcu);
            int.TryParse(WCP.Rows[0]["TRUCK"].ToString(), out truck1wcu);
            int.TryParse(WCP.Rows[0]["TRUCK10W"].ToString(), out truck10wwcu);
            int.TryParse(WCP.Rows[0]["TROLLA"].ToString(), out trollawcu);
            int.TryParse(WCP.Rows[0]["TRUCK"].ToString(), out truckwcu);

            int cartpwcu, trolly40wpcu, trolly60wpcu, truck1pwcu, truck10wwpcu, trollawpcu, truckwpcu;

            strb.Append("\r\n");
            strb.Append("W A I T I N G at D O N G A : ");
            strb.Append("\r\n");
            strb.Append("-----------------------------");
            strb.Append("\r\n");
            strb.Append("".PadLeft(5) + "UP");
            strb.Append("\r\n");

            cartpwcu = cartwpu + cartwcu;
            if (cartpwcu>0)
            {
                string CARTWPCU = alig.PutLeft(cartpwcu.ToString("").Trim(), ' ', 12);
                strb.Append("\r\n");
                strb.Append("".PadLeft(8) + "CART      " + CARTWPCU);
                strb.Append("\r\n");
            }
            trolly40wpcu = trolly40wpu + trolly40wcu;
            if (trolly40wpcu>0)
            {
                string TROLLEY40WPCU = alig.PutLeft(trolly40wpcu.ToString("").Trim(), ' ', 12);
                strb.Append("\r\n");
                strb.Append("".PadLeft(8) + "TROLLEY40 " + TROLLEY40WPCU);
                strb.Append("\r\n");
            }
            trolly60wpcu = trolly60pu + trolly60cu;
            if (trolly60wpcu>0)
            {
                string TROLLEY60WPCU = alig.PutLeft(trolly60wpcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLEY60 " + TROLLEY60WPCU);
                strb.Append("\r\n");
            }

            truck1pwcu = truck1pu + truck1cu;
            if (truck1pwcu>0)
            {
                string TRUCK1WPCU = alig.PutLeft(truck1pwcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK1   " + TRUCK1WPCU);
                strb.Append("\r\n");
            }
            truck10wwpcu = truck10wpu + truck10wwcu;
            if (truck10wwpcu>0)
            {
                string TRUCK10WWPCU = alig.PutLeft(truck10wwpcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK10   " + TRUCK10WWPCU);
                strb.Append("\r\n");


            }
            trollawpcu = trollawpu + trollawcu;
            if (trollawpcu>0)
            {
                string TROLLAPWCU = alig.PutLeft(trollawpcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLA    " + TROLLAPWCU);
                strb.Append("\r\n");
            }
            truckwpcu = truckwpu + truckwcu;
            if (truckwpcu>0)
            {
                string TRUCKPWCU = alig.PutLeft(truckwpcu.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK     " + TRUCKPWCU);
                strb.Append("\r\n");
            }

            DataTable WPB = ERS.WatingdongaPurchaseBI(dtFrom);
            DataTable WCB = ERS.WatingdongaCentreBI(dtFrom);

            int cartwpb, trolly40wpb, trolly60wpb, truck1wpb, truck10wwpb, trollawpb, truckwpb, cartwcb, trolly40wcb, trolly60wcb, truck1wcb, truck10wwcb, trollawcb, truckwcb;

            int.TryParse(WPB.Rows[0]["CART"].ToString(), out cartwpb);
            int.TryParse(WPB.Rows[0]["TROLLEY40"].ToString(), out trolly40wpb);
            int.TryParse(WPB.Rows[0]["TROLLEY60"].ToString(), out trolly60wpb);
            int.TryParse(WPB.Rows[0]["TRUCK"].ToString(), out truck1wpb);
            int.TryParse(WPB.Rows[0]["TRUCK10W"].ToString(), out truck10wwpb);
            int.TryParse(WPB.Rows[0]["TROLLA"].ToString(), out trollawpb);
            int.TryParse(WPB.Rows[0]["TRUCK"].ToString(), out truckwpb);
            int.TryParse(WCB.Rows[0]["CART"].ToString(), out cartwcb);
            int.TryParse(WCB.Rows[0]["TROLLEY40"].ToString(), out trolly40wcb);
            int.TryParse(WCB.Rows[0]["TROLLEY60"].ToString(), out trolly60wcb);
            int.TryParse(WCB.Rows[0]["TRUCK"].ToString(), out truck1wcb);
            int.TryParse(WCB.Rows[0]["TRUCK10W"].ToString(), out truck10wwcb);
            int.TryParse(WCB.Rows[0]["TROLLA"].ToString(), out trollawcb);
            int.TryParse(WCB.Rows[0]["TRUCK"].ToString(), out truckwcb);

            int cartwpcb, trolly40wpcb, trolly60wpcb, truck1wpcb, truck10wwpcb, trollawpcb, truckwpcb;

            strb.Append("\r\n");
            strb.Append("".PadLeft(2) + "BIHAR");
            strb.Append("\r\n");
            cartwpcb = cartwpb + cartwcb;
            if (cartwpcb>0)
            {
                string CARTWPCB = alig.PutLeft(cartwpcb.ToString("").Trim(), ' ', 12);
                strb.Append("\r\n");
                strb.Append("".PadLeft(8) + "CART      " + CARTWPCB);
                strb.Append("\r\n");
            }
            trolly40wpcb = trolly40wpb + trolly40wcb;
            if (trolly40wpcb>0)
            {
                string TROLLEY40WPCB = alig.PutLeft(trolly40wpcb.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLEY40 " + TROLLEY40WPCB);
                strb.Append("\r\n");
            }
            trolly60wpcb = trolly60wpb + trolly60wcb;
            if (trolly60wpcb>0)
            {
                string TROLLEY60WPCB = alig.PutLeft(trolly60wpcb.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLEY60 " + TROLLEY60WPCB);
                strb.Append("\r\n");
            }
            truck1wpcb = truck1wpb + truck1wcb;
            if (truck1wpcb>0)
            {
                string TRUCK1WPCB = alig.PutLeft(truck1wpcb.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK1    " + TRUCK1WPCB);
                strb.Append("\r\n");

            }
            truck10wwpcb = truck10wwpb + truck10wwcb;
            if (truck10wwpcb>0)
            {
                string TRUCK10WWPCB = alig.PutLeft(truck10wwpcb.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK10   " + TRUCK10WWPCB);
                strb.Append("\r\n");
            }
            trollawpcb = trollawpb + trollawcb;
            if (trollawpcb>0)
            {
                string TROLLAWPCB = alig.PutLeft(trollawpcb.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TROLLA    " + TROLLAWPCB);
                strb.Append("\r\n");
            }
            truckwpcb = truckwpu + truckwcu;
            if (truckwpcb>0)
            {
                string TRUCKWPCB = alig.PutLeft(truckwpcb.ToString("").Trim(), ' ', 12);
                strb.Append("".PadLeft(8) + "TRUCK     " + TRUCKWPCB);
                strb.Append("\r\n");
            }

            if (row > 50)
                        {
                            row = 0;
                            pageNo++;
                            // Call REport column Header
                            strb.Append(CrushingReport_Head(pageNo));
                            // End Report column Header
                        }
                    
                
                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("Crushing Report.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("Crushing Report.txt", strb.ToString());
                            frm.ShowDialog();
                        }
                    }
                    catch (Exception ex)
                    {
                        if(IsForm)
                        MessageBox.Show(ex.Message);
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

