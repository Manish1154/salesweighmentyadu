using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes.oracle;
using VibrantLib.utility;

namespace VibrantLib.Classes.Weighment
{
    public class Tare : comman.Comman
    {
        public Tare()
        {
            TableName = "TTare";
        }
        public void Start(string tt_Shift, DateTime tt_date, string tt_gate_pass_no, string tt_truckno, string tt_chalanNo, string tt_center, string tt_nilltrip, string tt_trans, string tt_centerBalance, string tt_grossWeight, string tt_joonaWeight, string tt_billano, string tt_netWeight, string tt_tareWeight, string tt_TareSlipNo, string Clerk, DateTime DispDate, string DriverName, string CaneCateg, string BorderCode, string PloatNill, string DispTime, string CaneType, string TokTokenNo, DateTime TokDatetime, string TokShift, string TokCrby, string TokKanteNo, string TokImagName, string TokCounterNo, DateTime GrDatetime, string GrShift, string GrCrby, string GrCounterNo, string GrFImagName, string GrBImagName, string ShSupWt, string ExcSupWt, string CardNo, string CounterNo, string FImagName, string BImagName, string Loder, DateTime ArrivalDate, string ArrivalTime, string Brate)
        {
            data.Clear();
            data.Add("tt_Shift", tt_Shift);
            if (tt_date != new DateTime())
                data.Add("tt_date", tt_date.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("tt_gate_pass_no", tt_gate_pass_no);
            data.Add("tt_truckno", tt_truckno);
            data.Add("tt_chalanNo", tt_chalanNo);
            data.Add("tt_center", tt_center);
            data.Add("tt_nilltrip", tt_nilltrip);
            data.Add("tt_trans", tt_trans);
            data.Add("tt_centerBalance", tt_centerBalance);
            data.Add("tt_grossWeight", tt_grossWeight);
            data.Add("tt_joonaWeight", tt_joonaWeight);
            data.Add("tt_billano", tt_billano);
            data.Add("tt_netWeight", tt_netWeight);
            data.Add("tt_tareWeight", tt_tareWeight);
            data.Add("tt_TareSlipNo", tt_TareSlipNo);
            data.Add("tt_Clerk", Clerk);
            data.Add("tt_DpDate", DispDate.ToString("MM/dd/yyyy"));
            data.Add("tt_DriverName", DriverName);
            data.Add("tt_CaneCateg", CaneCateg);
            data.Add("tt_BorderCode", BorderCode);
            data.Add("tt_PloatNill", PloatNill);
            data.Add("tt_DispatchTime", DispTime);
            data.Add("tt_CaneType", CaneType);
            data.Add("tt_TokTokenNo", TokTokenNo);
            data.Add("tt_TokDatetime", TokDatetime.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("tt_TokShift", TokShift);
            data.Add("tt_TokCrBy", TokCrby);
            data.Add("tt_TokKantaNo", TokKanteNo);
            data.Add("tt_TokImagName", TokImagName);
            data.Add("tt_TokCounterNo", TokCounterNo);
            data.Add("tt_GroDateTime", GrDatetime.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("tt_GroShift", GrShift);
            data.Add("tt_GroCrby", GrCrby);
            data.Add("tt_GroCounterNo", GrCounterNo);
            data.Add("tt_GroFImagName", GrFImagName);
            data.Add("tt_GroBImagName", GrBImagName);
            //data.Add("tt_SH_SupWt",ShSupWt);
            //data.Add("tt_Exc_SupWt", ExcSupWt);
            data.Add("tt_CardNo", CardNo);
            data.Add("tt_CounterNo", CounterNo);
            data.Add("tt_loader", Loder);
            data.Add("tt_ArrivalDate", ArrivalDate.ToString("MM/dd/yyyy"));
            data.Add("tt_ArrivalTime", ArrivalTime);
            data.Add("tt_FImagName", FImagName);
            data.Add("tt_BImagName", BImagName);
            data.Add("tt_purdate", tt_date.ToString("MM/dd/yyyy"));
            double a = Convert.ToDouble(tt_netWeight) * Convert.ToDouble(Brate);
            data.Add("tt_Payable", a.ToString());
            data.Add("tt_Cr_by", Constr.currentuser);
            data.Add("tt_Cr_Date", true);
        }

        public DateTime GetLastTareDateTime()
        {
            try
            {
                DateTime lasttaretime = DateTime.Parse(get_text_data("select M_DATE from MILL_PUR order by m_date desc"));
                return lasttaretime;
            }
            catch (Exception ex)
            {
                return DateTime.Now;
            }
        }

        public string CheckValidTareSlipNO(string TareSlipNo)
        {
            return get_text_data("select tt_TareSlipNo from TTare  where tt_TareSlipNo=@TareSlipNO", Parameter("TareSlipNO", TareSlipNo));
        }

        public DataTable GetPrintTareSlipDetails(string TareSlipNo)
        {
            return get_data_set("SELECT tt_truckno,tt_gate_pass_no,tt_center,c_name,tt_chalanNo,tt_TareSlipNo,tt_trans,tt_loader,TR_NAME,tt_billano,tt_tareWeight,tt_netWeight,tt_grossWeight,tt_joonaWeight,tt_Clerk,tt_TokDatetime,tt_TokTokenNo,tt_DriverName,tt_BorderCode,tt_DpDate,tt_DispatchTime,CaneCateg,tt_GroDateTime,tt_cr_date as CrDate,co_name  FROM PrintTTareWt where tt_TareSlipNo=@TareSlipNo", Parameter("TareSlipNo", TareSlipNo)).Tables[0];
        }

        public string CheckValidGatePassNo(string GatePassNo)
        {
            return get_text_data("Select tt_gate_pass_no from TTare where tt_gate_pass_no=@GatePassNo", Parameter("GatePassNo", GatePassNo));
        }

        public string GetLastTareWt(string CounterNo)
        {
            return get_text_data("Select tt_tareWeight from TTare where tt_id=(select MAX(tt_id) from TTare where tt_CounterNo=@CounterNo", Parameter("CounterNo", CounterNo));
        }

        public string GetChallanNoTToken(string ChallanNo)
        {
            return get_text_data("Select count(tt_Challan_No) from Ttoken where tt_Challan_No=" + ChallanNo + "");
        }

        public DataTable GetDataInTToken(string ChallanNo)
        {
            return get_data_set("SELECT tt_Challan_No,tt_truck_No,tt_CenterCode,tt_TokenNo,tt_CaneCateg,tt_transporter,tt_loader,tt_billaNo,tt_NillTrip,tt_centerBalance,tt_BorderCode,tt_dispatchDate,tt_DriverName,tt_CClerk,tt_PloatNill,tt_dispatchTime,tt_KantaNo,tt_ImagName,tt_CaneType,tt_CounterNo,tt_cr_by,tt_cr_date,tt_Shift,tt_IsFree,tt_ArrivalDate,tt_ArrivalTime,M.Name from TToken T join Cane_type M on M.Code=T.tt_CaneCateg  where tt_Challan_No='" + ChallanNo + "'").Tables[0];
        }

        public string GetChallanNoGross(string ChallanNo)
        {
            return get_text_data("Select count(tg_chalan_no) from TGross where tg_chalan_no=" + ChallanNo + "");
        }

        public DataTable GetDataInGross(string ChallanNo)
        {
            return get_data_set("SELECT tg_truck_no,tg_chalan_no,tg_center_code,tg_nill_trip,tg_trans,tg_loader,tg_billno,tg_centrebal,tg_gross_Weight,tg_gate_pass_no,tg_clerk,tg_dpdate,tg_driver,tg_caneCateg,tg_border_code,tg_PloatNill,tg_DispatchTime,tg_CaneType,tg_token_no,tg_TokDatetime,tg_Tokshift,tg_TokCrBy,tg_TokKantaNo,tg_tokImagName,tg_TokCounterNo,tg_cr_date,tg_shift_code,tg_cr_by,tg_CounterNo,tg_FImageName,tg_BImageName,tg_tokImagName,tg_ArrivalDate,tg_ArrivalTime,M.Name from TGross G join Cane_type M on M.Code=G.tg_caneCateg where tg_chalan_no='" + ChallanNo + "'").Tables[0];
        }

        public string GetChallanNoTTare(string ChallanNo)
        {
            return get_text_data("Select count(tt_chalanNo) from TTare where tt_chalanNo=" + ChallanNo + "");
        }

        public DataTable GetDataInTare(string ChallanNo)
        {
            return get_data_set("SELECT tt_Shift,tt_date,tt_gate_pass_no,tt_truckno,tt_chalanNo,tt_center,tt_nilltrip,tt_trans,tt_loader,tt_TareSlipNo,tt_centerBalance,tt_grossWeight,tt_tareWeight,tt_joonaWeight,tt_netWeight,tt_billano,tt_FImagName,tt_BImagName,tt_GroFImagName,tt_GroBImagName,tt_TokImagName,tt_Clerk,tt_DpDate,tt_DispatchTime,tt_ArrivalDate,tt_ArrivalTime,tt_DriverName,tt_CaneCateg,tt_BorderCode,tt_PloatNill,tt_TokTokenNo,tt_cr_by,tt_cr_date,M.Name  FROM TTare G join Cane_type M on M.Code=G.tt_CaneCateg where tt_chalanNo='" + ChallanNo + "'").Tables[0];
        }

        public string CardSearchInTToken(string CardNum)
        {
            return get_text_data("Select count(tt_Challan_No) from Ttoken where tt_CardNo='" + CardNum + "'");
        }

        public DataTable GetDataOnCardInTToken(string CardNum)
        {
            return get_data_set("SELECT tt_Challan_No,tt_truck_No,tt_CenterCode,tt_TokenNo,tt_CaneCateg,tt_transporter,tt_loader,tt_billaNo,tt_NillTrip,tt_centerBalance,tt_BorderCode,tt_dispatchDate,tt_DriverName,tt_CClerk,tt_PloatNill,tt_dispatchTime,tt_KantaNo,tt_ImagName,tt_CaneType,tt_CounterNo,tt_cr_by,tt_cr_date,tt_Shift,tt_IsFree,tt_ArrivalDate,tt_ArrivalTime,M.Name from TToken T join Cane_type M on M.Code=T.tt_CaneCateg  where tt_CardNo='" + CardNum + "'").Tables[0];
        }

        public string CardSearchInTGross(string CardNum)
        {
            return get_text_data("Select count(tg_chalan_no) from TGross where tg_CardNo='" + CardNum + "'");
        }

        public DataTable GetDataOnCardInTGross(string CardNum)
        {
            return get_data_set("SELECT tg_truck_no,tg_chalan_no,tg_center_code,tg_nill_trip,tg_trans,tg_loader,tg_billno,tg_centrebal,tg_gross_Weight,tg_gate_pass_no,tg_clerk,tg_dpdate,tg_driver,tg_caneCateg,tg_border_code,tg_PloatNill,tg_DispatchTime,tg_CaneType,tg_token_no,tg_TokDatetime,tg_Tokshift,tg_TokCrBy,tg_TokKantaNo,tg_tokImagName,tg_TokCounterNo,tg_cr_date,tg_shift_code,tg_cr_by,tg_CounterNo,tg_FImageName,tg_BImageName,tg_tokImagName,tg_ArrivalDate,tg_ArrivalTime,M.Name from TGross G join Cane_type M on M.Code=G.tg_caneCateg where tg_CardNo='" + CardNum + "'").Tables[0];
        }

        public string CardSearchInTTare(string CardNum)
        {
            return get_text_data("Select count(tt_chalanNo) from TTare where tt_CardNo='" + CardNum + "' and tt_id=(Select Max(tt_id) from TTare where tt_CardNo='" + CardNum + "')");
        }

        public string CardRunStatus(string CardNum)
        {
            return get_text_data("Select sc_crd_run_status from cardnumber where sc_cardnumber='" + CardNum + "'");
        }

        public DataTable GetDataOnCardInTTare(string CardNum)
        {
            return get_data_set("SELECT tt_Shift,tt_date,tt_gate_pass_no,tt_truckno,tt_chalanNo,tt_center,tt_nilltrip,tt_trans,tt_loader,tt_TareSlipNo,tt_centerBalance,tt_grossWeight,tt_tareWeight,tt_joonaWeight,tt_netWeight,tt_billano,tt_FImagName,tt_BImagName,tt_GroFImagName,tt_GroBImagName,tt_TokImagName,tt_Clerk,tt_DpDate,tt_DispatchTime,tt_ArrivalDate,tt_ArrivalTime,tt_DriverName,tt_CaneCateg,tt_BorderCode,tt_PloatNill,tt_TokTokenNo,tt_cr_by,tt_cr_date,M.Name  FROM TTare G join Cane_type M on M.Code=G.tt_CaneCateg where tt_CardNo='" + CardNum + "' and tt_id=(Select Max(tt_id) from TTare where tt_CardNo='" + CardNum + "')").Tables[0];
        }


        public bool CheckValidDiffTokenToGr(DateTime tokDatetime, string Challan, string Mode, string Counter, string Truck,string Centre ,out string DiffMin,out int reason)
        {
            bool Rv = false;
            reason = 0;
            try
            {
                int validdiffmin = 0, validdiffmax = 0;
                validdiffmax = GWControl.CENTRE_GROSS_TO_TARE_TIME_MAXIMUM_MINUTS;
                validdiffmin = GWControl.CENTRE_GROSS_TO_TARE_TIME_MINIMUM_MINUTS;
                DateTime currenttime = Constr.getDateTime();
                TimeSpan diff = currenttime.Subtract(tokDatetime);
                DiffMin = Convert.ToInt64(diff.TotalMinutes).ToString();
                if (diff.TotalMinutes >= validdiffmin && diff.TotalMinutes <= validdiffmax)
                {
                    Rv = true;
                }
                else
                {
                    Rv = false;
                }
                if (!Rv)
                {
                   
                    if (diff.TotalMinutes > validdiffmax)
                    {
                        reason = 7;
                        if (!GWControl.CheckAbnormalStatus("2", Challan, "7"))
                        {
                            GWControl.InsertAbnormal("2", Challan, "0", "99", Truck, Counter, "3", "7", Centre, "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Max Gap Gross-Tare:" + GWControl.CENTRE_GROSS_TO_TARE_TIME_MAXIMUM_MINUTS);
                        }
                    }
                    else if (diff.TotalMinutes < validdiffmin)
                    {
                        reason =6;
                        if (!GWControl.CheckAbnormalStatus("2", Challan, "6"))
                        {
                            GWControl.InsertAbnormal("2", Challan, "0", "99", Truck, Counter, "3", "6", Centre, "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Min Gap Gross-Tare:" + GWControl.CENTRE_GROSS_TO_TARE_TIME_MINIMUM_MINUTS);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                DiffMin = "0";
                Rv = false;
            }
            return Rv;
        }

        public DataSet getUnloadMSt()
        {
            string Query = "SELECT CODE,NAME FROM VIB_UNLOAD_MST ORDER BY CODE";
            return OracleDb.get_Dataset(Query, Constr.constr);
        }

        public string InsertTare(string ChallanNo, string Shift, string CounterNo, DateTime TDate, string TTIME, string GrossSlipNo, string GWeight, string TWeight, string JWeight,
            string FWeight, string FImagName, string BImagName, string ExitCounter, string Guser, string CardNo, string STANDARD_TARE_WEIGHT, string TRUCKNO, string TPRATE,int Unload)
        {
            String ColValue = "proc:=>GW_CTARE Paramter^^";
            try
            {
                string WtString = EncryptData.Encrypt(ChallanNo + "_" + TWeight, "we2020pi", "we2020sk");
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_CTARE";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("ChallanNo", ChallanNo));
                    cmd.Parameters.Add(new SqlParameter("Shift", Shift));
                    cmd.Parameters.Add(new SqlParameter("CounterNo", CounterNo));
                    SqlParameter spDate = new SqlParameter("TDate", TDate);
                    spDate.DbType = DbType.DateTime;
                    cmd.Parameters.Add(spDate);
                    cmd.Parameters.Add(new SqlParameter("TTIME", TTIME));
                    cmd.Parameters.Add(new SqlParameter("GrossSlipNo", GrossSlipNo));
                    cmd.Parameters.Add(new SqlParameter("GWeight", GWeight));
                    cmd.Parameters.Add(new SqlParameter("TWeight", TWeight));
                    cmd.Parameters.Add(new SqlParameter("JWeight", JWeight));
                    cmd.Parameters.Add(new SqlParameter("FWeight", FWeight));
                    cmd.Parameters.Add(new SqlParameter("FImagName", FImagName));
                    cmd.Parameters.Add(new SqlParameter("BImagName", BImagName));
                    cmd.Parameters.Add(new SqlParameter("ExitCounter", ExitCounter));
                    cmd.Parameters.Add(new SqlParameter("WtString", WtString));
                    cmd.Parameters.Add(new SqlParameter("Guser", Guser));
                    cmd.Parameters.Add(new SqlParameter("TRUCKNO", TRUCKNO));
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));
                    cmd.Parameters.Add(new SqlParameter("STANDARD_TARE_WEIGHT", STANDARD_TARE_WEIGHT));
                    cmd.Parameters.Add(new SqlParameter("TPRATE", TPRATE));
                    cmd.Parameters.Add(new SqlParameter("UNLOAD", Unload));
                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);

                    #region PROC_LOG
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append("declare  @res varchar(100);");
                        sb.Append(Environment.NewLine);
                        sb.Append("exec " + cmd.CommandText);
                        sb.Append(Environment.NewLine);
                        foreach (SqlParameter oralp in cmd.Parameters)
                        {
                            if (oralp.Direction == ParameterDirection.Input)
                            {
                                string pvalue = "";
                                if (oralp.DbType == DbType.DateTime)
                                {
                                    DateTime dttemp = Convert.ToDateTime(oralp.Value.ToString());
                                    pvalue = "'" + dttemp.ToString("yyyy-MM-dd HH:mm:ss") + "'";
                                }
                                else
                                {
                                    pvalue = "'" + oralp.Value.ToString() + "'";
                                }
                                sb.Append("@" + oralp.ParameterName + "=" + pvalue + ",");
                                sb.Append(Environment.NewLine);
                            }
                            else
                            {
                                sb.Append("@" + oralp.ParameterName + "=@" + oralp.ParameterName + " OUTPUT");
                                sb.Append(Environment.NewLine);
                            }
                        }
                        sb.Append("print @res");
                        sb.Append(Environment.NewLine);
                        oracle.OracleDb.LogQuery("InsertTare", "Tare", sb.ToString());
                    }
                    #endregion

                    cmd.ExecuteNonQuery();
                    object Data = cmd.Parameters["res"].Value;
                    if (Data != null)
                    {
                        return Data.ToString();
                    }
                    else
                    {
                        return "";
                    }
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }
    }
}
