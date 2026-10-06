using System;
using System.Data;


namespace VibrantLib.Classes
{
    public class Allow_Abnormal
    {
        public string GetUserRoll(string Ucode)
        {
            string Query = "SELECT USER_ROLL FROM VIBUSERS WHERE USER_LOGIN='" + Ucode + "'";          
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public DataSet Getdata(bool Log,string Uroll)
        {
            string Condition = "";
            if (Uroll == "1" && GWControl.ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT==1)
            {
                Condition = "And AW_InCharge_FLAG=0 And AW_CANEGM_FLAG=0 And AW_ACTION=0";
            }
            if (Uroll == "2" && GWControl.ABNORMAL_CANEGM_RIGHTS_IMPLEMENT==1)
            {
                Condition = "And AW_InCharge_FLAG=1 And AW_CANEGM_FLAG=0 And AW_ACTION=0";
                if (GWControl.ABNORMAL_CANEINCHARGE_RIGHTS_IMPLEMENT==0)
                {
                    Condition = "And AW_CANEGM_FLAG=0 And AW_InCharge_FLAG=0 And AW_ACTION=0";
                }
            }
            string Query = @"SELECT AW_WB_NO,(case when AW_TYPE=1 then 'P' else 'R' End)Type,(case when AW_TYPE=1 then 'P' else 'R' End)+'-'+(case when AW_status=1 then 'TK' when AW_status=2 then 'GR' when AW_status=3 then 'TR' else 'UN' End)TypeDesc,AW_DOC_NO,0 tokenno,Format(AW_DATE, 'dd-MM-yyyy')CDate,Format(AW_DATE_TIME, 'dd-MM-yyyy HH:mm')AW_DATE_TIME1,AW_DATE_TIME,AW_MODE AS MODES,AW_TRUCK AW_TRUCKNO,AW_LOC_CD,AW_REF_LOC_CD,AW_REF_DOC_NO,AW_REASON,(CASE WHEN AW_ACTION=1 THEN 'ALLOWED' ELSE '' END)ACTION,(cast(AW_REASON as varchar)+(case when ABR_REASON IS NOT NULL THEN '-'+ABR_REASON ELSE '' END))REASON ,AW_FST_REMARKS,AW_STATUS,AW_CANEGM_FLAG,AW_CANEGM_REMARK	,AW_CANEGM_DATETIME	,AW_InCharge_FLAG	,AW_InCharge_REMARK	,AW_InCharge_DATETIME	    
            ,(CASE WHEN SAP_EMP_CD IS NOT NULL THEN CAST(SAP_EMP_CD AS VARCHAR(10))+'/'+SAP_EMP_NM  ELSE ' ' END)APPBY
            ,(CASE WHEN USER_LOGIN IS NOT NULL THEN CAST(USER_LOGIN AS VARCHAR(10))+'/'+USER_NAME  ELSE ' ' END)UPBY
            ,Format(AW_UP_DATE, 'dd-MM-yyyy HH:mm')AW_UP_DATE
            FROM VIB_ABNORMAL_WMNT 
            LEFT OUTER JOIN  VIBUSERS ON USER_LOGIN=AW_UP_BY
            LEFT OUTER JOIN  VIB_EMP_MAST ON SAP_EMP_CD=AW_APP_BY
            LEFT OUTER JOIN  ABNORMAL_REASON ON AW_REASON=abr_code
            WHERE  AW_TRAN_CMP= 0 "+Condition+" order by AW_DATE_TIME desc";
            if (Log)
            {
                return oracle.OracleDb.get_Dataset(Query, Constr.constr);
            }
            else
            {
                return oracle.OracleDb.get_DatasetWL(Query, Constr.constr);
            }
        }
             
        public bool UpdateAbnormal(string Type,string DocumentNo, string AppBy,string Reason,string AW_WB_NO, string Remark,string Appby2,string Uroll)
        {
            bool flag = false;
            string Condition = "";
            if (Remark == "") Remark = " ";
            if (Appby2.Trim() == "") Appby2 = "0";
            if (AppBy.Trim() == "") AppBy = "0";
            if (Uroll=="1")
            {
                Condition = "AW_InCharge_FLAG=1	,AW_InCharge_REMARK='"+ Remark + "'	,AW_InCharge_DATETIME=getdate(),";
            }
            if (Uroll=="2")
            {
                Condition= "AW_CANEGM_FLAG=1,AW_CANEGM_REMARK='"+ Remark + "',AW_CANEGM_DATETIME=getdate(),";
            }
            if (Uroll=="3")
            {
                Condition = "AW_ACTION='1',AW_UP_DATE=getdate(),AW_REMARK='" + Remark + "',";
            }
            string query = "update ABNORMAL_WMNT SET "+Condition+" AW_APP_BY='" + AppBy + "',AW_UP_BY='"+Constr.currentuser+ "',AW_APP_BY_II='"+Appby2+"'  where AW_TYPE='" + Type+"' AND  AW_DOC_NO='"+DocumentNo+ "' AND  AW_WB_NO='"+ AW_WB_NO + "' AND  AW_REASON='"+ Reason + "' ";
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

        public string GetAppName(string code)
        {
            string Query = "select SAP_EMP_NM from VIB_EMP_MAST where SAP_EMP_CD='" + code + "'";
            if (GWControl.FACTORY_CODE == 60)
            {
                Query = "select SAP_EMP_NM from VIB_EMP_MAST where SAP_EMP_CD = '" + code + "' and SAP_DPT = 'C'";
            }
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }       
    }
}
