using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.utility;

namespace VibrantLib.Classes.Weighment
{
    public class Gross : comman.Comman
    {
        public Gross()
        {
            TableName = "TGross";
        }
        public void Start(string tg_shift_code, DateTime tg_token_date, string tg_token_no, string tg_truck_no, string tg_chalan_no, string tg_center_code, string tg_clerk, string tg_nill_trip, DateTime tg_dpdate, string tg_trans, string tg_centrebal, string tg_billno, string tg_driver, string tg_gate_pass_no, string caneCateg, string tg_border_code, string tg_gross_Weight, string CardNo, string CounterNo, string FImagName, string BImagName, string plotNill, string DispatchTime, string TokKantaNo, string TokImagName, string CaneType, string TokCounterNo, string TokCrby, DateTime TokDateTime, string TokShift, string Loder, DateTime ArrivalDate, string ArrivalTime)
        {
            data.Clear();
            data.Add("tg_shift_code", tg_shift_code);
            if (tg_token_date != new DateTime())
                data.Add("tg_token_date", tg_token_date.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("tg_token_no", tg_token_no);
            data.Add("tg_truck_no", tg_truck_no);
            data.Add("tg_chalan_no", tg_chalan_no);
            data.Add("tg_center_code", tg_center_code);
            data.Add("tg_clerk", tg_clerk);
            data.Add("tg_nill_trip", tg_nill_trip);
            if (tg_dpdate != new DateTime())
                data.Add("tg_dpdate", tg_dpdate.ToString("MM/dd/yyyy"));
            data.Add("tg_trans", tg_trans);
            data.Add("tg_centrebal", tg_centrebal);
            data.Add("tg_billno", tg_billno);
            data.Add("tg_driver", tg_driver);
            data.Add("tg_gate_pass_no", tg_gate_pass_no);
            data.Add("tg_caneCateg", caneCateg);
            data.Add("tg_border_code", tg_border_code);
            data.Add("tg_gross_Weight", tg_gross_Weight);
            data.Add("tg_CardNo", CardNo);
            data.Add("tg_CounterNo", CounterNo);
            data.Add("tg_FImageName", FImagName);
            data.Add("tg_BImageName", BImagName);
            data.Add("tg_PloatNill", plotNill);
            data.Add("tg_DispatchTime", DispatchTime);
            data.Add("tg_TokKantaNo", TokKantaNo);
            data.Add("tg_tokImagName", TokImagName);
            data.Add("tg_CaneType", CaneType);
            data.Add("tg_TokCounterNo", TokCounterNo);
            data.Add("tg_TokCrBy", TokCrby);
            data.Add("tg_TokDatetime", TokDateTime.ToString("MM/dd/yyyy HH:mm:ss"));
            data.Add("tg_Tokshift", TokShift);
            data.Add("tg_loader", Loder);
            data.Add("tg_ArrivalDate", ArrivalDate.ToString("MM/dd/yyyy"));
            data.Add("tg_ArrivalTime", ArrivalTime);
            data.Add("tg_Cr_by", Constr.currentuser);
            data.Add("tg_Cr_Date", true);
        }


        public bool CheckChallanExist(string ChallanNo)
        {
            bool flag = true;
            string Ch = get_text_data("Select ST_NUMBER from St_Receipt Where ST_NUMBER=" + ChallanNo + "");
            if (Ch == null || Ch == "")
            {
                flag = false;
            }
            return flag;
        }

        public bool CountTokenSer(string ValNumTok, string CruToken, string KattaNo)
        {
            bool flag = true;
            DataTable dt = null;
            dt = get_data_set("Select top " + ValNumTok + " tt_TokenNo from Ttoken  where tt_TokenNo<" + CruToken + "  and T_KattaNo=" + KattaNo + "").Tables[0];
            if (dt.Rows.Count > Convert.ToInt32(ValNumTok))
            {
                flag = false;
            }
            return flag;
        }

        public void deleteTok(string TokenNo)
        {
            if (execute_non_query("Delete from Ttoken Where tt_TokenNo=" + TokenNo + ""))
            {

            }
        }


        public bool deleteGross(string GatePassNo, SqlTransaction transaction = null)
        {
            string Qu = "Delete TGross Where tg_gate_pass_no=@GrossSlipNo";
            return execute_non_query(Qu, Parameter("GrossSlipNo", GatePassNo));
            //data.Clear();
            //data.Add("tg_gate_pass_no", GatePassNo, true);
            //if (transaction == null)
            //    return Delete();
            //else
            //    return Delete(transaction);
        }

        public DateTime GetLastGrossDatetime()
        {
            try
            {
                DateTime lastgrosstime = DateTime.Parse(get_text_data("select G_Date1 as G_Date from Gross order by G_Date1 desc"));
                return lastgrosstime;
            }
            catch (Exception ex)
            {
                return DateTime.Now;
            }
        }

        public string GetGatePassNo(string GatePassNo)
        {
            return get_text_data("select tg_gate_pass_no from TGross where tg_gate_pass_no=@GatePassNO", Parameter("GatePassNO", GatePassNo));
        }

        public DataTable GetGrossSlipNO(string GatePassNo)
        {
            return get_data_set("SELECT tg_truck_no,tg_gate_pass_no,tg_center_code,c_name,tg_chalan_no,tg_clerk,u_name,tg_cane_type,tg_gross_Weight,tg_billno FROM PrintTTGrossWtView where tg_gate_pass_no=@GatePass", Parameter("GatePass", GatePassNo)).Tables[0];
        }

        public string checkTokenValid(string TokenNo)
        {
            return oracle.OracleDb.get_String("SELECT T_Token FROM VIB_TRUCKDAT where T_Token='" + TokenNo + "'", Constr.constr);
        }

        public string GetLastWeightFromGross(string CounterNo)
        {
            return get_text_data("Select tg_gross_Weight from TGross where tg_id=(select MAX(tg_id) from TGross where tg_CounterNo=@CounterNo", Parameter("CounterNo", CounterNo));
        }

        public string CheckCardValid(string cardNo)
        {
            return get_text_data("Select tg_gate_pass_no from TGross where tg_CardNo=@CardNo", Parameter("CardNo", cardNo));
        }

        public DataTable GetTruckGrossDetail(string GatePassNo)
        {
            string WhereCondition = " T_GETPASS = '" + GatePassNo + "'";
            string Query = @"select T_GETPASS, T_TRUCK,      T_G_DATE,  T_CHALLAN,   T_CATEG,   T_A_CNDT,   T_A_CNT,   T_D_CNDT,  T_D_CNT,  
                            T_GROSS,  T_TP_CD,   T_LD_CD,  T_NILL,    T_99BAL,     T_CENTRE,  C_NAME,     T_CCLERK,      T_MODE,   T_TOKEN, 
                            T_DRIVER,   T_PLOTNILL,  T_TOKEN_JOONA,  
                            T_GR_DATE_TIME,       T_FACT_VEH_NO,   T_KACHA_NO,
                            MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME,l.ld_NAME AS LNAME
                            ,ISNULL(MD_WEIGHT, 0) AS StSUPWT
                            , ISNULL(MD_MIN_TARE, 0) AS md_min_tr
                            , ISNULL(MD_MAX_TARE_LIMIT, 0) AS md_max_tr,
                            FORMAT(T_GR_DATE_TIME, 'dd-MM-yyyy HH:mm')GROSSTM
                            ,T_GR_FIMG ,  T_GR_BIMG,C_JOONA,VIB_TRUCKS.TR_TARE AS STTARE,ISNULL(C_TP_RATE,0)C_TP_RATE,TR_NoVoice
                            from VIB_TRUCKDAT
                            left outer join VIB_TRANS t on t.tp_code = T_TP_CD
                            left outer join VIB_LOADER l on l.ld_code = T_LD_CD
                            left outer join VIB_TRUCKS on T_TRUCK = TR_NO
                            left outer join VIB_MODES on T_MODE = MD_CODE
                            left outer join VIB_CENTRE_CLERK on cl_code = T_CCLERK
                            left outer join VIB_Centre on c_code = T_CENTRE
                            where " + WhereCondition;
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        public string getLastGrossWt(out string Action, out string Anumber, out string RefCentre, out string RefChallan)
        {
            string Query = "", RETURNVAL = "";
            //Query = "select * from(select T_TOKEN ANO,T_GROSS WEIGHT,'GROSS' ACTION,t_challan,t_centre from VIB_TRUCKDAT WHERE NVL(T_TARE,0)=0 ORDER BY T_GR_DATE_TIME desc )cd where  rownum=1";
            //DataRow Lastwt = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            //if (Lastwt == null)
            //{
            Query = "select TOP(1) T_TOKEN ANO, T_GROSS WEIGHT,'GROSS' ACTION,t_challan,t_centre from VIB_TRUCKDAT ORDER BY T_GR_DATE_TIME desc ";
            DataRow Lastwt = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            //}
            if (Lastwt == null)
            {
                Action = "NotFound";
                Anumber = "0";
                RefCentre = "0";
                RefChallan = "0";
                return RETURNVAL;
            }
            else
            {
                Action = Lastwt["ACTION"].ToString();
                Anumber = Lastwt["ANO"].ToString();
                RETURNVAL = Lastwt["WEIGHT"].ToString();
                RefCentre = Lastwt["t_centre"].ToString();
                RefChallan = Lastwt["t_challan"].ToString();
            }
            return RETURNVAL;
        }

        //public bool CountTokenSer(string TokenNo, out string JUMP, out string last, out string DiffFind)
        //{
        //    int maxtoken = 0;
        //    int _SeqToken = 0;
        //    JUMP = "0";
        //    _SeqToken = GWControl.CENTRE_TOKEN_TO_GROSS_JUMP_ALLOWED;
        //    maxtoken = GWControl.GetLastGrossTokenNoTRUCK();
        //    JUMP = GWControl.CENTRE_TOKEN_TO_GROSS_JUMP_ALLOWED.ToString();
        //    last = maxtoken.ToString();
        //    int diff = Convert.ToInt32(TokenNo) - Convert.ToInt32(maxtoken);
        //    DiffFind = diff.ToString();
        //    if (diff > _SeqToken)
        //    {
        //        return false;
        //    }
        //    if (diff < -_SeqToken)
        //    {

        //        return false;
        //    }
        //    return true;

        //}
        public bool CountTokenSer(string TokenNo, string ModeGroup, out string JUMPF, out string JUMPB, out string last, out int DiffFind)
        {
            int maxtoken = 0;
            int _SeqTokenForword = 0;
            int _SeqTokenBackword = 0;
            JUMPF = "0";
            JUMPB = "0";
            if (ModeGroup == "1")
            {
                _SeqTokenForword = GWControl.CENTRE_TOKEN_TO_GROSS_TRUCK_JUMP_ALLOWED;
                _SeqTokenBackword = GWControl.CENTRE_TOKEN_TO_GROSS_TRUCK_BACK_JUMP_ALLOWED;
                JUMPF = GWControl.CENTRE_TOKEN_TO_GROSS_TRUCK_JUMP_ALLOWED.ToString();
                JUMPB = GWControl.CENTRE_TOKEN_TO_GROSS_TRUCK_BACK_JUMP_ALLOWED.ToString();
                maxtoken = GWControl.GetLastGrossTokenNoTRUCK();
            }
            else if (ModeGroup == "2")
            {
                _SeqTokenForword = GWControl.CENTRE_TOKEN_TO_GROSS_TRALA_FORNT_JUMP_ALLOWED;
                _SeqTokenBackword = GWControl.CENTRE_TOKEN_TO_GROSS_TRALA_BACK_JUMP_ALLOWED;
                maxtoken = GWControl.GetLastGrossTokenNoTRALA();
                JUMPF = GWControl.CENTRE_TOKEN_TO_GROSS_TRALA_FORNT_JUMP_ALLOWED.ToString();
                JUMPB = GWControl.CENTRE_TOKEN_TO_GROSS_TRALA_BACK_JUMP_ALLOWED.ToString();
            }
            last = maxtoken.ToString();
            int diff = Convert.ToInt32(TokenNo) - Convert.ToInt32(maxtoken);
            DiffFind = diff;
            if (diff > _SeqTokenForword)
            {
                return false;
            }
            if (diff < -_SeqTokenBackword)
            {

                return false;
            }
            return true;
        }
        public bool CheckValidDiffTokenToGr(DateTime tokentime, string Challan, string Mode, string Counter, string Truck, out string diffmin, out int reason, string Centre)
        {
            bool Rv = false;
            reason = 0;
            try
            {
                int validdiffmin = 0, validdiffmax = 0;
                validdiffmax = GWControl.CENTRE_TOKEN_TO_GROSS_TIME__MAXIMUM_MINUTS;
                validdiffmin = GWControl.CENTRE_TOKEN_TO_GROSS_TIME__MINIMUM_MINUTS;
                DateTime currenttime = Constr.getDateTime();
                TimeSpan diff = currenttime.Subtract(tokentime);
                diffmin = Convert.ToInt64(diff.TotalMinutes).ToString();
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
                        reason = 10;
                        GWControl.InsertAbnormal("2", Challan, "0", "99", Truck, Counter, "2", "10", Centre, "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Max Gap Token Gross:" + GWControl.CENTRE_TOKEN_TO_GROSS_TIME__MAXIMUM_MINUTS);
                    }
                    else
                    {
                        reason = 11;
                        GWControl.InsertAbnormal("2", Challan, "0", "99", Truck, Counter, "2", "11", Centre, "0", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Min Gap Token Gross:" + GWControl.CENTRE_TOKEN_TO_GROSS_TIME__MINIMUM_MINUTS);
                    }
                }
            }
            catch (Exception ex)
            {
                diffmin = "0";
                Rv = false;
            }
            return Rv;
        }

        public string InsertGross(string ChallanNo, string Shift, string CounterNo, DateTime GDate, string GRTIME, string TokenNo, string TRUCKNO, string GWeight, string FImagName, string BImagName, string IsallowSeq, string Guser, string CardNo, string GJoona, string ModeGroup)
        {
            try
            {
                string WtString = EncryptData.Encrypt(ChallanNo + "_" + GWeight, "we2020pi", "we2020sk");
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_CGROSS";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("ChallanNo", ChallanNo));
                    cmd.Parameters.Add(new SqlParameter("Shift", Shift));
                    cmd.Parameters.Add(new SqlParameter("CounterNo", CounterNo));
                    SqlParameter spDate = new SqlParameter("GDate", GDate);
                    spDate.DbType = DbType.DateTime;
                    cmd.Parameters.Add(spDate);
                    cmd.Parameters.Add(new SqlParameter("GRTIME", GRTIME));
                    cmd.Parameters.Add(new SqlParameter("TokenNo", TokenNo));
                    cmd.Parameters.Add(new SqlParameter("TRUCKNO", TRUCKNO));
                    cmd.Parameters.Add(new SqlParameter("GWeight", GWeight));
                    cmd.Parameters.Add(new SqlParameter("FImagName", FImagName));
                    cmd.Parameters.Add(new SqlParameter("BImagName", BImagName));
                    cmd.Parameters.Add(new SqlParameter("IsallowSeq", IsallowSeq));
                    cmd.Parameters.Add(new SqlParameter("WtString", WtString));
                    cmd.Parameters.Add(new SqlParameter("Guser", Guser));
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));
                    cmd.Parameters.Add(new SqlParameter("GJoona", GJoona));
                    cmd.Parameters.Add(new SqlParameter("ModeGroup", ModeGroup));
                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);

