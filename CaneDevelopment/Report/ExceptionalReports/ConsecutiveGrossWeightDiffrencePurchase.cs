using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class ConsecutiveGrossWeightDiffrencePurchase : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public ConsecutiveGrossWeightDiffrencePurchase()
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
            txtweight.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=60", Constr.constr);
            //cbWtType.SelectedIndex = 0;
        }
        public string GrossWtdiffDetails_Head(int pageNo, DateTime dtFrom, DateTime dtTo)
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
            strb.Append("".PadRight(5) + " Weight difference Define Value Kg between two Consecutive Gross Weighment  of Gate Purchase                 ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("--------------------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("Sno.           GrowCode/Name             CentreCode/Name                Purchy  Gross Date  Time    Gross   Tare Date  Time     Tare  ");
            strb.Append("\r\n");
            strb.Append("                                                                        Number                     Weight                     Weight ");
            strb.Append("\r\n");  
            strb.Append("--------------------------------------------------------------------------------------------------------------------------------------");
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
            double weight = 0;
            double.TryParse(txtweight.Text.Trim(), out weight);
            StringBuilder strb = new StringBuilder();
            Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; string slipno = ""; double FGweight = 0; double SGweight = 0; double wdiff = 0;
            //decimal TotalGross = 0, TotalTare = 0;
            // Call REport column Header
            strb.Append(GrossWtdiffDetails_Head(pageNo,  dtFrom,  dtTo));
            // End Report column Header
            DataTable Set = ERS.RefSlipwiseDetailsPur(dtFrom, dtTo);

            if (Set != null && Set.Rows.Count > 0)
            {
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    if (Set.Rows.Count > 0)
                    {
                        string Fwmnt = alig.PutRight("1st", ' ', 5);
                        slipno = alig.PutLeft(Set.Rows[a]["AW_DOC_NO"].ToString().Trim(), ' ', 6);
                        string GROWERCODE = alig.PutLeft(Set.Rows[a]["M_GROW"].ToString().Trim(), ' ', 12);
                        string GROWERNAME = alig.PutRight(Set.Rows[a]["G_NAME"].ToString().Trim(), ' ', 15);
                        string CENTRECODE = alig.PutLeft(Set.Rows[a]["CENTRECODE"].ToString().Trim(), ' ', 12);
                        string CENTRENAME = alig.PutRight(Set.Rows[a]["CENTRENAME"].ToString().Trim(), ' ', 15);
                        string PURCHYNO = alig.PutLeft(Set.Rows[a]["PURCHYNO"].ToString().Trim(), ' ', 10);
                        DateTime GROSSDATETIME = DateTime.Parse(Set.Rows[0]["GROSSDATETIME"].ToString());
                        string GROSSWT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["GROSSWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                        FGweight = Convert.ToDouble(Set.Rows[a]["GROSSWT"].ToString());
                        DateTime TAREDATETIME = DateTime.Parse(Set.Rows[0]["TAREDATETIME"].ToString());
                        string TAREWT = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["TAREWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                        decimal _tempGross, _tempTare;
                        decimal.TryParse(GROSSWT, out _tempGross);
                        decimal.TryParse(TAREWT, out _tempTare);
                        DataTable SET1 = ERS.SlipwiseMILLPURDetails(slipno);
                        if (SET1.Rows.Count > 0)
                        {
                            string Swmnt = alig.PutRight("2nd", ' ', 5);
                            string slipno2 = alig.PutLeft(SET1.Rows[0]["SLIPNO"].ToString().Trim(), ' ', 6);
                            string SGROWERCODE = alig.PutLeft(SET1.Rows[0]["M_GROW"].ToString().Trim(), ' ', 12);
                            string SGROWERNAME = alig.PutRight(SET1.Rows[0]["G_NAME"].ToString().Trim(), ' ', 15);
                            string SCENTRECODE = alig.PutLeft(SET1.Rows[0]["CENTRECODE"].ToString().Trim(), ' ', 12);
                            string SCENTRENAME = alig.PutRight(SET1.Rows[0]["CENTRENAME"].ToString().Trim(), ' ', 15);
                            string SPURCHYNO = alig.PutLeft(SET1.Rows[0]["PURCHYNO"].ToString().Trim(), ' ', 10);
                            DateTime SGROSSDATETIME = DateTime.Parse(SET1.Rows[0]["GROSSDATETIME"].ToString());
                            string SGROSSWT = alig.PutLeft(Convert.ToDecimal(SET1.Rows[0]["GROSSWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                            SGweight = Convert.ToDouble(SET1.Rows[0]["GROSSWT"].ToString());
                            DateTime STAREDATETIME = DateTime.Parse(SET1.Rows[0]["TAREDATETIME"].ToString());
                            string STAREWT = alig.PutLeft(Convert.ToDecimal(SET1.Rows[0]["TAREWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                            decimal _StempGross, _StempTare;
                            decimal.TryParse(SGROSSWT, out _StempGross);
                            decimal.TryParse(STAREWT, out _StempTare);
                            wdiff = FGweight - SGweight;
                            if (wdiff <= weight)
                            {
                                srno++; row += 2;
                                if (slipno == slipno2)
                                {
                                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + Swmnt + " " + SGROWERCODE + " " + SGROWERNAME + "" + SCENTRECODE + " " + SCENTRENAME + " " + SPURCHYNO + "  " + SGROSSDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + SGROSSWT + "  " + STAREDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + STAREWT);
                                    strb.Append("\r\n");
                                }
                                strb.Append("".PadLeft(4) + " " + Fwmnt + " " + GROWERCODE + " " + GROWERNAME + "" + CENTRECODE + " " + CENTRENAME + " " + PURCHYNO + "  " + GROSSDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + GROSSWT + "  " + TAREDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + TAREWT);
                                strb.Append("\r\n");

                            }
                        }
                        else
                        {
                            DataTable SET2 = ERS.SlipGrosswiseDetails(slipno);
                            if (SET2.Rows.Count > 0)
                            {
                                string Twmnt = alig.PutRight("2nd", ' ', 5);
                                string slipno3 = alig.PutLeft(SET2.Rows[0]["SLIPNO"].ToString().Trim(), ' ', 6);
                                string TGROWERCODE = alig.PutLeft(SET2.Rows[0]["M_GROW"].ToString().Trim(), ' ', 12);
                                string TGROWERNAME = alig.PutRight(SET2.Rows[0]["G_NAME"].ToString().Trim(), ' ', 15);
                                string TCENTRECODE = alig.PutLeft(SET2.Rows[0]["CENTRECODE"].ToString().Trim(), ' ', 12);
                                string TCENTRENAME = alig.PutRight(SET2.Rows[0]["CENTRENAME"].ToString().Trim(), ' ', 15);
                                string TPURCHYNO = alig.PutLeft(SET2.Rows[0]["PURCHYNO"].ToString().Trim(), ' ', 10);
                                DateTime TGROSSDATETIME = DateTime.Parse(SET2.Rows[0]["GROSSDATETIME"].ToString());
                                string TGROSSWT = alig.PutLeft(Convert.ToDecimal(SET2.Rows[0]["GROSSWT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                                double TGweight = Convert.ToDouble(SET2.Rows[0]["GROSSWT"].ToString());
                                decimal _TtempGross;
                                decimal.TryParse(TGROSSWT, out _TtempGross);
                                wdiff = FGweight - TGweight;
                                if (wdiff < 0) { wdiff = -wdiff; }
                                if (wdiff <= weight)
                                {
                                    if (slipno == slipno3)
                                    {
                                        if (TAREWT != "0")
                                        {
                                            srno++; row += 2;
                                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + Twmnt + " " + TGROWERCODE + " " + TGROWERNAME + "" + TCENTRECODE + " " + TCENTRENAME + " " + TPURCHYNO + "  " + TGROSSDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + TGROSSWT + "-------- TARE NOT DONE-------");
                                            strb.Append("\r\n");
                                            strb.Append("".PadLeft(4) + " " + Fwmnt + " " + GROWERCODE + " " + GROWERNAME + "" + CENTRECODE + " " + CENTRENAME + " " + PURCHYNO + "  " + GROSSDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + GROSSWT + "-------- TARE NOT DONE-------");
                                            strb.Append("\r\n");
                                        }
                                        if (TAREWT == "0")
                                        {
                                            srno++; row += 2;
                                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + Twmnt + " " + TGROWERCODE + " " + TGROWERNAME + "" + TCENTRECODE + " " + TCENTRENAME + " " + TPURCHYNO + "  " + TGROSSDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + TGROSSWT + "-------- TARE NOT DONE-------");
                                            strb.Append("\r\n");
                                            strb.Append("".PadLeft(4) + " " + Fwmnt + " " + GROWERCODE + " " + GROWERNAME + "" + CENTRECODE + " " + CENTRENAME + " " + PURCHYNO + "  " + GROSSDATETIME.ToString("dd/MM/yyyy HH:mm") + " " + GROSSWT + "-------- TARE NOT DONE-------");
                                            strb.Append("\r\n");
                                            strb.Append("\r\n");
                                        }
                                    }
                                }
                                if (row > 50)
                                {
                                    row = 0;
                                    pageNo++;
                                    // Call REport column Header
                                    strb.Append(GrossWtdiffDetails_Head(pageNo,  dtFrom,  dtTo));
                                    // End Report column Header
                                }
                            }
                        }
                    }
                }
                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream(" Weight difference Define Value between two Consecutive Gross Weighment  of Gate Purchase.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport(" Weight difference Define Value between two Consecutive Gross Weighment  of Gate Purchase", strb.ToString());
                            frm.ShowDialog();
                        }
                    }
                    catch 
                    (Exception ex)
                    {
                        if(IsForm)
                        MessageBox.Show(ex.Message);
                    }

                }
            }
            else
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

