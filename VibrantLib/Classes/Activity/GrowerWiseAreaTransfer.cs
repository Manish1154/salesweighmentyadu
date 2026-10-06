using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class GrowerWiseAreaTransfer : comman.Comman
    {

        public string getVillageName(string code)
        {
            return get_text_data("Select V_Name from Village where V_Code=@code",Parameter("@code",code));
        }



        public System.Data.DataRow getGrowerData(string vill, string code)
        {
            return get_data_row("select g_name,g_father,g_er,g_ea,g_ep,g_gr,g_ga,g_gp,g_rr,g_ra,g_rp,g_tt from grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", code));
        }

        public bool updateInGashti(string vill, string grow, string TVill, string TGrow)
        {
            bool IsUpdateGashti = false;
            bool IsUpdateGrowerOld=false;
            bool IsUpdateGrowerNew = false;
            IsUpdateGashti = execute_non_query("update Gashti set gh_vill=@Tvill,gh_grow=@Tgrow where gh_vill=@Gvill,gh_grow=@Ggrow", Parameter("@Tvill", TVill), Parameter("@Tgrow", TGrow), Parameter("@Gvill", vill), Parameter("@Ggrow", grow));
            if (IsUpdateGashti)
            {
                IsUpdateGrowerOld = execute_non_query("update grower set g_er=0,g_ea=0,g_ep=0,g_gr=0,g_ga=0,g_gp=0,g_rr=0,g_ra=0,g_rp=0,g_TT=0,g_up_by="+Constr.currentuser+",g_up_Date=GETDATE() where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", grow));
               decimal g_er=0,g_ea=0,g_ep=0,g_gr=0,g_ga=0,g_gp=0,g_rr=0,g_ra=0,g_rp=0,g_TT=0;
               DataRow dr = get_data_row("SELECT   dbo.Gashti.gh_vill, dbo.Gashti.gh_grow, SUM(CASE WHEN vr_Cane_Type = 1 AND gh_pl_rt NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS ER,  SUM(CASE WHEN vr_Cane_Type = 1 AND gh_pl_rt = 9 THEN GH_AREA ELSE 0 END) AS EA, SUM(CASE WHEN vr_Cane_Type = 1 AND gh_pl_rt = 0 THEN GH_AREA ELSE 0 END) AS EP, SUM(CASE WHEN vr_Cane_Type = 2 AND gh_pl_rt NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS GR, SUM(CASE WHEN vr_Cane_Type = 2 AND gh_pl_rt = 9 THEN GH_AREA ELSE 0 END) AS GA, SUM(CASE WHEN vr_Cane_Type = 2 AND gh_pl_rt = 0 THEN GH_AREA ELSE 0 END) AS GP, SUM(CASE WHEN vr_Cane_Type = 3 AND gh_pl_rt NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS RR, SUM(CASE WHEN vr_Cane_Type = 3 AND gh_pl_rt = 9 THEN GH_AREA ELSE 0 END) AS RA, SUM(CASE WHEN vr_Cane_Type = 3 AND gh_pl_rt = 0 THEN GH_AREA ELSE 0 END) AS RP, SUM(dbo.Gashti.gh_area) AS TT FROM         dbo.Gashti INNER JOIN dbo.Variety ON dbo.Gashti.gh_vrcd = dbo.Variety.vr_code where gh_vill=@vill and gh_grow=@grow GROUP BY dbo.Gashti.gh_vill, dbo.Gashti.gh_grow", Parameter("@vill", TVill), Parameter("@grow", TGrow));
               if (dr != null)
               {                    
                   decimal.TryParse(dr["ER"].ToString(),out g_er);
                   decimal.TryParse(dr["EA"].ToString(), out g_ea);
                   decimal.TryParse(dr["EP"].ToString(), out g_ep);
                   decimal.TryParse(dr["GR"].ToString(), out g_gr);
                   decimal.TryParse(dr["GA"].ToString(), out g_ga);
                   decimal.TryParse(dr["GP"].ToString(), out g_gp);
                   decimal.TryParse(dr["RR"].ToString(), out g_rr);
                   decimal.TryParse(dr["RA"].ToString(), out g_ra);
                   decimal.TryParse(dr["RP"].ToString(), out g_rp);                   
               }
               IsUpdateGrowerNew = execute_non_query("update grower set g_er=" + g_er + ",g_ea=" + g_ea + ",g_ep=" + g_ep + ",g_gr=" + g_gr + ",g_ga=" + g_ga + ",g_gp=" + g_gp + ",g_rr=" + g_rr + ",g_ra=" + g_ra + ",g_rp=" + g_rp + ",g_TT=" + g_TT + " ,g_up_by=" + Constr.currentuser + ",g_up_Date=GETDATE() where g_vill=@vill and g_code=@code", Parameter("@vill", TVill), Parameter("@code", TGrow));
            }
            bool IsOprationcmplt = false;
            if (IsUpdateGashti && IsUpdateGrowerOld && IsUpdateGrowerNew)
            {
                IsOprationcmplt = true;
            }
            return IsOprationcmplt;
        }
    }
}
