using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
    public class rpCentreWiseBondingReportcl: comman.Comman
    {
        public System.Data.DataTable GetcwiData(string centrefrom, string centreto)
        {
            Season se = new Season();
            string Hed = se.GetUnitName();
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT g_cnt_cd,c_name,CaneType,Category,Name,At_Name,Yield,Bond,g_bquota,'Hed'='" + Hed + "'  from View_CentreWiseBondReport ");
            strb.Append(" where  g_cnt_cd between " + centrefrom + " and " + centreto + "");
            return get_data_set(strb.ToString()).Tables[0];

        }

    }
}
