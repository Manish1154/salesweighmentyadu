using VibrantLib.Classes.comman;  
using Microsoft.ApplicationBlocks.Data;  
using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  

namespace VibrantLib.Classes
{
   public class MainBank:Comman
    {
       public MainBank()
        {
            TableName = "Main_Bank";  
        }

        

        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select MB_Code, MB_Name, MB_HindiName, MB_Description from Main_Bank where isnull(MB_Code,'') like @code and isnull(MB_Name,'') like @name  and isnull(MB_Description,'') like @discription ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  

        }

        public void start(string code,string name,string hindiname,string Description)
        {           
            data.Clear();  
            data.Add("MB_Code", code, true);  
            data.Add("MB_Name", name);  
            data.Add("MB_HindiName", hindiname);  
            data.Add("MB_Description", Description);
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")); 
        }
        public void start(string code, string name, string hindiname, string Description,bool isupdate)
        {
            data.Clear();
            data.Add("MB_Code", code, true);
            data.Add("MB_Name", name);
            data.Add("MB_HindiName", hindiname);
            data.Add("MB_Description", Description);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("MB_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select MB_Code, MB_Name, MB_HindiName, MB_Description from Main_Bank where MB_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }



        public string getBankName(string code)
        {
            return get_text_data("Select MB_Name from Main_Bank where MB_Code=@code", Parameter("@code", code));
        }
    }
}
