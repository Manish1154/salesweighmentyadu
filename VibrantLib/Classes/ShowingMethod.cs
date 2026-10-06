using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
    public class ShowingMethod : Comman
    {
        public ShowingMethod()
        {
            TableName = "ShowingMethod";  
        }

        

        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select sm_Code, sm_Name, sm_HindiName, sm_Description from ShowingMethod where isnull(sm_Code,'') like @code and isnull(sm_Name,'') like @name  and isnull(sm_Description,'') like @discription ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  

        }

        public void start(string code,string name,string hindiname,string Description)
        {           
            data.Clear();  
            data.Add("sm_Code", code, true);  
            data.Add("sm_Name", name);  
            data.Add("sm_HindiName", hindiname);  
            data.Add("sm_Description", Description);
            data.Add("sm_Cr_by", Constr.currentuser);
            data.Add("sm_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")); 
        }
        public void start(string code, string name, string hindiname, string Description,bool isupdate)
        {
            data.Clear();
            data.Add("sm_Code", code, true);
            data.Add("sm_Name", name);
            data.Add("sm_HindiName", hindiname);
            data.Add("sm_Description", Description);
            data.Add("sm_up_by", Constr.currentuser);
            data.Add("sm_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("sm_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select sm_Code, sm_Name, sm_HindiName, sm_Description from ShowingMethod where sm_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }



        public string getShowingMethodName(string code)
        {
            return get_text_data("Select sm_Name from ShowingMethod where sm_Code=@code", Parameter("@code", code));
        }

        public DataTable GetShowingMethodList()
        {
            return get_data_set("select sm_Code,sm_Name from ShowingMethod").Tables[0];
        }
    }
}
