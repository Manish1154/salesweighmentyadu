using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
  public  class VillageWiseArea:comman.Comman
    {
      public DataSet getVillWiseData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2,string PLA,string RAT,string AUT)
      {
          string query = "with data(gh_vill,Ratoon,Autom,Plant,TotalCane)as ( SELECT   dbo.Gashti.gh_vill,  SUM(CASE WHEN  gh_pl_rt in ("+RAT+") THEN GH_AREA ELSE 0 END) AS Ratoon,  SUM(CASE WHEN  gh_pl_rt ="+AUT+" THEN GH_AREA ELSE 0 END) AS Autom,  SUM(CASE WHEN  gh_pl_rt ="+PLA+" THEN GH_AREA ELSE 0 END) AS Plant,  SUM(dbo.Gashti.gh_area) AS TotalCane FROM          dbo.Gashti  INNER JOIN dbo.Variety ON dbo.Gashti.gh_vrcd = dbo.Variety.vr_code   Inner join village v on Gashti.gh_vill=v.v_code  where    gh_vill BETWEEN @vill1 AND @vill2  AND    gh_vill  IN (SELECT v_code FROM Village WHERE   v_soc_cd between @soc1 and @soc2                  and                  V_DivisionCode between @div1 and @div2                   and                  v_cnt_cd between @cen1 and @cen2                  and   v_circle between @circle1 and @circle2  and   V_Zone between @Zone1 and @Zone2 )  GROUP BY dbo.Gashti.gh_vill       ) Select gh_vill,v_name,Ratoon,Autom,Plant,TotalCane from data d inner join Village v on d.gh_vill=v.v_code";          
          return get_data_set(query,
              Parameter("@soc1", g_soccodeFrom),
              Parameter("@soc2", g_soccodeTo),
              Parameter("@cen1", centerfrom),
              Parameter("@cen2", centerTo),
              Parameter("@vill1", vill1),
              Parameter("@vill2", Vill2),              
              Parameter("@circle1", circle1),
              Parameter("@circle2", circle2),
              Parameter("@div1", div1),
              Parameter("@div2", div2),
              Parameter("@Zone1", Zone1),
              Parameter("@Zone2", Zone2)
              );
      }
    }
}
