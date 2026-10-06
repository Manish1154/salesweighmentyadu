using System;
using System.Data;

namespace VibrantLib.Classes
{
    public class ClAbnormalAppRights : comman.Comman
    {    
        public DataSet GetUserData()
        {
            string Query = @"SELECT ABR_CODE CODE, ABR_REASON AS REASON FROM ABNORMAL_REASON  ORDER BY ABR_CODE";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }


        public DataSet GetUserData(string User)
        {
            string Query = @"select AP_ABCODE from ABNORMAL_APP_BY_RIGHTS WHERE AP_UCODE ='" + User + "'";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }
        public bool CheckUserAbnormal(string AppUser,string Reason)
        {
            bool flag = false;
            string Query = @"select count(*) from ABNORMAL_APP_BY_RIGHTS WHERE AP_UCODE ='" + AppUser + "' and AP_ABCODE='" + Reason + "'";
            int count = Convert.ToInt32(oracle.OracleDb.get_String(Query, Constr.constr));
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

        public bool InsertUserAction(String AU_CODE, String AP_ABCODE)
        {

            bool flag = false;
            string query = "insert into ABNORMAL_APP_BY_RIGHTS (AP_UCODE ,AP_ABCODE) values('" + AU_CODE + "','" + AP_ABCODE + "')";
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
        public bool DeleteUserAction(String AU_CODE)
        {

            bool flag = false;
            string query = "delete from ABNORMAL_APP_BY_RIGHTS where  AP_UCODE ='" + AU_CODE + "'";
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
        public string UserName(string Uid)
        {
            string Query = "select  SAP_EMP_NM from VIB_EMP_MAST where SAP_EMP_CD='" + Uid + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
    }

}
