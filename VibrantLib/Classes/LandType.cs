using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
    public class LandType : Comman
    {
        public LandType()
        {
            TableName = "LandType";  
        }

        

        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select lt_Code, lt_Name, lt_HindiName, lt_Description from LandType where isnull(lt_Code,'') like @code and isnull(lt_Name,'') like @name  and isnull(lt_Description,'') like @discription ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  

        }

        public void start(string code,string name,string hindiname,string Description)
        {           
            data.Clear();  
            data.Add("lt_Code", code, true);  
            data.Add("lt_Name", name);  
            data.Add("lt_HindiName", hindiname);  
            data.Add("lt_Description", Description);
            data.Add("lt_Cr_by", Constr.currentuser);
            data.Add("lt_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")); 
        }
        public void start(string code, string name, string hindiname, string Description,bool isupdate)
        {
            data.Clear();
            data.Add("lt_Code", code, true);
            data.Add("lt_Name", name);
            data.Add("lt_HindiName", hindiname);
            data.Add("lt_Description", Description);
            data.Add("lt_up_by", Constr.currentuser);
            data.Add("lt_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("lt_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select lt_Code, lt_Name, lt_HindiName, lt_Description from LandType where lt_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }



        public string getLandTypeName(string code)
        {
            return get_text_data("Select lt_Name from LandType where lt_Code=@code", Parameter("@code", code));
        }

        public DataTable GetLandTypeList()
        {
            return get_data_set("select lt_Code,lt_Name from LandType").Tables[0];
        }
    }
}
