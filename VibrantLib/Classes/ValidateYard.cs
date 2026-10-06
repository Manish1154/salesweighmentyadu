using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class ValidateYard
    {

        public ValidateYard()
        {            
        }
        public DataSet Getdata()
        {   
            string Query = "SELECT K_ID,K_KANTA_NAME,VY_MODE_GROUP,(CASE  WHEN VY_MODE_GROUP=1 THEN 'CART'   WHEN VY_MODE_GROUP=2 THEN 'TROLLEY'  WHEN VY_MODE_GROUP=3 THEN 'TRACTOR CART' END)  GROUP_NAME,VY_MAX_COUNT as \"MAX LIMIT\" FROM VALIDATE_INYARD JOIN KANTA ON K_ID = VY_WB_NO   ORDER BY K_ID,VY_MODE_GROUP";
            return oracle.OracleDb.get_Dataset(Query,Constr.constr);
        }
        public bool InsertData(string VMW_WB_NO, string VMW_MODE_Group,string MaxCount)
        {
            bool flag = false;
            string query = "insert into VALIDATE_INYARD(VY_WB_NO,VY_MODE_GROUP,VY_MAX_COUNT) values('" + VMW_WB_NO + "', '"+ VMW_MODE_Group + "','"+ MaxCount+ "')";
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

        public bool UpdateData(string VMW_WB_NO, string VMW_MODE_Group, string MaxCount)
        {
            bool flag = false;
            string query = "update VALIDATE_INYARD set VY_MAX_COUNT='"+ MaxCount + "' where VY_WB_NO='" + VMW_WB_NO + "' and VY_MODE_GROUP='" + VMW_MODE_Group + "'";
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



        public DataSet getModesGroup()
        {
            string Query = @"   Select 1 GRP_CODE,'1'+'-'+'CART' as GRP_NAME  UNION ALL
  Select 2 GRP_CODE,'2' + '-' + 'TROLLEY' as GRP_NAME  UNION ALL
  Select 3 GRP_CODE,'3' + '-' + 'TRACTOR CART' as GRP_NAME 
      ORDER BY GRP_CODE";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }


        public string GetConterCount(string Counter,string Mode)
        {
            string Query = "select count(*)  from VALIDATE_INYARD where VY_WB_NO='" + Counter + "' and VY_MODE_GROUP='" + Mode + "' ";
            return oracle.OracleDb.get_String(Query,Constr.constr);

        }

        public string GetCounterName(string Kid)
        {
            string Query = "select k_kanta_name  from Kanta where k_id='" + Kid + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public bool DeleteData(string Counter, string ModeGroup)
        {
            string query = "Delete from VALIDATE_INYARD where VY_WB_NO='" + Counter+ "' and VY_MODE_GROUP='" + ModeGroup + "'";
            int nore = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (nore > 0)
                return true;
            else
                return false;
        }
    }

}
