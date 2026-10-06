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

namespace CaneDevelopment.Weighments.Report
{
    public partial class frmDailyCrushingReoprt : SForm
    {
        public frmDailyCrushingReoprt()
        {
            InitializeComponent();
        }

        private void FRMGROSSTOTAREDIFF_Load(object sender, EventArgs e)
        {
            san_form1.start();
            cmbShift.SelectedIndex = 2;
        }

        public decimal TruncateDecimal(decimal value, int precision)
        {
            decimal step = (decimal)Math.Pow(10, precision);
            int tmp = (int)Math.Truncate(step * value);
            return tmp / step;
        }

        public string Value(string a)
        {
            string b = "";
            if (a.Contains('.'))
            {
                b = a.Substring(0, a.IndexOf('.'));
                if (a.Substring(a.IndexOf('.')).Length>2)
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            DataTable Set=new DataWork().getdataset("Select  CONVERT(char(11),S_SeasonStartDate, 120) as CropDate,S_SGT_Cd from Season").Tables[0];
            string GateCode = Set.Rows[0]["S_SGT_Cd"].ToString();
            string CropDate = Set.Rows[0]["CropDate"].ToString();
            StringBuilder strb1 = new StringBuilder();
            StringBuilder strb2 = new StringBuilder();
            strb2.Append("SELECT   dbo.TTare.tt_CaneCateg, dbo.Cane_type.Name, SUM(dbo.TTare.tt_netWeight) AS NetWt, dbo.TTare.tt_Shift,Count(dbo.TTare.tt_date) as VNo ,CONVERT(char(10), dbo.TTare.tt_date, 111) AS Date FROM  dbo.TTare INNER JOIN dbo.Cane_type ON dbo.TTare.tt_CaneCateg = dbo.Cane_type.Code where CONVERT(char(10), dbo.TTare.tt_date, 111)  <= '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "'   ");
            //if (cmbShift.Text.ToUpper() == "A")
            //{
            //    strb2.Append(" and tt_BorderCode=0");
            //}
            //else if (cmbShift.Text.ToUpper() == "B")
            //{
            //    strb2.Append(" and tt_BorderCode>0");
            //}   
            strb2.Append(" GROUP BY dbo.TTare.tt_CaneCateg, dbo.Cane_type.Name, dbo.TTare.tt_Shift, CONVERT(char(10), dbo.TTare.tt_date, 111)");
            DataTable dt1 = new DataWork().getdataset(strb2.ToString()).Tables[0];
            DataTable Hed = new DataWork().getdataset("Select UnitName , CONVERT(char(11),GETDATE(), 103)+CONVERT(char(10),GETDATE() , 8) as CurDate ,CONVERT(nvarchar,GETDATE(), 111) as Season from Unit").Tables[0];
            strb1.Append("select dbo.MILL_PUR.M_CATEG, dbo.Cane_type.Name, CONVERT(char(10), dbo.MILL_PUR.M_DATE, 111) AS M_Date, SUM(dbo.MILL_PUR.M_FinalWt) AS MFinWt,Count(M_MODE) as VNo,M_MODE,md_name FROM  dbo.MILL_PUR INNER JOIN dbo.Cane_type ON dbo.MILL_PUR.M_CATEG = dbo.Cane_type.Code INNER JOIN dbo.Mode ON dbo.MILL_PUR.M_MODE = dbo.Mode.md_code where CONVERT(nvarchar,M_DATE,111)  <= '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE in("+GateCode+",35)  ");
            //if (cmbShift.Text.ToUpper() == "A")
            //{
            //    strb1.Append(" and M_BD_CD=0");
            //}
            //else if (cmbShift.Text.ToUpper() == "B")
            //{
            //    strb1.Append(" and M_BD_CD>0");
            //}   
            strb1.Append(" GROUP BY dbo.MILL_PUR.M_CATEG, dbo.Cane_type.Name,M_MODE,md_name, CONVERT(char(10), dbo.MILL_PUR.M_DATE, 111)");
            DataTable dt = new DataWork().getdataset(strb1.ToString()).Tables[0];
            StringBuilder strb = new StringBuilder();
            Int32 pageNo = 0; decimal GEarlyToDay = 0; decimal GEarlyToDate = 0; int CartCountToDay = 0; int CartCountToDate = 0; decimal CartWtToDay = 0; decimal CartWtToDate = 0; int TrollyCountToDay = 0; int TrollyCountToDate = 0; decimal TrollyWtToDay = 0; decimal TrollyWtToDate = 0; int TrippCountToDay = 0; int TrippCountToDate = 0; decimal TrippWtToDay = 0; decimal TrippWtToDate = 0; int TruckCountToDay = 0; int TruckCountToDate = 0; decimal TruckWtToDay = 0; decimal TruckWtToDate = 0;
            decimal GGenToDay = 0; decimal GGenToDate = 0; decimal GRegToDay = 0; decimal GRegToDate = 0; decimal GBuntToDay = 0; decimal GBuntToDate = 0; decimal GTotToDay = 0; decimal GTotToDate = 0;
            decimal CEarlyToDay = 0; decimal CEarlyToDate = 0; decimal CGenToDay = 0; decimal CGenToDate = 0; decimal CRegToDay = 0; decimal CRegToDate = 0; decimal CBuntToDay = 0; decimal CBuntToDate = 0; decimal CTotToDay = 0; decimal CTotToDate = 0; int CTruckCountToDay = 0; int CTruckCountToDate = 0; decimal CTruckWtToDay = 0; decimal CTruckWtToDate = 0;
            progressBar1.Value = 0;
            progressBar1.Maximum = dt.Rows.Count + dt1.Rows.Count;
            TimeSpan CropDay = Convert.ToDateTime(dtpDate.Value.ToString("yyyy/MM/dd")) - Convert.ToDateTime(CropDate);
            
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            pageNo++;
            strb.Append("           " + Hed.Rows[0]["UnitName"].ToString() + "         ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("                                      DAILY CRUSHING REPORT         ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Print Date  :" + Hed.Rows[0]["CurDate"].ToString().PadRight(10) + "    From " + dtpDate.Text.PadRight(10) + "                      Page No.:" + pageNo + "");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Season      :" + Convert.ToDateTime(CropDate).ToString("yyyy") + " - " + Convert.ToDateTime(CropDate).AddYears(1).ToString("yyyy") + "              Crop Day: " + (CropDay.Days + 1) + "");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("=======================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("PARTICULARS    |       QUANTITY IN QTLS.       |PARTICULARS    |  NUM. VICHALE AVG. ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("               |     TODAY    |     TODATE     |               |  TODAY |  TODATE   ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("=======================================================================================");
            for (int a = 0; a < dt.Rows.Count; a++)
            {
                if (dt.Rows[a]["Name"].ToString().ToUpper() == "EARLY")
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year+ "/"+ dtpDate.Value.ToString("MM")+ "/"+dtpDate.Value.ToString("dd"))
                    {
                        GEarlyToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    GEarlyToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                else if (dt.Rows[a]["Name"].ToString().ToUpper() == "GENERAL")
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        GGenToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    GGenToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                else if (dt.Rows[a]["Name"].ToString().ToUpper() == "REJECTED")
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        GRegToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    GRegToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                else
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        GBuntToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    GBuntToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                {
                    GTotToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                GTotToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                if (dt.Rows[a]["md_name"].ToString().ToUpper().Contains("CART"))
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        CartCountToDay += Convert.ToInt32(dt.Rows[a]["VNo"].ToString()); 
                        CartWtToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    CartCountToDate += Convert.ToInt32(dt.Rows[a]["VNo"].ToString());
                    CartWtToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                else if (dt.Rows[a]["md_name"].ToString().ToUpper().Contains("TRIPLER"))
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        TrippCountToDay += Convert.ToInt32(dt.Rows[a]["VNo"].ToString()); 
                        TrippWtToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    TrippCountToDate += Convert.ToInt32(dt.Rows[a]["VNo"].ToString()); 
                    TrippWtToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                else if (dt.Rows[a]["md_name"].ToString().ToUpper().Contains("TROLLEY"))
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        TrollyCountToDay += Convert.ToInt32(dt.Rows[a]["VNo"].ToString()); 
                        TrollyWtToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    TrollyCountToDate += Convert.ToInt32(dt.Rows[a]["VNo"].ToString()); 
                    TrollyWtToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                else if (dt.Rows[a]["md_name"].ToString().ToUpper().Contains("TRUCK"))
                {
                    if (dt.Rows[a]["M_Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        TruckCountToDay += Convert.ToInt32(dt.Rows[a]["VNo"].ToString()); 
                        TruckWtToDay += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                    }
                    TruckCountToDate += Convert.ToInt32(dt.Rows[a]["VNo"].ToString()); 
                    TruckWtToDate += Convert.ToDecimal(dt.Rows[a]["MFinWt"].ToString());
                }
                progressBar1.Value += 1;
                progressBar1.Refresh();
            }
            for (int a = 0; a < dt1.Rows.Count; a++)
            {
                if (dt1.Rows[a]["Name"].ToString().ToUpper() == "EARLY")
                {
                    if (dt1.Rows[a]["Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        CEarlyToDay += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                    }
                    CEarlyToDate += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                }
                else if (dt1.Rows[a]["Name"].ToString().ToUpper() == "GENERAL")
                {
                    if (dt1.Rows[a]["Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        CGenToDay += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                    }
                    CGenToDate += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                }
                else if (dt1.Rows[a]["Name"].ToString().ToUpper() == "REJECTED")
                {
                    if (dt1.Rows[a]["Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        CRegToDay += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                    }
                    CRegToDate += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                }
                else
                {
                    if (dt1.Rows[a]["Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                    {
                        CBuntToDay += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                    }
                    CBuntToDate += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                }
                if (dt1.Rows[a]["Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                {
                    CTotToDay += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                }
                CTotToDate += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                if (dt1.Rows[a]["Date"].ToString() == dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd"))
                {
                    CTruckCountToDay += Convert.ToInt32(dt1.Rows[a]["VNo"].ToString()) ;
                    CTruckWtToDay += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                }
                CTruckCountToDate += Convert.ToInt32(dt1.Rows[a]["VNo"].ToString()) ;
                CTruckWtToDate += Convert.ToDecimal(dt1.Rows[a]["NetWt"].ToString());
                progressBar1.Value += 1;
                progressBar1.Refresh();
            }
            decimal CartAvgToDay = 0; decimal CartAvgToDate = 0; decimal TrollyAvgToDay = 0; decimal TrollyAvgToDate = 0; decimal TrippAvgToDay = 0; decimal TrippAvgToDate = 0; decimal TruckAvgToDay = 0; decimal TruckAvgToDate = 0; decimal CTruckAvgToDay = 0; decimal CTruckAvgToDate = 0;
            if (CartCountToDay > 0)
            {
                CartAvgToDay = TruncateDecimal((CartWtToDay / CartCountToDay), 2); ;
            }
            if (CartCountToDate > 0)
            {
                CartAvgToDate =TruncateDecimal((CartWtToDate / CartCountToDate),2);
            }
            if (TrollyCountToDay > 0)
            {
                TrollyAvgToDay = TruncateDecimal((TrollyWtToDay / TrollyCountToDay),2);
            }
            if (TrollyCountToDate > 0)
            {
                TrollyAvgToDate = TruncateDecimal((TrollyWtToDate / TrollyCountToDate),2);
            }
            if (TrippCountToDay > 0)
            {
                TrippAvgToDay = TruncateDecimal((TrippWtToDay / TrippCountToDay),2);
            }
            if (TrippCountToDate > 0)
            {
                TrippAvgToDate = TruncateDecimal((TrippWtToDate / TrippCountToDate),2);
            }
            if (TruckCountToDay > 0)
            {
                TruckAvgToDay = TruncateDecimal((TruckWtToDay / TruckCountToDay),2);
            }
            if (TruckCountToDate > 0)
            {
                TruckAvgToDate = TruncateDecimal((TruckWtToDate / TruckCountToDate),2);
            }
            if (CTruckCountToDay > 0)
            {
                CTruckAvgToDay = TruncateDecimal((CTruckWtToDay / CTruckCountToDay),2);
            }
            if (CTruckCountToDate > 0)
            {
                CTruckAvgToDate = TruncateDecimal((CTruckWtToDate / CTruckCountToDate), 2); 
            }
            decimal OpBal = 0;//GTotToDate + CTotToDate - CTotToDay - GTotToDay;
            decimal CloBal = 0;
            decimal GrandToTToDay = CTotToDay + GTotToDay; decimal GrandToTToDate = GTotToDate + CTotToDate;
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Early Gate     " + Value(GEarlyToDay.ToString()).PadLeft(14) + " | " + Value(GEarlyToDate.ToString()).PadLeft(14) + " |No. Of Carts   | " + CartCountToDay.ToString().PadLeft(6) + " | " + CartCountToDate.ToString().PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("General Gate   " + Value(GGenToDay.ToString()).PadLeft(14) + " | " + Value(GGenToDate.ToString()).PadLeft(14) + " |Avg. Weight    | " + Value(CartAvgToDay.ToString()).PadLeft(6) + " | " + Value(CartAvgToDate.ToString()).PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Rejected Gate  " + Value(GRegToDay.ToString()).PadLeft(14) + " | " + Value(GRegToDate.ToString()).PadLeft(14) + " |No. Of Trolly  | " + TrollyCountToDay.ToString().PadLeft(6) + " | " + TrollyCountToDate.ToString().PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Burnt Gate     " + Value(GBuntToDay.ToString()).PadLeft(14) + " | " + Value(GBuntToDate.ToString()).PadLeft(14) + " |Avg. Weight    | " + Value(TrollyAvgToDay.ToString()).PadLeft(6) + " | " + Value(TrollyAvgToDate.ToString()).PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Total Gate     " + Value(GTotToDay.ToString()).PadLeft(14) + " | " + Value(GTotToDate.ToString()).PadLeft(14) + " |No. Of TRIPLER | " + TrippCountToDay.ToString().PadLeft(6) + " | " + TrippCountToDate.ToString().PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("                              |                |Avg. Weight    | " + Value(TrippAvgToDay.ToString()).PadLeft(6) + " | " + Value(TrippAvgToDate.ToString()).PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("                              |                |No. Of Truck   | " + TruckCountToDay.ToString().PadLeft(6) + " | " + TruckCountToDate.ToString().PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Early Centre   " + Value(CEarlyToDay.ToString()).PadLeft(14) + " | " + Value(CEarlyToDate.ToString()).PadLeft(14) + " |Avg. Weight    | " + Value(TruckAvgToDay.ToString()).PadLeft(6) + " | " + Value(TruckAvgToDate.ToString()).PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("General Centre " + Value(CGenToDay.ToString()).PadLeft(14) + " | " + Value(CGenToDate.ToString()).PadLeft(14) + " |               |        |");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Rejected Centre" + Value(CRegToDay.ToString()).PadLeft(14) + " | " + Value(CRegToDate.ToString()).PadLeft(14) + " |               |        |");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Burnt Centre   " + Value(CBuntToDay.ToString()).PadLeft(14) + " | " + Value(CBuntToDate.ToString()).PadLeft(14) + " |No.Of Cnt Truck| " + CTruckCountToDay.ToString().PadLeft(6) + " | " + CTruckCountToDate.ToString().PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Total Centre   " + Value(CTotToDay.ToString()).PadLeft(14) + " | " + Value(CTotToDate.ToString()).PadLeft(14) + " |Avg. Weight    | " + Value(CTruckAvgToDay.ToString()).PadLeft(6) + " | " + Value(CTruckAvgToDate.ToString()).PadLeft(11) + " ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("                              |                |               |        |             ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Opening Balance" + Value(OpBal.ToString()).PadLeft(14) + " |                |               |        |             ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Grand Total    " + Value(GrandToTToDay.ToString()).PadLeft(14) + " | " + Value(GrandToTToDate.ToString()).PadLeft(14) + " |               |        |             ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Close Balance  " + Value(CloBal.ToString()).PadLeft(14) + " |                |               |        |             ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("Total Crushed  " + Value(GrandToTToDay.ToString()).PadLeft(14) + " | " + Value(GrandToTToDate.ToString()).PadLeft(14) + " |               |        |             ");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("=======================================================================================");
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append(VibrantLib.print.Printtolpt.crlf);
            strb.Append("\f\r\n");
            if (dt.Rows.Count > 0 || dt1.Rows.Count > 0)
            {
                try
                {
                    FileStream fs2 = new FileStream("CrushingReport.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                    fs2.SetLength(0);
                    StreamWriter sr2 = new StreamWriter(fs2);
                    sr2.Write(strb);
                    sr2.Close();
                    fs2.Close();
                    //System.Diagnostics.Process.Start("CrushingReport.txt");
                    //VibrantLib.print.Printtolpt.Print(strb.ToString());
                    frmTextReport frm = new frmTextReport("CrushingReport.txt", strb.ToString());
                    frm.ShowDialog();
                }
                catch(Exception ex)
                {
                
                }
            }
            else
            {
                MessageBox.Show("Date Not Found");
            }
            Cursor.Current = Cursors.Default;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
