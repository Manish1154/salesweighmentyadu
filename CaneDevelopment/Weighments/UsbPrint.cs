using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes;
using System.IO.Ports;
using System.Diagnostics;
using System.IO;
using System.Data.SqlClient;
using System.Threading;

using VibrantLib.Speech;
using System.Media;
using VibrantLib.utility;
using System.Web;
using VibrantLib;
using VibrantLib.Classes.Tool;
using System.Xml.Serialization;
using VibrantLib.Classes.oracle;

namespace CaneDevelopment.Weighments
{
    public partial class UsbPrint : SForm
    {
        VibrantLib.Classes.Weighment.PurTare Tare = new VibrantLib.Classes.Weighment.PurTare();
        VibrantLib.Classes.Parameter.NumericParameter NumPar = new VibrantLib.Classes.Parameter.NumericParameter();
        VibrantLib.Classes.Weighment.Tare t = new VibrantLib.Classes.Weighment.Tare();
        VibrantLib.Classes.Season season = new Season();
        VibrantLib.Classes.Clerks clerk = new Clerks();
        public UsbPrint()
        {
            InitializeComponent();
        }
        string Mpr = "";
        private void UsbPrint_Load(object sender, EventArgs e)
        {
            san_form1.start();
            txtMprno.Text = Tare.get_text_data("Select isnull(MAX(M_NUMBER) ,'') from MILL_PUR where M_CENTRE in(293)");
           txtTareSlipNo.Text = Tare.get_text_data("Select isnull(MAX(tt_TareSlipNo) ,'') from TTare");
           
        }


        PurchyPrinting purchyprinting = new PurchyPrinting();
        PurchyPrintRoot purchyformat = null;
        PurchyPrintPage page = null;
        string filename = @"purchyprintingformat.purformat";

        private void LoadDesignFromFile(string filename)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(PurchyPrintRoot));
                StreamReader reader = new StreamReader(filename);
                purchyformat = (PurchyPrintRoot)serializer.Deserialize(reader);
                page = purchyformat.Report.Page;
                List<Element> elements = purchyformat.Report.Page.ViewElement;

