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
    public partial class GrossPending : SForm
    {
        PendingReports obj = new PendingReports();
        Alignment alig = new Alignment();
        public GrossPending()
        {
            InitializeComponent();
        }

        private void GrossPending_Load(object sender, EventArgs e)
        {
            // san_form1.start();
            // LoadMode();
            cmbMode.SelectedIndex = 0;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {

            DataTable dt = obj.GrosPending(cmbMode.SelectedIndex.ToString(), dtpfromDate.Value, dtpToDate.Value);
            if (dt.Rows.Count > 0)
            {
                StringBuilder str = new StringBuilder();
                Int32 page = 0; Int32 row = 0; string TNo = ""; string Date = ""; string Time = "";
                string VCode = ""; string Vname = ""; string GCode = ""; string GName = "";
                string IndNo = ""; string Mode = ""; string Card = "";
                string TClerk = "";
                str.Append(GHead(page));
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (dt.Rows.Count > 0)
                    {

                        TNo = dt.Rows[i]["Tk_no"].ToString();
                        Date = dt.Rows[i]["Tk_Date"].ToString();
                        Time = dt.Rows[i]["Tk_Time"].ToString();
                        VCode = dt.Rows[i]["tk_vill"].ToString();
                        Vname = dt.Rows[i]["v_name"].ToString();
                        GCode = dt.Rows[i]["tk_grower"].ToString();
                        GName = dt.Rows[i]["g_name"].ToString();
                        IndNo = dt.Rows[i]["tk_indno"].ToString();
                        Mode = dt.Rows[i]["md_name"].ToString();
                        TClerk = dt.Rows[i]["tk_opr"].ToString();
                        Card = dt.Rows[i]["tk_card_no"].ToString();
                        row += 1;
                        str.Append(alig.PutLeft(TNo, ' ', 9) + " " + alig.PutRight(Date, ' ', 10) + " " + alig.PutLeft(Time, ' ', 4) + "  " + alig.PutLeft(VCode, ' ', 6) + " " + alig.PutRight(Vname, ' ', 20) + "  " + alig.PutLeft(GCode, ' ', 5) + " " + alig.PutRight(GName, ' ', 20) + "  " + alig.PutLeft(IndNo, ' ', 13) + " " + alig.PutRight(Mode, ' ', 13) + " " + alig.PutRight(TClerk, ' ', 10) + " " + alig.PutLeft(Card, ' ', 9));
                        str.Append(VibrantLib.print.Printtolpt.crlf);
                        if (row > 51)
                        {
                            row = 0;
                            page++;
                            str.Append(GHead(page));
                        }
                    }

                }
                if (dt.Rows.Count > 0)
                {
                    try
                    {
                        FileStream fs = new FileStream("GateGrossPending.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs.SetLength(0);
                        StreamWriter sw = new StreamWriter(fs);
                        sw.Write(str);
                        sw.Close();
                        fs.Close();
                        frmTextReport frm = new frmTextReport("GateGrossPending.txt", str.ToString());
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
        public string GHead(int page)
        {
            StringBuilder sb2 = new StringBuilder();
            DateTime date = DateTime.Now;
            string Date = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            if (page > 0)
                sb2.Append("\f\r\n");
            sb2.Append("".PadRight(40) + "Token issued but no gross weighment taken place  - Gate Cane");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("From Date: " + dtpfromDate.Text.PadRight(15) + "TO Date: " + dtpToDate.Text.PadRight(15));
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            page++;
            sb2.Append("Run Date : " + Date.PadRight(10) + "".PadRight(55) + "Page: " + page.ToString());
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("------------------------------------------------------------------------------------------------------------------------------------");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("<-------- Token --------->" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("".PadRight(84) + "Indent        Mode of       Token" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("Number    Date       Time  Village Code and Name        Grower Code and Name        Number        Supply        Clerk      CardNo   " + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("------------------------------------------------------------------------------------------------------------------------------------");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            return sb2.ToString();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void p_main_Paint(object sender, PaintEventArgs e)
        {

        }
        //public void LoadMode()
        //{
        //    DataRow dr;
        //    DataTable dt2 = null;
        //    dr = dt2.NewRow(); 
        //    dr.ItemArray=new object[] { 0, "-Select Mode-" };
        //    dt2.Rows.InsertAt(dr, 0);
        //    cmbMode.ValueMember = "md_group";
        //    cmbMode.DisplayMember = "md_name";
        //    cmbMode.DataSource = dt2;
        //}
    }
}
