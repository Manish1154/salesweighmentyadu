using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class CentretrucklastTrAndnextTokenTime : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public CentretrucklastTrAndnextTokenTime()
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
            //cbWtType.SelectedIndex = 0;

        }
        public string Centretaretimeandlasttokentimediff_Head(int pageNo, DateTime dtFrom, DateTime dtTo)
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
            strb.Append("".PadRight(5) + "Centre truck last tare and next token time difference                ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("------------------------------------------------------------------------------------------------------------------------------------------------");
            strb.Append("\r\n");
            strb.Append("Sno. Weighment TruckNo  CentreCode/Name            Token Token Date  Time      Gross Gross Date  Time    Gross  Tare Date  Time         Tare");
            strb.Append("\r\n");
            strb.Append("     Detail                                       Number                        Slip                    Weight                        Weight");
            strb.Append("\r\n");
            strb.Append("------------------------------------------------------------------------------------------------------------------------------------------------");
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
            Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0; string truckno = "";
            //decimal TotalGross = 0, TotalTare = 0;
            DataTable Set = ERS.Firstwmnttruckdat(dtFrom, dtTo);
            if (Set != null && Set.Rows.Count > 0)
            {
                // Call REport column Header
                strb.Append(Centretaretimeandlasttokentimediff_Head(pageNo,  dtFrom,  dtTo));
                // End Report column Header
                for (int a = 0; a < Set.Rows.Count; a++)
                {

                    string Fwmnt = alig.PutRight("1st", ' ', 9);
                    string TruckNo = alig.PutRight(Set.Rows[a]["TRUCKNO"].ToString().Trim(), ' ', 12);
                    string CenterCode = alig.PutLeft(Set.Rows[a]["CenterCode"].ToString().Trim(), ' ', 6);
                    string CenterName = alig.PutRight(Set.Rows[a]["CENTRENAME"].ToString().Trim(), ' ', 12);
                    string TokenNo = alig.PutLeft(Set.Rows[a]["TOKENNO"].ToString().Trim(), ' ', 8);
                    DateTime TokenDateTime = DateTime.Parse(Set.Rows[a]["TOKENDATETIME"].ToString());
                    string GrossSlip = alig.PutLeft(Set.Rows[a]["GROSSSLIP"].ToString().Trim(), ' ', 10);
                    DateTime GrossDateTime = DateTime.Parse(Set.Rows[a]["GROSSDATETIME"].ToString());
                    string GrossWeight = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["GROSSWEIGHT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                    //FGweight = FGweight * 100;
                    DateTime TareDateTime = DateTime.Parse(Set.Rows[a]["TAREDATETIME"].ToString());
                    string TareWeight = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["TAREWEIGHT"].ToString()).ToString("0.00").Trim(), ' ', 12);
                    decimal _tempGross, _tempTare;
                    decimal.TryParse(GrossWeight, out _tempGross);
                    decimal.TryParse(TareWeight, out _tempTare);
                    DataTable SET1 = ERS.Secondwmnttruckdatwise(TruckNo.Trim(), GrossSlip.Trim());
                    if (SET1.Rows.Count > 0)
                    {
                        string Swmnt = alig.PutRight("2nd", ' ', 9);
                        string STruckNo = alig.PutRight(SET1.Rows[0]["TRUCKNO"].ToString().Trim(), ' ', 12);
                        string SCenterCode = alig.PutLeft(SET1.Rows[0]["CentreCode"].ToString().Trim(), ' ', 6);
                        string SCenterName = alig.PutRight(SET1.Rows[0]["CENTRENAME"].ToString().Trim(), ' ', 12);
                        string STokenNo = alig.PutLeft(SET1.Rows[0]["TOKENNO"].ToString().Trim(), ' ', 8);
                        DateTime STokenDateTime = DateTime.Parse(SET1.Rows[0]["TOKENDATETIME"].ToString());
                        string SGrossSlip = alig.PutLeft(SET1.Rows[0]["GROSSSLIP"].ToString().Trim(), ' ', 10);
                        DateTime SGrossDateTime = DateTime.Parse(SET1.Rows[0]["GROSSDATETIME"].ToString());
                        string SGrossWeight = alig.PutLeft(Convert.ToDecimal(SET1.Rows[0]["GROSSWEIGHT"].ToString()).ToString("0.00").Trim(), ' ', 8);
                        DateTime STareDateTime = DateTime.Parse(SET1.Rows[0]["TAREDATETIME"].ToString());
                        string STareWeight = alig.PutLeft(Convert.ToDecimal(SET1.Rows[0]["TAREWEIGHT"].ToString()).ToString("0.00").Trim(), ' ', 12);
                        decimal _StempGross, _StempTare;
                        decimal.TryParse(SGrossWeight, out _StempGross);
                        decimal.TryParse(STareWeight, out _StempTare);
                        TimeSpan Timediff = STokenDateTime.Subtract(TareDateTime);
                        Double D = (Double)Timediff.TotalHours;
                        if (D <= 3)
                        {
                            srno++; row += 2;
                            if (STareWeight == "0")
                            {
                                strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + Swmnt + "              " + SCenterCode + " " + SCenterName + " " + STokenNo + " " + STokenDateTime.ToString("dd/MM/yyyy HH:mm") + " " + SGrossSlip + " " + SGrossDateTime.ToString("dd/MM/yyyy HH:mm") + " " + SGrossWeight + "  --------TARE NOT DONE--------");
                                strb.Append("\r\n");
                            }
                            if (STareWeight != "0")
                            {
                                strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + Swmnt + "              " + SCenterCode + " " + SCenterName + " " + STokenNo + " " + STokenDateTime.ToString("dd/MM/yyyy HH:mm") + " " + SGrossSlip + " " + SGrossDateTime.ToString("dd/MM/yyyy HH:mm") + " " + SGrossWeight + " " + STareDateTime.ToString("dd/MM/yyyy HH:mm") + " " + STareWeight);
                                strb.Append("\r\n");

                            }
                            strb.Append("".PadLeft(4) + " " + Fwmnt + " " + TruckNo + " " + CenterCode + " " + CenterName + " " + TokenNo + " " + TokenDateTime.ToString("dd/MM/yyyy HH:mm") + " " + GrossSlip + " " + GrossDateTime.ToString("dd/MM/yyyy HH:mm") + " " + GrossWeight + " " + TareDateTime.ToString("dd/MM/yyyy HH:mm") + " " + TareWeight);
                            strb.Append("\r\n");
                        }
                    }
                    else
                    {
                        DataTable SET2 = ERS.Tokenwisesecondwmnt(TruckNo.Trim(), GrossSlip.Trim());
                        if (SET2.Rows.Count > 0)
                        {
                            string twmnt = alig.PutRight("2nd", ' ', 9);
                            string TTruckNo = alig.PutRight(SET2.Rows[0]["TRUCKNO"].ToString().Trim(), ' ', 12);
                            string TCenterCode = alig.PutLeft(SET2.Rows[0]["CentreCode"].ToString().Trim(), ' ', 6);
                            string TCenterName = alig.PutRight(SET2.Rows[0]["CENTRENAME"].ToString().Trim(), ' ', 12);
                            string TTokenNo = alig.PutLeft(SET2.Rows[0]["TOKENNO"].ToString().Trim(), ' ', 8);
                            DateTime TTokenDateTime = DateTime.Parse(SET2.Rows[0]["TOKENDATETIME"].ToString());
                            TimeSpan Timediff = TTokenDateTime.Subtract(TareDateTime);
                            Double D = (Double)Timediff.TotalHours;

                            if (D <= 3)
                            {
                                srno++; row += 2;

                                strb.Append(alig.PutLeft(srno.ToString(), ' ', 4) + " " + twmnt + "              " + TCenterCode + " " + TCenterName + " " + TTokenNo + " " + TTokenDateTime.ToString("dd/MM/yyyy HH:mm") + "------------GROSS NOT DONE------------  --------TARE NOT DONE--------");
                                strb.Append("\r\n");

                                strb.Append("".PadLeft(4) + " " + Fwmnt + " " + TruckNo + " " + CenterCode + " " + CenterName + " " + TokenNo + " " + TokenDateTime.ToString("dd/MM/yyyy HH:mm") + " " + GrossSlip + " " + GrossDateTime.ToString("dd/MM/yyyy HH:mm") + " " + GrossWeight + " " + TareDateTime.ToString("dd/MM/yyyy HH:mm") + " " + TareWeight);
                                strb.Append("\r\n");
                            }

                            if (row > 50)
                            {
                                row = 0;
                                pageNo++;
                                // Call REport column Header
                                strb.Append(Centretaretimeandlasttokentimediff_Head(pageNo,  dtFrom,  dtTo));
                                // End Report column Header
                            }
                        }
                    }

                }
                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("Centre truck last tare and next token time difference.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("Centre truck last tare and next token time difference.txt", strb.ToString());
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

