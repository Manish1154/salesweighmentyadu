using System;
using System.Data;

namespace VibrantLib.Classes
{
    public class ClActionMenu : comman.Comman
    {


        public DataSet Getdata()
        {
            string Query = "select * from ActionMenu   order by am_code ";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

        public DataSet GetUserData()
        {
            string Query = @"SELECT AM_CODE CODE, am_desc AS FORM FROM ActionMenu WHERE ISNULL(AM_STATUS,0)= 1 ORDER BY AM_CODE";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

        public void getUserAction(string Menu, string User, out int ISModify, out int Delete)
        {
            string Query = @"select ActionUser.AU_DELETE,ActionUser.AU_MODIFY
from ActionUser join ACTIONMENU on ACTIONMENU.AM_CODE=ActionUser.AU_AMCODE where ACTIONMENU.AM_STATUS=1
and lower(AM_NAME)='"+ Menu.ToLower() + "' and ActionUser.AU_UCODE='"+ User + "'";
            DataRow dr=oracle.OracleDb.get_DataRow(Query, Constr.constr);
            if (dr != null)
            {
                if (dr["AU_DELETE"].ToString() == "1")
                {
                    Delete = 1;
                }
                else
                {
                    Delete = 0;
                }
                if (dr["AU_MODIFY"].ToString() == "1")
                {
                    ISModify = 1;
                }
                else
                {
                    ISModify = 0;
                }

            }
            else
            {
                ISModify = 0;
                Delete = 0;
            }
        }


        public DataSet GetUserData(string User)
        {
            string Query = @"select AU_AMCODE,AU_MODIFY,AU_DELETE from ActionUser WHERE AU_UCODE='" + User + "'";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }


        public bool InsertControl(String AM_CODE, String AM_NAME, String AM_DESC, String AM_STATUS)
        {

            bool flag = false;
            string query = "insert into ActionMenu (AM_CODE,AM_NAME,AM_DESC,AM_STATUS) values('" + AM_CODE + "','" + AM_NAME + "','" + AM_DESC + "','" + AM_STATUS + "')";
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
        public bool InsertUserAction(String AU_CODE, String AU_AMCODE,string IsModify,string IsDelete)
        {

            bool flag = false;
            string query = "insert into ActionUser (AU_UCODE,AU_AMCODE,AU_MODIFY,AU_DELETE) values('" + AU_CODE + "','" + AU_AMCODE + "','"+ IsModify + "','"+ IsDelete + "')";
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
            string query = "delete from ActionUser where  AU_UCODE='" + AU_CODE + "'";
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

        public bool ReleaseUser(String AU_CODE)
        {
            bool flag = false;
            string query = "update vibusers set islogin=0 where USER_LOGIN='" + AU_CODE + "' ";
            int count = Convert.ToInt32(oracle.OracleDb.ExecuteNonQuery(query, Constr.constr));
            if (count > 0)
            {
                oracle.OracleDb.ExecuteNonQuery("update User_log set USR_LOGOUTDTTM=GETDATE(),USR_REL_DTTM=getdate(),USR_REL_BY='" + Constr.currentuser.ToUpper() + "' where USR_LOGINID='" + Constr.currentuser.ToUpper() + "' AND USR_LOGINDTTM=(SELECT MAX(USR_LOGINDTTM) FROM User_log where USR_LOGINID='" + AU_CODE + "' )", Constr.constr);
                flag = true;
            }
            else
            {
                flag = false;
            }
            return flag;
        }



        public bool UpdateControl(String AM_CODE, String AM_NAME, String AM_DESC, String AM_STATUS)
        {

            bool flag = false;
            string query = "update  ActionMenu set AM_NAME='" + AM_NAME + "',AM_DESC='" + AM_DESC + "',AM_STATUS='" + AM_STATUS + "' where AM_CODE='" + AM_CODE + "'";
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
        public bool ChangePassword(String Password)
        {

            bool flag = false;
            string query = "update  vibusers set PASSWD3='" + Password.Trim()+ "' where upper(USER_LOGIN)='" +Constr.currentuser.ToUpper() + "'";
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

        public DataRow getDataRow(string controlid)
        {
            string Query = "Select * from ActionMenu where AM_CODE= '" + controlid + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public string Getconrolid(string conid)
        {
            string Query = "select AM_CODE  from ActionMenu where AM_CODE='" + conid + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);

        }
        public string UserName(string Uid)
        {
            string Query = "select  USER_NAME from VIBUSERS where user_login='" + Uid + "'";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }
        public DataRow UserNameInfo(string Uid)
        {
            string Query = "select USER_NAME,MACHINE,LAST_LOGIN_DATE,ISLOGIN from vibusers where USER_LOGIN='" + Uid + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
    }

}
