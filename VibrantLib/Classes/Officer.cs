using Microsoft.ApplicationBlocks.Data;  
using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes
{
   public class Officer:comman.Comman
    {
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select O_CODE, O_NAME, O_ZONE from OFFICER where O_CODE='" + Id + "'";  
            }
            else
            {
                sql = "Select O_CODE, O_NAME, O_ZONE from OFFICER";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord( string code ,string Name)
        {
            string sql = "";  
            sql = "Select O_CODE, O_NAME, O_ZONE from OFFICER where O_CODE like'" + code.Trim() + "%' and O_NAME like'" + Name.Trim() + "%'";  
            return get_data_set( sql);  


        }
        public void InserData(string O_CODE, string O_NAME, string O_ZONE)
        {
            //O_CODE, O_NAME, O_ZONE
            string sql = "";  
            sql = "Insert into OFFICER(O_CODE, O_NAME, O_ZONE)values('" + O_CODE + "','" + O_NAME + "','" + O_ZONE + "')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string O_CODE, string O_NAME, string O_ZONE)
        {

            string sql = "";  
            sql = "update OFFICER set O_NAME='" + O_NAME + "',O_ZONE='" + O_ZONE + "' where O_CODE='" + O_CODE + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from OFFICER where O_CODE='" + Code + "'";  
           execute_non_query( sql);  
        }

        public string get_Officer_Name(string O_CODE)
        {
            return ""; //get_text_data("select O_NAME from OFFICER  where O_CODE=@O_CODE", new SqlParameter("O_CODE", O_CODE));  
        }
    }
}
