using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class OtherWeightment_BL
    {
        #region GatePass
        public DataTable getItemList()
        {
            string Query = "";
            if (GWControl.FACTORY_CODE == 51)
            {
                Query = "SELECT IT_CODE,IT_DESC+'-'+CAST(IT_CODE AS VARCHAR(100)) AS IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_DESC";
            }
            else
            {
             //   Query = "SELECT IT_CODE,CAST(IT_CODE AS VARCHAR(100))+'-'+IT_DESC AS IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_CODE";
                Query = "SELECT IT_CODE,IT_DESC AS IT_DESC FROM VIB_OTHER_ITEM ORDER BY IT_CODE";
            }
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getCompanyList()
        {
            string Query = "SELECT C_CODE,C_NAME FROM VIB_Company ORDER BY C_CODE";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getTruck()
        {
            string Query = "SELECT DISTINCT OTH_TRUCK  FROM VIB_OTHER_CANE ORDER BY OTH_TRUCK";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getParty()
        {
            string Query = "SELECT DISTINCT OTH_PARTY_NAME  FROM VIB_OTHER_CANE ORDER BY OTH_PARTY_NAME";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getAddress()
        {
            string Query = "SELECT DISTINCT OTH_ADD  FROM VIB_OTHER_CANE ORDER BY OTH_ADD";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getNarretion()
        {
            string Query = "SELECT DISTINCT OTH_NARRATION  FROM VIB_OTHER_CANE ORDER BY OTH_NARRATION";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getDriver()
        {
            string Query = "SELECT DISTINCT OTH_DRIVER  FROM VIB_OTHER_CANE ORDER BY oth_driver";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public int getKGLimit()
        {       
            string Query = " Select K_ALLOW_KG from Kanta where k_id ="+GWControl.KANTA_COUNTERNO;
            int ErrorCount = Convert.ToInt32(oracle.OracleDb.get_String(Query, Constr.constr));
            return ErrorCount;
        }

      
        public DataTable getDriverMobile()
        {
            string Query = "SELECT DISTINCT OTH_DRIVERMOB  FROM VIB_OTHER_CANE ORDER BY OTH_DRIVERMOB";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }
        public DataTable getOTH_TRANSPORTER()
        {
            string Query = "SELECT DISTINCT OTH_TRANSPORTER  FROM VIB_OTHER_CANE ORDER BY OTH_TRANSPORTER";
            return oracle.OracleDb.get_Table(Query, Constr.constr);
        }

        public bool CheckTruckForGatePass(string TrcukNo, out string MSG)
        {
            string Query = "SELECT  OTH_GROSS,OTH_TARE FROM VIB_OTHER_CANE WHERE OTH_TRUCK = '" + TrcukNo + "' AND (OTH_GROSS=0 OR OTH_TARE=0) and OTH_CANCEL=0";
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
        public bool CheckIGP(string IGP,string ItemCode,string UNIT ,out string MSG)
        {
            string Query = "SELECT  OTH_NO FROM VIB_OTHER_CANE WHERE OTH_UNIT='"+UNIT+"' AND OTHER_IGP = '" + IGP + "' and OTH_ITEM="+ ItemCode + " AND OTH_CANCEL=0";
            DataRow dr = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (dr == null)
            {
                MSG = "";
                return false;
            }          
            MSG = "DO NO  ALREADY USED IN TRANSACTION=> " + dr["OTH_NO"].ToString();
            return true;
        }



        #endregion

        #region Weight
        public DataRow getDataForWeight(string Token)
        {
            string Query = "select OTH_CHALLANWT,OTH_NO,OTH_GROSS,OTH_TARE,oth_truck,IT_CODE,IT_DESC,IT_SUGAR_FLAG,OTH_NARRATION,OTH_ADD,OTH_50_BAGS,OTH_100_BAGS,OTH_WMNT_TYPE,OTH_UNIT,OTH_PARTY_NAME,OTH_SUPPLIER,OTH_TR_FIMG,OTH_TR_BIMG,OTH_GR_FIMG,OTH_GR_BIMG,OTH_TAREDATETIME,OTH_GROSSDATETIME,OTH_TOKENDATETIME,oth_driver,oth_ManualToken,OTH_CANCEL,oth_cancel_reason,oth_no_party,OTH_VEHICLE,OTH_TRANSPORTER,OTH_DRIVERMOB,OTH_TRANSPORTER,OTH_VEHICLE,oth_driverdl,oth_trans,OTH_OT_CUSTOMER,OTH_OT_TRANS,oth_GateRemark,(case when oth_gross>0 then format(OTH_GROSSDATETIME,'dd/MM/yyyy HH:mm') else '' end)GrossTime,(case when oth_Tare>0 then format(OTH_TAREDATETIME,'dd/MM/yyyy HH:mm') else '' end)TareTime,OTHER_IGP,OTH_DISP_FLAG,cast(oth_api_flag as int) as oth_api_flag,OTHER_license from VIB_OTHER_CANE join  VIB_OTHER_ITEM on oth_item=it_code where oth_no='" + Token + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataRow getDataForWeightNonEx(string Token)
        {
            string Query = "select OTH_NO,OTH_GROSS,OTH_TARE,oth_truck,IT_CODE,IT_DESC,IT_SUGAR_FLAG,OTH_NARRATION,OTH_ADD,OTH_50_BAGS,OTH_100_BAGS,OTH_WMNT_TYPE,OTH_UNIT,OTH_PARTY_NAME,OTH_SUPPLIER,OTH_TR_FIMG,OTH_TR_BIMG,OTH_GR_FIMG,OTH_GR_BIMG,OTH_TAREDATETIME,OTH_GROSSDATETIME,OTH_TOKENDATETIME,oth_driver,oth_ManualToken,OTH_CANCEL,oth_cancel_reason,oth_no_party,OTH_VEHICLE,OTH_TRANSPORTER,OTH_DRIVERMOB,OTH_TRANSPORTER,OTH_VEHICLE,oth_driverdl,oth_trans,OTH_OT_CUSTOMER,OTH_OT_TRANS,oth_GateRemark,(case when oth_gross>0 then format(OTH_GROSSDATETIME,'dd/MM/yyyy HH:mm') else '' end)GrossTime,(case when oth_Tare>0 then format(OTH_TAREDATETIME,'dd/MM/yyyy HH:mm') else '' end)TareTime,OTHER_IGP,OTH_DISP_FLAG,cast(oth_api_flag as int) as oth_api_flag,Format(Oth_Gross_date,'dd-MM-yyyy')Oth_Gross_date,Oth_Gross_Time,Format(oth_Tare_date,'dd-MM-yyyy')oth_Tare_date,oth_tare_Time from VIB_OTHER_CANE join  VIB_OTHER_ITEM on oth_item=it_code where oth_no='" + Token + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataTable getTruckForWeight()
        {
            string Query = "SELECT DISTINCT OTH_TRUCK FROM  VIB_OTHER_CANE WHERE (OTH_GROSS=0 OR OTH_TARE=0) and OTH_CANCEL=0 ";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr).Tables[0];
        }
        public string getItemInOutFLG(string ItemCode)
        {
            string Query = "SELECT IT_INOUT FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public string getItemWTFlag(string ItemCode)
        {
            string Query = "SELECT IT_ISCHALLANWT FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getSugarFLAG(string ItemCode)
        {
            string Query = "SELECT IT_SUGAR_FLAG FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getISIGPFLG(string ItemCode)
        {
            string Query = "SELECT IT_ISIGP FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public string getItemCateg(string ItemCode)
        {
            string Query = "SELECT IT_CATEG FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getlicense(string ItemCode)
        {
            string Query = "SELECT IT_license FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getSugarFlag(string ItemCode)
        {
            string Query = "SELECT IT_SUGAR_FLAG FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getSCode(string ItemCode)
        {
            string Query = "SELECT it_scode FROM VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public decimal getTrcukLastTareWeight(string TrcukNo, out string Othno)
        {
            decimal Tare = 0;
            Othno = "0";
            string Query = "select top(1) oth_tare,oth_no from VIB_OTHER_CANE where oth_truck='" + TrcukNo + "' order by oth_tare_date desc,oth_tare_time desc";
            DataRow dr = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (dr != null)
            {
                decimal.TryParse(dr["oth_tare"].ToString(), out Tare);
                Othno = dr["oth_no"].ToString();
            }
            return Tare;
        }

        public string Proc_Call(string Company, string Item, string Truck, DateTime TranDate, string TranTIME, int TranType, string TranINOUT, string DriverMobile, string vehilce,string transporter,string labtest, string COUNTER, string tUser, int _NoofParty, string Party = " ", string address = " ", string Narration = " ", string GrossWT = "0", string TareWT = "0", string OTHNO = "0", string N50BAG = "0", string N100BAG = "0", string BAGWEIGHT = "0", string BAGWEIGHTDIFF = "0", string FIMG = " ", string BIMG = " ", string PartyCode = " ", string ManualToken = "0", string Driver = " ", string CardNo = "0",string PressmudRef="0", string DriverDl=" ")
        {
            try
            {
                using (SqlConnection con = new SqlConnection(Constr.constr))
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand();
                    cmd.CommandText = "OTH_TRAN_PROC";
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
                    cmd.Parameters.Add(new SqlParameter("driverMobile", DriverMobile));
                    cmd.Parameters.Add(new SqlParameter("vehilce", vehilce));
                    cmd.Parameters.Add(new SqlParameter("transporter", transporter));
                    cmd.Parameters.Add(new SqlParameter("LabTest", labtest));
                    cmd.Parameters.Add(new SqlParameter("COUNTER", COUNTER));
                    cmd.Parameters.Add(new SqlParameter("tUser", tUser));
                    cmd.Parameters.Add(new SqlParameter("Party", Party));
                    cmd.Parameters.Add(new SqlParameter("address", address));
                    cmd.Parameters.Add(new SqlParameter("Narration", Narration));
                    cmd.Parameters.Add(new SqlParameter("GrossWT", GrossWT));
                    cmd.Parameters.Add(new SqlParameter("TareWT", TareWT));
                    cmd.Parameters.Add(new SqlParameter("OTHNO", OTHNO));
                    cmd.Parameters.Add(new SqlParameter("N50BAG", N50BAG));
                    cmd.Parameters.Add(new SqlParameter("N100BAG", N100BAG));
                    cmd.Parameters.Add(new SqlParameter("BAGWEIGHT", BAGWEIGHT));
                    cmd.Parameters.Add(new SqlParameter("BAGWEIGHTDIFF", BAGWEIGHTDIFF));
                    cmd.Parameters.Add(new SqlParameter("FIMG", FIMG));
                    cmd.Parameters.Add(new SqlParameter("BIMG", BIMG));
                    cmd.Parameters.Add(new SqlParameter("PartyCode", PartyCode));
                    cmd.Parameters.Add(new SqlParameter("ManualToken", ManualToken));
                    cmd.Parameters.Add(new SqlParameter("Driver", Driver));
                    cmd.Parameters.Add(new SqlParameter("NoofParty", _NoofParty));
                    cmd.Parameters.Add(new SqlParameter("CardNo", CardNo));
                    cmd.Parameters.Add(new SqlParameter("PressmudRefNo", PressmudRef));
                    cmd.Parameters.Add(new SqlParameter("DriverDL", DriverDl));
                    SqlParameter spResult = new SqlParameter("res", SqlDbType.VarChar, 100);
                    spResult.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(spResult);
                    #region PROC_LOG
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
                    //    oracle.OracleDb.LogQuery("Proc_Call", "OtherWeightment_BL", sb.ToString());
                    //}
                    #endregion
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
                        oracle.OracleDb.LogQuery("Proc_Call", "OtherWeightment_BL", sb.ToString());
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
        public bool UpdateDispatch(string Token,string OTH_ADD, string OTH_SUPPLIER, string OTH_PARTY_NAME, string OTH_DRIVER, string OTH_DRIVERMOB, string oth_trans, string OTH_TRANSPORTER)
        {           
            string Query = "update VIB_OTHER_CANE set OTH_ADD='"+ OTH_ADD + "',OTH_SUPPLIER='" + OTH_SUPPLIER + "',OTH_PARTY_NAME='"+ OTH_PARTY_NAME + "',OTH_DRIVER='"+ OTH_DRIVER + "',OTH_DRIVERMOB='"+ OTH_DRIVERMOB + "',oth_trans='"+ oth_trans + "',OTH_TRANSPORTER='"+ OTH_TRANSPORTER + "',OTH_DISP_DATE=GETDATE(),OTH_DISP_FLAG=1,OTH_DISP_OPER='"+Constr.currentuser+"' where OTH_NO=" + Token;
            int ErrorCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            if (ErrorCount > 0) return true;
            else return false;
        }
        public bool UpdateEx(string Token, string Gross,string Tare)
        {
            string Query = "update VIB_OTHER_CANE set OTH_gross='" + Gross + "',OTH_tare='" + Tare + "',oth_api_flag=0 where OTH_NO=" + Token;
            int ErrorCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            if (ErrorCount > 0) return true;
            else return false;
        }

        public bool UpdateExNon(string Token, string Gross, string Tare,DateTime dtTare,DateTime dtGross)
        {
            string Query = "update VIB_OTHER_CANE set OTH_gross='" + Gross + "',OTH_tare='" + Tare + "',oth_api_flag=0,oth_Tare_date='" + dtTare.ToString("dd-MMM-yyyy") + "',oth_tare_Time='" + dtTare.ToString("HHmm")  + "',oth_taredatetime='" + dtTare.ToString("yyyy-MM-dd HH:mm:ss") + "' ,OTH_GROSS_DATE='" + dtGross.ToString("yyyy-MM-dd") + "', OTH_GROSS_TIME='" + dtGross.ToString("HHmm") + "',OTH_GROSSDATETIME='" + dtGross.ToString("yyyy-MM-dd HH:mm:ss") + "' where OTH_NO=" + Token;
            int ErrorCount = oracle.OracleDb.ExecuteNonQuery(Query, Constr.constr);
            if (ErrorCount > 0) return true;
            else return false;
        }

        public bool CheckDipItem(string Item,string Categ)
        {
            string Query = "Select count(*) from  VIB_OTHER_ITEM where IT_ISDISP="+Categ+" and it_code='"+ Item + "'";
            int ErrorCount =Convert.ToInt32( oracle.OracleDb.get_String(Query ,Constr.constr));
            if (ErrorCount > 0) return true;
            else return false;
        }
        public int CheckDipWeightItem(string Item)
        {
            string Query = "Select IT_ISDISP from  VIB_OTHER_ITEM where it_code='" + Item + "'";
            int ErrorCount = Convert.ToInt32(oracle.OracleDb.get_String(Query, Constr.constr));
            return ErrorCount;
        }
        #endregion

        #region Allow Abnormal

        public DataSet Getdata(bool Log)
        {
            string Query = @"SELECT AW_WB_NO,AW_DOC_NO,Format(AW_DATE, 'dd-mm-yyyy')CDate,Format(AW_DATE_TIME, 'dd-MM-yyyy HH:mm')AW_DATE_TIME1,AW_DATE_TIME,AW_TRUCK AW_TRUCKNO,AW_REASON,(CASE WHEN AW_ACTION=1 THEN 'ALLOWED' ELSE '' END)ACTION,(cast(AW_REASON as varchar)+(case when ABR_REASON IS NOT NULL THEN '-'+ABR_REASON ELSE '' END))REASON ,AW_FST_REMARKS,AW_STATUS,AW_REF_DOC_NO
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

        public bool UpdateAbnormal(string DocumentNo, string AppBy, string Reason, string AW_WB_NO, string Remark, string SugarDiff)
        {
            bool flag = false;
            if (Remark == "") Remark = " ";
            if (SugarDiff == "") SugarDiff = "0";
            string query = " update OTH_ABNORMAL_WMNT SET AW_ACTION='1',AW_SUG_DIFF='" + SugarDiff + "',AW_APP_BY='" + AppBy + "',AW_UP_BY='" + Constr.currentuser + "',AW_UP_DATE=getdate(),AW_REMARK='" + Remark + "'  where  AW_DOC_NO='" + DocumentNo + "' AND  AW_WB_NO='" + AW_WB_NO + "' AND  AW_REASON='" + Reason + "' ";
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

        public string GetAppName(string code, string DocNo)
        {
            string Query = "";
            if (GWControl.FACTORY_CODE == 60|| GWControl.FACTORY_CODE == 52)
            {
                if (DocNo.Trim().Length == 0)
                {
                    return "";
                }
                string ItemCode = VibrantLib.Classes.oracle.OracleDb.get_String("select oth_item from VIB_OTHER_CANE where  oth_no='" + DocNo + "' ", Constr.constr);
                Query = "select SAP_EMP_NM from VIB_EMP_MAST where SAP_EMP_CD='" + code + "' and SAP_DPT in(select It_dpt from VIB_OTHER_ITEM where it_code='" + ItemCode + "')";
            }
            else
            {
                Query = "select SAP_EMP_NM from VIB_EMP_MAST where SAP_EMP_CD='" + code + "'";
            }
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public string getPartyName(string partyCode,string Inout)
        {

            if (Inout == "1")
            {
                return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + partyCode + "' and VD_TYPE=3", Constr.constr);
            }
            else
            {
                return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + partyCode + "' and VD_TYPE=2" , Constr.constr);
            }

            
        }
        public string getTransName(string TransCode)
        {
            return oracle.OracleDb.get_String("select vd_name from VIB_OTH_VENDOR where vd_code='" + TransCode + "' and VD_TYPE=1", Constr.constr);
        }
        public string getItemName(string ItemCode)
        {
            string Query = "SELECT IT_DESC FROM  VIB_OTHER_ITEM WHERE IT_CODE='" + ItemCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getvehicleName(string VTCode)
        {
            string Query = "SELECT VT_NAME FROM VehicleType WHERE VT_CODE='" + VTCode + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public string getPartyAddress(string partyCode, string Inout)
        {          
                if (Inout == "1")
                {
                    return oracle.OracleDb.get_String("select VD_ADD1 from VIB_OTH_VENDOR where vd_code='" + partyCode + "' and VD_TYPE=3", Constr.constr);
                }
                else
                {
                    return oracle.OracleDb.get_String("select VD_ADD1 from VIB_OTH_VENDOR where vd_code='" + partyCode + "' and VD_TYPE=2", Constr.constr);
                }                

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
            string Query = "select top(1) oth_tare,Format(oth_tare_date,'DD/MM/YYYY')tare_date from VIB_OTHER_CANE where oth_truck='V897898' and OTH_GROSS>0 and OTH_TARE>0 order by oth_tare_date desc,oth_tare_time desc";
            DataRow dr = oracle.OracleDb.get_DataRow(Query, Constr.constr);
            return dr;
        }





        #endregion

        #region Preshmud
        public DataRow getPressMud(string Token)
        {
            string Query = @"SELECT PD_STATUS,PD_DELV_DT, PD_VILL,PD_GROW,G_NAME,G_FATHER,V_NAME,PD_GE_BYPASS,PD_TOK_TYPE FROM PRESSMUD_DTL  
JOIN VIB_VILLAGE ON V_CODE = PD_VILL
JOIN VIB_GROWER ON G_VILL = PD_VILL AND G_CODE = PD_GROW WHERE PD_TOKEN='" + Token + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        #endregion

        #region Smart
        public string checkTokenvalid(string CardNo)
        {
            return oracle.OracleDb.get_String("Select oth_no from VIB_OTHER_CANE where OTH_CARD_NO like '%"+CardNo+"%' and (oth_tare=0 or oth_gross=0) and oth_cancel=0", Constr.constr);
        }
        public string checkTokenvalidForExit(string CardNo)
        {
            return oracle.OracleDb.get_String("Select oth_no from VIB_OTHER_CANE where OTH_CARD_NO like '%" + CardNo + "%' and oth_tare>0 and  oth_gross>0 and oth_cancel=0 and OTH_EXIT_FLAG=0", Constr.constr);
        }
        #endregion

        #region Checks

        public string GetTruckNo(string TruckNo)
        {
            string Query = "SELECT Vehicle_Code FROM TRUCK_MASTER Where Vehicle_Code='" + TruckNo + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public DataRow getTruckData(string TruckNo)
        {
            string Query = "Select [Vehicle_driver],[Vehicle_type],[Driver_licence] from TRUCK_MASTER  Where Vehicle_Code='" + TruckNo + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        #endregion


    }
}
