using CaneDevelopment.Reports;
using sql_san;
using System;
using System.Data;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.Classes;

namespace CaneDevelopment.Activities
{
    public partial class TransBillProcess : SForm
    {
        VibrantLib.Classes.Activity.TransBillProcess objTransBillProcess = new VibrantLib.Classes.Activity.TransBillProcess();
        public TransBillProcess()
        {
            InitializeComponent();
        }

        private void TransBillProcess_Load(object sender, EventArgs e)
        {
            san_form1.start();
            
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

        private void mtbDateFrom_Leave(object sender, EventArgs e)
        {
           try{
               DateTime dt = new DateTime();
            if (mtbDateFrom.Text != "  /  /" && mtbDateFrom.Text != "  -  -")
            {
                if (!DateTime.TryParseExact(mtbDateFrom.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out dt))
                {
                    MessageBox.Show("Please Enter Valid Date");
                    mtbDateFrom.Focus();
                }
                
            }
           }
           catch (Exception ex) {}

        }  

        private void mtbDateTo_Leave(object sender, EventArgs e)
        {
           try{
               DateTime dt = new DateTime();
            if (mtbDateTo.Text != "  /  /" && mtbDateTo.Text != "  -  -")
            {
                if (!DateTime.TryParseExact(mtbDateTo.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out dt))
                {
                    MessageBox.Show("Please Enter Valid Date");
                    mtbDateTo.Focus();
                }
            }
           }
           catch (Exception ex) {  }

        }  

        private void btnSave_Click(object sender, EventArgs e)
        {
            
          try{
              if (validate())
            {
                this.Cursor = Cursors.WaitCursor;
                DateTime dtfrom=new DateTime();
                DateTime.TryParseExact(mtbDateFrom.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out dtfrom);
                DateTime dtTo=new DateTime();
                DateTime.TryParseExact(mtbDateTo.Text, "dd/MM/yyyy", null, DateTimeStyles.None, out dtTo);
                //DataTable dtData = objTransBillProcess.getData(txtTransFrom.Text.Trim(), TxtTransTo.Text.Trim(),txtCentreFrom.Text.Trim(),txtCentreTo.Text.Trim(),dtfrom,dtTo);
                //if (dtData != null && dtData.Rows.Count > 0)
                //{
                //    string ChalaNo = "";
                //    foreach (DataRow Row in dtData.Rows)
                //    {
                //        ChalaNo += Row[0].ToString() + ",";
                //    }
                //    if (ChalaNo.Length > 0)
                //    {
                //        ChalaNo = ChalaNo.Substring(0, ChalaNo.Length - 1);
                //    }
                //    string output = objTransBillProcess.saveTransBill(dtData,ChalaNo);
                    
                //    if (output == "1")
                //    {
                //        GenrateSummary(dtData);                        
                //    }
                //    else
                //    {
                //        this.Cursor = Cursors.Default;
                //        MessageBox.Show("Error!!!!");
                //    }
                
                //}
                //else
                //{
                //    this.Cursor = Cursors.Default;
                //    MessageBox.Show("Data Not Found");                    
                //}
                #region Crystal Data
                DataTable dtData = objTransBillProcess.getReportData(txtTransFrom.Text.Trim(), TxtTransTo.Text.Trim(), txtCentreFrom.Text.Trim(), txtCentreTo.Text.Trim(), dtfrom, dtTo);              
                if (dtData != null && dtData.Rows.Count > 0)
                {
                    string FileName = "TransBillReport.txt";
                    //CaneDevelopment.cr_reports.Cr_TransportBill CrTransportBill = new cr_reports.Cr_TransportBill();                                 
                    //ReportSettings.ReportOpenExport(FileName, CrTransportBill, dtData);

                }
                #endregion

            }
          }
          catch (Exception ex) { MessageBox.Show(ex.Message); }

        }  

        int finalLine = 0;
        private void GenrateSummary(DataTable dtData)
        {
           try{
               string AllChalan = getAllChalan(dtData);
            if (AllChalan.Length > 0)
            {
                DataTable dtSummary = objTransBillProcess.getSummary(AllChalan);
                if (dtSummary != null && dtSummary.Rows.Count > 0)
                {
                    finalLine = 0;
                    StringBuilder strb = new StringBuilder();
                    strb.Append("    " + objTransBillProcess.get_text_data("Select top 1 UnitName from Unit") + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                    strb.Append("              Date period : " + mtbDateFrom.Text.ToString() + " To " + mtbDateTo.Text.ToString());
                    strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                    strb.Append("Transporter Wise  Summary    Printing  Date : " + Constr.getDateTime().ToString("dd/MM/yyyy hh:mm:ss tt") + " Page: 1");
                    strb = AddHeader(strb);
                    decimal TWgt = 0, TAmt = 0;
                    int Counter = 0, TChalan = 0;
                    foreach (DataRow dr in dtSummary.Rows)
                    {
                        if (finalLine > 50 && (finalLine % 72) == 0)
                        {
                            strb = AddHeader(strb);
                        }
                        int Chalan;
                        decimal Wgt, Amt;
                        string TarnsCode = dr["TP_TRANS_CD"].ToString(), TranseName = dr["TR_NAME"].ToString();
                        int.TryParse(dr["Chalan"].ToString(), out Chalan);
                        decimal.TryParse(dr["Wgt"].ToString(), out Wgt);
                        decimal.TryParse(dr["Amt"].ToString(), out Amt);
                        TWgt += Wgt;
                        TAmt += Amt;
                        TChalan += Chalan;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        Counter++;
                        strb.Append(Counter.ToString().PadRight(5) + "   " + TarnsCode.PadRight(6) + "      " + TranseName.PadRight(16) + " " + Chalan.ToString().PadRight(10) + "      " + Wgt.ToString().PadLeft(8) + "        " + Amt.ToString().PadLeft(8));
                    }
                    int remline = (finalLine % 72);
                    if (remline < 3)
                    {
                        for (int i = 1; i <= remline; i++)
                        {
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        }
                    }
                    strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                    strb.Append("=============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                    strb.Append("              ***Grant Total***      " + TChalan.ToString().PadRight(10) + "        " + TWgt.ToString().PadRight(8) + "       " + TAmt.ToString().PadRight(8));
                    strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                    strb.Append("=============================================================================");
                    FileStream fs2 = new FileStream("TransportSummary.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    fs2.SetLength(0);
                    StreamWriter sr2 = new StreamWriter(fs2);
                    sr2.Write(strb);
                    sr2.Close();
                    fs2.Close();
                    this.Cursor = Cursors.Default;
                    MessageBox.Show("Bill Processsed");
                    System.Diagnostics.Process.Start("TransportSummary.txt");
                    finalLine = 0;
                }
                else
                {                    
                    this.Cursor = Cursors.Default;
                }
                
            }
           }
           catch (Exception ex) { }

        }  
        public StringBuilder AddHeader(StringBuilder strb)
        {

            int page = (finalLine / 72) + 1;
            if (page > 1)
            {
                strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                strb.Append("                                                                     Page:" + page);                                
            }
            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
            strb.Append("=============================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
            strb.Append("Sr.No   Tr.Cd       Trans Name       Qty Chalan       Tot.Wgt         Tot.Amt ");
            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
            strb.Append("=============================================================================");

            return strb;
        }

     
        private string getAllChalan(DataTable dtData)
        {
          
              string data = ""; 
            foreach (DataRow dr in dtData.Rows)
            {
                data += dr["tt_chalanNo"].ToString()+",";
            }
            if (data.Length > 0)
            {
                data = data.Substring(0, data.Length - 1);
            }
            return data;

          }
        

        private bool validate()
        {
            errorProvider1.Clear();
            bool isCheck = true;
            if (mtbDateFrom.Text == "  /  /" || mtbDateFrom.Text == "  -  -")
            {
                isCheck = false;
                errorProvider1.SetError(mtbDateFrom, "Plaese Enter Date");
            }
            if (mtbDateTo.Text == "  /  /" || mtbDateTo.Text == "  -  -")
            {
                isCheck = false;
                errorProvider1.SetError(mtbDateTo, "Plaese Enter Date");
            }
            return isCheck;
        }

        private void txtCentreTo_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void mtbDateTo_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void TransBillProcess_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }
    }
}