                    //#region PROC_LOG
                    //if (GWControl.DBQUERY_LOG == 1)
                    //{
                    //    StringBuilder sb = new StringBuilder();
                    //    sb.Append("DECLARE res VARCHAR(100);");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append("BEGIN");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append(cmd.CommandText + "(");
                    //    sb.Append(Environment.NewLine);
                    //    foreach (SqlParameter oralp in cmd.Parameters)
                    //    {
                    //        if (oralp.Direction == ParameterDirection.Input)
                    //        {
                    //            string pvalue = "";
                    //            if (oralp.DbType == DbType.DateTime)
                    //            {
                    //                DateTime dttemp = Convert.ToDateTime(oralp.Value.ToString());
                    //                pvalue = "to_date('" + dttemp.ToString("dd/MMM/yyyy HH:mm:ss") + "','DD/MON/YYYY HH24:MI:SS')";
                    //            }
                    //            else
                    //            {
                    //                pvalue = "'" + oralp.Value.ToString() + "'";
                    //            }
                    //            sb.Append(oralp.ParameterName + "=>" + pvalue + ",");
                    //            sb.Append(Environment.NewLine);
                    //        }
                    //        else
                    //        {
                    //            sb.Append(oralp.ParameterName + "=>" + oralp.ParameterName);
                    //            sb.Append(Environment.NewLine);
                    //        }
                    //    }
                    //    sb.Append(");");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append("dbms_output.put_line(res);");
                    //    sb.Append(Environment.NewLine);
                    //    sb.Append("END;");
                    //    sb.Append(Environment.NewLine);
                    //    oracle.OracleDb.LogQuery("InsertGross", "Gross", sb.ToString());
                    //}
                    //#endregion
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
                        oracle.OracleDb.LogQuery("InsertGross", "Gross", sb.ToString());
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

        public string CheckGrossSlipNoValid(string cardNo)
        {
            return oracle.OracleDb.get_String("sELECT T_GETPASS FROM VIB_TRUCKDAT WHERE T_CARD_NO='" + cardNo + "' AND ISNULL(T_TARE,0)=0", Constr.constr);
        }

        public string getTruckUnloadMode(string truck)
        {
            return oracle.OracleDb.get_String("SELECT TR_UNLOAD FROM VIB_TRUCKS WHERE TR_NO='"+ truck + "'", Constr.constr);
        }


        public string CheckValidGrossSlipNo(string GrossSlipNo)
        {
            string Query = "select T_GETPASS from VIB_TRUCKDAT WHERE ISNULL(T_TARE, 0) > 0 AND T_GETPASS =" + GrossSlipNo;
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
    }
}
