using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Activity
{
    public class PlotTransfer : Comman
    {
       
     
        //public DataTable get_single_Data()
        //{
        //    string query = "SELECT   dbo.Gashti.gh_vill, dbo.Gashti.gh_grow, SUM(CASE WHEN vr_Cane_Type = 1 AND PL_PRTFLAG NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS ER,  SUM(CASE WHEN vr_Cane_Type = 1 AND PL_PRTFLAG = 9 THEN GH_AREA ELSE 0 END) AS EA, SUM(CASE WHEN vr_Cane_Type = 1 AND PL_PRTFLAG = 0 THEN GH_AREA ELSE 0 END) AS EP, SUM(CASE WHEN vr_Cane_Type = 2 AND PL_PRTFLAG NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS GR, SUM(CASE WHEN vr_Cane_Type = 2 AND PL_PRTFLAG = 9 THEN GH_AREA ELSE 0 END) AS GA, SUM(CASE WHEN vr_Cane_Type = 2 AND PL_PRTFLAG = 0 THEN GH_AREA ELSE 0 END) AS GP, SUM(CASE WHEN vr_Cane_Type = 3 AND PL_PRTFLAG NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS RR, SUM(CASE WHEN vr_Cane_Type = 3 AND PL_PRTFLAG = 9 THEN GH_AREA ELSE 0 END) AS RA, SUM(CASE WHEN vr_Cane_Type = 3 AND PL_PRTFLAG = 0 THEN GH_AREA ELSE 0 END) AS RP, SUM(dbo.Gashti.gh_area) AS TT FROM         dbo.Gashti INNER JOIN dbo.Variety ON dbo.Gashti.gh_vrcd = dbo.Variety.vr_code where  not exists(Select * from Grower where g_vill=dbo.Gashti.gh_vill and g_code=dbo.Gashti.gh_grow) GROUP BY dbo.Gashti.gh_vill, dbo.Gashti.gh_grow";
        //    return get_data_set(query).Tables[0];
        //}
      

        //public DataSet getPlots(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        //{
        //    string query = "SELECT   dbo.Gashti.gh_vill, dbo.Gashti.gh_grow, SUM(CASE WHEN vr_Cane_Type = 1 AND gh_pl_rt NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS ER,  SUM(CASE WHEN vr_Cane_Type = 1 AND gh_pl_rt = 9 THEN GH_AREA ELSE 0 END) AS EA, SUM(CASE WHEN vr_Cane_Type = 1 AND gh_pl_rt = 0 THEN GH_AREA ELSE 0 END) AS EP, SUM(CASE WHEN vr_Cane_Type = 2 AND gh_pl_rt NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS GR, SUM(CASE WHEN vr_Cane_Type = 2 AND gh_pl_rt = 9 THEN GH_AREA ELSE 0 END) AS GA, SUM(CASE WHEN vr_Cane_Type = 2 AND gh_pl_rt = 0 THEN GH_AREA ELSE 0 END) AS GP, SUM(CASE WHEN vr_Cane_Type = 3 AND gh_pl_rt NOT IN (0, 9) THEN GH_AREA ELSE 0 END) AS RR, SUM(CASE WHEN vr_Cane_Type = 3 AND gh_pl_rt = 9 THEN GH_AREA ELSE 0 END) AS RA, SUM(CASE WHEN vr_Cane_Type = 3 AND gh_pl_rt = 0 THEN GH_AREA ELSE 0 END) AS RP, SUM(dbo.Gashti.gh_area) AS TT FROM         dbo.Gashti INNER JOIN dbo.Variety ON dbo.Gashti.gh_vrcd = dbo.Variety.vr_code     where dbo.Gashti.gh_grow BETWEEN @grower1 AND @grower2  AND    gh_vill BETWEEN @vill1 AND @vill2  AND    gh_vill IN                  (SELECT v_code FROM Village WHERE   v_soc_cd between @soc1 and @soc2                  and                  V_DivisionCode between @div1 and @div2                   and                  v_cnt_cd between @cen1 and @cen2                  and   v_circle between @circle1 and @circle2  and   V_Zone between @Zone1 and @Zone2 )  GROUP BY dbo.Gashti.gh_vill, dbo.Gashti.gh_grow ";
        //    return get_data_set(query,                
        //        Parameter("@soc1", g_soccodeFrom),
        //        Parameter("@soc2", g_soccodeTo),
        //        Parameter("@cen1", centerfrom),
        //        Parameter("@cen2", centerTo),
        //        Parameter("@vill1", vill1),
        //        Parameter("@vill2", Vill2),
        //        Parameter("@grower1", grower1),
        //        Parameter("@grower2", grower2),
        //        Parameter("@circle1", circle1),
        //        Parameter("@circle2", circle2),
        //        Parameter("@div1", div1),
        //        Parameter("@div2", div2),
        //        Parameter("@Zone1", Zone1),
        //        Parameter("@Zone2", Zone2)                
        //        );
        //}

        //public void UpdateArea(DataTable dtTemp, string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, out string Status)
        //{
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    //{
        //    //    //connection.Open();
        //    //    // SqlCommand // cmd = new SqlCommand();
        //    //    // cmd.Connection = connection;
        //    //    //cmd.CommandType = CommandType.StoredProcedure;
        //    //    query = "UpdateArea";
                
        //    //    cmd.CommandTimeout = 10000;
        //    //    cmd.ExecuteNonQuery();
        //    //    Status = outCount.Value.ToString();

        //    //}
        //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //    SqlParameter[] parameters = new SqlParameter[16];
        //    parameters[0]=Parameter("@TempData", dtTemp);
        //    parameters[1]=Parameter("@g_soccodeFrom", g_soccodeFrom);
        //    parameters[2]=Parameter("@g_soccodeTo", g_soccodeTo);
        //    parameters[3]=Parameter("@centerfrom", centerfrom);
        //    parameters[4]=Parameter("@centerTo", centerTo);
        //    parameters[5]=Parameter("@vill1", vill1);
        //    parameters[6]=Parameter("@Vill2", Vill2);
        //    parameters[7]=Parameter("@grower1", grower1);
        //    parameters[8]=Parameter("@grower2", grower2);
        //    parameters[9]=Parameter("@circle1", circle1);
        //    parameters[10]=Parameter("@circle2", circle2);
        //    parameters[11]=Parameter("@div1", div1);
        //    parameters[12]=Parameter("@div2", div2);
        //    parameters[13]=Parameter("@Zone1", Zone1);
        //    parameters[14]=Parameter("@Zone2", Zone2);
        //    parameters[15]=(outCount);
        //    int rstatus = 0;
        //    execute_Procedure("UpdateArea", parameters);
        //    Status = outCount.Value.ToString();
        //}
        
    }
}
