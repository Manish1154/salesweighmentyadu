using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Activity
{
   public class SurveyorVillage : Comman
    {
        public string GetUserName(string ID)
        {
            return get_text_data("Select u_name from Users join Officer_Category on Users.u_CategoryCode=Officer_Category.OC_ID and Officer_Category.OC_Name='Surveyor' and u_code=@code", Parameter("@code", ID));
        }
        public DataSet AllVillage()
        {
            string query = "Select v_code,v_name from Village order by 2 ";
            return get_data_set(query);
        }
        public DataTable getSurveyorVillage(string Code)
        {
            string query = "Select sv_vill from SurveyorVillage where sv_Surveyor=@code";
            return get_data_set(query,Parameter("@code",Code)).Tables[0];
        }
    }
}
