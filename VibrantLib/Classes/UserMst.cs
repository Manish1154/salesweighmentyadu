using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class UserMst : comman.Comman
    {

      
        public DataSet Getdata()
        {           
            string Query = "SELECT USER_LOGIN USERCODE,USER_NAME USERNAME,Format(LAST_LOGIN_DATE,'dd/MM/yyyy HH:mm')LASTLOGINDATE,Format(VALIDITY_DATE,'dd/MM/yyyy') VALIDATEDATE,UREMARK REMARK,MACHINE,ISLOGIN,ISACTIVE,USER_IMEI_NO,IS_CHECKER,User_Roll FROM VIBUSERS ORDER BY USER_LOGIN";
            return oracle.OracleDb.get_Dataset(Query,Constr.constr);
        }
        public DataTable GetRoll()
        {
            string Q = "Select R_ID,R_Name from User_Roll";
            return oracle.OracleDb.get_Table(Q,Constr.constr);
        }
        public bool InsertUser(String USER_LOGIN,String USER_NAME,String VALIDITY_DATE, String passwd3,string Remark,string ISActive,string IMEINO,string IsChecker,string UserRoll)
        {               
            bool flag = false;
            if (Remark == "")
            {
                Remark = " ";
            }
            string query = "insert into VIBUSERS(USER_LOGIN,USER_NAME,VALIDITY_DATE,passwd3,LAST_LOGIN_DATE,UREMARK,ISActive,USER_IMEI_NO,IS_CHECKER,User_Roll) values('" + USER_LOGIN+"','"+USER_NAME+"','"+VALIDITY_DATE+ "','"+passwd3+"','01-JAN-2000','"+Remark+ "','" + ISActive + "','"+ IMEINO + "','"+ IsChecker + "','"+UserRoll+"')";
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
       
        public bool DeleteUser(String USER_LOGIN)
        {

            bool flag = false;
            string query = "delete from VIBUSERS where  USER_LOGIN='" + USER_LOGIN + "'";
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


        public bool UpdateControl(String USER_LOGIN, String USER_NAME, String VALIDITY_DATE, String passwd3, string Remark, string ISActive, string IMEINO, string IsChecker,string User_Roll)
        {
            bool flag = false;
            string query = "update  VIBUSERS set USER_NAME='" + USER_NAME + "',VALIDITY_DATE='" + VALIDITY_DATE + "',passwd3='" + passwd3 + "',UREMARK='"+Remark+ "',ISActive='"+ISActive+ "',USER_IMEI_NO='"+ IMEINO + "',IS_CHECKER='"+ IsChecker + "',User_Roll='"+User_Roll+"' where USER_LOGIN='" + USER_LOGIN + "'";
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
            string Query = "Select * from VIBUSERS where USER_LOGIN= '" + controlid + "'";
            return oracle.OracleDb.get_DataRow(Query,Constr.constr);
        }

        public string Getconrolid(string conid)
        {
            string Query = "select USER_LOGIN  from VIBUSERS where USER_LOGIN='" + conid + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);

        }       
    }

}
