using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VibrantLib.Classes
{
   public class SurveyAreaReport:comman.Comman
    {
       public DataTable Getsurveyareareport(string SocietyFrom, string SocietyTo, string CentreFrom, string CentreTo)
        {
            Season se = new Season();
            string Hed = se.GetUnitName();
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT *, 'Hed'='" + Hed + "' from View_CentreAndCategoryVarityWiseArea");
            strb.Append(" where c_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and g_cnt_cd between " + CentreFrom + " and " + CentreTo + " ");
            return get_data_set(strb.ToString()).Tables[0];
        }

      
    }
}
