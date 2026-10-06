using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class VarietyChangedform : SForm
    {
        ExceptionalReports ERS = new ExceptionalReports();
        Alignment alig = new Alignment();
        public VarietyChangedform()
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
            //txtweight.Text = VibrantLib.Classes.oracle.OracleDb.get_String("SELECT CON_VALUE FROM WEIGHT_PARAM WHERE CON_ID=261", Constr.constr);
            //cbWtType.SelectedIndex = 0;
            //rblabnormal.Checked = true;
            //txtweight.Enabled = false;
        }
        public string VarietyChangedReportLToU_Head(int pageNo,DateTime dtFrom, DateTime dtTo)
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
            strb.Append("".PadRight(30) + "Variety Changed Report Lower To Upper ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("=====================================================================================================================================================");
            strb.Append("\r\n");
            strb.Append(" Sno.   VillCode  GrCode/Name             CCode/Name                 PurchyNo   IOndentNo  Variety        Date  Count   Qty  IssuedCateg  WeightCateg");
            strb.Append("\r\n");
            strb.Append("=====================================================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }
        public string VarietyChangedReportUToL_Head(int pageNo, DateTime dtFrom, DateTime dtTo)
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
            strb.Append("".PadRight(30) + "Variety Changed Report Upper To Lower ");
            strb.Append("\r\n");
            strb.Append("".PadRight(50) + "Season :" + SEASON + "");
            strb.Append("\r\n");
            strb.Append("FROM DATE  :" + alig.PutLeft(dtFrom.ToString("dd/MM/yyyy"), ' ', 10) + "    TO DATE " + alig.PutLeft(dtTo.ToString("dd/MM/yyyy"), ' ', 10) + "  " + "TIME :" + Time + "");
            strb.Append("\r\n");
            pageNo++;
            strb.Append("DATE       :" + DATE1 + "".PadRight(70) + "Page No.:" + pageNo.ToString() + "");
            strb.Append("\r\n");
            strb.Append("=====================================================================================================================================================");
            strb.Append("\r\n");
            strb.Append(" Sno.   VillCode  GrCode/Name             CCode/Name                 PurchyNo   IOndentNo  Variety        Date  Count   Qty  IssuedCateg  WeightCateg");
            strb.Append("\r\n");
            strb.Append("=====================================================================================================================================================");
            strb.Append("\r\n");
            return strb.ToString();
        }
        private void btnProcess_Click(object sender, EventArgs e)
        {
            int rpttype;
            if (rbtLtoU.Checked)
            {
                rpttype = 1;
            }
            else
            {
                rpttype = 2;
            }
            processReport(dtpfromDDate.Value, dtpToDDate.Value, rpttype, true);
        }
        public int processReport(DateTime dtFrom, DateTime dtTo,int rpttype ,bool IsForm)
        {
            int ReportStatus = 0;
            int i=0;
            if (rpttype == 1)//)
            {

                DataTable Set = ERS.VarietyChangedReport(dtFrom, dtTo);
                if (Set != null && Set.Rows.Count > 0)
                {
                    StringBuilder strb = new StringBuilder();
                    Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                    //decimal TotalGross = 0, TotalTare = 0;
                    // Call REport column Header
                    strb.Append(VarietyChangedReportLToU_Head(pageNo, dtFrom, dtTo));
                    // End Report column Header
                    for (int a = 0; a < Set.Rows.Count; a++)
                    {
                        string VillCode = alig.PutLeft(Set.Rows[a]["M_VILL"].ToString().Trim(), ' ', 6);
                        string GRCode = alig.PutLeft(Set.Rows[a]["M_GROW"].ToString().Trim(), ' ', 6);
                        string GRName = alig.PutRight(Set.Rows[a]["G_Name"].ToString().Trim(), ' ', 15);
                        string CentreCode = alig.PutLeft(Set.Rows[a]["C_Code"].ToString().Trim(), ' ', 6);
                        string CentreName = alig.PutRight(Set.Rows[a]["C_Name"].ToString().Trim(), ' ', 15);
                        string PurchyNo = alig.PutLeft(Set.Rows[a]["M_NUMBER"].ToString().Trim(), ' ', 12);
                        string IndentNo = alig.PutLeft(Set.Rows[a]["M_IND_NO"].ToString().Trim(), ' ', 10);
                        string Variety = alig.PutLeft(Set.Rows[a]["M_VAR"].ToString().Trim(), ' ', 4);
                        DateTime Date = DateTime.Parse(Set.Rows[a]["M_Date"].ToString());
                        string Count = alig.PutLeft(Set.Rows[a]["COUNT"].ToString().Trim(), ' ', 3);
                        string Qty = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["qty"].ToString()).ToString("0.00").Trim(), ' ', 5);
                        string IssuedCateg = alig.PutRight(Set.Rows[a]["ISCATEG"].ToString().Trim(), ' ', 7);
                        string WeightCateg = alig.PutRight(Set.Rows[a]["MCATEG"].ToString().Trim(), ' ', 7);
                        string IsCateg = alig.PutRight(Set.Rows[a]["Iscat"].ToString().Trim(), ' ', 7);
                        string WCateg = alig.PutRight(Set.Rows[a]["Mcat"].ToString().Trim(), ' ', 7);
                        int IssCateg;
                        int MCateg;
                        int.TryParse(IsCateg.Trim(), out IssCateg);
                        int.TryParse(WCateg.Trim(), out MCateg);
                        if (IssCateg > MCateg)
                        {
                            i = 1;
                            srno++; row += 2;
                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "     " + VillCode + "  " + GRCode + " " + GRName + " " + CentreCode + " " + CentreName + "  " + PurchyNo + "  " + IndentNo + "     " + Variety + "  " + Date.ToString("dd/MM/yyyy") + "    " + Count + " " + Qty + "  " + IssuedCateg + "      " + WeightCateg);
                            strb.Append("\r\n");
                        }
                        if (row > 50)
                        {
                            row = 0;
                            pageNo++;
                            // Call REport column Header
                            strb.Append(VarietyChangedReportLToU_Head(pageNo, dtFrom, dtTo));
                            // End Report column Header
                        }
                    }
                    if (Set.Rows.Count > 0 && i==1)
                    {
                        try
                        {
                            FileStream fs = new FileStream("Variety Changed Report Lower To Upper.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(strb);
                            sw.Close();
                            fs.Close();
                            if (IsForm)
                            {
                                frmTextReport frm = new frmTextReport("Variety Changed Report Lower To Upper", strb.ToString());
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
            }
            else if (rpttype == 2) //rbtUtoL.Checked)
            {

                DataTable Set = ERS.VarietyChangedReport(dtFrom, dtTo);
                if (Set != null && Set.Rows.Count > 0)
                {
                    StringBuilder strb = new StringBuilder();
                    Int32 pageNo = 0; Int32 row = 0; Int32 srno = 0;
                    //decimal TotalGross = 0, TotalTare = 0;
                    // Call REport column Header
                    strb.Append(VarietyChangedReportUToL_Head(pageNo, dtFrom, dtTo));
                    // End Report column Header
                    for (int a = 0; a < Set.Rows.Count; a++)
                    {
                        string VillCode = alig.PutLeft(Set.Rows[a]["M_VILL"].ToString().Trim(), ' ', 6);
                        string GRCode = alig.PutLeft(Set.Rows[a]["M_GROW"].ToString().Trim(), ' ', 6);
                        string GRName = alig.PutRight(Set.Rows[a]["G_Name"].ToString().Trim(), ' ', 15);
                        string CentreCode = alig.PutLeft(Set.Rows[a]["C_Code"].ToString().Trim(), ' ', 6);
                        string CentreName = alig.PutRight(Set.Rows[a]["C_Name"].ToString().Trim(), ' ', 15);
                        string PurchyNo = alig.PutLeft(Set.Rows[a]["M_NUMBER"].ToString().Trim(), ' ', 12);
                        string IndentNo = alig.PutLeft(Set.Rows[a]["M_IND_NO"].ToString().Trim(), ' ', 10);
                        string Variety = alig.PutLeft(Set.Rows[a]["M_VAR"].ToString().Trim(), ' ', 4);
                        DateTime Date = DateTime.Parse(Set.Rows[a]["M_Date"].ToString());
                        string Count = alig.PutLeft(Set.Rows[a]["COUNT"].ToString().Trim(), ' ', 3);
                        string Qty = alig.PutLeft(Convert.ToDecimal(Set.Rows[a]["qty"].ToString()).ToString("0.00").Trim(), ' ', 5);
                        string IssuedCateg = alig.PutRight(Set.Rows[a]["ISCATEG"].ToString().Trim(), ' ', 7);
                        string WeightCateg = alig.PutRight(Set.Rows[a]["MCATEG"].ToString().Trim(), ' ', 7);
                        string IsCateg = alig.PutRight(Set.Rows[a]["Iscat"].ToString().Trim(), ' ', 7);
                        string WCateg = alig.PutRight(Set.Rows[a]["Mcat"].ToString().Trim(), ' ', 7);
                        int IssCateg;
                        int MCateg;
                        int.TryParse(IsCateg.Trim(), out IssCateg);
                        int.TryParse(WCateg.Trim(), out MCateg);
                        if (IssCateg < MCateg)
                        {
                            i = 1;
                            srno++; row += 2;
                            strb.Append(alig.PutLeft(srno.ToString(), ' ', 5) + "     " + VillCode + "  " + GRCode + " " + GRName + " " + CentreCode + " " + CentreName + "  " + PurchyNo + "  " + IndentNo + "     " + Variety + "  " + Date.ToString("dd/MM/yyyy") + "    " + Count + " " + Qty + "  " + IssuedCateg + "      " + WeightCateg);
                            strb.Append("\r\n");
                        }
                        if (row > 50)
                        {
                            row = 0;
                            pageNo++;
                            // Call REport column Header
                            strb.Append(VarietyChangedReportUToL_Head(pageNo, dtFrom, dtTo));
                            // End Report column Header
                        }
                    }
                    if (Set.Rows.Count > 0 && i==1)
                    {
                        try
                        {
                            FileStream fs = new FileStream("Variety Changed Report Upper To Lower.txt ", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(strb);
                            sw.Close();
                            fs.Close();
                            if (IsForm)
                            {
                                frmTextReport frm = new frmTextReport("Variety Changed Report Upper To Lower ", strb.ToString());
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
            }
                if(i==0)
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

