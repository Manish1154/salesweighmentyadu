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
    public partial class TarePending : SForm
    {
        PendingReports obj = new PendingReports();
        Alignment alig = new Alignment();
        public TarePending()
        {
            InitializeComponent();
        }

        private void TarePending_Load(object sender, EventArgs e)
        {
            // LoadMode();
            cmbMode.SelectedIndex = 0;
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            DataTable dt = obj.GateCane(cmbMode.SelectedIndex.ToString(), dtpfromDate.Value, dtpToDate.Value);
            if (dt.Rows.Count > 0)
            {
                StringBuilder str = new StringBuilder();
                Int32 page = 0; Int32 row = 0; string SlNo = ""; string GDate = ""; string GTime = "";
                string TokenNo = ""; string TDate = ""; string TTime = ""; string VCode = ""; string Vname = "";
                string GCode = ""; string GName = ""; string IndNo = ""; string Mode = ""; string Gross = "";
                string GClerk = "";
                str.Append(Head(page));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows.Count > 0)
                    {
                        SlNo = dt.Rows[i]["GR_No"].ToString();
                        GDate = dt.Rows[i]["Gr_Date"].ToString();
                        GTime = dt.Rows[i]["Gr_Time"].ToString();
                        TokenNo = dt.Rows[i]["gr_token"].ToString();
                        TDate = dt.Rows[i]["GR_t_DT"].ToString();
                        TTime = dt.Rows[i]["GR_T_TM"].ToString();
                        VCode = dt.Rows[i]["Gr_vill"].ToString();
                        Vname = dt.Rows[i]["v_name"].ToString();
                        GCode = dt.Rows[i]["gr_growr"].ToString();
                        GName = dt.Rows[i]["g_name"].ToString();
                        IndNo = dt.Rows[i]["gr_indno"].ToString();
                        Mode = dt.Rows[i]["md_name"].ToString();
                        GClerk = dt.Rows[i]["gr_opr"].ToString();
                        Gross = dt.Rows[i]["gr_qty"].ToString();
                        row += 1;
                        str.Append(alig.PutLeft(SlNo, ' ', 9).ToString() + " " + alig.PutRight(GDate, ' ', 10) + " " + alig.PutLeft(GTime, ' ', 4) + "  " + alig.PutLeft(TokenNo, ' ', 9).ToString() + "  " + alig.PutRight(TDate, ' ', 10) + "  " + alig.PutLeft(TTime, ' ', 4).ToString() + " " + alig.PutLeft(VCode, ' ', 6).ToString() + " " + alig.PutRight(Vname, ' ', 20) + "  " + alig.PutLeft(GCode, ' ', 5) + "  " + alig.PutRight(GName, ' ', 20) + "  " + alig.PutLeft(IndNo, ' ', 13).ToString() + " " + alig.PutRight(Mode, ' ', 13).ToString() + "  " + alig.PutLeft(Gross, ' ', 11).ToString() + "  " + alig.PutRight(GClerk, ' ', 10));
                        str.Append(VibrantLib.print.Printtolpt.crlf);
                        if (row > 51)
                        {
                            row = 0;
                            page++;
                            str.Append(Head(page));
                        }
                    }

                }
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("GateCaneTarePending.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(str);
                        sw.Close();
                        fs.Close();
                        frmTextReport frm = new frmTextReport("GateCaneTarePending.txt", str.ToString());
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
        public string Head(int page)
        {
            StringBuilder sb2 = new StringBuilder();
            DateTime date = DateTime.Now;
            string Date = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            if (page > 0)
                sb2.Append("\f\r\n");
            sb2.Append("".PadRight(40) + "Token Issued for which gross weighed taken but tare not done - Gate Cane");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("From Date: " + dtpfromDate.Text.PadRight(15) + "TO Date: " + dtpToDate.Text.PadRight(15));
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            page++;
            sb2.Append("Run Date : " + Date.PadRight(10) + "".PadRight(55) + "Page: " + page.ToString());
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("---------------------------------------------------------------------------------------------------------------------------------------------------------------------");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("<--- GROSS WEIGHMENT --->  <------- TOKEN --------->   <------- Village ------->     <------- Grower -------->    Indent       Mode of        Gross        Gross" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("Slip No   Date       Time  Number     Date        Time Code  Name                    Code  Name                   Number       Supply         Weight       Clerk" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("---------------------------------------------------------------------------------------------------------------------------------------------------------------------");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            return sb2.ToString();

        }
        //public void LoadMode()
        //{
        //    DataRow dr;
        //    DataTable dt2 = obj.Mode();
        //    dr = dt2.NewRow();
        //    dr.ItemArray = new object[] { 0, "-Select Mode-" };
        //    dt2.Rows.InsertAt(dr, 0);
        //    cmbMode.ValueMember = "md_group";
        //    cmbMode.DisplayMember = "md_name";
        //    cmbMode.DataSource = dt2;
        //}
    }
}
