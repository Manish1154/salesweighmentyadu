using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CaneDevelopment.Reports.Others_Report
{
    public partial class TransporterReport : SForm
    {
        public TransporterReport()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Season season = new VibrantLib.Classes.Season();
        VibrantLib.Classes.Weighment.WeighmentReport weighmentRep = new VibrantLib.Classes.Weighment.WeighmentReport();
        private void TransporterReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtTransFrom.TextAlign = HorizontalAlignment.Left;
            TxtTransTo.TextAlign = HorizontalAlignment.Left;
            txtCentreFrom.TextAlign = HorizontalAlignment.Left;
            txtCentreTo.TextAlign = HorizontalAlignment.Left;
            rbDeatils.Checked = true;
        }

        private void txtCentreFrom_Leave(object sender, EventArgs e)
        {
            int value;
            int.TryParse(txtCentreFrom.Text.Trim(), out value);
            if (txtCentreFrom.Text == "")
            {
                txtCentreFrom.Text = "0";
            }
            else if (value > 0)
            {
                txtCentreTo.Text = value.ToString();
            }
            else
            {
                txtCentreTo.Text = "9999";
            }
        }

        private void TxtTransTo_Leave(object sender, EventArgs e)
        {
            if (TxtTransTo.Text == "")
            {
                TxtTransTo.Text = "9999";
            }
        }

        private void txtTransFrom_Leave(object sender, EventArgs e)
        {
            int value;
            int.TryParse(txtTransFrom.Text.Trim(), out value);
            if (txtTransFrom.Text == "")
            {
                txtTransFrom.Text = "0";
            }
            else if (value > 0)
            {
                TxtTransTo.Text = value.ToString();
            }
            else
            {
                TxtTransTo.Text = "9999";
            }
        }

        private void txtCentreTo_Leave(object sender, EventArgs e)
        {
            if (txtCentreTo.Text == "")
            {
                txtCentreTo.Text = "9999";
            }
        }

        private void txtTransFrom_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (rbTransWiseSummary.Checked || rbtnCentreWiseSumm.Checked)
            {
                Cursor.Current = Cursors.WaitCursor;
               // StringBuilder strb = new StringBuilder();
                try
                {
                    string Hed = season.GetUnitName();
                    //string query = "";
                    //query = "Select  TR_CODE,TR_NAME,tr_father,c_code,c_name,isnull(c_tp_rt,0)c_tp_rt,SUM(tt_netWeight)wt,AMT=(isnull(c_tp_rt,0)*SUM(tt_netWeight)),(Select isnull(SUM(TD_Amount),0) from Deduction where  TD_Is_Trans=1 and CONVERT(date,TD_Date) between '" + dtpDateFrom.Value.Year + "/" + dtpDateFrom.Value.ToString("MM") + "/" + dtpDateFrom.Value.ToString("dd") + "' and '" + dtpDateTo.Value.Year + "/" + dtpDateTo.Value.ToString("MM") + "/" + dtpDateTo.Value.ToString("dd") + "' and TD_Code=TR_CODE)Ded,'DateFromTo'='" + dtpDateFrom.Text + "'+'-To-'+'" + dtpDateTo.Text + "','Header'='" + Hed + "' from TTare join Transporter on TR_CODE=tt_trans join Centre on c_code=tt_center  where   tt_center between " + txtCentreFrom.Text + " and " + txtCentreTo.Text + " and   tt_trans between " + txtTransFrom.Text + " and " + TxtTransTo.Text + "  and CONVERT(nvarchar,tt_date,111) between '" + dtpDateFrom.Value.Year + "/" + dtpDateFrom.Value.ToString("MM") + "/" + dtpDateFrom.Value.ToString("dd") + "' and '" + dtpDateTo.Value.Year + "/" + dtpDateTo.Value.ToString("MM") + "/" + dtpDateTo.Value.ToString("dd") + "'  group by TR_CODE,TR_NAME,tr_father,c_code,c_name,c_tp_rt";

                    //strb.Append(query);
                    DataTable dt = weighmentRep.GetTransportWiseORCentreWise(dtpDateFrom.Value,dtpDateTo.Value,Hed,txtCentreFrom.Text,txtCentreTo.Text,txtTransFrom.Text,TxtTransTo.Text);
                    if (dt.Rows.Count > 0)
                    {
                        if (rbtnCentreWiseSumm.Checked)
                        {
                            //string fileName = "TransCentreWiseSummary.txt";
                            //CaneDevelopment.Report.cr_Report.CrptTransCentreWiseSummary CrReport = new CaneDevelopment.Report.cr_Report.CrptTransCentreWiseSummary();
                            //CrReport.SetDataSource(dt);
                            //CrReport.Export(ReportSettings.SetReportRowCol(70, 15, fileName));
                            //frmprint frprint = new frmprint();
                            //frprint.crreportviewer.ReportSource = CrReport;
                            //frprint.FileName = fileName;
                            //frprint.ShowDialog();
                        }
                        else
                        {
                            //string fileName = "TransportWiseSummary.txt";
                            //CaneDevelopment.Report.cr_Report.CrptTransportSummary CrReport = new CaneDevelopment.Report.cr_Report.CrptTransportSummary();
                            //CrReport.SetDataSource(dt);
                            //CrReport.Export(ReportSettings.SetReportRowCol(70, 15, fileName));
                            //frmprint frprint = new frmprint();
                            //frprint.crreportviewer.ReportSource = CrReport;
                            //frprint.FileName = fileName;
                            //frprint.ShowDialog();
                        }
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
            else
            {
                Cursor.Current = Cursors.WaitCursor;
                StringBuilder strb = new StringBuilder();
                try
                {
                    string Hed = season.GetUnitName();
                    //string query = "";
                    //if (rbDeatils.Checked)
                    //{
                    //    query = "Select tt_truckno,tt_date,tt_netWeight,tt_trans,tr.TR_NAME,tt_center,c.c_name,c.c_tp_rt ,Amt=tt_netWeight*c.c_tp_rt,TT=0,tt_chalanNo,'DateFromTo'='" + dtpDateFrom.Text + "'+'-To-'+'" + dtpDateTo.Text + "','Header'='" + Hed + "' From TTare t Join Transporter tr on tr.TR_CODE=t.tt_trans join Centre c on c.c_code=t.tt_center   where   tt_center between " + txtCentreFrom.Text + " and " + txtCentreTo.Text + " and   tt_trans between " + txtTransFrom.Text + " and " + TxtTransTo.Text + "  and CONVERT(nvarchar,tt_date,111) between '" + dtpDateFrom.Value.Year + "/" + dtpDateFrom.Value.ToString("MM") + "/" + dtpDateFrom.Value.ToString("dd") + "' and '" + dtpDateTo.Value.Year + "/" + dtpDateTo.Value.ToString("MM") + "/" + dtpDateTo.Value.ToString("dd") + "'  order by tt_chalanNo,tt_trans,tr.TR_NAME,tt_center";
                    //}
                    //else if (rbtnTruckNoWiseSummary.Checked)
                    //{
                    //    query = "Select tt_truckno,tt_date,tt_netWeight,tt_trans,tr.TR_NAME,tt_center,c.c_name,c.c_tp_rt ,Amt=tt_netWeight*c.c_tp_rt,TT=1,'DateFromTo'='" + dtpDateFrom.Text + "'+'-To-'+'" + dtpDateTo.Text + "','Header'='" + Hed + "' From TTare t Join Transporter tr on tr.TR_CODE=t.tt_trans join Centre c on c.c_code=t.tt_center   where   tt_center between " + txtCentreFrom.Text + " and " + txtCentreTo.Text + " and   tt_trans between " + txtTransFrom.Text + " and " + TxtTransTo.Text + "  and CONVERT(nvarchar,tt_date,111) between '" + dtpDateFrom.Value.Year + "/" + dtpDateFrom.Value.ToString("MM") + "/" + dtpDateFrom.Value.ToString("dd") + "' and '" + dtpDateTo.Value.Year + "/" + dtpDateTo.Value.ToString("MM") + "/" + dtpDateTo.Value.ToString("dd") + "'  order by tt_trans,tr.TR_NAME,tt_center";
                    //}
                 
                    //strb.Append(query);
                    DataTable dt = weighmentRep.GetTransportDetails(rbtnTruckNoWiseSummary.Checked,rbDeatils.Checked,dtpDateFrom.Value,dtpDateTo.Value,Hed,txtCentreFrom.Text,txtCentreTo.Text,txtTransFrom.Text,TxtTransTo.Text);
                    if (dt.Rows.Count > 0)
                    {
                        string fileName = "TransportDeatils.txt";
                        //CaneDevelopment.Report.cr_Report.CrptTransportDeatils CrReport = new CaneDevelopment.Report.cr_Report.CrptTransportDeatils();
                        //CrReport.SetDataSource(dt);
                        //CrReport.Export(ReportSettings.SetReportRowCol(70, 15, fileName));
                        //frmprint frprint = new frmprint();
                        //frprint.crreportviewer.ReportSource = CrReport;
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
        }
    }
}
