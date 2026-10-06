using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class Morethanoneweighmentforparticulargrowerinaday : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public Morethanoneweighmentforparticulargrowerinaday()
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
            ddltype.SelectedIndex = 0;
        }
        public string GrossWtdiffDetails_Head(int pageNo,DateTime dtfrom,DateTime dtto)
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
            strb.Append("".PadRight(5) + " More than one weighment for a particular grower in a day                 ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtfrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtto.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("---------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("Sno.  VCode/Name            GrCode/Name            FathersName           Date  PurchyNo. Indent No.  TokenNumber Time   Clerk Weight Time  Clerk Weight Time Clerk   Net");
            strb.Append("\r\n");
            strb.Append("                                                                                                                                                                    Wt");
            strb.Append("\r\n");
            strb.Append("--------------------------------------------------------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            processReport(dtpfromDDate.Value, dtpToDDate.Value, ddltype.SelectedIndex,true);
        }
        public int processReport(DateTime dtFrom, DateTime dtTo,int type, bool IsForm)
        {
            int ReportStatus = 0;
            DataTable Set = ERS.FirstWeightmentbygrower(dtFrom, dtTo,type);

            if (Set != null && Set.Rows.Count > 0)
            {
                StringBuilder strb = new StringBuilder();
                Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                //decimal TotalGross = 0, TotalTare = 0;
                // Call REport column Header
                strb.Append(GrossWtdiffDetails_Head(pageNo, dtFrom, dtTo));
                // End Report column Header
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    if (Set.Rows.Count > 0)
                    {
                        string VILLAGECODE = alig.PutLeft(Set.Rows[a]["M_VILL"].ToString().Trim(), ' ', 6);
                        string VILLAGENAME = alig.PutRight(Set.Rows[a]["V_NAME"].ToString().Trim(), ' ', 15);
                        string GROWERCODE = alig.PutLeft(Set.Rows[a]["M_GROW"].ToString().Trim(), ' ', 6);
                        string GROWERNAME = alig.PutRight(Set.Rows[a]["G_NAME"].ToString().Trim(), ' ', 15);
                        string FATHERNAME = alig.PutRight(Set.Rows[a]["G_FATHER"].ToString().Trim(), ' ', 15);
                        DateTime DATE = DateTime.Parse(Set.Rows[a]["M_DATE"].ToString());
                        string PURCHYNO = alig.PutLeft(Set.Rows[a]["M_NUMBER"].ToString().Trim(), ' ', 10);
                        string INDENTNO = alig.PutLeft(Set.Rows[a]["M_IND_NO"].ToString().Trim(), ' ', 12);
                        string TOKENNUMBER = alig.PutLeft(Set.Rows[a]["M_TOK_NO"].ToString().Trim(), ' ', 10);
                        string TOKENTIME = alig.PutLeft(Set.Rows[a]["M_TOK_TM"].ToString().Trim(), ' ', 4);
                        string TOKENCLERK = alig.PutLeft(Set.Rows[a]["M_TOK_OPR"].ToString().Trim(), ' ', 5);
                        string GROSSWt = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["M_GROSS"].ToString()).ToString("0.00").Trim(), ' ', 5);
                        string GROSSTIME = alig.PutLeft(Set.Rows[a]["M_GROS_TM"].ToString().Trim(), ' ', 4);
                        string GROSSCLERK = alig.PutLeft(Set.Rows[a]["M_GROS_OPR"].ToString().Trim(), ' ', 5);
                        string TAREWt = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["M_TARE"].ToString()).ToString("0.00").Trim(), ' ', 5);
                        string TARETIME = alig.PutLeft(Set.Rows[a]["M_TARE_TM"].ToString().Trim(), ' ', 4);
                        string TARECLERK = alig.PutLeft(Set.Rows[a]["M_TARE_OPR"].ToString().Trim(), ' ', 5);
                        string NETWEIGHT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["NETWEIGHT"].ToString()).ToString("0.00").Trim(), ' ', 5);
                        srno++; row += 2;
                        strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + VILLAGECODE + " " + VILLAGENAME + " " + GROWERCODE + " " + GROWERNAME + " " + FATHERNAME + " " + DATE.ToString("dd/MM/yyyy") + " " + PURCHYNO + " " + INDENTNO + " " + TOKENNUMBER + " " + TOKENTIME + " " + TOKENCLERK + "   " + GROSSWt + " " + GROSSTIME + " " + GROSSCLERK + "   " + TAREWt + " " + TARETIME + " " + TARECLERK + "  " + NETWEIGHT);
                        strb.Append("\r\n");
                        strb.Append("\r\n");
                        if (row > 50)
                        {
                            row = 0;
                            pageNo++;
                            // Call REport column Header
                            strb.Append(GrossWtdiffDetails_Head(pageNo, dtFrom, dtTo));
                            // End Report column Header
                        }
                    }
                }

                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("More than one weighment for a particular grower in a day.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("More than one weighment for a particular grower in a day   ", strb.ToString());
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

