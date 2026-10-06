using Microsoft.ApplicationBlocks.Data;
using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class Token : comman.Comman
    {
        public Token()
        {
            TableName = "Ttoken";
        }
        public DataTable PrintToken(string TokenNo)
        {
            return get_data_set("SELECT tt_TokenNo,tt_Challan_No,tt_truck_No,tt_CenterCode,c_name,tt_NillTrip,tt_transporter,TR_NAME,tt_CaneType,tt_billaNo,u_name,tt_centerBalance,co_name from TTokenPrintView where tt_TokenNo=@Token", Parameter("Token", TokenNo)).Tables[0];
        }

        public string getUnitName()
        {
            return get_text_data("Select UnitName from unit");
        }

        public string CheckChallanValid(string ChallanNo)
        {
            string Status = "";
            ///Check In Token
            Status = oracle.OracleDb.get_String("Select 'Token' from VIB_T_Token where tt_tag=0 AND  tt_chln=" + ChallanNo + "", Constr.constr);
            if (Status.Length > 0)
            {
                return Status;
            }
            Status = oracle.OracleDb.get_String("select (case when isnull(t_tare,0)>0 then 'Tare' else 'Gross' end) from VIB_TRUCKDAT where t_tag=0 AND t_challan='" + ChallanNo + "'", Constr.constr);
            if (Status.Length > 0)
            {
                return Status;
            }
            return Status;
        }
        public string CheckChallanValidForGross(string ChallanNo)
        {
            string Status = "";            
            Status = oracle.OracleDb.get_String("select (case when ISNULL(t_tare,0)>0 then 'Tare' else 'Gross' end) from VIB_TRUCKDAT where t_tag=0 AND t_challan='" + ChallanNo + "'", Constr.constr);
            if (Status.Length > 0)
            {
                return Status;
            }
            return Status;
        }
        public string CheckChallanValidForTare(string ChallanNo)
        {
            string Status = "";
            Status = oracle.OracleDb.get_String("select 'Tare' from VIB_TRUCKDAT where t_tag=0 AND t_challan='" + ChallanNo + "' and ISNULL(t_tare,0)>0", Constr.constr);
            if (Status.Length > 0)
            {
                return Status;
            }
            return Status;
        }

        public string checkCardValid(string CradNo)
        {
            return oracle.OracleDb.get_String("Select tt_No from VIB_T_TOKEN where TT_CARD_NO='" + CradNo + "'", Constr.constr);
        }

        public DataTable GetTokenDetails(string TokenNo)
        {
            string Query = @"SELECT
TT_NO,   TT_CHLN,  TT_CNT,  TT_TRUCK, c_name ,TT_TP_CD,  TT_LD_CD, TT_A_CDT,TT_A_CNT, TT_D_CDT,TT_D_CNT,TT_CATEG, TT_OPER, 
                        TT_DATE,TT_TIME,TT_BRIDG,TT_SHIFT,TT_DRIVER,TT_99BAL,TT_NILL,TT_CCLERK,TT_MILL,TT_C_WT,TT_PLOTNILL,TT_GTIME,TT_64BAL,TT_MODE,TT_CARD_NO,TT_GDATE,
                        TT_CHDATE,TT_CHTIME,TT_COUNTER,TT_JOONA,TT_DATE_TIME,TT_WB_NO,TT_C_TP_RATE,TT_FACT_VEH_NO,TT_KACHA_NO,TT_FIMG,TT_BIMG,
                        MD_CODE,MD_NAME, cl_name,T.TP_NAME AS TNAME ,L.LD_NAME AS LNAME,getdate() AS CruDate,isnull(MD_MIN_GR,0)MD_MIN_GR,isnull(MD_MAX_GROSS,0)MD_MAX_GROSS,isnull(C_JOONA,0)C_JOONA,TR_NoVoice
                        FROM VIB_T_Token 
                        left outer join VIB_TRANS t on t.tp_code =TT_TP_CD
                        left outer join VIB_LOADER l on l.LD_code =TT_LD_CD
                        left outer join VIB_TRUCKS on TT_TRUCK = TR_NO
                        left outer join VIB_MODES on TT_MODE = MD_CODE
                        left outer join VIB_CENTRE_CLERK on cl_code = TT_CCLERK
                        left outer join VIB_Centre on c_code = TT_CNT
                        WHERE TT_NO='" + TokenNo + "'";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        public bool CheckManualTokenNo(string MToken)
        {
            string Query = "";
            if (GWControl.CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT == 1)
            {
                Query = "SELECT  1 FROM ST_KACHA_TOKEN_CENTRE_TRUCK WHERE " + MToken + " between KT_FROM AND KT_TILL";
            }
            else if (GWControl.CENTRE_TOKEN_KACHA_TOKEN_IMPLEMENT == 2)
            {
                Query = "SELECT 1 FROM ST_AT_CNT WHERE STC_FLAG=0 AND STC_CANCEL=0 AND STC_NO=" + MToken + "";
            }
            else
            {
                return false;
            }
            string GBadCaneSupp = oracle.OracleDb.get_String(Query, Constr.constr);
            if (GBadCaneSupp == "1")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CheckManualTokenJump(string MToken, string Mode, int Jump)
        {
            int _Last;
            int _MToken;
            string Last = oracle.OracleDb.get_String("select ISNULL(CN_LKT_NO,0) from CONTROL_KACHA_CENTRE_TRUCK", Constr.constr);
            int.TryParse(Last, out _Last);
            if (_Last == 0)
            {
                return true;
            }
            int.TryParse(MToken, out _MToken);
            int diff = _MToken - _Last;
            if (diff > Jump)
            {
                return false;
            }
            if (diff < -Jump)
            {

                return false;
            }
            return true;

        }

        public int CheckManualTokenNoInTGT(string MToken)
        {
            string Query = "SELECT  1 FROM VIB_T_TOKEN WHERE tt_kacha_no = " + MToken;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 1;
            }
            Query = "SELECT  1 FROM VIB_TRUCKDAT WHERE t_kacha_no = " + MToken + " and ISNULL(t_tare,0)=0";
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 2;
            }
            Query = "SELECT  1 FROM VIB_TRUCKDAT WHERE T_KACHA_NO = " + MToken + "and ISNULL(t_tare,0)>0";
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 3;
            }
            return 0;
        }

        public string CheckTruckInTGT(string TruckNo)
        {
            string Status = "";
            ///Check In Token
            Status = oracle.OracleDb.get_String("Select 'Token' from VIB_T_Token where tt_truck='" + TruckNo + "'", Constr.constr);
            if (Status.Length > 0)
            {
                return Status;
            }
            Status = oracle.OracleDb.get_String("select 'Gross' from VIB_truckdat where t_truck='" + TruckNo + "' and isnull(t_tare,0)=0", Constr.constr);
            if (Status.Length > 0)
            {
                return Status;
            }
            return Status;
        }

        public DateTime getLastTruckTare(string TruckNo,out string RefCentre,out string refChallan)
        {
            DateTime dt = new DateTime();
            RefCentre = "0";
            refChallan = "0";
            //"select T_TR_DATE_TIME from VIB_TruckDat where t_truck='"+TruckNo+"' AND Rownum = 1 ORDER BY T_TR_DATE_TIME DESC"
            DataRow Data = oracle.OracleDb.get_DataRow("select top(1) T_TR_DATE_TIME,t_challan,t_centre from VIB_TruckDat where t_truck='"+ TruckNo + "' order by T_TR_DATE_TIME DESC", Constr.constr);
            if (Data != null)
            {
                dt = Convert.ToDateTime(Data["T_TR_DATE_TIME"].ToString());
                RefCentre = Data["t_centre"].ToString();
                refChallan = Data["t_challan"].ToString();
            }
            return dt;

        }

        public string InsertToken(
        string CardNo,
        string Fimg,
        string Bimg,
        string Shift,
        DateTime TDate,
        string TKTIME,
        string tUser,
        string CaneCategory,
        DateTime CDate,
        string CTime,
        DateTime ADate,
        string ATime,
        DateTime DDate,
        string DTime,
        string tmode,
        string Loader,
        string Transpoter,
        string Truck,
        string CenterCode,
        string Challanno,
        string CounterNo,
        string DRIVER,
        string TOKEN_JOONA,
        string KACHA_NO,
        string TNILL,
        string CBAL,
        string CCLERK,
        string PLOTNILL,
        string KACHA_NO_UPDATE,
        string FactoryVehcleNo,
        string ModeGroup
            )
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "GW_CTOKEN";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));
                    cmd.Parameters.Add(new SqlParameter("Fimg", Fimg));
                    cmd.Parameters.Add(new SqlParameter("Bimg", Bimg));
                    cmd.Parameters.Add(new SqlParameter("Shift", Shift));

                    SqlParameter tDatep = new SqlParameter("TDate", TDate);
                    tDatep.DbType = DbType.DateTime;
                    cmd.Parameters.Add(tDatep);

                    cmd.Parameters.Add(new SqlParameter("TKTIME", TKTIME));
                    cmd.Parameters.Add(new SqlParameter("CaneCategory", CaneCategory));

                    SqlParameter cDatep = new SqlParameter("CDate", CDate);
                    cDatep.DbType = DbType.DateTime;
                    cmd.Parameters.Add(cDatep);
                    cmd.Parameters.Add(new SqlParameter("CTime", CTime));

                    SqlParameter ADatep = new SqlParameter("ADate", ADate);
                    ADatep.DbType = DbType.DateTime;
                    cmd.Parameters.Add(ADatep);
                    cmd.Parameters.Add(new SqlParameter("ATime", ATime));

                    SqlParameter DDatep = new SqlParameter("DDate", DDate);
                    DDatep.DbType = DbType.DateTime;
                    cmd.Parameters.Add(DDatep);
                    cmd.Parameters.Add(new SqlParameter("DTime", DTime));
                    cmd.Parameters.Add(new SqlParameter("tmode", tmode));
                    cmd.Parameters.Add(new SqlParameter("Loader", Loader));
                    cmd.Parameters.Add(new SqlParameter("Transpoter", Transpoter));
                    cmd.Parameters.Add(new SqlParameter("Truck", Truck));
                    cmd.Parameters.Add(new SqlParameter("CenterCode", CenterCode));
                    cmd.Parameters.Add(new SqlParameter("Challanno", Challanno));
                    cmd.Parameters.Add(new SqlParameter("CounterNo", CounterNo));
                    cmd.Parameters.Add(new SqlParameter("DRIVER", DRIVER));
                    cmd.Parameters.Add(new SqlParameter("TOKEN_JOONA", TOKEN_JOONA));
                    cmd.Parameters.Add(new SqlParameter("KACHA_NO", KACHA_NO));
                    cmd.Parameters.Add(new SqlParameter("TNILL", TNILL));
                    cmd.Parameters.Add(new SqlParameter("CBAL", CBAL));
                    cmd.Parameters.Add(new SqlParameter("CCLERK", CCLERK));
                    cmd.Parameters.Add(new SqlParameter("tUser", tUser));
                    cmd.Parameters.Add(new SqlParameter("PLOTNILL", PLOTNILL));
                    cmd.Parameters.Add(new SqlParameter("FACTORYVEHCLENO", FactoryVehcleNo));
                    cmd.Parameters.Add(new SqlParameter("KACHA_NO_UPDATE", KACHA_NO_UPDATE));
                    cmd.Parameters.Add(new SqlParameter("MODEGRP", ModeGroup));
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
                        oracle.OracleDb.LogQuery("InsertToken", "PurTokenCaneWt", sb.ToString());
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

        public string checkTokenvalid(string CardNo)
        {
            return oracle.OracleDb.get_String("Select tt_no from VIB_T_TOKEN where TT_CARD_NO=" + CardNo, Constr.constr);
        }

        public int CheckFACTORYVEHCLENOInTG(string VehcleNo)
        {
            string Query = "SELECT  1 FROM VIB_T_TOKEN WHERE TT_FACT_VEH_NO = " + VehcleNo;
            string val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 1;
            }
            Query = "SELECT  1 FROM  VIB_TRUCKDAT WHERE ISNULL(T_TARE,0)=0 AND  T_FACT_VEH_NO = " + VehcleNo;
            val = oracle.OracleDb.get_String(Query, Constr.constr);
            if (val == "1")
            {
                return 2;
            }

            return 0;
        }

        public DataRow getLastToken()
        {

            return oracle.OracleDb.get_DataRow("select (Select ISNULL(CN_TOKEN, 0) From CONTROL_TRUCK_TOKEN)Truck,(Select ISNULL(CN_TRALA_TOKEN, 0) From CONTROL_TRALA_TOKEN)tralla from dual", Constr.constr);

        }
    }
}
