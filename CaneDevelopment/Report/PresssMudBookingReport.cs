using sql_san;
using System;
using System.Data;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment.Report
{

    public partial class PresssMudBookingReport : SForm
    {
        PressMudQuery obj = new PressMudQuery();
        Alignment alig = new Alignment();
        public PresssMudBookingReport()
        {
            InitializeComponent();
        }

        private void PresssMudBookingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            DateTime dtCur = Constr.getDateTime();
            dtpfromBDate.Value = dtCur;
            dtpToBDate.Value = dtCur;
            dtpfromDDate.Value = dtCur;
            dtpToDDate.Value = dtCur;
            dtpToDDate.Value = dtpToDDate.Value.AddMonths(1);
        }

        private void btnProcess_Click(object sender, EventArgs e)
        {
            if (rbtnDetail.Checked == true)
            {

                DataTable dt = obj.PMDetail(dtpfromBDate.Value, dtpToBDate.Value, dtpfromDDate.Value, dtpToDDate.Value, chkCancleToken.Checked, chkLiftedMerge.Checked);
                StringBuilder str = new StringBuilder();
                Int32 row = 0; Int32 page = 0; Int32 Cont = 0; decimal Totalqty = 0; Int32 GCount = 0; decimal GQty = 0;
                string VCode = ""; string VName = ""; string GrowCode = ""; string GrowName = "";
                string Father = ""; string Token = ""; decimal qty = 0; string BookDate = ""; string DElDate = "";
                string BDate = ""; string DDate = ""; string Status = ""; string StatusDesc = "";
                decimal LfQty = 0; string LDate = "";
                decimal LQtyTotl = 0; decimal LQtGrT = 0;
                if (dt.Rows.Count > 0)
                {
                    str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                    row += 10;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (i > 0)
                        {

                            if (DElDate != dt.Rows[i]["pd_delv_dt"].ToString())
                            {
                                if ((67 - row) < 4)
                                {
                                    row = 0;
                                    page++;
                                    str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                    row += 10;
                                }
                                row += 3;
                                str.Append("------------------------------------------------------------------------------------------------------------------------");
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(alig.PutRight(" ", ' ', 14) + alig.PutRight("TOTAL-->", ' ', 41) + alig.PutLeft(Cont.ToString(), ' ', 4) + "".PadRight(9) + alig.PutLeft(Totalqty.ToString(), ' ', 10) + "".PadRight(19) + alig.PutLeft(Check(LQtyTotl.ToString()), ' ', 10));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append("------------------------------------------------------------------------------------------------------------------------");
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                BookDate = ""; DElDate = "";
                                Totalqty = 0; Cont = 0; LQtyTotl = 0;
                            }

                            else if (BookDate != dt.Rows[i]["pd_ent_dt"].ToString())
                            {
                                if ((67 - row) < 4)
                                {
                                    row = 0;
                                    page++;
                                    str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                    row += 10;
                                }
                                row += 3;
                                str.Append("------------------------------------------------------------------------------------------------------------------------");
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(alig.PutRight(" ", ' ', 14) + alig.PutRight("TOTAL-->", ' ', 41) + alig.PutLeft(Cont.ToString(), ' ', 4) + "".PadRight(9) + alig.PutLeft(Totalqty.ToString(), ' ', 10) + "".PadRight(19) + alig.PutLeft(Check(LQtyTotl.ToString()), ' ', 10));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append("------------------------------------------------------------------------------------------------------------------------");
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                BookDate = ""; DElDate = "";
                                Totalqty = 0; Cont = 0; LQtyTotl = 0;
                            }

                        }
                        if (dt.Rows.Count > 0)
                        {
                            VCode = dt.Rows[i]["pd_vill"].ToString();
                            VName = dt.Rows[i]["v_name"].ToString();
                            GrowCode = dt.Rows[i]["pd_grow"].ToString();
                            GrowName = dt.Rows[i]["g_name"].ToString();
                            Father = dt.Rows[i]["g_father"].ToString();
                            Token = dt.Rows[i]["pd_token"].ToString();
                            qty = Convert.ToDecimal(dt.Rows[i]["pd_pm_qty"].ToString());
                            BookDate = dt.Rows[i]["pd_ent_dt"].ToString();
                            DElDate = dt.Rows[i]["pd_delv_dt"].ToString();
                            Status = dt.Rows[i]["pd_status"].ToString();
                            StatusDesc = dt.Rows[i]["pd_status_desc"].ToString();
                            LDate = dt.Rows[i]["oth_tare_date"].ToString();
                            LfQty = Convert.ToDecimal(dt.Rows[i]["lftQty"].ToString());

                            if (LfQty > 0)
                            {
                                LQtGrT += LfQty;
                                LQtyTotl += LfQty;
                            }
                            Totalqty += qty; GCount += 1; GQty += qty; Cont += 1;
                            if (BDate != BookDate.ToString() && DDate != DElDate.ToString())
                            {
                                if (row > 68)
                                {
                                    row = 0;
                                    page++;
                                    str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                    row += 10;
                                }
                                row += 2;
                                str.Append(alig.PutRight("BOOKED DATE - ", ' ', 14) + alig.PutRight(BookDate, ' ', 11) + "".PadRight(5) + alig.PutRight("DELV.  DATE - ", ' ', 14) + alig.PutRight(DElDate, ' ', 11));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                BDate = BookDate.ToString();
                                DDate = DElDate.ToString();
                            }
                            if (BDate == BookDate.ToString() && DDate == DElDate.ToString())
                            {
                                if (row > 68)
                                {
                                    row = 0;
                                    page++;
                                    str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                    row += 10;
                                    row += 2;
                                    str.Append(alig.PutRight("BOOKED DATE - ", ' ', 14) + alig.PutRight(BookDate, ' ', 11) + "".PadRight(5) + alig.PutRight("DELV.  DATE - ", ' ', 14) + alig.PutRight(DElDate, ' ', 11));
                                    str.Append(VibrantLib.print.Printtolpt.crlf);
                                    str.Append(VibrantLib.print.Printtolpt.crlf);
                                }
                                row += 1;
                                str.Append(alig.PutLeft(Token, ' ', 9) + "  " + alig.PutLeft(VCode, ' ', 6) + "/" + alig.PutLeft(GrowCode, ' ', 6) + "  " + alig.PutRight(GrowName, ' ', 13) + " / " + alig.PutRight(Father, ' ', 11) + "  " + alig.PutRight(VName, ' ', 12) + " " + alig.PutLeft(qty.ToString(), ' ', 10) + " ".PadRight(8) + alig.PutLeft(Status, ' ', 1) + "/" + alig.PutRight(StatusDesc, ' ', 8) + " " + alig.PutLeft(Check(LfQty.ToString()), ' ', 10) + "  " + alig.PutRight(LDate, ' ', 11));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                            }
                            if (BDate == BookDate.ToString() && DDate != DElDate.ToString())
                            {
                                if (row > 68)
                                {
                                    row = 0;
                                    page++;
                                    str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                    row += 10;
                                }
                                row += 3;
                                str.Append(alig.PutRight("BOOKED DATE - ", ' ', 14) + alig.PutRight(BookDate, ' ', 11) + "".PadRight(5) + alig.PutRight("DELV.  DATE - ", ' ', 14) + alig.PutRight(DElDate, ' ', 11));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(alig.PutLeft(Token, ' ', 9) + "  " + alig.PutLeft(VCode, ' ', 6) + "/" + alig.PutLeft(GrowCode, ' ', 6) + "  " + alig.PutRight(GrowName, ' ', 13) + " / " + alig.PutRight(Father, ' ', 11) + "  " + alig.PutRight(VName, ' ', 12) + " " + alig.PutLeft(qty.ToString(), ' ', 10) + " ".PadRight(8) + alig.PutLeft(Status, ' ', 1) + "/" + alig.PutRight(StatusDesc, ' ', 8) + " " + alig.PutLeft(Check(LfQty.ToString()), ' ', 10) + "  " + alig.PutRight(LDate, ' ', 11));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                BDate = BookDate.ToString();
                                DDate = DElDate.ToString();
                            }
                            if (row > 68)
                            {
                                row = 0;
                                page++;
                                str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                row += 10;
                                row += 2;
                                str.Append(alig.PutRight("BOOKED DATE - ", ' ', 14) + alig.PutRight(BookDate, ' ', 11) + "".PadRight(5) + alig.PutRight("DELV.  DATE - ", ' ', 14) + alig.PutRight(DElDate, ' ', 11));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                            }
                        }

                    }
                    if (row > 65)
                    {
                        row = 0;
                        page++;
                        str.Append(HeadL(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                        row += 10;
                    }
                    row += 5;
                    str.Append("------------------------------------------------------------------------------------------------------------------------");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append(alig.PutRight(" ", ' ', 14) + alig.PutRight("TOTAL-->", ' ', 41) + alig.PutLeft(Cont.ToString(), ' ', 4) + "".PadRight(9) + alig.PutLeft(Totalqty.ToString(), ' ', 10) + "".PadRight(19) + alig.PutLeft(Check(LQtyTotl.ToString()), ' ', 10));
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append("========================================================================================================================");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append(alig.PutRight(" ", ' ', 14) + alig.PutRight("GRAND TOTAL-->", ' ', 41) + alig.PutLeft(GCount.ToString(), ' ', 4) + "".PadRight(9) + alig.PutLeft(GQty.ToString(), ' ', 10) + "".PadRight(19) + alig.PutLeft(Check(LQtGrT.ToString()), ' ', 10));
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append("========================================================================================================================");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    if (dt.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream("PressmudReport.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(str);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport("PressmudReport.txt", str.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                else
                {
                    MessageBox.Show("Data not found", "Message");
                }
            }

            if (rbtnSummary.Checked == true)
            {
                DataTable dt = obj.PMSummary(dtpfromBDate.Value, dtpToBDate.Value, dtpfromDDate.Value, dtpToDDate.Value, chkCancleToken.Checked, chkLiftedMerge.Checked);
                StringBuilder str = new StringBuilder();
                Int32 row = 0; Int32 page = 0; decimal qty = 0; Int32 GCount = 0; decimal GQty = 0;
                string DElDate = ""; Int32 TokenNos = 0; Int32 Srno = 0;
                if (dt.Rows.Count > 0)
                {
                    str.Append(HeadSum(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                    row += 11;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (dt.Rows.Count > 0)
                        {
                            qty = Convert.ToDecimal(dt.Rows[i]["Qty"].ToString());
                            TokenNos = Convert.ToInt32(dt.Rows[i]["NOS"].ToString());
                            DElDate = dt.Rows[i]["pd_delv_dt"].ToString();
                        }
                        GCount += TokenNos; GQty += qty; Srno++; row += 1;
                        if (row > 67)
                        {
                            row = 0;
                            page++;
                            str.Append(HeadSum(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                            row += 11;
                        }
                        row += 1;
                        str.Append(alig.PutLeft(Srno.ToString(), ' ', 6) + "  " + alig.PutRight(DElDate, ' ', 11) + "".PadRight(13) + alig.PutLeft(TokenNos.ToString(), ' ', 4) + "".PadRight(16) + alig.PutLeft(qty.ToString(), ' ', 10));
                        str.Append(VibrantLib.print.Printtolpt.crlf);
                    }
                    if (row > 67)
                    {
                        row = 0;
                        page++;
                        str.Append(HeadSum(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                        row += 11;
                    }
                    row += 3;
                    str.Append("============================================================================================");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append(alig.PutRight(" ", ' ', 8) + alig.PutRight("GRAND TOTAL-->", ' ', 24) + alig.PutLeft(GCount.ToString(), ' ', 4) + "".PadRight(16) + alig.PutLeft(GQty.ToString(), ' ', 10));
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append("============================================================================================");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    if (dt.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream("PressmudReport.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(str);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport("PressmudReport.txt", str.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                else
                {
                    MessageBox.Show("Data not found", "Message");
                }
            }

            if (rbtnBoth.Checked == true)
            {
                DataTable dt = obj.PMDetail(dtpfromBDate.Value, dtpToBDate.Value, dtpfromDDate.Value, dtpToDDate.Value, chkCancleToken.Checked, chkLiftedMerge.Checked);
                StringBuilder str = new StringBuilder();
                Int32 row = 0; Int32 page = 0; Int32 Cont = 0; decimal Totalqty = 0; Int32 GCount = 0; decimal GQty = 0;
                string VCode = ""; string VName = ""; string GrowCode = ""; string GrowName = "";
                string Father = ""; string Token = ""; decimal qty = 0; string BookDate = ""; string DElDate = "";
                string BDate = ""; string DDate = ""; string Status = ""; string StatusDesc = ""; decimal LfQty = 0; string LDate = "";
                decimal LQtyTotl = 0; decimal LQtGrT = 0;
                if (dt.Rows.Count > 0)
                {

                    str.Append(HeadBoth(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                    row += 10;
                    for (int i = 0; i < dt.Rows.Count; i++)
                    {
                        if (i > 0)
                        {

                            if (DElDate != dt.Rows[i]["pd_delv_dt"].ToString() || BookDate != dt.Rows[i]["pd_ent_dt"].ToString())
                            {
                                if ((67 - row) < 6)
                                {
                                    row = 0;
                                    page++;
                                    str.Append(HeadBoth(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                    row += 10;
                                }
                                row += 3;
                                str.Append("------------------------------------------------------------------------------------------------------------------------");
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(alig.PutRight(" ", ' ', 14) + alig.PutRight("TOTAL-->", ' ', 41) + alig.PutLeft(Cont.ToString(), ' ', 4) + "".PadRight(9) + alig.PutLeft(Totalqty.ToString(), ' ', 10) + "".PadRight(19) + alig.PutLeft(Check(LQtyTotl.ToString()), ' ', 10));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append("------------------------------------------------------------------------------------------------------------------------");
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                BookDate = ""; DElDate = "";
                                Totalqty = 0; Cont = 0; LQtyTotl = 0;
                                str.Append(alig.PutRight("BOOKED DATE - ", ' ', 14) + alig.PutRight(dt.Rows[i]["pd_ent_dt"].ToString(), ' ', 11) + "".PadRight(5) + alig.PutRight("DELV.  DATE - ", ' ', 14) + alig.PutRight(dt.Rows[i]["pd_delv_dt"].ToString(), ' ', 11));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                row += 2;
                            }
                        }
                        else
                        {
                            str.Append(alig.PutRight("BOOKED DATE - ", ' ', 14) + alig.PutRight(dt.Rows[i]["pd_ent_dt"].ToString(), ' ', 11) + "".PadRight(5) + alig.PutRight("DELV.  DATE - ", ' ', 14) + alig.PutRight(dt.Rows[i]["pd_delv_dt"].ToString(), ' ', 11));
                            str.Append(VibrantLib.print.Printtolpt.crlf);
                            str.Append(VibrantLib.print.Printtolpt.crlf);
                            row += 2;
                        }
                        if (dt.Rows.Count > 0)
                        {
                            VCode = dt.Rows[i]["pd_vill"].ToString();
                            VName = dt.Rows[i]["v_name"].ToString();
                            GrowCode = dt.Rows[i]["pd_grow"].ToString();
                            GrowName = dt.Rows[i]["g_name"].ToString();
                            Father = dt.Rows[i]["g_father"].ToString();
                            Token = dt.Rows[i]["pd_token"].ToString();
                            qty = Convert.ToDecimal(dt.Rows[i]["pd_pm_qty"].ToString());
                            BookDate = dt.Rows[i]["pd_ent_dt"].ToString();
                            DElDate = dt.Rows[i]["pd_delv_dt"].ToString();
                            Status = dt.Rows[i]["pd_status"].ToString();
                            StatusDesc = dt.Rows[i]["pd_status_desc"].ToString();
                            LfQty = Convert.ToDecimal(dt.Rows[i]["lftQty"].ToString());
                            LDate = dt.Rows[i]["oth_tare_date"].ToString();
                            if (LfQty > 0)
                            {
                                LQtGrT += LfQty;
                                LQtyTotl += LfQty;
                            }
                            Totalqty += qty; GCount += 1; GQty += qty; Cont += 1;
                            if (row > 68)
                            {
                                row = 0;
                                page++;
                                str.Append(HeadBoth(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                row += 10;
                                str.Append(alig.PutRight("BOOKED DATE - ", ' ', 14) + alig.PutRight(BookDate, ' ', 11) + "".PadRight(5) + alig.PutRight("DELV.  DATE - ", ' ', 14) + alig.PutRight(DElDate, ' ', 11));
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                str.Append(VibrantLib.print.Printtolpt.crlf);
                                row += 2;
                            }
                            row += 1;
                            str.Append(alig.PutLeft(Token, ' ', 9) + "  " + alig.PutLeft(VCode, ' ', 6) + "/" + alig.PutLeft(GrowCode, ' ', 6) + "  " + alig.PutRight(GrowName, ' ', 13) + " / " + alig.PutRight(Father, ' ', 11) + "  " + alig.PutRight(VName, ' ', 12) + " " + alig.PutLeft(qty.ToString(), ' ', 10) + " ".PadRight(8) + alig.PutLeft(Status, ' ', 1) + "/" + alig.PutRight(StatusDesc, ' ', 8) + " " + alig.PutLeft(Check(LfQty.ToString()), ' ', 10) + "  " + alig.PutRight(LDate, ' ', 11));
                            str.Append(VibrantLib.print.Printtolpt.crlf);
                            
                        }
                    }
                    if (row > 65)
                    {
                        row = 0;
                        page++;
                        str.Append(HeadBoth(page, chkCancleToken.Checked, chkLiftedMerge.Checked));
                        row += 10;
                    }
                    row += 5;
                    str.Append("------------------------------------------------------------------------------------------------------------------------");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append(alig.PutRight(" ", ' ', 14) + alig.PutRight("TOTAL-->", ' ', 41) + alig.PutLeft(Cont.ToString(), ' ', 4) + "".PadRight(9) + alig.PutLeft(Totalqty.ToString(), ' ', 10) + "".PadRight(19) + alig.PutLeft(Check(LQtyTotl.ToString()), ' ', 10));

                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append("========================================================================================================================");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append(alig.PutRight(" ", ' ', 14) + alig.PutRight("GRAND TOTAL-->", ' ', 41) + alig.PutLeft(GCount.ToString(), ' ', 4) + "".PadRight(9) + alig.PutLeft(GQty.ToString(), ' ', 10) + "".PadRight(19) + alig.PutLeft(Check(LQtGrT.ToString()), ' ', 10));
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append("========================================================================================================================");
                    str.Append(VibrantLib.print.Printtolpt.crlf);
                    str.Append("\f\r\n");

                    DataTable dt1 = obj.PMSummary(dtpfromBDate.Value, dtpToBDate.Value, dtpfromDDate.Value, dtpToDDate.Value, chkCancleToken.Checked, chkLiftedMerge.Checked);
                    Int32 rw = 0; Int32 pag = 0; decimal Cqty = 0; Int32 gCount = 0; decimal gQty = 0;
                    string DEleDate = ""; Int32 TokenNos = 0; Int32 Srno = 0;

                    if (dt1.Rows.Count > 0)
                    {
                        str.Append(HeadSum(pag, chkCancleToken.Checked, chkLiftedMerge.Checked));
                        rw += 11;
                        for (int i = 0; i < dt1.Rows.Count; i++)
                        {
                            if (dt1.Rows.Count > 0)
                            {
                                Cqty = Convert.ToDecimal(dt1.Rows[i]["Qty"].ToString());
                                TokenNos = Convert.ToInt32(dt1.Rows[i]["NOS"].ToString());
                                DEleDate = dt1.Rows[i]["pd_delv_dt"].ToString();
                            }
                            gCount += TokenNos; gQty += Cqty; Srno++; rw += 1;
                            if (rw > 67)
                            {
                                rw = 0;
                                pag++;
                                str.Append(HeadSum(pag, chkCancleToken.Checked, chkLiftedMerge.Checked));
                                rw += 11;
                            }
                            rw += 1;
                            str.Append(alig.PutLeft(Srno.ToString(), ' ', 6) + "  " + alig.PutRight(DEleDate, ' ', 11) + "".PadRight(13) + alig.PutLeft(TokenNos.ToString(), ' ', 4) + "".PadRight(16) + alig.PutLeft(Cqty.ToString(), ' ', 10));
                            str.Append(VibrantLib.print.Printtolpt.crlf);
                        }
                        if (rw > 67)
                        {
                            rw = 0;
                            pag++;
                            str.Append(HeadSum(pag, chkCancleToken.Checked, chkLiftedMerge.Checked));
                            rw += 11;
                        }
                        rw += 3;
                        str.Append("============================================================================================");
                        str.Append(VibrantLib.print.Printtolpt.crlf);
                        str.Append(alig.PutRight(" ", ' ', 8) + alig.PutRight("GRAND TOTAL-->", ' ', 24) + alig.PutLeft(gCount.ToString(), ' ', 4) + "".PadRight(16) + alig.PutLeft(gQty.ToString(), ' ', 10));
                        str.Append(VibrantLib.print.Printtolpt.crlf);
                        str.Append("============================================================================================");
                        str.Append(VibrantLib.print.Printtolpt.crlf);

                    }

                    if (dt.Rows.Count > 0 || dt1.Rows.Count > 0)
                    {
                        try
                        {
                            FileStream fs = new FileStream("PressmudReport.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                            fs.SetLength(0);
                            StreamWriter sw = new StreamWriter(fs);
                            sw.Write(str);
                            sw.Close();
                            fs.Close();
                            frmTextReport frm = new frmTextReport("PressmudReport.txt", str.ToString());
                            frm.ShowDialog();
                        }
                        catch (Exception ex)
                        {

                        }
                    }
                }
                else
                {
                    MessageBox.Show("Data not found", "Message");
                }

            }
        }

        private void GrpBoxEnquiry_Enter(object sender, EventArgs e)
        {

        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        public string HeadL(int page, bool ChkToken, bool Lift)
        {
            StringBuilder sb2 = new StringBuilder();
            DateTime date = DateTime.Now;
            string Date = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("HH:mm");
            string Season = GWControl.SEASON;
            if (page > 0)
                sb2.Append("\f\r\n");
            sb2.Append("".PadRight(51) + GWControl.UNIT_NAME + "  " + Season);
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            if (ChkToken == true && Lift == false)
            {
                sb2.Append("".PadRight(36) + "---------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(36) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkCancleToken.Text + ")");
            }
            if (Lift == true && ChkToken == false)
            {
                sb2.Append("".PadRight(36) + "---------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(36) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkLiftedMerge.Text + ")");
            }
            if (ChkToken == true && Lift == true)
            {
                sb2.Append("".PadRight(36) + "--------------------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(36) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkCancleToken.Text + " , " + chkLiftedMerge.Text + ")");
            }
            if (ChkToken == false && Lift == false)
            {
                sb2.Append("".PadRight(36) + "-------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(40) + "PRESSMUD TOKEN BOOKING REPORT");
            }

            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("".PadRight(56) + "(Detail)");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("BOOKED DATE  FROM :".PadRight(11) + dtpfromBDate.Text.PadRight(12) + "Till".PadRight(5) + dtpToBDate.Text.PadRight(12) + "".PadRight(35) + "Run Date : ".PadRight(11) + Date.PadRight(10) + " " + Time + VibrantLib.print.Printtolpt.crlf);
            page++;
            sb2.Append(alig.PutRight(" ", ' ', 28) + "DELV.  DATE  FROM :".PadRight(11) + dtpfromDDate.Text.PadRight(12) + "Till".PadRight(5) + dtpToDDate.Text.PadRight(12) + "".PadRight(12) + "Page: " + page.ToString() + VibrantLib.print.Printtolpt.crlf);
            //sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("========================================================================================================================");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("Token NO.  Grower Code  Grower Name   / Father      Village Name    Booked Qty(Qtls)  STATUS     LIFTED QTY  LIFTED DT." + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("========================================================================================================================");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            return sb2.ToString();

        }


        public string HeadBoth(int page, bool ChkToken, bool Lift)
        {
            StringBuilder sb2 = new StringBuilder();
            DateTime date = DateTime.Now;
            string Date = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("HH:mm");
            string Season = GWControl.SEASON;

            if (page > 0)
                sb2.Append("\f\r\n");
            sb2.Append("".PadRight(51) + GWControl.UNIT_NAME + "  " + Season);
            sb2.Append(VibrantLib.print.Printtolpt.crlf);

            if (ChkToken == true && Lift == false)
            {
                sb2.Append("".PadRight(36) + "---------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(36) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkCancleToken.Text + ")");
            }
            if (Lift == true && ChkToken == false)
            {
                sb2.Append("".PadRight(36) + "---------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(36) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkLiftedMerge.Text + ")");
            }
            if (ChkToken == true && Lift == true)
            {
                sb2.Append("".PadRight(36) + "--------------------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(36) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkCancleToken.Text + " , " + chkLiftedMerge.Text + ")");
            }
            if (ChkToken == false && Lift == false)
            {
                sb2.Append("".PadRight(36) + "-------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(40) + "PRESSMUD TOKEN BOOKING REPORT");
            }
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("".PadRight(56) + "(Both)");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("BOOKED DATE  FROM :".PadRight(11) + dtpfromBDate.Text.PadRight(12) + "Till".PadRight(5) + dtpToBDate.Text.PadRight(12) + "".PadRight(35) + "Run Date : ".PadRight(11) + Date.PadRight(10) + " " + Time + VibrantLib.print.Printtolpt.crlf);
            page++;
            sb2.Append(alig.PutRight(" ", ' ', 28) + "DELV.  DATE  FROM :".PadRight(11) + dtpfromDDate.Text.PadRight(12) + "Till".PadRight(5) + dtpToDDate.Text.PadRight(12) + "".PadRight(12) + "Page: " + page.ToString() + VibrantLib.print.Printtolpt.crlf);
            //sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("========================================================================================================================");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("Token NO.  Grower Code  Grower Name     / Father       Village Name Booked Qty(Qtls)  STATUS     LIFTED QTY  LIFTED DT." + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("========================================================================================================================");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            return sb2.ToString();

        }

        public string HeadSum(int page, bool ChkToken, bool Lift)
        {
            StringBuilder sb2 = new StringBuilder();
            DateTime date = DateTime.Now;
            string Date = DateTime.Parse(date.ToString()).ToString("dd/MM/yyyy");
            string Time = DateTime.Parse(date.ToString()).ToString("HH:mm");

            string Season = GWControl.SEASON;
            if (page > 0)
                sb2.Append("\f\r\n");
            sb2.Append("".PadRight(35) + GWControl.UNIT_NAME + "  " + Season);
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            if (ChkToken == true && Lift == false)
            {
                sb2.Append("".PadRight(30) + "---------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(32) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkCancleToken.Text + ")");
            }
            if (Lift == true && ChkToken == false)
            {
                sb2.Append("".PadRight(30) + "---------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(32) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkLiftedMerge.Text + ")");
            }
            if (ChkToken == true && Lift == true)
            {
                sb2.Append("".PadRight(30) + "--------------------------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(32) + "PRESSMUD TOKEN BOOKING REPORT" + "(" + chkCancleToken.Text + " , " + chkLiftedMerge.Text + ")");
            }
            if (ChkToken == false && Lift == false)
            {
                sb2.Append("".PadRight(30) + "-------------------------------------");
                sb2.Append(VibrantLib.print.Printtolpt.crlf);
                sb2.Append("".PadRight(32) + "PRESSMUD TOKEN BOOKING REPORT");
            }

            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("BOOKED DATE  FROM :".PadRight(11) + dtpfromBDate.Text.PadRight(12) + "Till".PadRight(5) + dtpToBDate.Text.PadRight(15) + "".PadRight(12) + "Run Date : ".PadRight(11) + Date.PadRight(10) + " " + Time + VibrantLib.print.Printtolpt.crlf);
            page++;
            sb2.Append(alig.PutRight(" ", ' ', 28) + "DELV.  DATE  FROM :".PadRight(11) + dtpfromDDate.Text.PadRight(12) + "Till".PadRight(5) + dtpToDDate.Text.PadRight(15) + "".PadRight(4) + "Page: " + page.ToString() + VibrantLib.print.Printtolpt.crlf);
            //sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("============================================================================================");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("SR No.  DELV. DATE              TOKENS(N)           BOOKED QTY (Q)" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append("============================================================================================");
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            sb2.Append("Summary Report--" + VibrantLib.print.Printtolpt.crlf);
            sb2.Append(VibrantLib.print.Printtolpt.crlf);
            return sb2.ToString();

        }




        public string Check(string val)
        {
            if (!val.Contains("."))
            {
                val = val + ".00";
            }
            return val;
        }
    }
}
