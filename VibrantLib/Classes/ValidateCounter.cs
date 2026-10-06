using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class ValidateCounter : comman.Comman
    {

        public ValidateCounter()
        {            
        }
        public DataSet Getdata()
        {   
            string Query = "select k_id,k_kanta_name,md_code,md_name from VALIDATE_MODE_WB join kanta on k_id = VMW_WB_NO join vib_modes on md_code = VMW_MODE order by k_id,md_code";
            return oracle.OracleDb.get_Dataset(Query,Constr.constr);
        }

        public bool InsertData(string VMW_WB_NO, string VMW_MODE)
        {
            bool flag = false;
            string query = "insert into VALIDATE_MODE_WB(VMW_WB_NO,VMW_MODE) values('" + VMW_WB_NO + "', '"+ VMW_MODE+ "')";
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

        public DataSet getModes()
        {
            string Query = "Select MD_CODE,cast(MD_CODE as varchar(5))+'-'+MD_NAME as MD_NAME from VIB_MODES order by MD_CODE  ";
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }

       
        public string GetConterCount(string Counter,string Mode)
        {
            string Query = "select count(*)  from VALIDATE_MODE_WB where VMW_WB_NO='" + Counter + "' and VMW_MODE='" + Mode + "' ";
            return oracle.OracleDb.get_String(Query,Constr.constr);

        }

        public string GetCounterName(string Kid)
        {
            string Query = "select k_kanta_name  from Kanta where k_id='" + Kid + "' ";
            return oracle.OracleDb.get_String(Query, Constr.constr);
        }

        public bool DeleteData(string Counter, string Mode)
        {
            string query = "Delete from VALIDATE_MODE_WB where VMW_WB_NO='"+Counter+"' and VMW_MODE='"+Mode+"'";
            int nore = oracle.OracleDb.ExecuteNonQuery(query, Constr.constr);
            if (nore > 0)
                return true;
            else
                return false;
        }
    }

}
