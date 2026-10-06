using Microsoft.ApplicationBlocks.Data;  
using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes
{
   public class TransRate:comman.Comman
    {
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
           sql = "Select TS_CODE, TS_MAX_VALUE, TS_RATE from trans_rate where TS_CODE='" + Id + "'";  
          
            return get_data_set( sql);  


        }
       public void start(string code)
        {
            data.Clear();  
            data.Add("TS_CODE", code, true);  
        }
        public DataSet SearchRecord(string type, string Value)
        {
            string sql = "";  
            if (type == "Code")
            {
                sql = "Select TS_CODE, TS_MAX_VALUE, TS_RATE from trans_rate where isnull(TS_CODE,'') like'" + Value.Trim() + "%'";  
            }
            else
            {
                sql = "Select TS_CODE, TS_MAX_VALUE, TS_RATE from trans_rate where isnull(TS_MAX_VALUE,'') like'" + Value + "%'";  
            }
            return get_data_set( sql);  


        }
        public void InserData(string TS_CODE,string TS_MAX_VALUE,string TS_RATE)
        {
            string sql = "";  
            sql = "Insert into trans_rate(TS_CODE, TS_MAX_VALUE, TS_RATE)values('" + TS_CODE + "','" + TS_MAX_VALUE + "','" + TS_RATE + "')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string TS_CODE, string TS_MAX_VALUE, string TS_RATE)
        {

            string sql = "";  
            sql = "update trans_rate set TS_MAX_VALUE='" + TS_MAX_VALUE + "',TS_RATE='" + TS_RATE + "' where TS_CODE='" + TS_CODE + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from trans_rate where TS_CODE='" + Code + "'";  
           execute_non_query( sql);  
        }
        public DataSet selectAll(string id)
        {
            string query = "select * from trans_rate where TS_CODE='" + id + "'";  
            return get_data_set( query);  
        }

    }
}
