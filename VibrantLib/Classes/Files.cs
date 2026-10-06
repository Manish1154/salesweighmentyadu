using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
   public class Files:Comman
    {
        public Files()
        {
            TableName = "files";  
        }

        

        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select F_FILENO, F_FILENAME, F_HINDINAME, F_DISCRIPTION from files where isnull(F_FILENO,'') like @code and isnull(F_FILENAME,'') like @name  and isnull(F_DISCRIPTION,'') like @discription ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  

        }
        
        public void start(string code,string name,string hindiname,string Description)
        {
           
            data.Clear();
            data.Add("F_FILENO", code, true);
            data.Add("F_FILENAME", name);
            data.Add("F_HINDINAME", hindiname);
            data.Add("F_DISCRIPTION", Description);
            data.Add("f_Cr_by", Constr.currentuser);
            data.Add("f_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));   

            
        }
        public void start(string code, string name, string hindiname, string Description,bool isupdate)
        {

            data.Clear();
            data.Add("F_FILENO", code, true);
            data.Add("F_FILENAME", name);
            data.Add("F_HINDINAME", hindiname);
            data.Add("F_DISCRIPTION", Description);
            data.Add("f_up_by", Constr.currentuser);
            data.Add("f_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));  
        }
        public void start(string code)
        {
            data.Clear();
            data.Add("F_FILENO", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select F_FILENO, F_FILENAME, F_HINDINAME, F_DISCRIPTION  from files where F_FILENO=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }



        public string getFileName(string code)
        {
            return get_text_data("Select F_FILENAME from files where F_FILENO=@code",Parameter("@code",code));
        }
    }
}
