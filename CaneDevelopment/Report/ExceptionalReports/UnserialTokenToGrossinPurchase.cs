using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class UnserialTokenToGrossinPurchase : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public UnserialTokenToGrossinPurchase()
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
            strb.Append("".PadRight(10) + "Unserial Token To Gross in case of Purchase                     ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(65) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("=============================================================================================================================================================");
            strb.Append("\r\n");
            strb.Append("Sno.   VillCode Grcode/Name             TokenNo.  TokenDate  Time MdCode/Name           IndentNo Remarks");
            strb.Append("\r\n");
            strb.Append("                 FatherName                                                                                          ");
            strb.Append("\r\n");
            strb.Append("=============================================================================================================================================================");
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
            // End Report column Header
            DataTable SET2 = ERS.GrossWUnserialTokengross(dtFrom, dtTo);
            if (SET2.Rows.Count > 0)
            {
                count = 1; row += 1;
                for (int b = 0; b < SET2.Rows.Count; b++)
                {
                    string GVILLAGECODE = alig.PutLeft(SET2.Rows[b]["VILLAGECODE"].ToString().Trim(), ' ', 6);
                    string GGROWERCODE = alig.PutLeft(SET2.Rows[b]["GROWERCODE"].ToString().Trim(), ' ', 6);
                    string GGROWERNAME = alig.PutRight(SET2.Rows[b]["GROWERNAME"].ToString().Trim(), ' ', 15);
                    string GGROWERFATHERNAME = alig.PutRight(SET2.Rows[b]["GROWERFATHERNAME"].ToString().Trim(), ' ', 15);
                    string GTOKENNO = alig.PutLeft(SET2.Rows[b]["TOKENNO"].ToString().Trim(), ' ', 10);
                    DateTime GTOKENDATETIME = DateTime.Parse(SET2.Rows[b]["TOKENDATETIME"].ToString());
                    string GMODECODE = alig.PutLeft(SET2.Rows[b]["MODECODE"].ToString().Trim(), ' ', 5);
                    string GMODENAME = alig.PutRight(SET2.Rows[b]["MODENAME"].ToString().Trim(), ' ', 10);
                    string GINDENTNO = alig.PutLeft(SET2.Rows[b]["INDENTNO"].ToString().Trim(), ' ', 12);
                    string GREMARK = alig.PutRight(SET2.Rows[b]["REMARK"].ToString().Trim(), ' ', 70);
                    srno++; row += 2;
                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "    " + GVILLAGECODE + " " + GGROWERCODE + " " + GGROWERNAME + "" + GTOKENNO + " " + GTOKENDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + GMODECODE + " " + GMODENAME + "  " + GINDENTNO + " " + GREMARK);
                    strb.Append("\r\n");
                    strb.Append("".PadLeft(22) + " " + GGROWERFATHERNAME);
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
            DataTable Set = ERS.UnserialTokengross(dtFrom, dtTo);
            if (Set.Rows.Count > 0)
            {
                count = 1; row += 1;
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    string VILLAGECODE = alig.PutLeft(Set.Rows[a]["VILLAGECODE"].ToString().Trim(), ' ', 6);
                    string GROWERCODE = alig.PutLeft(Set.Rows[a]["GROWERCODE"].ToString().Trim(), ' ', 6);
                    string GROWERNAME = alig.PutRight(Set.Rows[a]["GROWERNAME"].ToString().Trim(), ' ', 15);
                    string GROWERFATHERNAME = alig.PutRight(Set.Rows[a]["GROWERFATHERNAME"].ToString().Trim(), ' ', 15);
                    string TOKENNO = alig.PutLeft(Set.Rows[a]["TOKENNO"].ToString().Trim(), ' ', 10);
                    DateTime TOKENDATETIME = DateTime.Parse(Set.Rows[a]["TOKENDATETIME"].ToString());
                    string MODECODE = alig.PutLeft(Set.Rows[a]["MODECODE"].ToString().Trim(), ' ', 5);
                    string MODENAME = alig.PutRight(Set.Rows[a]["MODENAME"].ToString().Trim(), ' ', 10);
                    string INDENTNO = alig.PutLeft(Set.Rows[a]["INDENTNO"].ToString().Trim(), ' ', 12);
                    string REMARK = alig.PutRight(Set.Rows[a]["REMARK"].ToString().Trim(), ' ', 70);
                    srno++; row += 2;
                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "    " + VILLAGECODE + " " + GROWERCODE + " " + GROWERNAME + "" + TOKENNO + " " + TOKENDATETIME.ToString("dd/MM/yyyy HH:mm")+ " " + MODECODE + " " + MODENAME + "  " + INDENTNO + " " + REMARK);
                    strb.Append("\r\n");
                    strb.Append("".PadLeft(22) + " " + GROWERFATHERNAME);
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


            if (Set.Rows.Count > 0 || SET2.Rows.Count > 0)
            {
                try
                {
                    FileStream fs = new FileStream("Unserial Token To Gross in case of Purchase.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    fs.SetLength(0);
                    StreamWriter sw = new StreamWriter(fs);
                    sw.Write(strb);
                    sw.Close();
                    fs.Close();
                    if (IsForm)
                    {
                        frmTextReport frm = new frmTextReport("Unserial Token To Gross in case of Purchase.txt", strb.ToString());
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

