using Microsoft.ApplicationBlocks.Data;  
using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using System.Data.SqlClient;  
using VibrantLib.Classes.comman;  

namespace VibrantLib.Classes
{
   public class SubsidyType:Comman
    {
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select ST_CODE, ST_NAME, ST_LABOUR_RATE, ST_TRANSPORT_RATE from subsidy_type where ST_CODE='" + Id + "'";  
            }
            else
            {
                sql = "Select ST_CODE, ST_NAME, ST_LABOUR_RATE, ST_TRANSPORT_RATE from subsidy_type";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord(string type, string Value)
        {
            string sql = "";  
            if (type == "Code")
            {
                sql = "Select ST_CODE, ST_NAME, ST_LABOUR_RATE, ST_TRANSPORT_RATE from subsidy_type where ST_CODE like'%" + Value.Trim() + "%'";  
            }
            else
            {
                sql = "Select ST_CODE, ST_NAME, ST_LABOUR_RATE, ST_TRANSPORT_RATE from subsidy_type where ST_NAME like'%" + Value.Trim() + "%'";  
            }
            return get_data_set( sql);  


        }
        public void InserData(string ST_CODE,string ST_NAME,string ST_LABOUR_RATE,string ST_TRANSPORT_RATE)
        {
            string sql = "";  
            sql = "Insert into subsidy_type(ST_CODE, ST_NAME, ST_LABOUR_RATE, ST_TRANSPORT_RATE)values('" + ST_CODE + "','" + ST_NAME + "','" + ST_LABOUR_RATE + "','" + ST_TRANSPORT_RATE + "')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string ST_CODE, string ST_NAME, string ST_LABOUR_RATE, string ST_TRANSPORT_RATE)
        {

            string sql = "";  
            sql = "update subsidy_type set ST_NAME='" + ST_NAME + "',ST_LABOUR_RATE='" + ST_LABOUR_RATE + "',ST_TRANSPORT_RATE='" + ST_TRANSPORT_RATE + "' where ST_CODE='" + ST_CODE + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from subsidy_type where ST_CODE='" + Code + "'";  
           execute_non_query( sql);  
        }

        //public string get_subsidy_type_name(string code)
        //{
        //    return get_text_data("select ST_NAME from SUBSIDY_TYPE where ST_CODE=@code", new SqlParameter("code", code));  
        //}
    }
}
