using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class ActualTareWtisMorethanMaxTareWt : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public ActualTareWtisMorethanMaxTareWt()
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
        public string MillPurWiseHead(int pageNo, DateTime dtfrom, DateTime dtto)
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
            strb.Append("".PadRight(10) + "  Actual Tare weight is More than Max. Tare weight in case of Gate Purchase                     ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtfrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtto.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("====================================================================================================================================================");
            strb.Append("\r\n");
            strb.Append("  Sno.       Date  MillPurchy  VillCode  GrowerCode/Name                IndentNo.  CentreName      ModeSupply       Remark       ");
            strb.Append("\r\n");
            strb.Append("                                             Father Name                                                                           ");
            strb.Append("\r\n");
            strb.Append("====================================================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            processReport(dtpfromDDate.Value,dtpToDDate.Value,true);
        }
      public  int processReport(DateTime dtFrom,DateTime dtTo,bool IsForm)
        {
            int ReportStatus = 0;
            DataTable Set = ERS.Diffintarewtsmax(dtFrom, dtTo);
            if (Set != null && Set.Rows.Count > 0)
            {
                StringBuilder strb = new StringBuilder();
                Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                //decimal TotalGross = 0, TotalTare = 0;
                // Call REport column Header
                strb.Append(MillPurWiseHead(pageNo, dtFrom, dtTo));
                // End Report column Header
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    if (Set.Rows.Count > 0)
                    {
                        DateTime DATE = DateTime.Parse(Set.Rows[a]["MDATE"].ToString());
                        string PURCHYNO = alig.PutLeft(Set.Rows[a]["PURCHYNO"].ToString().Trim(), ' ', 8);
                        string VILLAGECODE = alig.PutLeft(Set.Rows[a]["VILLAGECODE"].ToString().Trim(), ' ', 6);
                        string GROWERCODE = alig.PutLeft(Set.Rows[a]["GROWERCODE"].ToString().Trim(), ' ', 10);
                        string GROWERNAME = alig.PutRight(Set.Rows[a]["GROWERNAME"].ToString().Trim(), ' ', 15);
                        string FATHERNAME = alig.PutRight(Set.Rows[a]["FATHERNAME"].ToString().Trim(), ' ', 15);
                        string INDENTNO = alig.PutLeft(Set.Rows[a]["INDENTNO"].ToString().Trim(), ' ', 12);
                        string CENTRENAME = alig.PutRight(Set.Rows[a]["CENTRENAME"].ToString().Trim(), ' ', 15);
                        string MODENAME = alig.PutRight(Set.Rows[a]["MODENAME"].ToString().Trim(), ' ', 12);
                        //string MAXTAREWT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["MAXTAREWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                        //string ACTUALTAREWT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["ACTUALTAREWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                        string Remark = alig.PutRight(Set.Rows[a]["AW_FST_REMARKS"].ToString().Trim(), ' ', 30);
                        // string DIFFINTAREWT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["DIFFINTAREWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                        srno++; row += 2;
                        strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "  " + DATE.ToString("dd/MM/yyyy") + "    " + PURCHYNO + "    " + VILLAGECODE + "  " + GROWERCODE + " " + GROWERNAME + "  " + INDENTNO + "  " + CENTRENAME + " " + MODENAME + "     " + Remark);
                        strb.Append("\r\n");
                        strb.Append("".PadLeft(51) + " " + FATHERNAME);
                        strb.Append("\r\n");
                        if (row > 50)
                        {
                            row = 0;
                            pageNo++;
                            // Call REport column Header
                            strb.Append(MillPurWiseHead(pageNo, dtFrom, dtTo));
                            // End Report column Header
                        }
                    }
                }

                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        ReportStatus = 1;
                        FileStream fs = new FileStream("Actual Tare weight is More than Max. Tare weight in case of Gate Purchase.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("Actual Tare weight is More than Max. Tare weight in case of Gate Purchase.txt", strb.ToString());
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

