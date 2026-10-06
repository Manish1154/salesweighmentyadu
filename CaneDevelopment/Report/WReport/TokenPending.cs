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
    public partial class TokenPending : SForm
    {
        PendingReports obj = new PendingReports();
        Alignment alig = new Alignment();
        public TokenPending()
        {
            InitializeComponent();
        }

        private void TokenPending_Load(object sender, EventArgs e)
        {
        }

        private void GrpBoxEnquiry_Enter(object sender, EventArgs e)
        {

        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            DataTable Dt = obj.CentreToken(dtpfromDate.Value, dtpToDate.Value);

            if (Dt.Rows.Count > 0)
            {
                StringBuilder str = new StringBuilder();
                Int32 page = 0; Int32 row = 0;
                string TokenNo = ""; string Time = ""; string CentreCode = ""; string CentreName = "";
                string Challan = ""; string TruckNo = ""; string TokenClerk = ""; string Date = "";

                str.Append(Header(page));
                for (int i = 0; i < Dt.Rows.Count; i++)
                {
                    if (Dt.Rows.Count > 0)
                    {
                        TokenNo = Dt.Rows[i]["tt_no"].ToString();
                        CentreCode = Dt.Rows[i]["tt_cnt"].ToString();
                        CentreName = Dt.Rows[i]["c_name"].ToString();
                        Time = Dt.Rows[i]["TT_Time"].ToString();
                        Challan = Dt.Rows[i]["TT_CHLN"].ToString();
                        TokenClerk = Dt.Rows[i]["TT_CCLERK"].ToString();
                        TruckNo = Dt.Rows[i]["tt_truck"].ToString();
                        Date = Dt.Rows[i]["TT_Date"].ToString();

                        row += 1;
                        str.Append(alig.PutLeft(TokenNo, ' ', 9).ToString() + " " + alig.PutRight(Date, ' ', 10) + " " + alig.PutLeft(Time, ' ', 4) + "  " + alig.PutLeft(CentreCode, ' ', 5) + " " + alig.PutRight(CentreName, ' ', 20) + " " + alig.PutLeft(Challan, ' ', 9) + "   " + alig.PutRight(TruckNo, ' ', 10).ToString() + " " + alig.PutRight(TokenClerk, ' ', 10));
                        str.Append(VibrantLib.print.Printtolpt.crlf);

                        if (row > 51)
                        {
                            row = 0;
                            page++;
                            str.Append(Header(page));
                        }
                    }
                }
                if (Dt.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("CentreGrossPending.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(str);
                        sw.Close();
                        fs.Close();
                        frmTextReport frm = new frmTextReport("CentreGrossPending.txt", str.ToString());
                        frm.ShowDialog();
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            else
            {
                MessageBox.Show("Data not Found", "Message");
            }

        }
        public string Header(int page)
        {
            StringBuilder sb2 = new StringBuilder();
            DateTime date = DateTime.Now;
            string Date = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string time = DateTime.Parse(date.ToString()).ToString("hh:mm");
            if (page > 0)
                sb2.Append("\f\r\n");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("".PadRight(5) + "Token issued but no gross weighment taken place  - Centre Cane");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("From Date: " + dtpfromDate.Text.PadRight(15) + "TO Date: " + dtpToDate.Text.PadRight(15) + "Time: " + time.PadRight(15));
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            page++;
            sb2.Append("Run Date : " + Date.PadRight(10) + "".PadRight(55) + "Page: " + page.ToString());
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("------------------------------------------------------------------------------------------");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("<-------- Token ---------                               Challan   Truck No.  Token" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("Number    Date       Time  Centre Code and Name         Number    Truck No.  Clerk" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("------------------------------------------------------------------------------------------");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            return sb2.ToString();

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
