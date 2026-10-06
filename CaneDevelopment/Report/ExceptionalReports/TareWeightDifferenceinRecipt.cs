using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class TareWeightDifferenceinRecipt : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public TareWeightDifferenceinRecipt()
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
            txtweight.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=261", Constr.constr);
            //cbWtType.SelectedIndex = 0;
            //rblabnormal.Checked = true;
            //txtweight.Enabled = false;
        }
        public string AbnormalWiseDetails_Head(int pageNo,DateTime dtFrom, DateTime dtTo)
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
            strb.Append("".PadRight(1) + " Tare Weight Difference more than 3 Qtls. of a Particular Centre Truck  as compared to its Standard Tare Weight.txt                     ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("==============================================================================================================================================");
            strb.Append("\r\n");
            strb.Append(" Sno. CentreCode/Name             Truck No.      TareSlip   Tare Date  Remarks");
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
            //if (rblabnormal.Checked )
            //{
            DataTable Set = ERS.AbnormalwiseDetails(dtFrom, dtTo);
            if (Set != null && Set.Rows.Count > 0)
            {
                StringBuilder strb = new StringBuilder();
                Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                //decimal TotalGross = 0, TotalTare = 0;
                // Call REport column Header
                strb.Append(AbnormalWiseDetails_Head(pageNo,  dtFrom,  dtTo));
                // End Report column Header
                for (int a = 0; a < Set.Rows.Count; a++)
                {
                    if (Set.Rows.Count > 0)
                    {
                        string CenterCode = alig.PutLeft(Set.Rows[a]["CenterCode"].ToString().Trim(), ' ', 6);
                        string CenterName = alig.PutRight(Set.Rows[a]["CenterName"].ToString().Trim(), ' ', 15);
                        string TruckNo = alig.PutRight(Set.Rows[a]["TruckNo"].ToString().Trim(), ' ', 12);
                        string TareSlip = alig.PutLeft(Set.Rows[a]["TareSlip"].ToString().Trim(), ' ', 10);
                        DateTime Truckdate = DateTime.Parse(Set.Rows[a]["Truckdate"].ToString());
                        string Remarks = alig.PutRight(Set.Rows[a]["Remarks"].ToString().Trim(), ' ', 80);
                        //decimal _tempGross, _tempTare, _tempNet;
                        //decimal.TryParse(standardwt, out _tempGross);
                        //decimal.TryParse(actualwt, out _tempTare);
                        //decimal.TryParse(Diffintarewt, out _tempNet);
                        srno++; row += 2;
                        //Truck Tare:78.50 Std.Tare:75.4Wt.Diff(KG):309.999999999999 PRM(KG):300   
                        //Truck Tare:80.60 Std.Tare:75Wt.Diff(KG):559.999999999999 PRM(KG):300        
                        //Truck Tare:80.60 Std.Tare:75  PRM(KG):300            
                        string Part1, Part2;
                        int indexof1 = Remarks.IndexOf("Wt.Diff(KG):");
                        int indexof2 = Remarks.IndexOf("PRM(KG)");
                        Part1 = Remarks.Substring(0, indexof1 + 12);
                        Part2 = Remarks.Substring(indexof2, Remarks.Length - indexof2);
                        string finalstring = Remarks.Substring(indexof1 + 12, (indexof2 - indexof1) - 12);
                        decimal tempdata;
                        if (decimal.TryParse(finalstring, out tempdata))
                        {
                            finalstring = Part1 + " " + tempdata.ToString("0.00") + " " + Part2;
                        }

                        strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "     " + CenterCode + " " + CenterName + "  " + TruckNo + " " + TareSlip + "  " + Truckdate.ToString("dd/MM/yyyy") + "  " + finalstring);
                        strb.Append("\r\n");
                        if (row > 50)
                        {
                            row = 0;
                            pageNo++;
                            // Call REport column Header
                            strb.Append(AbnormalWiseDetails_Head(pageNo,  dtFrom,  dtTo));
                            // End Report column Header
                        }
                    }
                }
                if (Set.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("Tare Weight Difference more than 3 Qtls. of a Particular Centre Truck  as compared to its Standard Tare Weight.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(strb);
                        sw.Close();
                        fs.Close();
                        if (IsForm)
                        {
                            frmTextReport frm = new frmTextReport("Tare Weight Difference more than 3 Qtls. of a Particular Centre Truck  as compared to its Standard Tare Weight.txt", strb.ToString());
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
        //else if (rbltruckdat.Checked)
        //{
        //    if (txtweight.Text == "")
        //    {
        //        MessageBox.Show("Fill Weight");
        //        return;
        //    }
        //      DataTable Set = ERS.TruckDatwiseDetails(txtweight.Text, dtpfromDDate.Value, dtpToDDate.Value);
        //        if (Set != null && Set.Rows.Count > 0)
        //        {
        //            StringBuilder strb = new StringBuilder();
        //            Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
        //            //decimal TotalGross = 0, TotalTare = 0;
        //            // Call REport column Header
        //            strb.Append(AbnormalWiseDetails_Head(pageNo));
        //            // End Report column Header
        //            for (int a = 0; a < Set.Rows.Count; a++)
        //            {
        //                if (Set.Rows.Count > 0)
        //                {
        //                    string CenterCode = alig.PutLeft(Set.Rows[a]["CenterCode"].ToString().Trim(), ' ', 6);
        //                    string CenterName = alig.PutRight(Set.Rows[a]["CenterName"].ToString().Trim(), ' ', 15);
        //                    string TruckNo = alig.PutRight(Set.Rows[a]["TruckNo"].ToString().Trim(), ' ', 12);
        //                    string TareSlip = alig.PutLeft(Set.Rows[a]["TareSlip"].ToString().Trim(), ' ', 10);
        //                    string Truckdate = alig.PutLeft(Set.Rows[a]["Truckdate"].ToString().Trim(), ' ', 10);
        //                    string standardwt = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["standardwt"].ToString()).ToString("0.00").Trim(), ' ', 10);
        //                    string actualwt = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["actualwt"].ToString()).ToString("0.00").Trim(), ' ', 10);
        //                    string Diffintarewt = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["Diffintarewt"].ToString()).ToString("0.00").Trim(), ' ', 8);
        //                    decimal _tempGross, _tempTare, _tempNet;
        //                    decimal.TryParse(standardwt, out _tempGross);
        //                    decimal.TryParse(actualwt, out _tempTare);
        //                    decimal.TryParse(Diffintarewt, out _tempNet);
        //                    srno++; row += 2;
        //                    strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "     " + CenterCode + " " + CenterName + "  " + TruckNo + " " + TareSlip + "  " + Truckdate + "   " + standardwt + "        " + actualwt + "      " + Diffintarewt);
        //                    strb.Append("\r\n");
        //                if (row > 50)
        //                    {
        //                        row = 0;
        //                        pageNo++;
        //                        // Call REport column Header
        //                        strb.Append(AbnormalWiseDetails_Head(pageNo));
        //                        // End Report column Header
        //                    }
        //                }
        //            }
        //            if (Set.Rows.Count > 0)
        //            {
        //                try
        //                {
        //                    FileStream fs = new FileStream("Tare Weight Difference more than 3 Qtls. of a Particular Centre Truck  as compared to its Standard Tare Weight.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
        //                    fs.SetLength(0);
        //                    StreamWriter sw = new StreamWriter(fs);
        //                    sw.Write(strb);
        //                    sw.Close();
        //                    fs.Close();
        //                    frmTextReport frm = new frmTextReport("Tare Weight Difference more than 3 Qtls. of a Particular Centre Truck  as compared to its Standard Tare Weight.txt", strb.ToString());
        //                    frm.ShowDialog();
        //                }


        //                catch (Exception ex)
        //                {

        //                    MessageBox.Show(ex.Message);
        //                }
        //            }
        //        }
        //    else
        //    {
        //        MessageBox.Show("No Data Found");
        //    }
        //}
    


    private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void rblabnormal_CheckedChanged(object sender, EventArgs e)
        {
            //if (rblabnormal.Checked)
            //{
            //    txtweight.Text = "";
            //    txtweight.Enabled = false;
            //}
            //else
            //{
            //    txtweight.Enabled = true;
            //}
        }

        private void rbltruckdat_CheckedChanged(object sender, EventArgs e)
        {
            //if (rbltruckdat.Checked)
            //{
            //    txtweight.Enabled = true;
            //    txtweight.Text = "3";
            //}
            //else
            //{

            //    txtweight.Enabled = false;

            //}
        }
    }
}

