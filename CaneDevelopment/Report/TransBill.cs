using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.Classes;

namespace CaneDevelopment.Activities
{
    public partial class TransBill : SForm
    {
        public TransBill()
        {
            InitializeComponent();
        }

        private void TransBill_Load(object sender, EventArgs e)
        {
            san_form1.start();
            
            txtTransFrom.TextAlign = HorizontalAlignment.Left;
            TxtTransTo.TextAlign = HorizontalAlignment.Left;
            txtCentreFrom.TextAlign = HorizontalAlignment.Left;
            txtCentreTo.TextAlign = HorizontalAlignment.Left;
        }
        VibrantLib.Classes.Activity.TransBill objTransBill = new VibrantLib.Classes.Activity.TransBill();
        private void btnSave_Click(object sender, EventArgs e)
        {
           try{
               this.Cursor = Cursors.WaitCursor;
            DateTime dtfrom = dtpDateFrom.Value;
            DateTime dtTo = dtpDateTo.Value;
            DataTable dt = objTransBill.getTransporter(txtTransFrom.Text.Trim(), TxtTransTo.Text.Trim(), txtCentreFrom.Text.Trim(), txtCentreTo.Text.Trim(), dtfrom, dtTo);
            bool isData = false;
            decimal GrantTotalWt = 0, GrantTotalAmt = 0;
            int CountRow = 0;
            int Counter = 0;
            if (dt != null && dt.Rows.Count > 0)
            {
                CountRow = dt.Rows.Count;
                int finalLine = 0;
                string Header = objTransBill.getHeader();
                StringBuilder strb = new StringBuilder();
                
                int PageNo = 0;
                foreach (DataRow dr in dt.Rows)
                {
                    decimal Deduction; decimal TotalBill;
                    string TotalDeductionData = objTransBill.getTotalDeduction(dr["TR_CODE"].ToString(), dtfrom, dtTo);
                    decimal.TryParse(TotalDeductionData, out Deduction);
                    string TotalBillData = objTransBill.getTotalBill(dr["TR_CODE"].ToString(), dtfrom, dtTo, txtCentreFrom.Text.Trim(), txtCentreTo.Text.Trim());
                    decimal.TryParse(TotalBillData, out TotalBill);
                    decimal Rem = TotalBill - Deduction;
                    Counter++;
                    if (Rem > 0)
                    {
                        PageNo++;
                        isData = true;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("     "+Header.ToUpper());
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(("     Transporter Bill Period : ").ToUpper() + dtfrom.ToString("dd/MM/yyyy") + " To " + dtTo.ToString("dd/MM/yyyy"));
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("     Run Date: " + Constr.getDateTime().ToString("dd/MM/yyyy").PadRight(43) + " Page: " + PageNo);
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("Code & Name : " + dr["TR_CODE"].ToString().Trim() + " " + dr["TR_NAME"].ToString().Trim() + " S/O : " + dr["tr_father"].ToString() + " Phone :" + dr["TR_PHONE"].ToString());
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("======================================================================");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("    Centre                     Qty         Rate          Amt");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("======================================================================");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        DataTable dtCentreWise = objTransBill.getCentreWise(dr["TR_CODE"].ToString(), dtfrom, dtTo, txtCentreFrom.Text.Trim(), txtCentreTo.Text.Trim());
                        decimal netwt=0,SecD=0,DieselDed=0,OtherDed=0;
                        
                        foreach (DataRow drCentre in dtCentreWise.Rows)
                        {
                            decimal wt;
                            decimal.TryParse(drCentre["tt_netWeight"].ToString(),out wt);
                            netwt+=wt;
                            strb.Append(drCentre["c_code"].ToString().PadRight(6) + drCentre["c_name"].ToString().PadRight(20) + drCentre["tt_netWeight"].ToString().PadLeft(10) + drCentre["c_tp_rt"].ToString().PadLeft(10) + drCentre["Amount"].ToString().PadLeft(14));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        }
                        strb.Append("======================================================================");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        GrantTotalWt += netwt;
                        strb.Append("Total".PadRight(26) + netwt.ToString().PadLeft(10) + TotalBill.ToString().PadLeft(24));
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("======================================================================");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        
                        if (Deduction > 0)
                        {
                            strb.Append("Deduction....");
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            DataTable dtDeduction = objTransBill.getDeductionDeatils(dr["TR_CODE"].ToString(), dtfrom, dtTo);
                            bool isDiesel = false;                           
                            bool isOtherDeduction = false;
                            foreach (DataRow drDeduction in dtDeduction.Rows)
                            {
                                strb.Append("".PadRight(20) + drDeduction["DT_Name"].ToString().PadRight(26) + drDeduction["Amount"].ToString().PadLeft(14));
                                strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                                if (drDeduction["DT_Name"].ToString().Trim().ToLower() == "diesel")
                                {
                                     isDiesel = true;
                                     decimal d;
                                     decimal.TryParse(drDeduction["Amount"].ToString(),out d);
                                     DieselDed+=d;
                                }
                                
                                else if (drDeduction["DT_Name"].ToString().Trim().ToLower() == "Other Deduction")
                                {
                                    isOtherDeduction = true;
                                     decimal d;
                                     decimal.TryParse(drDeduction["Amount"].ToString(),out d);
                                     OtherDed+=d;
                                }
                            }
                            if (!isDiesel)
                            {
                                strb.Append("".PadRight(20) + "Diesel".PadRight(26) + "0.00".ToString().PadLeft(14));
                                strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            }
                            decimal sec;
                            string SEC = objTransBill.getSecPercent();
                            decimal.TryParse(SEC, out sec);
                            decimal fsec = (TotalBill * sec) / 100;
                            fsec = Math.Round(fsec, 2);
                            string Percent = sec.ToString() + " %";
                            SecD = fsec;
                            strb.Append("".PadRight(20) + ("Security Deduction " + Percent).PadRight(26) + fsec.ToString().PadLeft(14));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            Deduction += fsec;
                            if (!isOtherDeduction)
                            {
                                strb.Append("".PadRight(20) + "Other Deduction".PadRight(26) + "0.00".ToString().PadLeft(14));
                                strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            }
                            
                            strb.Append("Total Deduction".PadRight(46) + Deduction.ToString().PadLeft(14));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                           
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            if (cbFinal.Checked)
                            {
                                bool Update = objTransBill.RecoverDeduction(dr["TR_CODE"].ToString(), dtfrom, dtTo);
                            }
                        }
                        else
                        {
                            strb.Append("Deduction....");
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            strb.Append("".PadRight(20) + "Diesel".PadRight(26) + "0.00".ToString().PadLeft(14));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;

                            decimal sec;
                            string SEC = objTransBill.getSecPercent();
                            decimal.TryParse(SEC, out sec);
                            decimal fsec = (TotalBill * sec) / 100;
                            fsec = Math.Round(fsec, 2);
                            string Percent = sec.ToString() + " %";
                            strb.Append("".PadRight(20) + ("Security Deduction " + Percent).PadRight(26) + fsec.ToString().PadLeft(14));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            Deduction += fsec;
                            SecD=fsec;
                            strb.Append("".PadRight(20) + "Other Deduction".PadRight(26) + "0.00".ToString().PadLeft(14));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;

                            strb.Append("Total Deduction".PadRight(46) + Deduction.ToString().PadLeft(14));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        }
                        strb.Append("----------------------------------------------------------------------");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        Rem = TotalBill - Deduction;
                        strb.Append("Net Pay".PadRight(46) + Rem.ToString().PadLeft(14));
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("----------------------------------------------------------------------");
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        decimal Amount = Math.Round(Rem);
                        GrantTotalAmt += Amount;
                        string dis = Amount.ToString() + ".00";
                        strb.Append("Round off Amount".PadRight(46) + dis.PadLeft(14));
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        if (Counter == CountRow)
                        {
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            strb.Append("======================================================================");
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            string GAMount = GrantTotalAmt + ".00";
                            strb.Append("Grant Total".PadRight(26) + GrantTotalWt.ToString().PadLeft(10) + GAMount.ToString().PadLeft(24));
                            strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                            strb.Append("======================================================================");

                        }
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;                       
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append(VibrantLib.print.Printtolpt.crlf); finalLine++;
                        strb.Append("CANE ACCOUNTENT     A.E.D.P(P.)      DY.MANAGER(E.D.P)        C.C.O           C.A");
                        

                        int line = 72 - finalLine;
                        for (int i = 1; i <= line; i++)
                        {
                            strb.Append(VibrantLib.print.Printtolpt.crlf);
                        }
                        finalLine = 0;
                        if (cbFinal.Checked)
                        {
                            bool Update = objTransBill.UpdateTransportPayStatus(dr["TR_CODE"].ToString(), dtfrom, dtTo, txtCentreFrom.Text.Trim(), txtCentreTo.Text.Trim());
                        }
                        if (cbFinal.Checked)
                        {
                            
                            bool Update = objTransBill.InsertTransBill(dtfrom, dtTo, dr["TR_CODE"].ToString(), netwt, SecD, DieselDed, OtherDed, TotalBill, Rem,Amount);
                        }

                    }

                }
                if (isData)
                {

                    FileStream fs2 = new FileStream("TransBill.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    fs2.SetLength(0);
                    StreamWriter sr2 = new StreamWriter(fs2);
                    sr2.Write(strb);
                    sr2.Close();
                    fs2.Close();
                    frmTextReport frm = new frmTextReport("TransBill.txt", strb.ToString());
                    frm.ShowDialog();
                }
            }
            if (dt == null || dt.Rows.Count == 0 || (!isData))
            {
                this.Cursor = Cursors.Default;
                MessageBox.Show("Data not Found");
            }
            this.Cursor = Cursors.Default;
        }
           catch (Exception ex) { }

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

        private void txtCentreTo_Click(object sender, EventArgs e)
        {
            TextBox t = (TextBox)sender;
            t.SelectAll();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void TransBill_FormClosed(object sender, FormClosedEventArgs e)
        {
            
        }




    }
}
