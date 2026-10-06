using System;
using System.Data;

namespace VibrantLib.Classes
{
    public class ClAbnormalRights_Oth : comman.Comman
    {

      
        public DataSet Getdata()
        {           
            string Query = "select * from OTH_ABNORMAL_REASON   order by abr_code ";
            return oracle.OracleDb.get_Dataset(Query,Constr.constr);
        }

        public DataSet GetUserData()
        {
            string Query = @"SELECT ABR_CODE CODE, ABR_REASON AS REASON FROM OTH_ABNORMAL_REASON  ORDER BY ABR_CODE";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }


        public DataSet GetUserData(string User)
        {
            string Query = @"select AR_ABCODE from OTH_ABNORMAL_RIGHTS WHERE AR_UCODE ='" + User + "'";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }
        public bool CheckUserAbnormal(string User,string Reason)
        {
            bool flag = false;
            string Query = @"select count(*) from OTH_ABNORMAL_RIGHTS WHERE AR_UCODE ='" + User + "' and AR_ABCODE='" + Reason + "'";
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

        public bool InsertUserAction(String AU_CODE, String AR_ABCODE)
        {

            bool flag = false;
            string query = "insert into OTH_ABNORMAL_RIGHTS (AR_UCODE ,AR_ABCODE) values('" + AU_CODE + "','" + AR_ABCODE + "')";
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
            string query = "delete from OTH_ABNORMAL_RIGHTS where  AR_UCODE ='" + AU_CODE + "'";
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
            
            string Query = "select  USER_NAME from VIBUSERS where user_login='" + Uid + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
    }

}
