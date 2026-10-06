using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CaneDevelopment.Reports.Centre
{
    public partial class frmCenWisCaneRecSumm : SForm
    {
        public frmCenWisCaneRecSumm()
        {
            InitializeComponent();
        }

        private void FRMGROSSTOTAREDIFF_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtSocietyFrom.TextAlign = HorizontalAlignment.Left;
            txtSocietyTo.TextAlign = HorizontalAlignment.Left;
            txtCenterFrom.TextAlign = HorizontalAlignment.Left;
            txtCenterTo.TextAlign = HorizontalAlignment.Left;
            rbtnCentreWise.Checked = true;
        }

        public string Value(string a)
        {
            string b = "";
            if (a.Contains('.'))
            {
                b = a.Substring(0, a.IndexOf('.'));
                if (a.Substring(a.IndexOf('.')).Length > 2)
                {
                    return a;
                }
            }
            else
            {
                b = a;
            }
            double s = Convert.ToDouble(a);
            s -= Convert.ToInt32(b);
            if (s.ToString().Length == 4)
            {

            }
            else if (s.ToString().Length == 3)
            {
                a += "0";
            }
            else if (s.ToString().Length == 2)
            {
                a += "00";
            }
            else if (s.ToString().Length == 1)
            {
                a += ".00";
            }
            return a;
        }

        public decimal TruncateDecimal(decimal value, int precision)
        {
            decimal step = (decimal)Math.Pow(10, precision);
            int tmp = (int)Math.Truncate(step * value);
            return tmp / step;
        }

        public void CaneReceipts()
        {
            Cursor.Current = Cursors.WaitCursor;
            StringBuilder strb1 = new StringBuilder();
            string Hed = new DataWork().gettextdata("Select UnitName from Unit");
            strb1.Append("Select CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate,tt_center ,c_name,SO_CODE as c_soccd,ondateveh=Sum(case when CONVERT (nvarchar,tt_date,111)='" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "' then 1 else 0 end),ondatewgt=sum (case when CONVERT (nvarchar,tt_date,111)='" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "'  then tt_netWeight else 0 end ),todateveh=Sum(case when CONVERT (nvarchar,tt_date,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "' then 1 else 0 end),todatewgt=sum (case when CONVERT (nvarchar,tt_date,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "'   then tt_netWeight else 0 end )  from TTare join Centre on c_code=tt_center join Society on SO_CODE=c_soc_cd where CONVERT (nvarchar,tt_date,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "' and c_soc_cd between " + txtSocietyFrom.Text.Trim() + " and " + txtSocietyTo.Text.Trim() + " and tt_center between " + txtCenterFrom.Text.Trim() + " and " + txtCenterTo.Text.Trim() + "  group by tt_center,c_name,SO_NAME,SO_CODE");
            DataTable dt = new DataWork().getdataset(strb1.ToString()).Tables[0];
            StringBuilder strb = new StringBuilder();
            Int32 row = 0; Int32 pageNo = 0; int VNoOnDate = 0; decimal WtOnDate = 0; decimal AvgOnDate = 0; int VNoToDate = 0; decimal WtToDate = 0; decimal AvgToDate = 0;
            progressBar1.Value = 0;
            progressBar1.Maximum = dt.Rows.Count;
            for (int a = 0; a < dt.Rows.Count; a++)
            {
                if (a > 0)
                {
                    if (row == 69)
                    {
                        row = 0;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                        strb.Append("\f\r\n");
                    }
                }
                if (row == 0)
                {
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    pageNo++;
                    strb.Append("                     " + Hed + "         ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("                                      Centre Wise Cane Receipts Summary         ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("Print Date  :" + dt.Rows[a]["CurDate"].ToString().PadRight(10) + "    Period " + dtpDate.Text.PadRight(10) + " -To- " + dtpToDate.Text.PadRight(10) + "                    Page No.:" + pageNo + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("=======================================================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("Centre Code & Name                  <------------On Date------------> <------------To Date------------>");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("                                     Trucks         Weight    Avg.Wt    Trucks         Weight    Avg.Wt");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("=======================================================================================================");
                }
                if (Convert.ToInt32(dt.Rows[a]["ondateveh"].ToString()) > 0)
                {
                    AvgOnDate = Convert.ToDecimal(dt.Rows[a]["ondatewgt"].ToString()) / Convert.ToDecimal(dt.Rows[a]["ondateveh"].ToString());
                    AvgOnDate = TruncateDecimal(AvgOnDate, 2);
                }
                if (Convert.ToInt32(dt.Rows[a]["todateveh"].ToString()) > 0)
                {
                    AvgToDate = Convert.ToDecimal(dt.Rows[a]["todatewgt"].ToString()) / Convert.ToDecimal(dt.Rows[a]["todateveh"].ToString());
                    AvgToDate = TruncateDecimal(AvgToDate, 2);
                }
                //row++;
                strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                strb.Append("" + dt.Rows[a]["tt_center"].ToString().PadLeft(5) + " " + (dt.Rows[a]["c_name"].ToString().Length > 29 ? dt.Rows[a]["c_name"].ToString().Substring(0, 29).PadRight(29) : dt.Rows[a]["c_name"].ToString().PadRight(29)) + "  " + dt.Rows[a]["ondateveh"].ToString().PadRight(7) + " " + Value(dt.Rows[a]["ondatewgt"].ToString()).PadLeft(13) + " " + Value(AvgOnDate.ToString()).PadLeft(9) + "    " + dt.Rows[a]["todateveh"].ToString().PadRight(7) + " " + Value(dt.Rows[a]["todatewgt"].ToString()).PadLeft(13) + " " + Value(AvgToDate.ToString()).PadLeft(9) + "");
                VNoOnDate += Convert.ToInt32(dt.Rows[a]["ondateveh"].ToString());
                WtOnDate += Convert.ToDecimal(dt.Rows[a]["ondatewgt"].ToString());
                VNoToDate += Convert.ToInt32(dt.Rows[a]["todateveh"].ToString());
                WtToDate += Convert.ToDecimal(dt.Rows[a]["todatewgt"].ToString());
                progressBar1.Value += 1;
                progressBar1.Refresh();
            }
            if (VNoOnDate > 0)
            {
                AvgOnDate = WtOnDate / VNoOnDate;
                AvgOnDate = TruncateDecimal(AvgOnDate, 2);
            }
            if (VNoToDate > 0)
            {
                AvgToDate = WtToDate / VNoToDate;
                AvgToDate = TruncateDecimal(AvgToDate, 2);
            }
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("=======================================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("  ***GRAND TOTAL***                  " + VNoOnDate.ToString().PadRight(7) + " " + Value(WtOnDate.ToString()).PadLeft(13) + " " + Value(AvgOnDate.ToString()).PadLeft(9) + "    " + VNoToDate.ToString().PadRight(7) + " " + Value(WtToDate.ToString()).PadLeft(13) + " " + Value(AvgToDate.ToString()).PadLeft(9) + "");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("=======================================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            if (dt.Rows.Count > 0)
            {
                FileStream fs2 = new FileStream("CentreReceipt.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                fs2.SetLength(0);
                StreamWriter sr2 = new StreamWriter(fs2);
                sr2.Write(strb);
                sr2.Close();
                fs2.Close();
                frmTextReport frm = new frmTextReport("CentreReceipt.txt", strb.ToString());
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Date Not Found");
            }
            Cursor.Current = Cursors.Default;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (chkAtGate.Checked)
            {
                AtGate();
            }
            else if (rbtnCentreWiseSummary.Checked)
            {
                CaneReceipts();
               
            }
            else if(rbtnCentreWise.Checked)
            {
                CaneCentreWiseReceipts();
            }
            else if(rbtnCentreTranWise.Checked)
            {
                CaneCentreTransWiseReceipts();
            }
            else if(rbtnTranCenSumm.Checked)
            {
                TransCentWiseSummary();
            }
        }

        public void TransCentWiseSummary()
        {
            Cursor.Current = Cursors.WaitCursor;
            StringBuilder strb = new StringBuilder();
            try
            {
                string Hed = new DataWork().gettextdata("Select UnitName from Unit");
                strb.Append("SELECT tt_center,isnull(c_tp_rt,0) as c_tp_rt,c_name,c_soc_cd,SO_NAME,tt_trans,TR_NAME,tt_gate_pass_no,tt_date,tt_truckno,tt_chalanNo,tt_grossWeight,tt_tareWeight,tt_joonaWeight,'DateFromTo'='" + dtpDate.Text + "'+'-To-'+'" + dtpToDate.Text + "','Header'='" + Hed + "',tt_netWeight from View_CentreReceipts where c_soc_cd between  " + txtSocietyFrom.Text.Trim() + " and " + txtSocietyTo.Text.Trim() + " and tt_center between " + txtCenterFrom.Text.Trim() + " and " + txtCenterTo.Text.Trim() + " and CONVERT (nvarchar,tt_date,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "' order by tt_trans,tt_center");
                DataTable dt = new DataWork().getdataset(strb.ToString()).Tables[0];
                progressBar1.Value = 0;
                progressBar1.Maximum = dt.Rows.Count;
                if (dt.Rows.Count > 0)
                {
                    string fileName = "TransportCentreWiseSummaryReport.txt";
                    //CaneDevelopment.cr_reports.CrptTransportCentreWiseSummary CrReport = new cr_reports.CrptTransportCentreWiseSummary();
                    //CrReport.SetDataSource(dt);
                    //CrReport.Export(ReportSettings.SetReportRowCol(70,15, fileName));
                    //frmprint frprint = new frmprint();
                    //frprint.crreportviewer.ReportSource = CrReport;
                    //progressBar1.Value += dt.Rows.Count;
                    //progressBar1.Refresh();
                    //frprint.FileName = fileName;
                    //frprint.ShowDialog();
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public void CaneCentreTransWiseReceipts()
        {
            Cursor.Current = Cursors.WaitCursor;
            StringBuilder strb = new StringBuilder();
            try
            {
                string Hed = new DataWork().gettextdata("Select UnitName from Unit");
                strb.Append("SELECT tt_center,c_name,c_soc_cd,SO_NAME,tt_trans,TR_NAME,tt_gate_pass_no,tt_date,tt_truckno,tt_chalanNo,tt_grossWeight,tt_tareWeight,tt_joonaWeight,'DateFromTo'='" + dtpDate.Text + "'+'-To-'+'" + dtpToDate.Text + "','Header'='" + Hed + "',tt_netWeight from View_CentreReceipts where c_soc_cd between  " + txtSocietyFrom.Text.Trim() + " and " + txtSocietyTo.Text.Trim() + " and tt_center between " + txtCenterFrom.Text.Trim() + " and " + txtCenterTo.Text.Trim() + " and CONVERT (nvarchar,tt_date,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "'");
                DataTable dt = new DataWork().getdataset(strb.ToString()).Tables[0];
                progressBar1.Value = 0;
                progressBar1.Maximum = dt.Rows.Count;
                if (dt.Rows.Count > 0)
                {
                    string fileName = "TransportCentreWiseReceipts.txt";
                    //CaneDevelopment.cr_reports.CrptTransportCentreWiseCaneReceipts CrReport = new cr_reports.CrptTransportCentreWiseCaneReceipts();
                    //CrReport.SetDataSource(dt);
                    //CrReport.Export(ReportSettings.SetReportRowCol(70, 15, fileName));
                    //frmprint frprint = new frmprint();
                    //frprint.crreportviewer.ReportSource = CrReport;
                    //progressBar1.Value += dt.Rows.Count;
                    //progressBar1.Refresh();
                    //frprint.FileName = fileName;
                    //frprint.ShowDialog();
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }
        public void CaneCentreWiseReceipts()
        {
            Cursor.Current = Cursors.WaitCursor;
            StringBuilder strb = new StringBuilder();
            try
            {
                string Hed = new DataWork().gettextdata("Select UnitName from Unit");
                strb.Append("SELECT tt_center,c_name,c_soc_cd,SO_NAME,tt_trans,TR_NAME,tt_gate_pass_no,tt_date,tt_truckno,tt_chalanNo,tt_grossWeight,tt_tareWeight,tt_joonaWeight,ToWeight=(Select Sum(tt_netWeight) from View_CentreReceipts  where CONVERT (nvarchar,tt_date,111)<='" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "' and c_soc_cd=e.c_soc_cd and tt_center=e.tt_center),'DateFromTo'='" + dtpDate.Text + "'+'-To-'+'" + dtpToDate.Text + "','Header'='" + Hed + "',tt_netWeight from View_CentreReceipts e where c_soc_cd between  " + txtSocietyFrom.Text.Trim() + " and " + txtSocietyTo.Text.Trim() + " and tt_center between " + txtCenterFrom.Text.Trim() + " and " + txtCenterTo.Text.Trim() + " and CONVERT (nvarchar,tt_date,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.ToString("dd") + "' order by tt_chalanNo");
                DataTable dt = new DataWork().getdataset(strb.ToString()).Tables[0];
                progressBar1.Value = 0;
                progressBar1.Maximum = dt.Rows.Count;
                if(dt.Rows.Count>0)
                {
                    string fileName="CentreWiseReceipts.txt";
                    //CaneDevelopment.Report.cr_Report.CrptCentreWiseCaneReceipts CrReport = new CaneDevelopment.Report.cr_Report.CrptCentreWiseCaneReceipts();
                    //CrReport.SetDataSource(dt);
                    //CrReport.Export(ReportSettings.SetReportRowCol(70, 15, fileName));
                    //frmprint frprint = new frmprint();
                    //frprint.crreportviewer.ReportSource = CrReport;
                    //progressBar1.Value += dt.Rows.Count;
                    //progressBar1.Refresh();
                    //frprint.FileName = fileName;
                    //frprint.ShowDialog();
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    MessageBox.Show("Data Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public void AtGate()
        {
            Cursor.Current = Cursors.WaitCursor;
            StringBuilder strb1 = new StringBuilder();
            string Gate = new DataWork().gettextdata("Select S_SGT_Cd from Season ");
            string Hed = new DataWork().gettextdata("Select UnitName from Unit");
            strb1.Append("Select CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate,M_CENTRE ,c_name,M_SOC,SO_NAME,ondatewgt=sum (case when CONVERT (nvarchar,M_DATE,111)='" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.Day + "'  then M_FinalWt else 0 end ),todatewgt=sum (case when CONVERT (nvarchar,M_DATE,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.Day + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.Day + "'   then M_FinalWt else 0 end )  from MILL_PUR join Centre on c_code=M_CENTRE join Society on SO_CODE=M_SOC where  CONVERT (nvarchar,M_DATE,111) between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.Day + "' and '" + dtpToDate.Value.Year + "/" + dtpToDate.Value.ToString("MM") + "/" + dtpToDate.Value.Day + "' and  M_SOC between " + txtSocietyFrom.Text.Trim() + " and " + txtSocietyTo.Text.Trim() + " and M_CENTRE between " + txtCenterFrom.Text.Trim() + " and " + txtCenterTo.Text.Trim() + " and M_CENTRE!="+Gate+"  group by M_SOC,SO_NAME,M_CENTRE,c_name order by M_SOC");
            DataTable dt = new DataWork().getdataset(strb1.ToString()).Tables[0];
            StringBuilder strb = new StringBuilder();
            Int32 row = 0; Int32 pageNo = 0; decimal GTWtOnDate = 0; decimal GTWtToDate = 0; decimal WtOnDateSoc = 0; decimal WtToDateSoc = 0; string Soc = "";
            progressBar1.Value = 0;
            progressBar1.Maximum = dt.Rows.Count;
            for (int a = 0; a < dt.Rows.Count; a++)
            {
                if (a > 0)
                {
                    if (row == 69)
                    {
                        row = 0;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                        strb.Append("\f\r\n");
                    }
                    if (Soc != dt.Rows[a]["M_SOC"].ToString())
                    {
                        strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                        strb.Append("=======================================================================================================");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                        strb.Append("***Society Totals***                                    " + Value(WtOnDateSoc.ToString()).PadLeft(18) + "        " + Value(WtToDateSoc.ToString()).PadLeft(18) + "   ");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                        strb.Append("=======================================================================================================");
                        WtOnDateSoc = 0;
                        WtToDateSoc = 0;
                    }
                }
                if (row == 0)
                {
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    pageNo++;
                    strb.Append("                     " + Hed + "         ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("                                      CENTRE AT GATE SUMMARY         ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("Print Date  :" + dt.Rows[a]["CurDate"].ToString().PadRight(10) + "    From : " + dtpDate.Text.PadRight(10) + " -To- " + dtpToDate.Text.PadRight(10) + "                     Page No.:" + pageNo + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("=======================================================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("Centre Code & Name                                             Period Qty.              To Date Qty.   ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("=======================================================================================================");
                }
                if (Soc != dt.Rows[a]["M_SOC"].ToString())
                {
                    strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                    strb.Append("Society : " + dt.Rows[a]["M_SOC"].ToString() + " " + dt.Rows[a]["SO_NAME"].ToString() + "");
                    Soc = dt.Rows[a]["M_SOC"].ToString();
                }
                //row++;
                strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
                strb.Append("" + dt.Rows[a]["M_CENTRE"].ToString().PadLeft(5) + " " + (dt.Rows[a]["c_name"].ToString().Length > 48 ? dt.Rows[a]["c_name"].ToString().Substring(0, 48).PadRight(48) : dt.Rows[a]["c_name"].ToString().PadRight(48)) + "  " + Value(dt.Rows[a]["ondatewgt"].ToString()).PadLeft(18) + "        " + Value(dt.Rows[a]["todatewgt"].ToString()).PadLeft(18) + "   ");
                WtOnDateSoc += Convert.ToDecimal(dt.Rows[a]["ondatewgt"].ToString());
                WtToDateSoc += Convert.ToDecimal(dt.Rows[a]["todatewgt"].ToString());
                GTWtOnDate += Convert.ToDecimal(dt.Rows[a]["ondatewgt"].ToString());
                GTWtToDate += Convert.ToDecimal(dt.Rows[a]["todatewgt"].ToString());
                progressBar1.Value += 1;
                progressBar1.Refresh();
            }
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("=======================================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("***Society Totals***                                    " + Value(WtOnDateSoc.ToString()).PadLeft(18) + "        " + Value(WtToDateSoc.ToString()).PadLeft(18) + "   ");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("=======================================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("=======================================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("  ***GRAND TOTAL***                                     " + Value(GTWtOnDate.ToString()).PadLeft(18) + "        " + Value(GTWtToDate.ToString()).PadLeft(18) + "   ");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            strb.Append("=======================================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf); row++;
            if (dt.Rows.Count > 0)
            {
                FileStream fs2 = new FileStream("ATGATESUMMARY.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                fs2.SetLength(0);
                StreamWriter sr2 = new StreamWriter(fs2);
                sr2.Write(strb);
                sr2.Close();
                fs2.Close();
                frmTextReport frm = new frmTextReport("ATGATESUMMARY.txt", strb.ToString());
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("Date Not Found");
            }
            Cursor.Current = Cursors.Default;
        }
        private void txtSocietyFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtSocietyFrom.Text.Trim(), out a);
            if (a > 0)
                txtSocietyTo.Text = txtSocietyFrom.Text;

            if (txtSocietyFrom.Text.Trim().Length == 0)
                txtSocietyFrom.Text = "0";
        }

        private void txtSocietyTo_Leave(object sender, EventArgs e)
        {
            if (txtSocietyTo.Text.Trim().Length == 0)
                txtSocietyTo.Text = "99";
        }

        private void txtCenterFrom_Leave(object sender, EventArgs e)
        {
            int a = 0;
            int.TryParse(txtCenterFrom.Text.Trim(), out a);
            if (a > 0)
                txtCenterTo.Text = txtCenterFrom.Text;

            if (txtCenterFrom.Text.Trim().Length == 0)
                txtCenterFrom.Text = "0";
        }

        private void txtCenterTo_Leave(object sender, EventArgs e)
        {
            if (txtCenterTo.Text.Trim().Length == 0)
                txtCenterTo.Text = "999";
        }

        private void rbtnCentreWise_CheckedChanged(object sender, EventArgs e)
        {

        }


    }
}
