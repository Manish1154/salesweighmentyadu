using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VibrantLib.Classes.Report
{
    public class SocietyWiseIndentReports : comman.Comman
    {
        public DataTable GetSocietyIndentData(string SocietyFrom, string SocietyTo, string CentreFrom, string CentreTo)
        {
            Season se = new Season();
            string Hed = se.GetUnitName();
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT v_name,I_VILL,g_code,g_name,g_father,g_soc_cd,SO_NAME,g_cnt_cd,c_name,'Hed'='" + Hed + "' from View_SocietyIndentReports");
            strb.Append(" where g_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and g_cnt_cd between " + CentreFrom + " and " + CentreTo + " ");
            return get_data_set(strb.ToString()).Tables[0];
        }
    }
}
