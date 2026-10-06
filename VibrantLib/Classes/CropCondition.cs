using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Classes.oracle;

namespace VibrantLib.Classes
{
    public class CropCondition : Comman
    {
        public CropCondition()
        {
            TableName = "Crop_Condition";  
        }

       
        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select cc_Code, cc_Name, cc_HindiName, cc_Description from Crop_Condition where isnull(cc_Code,'') like @code and isnull(cc_Name,'') like @name  and isnull(cc_Description,'') like @discription ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  

        }

        public void start(string code,string name,string hindiname,string Description)
        {           
            data.Clear();  
            data.Add("cc_Code", code, true);  
            data.Add("cc_Name", name);  
            data.Add("cc_HindiName", hindiname);  
            data.Add("cc_Description", Description);
            data.Add("cc_Cr_by", Constr.currentuser);
            data.Add("cc_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")); 
        }
        public void start(string code, string name, string hindiname, string Description,bool isupdate)
        {
            data.Clear();
            data.Add("cc_Code", code, true);
            data.Add("cc_Name", name);
            data.Add("cc_HindiName", hindiname);
            data.Add("cc_Description", Description);
            data.Add("cc_up_by", Constr.currentuser);
            data.Add("cc_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("cc_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select cc_Code, cc_Name, cc_HindiName, cc_Description from Crop_Condition where cc_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

        public DataSet getcropNames()
        {
            string Query = "select CODE cc_code,Name cc_Name from CropCondition ORDER BY CODE";
            return OracleDb.get_Dataset(Query, Constr.constr);
        }

        public DataSet getTractorMake()
        {
            string Query = "select TM_CODE,TM_NAME from TRACTOR_MAKE";
            return OracleDb.get_Dataset(Query, Constr.constr);
        }

        public DataSet getModeForChange(string Mode)
        {
            string Query = "select md_code,md_name from Vib_modemapping join vib_modes on mdmapcode = md_code where mdcode = '"+ Mode + "'";
            return OracleDb.get_Dataset(Query, Constr.constr);
        }


        public string getCropConditionName(string code)
        {
            return get_text_data("Select cc_Name from Crop_Condition where cc_Code=@code", Parameter("@code", code));
        }

        public DataTable GetCropConditionList()
        {
            return get_data_set("select cc_Code,cc_Name from Crop_Condition").Tables[0];
        }
    }
}
