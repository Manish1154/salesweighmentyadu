using sql_san;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib;
using VibrantLib.utility;

namespace CaneDevelopment.Weighments.Report
{
    public partial class FrmHourlyCrushingReport : SForm
    {
        public FrmHourlyCrushingReport()
        {
            InitializeComponent();
        }
        VibrantLib.Classes.Season season = new VibrantLib.Classes.Season();
        VibrantLib.Classes.ModeOfSupply mode = new VibrantLib.Classes.ModeOfSupply();
        VibrantLib.Classes.Weighment.WeighmentReport weighmentRep = new VibrantLib.Classes.Weighment.WeighmentReport();
        DataTable ModStWt; string GateCode; //= new DataWork().gettextdata("Select S_SGT_Cd from Season");
        DateTime Hour = new DateTime(); DateTime ShiftB = new DateTime(); DateTime ShiftC = new DateTime(); Double HH = 0;Int32 ss=0;
        private void FrmHourlyCrushingReport_Load(object sender, EventArgs e)
        {
            san_form1.start();
            GateCode = season.getSeasonGateCode();
            DataTable dt12 = null;// season.getShitStartTime();
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            if (CDate.TimeOfDay > DateTime.Parse(dt12.Rows[0]["S_CheDateTime"].ToString()).TimeOfDay)
            {
                dtpDate.Value = CDate;
            }
            else
            {
                CDate = CDate.AddDays(-1);
                dtpDate.Value = CDate;
            }
            DataTable dt1 = season.GetShiftStartTimeGateCode();
            if(dt1.Rows.Count>0)
            {
                HH = Convert.ToDouble(dt1.Rows[0]["S_ShiftHour"].ToString());
                Hour =DateTime.ParseExact(dt1.Rows[0]["S_ShiftStartTime"].ToString(),"HH:mm:ss",null);
                ShiftB = Hour.AddHours(HH);
                ShiftC = Hour.AddHours(HH+HH);
                GateCode = dt1.Rows[0]["S_SGT_Cd"].ToString();
            }
            lblShiftA.Text = "<------" + Hour.ToString("hh tt").PadRight(5) + " TO " + Hour.AddHours(HH).ToString("hh tt").PadRight(5) + "------>";
            lblShiftB.Text = "<------" + ShiftB.ToString("hh tt").PadRight(5) + " TO " + ShiftB.AddHours(HH).ToString("hh tt").PadRight(5) + "------>";
            lblShiftC.Text = "<------" + ShiftC.ToString("hh tt").PadRight(5) + " TO " + ShiftC.AddHours(HH).ToString("hh tt").PadRight(5) + "------>";
            dataGridView1.Rows.Add(5);
            dataGridView2.Rows.Add(Convert.ToInt32(HH));
            dataGridView1[0, 0].Value = "CART";
            dataGridView1[0, 1].Value = "TROLLEY-S";
            dataGridView1[0, 2].Value = "TROLLEY-M";
            dataGridView1[0, 3].Value = "TROLLEY-L";
            dataGridView1[0, 4].Value = "CENTRE";
            dataGridView1[0,5].Value="  TOTAL :";
            for (int s = 0; s<Convert.ToInt32(HH); s++)
            {
                dataGridView2[0,s].Value = "" + Hour.ToString("hh tt").PadRight(5) + " TO " + Hour.AddHours(1).ToString("hh tt").PadRight(5) + "";
                dataGridView2[3, s].Value = "" + ShiftB.ToString("hh tt").PadRight(5) + " TO " + ShiftB.AddHours(1).ToString("hh tt").PadRight(5) + "";
                dataGridView2[6, s].Value = "" + ShiftC.ToString("hh tt").PadRight(5) + " TO " + ShiftC.AddHours(1).ToString("hh tt").PadRight(5) + "";
                Hour = Hour.AddHours(1);
                ShiftB = ShiftB.AddHours(1);
                ShiftC = ShiftC.AddHours(1);
            }
            Hour=Hour.AddHours(-HH);
            ShiftB = ShiftB.AddHours(-HH);
            ShiftC = ShiftC.AddHours(-HH);
            dataGridView2[0, 8].Value = "      TOTAL : ";
            HourlyCrushingReport();
            timer1.Start();
           // dataGridView1.Rows[dataGridView1.Rows.Count - 1].DefaultCellStyle.BackColor = Color.LightCoral;
            //dataGridView1.Rows[dataGridView1.Rows.Count - 1].DefaultCellStyle.ForeColor = Color.Blue;
           // dataGridView1[0, dataGridView1.Rows.Count - 1].Style.BackColor = Color.White;
            //dataGridView1[0, dataGridView1.Rows.Count - 1].Style.ForeColor = Color.Red;
            //ModStWt = new DataWork().getdataset("Select isnull(md_qty,0) as md_qty,md_code, md_name from Mode").Tables[0];
            //foreach(DataRow dr in ModStWt.Rows)
            //{
            //    ModeStWt MDS = new ModeStWt();
            //    MDS.ModCode = Convert.ToInt32(dr["md_code"].ToString());
            //    MDS.ModeName = dr["md_name"].ToString();
            //    MDS.Wt = Convert.ToDecimal(dr["md_qty"].ToString());
            //    ModSW.Add(MDS);
            //}
           
        }
        List<ModeStWt> ModSW=new List<ModeStWt>();
        
