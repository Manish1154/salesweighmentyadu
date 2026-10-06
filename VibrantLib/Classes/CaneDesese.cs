using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
    public class Cane_Disease : Comman
    {
        public Cane_Disease()
        {
            TableName = "Cane_Disease";  
        }

        

        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select cd_Code, cd_Name, cd_HindiName, cd_Description from Cane_Disease where isnull(cd_Code,'') like @code and isnull(cd_Name,'') like @name  and isnull(cd_Description,'') like @discription ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  

        }

        public void start(string code,string name,string hindiname,string Description)
        {           
            data.Clear();  
            data.Add("cd_Code", code, true);  
            data.Add("cd_Name", name);  
            data.Add("cd_HindiName", hindiname);  
            data.Add("cd_Description", Description);
            data.Add("cd_Cr_by", Constr.currentuser);//Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")
            data.Add("cd_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")); 
        }
        public void start(string code, string name, string hindiname, string Description,bool isupdate)
        {
            data.Clear();
            data.Add("cd_Code", code, true);
            data.Add("cd_Name", name);
            data.Add("cd_HindiName", hindiname);
            data.Add("cd_Description", Description);
            data.Add("cd_up_by", Constr.currentuser);
            data.Add("cd_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("cd_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select cd_Code, cd_Name, cd_HindiName, cd_Description from Cane_Disease where cd_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }



        public string getCane_DiseaseName(string code)
        {
            return get_text_data("Select cd_Name from Cane_Disease where cd_Code=@code", Parameter("@code", code));
        }

        public DataTable GetCaneDeseseList()
        {
            return get_data_set("select cd_Code,cd_Name from Cane_Disease").Tables[0];
        }
    }
}
