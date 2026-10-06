using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  

namespace VibrantLib.Classes
{
   public class Tehsil:comman.Comman
    {
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select TH_code, TH_name, Th_District from Tehsil where TH_code='" + Id + "'";  
            }
            else
            {
                sql = "Select TH_code, TH_name, Th_District from Tehsil";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord(string type, string Value)
        {
            string sql = "";  
            if (type == "Code")
            {
                sql = "Select TH_code, TH_name, Th_District from Tehsil where isnull(TH_code,'') like'" + Value.Trim() + "%'";  
            }
            else
            {
                sql = "Select TH_code, TH_name, Th_District from Tehsil where isnull(TH_name,'') like'" + Value.Trim() + "%'";  
            }
            return get_data_set( sql);  


        }
        public void InserData(string Code, string Name, string so_locn)
        {
            string sql = "";  
            sql = "Insert into Tehsil(TH_code, TH_name, Th_District)values('" + Code + "','" + Name + "','" + so_locn + "')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string Code, string Name, string so_locn)
        {

            string sql = "";  
            sql = "update Tehsil set TH_name='" + Name + "',Th_District='" + so_locn + "' where TH_code='" + Code + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from Tehsil where TH_code='" + Code + "'";  
           execute_non_query( sql);  
        }

        public string GetTehsilName(string tehsilcode)
        {
            try
            {
                return get_text_data("select th_name from tehsil where th_code=@code", Parameter("code", tehsilcode));
            }
            catch (Exception ex)
            {
                return "";
            }
        }
    }
}
