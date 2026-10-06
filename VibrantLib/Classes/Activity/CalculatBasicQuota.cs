using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VibrantLib.Classes.Activity
{
    public class CalculatBasicQuota : comman.Comman
    {
        //public CalculatBasicQuota()
        //{

        //}
        //public void Start(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, out string count)
        //{
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    //{
        //    //    //connection.Open();
        //    //    // SqlCommand // cmd = new SqlCommand();
        //    //    // cmd.Connection = connection;
        //    //    //cmd.CommandType = CommandType.StoredProcedure;
        //    //    query = "SaveBasicQuota";
        //    //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //    //    cmd.CommandTimeout = 1000;
        //    //    Parameter("@soc1", g_soccodeFrom);
        //    //    Parameter("@soc2", g_soccodeTo);
        //    //    Parameter("@cen1", centerfrom);
        //    //    Parameter("@cen2", centerTo);
        //    //    Parameter("@vill1", vill1);
        //    //    Parameter("@vill2", Vill2);
        //    //    Parameter("@grower1", grower1);
        //    //    Parameter("@grower2", grower2);
        //    //    Parameter("@circle1", circle1);
        //    //    Parameter("@circle2", circle2);
        //    //    Parameter("@div1", div1);
        //    //    Parameter("@div2", div2);
        //    //    Parameter("@Zone1", Zone1);
        //    //    Parameter("@Zone2", Zone2);
        //    //    cmd.Parameters.Add(outCount);
        //    //    cmd.ExecuteScalar();
        //    //    count = outCount.Value.ToString();
        //    //    //connection.Close();
        //    //}

        //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //    execute_Procedure("SaveBasicQuota",

        //    Parameter("@soc1", g_soccodeFrom),
        //    Parameter("@soc2", g_soccodeTo),
        //    Parameter("@cen1", centerfrom),
        //    Parameter("@cen2", centerTo),
        //    Parameter("@vill1", vill1),
        //    Parameter("@vill2", Vill2),
        //    Parameter("@grower1", grower1),
        //    Parameter("@grower2", grower2),
        //    Parameter("@circle1", circle1),
        //    Parameter("@circle2", circle2),
        //    Parameter("@div1", div1),
        //    Parameter("@div2", div2),
        //    Parameter("@Zone1", Zone1),
        //    Parameter("@Zone2", Zone2),
        //    outCount);
        //    count = outCount.Value.ToString();
        //}

        //public DataSet getGrower(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, int Year)
        //{
        //    string Q = "Select g_code,g_vill,g_MemberShipYr,dbo.getBondArea(g_tt,g_cul_area,g_joint,g_code,g_vill) g_FinalArea  from Grower where   g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2    AND  g_vill IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      )";
        //    return get_data_set(Q,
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
        //public DataSet getGrower(string vill, string grower, int Year)
        //{
        //    string Q = "Select g_code,g_vill,g_MemberShipYr,dbo.getBondArea(g_tt,g_cul_area,g_joint,g_code,g_vill) g_FinalArea  from Grower where   g_code=@grower AND  g_vill=@vill";
        //    return get_data_set(Q,

        //        Parameter("@vill", vill),
        //        Parameter("@grower", grower)
        //        );
        //}

        //public DataSet getGrower(string vill1, string Vill2, string grower1, string grower2)
        //{
        //    string Q = "Select g_code,g_vill,g_MemberShipYr,dbo.getBondArea(g_tt,g_cul_area,g_joint,g_code,g_vill) g_FinalArea  from Grower where   g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2   ";
        //    return get_data_set(Q,

        //        Parameter("@vill1", vill1),
        //        Parameter("@vill2", Vill2),
        //        Parameter("@grower1", grower1),
        //        Parameter("@grower2", grower2)
        //        );
        //}

        //public DataRow getSeasionData()
        //{
        //    return get_data_row("Select top 1 s_StartYear,S_avgsup from Season");
        //}

        //public DataSet getHistory(int SeasionYear)
        //{
        //    return get_data_set("select H_Village,H_Grower,H_year,(H_GenralSup+H_EarlySup+H_RejectSup+H_seed+H_oth_sup) Supply from HISTORY where H_Year>=" + (SeasionYear - 5) + " ORDER BY H_Village, H_Grower");
        //}
        //public DataSet getHistory(int SeasionYear,string vill,string grow)
        //{
        //    return get_data_set("select H_Village,H_Grower,H_year,(H_GenralSup+H_EarlySup+H_RejectSup+H_seed+H_oth_sup) Supply from HISTORY where H_Year>=" + (SeasionYear - 5) + " and h_village="+vill+" and h_grower="+grow+"");
        //}

        //public void UpdateBasicQuota(DataTable dt, out string Status)
        //{
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    //{
        //    ////connection.Open();
        //    //SqlCommand cmd = new SqlCommand
        //    //// cmd.Connection = connection;
        //    ////cmd.CommandType = CommandType.StoredProcedure;
        //    //SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //    //query = "UpdateBasicQuota";
        //    //Parameter("@TempData", dt);
        //    //cmd.Parameters.Add(outCount);
        //    //cmd.CommandTimeout = 10000;
        //    //cmd.ExecuteNonQuery();

        //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //    SqlParameter outmsg = new SqlParameter("@errormsg", SqlDbType.NVarChar, 500) { Direction = ParameterDirection.Output };
        //    //MessageBox.Show(dt.Rows.Count.ToString());
        //    execute_Procedure("UpdateBasicQuota", Parameter("@TempData", dt), outCount, outmsg);
        //    Status = outCount.Value.ToString();
        //    if (outmsg.Value.ToString().Trim().Length > 0)
        //    {
        //        MessageBox.Show(outmsg.Value.ToString());
        //    }
        //    //
        //    //}

        //}

        //public decimal CalculateBasicQuata(DataRow dr, int SeasionYear, DataSet DsHistorey ,bool asnewmemberontwozero,out decimal[] bqlist)
        //{
        //    try
        //    {
        //        int GMemberShipyr, Vill, Grow;
        //        decimal FArea;
        //        bqlist = new decimal[3];
        //        int.TryParse(dr["g_MemberShipYr"].ToString(), out GMemberShipyr);
        //        int.TryParse(dr["g_vill"].ToString(), out Vill);
        //        int.TryParse(dr["g_code"].ToString(), out Grow);
        //        decimal.TryParse(dr["g_FinalArea"].ToString(), out FArea);
        //        decimal BasicQ = 0;
        //        if (GMemberShipyr == SeasionYear)
        //        {
        //            //BasicQ = FacAvgSup * FArea;
        //            // updated by pradeep : 2017-07-03
        //            return BasicQ = 0;
        //        }
        //        else
        //        {

        //            int diff = SeasionYear - GMemberShipyr;
        //            decimal Year5BQ = 0, Year3BQ = 0, Year2BQ = 0, FinalBQ = 0;
        //            decimal sup1 = 0, sup2 = 0, sup3 = 0, sup4 = 0, sup5 = 0;
        //            if (diff == 1)
        //            {
        //                DataRow[] drHistory = DsHistorey.Tables[0].Select("H_Village=" + Vill + " and H_Grower=" + Grow + " and H_Year=" + (SeasionYear - 1) + "");
        //                if (drHistory.Count() > 0)
        //                {
        //                    //DataRow dr1 = drHistory.Sum(s => s.Field<decimal>("Supply"));
        //                    decimal.TryParse(drHistory.Sum(s => s.Field<decimal>("Supply")).ToString(), out FinalBQ);
        //                }
        //                return BasicQ = FinalBQ;
        //            }
        //            else
        //            {
        //                DataRow[] drHistory5 = DsHistorey.Tables[0].Select("H_Village=" + Vill + " and H_Grower=" + Grow + " and H_Year=" + (SeasionYear - 5) + "");
        //                if (drHistory5.Count() > 0)
        //                {
        //                    DataRow dr1 = drHistory5[0];
        //                    decimal.TryParse(drHistory5.Sum(s => s.Field<decimal>("Supply")).ToString(), out sup5);
        //                }
        //                DataRow[] drHistory4 = DsHistorey.Tables[0].Select("H_Village=" + Vill + " and H_Grower=" + Grow + " and H_Year=" + (SeasionYear - 4) + "");
        //                if (drHistory4.Count() > 0)
        //                {
        //                    DataRow dr1 = drHistory4[0];
        //                    decimal.TryParse(drHistory4.Sum(s => s.Field<decimal>("Supply")).ToString(), out sup4);
        //                }
        //                DataRow[] drHistory3 = DsHistorey.Tables[0].Select("H_Village=" + Vill + " and H_Grower=" + Grow + " and H_Year=" + (SeasionYear - 3) + "");
        //                if (drHistory3.Count() > 0)
        //                {
        //                    DataRow dr1 = drHistory3[0];
        //                    decimal.TryParse(drHistory3.Sum(s => s.Field<decimal>("Supply")).ToString(), out sup3);
        //                }
        //                DataRow[] drHistory2 = DsHistorey.Tables[0].Select("H_Village=" + Vill + " and H_Grower=" + Grow + " and H_Year=" + (SeasionYear - 2) + "");
        //                if (drHistory2.Count() > 0)
        //                {
        //                    DataRow dr1 = drHistory2[0];
        //                    decimal.TryParse(drHistory2.Sum(s => s.Field<decimal>("Supply")).ToString(), out sup2);
        //                }
        //                DataRow[] drHistory1 = DsHistorey.Tables[0].Select("H_Village=" + Vill + " and H_Grower=" + Grow + " and H_Year=" + (SeasionYear - 1) + "");
        //                if (drHistory1.Count() > 0)
        //                {
        //                    DataRow dr1 = drHistory1[0];
        //                    decimal.TryParse(drHistory1.Sum(s => s.Field<decimal>("Supply")).ToString(), out sup1);
        //                }

        //                Year5BQ = (sup1 + sup2 + sup3 + sup4 + sup5) / 5;
        //                Year3BQ = (sup1 + sup2 + sup3) / 3;
        //                if(sup1<=0 || sup2<=0)
        //                {
        //                    Year2BQ = (sup1 + sup2) / 1;
        //                }
        //                else
        //                {
        //                    Year2BQ = (sup1 + sup2) / 2;
        //                }
                        

        //                bqlist[0] = Year2BQ;
        //                bqlist[1] = Year3BQ;
        //                bqlist[2] = Year5BQ;

        //                if (Year5BQ > Year3BQ && Year5BQ > Year2BQ)
        //                {
        //                    FinalBQ = Year5BQ;
        //                }
        //                else if (Year3BQ > Year5BQ && Year3BQ > Year2BQ)
        //                {
        //                    FinalBQ = Year3BQ;
        //                }
        //                else if (Year2BQ > Year5BQ && Year2BQ > Year3BQ)
        //                {
        //                    FinalBQ = Year2BQ;
        //                }
                        
        //                if(asnewmemberontwozero && Year2BQ<=0)
        //                {
        //                    FinalBQ = 0;
        //                }
        //                return BasicQ = FinalBQ;
        //            }
        //            //if (diff >= 2)
        //            //{
        //            //    decimal sup1 = 0, sup2 = 0;
        //            //    if (drHistory.Count() >= 2)
        //            //    {
        //            //        DataRow dr1 = drHistory[0];
        //            //        DataRow dr2 = drHistory[1];
        //            //        decimal.TryParse(dr1["Supply"].ToString(), out sup1);
        //            //        decimal.TryParse(dr2["Supply"].ToString(), out sup2);

        //            //    }
        //            //    else if (drHistory.Count() == 1)
        //            //    {
        //            //        DataRow dr1 = drHistory[0];
        //            //        decimal.TryParse(dr1["Supply"].ToString(), out sup1);
        //            //    }
        //            //    decimal Total = sup1 + sup2;
        //            //    if (Total > 0)
        //            //    {
        //            //        BasicQ = Total / 2;
        //            //    }
        //            //    else
        //            //    {
        //            //        // BasicQ = FacAvgSup * FArea;
        //            //        // updated by pradeep : 2017-07-03
        //            //        BasicQ = 0;
        //            //    }

        //            //}
        //            //else if (diff == 1)
        //            //{
        //            //    decimal sup1 = 0;
        //            //    if (drHistory.Count() >= 1)
        //            //    {
        //            //        DataRow dr1 = drHistory[0];
        //            //        decimal.TryParse(dr1["Supply"].ToString(), out sup1);
        //            //    }
        //            //    if (sup1 > 0)
        //            //    {
        //            //        BasicQ = sup1;
        //            //    }
        //            //    else
        //            //    {
        //            //        //BasicQ = FacAvgSup * FArea;
        //            //        //updated by pradeep : 2017-07-03
        //            //        BasicQ = 0;
        //            //    }
        //            //}
        //            //else
        //            //{
        //            //    BasicQ = 0;
        //            //}
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        bqlist = new decimal[3];
        //        return 0;
        //    }
        //}


    }
}