                reader.Close();
                foreach (Element element in elements)
                {
                    if (element.GetType() == typeof(ValueElement))
                    {
                        ValueElement valueelement = (ValueElement)element;
                        Label currentlabel = new Label()
                        {
                            Text = valueelement.Value,
                            Top = valueelement.PointY,
                            Left = valueelement.PointX,
                            AutoSize = true,
                            Padding = new Padding(0),
                            Margin = new Padding(0)
                        };

                        ValueElement ve = new ValueElement()
                        {
                            Name = valueelement.Name,
                            ViewType = valueelement.ViewType,
                            Value = valueelement.Value
                        };
                        currentlabel.Tag = ve;


                    }
                    else
                    {

                    }

                }
            }
            catch (Exception ex)
            {               
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                PrintTokenNo1();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());                
            }
        }
        private void PrintTokenNo1()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = Tare.MillPurPrint(txtMprno.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    string PrintorNot = NumPar.AmountPrinOrNot();
                    string GrossDate = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string GrossTime = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("hh:mm tt");
                    string TareDate = DateTime.Parse(dt.Rows[0]["M_cr_date"].ToString()).ToString("dd/MM/yyyy");
                    string TareTime = DateTime.Parse(dt.Rows[0]["M_cr_date"].ToString()).ToString("hh:mm tt");
                    string TokenDate = DateTime.Parse(dt.Rows[0]["T_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string TokenTime = DateTime.Parse(dt.Rows[0]["T_Dated"].ToString()).ToString("dd/MM/yyyy");
                    string IssuedDate = DateTime.Parse(dt.Rows[0]["IS_DS_DT"].ToString()).ToString("dd/MM/yyyy");
                    Double WtWithJu = Convert.ToDouble(dt.Rows[0]["M_GROSS"].ToString()) - Convert.ToDouble(dt.Rows[0]["M_TARE"].ToString());
                    string VGCode = dt.Rows[0]["g_vill"].ToString().Trim() + "/" + dt.Rows[0]["g_code"].ToString().Trim();
                    string SEASON = season.GetSeasonYear();
                    StringBuilder strb = new StringBuilder();
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(20) + SEASON.PadRight(47) + SEASON);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(20) + TareDate.PadRight(46) + TareDate);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(8) + dt.Rows[0]["so_name"].ToString().PadRight(44) + dt.Rows[0]["so_name"].ToString());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(2) + dt.Rows[0]["b_name"].ToString().PadRight(47) + dt.Rows[0]["b_name"].ToString());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(2) + dt.Rows[0]["g_accnum"].ToString().PadRight(47) + dt.Rows[0]["g_accnum"].ToString());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(0) + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)) + "".PadRight(7) + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(25) + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)) + "".PadRight(7) + dt.Rows[0]["M_NUMBER"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + (dt.Rows[0]["g_father"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(15)) + "".PadRight(7) + dt.Rows[0]["g_code"].ToString().Trim().PadRight(25) + (dt.Rows[0]["g_father"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(15)) + "".PadRight(6) + dt.Rows[0]["g_code"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + dt.Rows[0]["M_centre"].ToString().Trim().PadRight(15) + "".PadRight(7) + dt.Rows[0]["M_ind_no"].ToString().Trim().PadRight(25) + dt.Rows[0]["M_centre"].ToString().Trim().PadRight(15) + "".PadRight(6) + dt.Rows[0]["M_ind_no"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + dt.Rows[0]["g_vill"].ToString().Trim().PadRight(15) + "".PadRight(7) + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(25) + dt.Rows[0]["g_vill"].ToString().Trim().PadRight(15) + "".PadRight(6) + dt.Rows[0]["T_TokenNo"].ToString());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(0) + (dt.Rows[0]["md_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["md_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["md_name"].ToString().Trim().PadRight(15)) + "".PadRight(6) + IssuedDate.ToString().Trim().PadRight(24) + (dt.Rows[0]["md_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["md_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["md_name"].ToString().Trim().PadRight(15)) + "".PadRight(6) + IssuedDate.ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    string IssuedType = dt.Rows[0]["IssueType"].ToString().Trim().Length > 15 ? dt.Rows[0]["IssueType"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["IssueType"].ToString().Trim();
                    //string IssuedType = "EARLY";
                    strb.Append("".PadRight(5) + IssuedType.PadRight(15) + "".PadRight(5) + dt.Rows[0]["M_GROSS"].ToString().Trim().PadRight(28) + IssuedType.PadRight(15) + "".PadRight(3) + dt.Rows[0]["M_GROSS"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    string SupType = dt.Rows[0]["name"].ToString().Trim().Length > 15 ? dt.Rows[0]["name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["name"].ToString().Trim();
                    strb.Append("".PadRight(5) + SupType.PadRight(15) + "".PadRight(5) + dt.Rows[0]["M_TARE"].ToString().Trim().PadRight(28) + SupType.PadRight(15) + "".PadRight(3) + dt.Rows[0]["M_TARE"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + TokenDate.PadRight(17) + "".PadRight(5) + WtWithJu.ToString().Trim().PadRight(25) + TokenDate.PadRight(15) + "".PadRight(6) + WtWithJu.ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + GrossDate.PadRight(17) + "".PadRight(5) + dt.Rows[0]["M_JOONA"].ToString().Trim().PadRight(25) + GrossDate.PadRight(15) + "".PadRight(6) + dt.Rows[0]["M_JOONA"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + TareDate.PadRight(17) + "".PadRight(5) + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadRight(25) + TareDate.PadRight(15) + "".PadRight(6) + dt.Rows[0]["M_FinalWt"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + dt.Rows[0]["Rate"].ToString().PadRight(17) + "".PadRight(5) + dt.Rows[0]["M_AMOUNT"].ToString().Trim().PadRight(25) + dt.Rows[0]["Rate"].ToString().PadRight(15) + "".PadRight(6) + dt.Rows[0]["M_AMOUNT"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("".PadRight(1) + dt.Rows[0]["M_AMOUNT"].ToString().PadRight(17) + "".PadRight(5) + "".ToString().Trim().PadRight(25) + dt.Rows[0]["M_AMOUNT"].ToString().PadRight(15) + "".PadRight(6) + "".ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //VibrantLib.print.Printtolpt.Print(strb.ToString());
                    StreamWriter writer = new StreamWriter("PritnTearWt.txt");
                    writer.Write(strb.ToString());
                    writer.Close();
                    PrintToPrint();
                    //System.Diagnostics.Process.Start("PritnTearWt.txt");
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
        System.IO.StreamReader fileToPrint;
        System.Drawing.Font printFont;

        

        private void PrintToPrint()
        {
            try
            {
                //string filepath = Application.StartupPath + @"\PritnTearWt.txt";
                //Process pro = Process.Start("Notepad.exe /p " + filepath);
                //System.Threading.Thread.Sleep(100);

                //pro.Close();
                fileToPrint = new System.IO.StreamReader("PritnTearWt.txt");
                printFont = new System.Drawing.Font("Lucida Console", 12);
                var lineCount = File.ReadAllLines("PritnTearWt.txt").Length;
                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 600);
                //DialogResult dr = printDialog1.ShowDialog();
                //if (dr == System.Windows.Forms.DialogResult.OK)
                //{
                printDocument1.Print();
                //}
                fileToPrint.Close();
            }
            catch (Exception ex)
            {


            }

        }

        private void PrintToPrint1()
        {
            try
            {
                //string filepath = Application.StartupPath + @"\PritnTearWt.txt";
                //Process pro = Process.Start("Notepad.exe /p " + filepath);
                //System.Threading.Thread.Sleep(100);

                //pro.Close();
                fileToPrint = new System.IO.StreamReader("abc.txt");
                printFont = new System.Drawing.Font("Lucida Console", 11);
                var lineCount = File.ReadAllLines("abc.txt").Length;
                printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("PaperA4", 1000, 600);
                //DialogResult dr = printDialog1.ShowDialog();
                //if (dr == System.Windows.Forms.DialogResult.OK)
                //{
                printDocument1.Print();
                //}
                fileToPrint.Close();
            }
            catch (Exception ex)
            {


            }

        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            string printdata = fileToPrint.ReadToEnd();
            e.Graphics.DrawString(printdata, printFont, Brushes.Black, 0, 0, new StringFormat());
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                PrintTokenNo();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void PrintTokenNo()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = t.GetPrintTareSlipDetails(txtTareSlipNo.Text.Trim());
                //DataTable dt = t.GetPrintTareSlipDetails("300002");

                if (dt.Rows.Count > 0)
                {

                    StringBuilder strb = new StringBuilder();
                    string gCode = dt.Rows[0]["tt_center"].ToString().Trim() + "/" + dt.Rows[0]["c_name"].ToString().Trim();
                    //string trCodeName = dt.Rows[0]["tt_Clerk"].ToString().Trim() + "/" + dt.Rows[0]["u_name"].ToString().Trim();
                    string trans = dt.Rows[0]["tt_trans"].ToString().Trim() + "/" + dt.Rows[0]["TR_NAME"].ToString().Trim();
                    string TTDate = DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToString("dd/MM/yyyy");
                    string TTDate1 = DateTime.Parse(dt.Rows[0]["tt_TokDatetime"].ToString()).ToString("hh:mm tt");
                    string GTDate = DateTime.Parse(dt.Rows[0]["tt_GroDateTime"].ToString()).ToString("dd/MM/yyyy");
                    string GTDate1 = DateTime.Parse(dt.Rows[0]["tt_GroDateTime"].ToString()).ToString("hh:mm tt");
                    string TareDate = DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToString("dd/MM/yyyy");
                    string TareDate1 = DateTime.Parse(dt.Rows[0]["CrDate"].ToString()).ToString("hh:mm tt");
                    string SEASON = season.GetSeasonYear();
                    string Header = season.GetUnitName();
                    strb.Append("" + Header.PadRight(34) + "                      ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("             *  T R U C K   T A R E   W E I G H M E N T   S L I P  *           ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("                                                                               ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("===============================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("         Date: " + TareDate.PadRight(19) + "CRUSHING SEASON:" + SEASON);
                    //tt_trans,tt_loader,TR_NAME,tt_billano,tt_tareWeight,tt_netWeight,tt_grossWeight,,
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("    Truck No : " + dt.Rows[0]["tt_truckno"].ToString().Trim().PadRight(20) + "      Token No: " + dt.Rows[0]["tt_TokTokenNo"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(" Centre Name : " + gCode.ToString().Trim().PadRight(20) + "    Challan No: " + dt.Rows[0]["tt_chalanNo"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("   Transpoter: " + trans.ToString().Trim().PadRight(20) + "        Loader: " + dt.Rows[0]["co_name"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Token Date : " + TTDate.Trim().PadRight(20) + "    Token Time: " + TTDate1.ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Gross Date : " + GTDate.Trim().PadRight(20) + "  Gross Weight: " + dt.Rows[0]["tt_grossWeight"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("  Gross Time : " + GTDate1.Trim().PadRight(20) + "   Tare Weight: " + dt.Rows[0]["tt_tareWeight"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("   Tare Date : " + TareDate.Trim().PadRight(20) + "  Joona Weight: " + dt.Rows[0]["tt_joonaWeight"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("   Tare Time : " + TareDate1.Trim().PadRight(20) + "    Net Weight: " + dt.Rows[0]["tt_netWeight"].ToString() + "");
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
                    //VibrantLib.print.Printtolpt.Print(strb.ToString());
                    StreamWriter writer = new StreamWriter("abc.txt");
                    writer.Write(strb.ToString());
                    writer.Close();
                    PrintToPrint1();
                    //System.Diagnostics.Process.Start("CentreTare.txt");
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

        private void button3_Click(object sender, EventArgs e)
        {
            if (txtTxtMillpur.Text.Trim().Length < 1)
            {
                MessageBox.Show("Pls Enter Millpurchy No");
                txtTxtMillpur.Focus();
                return;
            }           
            string Query = "SELECT * FROM VIEW_MILLPUR_PRINT where m_number=" + txtTxtMillpur.Text.Trim();
            DataTable PurchyData= OracleDb.get_Table(Query, Constr.constr);
            if (PurchyData != null && PurchyData.Rows.Count==0)
            {
                MessageBox.Show("Data Not Found");
                return;
            }            
            GWControl Ctrl = new GWControl();
            Ctrl.GetPurchyData(3, PurchyData);                      
        }
        private void LptTest()
        {
            DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                DataTable dt = Tare.MillPurPrint(txtMprno.Text.Trim());
                if (dt.Rows.Count > 0)
                {
                    string PrintorNot = NumPar.AmountPrinOrNot();
                    //string printcommands = "";
                    //printcommands += Convert.ToChar(27).ToString() + Convert.ToChar(106).ToString() + Convert.ToChar(10).ToString();
                    //VibrantLib.print.Printtolpt.Print(printcommands);
                    // FileStream fs2 = new FileStream("PritnTearWt.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);

                    // StreamWriter sr2;
                    //// string gCode = dt.Rows[0]["T_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["T_GrowerCode"].ToString().Trim();
                    // sr2 = new StreamWriter(fs2);
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("===========================================================================================");
                    // sr2.WriteLine("         2017-2018            " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + "  " + dt.Rows[0]["M_DATE"].ToString().Trim().PadRight(10) + "      2017-2018            " + dt.Rows[0]["M_NUMBER"].ToString().Trim().PadRight(10) + "  " + dt.Rows[0]["M_DATE"].ToString().Trim().PadRight(10) + "");
                    // sr2.WriteLine("            MILL GATE           " + dt.Rows[0]["M_CATEG"].ToString().Trim().PadRight(15) + "              MILL GATE           " + dt.Rows[0]["M_CATEG"].ToString().Trim().PadRight(15) + "");
                    // sr2.WriteLine("                                " + dt.Rows[0]["md_name"].ToString().PadRight(45) + "    " + dt.Rows[0]["md_name"].ToString() + "");
                    // sr2.WriteLine("                " + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(45) + "     " + dt.Rows[0]["M_IND_NO"].ToString().Trim() + "");
                    // sr2.WriteLine("                              " + dt.Rows[0]["T_Date1"].ToString().PadRight(10) + "  " + dt.Rows[0]["so_name"].ToString().Trim().PadRight(36) + " " + dt.Rows[0]["T_Date1"].ToString().PadRight(10) + "  " + dt.Rows[0]["so_name"].ToString().Trim() + "");
                    // sr2.WriteLine("              " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(15) + "     " + dt.Rows[0]["T_Date1"].ToString().Trim().PadRight(27) + "  " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(15) + "     " + dt.Rows[0]["T_Date1"].ToString().Trim() + "");
                    // sr2.WriteLine("                   " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["g_father"].ToString().Trim() + "  " + dt.Rows[0]["g_name"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["g_father"].ToString().Trim() + "");
                    // sr2.WriteLine("               " + "123".PadRight(25) + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(25) + "   " + dt.Rows[0]["g_code"].ToString().Trim() + "/" + dt.Rows[0]["g_vill"].ToString().Trim() + "  " + dt.Rows[0]["v_name"].ToString().Trim().PadRight(25) + "   " + dt.Rows[0]["g_code"].ToString().Trim() + "/" + dt.Rows[0]["g_vill"].ToString().Trim() + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_TARE"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_TARE"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("             " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadRight(25) + "  " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadRight(25) + "");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.WriteLine("===========================================================================================");
                    // sr2.WriteLine("                                                                                           ");
                    // sr2.Close();
                    // fs2.Close();
                    // //FrmPrint frmprint = new FrmPrint();
                    // //CrpeToken crReport = new CrpeToken();
                    // //crReport.SetDataSource(dt);
                    // //frmprint.crystalReportViewer1.ReportSource = crReport;
                    // //frmprint.crystalReportViewer1.RefreshReport();
                    // //frmprint.ShowDialog();
                    // Cursor.Current = Cursors.Default;
                    //PrintToPrint();
                    // string gCode = dt.Rows[0]["T_VillCode"].ToString().Trim() + "/" + dt.Rows[0]["T_GrowerCode"].ToString().Trim();
                    string GDate = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string GDate1 = DateTime.Parse(dt.Rows[0]["G_Date1"].ToString()).ToString("hh:mm tt");
                    string TDate = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString()).ToString("dd/MM/yyyy");
                    string TDate1 = DateTime.Parse(dt.Rows[0]["M_DATE"].ToString()).ToString("hh:mm tt");
                    string Date1 = DateTime.Parse(dt.Rows[0]["T_Date1"].ToString()).ToString("dd/MM/yyyy");
                    string tDated = DateTime.Parse(dt.Rows[0]["T_Dated"].ToString()).ToString("dd/MM/yyyy");
                    Double WtWithJu = Convert.ToDouble(dt.Rows[0]["M_GROSS"].ToString()) - Convert.ToDouble(dt.Rows[0]["M_TARE"].ToString());
                    string VGCode = dt.Rows[0]["g_vill"].ToString().Trim() + "/" + dt.Rows[0]["g_code"].ToString().Trim();
                    StringBuilder strb = new StringBuilder();
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);                    
                    strb.Append(TDate.Trim().PadRight(10) + "                  2019-2020          " + TDate.Trim().PadRight(10) + "            2019-2020       ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + VGCode.ToString().Trim().PadRight(10) + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(12) + "                        " + VGCode.ToString().Trim().PadRight(10) + "     " + dt.Rows[0]["T_TokenNo"].ToString().Trim().PadRight(12));
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)) + "".ToString().Trim().PadRight(15) + "              " + (dt.Rows[0]["g_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_name"].ToString().Trim().PadRight(15)));
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + (dt.Rows[0]["g_father"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(15)) + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(15) + "              " + (dt.Rows[0]["g_father"].ToString().Trim().Length > 15 ? dt.Rows[0]["g_father"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["g_father"].ToString().Trim().PadRight(15)) + "" + dt.Rows[0]["M_IND_NO"].ToString().Trim().PadRight(15));
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       MILL GATE         " + ((dt.Rows[0]["M_NUMBER"].ToString().Trim() + "".PadRight(18))) + "MILL GATE " + dt.Rows[0]["M_NUMBER"].ToString().Trim());
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + (dt.Rows[0]["v_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["v_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["v_name"].ToString().Trim().PadRight(15)) + " " + dt.Rows[0]["md_name"].ToString().PadRight(15) + "  " + (dt.Rows[0]["v_name"].ToString().Trim().Length > 15 ? dt.Rows[0]["v_name"].ToString().Trim().Substring(0, 15).PadRight(15) : dt.Rows[0]["v_name"].ToString().Trim().PadRight(15)) + " " + dt.Rows[0]["md_name"].ToString().PadRight(15) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("       " + ((dt.Rows[0]["Name"].ToString().Trim().PadRight(19))) + "                             " + ((dt.Rows[0]["Name"].ToString().Trim())));
                    strb.Append("    " + dt.Rows[0]["g_accnum"].ToString().PadRight(39) + "    " + dt.Rows[0]["g_accnum"].ToString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate1.PadRight(8) + "                     " + dt.Rows[0]["M_GROSS"].ToString().Trim().PadLeft(7) + "         " + GDate1.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate1.PadRight(8) + "                     " + dt.Rows[0]["M_TARE"].ToString().Trim().PadLeft(7) + "         " + TDate1.PadRight(8) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("      " + WtWithJu.ToString().PadLeft(7) + "                                      " + WtWithJu.ToString().PadLeft(7) + "");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_JOONA"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "                                      " + dt.Rows[0]["M_FinalWt"].ToString().Trim().PadLeft(7) + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //select M_NUMBER,M_DATE,M_CATEG,M_IND_NO,md_name,so_name,T_TokenNo,T_Date1,g_name,g_father,g_accnum,v_name,g_vill,g_code,M_GROSS,M_TARE,M_JOONA,M_AMOUNT,M_FinalWt,G_Date1,T_Dated,vr_name,g_accnum,Name,M_BD_CD                                                                            
                    if (PrintorNot == "1")
                    {
                        strb.Append("                     " + "".Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim().PadRight(8) + "                     " + "".Trim().PadRight(6) + "  " + dt.Rows[0]["M_AMOUNT"].ToString().Trim() + "");
                    }
                    else
                    {
                        strb.Append("                     ");
                    }
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //if (dt.Rows[0]["M_BD_CD"].ToString() != "0")
                    //{
                    //    strb.Append("                             ||                                               ||");
                    //}
                    //else
                    //{
                    //    strb.Append("                                                                               ");
                    //}
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                                                                               ");
                    //strb.Append("                                                                               ");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    VibrantLib.print.Printtolpt.Print(strb.ToString());
                    StreamWriter writer = new StreamWriter("PritnTearWt.txt");
                    writer.Write(strb.ToString());
                    writer.Close();
                    //PrintToPrint();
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

        private void button4_Click(object sender, EventArgs e)
        {
            if (TXTTRUCK.Text.Trim().Length < 1)
            {
                MessageBox.Show("Pls Enter GATEPASS No");
                TXTTRUCK.Focus();
                return;
            }
           string Query = "SELECT * FROM VIEW_TRUCK_PRINT where t_gatepass=" + TXTTRUCK.Text;
            DataTable PurchyData = OracleDb.get_Table(Query, Constr.constr);
            if (PurchyData != null && PurchyData.Rows.Count == 0)
            {
                MessageBox.Show("Data Not Found");
                return;
            }
            GWControl Ctrl = new GWControl();
            Ctrl.GetPurchyData(6, PurchyData);
        }
    }
}