        class ModeStWt
        {
            public int ModCode;
            public string ModeName;
            public Decimal Wt;
        }
        private void PrintTokenToPrinter()
        {
             DataSet Dset = null;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                if (dataGridView1.Rows.Count > 0)
                {
                    DataTable dt = new DataTable();
                    StringBuilder strb = new StringBuilder();
                    strb.Append("                                               Hourly Crushing Report                             ");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(" Date : " + dtpDate.Text + "                                                                                Time : " + dtpDate.Value.ToShortTimeString() + "");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("====================================================================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append(" MODE      |<----OUT YARD----->|<----AT DONGA----->|<-------ON DATE CRUSHED------->|<-------TO DATE CRUSHED------->");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("           |    NO.     WEIGHT |    NO.     WEIGHT |      NO.       WEIGHT     AVG.|      NO.       WEIGHT     AVG.");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("====================================================================================================================");
                    for (int a = 0; a<dataGridView1.Rows.Count;a++ )
                    {
                        if(a==4 || a==5)
                        {
                            strb.Append(VibrantLib.print.Printtolpt.crlf);
                            strb.Append("====================================================================================================================");
                        }
                        strb.Append(VibrantLib.print.Printtolpt.crlf);
                        strb.Append(" " + dataGridView1[0, a].Value.ToString().PadRight(10) + " " + (dataGridView1[1, a].Value == null ? "0" : dataGridView1[1, a].Value).ToString().PadLeft(7) + " " + Value((dataGridView1[2, a].Value == null ? "0.00" : dataGridView1[2, a].Value).ToString()).PadLeft(10) + "  " + (dataGridView1[3, a].Value == null ? "0" : dataGridView1[3, a].Value).ToString().PadLeft(7) + " " + Value((dataGridView1[4, a].Value == null ? "0.00" : dataGridView1[4, a].Value).ToString()).PadLeft(10) + "   " + (dataGridView1[5, a].Value == null ? "0" : dataGridView1[5, a].Value).ToString().PadLeft(8) + " " + Value((dataGridView1[6, a].Value == null ? "0.00" : dataGridView1[6, a].Value).ToString()).PadLeft(12) + " " + Value((dataGridView1[7, a].Value == null ? "0.00" : dataGridView1[7, a].Value).ToString()).PadLeft(8) + "  " + (dataGridView1[8, a].Value == null ? "0" : dataGridView1[8, a].Value).ToString().PadLeft(8) + " " + Value((dataGridView1[9, a].Value == null ? "0.00" : dataGridView1[9, a].Value).ToString()).PadLeft(12) + " " + Value((dataGridView1[10, a].Value == null ? "0.00" : dataGridView1[10, a].Value).ToString()).PadLeft(8) + "");
                    }
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    strb.Append("====================================================================================================================");
                    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("====================================================================================================================");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("                <---" + lblShiftA.Text.Substring(7, 14) + "--->                 <---" + lblShiftB.Text.Substring(7, 14) + "--->                 <---" + lblShiftC.Text.Substring(7, 14) + "--->");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("====================================================================================================================");
                    ////for(int b=0;b<dataGridView2.Rows.Count-1;b++)
                    //{
                    //    strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //    strb.Append(" " + dataGridView2[0, b].Value.ToString() + " " + Value((dataGridView2[1, b].Value == null ? "0.00" : dataGridView2[1, b].Value).ToString()).PadLeft(10) + " " + Value((dataGridView2[2, b].Value == null ? "0.00" : dataGridView2[2, b].Value).ToString()).PadLeft(10) + " | " + (dataGridView2[3, b].Value == null ? "0.00" : dataGridView2[3, b].Value).ToString().PadRight(14) + " " + Value((dataGridView2[4, b].Value == null ? "0.00" : dataGridView2[4, b].Value).ToString()).PadLeft(10) + " " + Value((dataGridView2[5, b].Value == null ? "0.00" : dataGridView2[5, b].Value).ToString()).PadLeft(10) + " | " + (dataGridView2[6, b].Value == null ? "0.00" : dataGridView2[6, b].Value).ToString().PadRight(14) + " " + Value((dataGridView2[7, b].Value == null ? "0.00" : dataGridView2[7, b].Value).ToString()).PadLeft(10) + " " + Value((dataGridView2[8, b].Value == null ? "0.00" : dataGridView2[8, b].Value).ToString()).PadLeft(10) + "");
                    //}
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("====================================================================================================================");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("      TOTAL :   " + lblTOTA.Text.PadLeft(15) + "                        " + lblTOTB.Text.PadLeft(15) + "                        "+lblTOTC.Text.PadLeft(15)+"");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("====================================================================================================================");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("  Rate  Of Crush : " + lblRateOfCr.Text.PadLeft(10) + "       Exp. Cane Crushed : "+lblExp.Text.PadLeft(10)+"");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("  06 AM To 06 PM : " + lbl6amto.Text.PadLeft(10) + "          06 PM To 06 AM : "+lbl6PM.Text.PadLeft(10)+"");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("  Total Crushed  : " + lblTotal.Text.PadLeft(10) + "         TO DATE CRUSHED : "+Value(dataGridView1[9,5].Value.ToString()).PadLeft(10)+"");
                    //strb.Append(VibrantLib.print.Printtolpt.crlf);
                    //strb.Append("\f\r\n");
                    try
                    {
                        FileStream fs2 = new FileStream("HOURLYCRUSHING.txt", FileMode.OpenOrCreate, FileAccess.ReadWrite);
                        fs2.SetLength(0);
                        StreamWriter sr2 = new StreamWriter(fs2);
                        sr2.Write(strb);
                        sr2.Close();
                        fs2.Close();
                        //System.Diagnostics.Process.Start("HOURLYCRUSHING.txt");
                        //VibrantLib.print.Printtolpt.Print(strb.ToString());
                        frmTextReport frm = new frmTextReport("CrushingReport.txt", strb.ToString());
                        frm.ShowDialog();
                        Cursor.Current = Cursors.Default;
                    }
                    catch (Exception ex)
                    {

                    }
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

        public decimal TruncateDecimal(decimal value, int precision)
        {
            decimal step = (decimal)Math.Pow(10, precision);
            int tmp = (int)Math.Truncate(step * value);
            return tmp / step;
        }
        //private void PrintTokenNo()
        //{
        //    DataSet Dset = null;
        //    try
        //    {
        //        Cursor.Current = Cursors.WaitCursor;
        //        string query = "SELECT isnull(outyardNo,0) as outyardNo, isnull(ondongaNo,0)as ondongaNo,isnull(ondongaWt,0.00)as ondongaWt,ISNULL( tearcountNo,0) as tearcountNo,ISNULL(netweight,0.00) as netweight,ISNULL(T_ModSupp,0)as T_ModSupp,ISNULL(totalweight,0) as totalweight,ISNULL(totalcount,0)as totalcount ,ISNULL(md_name,0) as md_name from HourlyCrushingReport1 d1 where CONVERT(nvarchar,T_date1,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.Day + "' ";
        //        DataTable dt = new DataWork().getdataset(query).Tables[0];
        //        if (dt.Rows.Count > 0)
        //        {
        //            decimal Avg=0;
        //            for(int b=0;b<dt.Rows.Count;b++)
        //            {
        //                Avg=0;
        //               if(dt.Rows[b]["md_name"].ToString().ToUpper()=="CART")
        //               {
        //                  dataGridView1[1,0].Value=dt.Rows[b]["outyardNo"].ToString();
        //                   if(Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString())==0)
        //                   {
        //                       dataGridView1[2, 0].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["netweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["tearcountNo"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[2, 0].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                   }
        //                   dataGridView1[3,0].Value=dt.Rows[b]["ondongaNo"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["ondongaNo"].ToString())==0)
        //                   {
        //                       dataGridView1[4, 0].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[4, 0].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                   }
        //                   dataGridView1[5,0].Value=dt.Rows[b]["tearcountNo"].ToString();
        //                   dataGridView1[6,0].Value=dt.Rows[b]["netweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[7, 0].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[7, 0].Value = Avg;
        //                   }
        //                   dataGridView1[8,0].Value=dt.Rows[b]["totalcount"].ToString();
        //                   dataGridView1[9,0].Value=dt.Rows[b]["totalweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["totalcount"].ToString()) == 0)
        //                   {
        //                       var CStWtOY = ModSW.Where(it => it.ModeName == "CART").ToList();
        //                       dataGridView1[2, 0].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[4, 0].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       dataGridView1[10, 0].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["totalweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["totalcount"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       if (Convert.ToDecimal(dataGridView1[2, 0].Value.ToString())==0)
        //                       {
        //                           dataGridView1[2, 0].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       }
        //                       if (Convert.ToDecimal(dataGridView1[4, 0].Value.ToString()) == 0)
        //                       {
        //                           dataGridView1[4, 0].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       }
        //                       dataGridView1[10, 0].Value = Avg;
        //                   }
        //               }
        //               else if(dt.Rows[b]["md_name"].ToString().ToUpper()=="TRIPLER")
        //               {
        //                   dataGridView1[1,1].Value=dt.Rows[b]["outyardNo"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[2, 1].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["netweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["tearcountNo"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[2, 1].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                   }
        //                   dataGridView1[3,1].Value=dt.Rows[b]["ondongaNo"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["ondongaNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[4, 1].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[4, 1].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                   }
        //                   dataGridView1[5,1].Value=dt.Rows[b]["tearcountNo"].ToString();
        //                   dataGridView1[6,1].Value=dt.Rows[b]["netweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[7, 1].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[7, 1].Value = Avg;
        //                   }
        //                   dataGridView1[8,1].Value=dt.Rows[b]["totalcount"].ToString();
        //                   dataGridView1[9,1].Value=dt.Rows[b]["totalweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["totalcount"].ToString()) == 0)
        //                   {
        //                       var CStWtOY = ModSW.Where(it => it.ModeName == "TRIPLER").ToList();
        //                       dataGridView1[2, 1].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[4, 1].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       dataGridView1[10, 1].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["totalweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["totalcount"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       if (Convert.ToDecimal(dataGridView1[2, 1].Value.ToString()) == 0)
        //                       {
        //                           dataGridView1[2, 1].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       }
        //                       if (Convert.ToDecimal(dataGridView1[4, 1].Value.ToString()) == 0)
        //                       {
        //                           dataGridView1[4, 1].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       }
        //                       dataGridView1[10, 1].Value = Avg;
        //                   }
        //               }
        //               else if(dt.Rows[b]["md_name"].ToString().ToUpper()=="TROLLEY")
        //               {
        //                   dataGridView1[1,2].Value=dt.Rows[b]["outyardNo"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[2, 2].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["netweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["tearcountNo"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[2, 2].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                   }
        //                   dataGridView1[3,2].Value=dt.Rows[b]["ondongaNo"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["ondongaNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[4, 2].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[4, 2].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                   }
                          
        //                   dataGridView1[5,2].Value=dt.Rows[b]["tearcountNo"].ToString();
        //                   dataGridView1[6,2].Value=dt.Rows[b]["netweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[7, 2].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[7, 2].Value = Avg;
        //                   }
        //                   dataGridView1[8,2].Value=dt.Rows[b]["totalcount"].ToString();
        //                   dataGridView1[9,2].Value=dt.Rows[b]["totalweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["totalcount"].ToString()) == 0)
        //                   {
        //                       var CStWtOY = ModSW.Where(it => it.ModeName == "TROLLEY").ToList();
        //                       dataGridView1[2, 2].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[4, 2].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       dataGridView1[10, 2].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["totalweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["totalcount"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       if (Convert.ToDecimal(dataGridView1[2, 2].Value.ToString()) == 0)
        //                       {
        //                           dataGridView1[2, 2].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       }
        //                       if (Convert.ToDecimal(dataGridView1[4, 2].Value.ToString()) == 0)
        //                       {
        //                           dataGridView1[4, 2].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       }
        //                       dataGridView1[10, 2].Value = Avg;
        //                   }
        //               }
        //               else if(dt.Rows[b]["md_name"].ToString().ToUpper()=="TRUCK-GROSS210")
        //               {
        //                   dataGridView1[1,3].Value=dt.Rows[b]["outyardNo"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[2, 3].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["netweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["tearcountNo"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[2, 3].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                   }
        //                   dataGridView1[3,3].Value=dt.Rows[b]["ondongaNo"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["ondongaNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[4, 3].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[4, 3].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                   }
        //                   dataGridView1[5,3].Value=dt.Rows[b]["tearcountNo"].ToString();
        //                   dataGridView1[6,3].Value=dt.Rows[b]["netweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["tearcountNo"].ToString()) == 0)
        //                   {
        //                       dataGridView1[7, 3].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       dataGridView1[7, 3].Value = Avg;
        //                   }
        //                   dataGridView1[8,3].Value=dt.Rows[b]["totalcount"].ToString();
        //                   dataGridView1[9,3].Value=dt.Rows[b]["totalweight"].ToString();
        //                   if (Convert.ToInt32(dt.Rows[b]["totalcount"].ToString()) == 0)
        //                   {
        //                       var CStWtOY = ModSW.Where(it => it.ModeName == "TRUCK-GROSS210").ToList();
        //                       dataGridView1[2, 3].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       dataGridView1[4, 3].Value = CStWtOY[0].Wt * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       dataGridView1[10, 3].Value = "0.00";
        //                   }
        //                   else
        //                   {
        //                       Avg = Convert.ToDecimal(dt.Rows[b]["totalweight"].ToString()) / Convert.ToDecimal(dt.Rows[b]["totalcount"].ToString());
        //                       Avg = TruncateDecimal(Avg, 2);
        //                       if (Convert.ToDecimal(dataGridView1[2, 3].Value.ToString()) == 0)
        //                       {
        //                           dataGridView1[2, 3].Value = Avg * Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                       }
        //                       if (Convert.ToDecimal(dataGridView1[4, 3].Value.ToString()) == 0)
        //                       {
        //                           dataGridView1[4, 3].Value = Avg * Convert.ToDecimal(dt.Rows[b]["ondongaNo"].ToString());
        //                       }
        //                       dataGridView1[10, 3].Value = Avg;
        //                   }
        //               }

        //            }
        //            DataTable dt1 = new DataWork().getdataset("select isnull(COUNT(tt_Challan_No)-COUNT(tg_chalan_no),0) as OutYard,isnull(COUNT(tg_chalan_no)-COUNT(tt_chalanNo),0) as ondongaCount,isnull(SUM(tg_gross_Weight)-SUM(tt_grossWeight),0.00) as ondongaWt,isnull(COUNT(tt_chalanNo),0) as tearcount,isnull(SUM(tt_netWeight),0.00) as NetWeight,isnull((select sum(tt_netWeight) from TTare),0.00) as  totalweight,isnull((select count(tt_netWeight) from TTare),0) totalcount from (Ttoken t left join TGross g on t.tt_Challan_No=g.tg_chalan_no) left join TTare m on tg_chalan_no=tt_chalanNo where CONVERT(nvarchar,tt_TokenDate,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.Day + "' ").Tables[0];
        //            dataGridView1[1,4].Value = dt1.Rows[0]["OutYard"].ToString();
        //            if (Convert.ToInt32(dt1.Rows[0]["tearcount"].ToString()) == 0)
        //            {
        //                dataGridView1[2,4].Value = "0.00";
        //            }
        //            else
        //            {
        //                Avg = Convert.ToDecimal(dt1.Rows[0]["NetWeight"].ToString()) / Convert.ToDecimal(dt1.Rows[0]["tearcount"].ToString());
        //                Avg = TruncateDecimal(Avg, 2);
        //                //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
        //                dataGridView1[2, 4].Value = Avg * Convert.ToDecimal(dt1.Rows[0]["OutYard"].ToString());
        //            }
        //            dataGridView1[3, 4].Value = dt1.Rows[0]["ondongaCount"].ToString();
        //            if (Convert.ToInt32(dt1.Rows[0]["ondongaCount"].ToString()) == 0)
        //            {
        //                dataGridView1[4, 4].Value = "0.00";
        //            }
        //            else
        //            {
        //                dataGridView1[4, 4].Value = Avg * Convert.ToDecimal(dt1.Rows[0]["ondongaCount"].ToString());
        //            }
        //            dataGridView1[5, 4].Value = dt1.Rows[0]["tearcount"].ToString();
        //            dataGridView1[6, 4].Value = dt1.Rows[0]["NetWeight"].ToString();
        //            if (Convert.ToInt32(dt1.Rows[0]["tearcount"].ToString()) == 0)
        //            {
        //                dataGridView1[7, 4].Value = "0.00";
        //            }
        //            else
        //            {
        //                dataGridView1[7, 4].Value = Avg;
        //            }
        //            dataGridView1[8, 4].Value = dt1.Rows[0]["totalcount"].ToString();
        //            dataGridView1[9, 4].Value = dt1.Rows[0]["totalweight"].ToString();
        //            if (Convert.ToInt32(dt1.Rows[0]["totalcount"].ToString()) == 0)
        //            {
        //                dataGridView1[10, 4].Value = "0.00";
        //            }
        //            else
        //            {
        //                Avg = Convert.ToDecimal(dt1.Rows[0]["totalweight"].ToString()) / Convert.ToDecimal(dt1.Rows[0]["totalcount"].ToString());
        //                Avg = TruncateDecimal(Avg, 2);
        //                if (Convert.ToDecimal(dataGridView1[2, 4].Value.ToString()) == 0)
        //                {
        //                    dataGridView1[2, 4].Value = Avg * Convert.ToDecimal(dt1.Rows[0]["OutYard"].ToString());
        //                }
        //                if (Convert.ToDecimal(dataGridView1[4, 4].Value.ToString()) == 0)
        //                {
        //                    dataGridView1[4, 4].Value = Avg * Convert.ToDecimal(dt1.Rows[0]["ondongaCount"].ToString());
        //                }
        //                dataGridView1[10, 4].Value = Avg;
        //            }
        //            dataGridView1[1, 5].Value = Convert.ToInt32(dataGridView1[1, 0].Value) + Convert.ToInt32(dataGridView1[1, 1].Value) + Convert.ToInt32(dataGridView1[1, 2].Value) + Convert.ToInt32(dataGridView1[1, 3].Value) + Convert.ToInt32(dataGridView1[1, 4].Value);
        //            dataGridView1[2, 5].Value = Convert.ToDouble(dataGridView1[2, 0].Value) + Convert.ToDouble(dataGridView1[2, 1].Value) + Convert.ToDouble(dataGridView1[2, 2].Value) + Convert.ToDouble(dataGridView1[2, 3].Value) + Convert.ToDouble(dataGridView1[2, 4].Value);
        //            dataGridView1[3, 5].Value = Convert.ToInt32(dataGridView1[3, 0].Value) + Convert.ToInt32(dataGridView1[3, 1].Value) + Convert.ToInt32(dataGridView1[3, 2].Value) + Convert.ToInt32(dataGridView1[3, 3].Value) + Convert.ToInt32(dataGridView1[3, 4].Value);
        //            dataGridView1[4, 5].Value = Convert.ToDouble(dataGridView1[4, 0].Value) + Convert.ToDouble(dataGridView1[4, 1].Value) + Convert.ToDouble(dataGridView1[4, 2].Value) + Convert.ToDouble(dataGridView1[4, 3].Value) + Convert.ToDouble(dataGridView1[4, 4].Value);
        //            dataGridView1[5, 5].Value = Convert.ToInt32(dataGridView1[5, 0].Value) + Convert.ToInt32(dataGridView1[5, 1].Value) + Convert.ToInt32(dataGridView1[5, 2].Value) + Convert.ToInt32(dataGridView1[5, 3].Value) + Convert.ToInt32(dataGridView1[5, 4].Value);
        //            dataGridView1[6, 5].Value = Convert.ToDouble(dataGridView1[6, 0].Value) + Convert.ToDouble(dataGridView1[6, 1].Value) + Convert.ToDouble(dataGridView1[6, 2].Value) + Convert.ToDouble(dataGridView1[6, 3].Value) + Convert.ToDouble(dataGridView1[6, 4].Value);
        //            if (Convert.ToInt32(dataGridView1[5, 5].Value.ToString()) ==0)
        //            {
        //                dataGridView1[7, 5].Value = "0.00";
        //            }
        //            else
        //            {
        //                Avg = Convert.ToDecimal(dataGridView1[6, 5].Value) / Convert.ToDecimal(dataGridView1[5, 5].Value);
        //                Avg = TruncateDecimal(Avg, 2);
        //                dataGridView1[7, 5].Value = Avg;
        //            }
        //            dataGridView1[8, 5].Value = Convert.ToInt32(dataGridView1[8, 0].Value) + Convert.ToInt32(dataGridView1[8, 1].Value) + Convert.ToInt32(dataGridView1[8, 2].Value) + Convert.ToInt32(dataGridView1[8, 3].Value) + Convert.ToInt32(dataGridView1[8, 4].Value);
        //            dataGridView1[9, 5].Value = Convert.ToDouble(dataGridView1[9, 0].Value) + Convert.ToDouble(dataGridView1[9, 1].Value) + Convert.ToDouble(dataGridView1[9, 2].Value) + Convert.ToDouble(dataGridView1[9, 3].Value) + Convert.ToDouble(dataGridView1[9, 4].Value);
        //            if (Convert.ToInt32(dataGridView1[8, 5].Value.ToString()) ==0)
        //            {
        //                dataGridView1[10, 5].Value = "0.00";
        //            }
        //            else
        //            {
        //                Avg = Convert.ToDecimal(dataGridView1[9, 5].Value) / Convert.ToDecimal(dataGridView1[8, 5].Value);
        //                Avg = TruncateDecimal(Avg, 2);
        //                dataGridView1[10, 5].Value = Avg;
        //            }
        //            DataTable dt3 = new DataWork().getdataset("select ROW_NUMBER() over (order by datepart(hour,M_DATE)) rownum , SUM(M_finalwt) as FinWt,datepart(hour,M_DATE) as hou from MILL_PUR where CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.Day + "' group by M_finalwt,datepart(hour,M_DATE)").Tables[0];
        //            if(dt3.Rows.Count>0)
        //            {
        //                int HShiftA = Convert.ToInt32(Hour.ToString("HH")); int HShiftB = Convert.ToInt32(ShiftB.ToString("HH")); int HShiftC = Convert.ToInt32(ShiftC.ToString("HH")); Int32 SHH = Convert.ToInt32(HH); string s = ""; Int32 r = 0;

        //                for (int c = 0; c < dt3.Rows.Count; c++)
        //                {
        //                    if (HShiftA + SHH > Convert.ToInt32(dt3.Rows[c]["hou"].ToString()))
        //                    {
        //                        r = Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) - HShiftA;
        //                        dataGridView2[1, r].Value = dt3.Rows[c]["FinWt"].ToString();
        //                    }
        //                    else if (HShiftB + SHH > Convert.ToInt32(dt3.Rows[c]["hou"].ToString()))
        //                    {
        //                        r = Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) - HShiftB;
        //                        dataGridView2[4, r].Value = dt3.Rows[c]["FinWt"].ToString();
        //                    }
        //                    else if (HShiftC + SHH > Convert.ToInt32(dt3.Rows[c]["hou"].ToString()))
        //                    {
        //                        r = Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) - HShiftC;
        //                        dataGridView2[7, r].Value = dt3.Rows[c]["FinWt"].ToString();
        //                    }
        //                }
        //                for (int c = 0; c < Convert.ToInt32(HH); c++)
        //                {
        //                    if (c == 0)
        //                    {
        //                        dataGridView2[2, c].Value = dataGridView2[1, c].Value;
        //                        dataGridView2[5, c].Value = dataGridView2.Rows[c].Cells[4].Value;
        //                        dataGridView2[8, c].Value = dataGridView2[7, c].Value;
        //                    }
        //                    else
        //                    {
        //                        dataGridView2[2, c].Value = Convert.ToDouble(dataGridView2[1, c].Value) + Convert.ToDouble(dataGridView2[2, c - 1].Value);
        //                        dataGridView2[5, c].Value = Convert.ToDouble(dataGridView2[4, c].Value) + Convert.ToDouble(dataGridView2[5, c - 1].Value);
        //                        dataGridView2[8, c].Value = Convert.ToDouble(dataGridView2[7, c].Value) + Convert.ToDouble(dataGridView2[8, c - 1].Value);
        //                    }
        //                    //try
        //                    //{
        //                    //    r = Convert.ToInt32(dt3.Select("hou = '" + HShiftA + "'")[0][0].ToString());
        //                    //    dataGridView2[1, c].Value = dt3.Rows[r - 1]["FinWt"].ToString();
        //                    //    HShiftA++;
        //                    //}
        //                    //catch
        //                    //{
        //                    //    HShiftA++;
        //                    //}
        //                    //try
        //                    //{
        //                    //    r = Convert.ToInt32(dt3.Select("hou = '" + HShiftB + "'")[0][0].ToString());
        //                    //    dataGridView2[4, c].Value = dt3.Rows[r - 1]["FinWt"].ToString();
        //                    //    HShiftB++;
        //                    //}
        //                    //catch
        //                    //{
        //                    //    HShiftB++;
        //                    //}
        //                    //try
        //                    //{
        //                    //    r = Convert.ToInt32(dt3.Select("hou = '" + HShiftC + "'")[0][0].ToString());
        //                    //    dataGridView2[7, c].Value = dt3.Rows[r - 1]["FinWt"].ToString();
        //                    //    HShiftC++;
        //                    //}
        //                    //catch
        //                    //{
        //                    //    HShiftC++;
        //                    //}
        //                }
        //            }
        //            dataGridView2[1, dataGridView2.Rows.Count - 1].Value = dataGridView2[2, dataGridView2.Rows.Count - 2].Value;
        //            dataGridView2[4, dataGridView2.Rows.Count - 1].Value = dataGridView2[5, dataGridView2.Rows.Count - 2].Value;
        //            dataGridView2[7, dataGridView2.Rows.Count - 1].Value = dataGridView2[8, dataGridView2.Rows.Count - 2].Value;
        //            if (dataGridView2[1, dataGridView2.Rows.Count - 1].Value!=null)
        //            {
        //                lblTOTA.Text = dataGridView2[1, dataGridView2.Rows.Count - 1].Value.ToString();
        //            }
        //            if (dataGridView2[4, dataGridView2.Rows.Count - 1].Value!=null)
        //            {
        //                lblTOTB.Text = dataGridView2[4, dataGridView2.Rows.Count - 1].Value.ToString();
        //            }
        //            if (dataGridView2[7, dataGridView2.Rows.Count - 1].Value!=null)
        //            {
        //                lblTOTC.Text = dataGridView2[7, dataGridView2.Rows.Count - 1].Value.ToString();
        //            }
        //            decimal D = 0;
        //            decimal Total = Convert.ToDecimal(dataGridView2[1, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[4, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[7, dataGridView2.Rows.Count - 1].Value);
        //            D = Total / 24;
        //            D = TruncateDecimal(D,2);
        //            lblRateOfCr.Text =Value(D.ToString());
        //            D = D * 24;
        //            lblExp.Text =Value(D.ToString());
        //            lblTotal.Text = Value(Total.ToString());
        //            Int32 ah = 12 - Convert.ToInt32(HH);
        //            Total = Convert.ToDecimal(dataGridView2[1, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[5, ah - 1].Value);
        //            lbl6amto.Text = Value(Total.ToString());
        //            Total = Convert.ToDecimal(dataGridView2[7, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[4, dataGridView2.Rows.Count - 1].Value) - Convert.ToDecimal(dataGridView2[5, ah - 1].Value);
        //            lbl6PM.Text = Value(Total.ToString());
        //            //VibrantLib.print.Printtolpt.Print(strb.ToString());
        //            Cursor.Current = Cursors.Default;
        //        }
        //        else
        //        {
        //           // MessageBox.Show("Data Not Found");
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message);
        //    }
        //    finally
        //    {
        //        if (Dset != null) Dset = null;
        //        Cursor.Current = Cursors.Default;
        //    }
        //}

        private void HourlyCrushingReport()
        {
            try
            {
                string OnlyShiftStateTime = season.GetOnleShiftStartTime();
                double totalchour = utility.GetShiftRunningHours(dtpDate.Value, TimeSpan.Parse(OnlyShiftStateTime));
                DataTable dt = mode.GetModeQuantity();
                if (dt.Rows.Count > 0)
                {
                    decimal Avg = 0;
                    for (int b = 0; b < dt.Rows.Count; b++)
                    {
                        Avg = 0;
                        if (dt.Rows[b]["md_name"].ToString().Contains("CART"))
                        {
                            dataGridView1[5, 0].Value = weighmentRep.GetOnDateCrushingCountNoOfVehicle(dt.Rows[b]["md_code"].ToString(),dtpDate.Value, GateCode) ;//new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE="+GateCode+""); //dt.Rows[b]["tearcountNo"].ToString();
                            dataGridView1[6, 0].Value = weighmentRep.GetOnDateCruchingQuantity(dt.Rows[b]["md_code"].ToString(),dtpDate.Value,GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE="+GateCode+""); //dt.Rows[b]["netweight"].ToString();
                            dataGridView1[1, 0].Value = weighmentRep.GetCountVehicleOUTYard(dt.Rows[b]["md_code"].ToString(),GateCode); //new DataWork().gettextdata("Select ISnull(Count(T_IndentNo),0) from Token where T_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and T_CentreCode="+GateCode+"");
                            if (Convert.ToInt32(dataGridView1[5, 0].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 0].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[6, 0].Value.ToString()) / Convert.ToDecimal(dataGridView1[5, 0].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
                                dataGridView1[2, 0].Value = Avg * Convert.ToDecimal(dataGridView1[1, 0].Value.ToString());
                            }
                            dataGridView1[3, 0].Value = weighmentRep.GetCountVehicleATDonga(dt.Rows[b]["md_code"].ToString(),GateCode); //new DataWork().gettextdata("Select ISnull(Count(G_IndentNo),0) from Gross where G_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and G_TokCentre="+GateCode+"");//dt.Rows[b]["ondongaNo"].ToString();
                            if (Convert.ToInt32(dataGridView1[3, 0].Value) == 0)
                            {
                                dataGridView1[4, 0].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[4, 0].Value = Avg * Convert.ToDecimal(dataGridView1[3, 0].Value.ToString());
                            }
                            //dataGridView1[5, 0].Value = dt.Rows[b]["tearcountNo"].ToString();
                            //dataGridView1[6, 0].Value = dt.Rows[b]["netweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[5, 0].Value.ToString()) == 0)
                            {
                                dataGridView1[7, 0].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[7, 0].Value = Avg;
                            }
                            dataGridView1[8, 0].Value = weighmentRep.GetCountVehicleTODate(dt.Rows[b]["md_code"].ToString(),dtpDate.Value,GateCode); //new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE="+GateCode+"");//dt.Rows[b]["totalcount"].ToString();
                            dataGridView1[9, 0].Value = weighmentRep.GetTODateQuantity(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["totalweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[8, 0].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 0].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[1, 0].Value.ToString());
                                dataGridView1[4, 0].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[3, 0].Value.ToString());
                                dataGridView1[10, 0].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[9, 0].Value.ToString()) / Convert.ToDecimal(dataGridView1[8, 0].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //if (Convert.ToDecimal(dataGridView1[2, 0].Value.ToString()) == 0)
                                //{
                                    dataGridView1[2, 0].Value = Avg * Convert.ToDecimal(dataGridView1[1, 0].Value.ToString());
                                //}
                                //if (Convert.ToDecimal(dataGridView1[4, 0].Value.ToString()) == 0)
                                //{
                                    dataGridView1[4, 0].Value = Avg * Convert.ToDecimal(dataGridView1[3, 0].Value.ToString());
                                //}
                                dataGridView1[10, 0].Value = Avg;
                            }
                        }
                        else if (dt.Rows[b]["md_name"].ToString().Contains("TROLLEY GT-45"))
                        {
                            dataGridView1[5, 1].Value = weighmentRep.GetOnDateCrushingCountNoOfVehicle(dt.Rows[b]["md_code"].ToString(),dtpDate.Value,GateCode); //new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "'  and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["tearcountNo"].ToString();
                            dataGridView1[6, 1].Value = weighmentRep.GetOnDateCruchingQuantity(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["netweight"].ToString();
                            dataGridView1[1, 1].Value = weighmentRep.GetCountVehicleOUTYard(dt.Rows[b]["md_code"].ToString(), GateCode); //new DataWork().gettextdata("Select ISnull(Count(T_IndentNo),0) from Token where T_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and T_CentreCode="+GateCode+"");
                            if (Convert.ToInt32(dataGridView1[5, 1].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 1].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[6, 1].Value.ToString()) / Convert.ToDecimal(dataGridView1[5, 1].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
                                dataGridView1[2, 1].Value = Avg * Convert.ToDecimal(dataGridView1[1, 1].Value.ToString());
                            }
                            dataGridView1[3, 1].Value = weighmentRep.GetCountVehicleATDonga(dt.Rows[b]["md_code"].ToString(), GateCode); //new DataWork().gettextdata("Select ISnull(Count(G_IndentNo),0) from Gross where G_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and G_TokCentre="+GateCode+"");//dt.Rows[b]["ondongaNo"].ToString();
                            if (Convert.ToInt32(dataGridView1[3, 1].Value) == 0)
                            {
                                dataGridView1[4, 1].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[4, 1].Value = Avg * Convert.ToDecimal(dataGridView1[3, 1].Value.ToString());
                            }
                            //dataGridView1[5, 0].Value = dt.Rows[b]["tearcountNo"].ToString();
                            //dataGridView1[6, 0].Value = dt.Rows[b]["netweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[5, 1].Value.ToString()) == 0)
                            {
                                dataGridView1[7, 1].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[7, 1].Value = Avg;
                            }
                            dataGridView1[8, 1].Value = weighmentRep.GetCountVehicleTODate(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + " ");//dt.Rows[b]["totalcount"].ToString();
                            dataGridView1[9, 1].Value = weighmentRep.GetTODateQuantity(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["totalweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[8, 1].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 1].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[1, 1].Value.ToString());
                                dataGridView1[4, 1].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[3, 1].Value.ToString());
                                dataGridView1[10, 1].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[9, 1].Value.ToString()) / Convert.ToDecimal(dataGridView1[8, 1].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //if (Convert.ToDecimal(dataGridView1[2, 1].Value.ToString()) == 0)
                                //{
                                    dataGridView1[2, 1].Value = Avg * Convert.ToDecimal(dataGridView1[1, 1].Value.ToString());
                                //}
                                //if (Convert.ToDecimal(dataGridView1[4, 1].Value.ToString()) == 0)
                                //{
                                    dataGridView1[4, 1].Value = Avg * Convert.ToDecimal(dataGridView1[3, 1].Value.ToString());
                                //}
                                dataGridView1[10, 1].Value = Avg;
                            }
                        }
                        else if (dt.Rows[b]["md_name"].ToString().Contains("TROLLEY"))
                        {
                            dataGridView1[5, 2].Value = weighmentRep.GetOnDateCrushingCountNoOfVehicle("2,3,5", dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["tearcountNo"].ToString();
                            dataGridView1[6, 2].Value = weighmentRep.GetOnDateCruchingQuantity("2,3,5", dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["netweight"].ToString();
                            dataGridView1[1, 2].Value = weighmentRep.GetCountVehicleOUTYard("2,3,5", GateCode); //new DataWork().gettextdata("Select ISnull(Count(T_IndentNo),0) from Token where T_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and T_CentreCode="+GateCode+"");
                            if (Convert.ToInt32(dataGridView1[5, 2].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 2].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[6, 2].Value.ToString()) / Convert.ToDecimal(dataGridView1[5, 2].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
                                dataGridView1[2, 2].Value = Avg * Convert.ToDecimal(dataGridView1[1, 2].Value.ToString());
                            }
                            dataGridView1[3, 2].Value = weighmentRep.GetCountVehicleATDonga("2,3,5", GateCode); //new DataWork().gettextdata("Select ISnull(Count(G_IndentNo),0) from Gross where G_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and G_TokCentre="+GateCode+"");//dt.Rows[b]["ondongaNo"].ToString();
                            if (Convert.ToInt32(dataGridView1[3, 2].Value) == 0)
                            {
                                dataGridView1[4, 2].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[4, 2].Value = Avg * Convert.ToDecimal(dataGridView1[3, 2].Value.ToString());
                            }
                            //dataGridView1[5, 0].Value = dt.Rows[b]["tearcountNo"].ToString();
                            //dataGridView1[6, 0].Value = dt.Rows[b]["netweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[5, 2].Value.ToString()) == 0)
                            {
                                dataGridView1[7, 2].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[7, 2].Value = Avg;
                            }
                            dataGridView1[8, 2].Value = weighmentRep.GetCountVehicleTODate("2,3,5", dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + "");//dt.Rows[b]["totalcount"].ToString();
                            dataGridView1[9, 2].Value = weighmentRep.GetTODateQuantity("2,3,5", dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["totalweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[8, 2].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 2].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[1, 2].Value.ToString());
                                dataGridView1[4, 2].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[3, 2].Value.ToString());
                                dataGridView1[10,2].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[9, 2].Value.ToString()) / Convert.ToDecimal(dataGridView1[8, 2].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //if (Convert.ToDecimal(dataGridView1[2, 2].Value.ToString()) == 0)
                                //{
                                    dataGridView1[2, 2].Value = Avg * Convert.ToDecimal(dataGridView1[1, 2].Value.ToString());
                                //}
                                //if (Convert.ToDecimal(dataGridView1[4, 2].Value.ToString()) == 0)
                                //{
                                    dataGridView1[4, 2].Value = Avg * Convert.ToDecimal(dataGridView1[3, 2].Value.ToString());
                                //}
                                dataGridView1[10, 2].Value = Avg;
                            }
                        }
                        else if (dt.Rows[b]["md_name"].ToString().Contains("TRUCK"))
                        {
                            dataGridView1[5, 3].Value = weighmentRep.GetOnDateCrushingCountNoOfVehicle(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["tearcountNo"].ToString();
                            dataGridView1[6, 3].Value = weighmentRep.GetOnDateCruchingQuantity(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["netweight"].ToString();
                            dataGridView1[1, 3].Value = weighmentRep.GetCountVehicleOUTYard(dt.Rows[b]["md_code"].ToString(), GateCode); //new DataWork().gettextdata("Select ISnull(Count(T_IndentNo),0) from Token where T_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and T_CentreCode="+GateCode+"");
                            if (Convert.ToInt32(dataGridView1[5, 3].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 3].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[6, 3].Value.ToString()) / Convert.ToDecimal(dataGridView1[5, 3].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
                                dataGridView1[2, 3].Value = Avg * Convert.ToDecimal(dataGridView1[1, 3].Value.ToString());
                            }
                            dataGridView1[3, 3].Value = weighmentRep.GetCountVehicleATDonga(dt.Rows[b]["md_code"].ToString(), GateCode); //new DataWork().gettextdata("Select ISnull(Count(G_IndentNo),0) from Gross where G_ModSupp=" + dt.Rows[b]["md_code"].ToString() + " and G_TokCentre="+GateCode+"");//dt.Rows[b]["ondongaNo"].ToString();
                            if (Convert.ToInt32(dataGridView1[3, 3].Value) == 0)
                            {
                                dataGridView1[4, 3].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[4, 3].Value = Avg * Convert.ToDecimal(dataGridView1[3, 3].Value.ToString());
                            }
                            //dataGridView1[5, 0].Value = dt.Rows[b]["tearcountNo"].ToString();
                            //dataGridView1[6, 0].Value = dt.Rows[b]["netweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[5, 3].Value.ToString()) == 0)
                            {
                                dataGridView1[7, 3].Value = "0.00";
                            }
                            else
                            {
                                dataGridView1[7, 3].Value = Avg;
                            }
                            dataGridView1[8, 3].Value = weighmentRep.GetCountVehicleTODate(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Count(M_IND_NO),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + "");//dt.Rows[b]["totalcount"].ToString();
                            dataGridView1[9, 3].Value = weighmentRep.GetTODateQuantity(dt.Rows[b]["md_code"].ToString(), dtpDate.Value, GateCode); //new DataWork().gettextdata("Select Isnull(Sum(M_FinalWt),0) from MILL_PUR where M_MODE=" + dt.Rows[b]["md_code"].ToString() + " and CONVERT(nvarchar,M_DATE,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + ""); //dt.Rows[b]["totalweight"].ToString();
                            if (Convert.ToInt32(dataGridView1[8, 3].Value.ToString()) == 0)
                            {
                                dataGridView1[2, 3].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[1, 3].Value.ToString());
                                dataGridView1[4, 3].Value = Convert.ToDecimal(dt.Rows[b]["md_qty"].ToString()) * Convert.ToDecimal(dataGridView1[3, 3].Value.ToString());
                                dataGridView1[10, 3].Value = "0.00";
                            }
                            else
                            {
                                Avg = Convert.ToDecimal(dataGridView1[9, 3].Value.ToString()) / Convert.ToDecimal(dataGridView1[8, 3].Value.ToString());
                                Avg = TruncateDecimal(Avg, 2);
                                //if (Convert.ToDecimal(dataGridView1[2, 3].Value.ToString()) == 0)
                                //{
                                    dataGridView1[2, 3].Value = Avg * Convert.ToDecimal(dataGridView1[1, 3].Value.ToString());
                                //}
                                //if (Convert.ToDecimal(dataGridView1[4, 3].Value.ToString()) == 0)
                                //{
                                    dataGridView1[4, 3].Value = Avg * Convert.ToDecimal(dataGridView1[3, 3].Value.ToString());
                                //}
                                dataGridView1[10, 3].Value = Avg;
                            }
                        }

                    }
                    //DataTable dt1 = new DataWork().getdataset("select isnull(COUNT(tt_Challan_No)-COUNT(tg_chalan_no),0) as OutYard,isnull(COUNT(tg_chalan_no)-COUNT(tt_chalanNo),0) as ondongaCount,isnull(SUM(tg_gross_Weight)-SUM(tt_grossWeight),0.00) as ondongaWt,isnull(COUNT(tt_chalanNo),0) as tearcount,isnull(SUM(tt_netWeight),0.00) as NetWeight,isnull((select sum(tt_netWeight) from TTare),0.00) as  totalweight,isnull((select count(tt_netWeight) from TTare),0) totalcount from (Ttoken t left join TGross g on t.tt_Challan_No=g.tg_chalan_no) left join TTare m on tg_chalan_no=tt_chalanNo where CONVERT(nvarchar,tt_TokenDate,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.Day + "' ").Tables[0];
                    dataGridView1[5, 4].Value = weighmentRep.GetCentreVehicleCountOnDate(dtpDate.Value, GateCode); //new DataWork().gettextdata("Select IsNull(Count(tt_chalanNo),0) from TTare where CONVERT(nvarchar,tt_date,111) ='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and tt_center!="+GateCode+"");//dt1.Rows[0]["tearcount"].ToString();
                    dataGridView1[6, 4].Value = weighmentRep.GetCentreOnDateQuantity(dtpDate.Value, GateCode); //new DataWork().gettextdata("Select IsNull(Sum(tt_netWeight),0) from TTare where CONVERT(nvarchar,tt_date,111) ='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and tt_center!="+GateCode+"");//dt1.Rows[0]["NetWeight"].ToString();
                    dataGridView1[1, 4].Value = weighmentRep.GetCentreVehicleCountOUTYard(GateCode);//new DataWork().gettextdata("Select ISnull(Count(tt_Challan_No),0) from Ttoken where  tt_CenterCode!="+GateCode+""); //dt1.Rows[0]["OutYard"].ToString();
                    if (Convert.ToInt32(dataGridView1[5, 4].Value.ToString()) == 0)
                    {
                        dataGridView1[2, 4].Value = "0.00";
                    }
                    else
                    {
                        Avg = Convert.ToDecimal(dataGridView1[6, 4].Value.ToString()) / Convert.ToDecimal(dataGridView1[5, 4].Value.ToString());
                        Avg = TruncateDecimal(Avg, 2);
                        //Avg=Avg*Convert.ToDecimal(dt.Rows[b]["outyardNo"].ToString());
                        dataGridView1[2, 4].Value = Avg * Convert.ToDecimal(dataGridView1[1, 4].Value.ToString());
                    }
                    dataGridView1[3, 4].Value = weighmentRep.GetCentreVehicleCountATDonga(GateCode); //new DataWork().gettextdata("Select ISnull(Count(tg_chalan_no),0) from TGross where  tg_center_code!="+GateCode+""); //dt1.Rows[0]["ondongaCount"].ToString();
                    if (Convert.ToInt32(dataGridView1[3, 4].Value.ToString()) == 0)
                    {
                        dataGridView1[4, 4].Value = "0.00";
                    }
                    else
                    {
                        dataGridView1[4, 4].Value = Avg * Convert.ToDecimal(dataGridView1[3, 4].Value.ToString());
                    }
                    if (Convert.ToInt32(dataGridView1[5, 4].Value.ToString()) == 0)
                    {
                        dataGridView1[7, 4].Value = "0.00";
                    }
                    else
                    {
                        dataGridView1[7, 4].Value = Avg;
                    }
                    dataGridView1[8, 4].Value = weighmentRep.GetCentreVehicleCountTODate(dtpDate.Value, GateCode); //new DataWork().gettextdata("Select IsNull(Count(tt_chalanNo),0) from TTare where CONVERT(nvarchar,tt_date,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and tt_center!=" + GateCode + ""); //dt1.Rows[0]["totalcount"].ToString();
                    dataGridView1[9, 4].Value = weighmentRep.GetCentreTODateQuantity(dtpDate.Value, GateCode); //new DataWork().gettextdata("Select IsNull(Sum(tt_netWeight),0) from TTare where CONVERT(nvarchar,tt_date,111)<='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and tt_center!=" + GateCode + "");//dt1.Rows[0]["totalweight"].ToString();
                    if (Convert.ToInt32(dataGridView1[8, 4].Value.ToString()) == 0)
                    {

                        dataGridView1[10, 4].Value = "0.00";
                    }
                    else
                    {
                        Avg = Convert.ToDecimal(dataGridView1[9, 4].Value.ToString()) / Convert.ToDecimal(dataGridView1[8, 4].Value.ToString());
                        Avg = TruncateDecimal(Avg, 2);
                        //if (Convert.ToDecimal(dataGridView1[2, 4].Value.ToString()) == 0)
                        //{
                            dataGridView1[2, 4].Value = Avg * Convert.ToDecimal(dataGridView1[1, 4].Value.ToString());
                        //}
                        //if (Convert.ToDecimal(dataGridView1[4, 4].Value.ToString()) == 0)
                        //{
                            dataGridView1[4, 4].Value = Avg * Convert.ToDecimal(dataGridView1[3, 4].Value.ToString());
                        //}
                        dataGridView1[10, 4].Value = Avg;
                    }
                    dataGridView1[1, 5].Value = Convert.ToInt32(dataGridView1[1, 0].Value) + Convert.ToInt32(dataGridView1[1, 1].Value) + Convert.ToInt32(dataGridView1[1, 2].Value) + Convert.ToInt32(dataGridView1[1, 3].Value) + Convert.ToInt32(dataGridView1[1, 4].Value);
                    dataGridView1[2, 5].Value = Convert.ToDouble(dataGridView1[2, 0].Value) + Convert.ToDouble(dataGridView1[2, 1].Value) + Convert.ToDouble(dataGridView1[2, 2].Value) + Convert.ToDouble(dataGridView1[2, 3].Value) + Convert.ToDouble(dataGridView1[2, 4].Value);
                    dataGridView1[3, 5].Value = Convert.ToInt32(dataGridView1[3, 0].Value) + Convert.ToInt32(dataGridView1[3, 1].Value) + Convert.ToInt32(dataGridView1[3, 2].Value) + Convert.ToInt32(dataGridView1[3, 3].Value) + Convert.ToInt32(dataGridView1[3, 4].Value);
                    dataGridView1[4, 5].Value = Convert.ToDouble(dataGridView1[4, 0].Value) + Convert.ToDouble(dataGridView1[4, 1].Value) + Convert.ToDouble(dataGridView1[4, 2].Value) + Convert.ToDouble(dataGridView1[4, 3].Value) + Convert.ToDouble(dataGridView1[4, 4].Value);
                    dataGridView1[5, 5].Value = Convert.ToInt32(dataGridView1[5, 0].Value) + Convert.ToInt32(dataGridView1[5, 1].Value) + Convert.ToInt32(dataGridView1[5, 2].Value) + Convert.ToInt32(dataGridView1[5, 3].Value) + Convert.ToInt32(dataGridView1[5, 4].Value);
                    dataGridView1[6, 5].Value = Convert.ToDouble(dataGridView1[6, 0].Value) + Convert.ToDouble(dataGridView1[6, 1].Value) + Convert.ToDouble(dataGridView1[6, 2].Value) + Convert.ToDouble(dataGridView1[6, 3].Value) + Convert.ToDouble(dataGridView1[6, 4].Value);
                    if (Convert.ToInt32(dataGridView1[5, 5].Value.ToString()) == 0)
                    {
                        dataGridView1[7, 5].Value = "0.00";
                    }
                    else
                    {
                        Avg = Convert.ToDecimal(dataGridView1[6, 5].Value) / Convert.ToDecimal(dataGridView1[5, 5].Value);
                        Avg = TruncateDecimal(Avg, 2);
                        dataGridView1[7, 5].Value = Avg;
                    }
                    dataGridView1[8, 5].Value = Convert.ToInt32(dataGridView1[8, 0].Value) + Convert.ToInt32(dataGridView1[8, 1].Value) + Convert.ToInt32(dataGridView1[8, 2].Value) + Convert.ToInt32(dataGridView1[8, 3].Value) + Convert.ToInt32(dataGridView1[8, 4].Value);
                    dataGridView1[9, 5].Value = Convert.ToDouble(dataGridView1[9, 0].Value) + Convert.ToDouble(dataGridView1[9, 1].Value) + Convert.ToDouble(dataGridView1[9, 2].Value) + Convert.ToDouble(dataGridView1[9, 3].Value) + Convert.ToDouble(dataGridView1[9, 4].Value);
                    if (Convert.ToInt32(dataGridView1[8, 5].Value.ToString()) == 0)
                    {
                        dataGridView1[10, 5].Value = "0.00";
                    }
                    else
                    {
                        Avg = Convert.ToDecimal(dataGridView1[9, 5].Value) / Convert.ToDecimal(dataGridView1[8, 5].Value);
                        Avg = TruncateDecimal(Avg, 2);
                        dataGridView1[10, 5].Value = Avg;
                    }
                    for (int c = 0; c < dataGridView2.Rows.Count; c++)
                    {
                        dataGridView2[1, c].Value = "0.00";
                        dataGridView2[4, c].Value = "0.00";
                        dataGridView2[7, c].Value = "0.00";
                        dataGridView2[2, c].Value = "0.00";
                        dataGridView2[5, c].Value = "0.00";
                        dataGridView2[8, c].Value = "0.00";
                    }

                    #region Gate Cruss
                    DataTable dt3 = weighmentRep.GetGateHourWiseCrushing(dtpDate.Value, GateCode); //new DataWork().getdataset("select ROW_NUMBER() over (order by datepart(hour,M_DATE)) rownum , SUM(M_finalwt) as FinWt,datepart(hour,M_DATE) as hou from MILL_PUR where CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + " group by M_finalwt,datepart(hour,M_DATE)").Tables[0];
                    if (dt3.Rows.Count > 0)
                    {
                        int HShiftA = Convert.ToInt32(Hour.ToString("HH")); int HShiftB = Convert.ToInt32(ShiftB.ToString("HH")); int HShiftC = Convert.ToInt32(ShiftC.ToString("HH")); Int32 SHH = Convert.ToInt32(HH); string s = ""; Int32 r = 0;

                        for (int c = 0; c < dt3.Rows.Count; c++)
                        {
                            if (dt3.Rows[c]["hou"].ToString() == "10" || c==51)
                            {
                                int a = 0;
                            }
                            if (HShiftA + SHH > Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) && Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) >= 10)
                            {
                                r = Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) - HShiftA;
                                dataGridView2[1, r].Value = Convert.ToDouble(dataGridView2[1, r].Value.ToString()) + Convert.ToDouble(dt3.Rows[c]["FinWt"].ToString());
                            }
                            else if ((HShiftB + SHH > Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) && Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) >= 18) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 0) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 1))
                            {
                                //|| (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 0) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 1)
                                r = Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) - HShiftB;
                                if (r < 0)
                                { 
                                    r = 6 + Convert.ToInt32(dt3.Rows[c]["hou"].ToString());
                                }
                                dataGridView2[4, r].Value = Convert.ToDouble(dataGridView2[4, r].Value.ToString()) + Convert.ToDouble(dt3.Rows[c]["FinWt"].ToString());
                            }
                            else if (HShiftC + SHH > Convert.ToInt32(dt3.Rows[c]["hou"].ToString()))
                            {
                                if (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) < 2)
                                {
                                    r = 2;
                                    if (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) > 0)
                                    {
                                        r += Convert.ToInt32(dt3.Rows[c]["hou"].ToString());
                                    }
                                    //dataGridView2[7, r].Value =Convert.ToDouble(dataGridView2[7, r].Value.ToString()) + Convert.ToDouble(dt3.Rows[c]["FinWt"].ToString());
                                }
                                else
                                {
                                    r = Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) - HShiftC;
                                    dataGridView2[7, r].Value = Convert.ToDouble(dataGridView2[7, r].Value.ToString()) + Convert.ToDouble(dt3.Rows[c]["FinWt"].ToString());
                                }
                            }
                            if (dt3.Rows.Count - 1 == c)
                            {
                               // dataGridView2[4, r].Style.BackColor = Color.RoyalBlue;
                            }
                        }
                    #endregion
                        //for (int c = 0; c < Convert.ToInt32(HH); c++)
                        //{
                        //    if (c == 0)
                        //    {
                        //        dataGridView2[2, c].Value = dataGridView2[1, c].Value;
                        //        dataGridView2[5, c].Value = dataGridView2.Rows[c].Cells[4].Value;
                        //        dataGridView2[8, c].Value = dataGridView2[7, c].Value;
                        //    }
                        //    else
                        //    {
                        //        dataGridView2[2, c].Value = Convert.ToDouble(dataGridView2[1, c].Value) + Convert.ToDouble(dataGridView2[2, c - 1].Value);
                        //        dataGridView2[5, c].Value = Convert.ToDouble(dataGridView2[4, c].Value) + Convert.ToDouble(dataGridView2[5, c - 1].Value);
                        //        dataGridView2[8, c].Value = Convert.ToDouble(dataGridView2[7, c].Value) + Convert.ToDouble(dataGridView2[8, c - 1].Value);
                        //    }
                        //    //try
                        //    //{
                        //    //    r = Convert.ToInt32(dt3.Select("hou = '" + HShiftA + "'")[0][0].ToString());
                        //    //    dataGridView2[1, c].Value = dt3.Rows[r - 1]["FinWt"].ToString();
                        //    //    HShiftA++;
                        //    //}
                        //    //catch
                        //    //{
                        //    //    HShiftA++;
                        //    //}
                        //    //try
                        //    //{
                        //    //    r = Convert.ToInt32(dt3.Select("hou = '" + HShiftB + "'")[0][0].ToString());
                        //    //    dataGridView2[4, c].Value = dt3.Rows[r - 1]["FinWt"].ToString();
                        //    //    HShiftB++;
                        //    //}
                        //    //catch
                        //    //{
                        //    //    HShiftB++;
                        //    //}
                        //    //try
                        //    //{
                        //    //    r = Convert.ToInt32(dt3.Select("hou = '" + HShiftC + "'")[0][0].ToString());
                        //    //    dataGridView2[7, c].Value = dt3.Rows[r - 1]["FinWt"].ToString();
                        //    //    HShiftC++;
                        //    //}
                        //    //catch
                        //    //{
                        //    //    HShiftC++;
                        //    //}
                        //}
                    }
                    DataTable dt4 = weighmentRep.GetCentreHourWiseCrushing(dtpDate.Value,GateCode); //new DataWork().getdataset("select ROW_NUMBER() over (order by datepart(hour,tt_date)) rownum , SUM(tt_netWeight) as FinWt,datepart(hour,tt_date) as hou from TTare where CONVERT(nvarchar,tt_date,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and tt_center!=" + GateCode + " group by tt_netWeight,datepart(hour,tt_date)").Tables[0];
                    if (dt4.Rows.Count > 0)
                    {
                        int HShiftA = Convert.ToInt32(Hour.ToString("HH")); int HShiftB = Convert.ToInt32(ShiftB.ToString("HH")); int HShiftC = Convert.ToInt32(ShiftC.ToString("HH")); Int32 SHH = Convert.ToInt32(HH); string s = ""; Int32 r = 0; 

                        for (int c = 0; c < dt4.Rows.Count; c++)
                        {
                            if (HShiftA + SHH > Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) && Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) >= 10)
                            {
                                r = Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) - HShiftA;
                                dataGridView2[1, r].Value = Convert.ToDouble(dataGridView2[1, r].Value.ToString()) + Convert.ToDouble(dt4.Rows[c]["FinWt"].ToString()); 
                            }
                            else if ((HShiftB + SHH > Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) && Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) >= 18) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 0) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 1))
                            {
                                r = Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) - HShiftB;
                                if (r < 0)
                                {
                                    r = 6 + Convert.ToInt32(dt3.Rows[c]["hou"].ToString());
                                }
                                dataGridView2[4, r].Value = Convert.ToDouble(dataGridView2[4, r].Value.ToString()) + Convert.ToDouble(dt4.Rows[c]["FinWt"].ToString());
                            }
                            /*
                              else if ((HShiftB + SHH > Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) && Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) >= 18) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 0) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 1))
                        {
                            //|| (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 0) || (Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) == 1)
                            r = Convert.ToInt32(dt3.Rows[c]["hou"].ToString()) - HShiftB;
                            if (r < 0)
                            { 
                                r = 6 + Convert.ToInt32(dt3.Rows[c]["hou"].ToString());
                            }
                            dataGridView2[4, r].Value = Convert.ToDouble(dataGridView2[4, r].Value.ToString()) + Convert.ToDouble(dt3.Rows[c]["FinWt"].ToString());
                        }
                             */

                            else if (HShiftC + SHH > Convert.ToInt32(dt4.Rows[c]["hou"].ToString()))
                            {
                                if (Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) < 2)
                                {
                                    r = 2;
                                    if (Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) > 0)
                                    {
                                        r += Convert.ToInt32(dt4.Rows[c]["hou"].ToString());
                                    }
                                    //dataGridView2[7, r].Value = Convert.ToDouble(dataGridView2[7, r].Value.ToString()) + Convert.ToDouble(dt4.Rows[c]["FinWt"].ToString());
                                }
                                else
                                {
                                    r = Convert.ToInt32(dt4.Rows[c]["hou"].ToString()) - HShiftC;
                                    dataGridView2[7, r].Value = Convert.ToDouble(dataGridView2[7, r].Value.ToString()) + Convert.ToDouble(dt4.Rows[c]["FinWt"].ToString());
                                }
                                
                            }
                        }
                    }
                    double A = 0; double B = 0; double C = 0;
                    for (int d = 0; d < Convert.ToInt32(HH);d++ )
                    {
                        A += Convert.ToDouble(dataGridView2[1, d].Value);
                        B += Convert.ToDouble(dataGridView2[4, d].Value);
                        C += Convert.ToDouble(dataGridView2[7, d].Value);
                    }
                    dataGridView2[1, dataGridView2.Rows.Count - 1].Value = A;
                    dataGridView2[4, dataGridView2.Rows.Count - 1].Value = B;
                    dataGridView2[7, dataGridView2.Rows.Count - 1].Value = C;
                    for (int c = 0; c < Convert.ToInt32(HH); c++)
                    {
                        if (c == 0)
                        {
                            dataGridView2[2, c].Value = dataGridView2[1, c].Value;
                            if (dataGridView2.Rows[c].Cells[4].Value != null && B>0)
                            {
                                dataGridView2[5, c].Value = Convert.ToDouble(dataGridView2.Rows[c].Cells[4].Value.ToString()) + A;
                            }
                            else
                            {
                                dataGridView2[5, c].Value = dataGridView2.Rows[c].Cells[4].Value;
                            }
                            if (dataGridView2[7, c].Value != null && C>0)
                            {
                                dataGridView2[8, c].Value = Convert.ToDouble(dataGridView2[7, c].Value.ToString())+A+B;
                            }
                            else
                            {
                                dataGridView2[8, c].Value = dataGridView2[7, c].Value;
                            }
                        }
                        else
                        {
                            dataGridView2[2, c].Value = Convert.ToDouble(dataGridView2[1, c].Value) + Convert.ToDouble(dataGridView2[2, c - 1].Value);
                            dataGridView2[5, c].Value = Convert.ToDouble(dataGridView2[4, c].Value) + Convert.ToDouble(dataGridView2[5, c - 1].Value);
                            dataGridView2[8, c].Value = Convert.ToDouble(dataGridView2[7, c].Value) + Convert.ToDouble(dataGridView2[8, c - 1].Value);
                        }
                    }
                    if (dataGridView2[1, dataGridView2.Rows.Count - 1].Value != null)
                    {
                        lblTOTA.Text =Value(dataGridView2[1, dataGridView2.Rows.Count - 1].Value.ToString());
                    }
                    if (dataGridView2[4, dataGridView2.Rows.Count - 1].Value != null)
                    {
                        lblTOTB.Text =Value(dataGridView2[4, dataGridView2.Rows.Count - 1].Value.ToString());
                    }
                    if (dataGridView2[7, dataGridView2.Rows.Count - 1].Value != null)
                    {
                        lblTOTC.Text = Value(dataGridView2[7, dataGridView2.Rows.Count - 1].Value.ToString());
                    }
                    dtpCTime.Value = VibrantLib.Classes.Constr.getDateTime();
                    decimal D = 0;
                    int totalchour11 = utility.GetShiftRunningHours(dtpDate.Value, TimeSpan.Parse(OnlyShiftStateTime));
                    
                    decimal Total = Convert.ToDecimal(dataGridView2[1, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[4, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[7, dataGridView2.Rows.Count - 1].Value);
                    if (totalchour11>0)
                    D = (Total / totalchour11)*60;
                    decimal Ex = D * 24;
                  
                    Ex = TruncateDecimal(Ex,2);
                 
                    D = TruncateDecimal(D, 2);
                    
                    lblRateOfCr.Text = Value(D.ToString());
                    
                    lblExp.Text = Value(Ex.ToString());
                    Total = Math.Round(Total,2);
                    lblTotal.Text = Value(Total.ToString());
                    //Int32 ah = 12 - Convert.ToInt32(HH);
                    //Total = Convert.ToDecimal(dataGridView2[1, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[5, ah - 1].Value);
                    lbl6amto.Text = Value(weighmentRep.Get6AMTO6PMTotalCrushing(dtpDate.Value,GateCode)); //Value(new DataWork().gettextdata("Select isnull(isnull(SUM(M_finalwt),0)+(Select Isnull(SUM(tt_netWeight),0) from TTare where CONVERT(nvarchar,tt_date,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "'  and  CONVERT(nvarchar,tt_date,111)+' '+convert(char(2), tt_date, 108)  between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + " 06" + "' and '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + " 17" + "'),0)  from MILL_PUR where CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + "  and  CONVERT(nvarchar,M_DATE,111)+' '+convert(char(2), M_DATE, 108)  between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + " 06" + "' and '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + " 17" + "'"));
                    //Total = Convert.ToDecimal(dataGridView2[7, dataGridView2.Rows.Count - 1].Value) + Convert.ToDecimal(dataGridView2[4, dataGridView2.Rows.Count - 1].Value) - Convert.ToDecimal(dataGridView2[5, ah - 1].Value);
                    //lbl6PM.Text = Value(new DataWork().gettextdata("Select isnull(isnull(SUM(M_finalwt),0)+(Select Isnull(SUM(tt_netWeight),0) from TTare where CONVERT(nvarchar,tt_date,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "'  and  CONVERT(nvarchar,tt_date,111)+' '+convert(char(2), tt_date, 108)  between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + " 18" + "' and '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.AddDays(1).ToString("dd") + " 05" + "'),0)  from MILL_PUR where CONVERT(nvarchar,M_DATE,111)='" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + "' and M_CENTRE=" + GateCode + "  and  CONVERT(nvarchar,M_DATE,111)+' '+convert(char(2), M_DATE, 108)  between '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.ToString("dd") + " 18" + "' and '" + dtpDate.Value.Year + "/" + dtpDate.Value.ToString("MM") + "/" + dtpDate.Value.AddDays(1).ToString("dd") + " 05" + "'"));
                    //VibrantLib.print.Printtolpt.Print(strb.ToString());
                    double MC = Convert.ToDouble(lblTotal.Text) - Convert.ToDouble(lbl6amto.Text);
                    MC = Math.Round(MC,2);
                    lbl6PM.Text = Value(MC.ToString());
                    Cursor.Current = Cursors.Default;
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("1 " + ex.Message);
            }
            finally
            {
                Cursor.Current = Cursors.Default;
            }
        }

        public string  Value(string a)
        {
            string b = "";
            if (a != "0.00")
            {
                if (a.Contains('.'))
                {
                    b = a.Substring(0, a.IndexOf('.'));
                    string c = a.Substring(a.IndexOf('.')+1);
                    if(c.Length==1)
                    {
                        a += "0";
                        return a;
                    }
                    else if(c.Length==2)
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
                if (a == "0.0")
                {
                    a += "0";
                }
                else if (s.ToString().Length == 4)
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
            }
            return a;
        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellErrorTextChanged(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dataGridView1_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            //if (e.RowIndex >= 0 && ss>0)
            //{
            //    DataGridViewCell cell = dataGridView1[e.ColumnIndex, e.RowIndex];
            //    dataGridView1.CurrentCell = cell;
            //    dataGridView1[e.ColumnIndex, e.RowIndex].Style.BackColor = Color.Green;
            //    dataGridView1.CurrentCell.Selected = true;
            //    greencell.Add(cell);
            //}
        }
        List<DataGridViewCell> greencell = new List<DataGridViewCell>();
        DateTime dtt = DateTime.Now; int a = 0; int b = 60;
        private void timer1_Tick(object sender, EventArgs e)
        {
            if(txtAutoRefresh.Text=="")
            {
                txtAutoRefresh.Text = "0";
            }
            if(Convert.ToInt32(txtAutoRefresh.Text)>60)
            {
                b = Convert.ToInt32(txtAutoRefresh.Text);
            }
            if(a>b)
            {
                //for (int rowindex = 0; rowindex < dataGridView1.Rows.Count;rowindex++ )
                //{
                //    for(int colindex=0;colindex<dataGridView1.Columns.Count;colindex++)
                //    {
                //        dataGridView1[colindex, rowindex].Style = null;
                //    }
                //}
                a = 0;
                ss = 1;
                foreach(DataGridViewCell cell in greencell)
                {
                    cell.Style = null;
                }
                HourlyCrushingReport();
            }
            a++;
        }

        private void dataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            //var oldValue = dataGridView1[e.ColumnIndex, e.RowIndex].Value;
            //var newValue = e.FormattedValue;
            //if(oldValue!=newValue)
            //{
            //    dataGridView1.CurrentCell = dataGridView1[e.ColumnIndex, e.RowIndex];
            //    dataGridView1[e.ColumnIndex, e.RowIndex].Style.BackColor = Color.Green;
            //    dataGridView1.CurrentCell.Selected = true;
            //}
        }

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
           
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DataTable dt1 = null;//season.getShitStartTime(); //new DataWork().getdataset("Select S_ShiftStartTime,S_ShiftHour,Time=0,S_CheDateTime from Season").Tables[0];
            DateTime CDate = VibrantLib.Classes.Constr.getDateTime();
            if (CDate.TimeOfDay > DateTime.Parse(dt1.Rows[0]["S_CheDateTime"].ToString()).TimeOfDay)
            {
                dtpDate.Value = CDate;
            }
            else
            {
                CDate = CDate.AddDays(-1);
                dtpDate.Value = CDate;
            }
            HourlyCrushingReport();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            PrintTokenToPrinter();
        }

        private void panel12_Paint(object sender, PaintEventArgs e)
        {

        }

    }
}
