using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using sql_san;
using VibrantLib.Classes;
using System.IO;

namespace CaneDevelopment.Report
{
    public partial class CentreTarePending : SForm
    {
        PendingReports obj = new PendingReports();
        Alignment alig = new Alignment();
        public CentreTarePending()
        {
            InitializeComponent();
        }

        private void CentreTarePending_Load(object sender, EventArgs e)
        {
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            DataTable dt = obj.CentreTP(dtpfromDate.Value, dtpToDate.Value);
            if (dt.Rows.Count > 0)
            {
                StringBuilder str = new StringBuilder();
                Int32 page = 0; Int32 row = 0; string SlNo = ""; string GDate = ""; string GTime = "";
                string TokenNo = ""; string TDate = ""; string TTime = ""; string CCode = ""; string Cname = "";
                string Challan = ""; string Truck = ""; string Gross = "";
                string GClerk = "";
                str.Append(CHead(page));
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows.Count > 0)
                    {
                        SlNo = dt.Rows[i]["T_GETPASS"].ToString();
                        GDate = dt.Rows[i]["T_G_DATE"].ToString();
                        //GTime = dt.Rows[i][""].ToString();
                        TokenNo = dt.Rows[i]["t_tOKEN"].ToString();
                        TDate = dt.Rows[i]["T_DATE"].ToString();
                        TTime = dt.Rows[i]["t_time"].ToString();
                        CCode = dt.Rows[i]["T_CENTRE"].ToString();
                        Cname = dt.Rows[i]["C_NAME"].ToString();
                        Truck = dt.Rows[i]["T_TRUCK"].ToString();
                        GClerk = dt.Rows[i]["T_G_CLERK"].ToString();
                        Gross = dt.Rows[i]["T_GROSS"].ToString();
                        Challan = dt.Rows[i]["T_CHALLAN"].ToString();
                        row += 1;
                        str.Append(alig.PutLeft(SlNo, ' ', 9).ToString() + " " + alig.PutRight(GDate, ' ', 10) + " " + alig.PutLeft(GTime, ' ', 4) + "  " + alig.PutLeft(TokenNo, ' ', 9).ToString() + "  " + alig.PutRight(TDate, ' ', 10) + "  " + alig.PutLeft(TTime, ' ', 4).ToString() + " " + alig.PutLeft(CCode, ' ', 4).ToString() + "  " + alig.PutRight(Cname, ' ', 20) + "  " + alig.PutLeft(Challan, ' ', 9) + " " + alig.PutRight(Truck, ' ', 10) + "  " + alig.PutLeft(Gross, ' ', 11).ToString() + " " + alig.PutRight(GClerk, ' ', 10));
                        str.Append(VibrantLib.print.Printtolpt.crlf);
                        if (row > 51)
                        {
                            row = 0;
                            page++;
                            str.Append(CHead(page));
                        }
                    }

                }
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("CentreTarePending.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(str);
                        sw.Close();
                        fs.Close();
                        frmTextReport frm = new frmTextReport("CentreTarePending.txt", str.ToString());
                        frm.ShowDialog();
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            else
            {
                MessageBox.Show("Data Not Found", "Message");
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        public string CHead(int page)
        {
            StringBuilder sb2 = new StringBuilder();
            DateTime date = DateTime.Now;
            string Date = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            if (page > 0)
                sb2.Append("\f\r\n");
            sb2.Append("".PadRight(40) + "Token issued for which gross weighed taken but tare not done - Centre Cane");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("From Date: " + dtpfromDate.Text.PadRight(15) + "TO Date: " + dtpToDate.Text.PadRight(15));
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            page++;
            sb2.Append("Run Date : " + Date.PadRight(10) + "".PadRight(55) + "Page: " + page.ToString());
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("----------------------------------------------------------------------------------------------------------------------------------" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("<--- GROSS WEIGHMENT --->  <------- TOKEN --------->   <------- Centre -------->   Challan   Truck       Gross       Gross" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("Slip No   Date       Time  Number     Date        Time Code  Name                  Number    Number      Weight      Clerk" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("----------------------------------------------------------------------------------------------------------------------------------" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            return sb2.ToString();

        }
    }
}
