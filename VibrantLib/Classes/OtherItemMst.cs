using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class OtherItemMst : comman.Comman
    {

        /*IT_CODE,
    IT_DESC,
    IT_SUGAR_FLAG,
    IT_INOUT,
    IT_VIBCD*/
        public DataSet Getdata(string Condition)
        {
            if (Condition.Length > 0)
            {
                string Query = "SELECT IT_CODE,IT_DESC,IT_INOUT,IT_LICENSE,CAST(IT_EXCISE AS INT)IT_EXCISE FROM VIB_OTHER_ITEM WHERE (cast(IT_CODE AS VARCHAR(50))+IT_DESC) LIKE '%"+Condition+"%' ORDER BY IT_CODE";
                return oracle.OracleDb.get_Dataset(Query, Constr.constr);
            }
            else
            {
                string Query = "SELECT IT_CODE,IT_DESC,IT_INOUT,IT_LICENSE,CAST(IT_EXCISE AS INT)IT_EXCISE FROM VIB_OTHER_ITEM ORDER BY IT_CODE";
                return oracle.OracleDb.get_Dataset(Query, Constr.constr);
            }
        }
        public DataSet GetdataVendor(string Data,int Type)
        {
            if (Data.Length > 0)
            {
                string CONDITION = "";
                if (Type > 0)
                {
                    CONDITION = " AND VD_TYPE="+ Type;
                }
                string Query = @"select VD_CODE, VD_NAME,case 
when VD_TYPE = 1 then 'TRANSPOTER'
when VD_TYPE = 2 then 'VENDOR'
when VD_TYPE = 3 then 'CUSTOMER'
end Type
from[dbo].[VIB_OTH_VENDOR] where (VD_CODE+VD_NAME) LIKE '%"+Data+"%' "+ CONDITION+" order by VD_CODE";
                return oracle.OracleDb.get_Dataset(Query, Constr.constr);
            }
            else
            {
                string Query = @"select VD_CODE, VD_NAME,case 
when VD_TYPE = 1 then 'TRANSPOTER'
when VD_TYPE = 2 then 'VENDOR'
when VD_TYPE = 3 then 'CUSTOMER'
end Type
from[dbo].[VIB_OTH_VENDOR] order by VD_CODE";
                return oracle.OracleDb.get_Dataset(Query, Constr.constr);


            }
          
        }


        public DataSet Getdatalicense()
        {
            string Query = "SELECT [license_NO], [STARTDT], [ENDDATE] FROM [dbo].[Vib_Oth_License] order by STARTDT";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }
        public bool InsertUser(string IT_CODE, string IT_DESC, string IT_SUGAR_FLAG, string IT_INOUT, string IT_VIBCD,string license,string Excise,string IGP)
        {               
            bool flag = false;           
            string query = "insert into VIB_OTHER_ITEM(IT_CODE,IT_DESC, IT_SUGAR_FLAG,IT_INOUT,IT_license,IT_Excise,IT_ISIGP) values('" + IT_CODE + "','"+ IT_DESC + "','"+ IT_SUGAR_FLAG + "','"+ IT_INOUT + "','" + license + "','" + Excise + "','"+ IGP + "')";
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


        public bool InsertVendor(string VD_CODE,string VD_NAME,string  VD_TYPE)
        {
            bool flag = false;
            string query = "insert into [VIB_OTH_VENDOR](VD_PLANT,VD_CODE, VD_NAME,VD_ADD1,VD_ADD2,VD_ADD3,VD_CITY,VD_SPLDESC,VD_TYPE) values('1','" + VD_CODE + "','" + VD_NAME + "',' ',' ',' ',' ',' ','" + VD_TYPE + "')";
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


        public bool Insertlicense(string license, string dtFrom, string dtTo)
        {
            bool flag = false;
            string query = "insert into Vib_Oth_License(license_NO,STARTDT,ENDDATE) values('"+ license + "','" + dtFrom + "','" + dtTo + "')";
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
        public bool Deletelicense(string license)
        {
            bool flag = false;
            string query = "delete from  Vib_Oth_License where license_NO='" + license + "'";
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
            string query = "delete from VIB_OTHER_ITEM where  IT_CODE='" + USER_LOGIN + "'";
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


        public bool UpdateControl(string IT_CODE, string IT_DESC, string IT_SUGAR_FLAG, string IT_INOUT, string IT_VIBCD,string license,string Excise,string IGP)
        {

            bool flag = false;
            string query = "update  VIB_OTHER_ITEM set IT_DESC='" + IT_DESC + "',IT_SUGAR_FLAG='" + IT_SUGAR_FLAG + "',IT_INOUT='" + IT_INOUT + "',it_ISIGP='"+ IGP + "',IT_license='" + license + "',IT_Excise='"+ Excise + "' where IT_CODE='" + IT_CODE + "'";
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

        public bool UpdateVendor(string VD_CODE, string VD_NAME, string VD_TYPE)
        {

            bool flag = false;
            string query = "update  [VIB_OTH_VENDOR] set VD_NAME='" + VD_NAME + "',VD_TYPE='" + VD_TYPE + "' where [VD_CODE]='" + VD_CODE + "'";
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


        public bool Updatelicense(string license_NO, string STARTDT, string ENDDATE)
        {

            bool flag = false;
            string query = "update  [dbo].[Vib_Oth_License] set STARTDT='" + STARTDT + "',ENDDATE='" + ENDDATE + "' where license_NO='" + license_NO + "'";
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



        public DataRow getDataRow(string IT_CODE)
        {
            string Query = "Select * from VIB_OTHER_ITEM where IT_CODE='" + IT_CODE + "'";
            return oracle.OracleDb.get_DataRow(Query,Constr.constr);
        }
        public DataRow getDataRowvendor(string IT_CODE)
        {
            string Query = "Select * from VIB_OTH_VENDOR where VD_CODE='" + IT_CODE + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }
        public DataRow getDataLicense(string CODE)
        {
            string Query = "Select * from [dbo].[Vib_Oth_License] where license_NO='" + CODE + "'";
            return oracle.OracleDb.get_DataRow(Query, Constr.constr);
        }

        public string Getconrolid(string IT_CODE)
        {
            string Query = "select IT_DESC  from VIB_OTHER_ITEM where IT_CODE='" + IT_CODE + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);

        }
        public string GetconrolidVendor(string IT_CODE)
        {
            string Query = "select VD_NAME  from VIB_OTH_VENDOR where VD_CODE='" + IT_CODE + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);

        }

        public string GetVibName(string IT_CODE)
        {
            string Query = "SELECT IT_NAME FROM VIB_OTH_VIB_CODE where IT_CODE='"+ IT_CODE + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);

        }
    }

}
