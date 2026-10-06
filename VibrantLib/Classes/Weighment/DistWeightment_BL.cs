using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class DistWeightment_BL
    {
        #region GatePass
        public DataTable getItemList()
        {
            //string Query = "SELECT IT_CODE,IT_CODE|'-'|IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_CODE";
            string Query = "SELECT DIST_IT_CODE,CAST(DIST_IT_CODE AS VARCHAR(100))+'-'+DIST_IT_DESC AS DIST_IT_DESC FROM VIB_DIST_ITEM ORDER BY DIST_IT_CODE";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getCompanyList()
        {
            string Query = "SELECT C_CODE,C_NAME FROM VIB_Company ORDER BY C_CODE";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getTruck()
        {
            string Query = "SELECT DISTINCT DIST_TRUCK FROM VIB_DIST_WMNT ORDER BY DIST_TRUCK";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        public bool CheckTruckForGatePass(string TrcukNo, out string MSG)
        {
            string Query = "SELECT  DIST_GROSS,DIST_TARE FROM VIB_DIST_WMNT WHERE DIST_TRUCK = '" + TrcukNo + "' AND (DIST_GROSS=0 OR DIST_TARE=0) AND DIST_CANCEL='0'";//
            DataRow dr = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (dr == null)
            {
                MSG = "";
                return false;
            }
            //decimal _Gross, Trate;
            //decimal.TryParse(dr["OTH_GROSS"].ToString(), out _Gross);
            //decimal.TryParse(dr["OTH_TARE"].ToString(), out Trate);
            MSG = "TRUCK NO " + TrcukNo + " ALREADY IN TRANSIT";
            return true;
        }

        #endregion

        #region Weight
        public DataRow getDataForWeight(string Token)
        {
            string Query = "select OTH_NO,OTH_GROSS,OTH_TARE,oth_truck,IT_CODE,IT_DESC,IT_SUGAR_FLAG,OTH_NARRATION,OTH_ADD,OTH_50_BAGS,OTH_100_BAGS,OTH_WMNT_TYPE,OTH_UNIT,OTH_PARTY_NAME,OTH_SUPPLIER,OTH_TR_FIMG,OTH_TR_BIMG,OTH_GR_FIMG,OTH_GR_BIMG,OTH_TAREDATETIME,OTH_GROSSDATETIME,OTH_TOKENDATETIME,oth_driver,oth_ManualToken,OTH_CANCEL,oth_cancel_reason,oth_no_party from  VIB_OTHER_CANE join  VIB_OTHER_ITEM on oth_item=it_code where oth_no='" + Token + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }

        public DataTable getTruckForWeight()
        {
            string Query = "SELECT DISTINCT OTH_TRUCK FROM  VIB_OTHER_CANE WHERE (OTH_GROSS=0 OR OTH_TARE=0) and OTH_CANCEL=0 ";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
        }

        public string getItemInOutFLG(string ItemCode)
        {
            string Query = "SELECT (CASE WHEN DIST_IT_INWARD=1 THEN 2 ELSE 1 END)IT_INOUT  FROM  VIB_DIST_ITEM  WHERE DIST_IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }


        public decimal getTrcukLastTareWeight(string TrcukNo, out string Othno)
        {
            decimal Tare = 0;
            Othno = "0";
            string Query = "select oth_tare,oth_no from(select oth_tare,oth_no from VIB_OTHER_CANE where oth_truck='" + TrcukNo + "' order by oth_tare_date desc,oth_tare_time desc )cd where rownum=1";
            DataRow dr = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (dr != null)
            {
                decimal.TryParse(dr["oth_tare"].ToString(), out Tare);
                Othno = dr["oth_no"].ToString();
            }
            return Tare;
        }

        public string Proc_Call(string Company, string Item, string Truck, DateTime TranDate, string TranTIME, int TranType, string TranINOUT, string COUNTER, string tUser, int _NoofParty, string Party = " ", string address = " ", string Narration = " ", string GrossWT = "0", string TareWT = "0", string OTHNO = "0", string N50BAG = "0", string N100BAG = "0", string BAGWEIGHT = "0", string BAGWEIGHTDIFF = "0", string FIMG = " ", string BIMG = " ", string PartyCode = " ", string ManualToken = "0", string Driver = " ")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "DIST_TRAN_PROC";
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Connection = con;
                    cmd.Parameters.Add(new SqlParameter("Company", Company));
                    cmd.Parameters.Add(new SqlParameter("Item", Item));
                    cmd.Parameters.Add(new SqlParameter("Truck", Truck));
                    SqlParameter tDatep = new SqlParameter("TranDate", TranDate);
                    tDatep.DbType = DbType.DateTime;
                    cmd.Parameters.Add(tDatep);
                    cmd.Parameters.Add(new SqlParameter("TranTIME", TranTIME));
                    cmd.Parameters.Add(new SqlParameter("TranType", TranType));
                    cmd.Parameters.Add(new SqlParameter("TranINOUT", TranINOUT));
                    cmd.Parameters.Add(new SqlParameter("COUNTER", COUNTER));
                    cmd.Parameters.Add(new SqlParameter("tUser", tUser));
                    cmd.Parameters.Add(new SqlParameter("Party", Party));
                    cmd.Parameters.Add(new SqlParameter("address", address));
                    cmd.Parameters.Add(new SqlParameter("Narration", Narration));
                    cmd.Parameters.Add(new SqlParameter("GrossWT", GrossWT));
                    cmd.Parameters.Add(new SqlParameter("TareWT", TareWT));
                    cmd.Parameters.Add(new SqlParameter("OTHNO", OTHNO));                    
                    cmd.Parameters.Add(new SqlParameter("FIMG", FIMG));
                    cmd.Parameters.Add(new SqlParameter("BIMG", BIMG));
                    cmd.Parameters.Add(new SqlParameter("PartyCode", PartyCode));
                    cmd.Parameters.Add(new SqlParameter("ManualToken", ManualToken));
                    cmd.Parameters.Add(new SqlParameter("Driver", Driver));
                    cmd.Parameters.Add(new SqlParameter("NoofParty", _NoofParty));
                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);
                    #region PROC_LOG
                    if (GWControl.DBQUERY_LOG == 1)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append("DECLARE res VARCHAR(100);");
                        sb.Append(Environment.NewLine);
                        sb.Append("BEGIN");
                        sb.Append(Environment.NewLine);
                        sb.Append(cmd.CommandText + "(");
                        sb.Append(Environment.NewLine);
                        foreach (SqlParameter oralp in cmd.Parameters)
                        {
                            if (oralp.Direction == ParameterDirection.Input)
                            {
                                string pvalue = "";
                                if (oralp.DbType == DbType.DateTime)
                                {
                                    DateTime dttemp = Convert.ToDateTime(oralp.Value.ToString());
                                    pvalue = "to_date('" + dttemp.ToString("dd/MMM/yyyy HH:mm:ss") + "','DD/MON/YYYY HH24:MI:SS')";
                                }
                                else
                                {
                                    pvalue = "'" + oralp.Value.ToString() + "'";
                                }
                                sb.Append(oralp.ParameterName + "=>" + pvalue + ",");
                                sb.Append(Environment.NewLine);
                            }
                            else
                            {
                                sb.Append(oralp.ParameterName + "=>" + oralp.ParameterName);
                                sb.Append(Environment.NewLine);
                            }
                        }
                        sb.Append(");");
                        sb.Append(Environment.NewLine);
                        sb.Append("dbms_output.put_line(res);");
                        sb.Append(Environment.NewLine);
                        sb.Append("END;");
                        sb.Append(Environment.NewLine);
                        oracle.OracleDb.LogQuery("Proc_Call", "DIST_TRAN_PROC", sb.ToString());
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

        public bool CancelOpration(string Token, string Reason)
        {
            if (Reason == "") Reason = " ";
            string Query = "update VIB_OTHER_CANE set OTH_CANCEL=9,oth_cancel_reason='" + Reason + "',OTH_USER='" + Constr.currentuser + "',OTH_CANCELDT=getdate() where OTH_NO='" + Token + "'";
            int ErrorCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            if (ErrorCount > 0) return true;
            else return false;
        }

        #endregion

        #region Allow Abnormal

        public DataSet Getdata(bool Log)
        {
            string Query = @"SELECT AW_WB_NO,AW_DOC_NO,Format(AW_DATE, 'dd-mm-yyyy')CDate,Format(AW_DATE_TIME, 'dd-MM-yyyy HH:mm')AW_DATE_TIME1,AW_DATE_TIME,AW_TRUCK AW_TRUCKNO,AW_REASON,(CASE WHEN AW_ACTION=1 THEN 'ALLOWED' ELSE '' END)ACTION,(AW_REASON+(case when ABR_REASON IS NOT NULL THEN '-'+ABR_REASON ELSE '' END))REASON ,AW_FST_REMARKS,AW_STATUS,AW_REF_DOC_NO
,(CASE WHEN SAP_EMP_CD IS NOT NULL THEN CAST(SAP_EMP_CD AS VARCHAR(10))+'/'+SAP_EMP_NM  ELSE ' ' END)APPBY
,(CASE WHEN USER_LOGIN IS NOT NULL THEN CAST(USER_LOGIN AS VARCHAR(10))+'/'+USER_NAME  ELSE ' ' END)UPBY
,Format(AW_UP_DATE, 'dd-MM-yyyy HH:mm')AW_UP_DATE,AW_SUG_DIFF as SUGAR_DIFF
FROM OTH_ABNORMAL_WMNT 
LEFT OUTER JOIN  VIBUSERS ON USER_LOGIN=AW_UP_BY
LEFT OUTER JOIN  VIB_EMP_MAST ON SAP_EMP_CD=AW_APP_BY
LEFT OUTER JOIN  OTH_ABNORMAL_REASON ON AW_REASON=abr_code
WHERE  AW_TRAN_CMP= 0 order by AW_DATE_TIME desc ";
            if (Log)
            {
                return oracle.OracleDb.get_Dataset(Query, Constr.constr);
            }
            else
            {
                return oracle.OracleDb.get_DatasetWL(Query, Constr.constr);
            }
        }

        public bool UpdateAbnormal(string DocumentNo, string AppBy, string Reason, string AW_WB_NO, string Remark,string SugarDiff)
        {
            bool flag = false;
            if (Remark == "") Remark = " ";
            if (SugarDiff == "") SugarDiff = "0";
            string query = " update OTH_ABNORMAL_WMNT SET AW_ACTION='1',AW_SUG_DIFF='"+ SugarDiff+ "',AW_APP_BY='" + AppBy + "',AW_UP_BY='" + Constr.currentuser + "',AW_UP_DATE=getdate(),AW_REMARK='" + Remark + "'  where  AW_DOC_NO='" + DocumentNo + "' AND  AW_WB_NO='" + AW_WB_NO + "' AND  AW_REASON='" + Reason + "' ";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }


        public bool DisapproveAbnormal(string DocumentNo, string AppBy, string Reason, string AW_WB_NO, string Remark)
        {
            bool flag = false;
            if (Remark == "") Remark = " ";
            string query = " update OTH_ABNORMAL_WMNT SET AW_ACTION='2',AW_APP_BY='" + AppBy + "',AW_UP_BY='" + Constr.currentuser + "',AW_UP_DATE=getdate(),AW_REMARK='" + Remark + "',AW_TRAN_CMP=1  where  AW_DOC_NO='" + DocumentNo + "' AND  AW_WB_NO='" + AW_WB_NO + "' AND  AW_REASON='" + Reason + "' ";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            query = " update VIB_OTHER_CANE set OTH_CANCEL=9,OTH_USER='" + Constr.currentuser + "',OTH_CANCELDT=getdate(),oth_cancel_reason='" + Remark + "' where OTH_NO='" + DocumentNo + "'";
            oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (count > 0)
            {
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }

        public string GetDISAPPROVE(string Reason)
        {
            return oracle.OracleDb.get_String("select ABR_DISAPPROVE from OTH_ABNORMAL_REASON where ABR_CODE='" + Reason + "'", Constr.constr);
        }

        public string GetAppName(string code)
        {
            return oracle.OracleDb.get_String("select SAP_EMP_NM from VIB_EMP_MAST where SAP_EMP_CD='" + code + "'", Constr.constr);
        }

        public string getPartyName(string partyCode)
        {
            return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + partyCode + "'", Constr.constr);
        }
        public string getPartyAddress(string partyCode)
        {
            return oracle.OracleDb.get_String("select VD_ADD1 from VIB_OTH_VENDOR where vd_code='" + partyCode + "'", Constr.constr);
        }


        public bool CheckValidDiffTokenToFirstWeight(DateTime Trantime, string Token, string Counter, string Truck, out string diffmin, out int reason)
        {
            bool Rv = false;
            reason = 0;
            try
            {
                int validdiffmax = 0;
                validdiffmax = GWControl.OTH_MAX_TIME_GAP_BETWEEN_TOKEN_TO_FIRST_WEIGHT_IN_MINUTES;
                DateTime currenttime = Constr.getDateTime();
                TimeSpan diff = currenttime.Subtract(Trantime);
                diffmin = Convert.ToInt64(diff.TotalMinutes).ToString();
                if (diff.TotalMinutes <= validdiffmax)
                {
                    Rv = true;
                }
                else
                {
                    Rv = false;
                }
                if (!Rv)
                {
                    reason = 3;
                    GWControl.InsertAbnormal_Oth(Token, "0", Truck, Counter, "0", "3", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Max Gap Token FirstWeight:" + GWControl.OTH_MAX_TIME_GAP_BETWEEN_TOKEN_TO_FIRST_WEIGHT_IN_MINUTES);
                }
            }
            catch (Exception ex)
            {
                diffmin = "0";
                Rv = false;
            }
            return Rv;
        }

        public bool CheckValidDiffFirstToSecond(DateTime Trantime, string Token, string Counter, string Truck, out string diffmin, out int reason)
        {
            bool Rv = false;
            reason = 0;
            try
            {
                int validdiffmax = 0;
                validdiffmax = GWControl.OTH_MAX_TIME_GAP_BETWEEN_FIRST_TO_SECOND_WEIGHT_IN_MINUTES;
                DateTime currenttime = Constr.getDateTime();
                TimeSpan diff = currenttime.Subtract(Trantime);
                diffmin = Convert.ToInt64(diff.TotalMinutes).ToString();
                if (diff.TotalMinutes <= validdiffmax)
                {
                    Rv = true;
                }
                else
                {
                    Rv = false;
                }
                if (!Rv)
                {
                    reason = 4;
                    GWControl.InsertAbnormal_Oth(Token, "0", Truck, Counter, "0", "4", "Mintues Diff:" + Convert.ToInt32(diff.TotalMinutes) + " Max Gap FirstWeight TO SecondWeight:" + GWControl.OTH_MAX_TIME_GAP_BETWEEN_FIRST_TO_SECOND_WEIGHT_IN_MINUTES);
                }
            }
            catch (Exception ex)
            {
                diffmin = "0";
                Rv = false;
            }
            return Rv;
        }

        public DataRow getLastTareWeight(string TrcukNo)
        {
            string Query = "select oth_tare,tare_date from(select oth_tare,Format(oth_tare_date,'DD/MM/YYYY')tare_date from VIB_OTHER_CANE where oth_truck='" + TrcukNo + "' and OTH_GROSS>0 and OTH_TARE>0 order by oth_tare_date desc,oth_tare_time desc )cd where rownum=1";
            DataRow dr = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            return dr;

        }





        #endregion

    }
}
