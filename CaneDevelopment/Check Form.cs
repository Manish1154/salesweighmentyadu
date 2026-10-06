using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VibrantLib.Classes;

namespace CaneDevelopment
{
    public partial class Check_Form : SForm
    {
        public Check_Form()
        {
            InitializeComponent();
        }

        private void PrintTokenNo()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = new DataWork().getdataset("SELECT tt_truckno,tt_gate_pass_no,tt_center,c_name,tt_chalanNo,tt_TareSlipNo,tt_trans,tt_loader,TR_NAME,tt_billano,tt_tareWeight,tt_netWeight,tt_grossWeight,tt_joonaWeight,tt_Clerk,tt_TokDatetime,tt_TokTokenNo,tt_DriverName,tt_BorderCode,tt_DpDate,tt_DispatchTime,CaneCateg,tt_GroDateTime,GetDate() as CrDate  FROM PrintTTareWt where tt_TareSlipNo='300016'").Tables[0];
                if (dt.Rows.Count > 0)
                {
                    string printcommands = "";
                    printcommands += Convert.ToChar(27).ToString() + Convert.ToChar(25).ToString() + Convert.ToChar(82).ToString();
                    for (int a1 = 0; a1 < 6; a1++)
                    {
                        VibrantLib.print.Printtolpt.Print(printcommands);
                    }
                    StringBuilder strb = new StringBuilder();
                    string a = Convert.ToDateTime(dt.Rows[0]["tt_GroDateTime"].ToString()).ToShortTimeString();
                    string Loder = new DataWork().gettextdata("Select u_name from Users where u_code =" + dt.Rows[0]["tt_loader"].ToString() + "");
                    string Clerk = new DataWork().gettextdata("Select u_name from Users where u_code='" + dt.Rows[0]["tt_Clerk"].ToString() + "'");
                    string gCode = dt.Rows[0]["tt_center"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
                    string trCodeName = dt.Rows[0]["tt_trans"].ToString().Trim() + "/" + dt.Rows[0]["TR_NAME"].ToString().Trim();
                    string Other = "Bo.Code  " + dt.Rows[0]["tt_BorderCode"].ToString().Trim();
                    string Header = new DataWork().gettextdata("Select UnitName from unit");
                    string Header1 = Header.Substring(0, 25);
                    string Header2 = Header.Substring(27);
                    strb.Append("                " + Convert.ToChar(14).ToString() + "" + Header1.PadRight(34) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("    " + Convert.ToChar(14).ToString() + "" + Header2.PadRight(34) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("             *  T R U C K   T A R E   W E I G H M E N T   S L I P  *           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Year         : 2017-2018        Date         : " + DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToShortTimeString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Truck Number : " + dt.Rows[0]["tt_truckno"].ToString().Trim().PadRight(11) + " " + Convert.ToChar(14).ToString() + "Tare Slip No. : " + dt.Rows[0]["tt_TareSlipNo"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Token No.        : " + dt.Rows[0]["tt_TokTokenNo"].ToString().PadRight(15) + "  Date    : " + DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToShortTimeString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Challan No.      : " + dt.Rows[0]["tt_chalanNo"].ToString().PadRight(15) + "  Date    : " + DateTime.Parse(dt.Rows[0]["tt_DpDate"].ToString()).ToString("dd/MM/yyyy").PadRight(10) + "  Time : " + DateTime.Parse(dt.Rows[0]["tt_DispatchTime"].ToString()).ToShortTimeString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Centre Code/Name : " + gCode.Trim().PadRight(20) + "  ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Centre Clerk     : " + Clerk + "  ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Trans. code/Name : " + trCodeName.Trim().PadRight(20) + "  Category      : " + dt.Rows[0]["CaneCateg"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Loader Name      : " + Loder + "    ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Driver Name      : " + dt.Rows[0]["tt_DriverName"].ToString() + "    ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Other Info.      : " + Other + "    ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Gross Time       : " + a.PadRight(20) + "  ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Billa  Number    : " + dt.Rows[0]["tt_billano"].ToString().Trim().PadRight(15) + " " + Convert.ToChar(14).ToString() + "Gross Wt. : " + dt.Rows[0]["tt_grossWeight"].ToString().Trim().PadLeft(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Tare  Wt. : " + dt.Rows[0]["tt_tareWeight"].ToString().Trim().PadLeft(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Joona Wt. : " + dt.Rows[0]["tt_joonaWeight"].ToString().Trim().PadLeft(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                     " + "".PadRight(15) + " " + Convert.ToChar(14).ToString() + "Net   Wt. : " + dt.Rows[0]["tt_netWeight"].ToString().Trim().PadLeft(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("        (" + Constr.currentuserName + ")");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      Signature Weighment Clerk                     Sig. Checking Clerk        ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                          To be filled by Gatekeeper                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Serial No        :                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Date & Time      :                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Signature        :                                                           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    VibrantLib.print.Printtolpt.Print(strb.ToString());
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
                if (Dset != null) Dset = null;
                Cursor.Current = Cursors.Default;
            }
        }


        private void PrintMillPur()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = new DataWork().getdataset(" select M_NUMBER,M_DATE,M_CATEG,M_IND_NO,md_name,so_name,T_TokenNo,T_Date1,g_name,g_father,g_accnum,v_name,g_vill,g_code,M_GROSS,M_TARE,M_JOONA,M_AMOUNT,M_FinalWt,G_Date1,T_Dated,vr_name,g_accnum,Name,M_TotRate  from TareWtPrintView where  M_NUMBER='310066'").Tables[0];
                if (dt.Rows.Count > 0)
                {
                    string GDate = Convert.ToDateTime(dt.Rows[0]["G_Date1"].ToString()).ToShortTimeString();
                    string TDate = Convert.ToDateTime(dt.Rows[0]["M_DATE"].ToString()).ToShortTimeString();
                    Double WtWithJu = Convert.ToDouble(dt.Rows[0]["M_GROSS"].ToString()) - Convert.ToDouble(dt.Rows[0]["M_TARE"].ToString());
                    string VGCode = dt.Rows[0]["g_vill"].ToString().Trim() + "/" + dt.Rows[0]["g_code"].ToString().Trim();
                    StringBuilder strb = new StringBuilder();
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("2017-2018        " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + "  " + Convert.ToDateTime(dt.Rows[0]["M_DATE"].ToString()).ToShortDateString().Trim().PadRight(10) + "    2017-2018       " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + " " + Convert.ToDateTime(dt.Rows[0]["M_DATE"].ToString()).ToShortDateString().Trim().PadRight(10) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("MILL GATE         " + (dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).PadRight(19) + "        MILL GATE         " + (dt.Rows[0]["Name"].ToString().Trim() + "/" + dt.Rows[0]["vr_name"].ToString()).PadRight(15) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                        " + dt.Rows[0]["md_name"].ToString().PadRight(15) + "                        " + dt.Rows[0]["md_name"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  " + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(12) + " " + Convert.ToDateTime(dt.Rows[0]["T_Dated"].ToString()).ToShortDateString().PadRight(10) + "  " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(15) + "  " + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(15) + " " + Convert.ToDateTime(dt.Rows[0]["T_Dated"].ToString()).ToShortDateString().PadRight(10) + "  " + dt.Rows[0]["so_name"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(12) + "    " + Convert.ToDateTime(dt.Rows[0]["T_Date1"].ToString()).ToShortDateString().Trim().PadRight(10) + "                     " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(15) + "    " + Convert.ToDateTime(dt.Rows[0]["T_Date1"].ToString()).ToShortDateString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("    " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(15) + "  " + dt.Rows[0]["g_father"].ToString().Trim().PadRight(14) + "              " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(15) + "  " + dt.Rows[0]["g_father"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("    " + dt.Rows[0]["g_accnum"].ToString().PadRight(39) + "    " + dt.Rows[0]["g_accnum"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("" + dt.Rows[0]["v_name"].ToString().Trim().PadRight(15) + "      " + VGCode.PadRight(11) + "              " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(15) + "       " + VGCode.PadRight(11) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate.PadRight(8) + "                     " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate.PadRight(8) + "                     " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + WtWithJu.ToString().PadLeft(7) + "                                      " + WtWithJu.ToString().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                     " + dt.Rows[0]["M_TotRate"].ToString().Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim().PadRight(8) + "                            " + dt.Rows[0]["M_TotRate"].ToString().Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    VibrantLib.print.Printtolpt.Print(strb.ToString());
                    Cursor.Current = Cursors.Default;
                }
                else
                {
                    //MessageBox.Show("Data Not Found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                if (Dset != null) Dset = null;
                Cursor.Current = Cursors.Default;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string printcommands = ""; Int32 a;
            if(txtB1.Text!="")
            {
                a = Convert.ToInt32(txtB1.Text);
                printcommands += Convert.ToChar(a).ToString();
            }
            if(txtB2.Text!="")
            {
                a = Convert.ToInt32(txtB2.Text);
                printcommands += Convert.ToChar(a).ToString();
            }
            if(txtB3.Text!="")
            {
                a = Convert.ToInt32(txtB3.Text);
                printcommands += Convert.ToChar(a).ToString();
            }
            VibrantLib.print.Printtolpt.Print(printcommands);
        }
    }
}
