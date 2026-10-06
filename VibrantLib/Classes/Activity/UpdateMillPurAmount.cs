using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
   public class UpdateMillPurAmount:comman.Comman
    {

        public System.Data.DataTable getSeasonData()
        {
            return get_data_set("Select * from Season").Tables[0];
        }

        //public bool UpdateAmount(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, DateTime dtfrom, DateTime dtTo)
        //{
        //    string Gate = get_text_data("select top 1 S_SGT_Cd from Season");
        //    string Dtfrom = ((dtfrom.Day.ToString().Trim().Length == 1 ? "0" + dtfrom.Day.ToString() : dtfrom.Day.ToString()) + "/" + (dtfrom.Month.ToString().Trim().Length == 1 ? "0" + dtfrom.Month.ToString() : dtfrom.Month.ToString()) + "/" + dtfrom.Year.ToString());
        //    string Dtto = ((dtTo.Day.ToString().Trim().Length == 1 ? "0" + dtTo.Day.ToString() : dtTo.Day.ToString()) + "/" + (dtTo.Month.ToString().Trim().Length == 1 ? "0" + dtTo.Month.ToString() : dtTo.Month.ToString()) + "/" + dtTo.Year.ToString());
        //    string Query = "update MILL_PUR set M_SMP_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMEarlySMPRate,0) from Season),M_ADDI_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMEarlyAddRate,0) from Season), M_AMOUNT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMEarlyTotalRate,0) from Season) where M_CENTRE<>"+Gate+" and M_CATEG=1 and CONVERT(varchar,M_DATE,103) between '" + Dtfrom + "' and '" + Dtto + "' and M_GROW BETWEEN @grower1 AND @grower2       AND  M_VILL BETWEEN @vill1 AND @vill2    AND  M_VILL IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ); update MILL_PUR set M_SMP_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMGenSMPRate,0) from Season),M_ADDI_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMGenAddRate,0) from Season),M_AMOUNT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMGenTotRate,0) from Season) where M_CENTRE<>"+Gate+" and M_CATEG=2 and CONVERT(varchar,M_DATE,103) between '" + Dtfrom + "' and '" + Dtto + "' and M_GROW BETWEEN @grower1 AND @grower2       AND  M_VILL BETWEEN @vill1 AND @vill2    AND  M_VILL IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ); update MILL_PUR set M_SMP_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMRejSMPRate,0) from Season), M_ADDI_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMRejAddRate,0) from Season),M_AMOUNT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMRejTotRate,0) from Season) where M_CENTRE<>"+Gate+" and M_CATEG=3 and CONVERT(varchar,M_DATE,103) between '" + Dtfrom + "' and '" + Dtto + "' and M_GROW BETWEEN @grower1 AND @grower2       AND  M_VILL BETWEEN @vill1 AND @vill2    AND  M_VILL IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ); update MILL_PUR set M_SMP_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_GMEarlySMPRate,0) from Season),M_ADDI_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_GMEarlyAddRate,0) from Season),M_AMOUNT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_GMEarlyTotRate,0) from Season) where M_CENTRE="+Gate+" and M_CATEG=1 and CONVERT(varchar,M_DATE,103) between '" + Dtfrom + "' and '" + Dtto + "' and M_GROW BETWEEN @grower1 AND @grower2       AND  M_VILL BETWEEN @vill1 AND @vill2    AND  M_VILL IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ); update MILL_PUR set M_SMP_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_GMGenSMPRate,0) from Season), M_ADDI_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_GMGenAddRate,0) from Season), M_AMOUNT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_GMGenTotRate,0) from Season) where M_CENTRE="+Gate+" and M_CATEG=2 and CONVERT(varchar,M_DATE,103) between '" + Dtfrom + "' and '" + Dtto + "' and M_GROW BETWEEN @grower1 AND @grower2       AND  M_VILL BETWEEN @vill1 AND @vill2    AND  M_VILL IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ); update MILL_PUR set M_SMP_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMRejSMPRate,0) from Season), M_ADDI_AMT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMRejAddRate,0) from Season), M_AMOUNT=(M_GROSS-M_TARE-M_JOONA)*(Select top 1 isnull(S_CMRejTotRate,0) from Season) where M_CENTRE="+Gate+" and M_CATEG=3 and CONVERT(varchar,M_DATE,103) between '" + Dtfrom + "' and '" + Dtto + "' and M_GROW BETWEEN @grower1 AND @grower2       AND  M_VILL BETWEEN @vill1 AND @vill2    AND  M_VILL IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ); ";            
        //    bool opration = false;
        //    // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        //connection.Open();
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {                  
        //            // SqlCommand // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            // cmd.Transaction = sqlTran;
        //            string query = Query;                    
        //            execute_non_query(sqlTran,query,
        //            Parameter("@soc1", g_soccodeFrom),
        //            Parameter("@soc2", g_soccodeTo),
        //            Parameter("@cen1", centerfrom),
        //            Parameter("@cen2", centerTo),
        //            Parameter("@vill1", vill1),
        //            Parameter("@vill2", Vill2),
        //            Parameter("@grower1", grower1),
        //            Parameter("@grower2", grower2),
        //            Parameter("@circle1", circle1),
        //            Parameter("@circle2", circle2),
        //            Parameter("@div1", div1),
        //            Parameter("@div2", div2),
        //            Parameter("@Zone1", Zone1),
        //            Parameter("@Zone2", Zone2));                                        
                                       
        //            sqlTran.Commit();
        //            opration = true;
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //    }



        //    return opration;
        //    return false;  
        //}
    }
}
