using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class ParamControl : comman.Comman
    {

        public ParamControl()
        {
            TableName = "WEIGHT_PARAM";
        }
        public DataSet Getdata(string type,int ISActive,string Search)
        {

            /*
             "ALL",
            "PURCHASE  TOKEN",
            "CENTRE  TOKEN",
            "PURCHASE  GROSS",
            "CENTRE  GROSS",
            "PURCHASE  TARE",
            "CENTRE  TARE",
            "ADDITIONAL"
            
             */

            string WhereCondition = "";
            string WhereCondition1 = "";
            string WhereCondition2 = "";
            if (type.ToUpper() == "PURCHASE  TOKEN")
            {
                WhereCondition = " and CON_ID BETWEEN 1 and 50 ";
            }
            else if (type.ToUpper() == "CENTRE  TOKEN")
            {
                WhereCondition = " and CON_ID BETWEEN 151 and 200 ";
            }
            else if (type.ToUpper() == "PURCHASE  GROSS")
            {
                WhereCondition = " and CON_ID BETWEEN 51 and 100 ";
            }
            else if (type.ToUpper() == "CENTRE  GROSS")
            {
                WhereCondition = " and CON_ID BETWEEN 201 and 250 ";
            }
            else if (type.ToUpper() == "PURCHASE  TARE")
            {
                WhereCondition = " and CON_ID BETWEEN 101 and 150 ";
            }
            else if (type.ToUpper() == "CENTRE  TARE")
            {
                WhereCondition = " and CON_ID BETWEEN 251 and 300 ";
            }
            else if (type.ToUpper() == "ADDITIONAL")
            {
                WhereCondition = " and CON_ID BETWEEN 501 and 550 ";
            }
            else if (type.ToUpper() == "PRESS MUD")
            {
                WhereCondition = " and CON_ID BETWEEN 301 and 350 ";
            }
            else if (type.ToUpper() == "OTHER WIGHTMENT")
            {
                WhereCondition = " and CON_ID BETWEEN 351 and 400 ";
            }
            else if (type.ToUpper() == "PURCHY PORTING")
            {
                WhereCondition = " and CON_ID BETWEEN 401 and 420 ";
            }
            if (ISActive == 0)
            {
                WhereCondition1 = " and Con_ISActive =1";
            }
            if (Search.Trim().Length > 0)
            {
                WhereCondition2= "  and CON_DESC like '%"+Search+ "%'";
            }

            string Query = "select CON_ID,  CON_VALUE,CON_STANDARD,  CON_DESC,  CON_ISACTIVE from weight_param where 1=1 " + WhereCondition + WhereCondition1+ WhereCondition2+"   order by con_id ";
            return oracle.OracleDb.get_Dataset(Query,Constr.constr);
        }

        public void Start(string con_id, string con_value, string con_desc)

        {
            data.Clear();
            data.Add("con_id", con_id, true);
            data.Add("con_value", con_value);
            data.Add("con_desc", con_desc);
        }

        public bool InsertControl(string CON_ID, string CON_VALUE, string CON_DESC, int flg, string stdval)
        {
            bool flag = false;
            string query = "insert into WEIGHT_PARAM(CON_ID, CON_VALUE, CON_DESC,CON_ISACTIVE,CON_STANDARD) values('" + CON_ID + "', '" + CON_VALUE + "', '" + CON_DESC + "','" + flg + "','" + stdval + "')";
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
        public int getStdValueChange()
        {
            string query = "Select PStndValUpdate from season";
            int count;            
            int.TryParse(oracle.OracleDb.get_String(query, Constr.constr), out count);
            return count;
        }

        public bool InsertLog(string ConID, string ConValue, Int64 oldvalue, string currentuser,string AppBy="0",string Remark=" ",string P_Stnd_old="",string P_Stnd_New="")
        {
            if (P_Stnd_New == "" || P_Stnd_old=="")
            {
                P_Stnd_old = "NULL";
                P_Stnd_New = "NULL";
            }
            bool flag = false;
            string  query = "insert into Weight_Param_LOG(P_ID,P_NEW_VALUE,P_OLD_VALUE,P_MAC_ADD,P_L_IP,P_I_IP,P_COM_NAME,P_CPU_NO,P_HD_NO,P_UP_BY,P_UP_DATE, P_APP_BY,P_REMARK,P_Stnd_old,P_Stnd_New)values('" + ConID + "','" + ConValue + "','" + oldvalue + "','" + GWControl.MACAddress + "','" + GWControl.LocalIPAddress + "','" + GWControl.InternetIP + "','" + GWControl.HostName+ "','" + GWControl.CPUID+ "','" + GWControl.HDID + "','" + currentuser + "',getdate(),'" + AppBy + "','" + Remark + "',"+ P_Stnd_old + ","+ P_Stnd_New + ")";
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

        public bool UpdateControl(string CON_ID, string CON_VALUE, string CON_DESC,int flg,string StdVal)
        {
            if (StdVal == "")
            {
                StdVal = "NULL";
            }

            bool flag = false;
            string query = "update  WEIGHT_PARAM set CON_STANDARD="+ StdVal + ",  CON_VALUE='" + CON_VALUE + "', CON_DESC='" + CON_DESC + "',CON_ISACTIVE='"+ flg + "' where CON_ID='" + CON_ID + "'";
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
        

        public bool UpdateControl(string CON_ID, string CON_VALUE)
        {
            bool flag = false;
            string query = "update  WEIGHT_PARAM set  CON_VALUE='" + CON_VALUE + "' where CON_ID='" + CON_ID + "'";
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
            string Query = "Select * from WEIGHT_PARAM where con_id= '" + controlid + "'";
            return oracle.OracleDb.get_DataRow(Query,Constr.constr);
        }
        public string Getconrolid(string conid)
        {
            string Query = "select con_id  from WEIGHT_PARAM where con_id='" + conid + "' ";
            return oracle.OracleDb.get_String(Query,Constr.constr);

        }

        public bool InsertVibLog(string L_CODE1, string L_CODE2, string L_TABLE,string L_Column, string L_OLD_VALUE, string L_NEW_VALUE, string AppBy = "0", string Remark = " ")
        {
            bool flag = false;
            string query = "insert into VIB_LOG(L_CODE1,  L_CODE2,  L_TABLE,L_Column  ,L_OLD_VALUE,  L_NEW_VALUE,  L_MAC_ADD,  L_L_IP,  L_I_IP,  L_COM_NAME,  L_CPU_NO,  L_HD_NO,  L_UP_DATE,  L_UP_BY,  L_APP_BY,  L_REMARK) values('" + L_CODE1 + "','" + L_CODE2 + "','" + L_TABLE + "','" + L_Column + "','" + L_OLD_VALUE + "','" + L_NEW_VALUE + "','" + GWControl.MACAddress + "','" + GWControl.LocalIPAddress + "','" + GWControl.InternetIP + "','" + GWControl.HostName + "','" + GWControl.CPUID + "','" + GWControl.HDID + "',getdate(),'" + Constr.currentuser + "','" + AppBy + "','" + Remark + "')";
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



    }

}
