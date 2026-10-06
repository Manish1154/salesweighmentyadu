using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VibrantLib.Classes.Report
{
    public class GrowerAmountEnquirycl : comman.Comman
    {
        public System.Data.DataTable GetcwiData(string societyfrom, string societyto, string centrefrom, string centreto)
        {
            Season se = new Season();
            string Hed = se.GetUnitName();
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT v_soc_cd,v_cnt_cd,v_code,v_name,P_DED_AMT,g_name,c_name,M_AMOUNT,'Hed'='" + Hed + "'  from View_GrowerAmountEnquiry ");
            strb.Append(" where v_soc_cd between " + societyfrom + " and " + societyto + " and v_cnt_cd between " + centrefrom + " and " + centreto + "");
            return get_data_set(strb.ToString()).Tables[0];

        }
    }
}
