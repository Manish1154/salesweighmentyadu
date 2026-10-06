using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Model;
using VibrantLib.Parameters;

namespace VibrantLib.Classes.Activity
{
    public class BondingCaneAreaCalculationComman : comman.Comman
    {
        //public string g_soccodeFrom { get; set; }
        //public string g_soccodeTo { get; set; }
        //public string centerfrom { get; set; }
        //public string centerTo { get; set; }
        //public string vill1 { get; set; }
        //public string Vill2 { get; set; }
        //public string grower1 { get; set; }
        //public string grower2 { get; set; }
        //public string circle1 { get; set; }
        //public string circle2 { get; set; }
        //public string div1 { get; set; }
        //public string div2 { get; set; }
        //public string Zone1 { get; set; }
        //public string Zone2 { get; set; }
        //public int SeasionYear { get; set; }
        //public int FactoryAvgSupply { get; set; }
        //public int ProductionPercent { get; set; }

        ////public void saveBondingArea(out string count)
        ////{
        ////    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        ////    //{
        ////    //    //connection.Open();
        ////    //    // SqlCommand // cmd = new SqlCommand();
        ////    //    // cmd.Connection = connection;
        ////    //    //cmd.CommandType = CommandType.StoredProcedure;
        ////    //    query = "saveBondingArea";
        ////    //    ///SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        ////    //    cmd.CommandTimeout = 1000;
        ////    //    Parameter("@soc1", g_soccodeFrom);
        ////    //    Parameter("@soc2", g_soccodeTo);
        ////    //    Parameter("@cen1", centerfrom);
        ////    //    Parameter("@cen2", centerTo);
        ////    //    Parameter("@vill1", vill1);
        ////    //    Parameter("@vill2", Vill2);
        ////    //    Parameter("@grower1", grower1);
        ////    //    Parameter("@grower2", grower2);
        ////    //    Parameter("@circle1", circle1);
        ////    //    Parameter("@circle2", circle2);
        ////    //    Parameter("@div1", div1);
        ////    //    Parameter("@div2", div2);
        ////    //    Parameter("@Zone1", Zone1);
        ////    //    Parameter("@Zone2", Zone2);              
        ////    //    cmd.Parameters.Add(outCount);
        ////    //    cmd.ExecuteScalar();
        ////    //    count = outCount.Value.ToString();
        ////    //}execute_Procedure(""


        ////    //SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        ////    //execute_Procedure("saveBondingArea",

        ////    //Parameter("@soc1", g_soccodeFrom),
        ////    //Parameter("@soc2", g_soccodeTo),
        ////    //Parameter("@cen1", centerfrom),
        ////    //Parameter("@cen2", centerTo),
        ////    //Parameter("@vill1", vill1),
        ////    //Parameter("@vill2", Vill2),
        ////    //Parameter("@grower1", grower1),
        ////    //Parameter("@grower2", grower2),
        ////    //Parameter("@circle1", circle1),
        ////    //Parameter("@circle2", circle2),
        ////    //Parameter("@div1", div1),
        ////    //Parameter("@div2", div2),
        ////    //Parameter("@Zone1", Zone1),
        ////    //Parameter("@Zone2", Zone2),
        ////    //outCount);



        ////    //count = outCount.Value.ToString();

        ////}

        ////public void saveFinalArea(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, out string count, string MemberCon)
        ////{
        ////    // using (SqlConnection connection = new SqlConnection(Constr.constr))
        ////    {
        ////        //connection.Open();
        ////        // SqlCommand // cmd = new SqlCommand();
        ////        // cmd.Connection = connection;
        ////        //cmd.CommandType = CommandType.StoredProcedure;
        ////        query = "FinalAreaCalulatuion";
        ////        SqlParameter outCount1 = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        ////        cmd.CommandTimeout = 1000;
        ////        Parameter("@soc1", g_soccodeFrom);
        ////        Parameter("@soc2", g_soccodeTo);
        ////        Parameter("@cen1", centerfrom);
        ////        Parameter("@cen2", centerTo);
        ////        Parameter("@vill1", vill1);
        ////        Parameter("@vill2", Vill2);
        ////        Parameter("@grower1", grower1);
        ////        Parameter("@grower2", grower2);
        ////        Parameter("@circle1", circle1);
        ////        Parameter("@circle2", circle2);
        ////        Parameter("@div1", div1);
        ////        Parameter("@div2", div2);
        ////        Parameter("@Zone1", Zone1);
        ////        Parameter("@Zone2", Zone2);
        ////        Parameter("@Member", MemberCon);
        ////        cmd.Parameters.Add(outCount1);
        ////        cmd.ExecuteScalar();
        ////        count = outCount1.Value.ToString();
        ////        //connection.Close();
        ////    }
        ////}

        //public DataRow getSeasionData()
        //{
        //    return get_data_row("Select top 1 s_StartYear,S_avgsup,s_BondMode,s_prod_per from Season");
        //}

        //public List<CGrower> getGrower(bool all = true)
        //{
        //    string Q = "";
        //    if (all)
        //    {
        //        Q = "Select g_code,g_vill,g_sc_st,isnull(g_ab_sec,0)g_ab_sec,isnull(g_ab_coj,0)g_ab_coj,isnull(g_ab_loa,0)g_ab_loa,isnull(g_yield,0)g_yield,g_FinalArea,g_MemberShipYr,isnull(g_BQuota,0)g_BQuota,g_soc_cd from Grower g join (select distinct vill,grow from growerarea) ga on g_vill=ga.vill and g_code=ga.grow where G_MEMBER=0 and  G_LOCK=0 AND  g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2 AND  g_MemberShipYr>1900  and   g_vill IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      )";
        //    }
        //    else
        //    {
        //        Q = "Select g_code,g_vill,g_sc_st,isnull(g_ab_sec,0)g_ab_sec,isnull(g_ab_coj,0)g_ab_coj,isnull(g_ab_loa,0)g_ab_loa,isnull(g_yield,0)g_yield,g_FinalArea,g_MemberShipYr,isnull(g_BQuota,0)g_BQuota,g_soc_cd from Grower g join (select distinct vill,grow from growerarea) ga on g_vill=ga.vill and g_code=ga.grow where G_MEMBER=0 and  G_LOCK=0 AND  g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2 AND  g_MemberShipYr>1900  ";
        //    }

        //    DataSet ds = get_data_set(Q,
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

        //    if (ds != null)
        //    {
        //        DataTable dt = ds.Tables[0];
        //        List<CGrower> growerlist = dt.AsEnumerable().Select(row => new CGrower
        //        {
        //            code = Convert.ToInt32(row["g_code"]),
        //            vill = Convert.ToInt32(row["g_vill"]),
        //            sc_st = Convert.ToInt32(row["g_sc_st"]),
        //            ab_sec = Convert.ToInt32(row["g_ab_sec"]),
        //            ab_coj = Convert.ToInt32(row["g_ab_coj"]),
        //            ab_loa = Convert.ToInt32(row["g_ab_loa"]),
        //            yield = Convert.ToDecimal(row["g_yield"]),
        //            finalarea = Convert.ToDecimal(row["g_FinalArea"]),
        //            membershipyr = Convert.ToInt32(row["g_MemberShipYr"]),
        //            bquata = Convert.ToDecimal(row["g_BQuota"]),
        //            soc_cd = Convert.ToInt32(row["g_soc_cd"])
        //        }).ToList();
        //        return growerlist;
        //    }
        //    else
        //    {
        //        return null;
        //    }

        //}

        //public DataSet getCalPriority()
        //{
        //    string Q = "Select * from PriorityCalendering";
        //    return get_data_set(Q);
        //}

        //public DataSet getSociety()
        //{
        //    string Q = "Select SO_CODE,SO_GEN_IN,SO_GEN_SC,SO_GUP_IN,SO_GUP_SC,SO_YIELD from Society";
        //    return get_data_set(Q);
        //}
        //public DataSet getHistory(int SeasionYear)
        //{
        //    return get_data_set("select H_Village,H_Grower,H_year,(H_GenralSup+H_EarlySup+H_RejectSup+H_seed+H_oth_sup) Supply from HISTORY where H_Year>=" + (SeasionYear - 2) + " ORDER BY H_Village, H_Grower");
        //}

        //public void DeleteGrowerBond(string Condition)
        //{
        //    execute_non_query("delete from [GrowerBond] where " + Condition + "");
        //}
        //public void DeletePlotGrowerBond(string Condition)
        //{
        //    execute_non_query("delete from [PlotGrowerBond] where " + Condition + "");
        //}

        //public void UpdateGrowerBond()
        //{
        //    execute_non_query("update grower set g_t_bond=0 where g_FinalArea>0");
        //    execute_non_query("UPDATE g SET g.g_t_bond =(gb_Bond_er+gb_Bond_ea+gb_Bond_ep+gb_Bond_gr+gb_Bond_ga+gb_Bond_gp+gb_Bond_rr+gb_Bond_ra+gb_Bond_rp) FROM Grower AS g INNER JOIN growerbond AS gb ON g.g_vill = gb.gb_VillCode and g.g_code = gb.gb_GroCode");

        //}
        //public void InsertGrowerBond(string Query)
        //{
        //    execute_non_query(Query);
        //}

        //public DataSet getPlots(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        //{
        //    string Q = "select gh_vill,gh_grow, gh_srno,gh_vrcd,vr_Cane_Type,gh_area,gh_pl_rt from dbo.Gashti INNER JOIN dbo.Variety ON dbo.Gashti.gh_vrcd = dbo.Variety.vr_code where gh_grow BETWEEN @grower1 AND @grower2 AND  gh_vill BETWEEN @vill1 AND @vill2 AND  gh_vill IN (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      )";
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

        //public void UpdateBond(DataTable dtPlotGrowerBond, DataTable dtGrowerBond, out string Status)
        //{
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    //{
        //    //    //connection.Open();
        //    //    // SqlCommand // cmd = new SqlCommand();
        //    //    // cmd.Connection = connection;
        //    //    //cmd.CommandType = CommandType.StoredProcedure;
        //    //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //    //    query = "Proc_Bonding";
        //    //    Parameter("@tempPlotBond", dtPlotGrowerBond);
        //    //    Parameter("@tempBond", dtGrowerBond);
        //    //    cmd.Parameters.Add(outCount);
        //    //    cmd.CommandTimeout = 10000;
        //    //    cmd.ExecuteNonQuery();
        //    //    Status = outCount.Value.ToString();
        //    //}

        //    //SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };

        //    //execute_Procedure("Proc_Bonding", Parameter("@tempPlotBond", dtPlotGrowerBond), Parameter("@tempBond", dtGrowerBond), outCount);
        //    //Status = outCount.Value.ToString();
        //}
        //public class CGrower
        //{
        //    public int code { get; set; }
        //    public int vill { get; set; }
        //    public int sc_st { get; set; }
        //    public int ab_sec { get; set; }
        //    public int ab_coj { get; set; }
        //    public int ab_loa { get; set; }
        //    public decimal yield { get; set; }
        //    public decimal finalarea { get; set; }
        //    public int membershipyr { get; set; }
        //    public decimal bquata { get; set; }
        //    public int soc_cd { get; set; }
        //}
        //public BondingCaneAreaCalculationComman()
        //{
        //    g_soccodeFrom = "0";
        //    g_soccodeTo = "99";
        //    centerfrom = "0";
        //    centerTo = "999";
        //    vill1 = "0";
        //    Vill2 = "9999";
        //    grower1 = "0";
        //    grower2 = "99999";
        //    circle1 = "0";
        //    circle2 = "9999";
        //    div1 = "0";
        //    div2 = "999";
        //    Zone1 = "0";
        //    Zone2 = "999";
        //    SeasionYear = 2017;
        //    FactoryAvgSupply = 640;
        //    ProductionPercent = 85;
        //}
        //public List<GrowerBond> GetGrowerBondList(bool all = true)
        //{
        //    try
        //    {
        //        string query = "";
        //        if (all)
        //            query = "select id,vill,grow,canetype,category,finalarea,cutarea,yield,cutyield,bond from growerbond";
        //        else
        //            query = @"select id,vill,grow,canetype,category,finalarea,cutarea,yield,cutyield,bond from growerbond where grow BETWEEN @grower AND @grower2 AND  vill BETWEEN @vill1 AND @vill2 AND  vill IN (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      )";
        //        DataTable dt = get_data_table(query,
        //        Parameter("soc", g_soccodeFrom),
        //        Parameter("soc2", g_soccodeTo),
        //        Parameter("cen1", centerfrom),
        //        Parameter("cen2", centerTo),
        //        Parameter("vill1", vill1),
        //        Parameter("vill2", Vill2),
        //        Parameter("grower", grower1),
        //        Parameter("grower2", grower2),
        //        Parameter("circle1", circle1),
        //        Parameter("circle2", circle2),
        //        Parameter("div1", div1),
        //        Parameter("div2", div2),
        //        Parameter("Zone1", Zone1),
        //        Parameter("Zone2", Zone2)
        //        );
        //        if (dt != null)
        //        {
        //            return dt.AsEnumerable().Select(row => new GrowerBond
        //             {
        //                 ID = Convert.ToInt32(row["id"]),
        //                 Vill = Convert.ToInt32(row["vill"]),
        //                 Grow = Convert.ToInt32(row["grow"]),
        //                 CaneType = Convert.ToByte(row["canetype"]),
        //                 category = Convert.ToByte(row["category"]),
        //                 FinalArea = Convert.ToDecimal(row["finalarea"]),
        //                 CutArea = Convert.ToDecimal(row["cutarea"]),
        //                 Yield = Convert.ToDecimal(row["yield"]),
        //                 CutYield = Convert.ToDecimal(row["cutyield"]),
        //                 Bond = Convert.ToDecimal(row["bond"]),
        //             }).ToList();
        //        }
        //        else
        //        {
        //            return null;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        return null;
        //    }
        //}
        //public List<GrowerBonding> GetSecondGrowerBondList(bool all = true)
        //{
        //    try
        //    {
        //        string query = "";
        //        if (all)
        //            query = "select ID, Vill, Grow, CaneType, Category, TCaneType, TCategory, Bond, ComeFrom from growerbonding where bond>0  ";
        //        else
        //            query = @"select ID, Vill, Grow, CaneType, Category, TCaneType, TCategory, Bond, ComeFrom from growerbonding where bond>0 and  grow BETWEEN @grower AND @grower2 AND  vill BETWEEN @vill1 AND @vill2 AND  vill IN (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      )";
        //        DataTable dt = get_data_table(query,
        //        Parameter("soc", g_soccodeFrom),
        //        Parameter("soc2", g_soccodeTo),
        //        Parameter("cen1", centerfrom),
        //        Parameter("cen2", centerTo),
        //        Parameter("vill1", vill1),
        //        Parameter("vill2", Vill2),
        //        Parameter("grower", grower1),
        //        Parameter("grower2", grower2),
        //        Parameter("circle1", circle1),
        //        Parameter("circle2", circle2),
        //        Parameter("div1", div1),
        //        Parameter("div2", div2),
        //        Parameter("Zone1", Zone1),
        //        Parameter("Zone2", Zone2)
        //        );
        //        if (dt != null)
        //        {
        //            return dt.AsEnumerable().Select(row => new GrowerBonding
        //            {
        //                ID = Convert.ToInt32(row["id"]),
        //                Vill = Convert.ToInt32(row["vill"]),
        //                Grow = Convert.ToInt32(row["grow"]),
        //                CaneType = Convert.ToByte(row["canetype"]),
        //                category = Convert.ToByte(row["category"]),
        //                TCaneType = Convert.ToByte(row["TCaneType"]),
        //                Tcategory = Convert.ToByte(row["TCategory"]),
        //                Bond = Convert.ToDecimal(row["Bond"]),
        //                ComeFrom = row["ComeFrom"].ToString()

        //            }).ToList();
        //        }
        //        else
        //        {
        //            return null;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        return null;
        //    }
        //}
        //public List<GrowerBondForCriteria> GetGrowerBondForCriteriaList(bool all = true)
        //{
        //    try
        //    {
        //        string query = "";
        //        if (all)
        //            query = "select vill,grow,caneytype,category,bond from view_growerbondforcriteria";
        //        else
        //            query = @"select vill,grow,canetype,category,bond from view_growerbondforcriteria where 
        //                    grow BETWEEN @grower1 AND @grower2 AND  vill BETWEEN @vill1 AND @vill2 AND  vill IN (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      )";
        //        DataTable dt = get_data_table(query,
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
        //        if (dt != null)
        //        {
        //            return dt.AsEnumerable().Select(row => new GrowerBondForCriteria
        //            {
        //                Vill = Convert.ToInt32(row["vill"]),
        //                Grow = Convert.ToInt32(row["grow"]),
        //                Canetypes = Convert.ToString(row["canetype"]),
        //                Categories = Convert.ToString(row["category"]),
        //                Bond = Convert.ToDecimal(row["bond"]),

        //            }).ToList();
        //        }
        //        else
        //        {
        //            return null;
        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        return null;
        //    }
        //}
        //List<canetypecategory> earlyconditions = new List<canetypecategory>();
        //List<canetypecategory> ratoonconditions = new List<canetypecategory>();
        //List<GrowerBonding> growerbondinglist = new List<GrowerBonding>();
        //CPriority cpriority = new CPriority();
        //List<GrowerBond> GrowerBonds = new List<GrowerBond>();
        //List<PriorityCalendaring> prioritylist = new List<PriorityCalendaring>();
        //int EarlyPercent = 0;
        //int RatoonPercent = 0;
        //bool RatoonSeprationOnPriority = false;
        //bool RattonCaseOnBonding = false;
        //bool EarlyConditionRunFirst = false;
        //bool EarlyRatoonRunOneByOne = false;
        //bool RattonCaseOnlyRatoon = false;

        //public string callPriorityBonding(bool all = true)
        //{
        //    try
        //    {
        //        ControlParameters param = new ControlParameters();
        //        #region Local Variables
        //        bool IsYieldFromCaneType = false;
        //        decimal finalyield = 0, finalbq = 0, production = 0, satta = 0, finalsatta = 0, finalbond = 0, finalbarea = 0;
        //        decimal GenIncrees = 0, addisnalbond = 0;

        //        SocietyYield societycode = null;
        //        bool finalsattaongrater = param.GetDBvalue(p => p.SattaOnGrater);

        //        List<GrowerSattaUpdate> growersattaupdatelist = new List<GrowerSattaUpdate>();
        //        #endregion
        //        #region objects
        //        Grower grower = new Grower();
        //        CaneType canetype = new CaneType();
        //        Society society = new Society();
        //        GrowerArea growerarea = new GrowerArea()
        //        {
        //            growerfrom = Convert.ToInt32(grower1),
        //            growerto = Convert.ToInt32(grower2),
        //            villagefrom = Convert.ToInt32(vill1),
        //            villageto = Convert.ToInt32(Vill2)
        //        };

        //        #endregion

        //        #region get Grower
        //        List<CGrower> growers = getGrower(all);
        //        List<Grower_Area> growerareas = growerarea.GetGrowerAreaList(all);
        //        List<Cane_type> canetypes = canetype.GetCaneTypeList();
        //        List<SocietyYield> societyyieldlist = society.GetAllSocietyYield();
        //        prioritylist = cpriority.GetCalendarPriorityList();


        //        /// Early Case
        //        /// 
        //        EarlyPercent = param.GetDBvalue(d => d.EarlyNotGraterThen);
        //        bool EarlySeprationOnPriority = param.GetDBvalue(d => d.EarlycasePriorityWiseSepration);
        //        canetypecategory ctg1 = new canetypecategory()
        //        {
        //            Canetypefrom = 1,
        //            Categoryfrom = 1,
        //            Canetype = Convert.ToByte(param.GetDBvalue(d => d.EarlycaseerEarlyto)),
        //            Category = Convert.ToByte(param.GetDBvalue(d => d.EarlycaseerRatoonto)),
        //        };
        //        earlyconditions.Add(ctg1);
        //        canetypecategory ctg2 = new canetypecategory()
        //        {
        //            Canetypefrom = 1,
        //            Categoryfrom = 2,
        //            Canetype = Convert.ToByte(param.GetDBvalue(d => d.EarlycaseeaEarlyto)),
        //            Category = Convert.ToByte(param.GetDBvalue(d => d.EarlycaseeaAutumnto)),
        //        };
        //        earlyconditions.Add(ctg2);
        //        canetypecategory ctg3 = new canetypecategory()
        //        {
        //            Canetypefrom = 1,
        //            Categoryfrom = 3,
        //            Canetype = Convert.ToByte(param.GetDBvalue(d => d.EarlycaseepEarlyto)),
        //            Category = Convert.ToByte(param.GetDBvalue(d => d.EarlycaseepPlantto)),
        //        };
        //        earlyconditions.Add(ctg3);


        //        /// Ratoon Case
        //        /// 
        //        RatoonPercent = param.GetDBvalue(d => d.RatoonCaseRatoonPercent);
        //        RatoonSeprationOnPriority = param.GetDBvalue(d => d.RatoonCasePriorityWiseSepration);
        //        RattonCaseOnBonding = param.GetDBvalue(d => d.RatoonCaseOnBonding);
        //        EarlyConditionRunFirst = param.GetDBvalue(d => d.EarlyConditionRunFirst);
        //        EarlyRatoonRunOneByOne = param.GetDBvalue(d => d.EarlyRatoonRunOneByOne);
        //        RattonCaseOnlyRatoon = param.GetDBvalue(d => d.RatoonCaseOnlyRatoonSatta);

        //        canetypecategory ctgr1 = new canetypecategory()
        //        {
        //            Canetypefrom = 1,
        //            Categoryfrom = 1,
        //            Canetype = Convert.ToByte(param.GetDBvalue(d => d.ratooncaseerearlyto)),
        //            Category = Convert.ToByte(param.GetDBvalue(d => d.ratooncaseerratoonto)),
        //        };
        //        ratoonconditions.Add(ctgr1);
        //        canetypecategory ctgr2 = new canetypecategory()
        //        {
        //            Canetypefrom = 2,
        //            Categoryfrom = 1,
        //            Canetype = Convert.ToByte(param.GetDBvalue(d => d.ratooncasegrgenralto)),
        //            Category = Convert.ToByte(param.GetDBvalue(d => d.ratooncasegrratoonto)),
        //        };
        //        ratoonconditions.Add(ctgr2);
        //        canetypecategory ctgr3 = new canetypecategory()
        //        {
        //            Canetypefrom = 3,
        //            Categoryfrom = 1,
        //            Canetype = Convert.ToByte(param.GetDBvalue(d => d.ratooncaserrrejectto)),
        //            Category = Convert.ToByte(param.GetDBvalue(d => d.ratooncaserrratoonto)),
        //        };
        //        ratoonconditions.Add(ctgr3);


        //        //if(DeleteGrowerBond())
        //        if (growers.Count > 0)
        //        {

        //            foreach (CGrower cgrower in growers)
        //            {
        //                #region Variable inislization

        //                IsYieldFromCaneType = false;
        //                finalyield = 0; finalbq = 0; production = 0; satta = 0; finalsatta = 0; finalbond = 0; finalbarea = 0;
        //                GenIncrees = 0; addisnalbond = 0;
        //                addisnalbond = cgrower.ab_coj + cgrower.ab_loa + cgrower.ab_sec;
        //                societycode = societyyieldlist.Where(w => w.Code == cgrower.soc_cd).FirstOrDefault();

        //                #endregion
        //                if (cgrower.bquata == 0)
        //                {
        //                    /// basic quata calculation if bquata ==0
        //                    cgrower.bquata = cgrower.finalarea * FactoryAvgSupply;

        //                }
        //                #region yield Calculation
        //                if (cgrower.yield > 0)
        //                {
        //                    finalyield = cgrower.yield;
        //                }
        //                else if (canetypes.Where(w => w.Yield > 0).Count() > 0)
        //                {
        //                    IsYieldFromCaneType = true;
        //                    finalyield = 0;
        //                }
        //                else if (societyyieldlist.Where(w => w.Code == cgrower.soc_cd).Select(s => s.Yield).FirstOrDefault() > 0)
        //                {
        //                    finalyield = societyyieldlist.Where(w => w.Code == cgrower.soc_cd).Select(s => s.Yield).FirstOrDefault();
        //                }
        //                #endregion
        //                var growerwisearea = growerareas.Where(w => w.Vill == cgrower.vill & w.Grow == cgrower.code).ToList();
        //                #region Genral increes
        //                if (cgrower.sc_st > 0)
        //                    GenIncrees = societycode.gen_sc > 0 ? societycode.gen_sc : (societycode.gup_sc > 0 ? societycode.gup_sc : 0);
        //                else
        //                    GenIncrees = societycode.gen_in > 0 ? societycode.gen_in : (societycode.gup_in > 0 ? societycode.gup_in : 0);
        //                #endregion
        //                finalbq = cgrower.bquata + addisnalbond;

        //                /// production calculation
        //                if (IsYieldFromCaneType)
        //                {
        //                    var catypeareas = growerwisearea.GroupBy(g => g.Cane_Type).Select(s => new { canetype = s.Key, area = s.Sum(u => u.Area) });
        //                    foreach (var garea in catypeareas)
        //                    {
        //                        int canetypeyield = canetypes.Where(w => w.Code == garea.canetype).Select(s => s.Yield).FirstOrDefault();
        //                        production += canetypeyield * garea.area;
        //                    }
        //                }
        //                else
        //                {
        //                    production = cgrower.finalarea * finalyield;
        //                }

        //                /// production by production percent
        //                /// 
        //                satta = production * ProductionPercent / 100;

        //                //// calculating Genral increes according to on satta or on basicquata
        //                if (societycode.gen_in > 0 || societycode.gen_sc > 0)
        //                {
        //                    GenIncrees = (satta * GenIncrees / 100);
        //                }
        //                else if (societycode.gup_in > 0 || societycode.gup_sc > 0)
        //                {
        //                    GenIncrees = (cgrower.bquata * GenIncrees / 100);
        //                }
        //                /// add genral increes to basic quota
        //                /// 
        //                finalbq += GenIncrees;

        //                if (finalsattaongrater)
        //                    finalsatta = Math.Min(Math.Max(finalbq, satta), satta);
        //                else
        //                    finalsatta = Math.Min(finalbq, satta);

        //                /// priority wise finalsatta wise area and bond distibution
        //                /// 
        //                #region bond divisation
        //                var growerwisepriority=prioritylist.Where(w => growerwisearea.Select(s => s.Cane_Type).Contains(w.CaneType) & growerwisearea.Select(s => s.Category).Contains(w.Category));
        //                foreach (PriorityCalendaring prioritycalendar in growerwisepriority )
        //                {
        //                    decimal categorycanetypewisearea = growerwisearea.Where(w => w.Cane_Type == prioritycalendar.CaneType && w.Category == prioritycalendar.Category).Select(s => s.Area).FirstOrDefault();
        //                    if (categorycanetypewisearea == 0)
        //                    {
        //                        continue;
        //                    }
        //                    decimal CCQuintal = 0, CSatta = 0, barea = 0, bcutarea = 0, bbond = 0, bcutyield = 0, byield = 0;
        //                    /// Calculate Quantal
        //                    /// 
        //                    if (IsYieldFromCaneType)
        //                    {
        //                        int categoryyield = canetypes.Where(w => w.Code == prioritycalendar.CaneType).Select(s => s.Yield).FirstOrDefault();
        //                        CCQuintal = categorycanetypewisearea * categoryyield;
        //                    }
        //                    else
        //                    {
        //                        CSatta = categorycanetypewisearea * finalyield;
        //                        CCQuintal = (categorycanetypewisearea * finalyield) * ProductionPercent / 100;
        //                    }

        //                    if (finalbarea < cgrower.finalarea)
        //                    {
        //                        if (finalbarea + categorycanetypewisearea > cgrower.finalarea)
        //                        {

        //                            barea = GetCCArea(finalbarea, categorycanetypewisearea, cgrower.finalarea);
        //                            bcutarea = categorycanetypewisearea - barea;
        //                            finalbarea = cgrower.finalarea;
        //                        }
        //                        else
        //                        {
        //                            finalbarea += categorycanetypewisearea;
        //                            barea = categorycanetypewisearea;
        //                            bcutarea = 0;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        barea = 0;
        //                        bcutarea = 0;
        //                    }

        //                    if (finalbond < finalsatta)
        //                    {
        //                        if (finalbond + CCQuintal > finalsatta)
        //                        {

        //                            bbond = GetCCBond(finalbond, CCQuintal, finalsatta);
        //                            finalbond = finalsatta;

        //                        }
        //                        else
        //                        {
        //                            finalbond += CCQuintal;
        //                            bbond = CCQuintal;
        //                        }
        //                    }
        //                    else
        //                    {
        //                        bbond = 0;
        //                    }

        //                    if (bbond != 0 || barea != 0)
        //                    {
        //                        GrowerBonds.Add(new GrowerBond()
        //                        {
        //                            ID = 0,
        //                            Vill = cgrower.vill,
        //                            Grow = cgrower.code,
        //                            CaneType = prioritycalendar.CaneType,
        //                            category = prioritycalendar.Category,
        //                            FinalArea = barea,
        //                            CutArea = bcutarea,
        //                            Yield = finalyield,
        //                            CutYield = CCQuintal - bbond,
        //                            Bond = bbond,
        //                            Bond85 = CCQuintal,
        //                            Production = CSatta
        //                        });
        //                    }
        //                    else
        //                    {
        //                        break;
        //                    }
        //                }
        //                #endregion
        //                if (finalbond != finalsatta)
        //                {
                            
        //                    throw new Exception(string.Format("final bond and satta is not matching, May be Problem in area Transfer village={0} and grower={1}",cgrower.vill,cgrower.code));
        //                }

        //                #region apply conditions
        //                // first condition early
        //                List<GrowerBond> growerwisebond = GrowerBonds.Where(w => w.Vill == cgrower.vill & w.Grow == cgrower.code).ToList();
        //                if (EarlyConditionRunFirst)
        //                {
        //                    EarlyConditionProcess(cgrower.vill, cgrower.code, finalbond, EarlySeprationOnPriority, true);
        //                    RatoonConditionProcess(cgrower.vill, cgrower.code, finalbond, RatoonSeprationOnPriority, false);
        //                }
        //                else
        //                {
        //                    RatoonConditionProcess(cgrower.vill, cgrower.code, finalbond, RatoonSeprationOnPriority, true);
        //                    EarlyConditionProcess(cgrower.vill, cgrower.code, finalbond, EarlySeprationOnPriority, false);

        //                }
        //                var growerwisebondinglist = growerbondinglist.Where(w => w.Vill == cgrower.vill & w.Grow == cgrower.code & w.ComeFrom == "A");
        //                //var testingdata = GrowerBonds.Where(w => w.Vill == cgrower.vill & w.Grow == cgrower.code & !growerwisebondinglist.Select(s => s.CaneType).Contains(w.CaneType) & !growerwisebondinglist.Select(s => s.category).Contains(w.category));
        //                //if(testingdata.Count()>0)
        //                //{

        //                //}
        //                growerbondinglist.AddRange(growerwisebond.Where(w => !growerwisebondinglist.Select(s => s.CaneType).Contains(w.CaneType) | !growerwisebondinglist.Select(s => s.category).Contains(w.category)).Select(s => new GrowerBonding
        //                {
        //                    ID = s.ID,
        //                    Vill = s.Vill,
        //                    Grow = s.Grow,
        //                    CaneType = s.CaneType,
        //                    category = s.category,
        //                    TCaneType = s.CaneType,
        //                    Tcategory = s.category,
        //                    Bond = s.Bond,
        //                    ComeFrom = "A"
        //                }));
        //                #endregion

        //                growersattaupdatelist.Add(new GrowerSattaUpdate()
        //                {
        //                    Vill = cgrower.vill,
        //                    Grow = cgrower.code,
        //                    Bond = finalsatta,
        //                    Satta = satta
        //                });
        //            }
        //            UpdateBonding(growersattaupdatelist, GrowerBonds, growerbondinglist);
        //            return "Bonding Completed";
        //        }
        //        else
        //        {
        //            return "No Data Found Plz Calculate Basic quata first";
        //        }

        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        //return ex.InnerException.StackTrace;
        //        return string.Format("There is Problem Plz see Event log Message({0})",ex.Message);
        //    }
        //}

        //private void RatoonConditionProcess(int vill, int grow, decimal finalbond, bool RatoonSeprationOnPriority, bool RunFirst)
        //{
        //    try
        //    {
        //        List<GrowerWiseBond> bondgrowerwise = new List<GrowerWiseBond>();
        //        if (RunFirst)
        //        {
        //            bondgrowerwise = GrowerBonds.Where(w => w.Vill == vill & w.Grow == grow).Select(s => new GrowerWiseBond
        //            {
        //                CaneType = s.CaneType,
        //                category = s.category,
        //                Bond = s.Bond,
        //                Vill = s.Vill,
        //                Grow = s.Grow
        //            }).ToList();
        //        }
        //        else
        //        {
        //            bondgrowerwise = growerbondinglist.Where(w => w.Vill == vill & w.Grow == grow & w.ComeFrom == "A").Select(s => new GrowerWiseBond
        //            {
        //                CaneType = s.CaneType,
        //                category = s.category,
        //                Bond = s.Bond,
        //                Vill = s.Vill,
        //                Grow = s.Grow
        //            }).ToList();
        //            var usedbonds = growerbondinglist.Select(s => new { s.Vill, s.Grow, s.CaneType, s.category }).Distinct();
        //            bondgrowerwise.AddRange(GrowerBonds.Where(w => w.Vill == vill & w.Grow == grow & !usedbonds.Select(s => s.CaneType).Contains(w.CaneType) | !usedbonds.Select(s => s.category).Contains(w.category)).Select(s => new GrowerWiseBond
        //            {
        //                CaneType = s.CaneType,
        //                category = s.category,
        //                Bond = s.Bond,
        //                Vill = s.Vill,
        //                Grow = s.Grow
        //            }));
        //        }
        //        if (RatoonPercent > 0)
        //        {
        //            if(RattonCaseOnlyRatoon)
        //            {
        //                if(bondgrowerwise.Where(w=>w.category!=1).Count()>0)
        //                {
        //                    return;
        //                }
        //            }

        //            if (RattonCaseOnBonding)
        //            {
        //                if ((bondgrowerwise.Where(w => w.category == 1).Sum(s => s.Bond) / finalbond * 100) > RatoonPercent)
        //                {

        //                    decimal ratoonbond = bondgrowerwise.Where(w => w.category == 1).Sum(s => s.Bond);
        //                    decimal TotalBond = bondgrowerwise.Sum(s => s.Bond);
        //                    decimal ratoonpercent = (ratoonbond / finalbond * 100);


        //                    if (RatoonSeprationOnPriority)
        //                    {
        //                        decimal ratoonshould = TotalBond * RatoonPercent / 100;
        //                        PriorityWiseRatoonSepration(bondgrowerwise, prioritylist, ratoonconditions, ratoonshould);
        //                    }
        //                    else
        //                    {
        //                        /// percent wise sepration
        //                        /// 
        //                        decimal cutpercent = ratoonpercent - RatoonPercent;
        //                        PercentWiseRatoonSepration(bondgrowerwise, ratoonconditions, cutpercent);
        //                    }

        //                }
        //            }
        //            else
        //            {
        //                PercentWiseRatoonSepration(bondgrowerwise, ratoonconditions, 0);
        //            }
        //        }
        //        else
        //        {

        //        }

        //    }
        //    catch (Exception ex)
        //    {
        //        
        //    }
        //}


        //private void PercentWiseRatoonSepration(List<GrowerWiseBond> bondgrowerwise, List<canetypecategory> ratoonconditions, decimal cutpercent)
        //{
        //    /// percent wise
        //    /// 
        //    try
        //    {
        //        #region is early sepration on priority
        //        decimal rbond = 0, cutcategorybond = 0, categorypercentbond = 0, canetypebond = 0, ratoonpercentincanetype = 0;
        //        byte cutcanetype = 0, cutcategory = 1;
        //        int vill = 0, grow = 0;
        //        vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault();
        //        grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault();

        //        foreach (byte canetype in bondgrowerwise.Select(s => s.CaneType).Distinct())
        //        {

        //            decimal categorybond = bondgrowerwise.Where(w => w.category == 1 & w.CaneType == canetype).Sum(s => s.Bond);

        //            if (!RattonCaseOnBonding)
        //            {
        //                canetypebond = bondgrowerwise.Where(w => w.CaneType == canetype).Sum(s => s.Bond);
        //                ratoonpercentincanetype = canetypebond *RatoonPercent / 100;
                        
        //            }


        //            categorypercentbond = categorybond * cutpercent / 100;
        //            if (categorybond > 0)
        //            {
        //                if (ratoonpercentincanetype < categorybond)
        //                {
        //                    //cutpercent = 100 - ratoonpercentincanetype;
        //                    //cutcategorybond = categorybond - categorypercentbond;
        //                    cutcategorybond = ratoonpercentincanetype;
        //                }
        //                else
        //                    cutcategorybond = categorybond - categorypercentbond;

        //                cutcanetype = canetype;
        //                var canetypecategorygoesto = ratoonconditions.Where(w => w.Canetypefrom == cutcanetype & w.Categoryfrom == cutcategory).FirstOrDefault();

        //                int gbcount = growerbondinglist.Where(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A").Count();
        //                if (gbcount == 1)
        //                {
        //                    growerbondinglist.RemoveAll(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A");
        //                }
        //                else if (gbcount > 1)
        //                {
        //                    DBMessages.message = "Some Logical Problem";
        //                }

        //                growerbondinglist.Add(new GrowerBonding()
        //                {
        //                    ID = 0,
        //                    Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                    Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                    CaneType = cutcanetype,
        //                    category = cutcategory,
        //                    TCaneType = cutcanetype,
        //                    Tcategory = cutcategory,
        //                    Bond = cutcategorybond,
        //                    ComeFrom = "A"
        //                });

        //                growerbondinglist.Add(new GrowerBonding()
        //                {
        //                    ID = 0,
        //                    Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                    Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                    CaneType = cutcanetype,
        //                    category = cutcategory,
        //                    TCaneType = canetypecategorygoesto.Canetype,
        //                    Tcategory = canetypecategorygoesto.Category,
        //                    Bond = categorybond - cutcategorybond,
        //                    ComeFrom = "R"
        //                });
        //                //break;

        //            }
        //        }



        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        

        //    }
        //}


        //private void PriorityWiseRatoonSepration(List<GrowerWiseBond> bondgrowerwise, List<PriorityCalendaring> prioritylist, List<canetypecategory> ratoonconditions, decimal ratoonshould)
        //{
        //    try
        //    {
        //        #region is early sepration on priority
        //        decimal rbond = 0, cutcategorybond = 0;
        //        int vill = 0, grow = 0;
        //        byte cutcanetype = 0, cutcategory = 1;

        //        vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault();
        //        grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault();

        //        foreach (PriorityCalendaring prioritycalendar in prioritylist.Where(w => w.Category == 1 & bondgrowerwise.Select(s => s.CaneType).Distinct().Contains(w.CaneType)).Distinct())
        //        {

        //            if (prioritycalendar.Category == 1)
        //            {
        //                decimal categorybond = bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Sum(s => s.Bond);
        //                if (categorybond > 0)
        //                {
        //                    cutcanetype = prioritycalendar.CaneType;
        //                    cutcategory = prioritycalendar.Category;
        //                    if (categorybond + rbond >= ratoonshould)
        //                    {
        //                        cutcategorybond = GetCCBond(rbond, categorybond, ratoonshould);
        //                        rbond = ratoonshould;
        //                        cutcanetype = prioritycalendar.CaneType;
        //                        cutcategory = prioritycalendar.Category;
        //                        var canetypecategorygoesto = ratoonconditions.Where(w => w.Canetypefrom == cutcanetype & w.Categoryfrom == cutcategory).FirstOrDefault();
        //                        int gbcount = growerbondinglist.Where(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A").Count();
        //                        if (gbcount == 1)
        //                        {
        //                            growerbondinglist.RemoveAll(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A");
        //                        }
        //                        else if (gbcount > 1)
        //                        {
        //                            DBMessages.message = "Some Logical Problem";
        //                        }


        //                        if (cutcategorybond > 0)
        //                            growerbondinglist.Add(new GrowerBonding()
        //                            {
        //                                ID = 0,
        //                                Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                                Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                                CaneType = cutcanetype,
        //                                category = cutcategory,
        //                                TCaneType = cutcanetype,
        //                                Tcategory = cutcategory,
        //                                Bond = cutcategorybond,
        //                                ComeFrom = "A"
        //                            });

        //                        if ((categorybond - cutcategorybond) > 0)
        //                            growerbondinglist.Add(new GrowerBonding()
        //                            {
        //                                ID = 0,
        //                                Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                                Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                                CaneType = cutcanetype,
        //                                category = cutcategory,
        //                                TCaneType = canetypecategorygoesto.Canetype,
        //                                Tcategory = canetypecategorygoesto.Category,
        //                                Bond = categorybond - cutcategorybond,
        //                                ComeFrom = "R"
        //                            });
        //                        //break;
        //                    }
        //                    else
        //                    {
        //                        cutcategorybond = 0;
        //                        rbond += categorybond;
        //                        growerbondinglist.Add(new GrowerBonding()
        //                        {
        //                            ID = 0,
        //                            Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                            Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                            CaneType = cutcanetype,
        //                            category = cutcategory,
        //                            TCaneType = cutcanetype,
        //                            Tcategory = cutcategory,
        //                            Bond = categorybond,
        //                            ComeFrom = "A"
        //                        });

        //                    }
        //                }
        //            }
        //            else
        //            {
        //                //if (bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Count() > 0)
        //                //{
        //                //    growerbondinglist.AddRange(bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Select(s => new GrowerBonding
        //                //    {
        //                //        ID = s.ID,
        //                //        Vill = s.Vill,
        //                //        Grow = s.Grow,
        //                //        CaneType = s.CaneType,
        //                //        category = s.category,
        //                //        TCaneType = s.CaneType,
        //                //        Tcategory = s.category,
        //                //        Bond = s.Bond,
        //                //        ComeFrom = "A"
        //                //    }));
        //                //}
        //            }

        //        }
        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        DBMessages.message = ex.Message;
        //    }
        //}
        ////private void PriorityCategoryWiseRatoonSepration(List<GrowerWiseBond> bondgrowerwise, List<PriorityCalendaring> prioritylist, List<canetypecategory> ratoonconditions, decimal ratoonshould)
        ////{
        ////    try
        ////    {
        ////        #region is early sepration on priority

        ////        decimal rbond = 0, cutcategorybond = 0, categorypercentbond = 0, canetypebond = 0, ratoonpercentincanetype = 0;

        ////        int vill = 0, grow = 0;
        ////        byte cutcanetype = 0, cutcategory = 1;

        ////        vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault();
        ////        grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault();

        ////        foreach (PriorityCalendaring prioritycalendar in prioritylist.Where(w => w.Category == 1 & bondgrowerwise.Select(s => s.CaneType).Distinct().Contains(w.CaneType)).Distinct())
        ////        {

        ////            if (prioritycalendar.Category == 1)
        ////            {
        ////                decimal categorybond = bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Sum(s => s.Bond);

        ////                if (!RatoonSeprationOnPriority)
        ////                {
        ////                    decimal cutpercent = 0;
        ////                    canetypebond = bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType).Sum(s => s.Bond);
        ////                    ratoonpercentincanetype = categorybond / 100 * canetypebond;
        ////                    if (ratoonpercentincanetype > RatoonPercent)
        ////                    {
        ////                        cutpercent = 100 - ratoonpercentincanetype;
        ////                        //cutcategorybond
        ////                    }
        ////                }


        ////                if (categorybond > 0)
        ////                {
        ////                    cutcanetype = prioritycalendar.CaneType;
        ////                    cutcategory = prioritycalendar.Category;
        ////                    if (categorybond + rbond >= ratoonshould)
        ////                    {
        ////                        cutcategorybond = GetCCBond(rbond, categorybond, ratoonshould);
        ////                        rbond = ratoonshould;
        ////                        cutcanetype = prioritycalendar.CaneType;
        ////                        cutcategory = prioritycalendar.Category;
        ////                        var canetypecategorygoesto = ratoonconditions.Where(w => w.Canetypefrom == cutcanetype & w.Categoryfrom == cutcategory).FirstOrDefault();

        ////                        int gbcount = growerbondinglist.Where(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A").Count();
        ////                        if (gbcount == 1)
        ////                        {
        ////                            growerbondinglist.RemoveAll(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A");
        ////                        }
        ////                        else if (gbcount > 1)
        ////                        {
        ////                            DBMessages.message = "Some Logical Problem";
        ////                        }


        ////                        if (cutcategorybond > 0)
        ////                            growerbondinglist.Add(new GrowerBonding()
        ////                            {
        ////                                ID = 0,
        ////                                Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        ////                                Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        ////                                CaneType = cutcanetype,
        ////                                category = cutcategory,
        ////                                TCaneType = cutcanetype,
        ////                                Tcategory = cutcategory,
        ////                                Bond = cutcategorybond,
        ////                                ComeFrom = "A"
        ////                            });

        ////                        if ((categorybond - cutcategorybond) > 0)
        ////                            growerbondinglist.Add(new GrowerBonding()
        ////                            {
        ////                                ID = 0,
        ////                                Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        ////                                Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        ////                                CaneType = cutcanetype,
        ////                                category = cutcategory,
        ////                                TCaneType = canetypecategorygoesto.Canetype,
        ////                                Tcategory = canetypecategorygoesto.Category,
        ////                                Bond = categorybond - cutcategorybond,
        ////                                ComeFrom = "R"
        ////                            });
        ////                        //break;
        ////                    }
        ////                    else
        ////                    {
        ////                        cutcategorybond = 0;
        ////                        rbond += categorybond;
        ////                        growerbondinglist.Add(new GrowerBonding()
        ////                        {
        ////                            ID = 0,
        ////                            Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        ////                            Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        ////                            CaneType = cutcanetype,
        ////                            category = cutcategory,
        ////                            TCaneType = cutcanetype,
        ////                            Tcategory = cutcategory,
        ////                            Bond = categorybond,
        ////                            ComeFrom = "A"
        ////                        });

        ////                    }
        ////                }
        ////            }
        ////            else
        ////            {
        ////                //if (bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Count() > 0)
        ////                //{
        ////                //    growerbondinglist.AddRange(bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Select(s => new GrowerBonding
        ////                //    {
        ////                //        ID = s.ID,
        ////                //        Vill = s.Vill,
        ////                //        Grow = s.Grow,
        ////                //        CaneType = s.CaneType,
        ////                //        category = s.category,
        ////                //        TCaneType = s.CaneType,
        ////                //        Tcategory = s.category,
        ////                //        Bond = s.Bond,
        ////                //        ComeFrom = "A"
        ////                //    }));
        ////                //}
        ////            }

        ////        }
        ////        #endregion
        ////    }
        ////    catch (Exception ex)
        ////    {
        ////        
        ////        DBMessages.message = ex.Message;
        ////    }
        ////}

        //private void EarlyConditionProcess(int vill, int grow, decimal finalbond, bool EarlySeprationOnPriority, bool RunFirst)
        //{
        //    try
        //    {
        //        List<GrowerWiseBond> bondgrowerwise = new List<GrowerWiseBond>();
        //        if (RunFirst)
        //        {
        //            bondgrowerwise = GrowerBonds.Where(w => w.Vill == vill & w.Grow == grow).Select(s => new GrowerWiseBond
        //            {
        //                CaneType = s.CaneType,
        //                category = s.category,
        //                Bond = s.Bond,
        //                Vill = s.Vill,
        //                Grow = s.Grow

        //            }).ToList();
        //        }
        //        else
        //        {
        //            bondgrowerwise = growerbondinglist.Where(w => w.Vill == vill & w.Grow == grow & w.ComeFrom == "A").Select(s => new GrowerWiseBond
        //            {
        //                CaneType = s.CaneType,
        //                category = s.category,
        //                Bond = s.Bond,
        //                Vill = s.Vill,
        //                Grow = s.Grow
        //            }).ToList();
        //            //var usedbonds=growerbondinglist.GroupBy(g=>new {g.Vill,g.Grow,g.CaneType,g.category})
        //            var usedbonds = growerbondinglist.Select(s => new { s.Vill, s.Grow, s.CaneType, s.category }).Distinct();
        //            bondgrowerwise.AddRange(GrowerBonds.Where(w => w.Vill == vill & w.Grow == grow & !usedbonds.Select(s => s.CaneType).Contains(w.CaneType) | !usedbonds.Select(s => s.category).Contains(w.category)).Select(s => new GrowerWiseBond
        //            {
        //                CaneType = s.CaneType,
        //                category = s.category,
        //                Bond = s.Bond,
        //                Vill = s.Vill,
        //                Grow = s.Grow
        //            }));
        //        }
        //        if (EarlyPercent > 0)
        //        {

        //            if ((bondgrowerwise.Where(w => w.CaneType == 1).Sum(s => s.Bond) / finalbond * 100) > EarlyPercent)
        //            {
        //                decimal earlybond = bondgrowerwise.Where(w => w.CaneType == 1).Sum(s => s.Bond);
        //                decimal TotalBond = bondgrowerwise.Sum(s => s.Bond);
        //                decimal earlypercent = (earlybond / finalbond * 100);


        //                if (EarlySeprationOnPriority)
        //                {
        //                    decimal earlyshould = TotalBond * EarlyPercent / 100;
        //                    PriorityWiseEarlySepration(bondgrowerwise, prioritylist, earlyconditions, earlyshould);
        //                }
        //                else
        //                {
        //                    /// percent wise sepration
        //                    /// 
        //                    decimal cutpercent = earlypercent - EarlyPercent;
        //                    PercentWiseEarlySepration(bondgrowerwise, earlyconditions, cutpercent);
        //                }

        //            }
        //            else
        //            {
        //                //growerbondinglist.AddRange(GrowerBonds.Where(w => w.Vill == vill & w.Grow == grow).Select(s => new GrowerBonding
        //                //{
        //                //    ID = s.ID,
        //                //    Vill = s.Vill,
        //                //    Grow = s.Grow,
        //                //    CaneType = s.CaneType,
        //                //    category = s.category,
        //                //    TCaneType = s.CaneType,
        //                //    Tcategory = s.category,
        //                //    Bond = s.Bond,
        //                //    ComeFrom = "A"
        //                //}));
        //            }
        //        }
        //        else
        //        {
        //            //growerbondinglist.AddRange(GrowerBonds.Where(w => w.Vill == vill & w.Grow == grow).Select(s => new GrowerBonding
        //            //{
        //            //    ID = s.ID,
        //            //    Vill = s.Vill,
        //            //    Grow = s.Grow,
        //            //    CaneType = s.CaneType,
        //            //    category = s.category,
        //            //    TCaneType = s.CaneType,
        //            //    Tcategory = s.category,
        //            //    Bond = s.Bond,
        //            //    ComeFrom = "A"
        //            //}));
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //    }
        //}

        //private void PercentWiseEarlySepration(List<GrowerWiseBond> bondgrowerwise, List<canetypecategory> earlyconditions, decimal cutpercent)
        //{
        //    /// percent wise
        //    /// 
        //    try
        //    {
        //        #region is early sepration on priority
        //        decimal rbond = 0, cutcategorybond = 0, categorypercentbond = 0;
        //        byte cutcanetype = 1, cutcategory = 0;
        //        int vill = 0, grow = 0;
        //        vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault();
        //        grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault();
        //        foreach (byte category in bondgrowerwise.Select(s => s.category).Distinct())
        //        {

        //            decimal categorybond = bondgrowerwise.Where(w => w.CaneType == 1 & w.category == category).Sum(s => s.Bond);
        //            categorypercentbond = categorybond * cutpercent / 100;
        //            if (categorybond > 0)
        //            {
        //                cutcategorybond = categorybond - categorypercentbond;
        //                cutcategory = category;
        //                var canetypecategorygoesto = earlyconditions.Where(w => w.Canetypefrom == cutcanetype & w.Categoryfrom == cutcategory).FirstOrDefault();

        //                int gbcount = growerbondinglist.Where(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A").Count();
        //                if (gbcount == 1)
        //                {
        //                    growerbondinglist.RemoveAll(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A");
        //                }
        //                else if (gbcount > 1)
        //                {
        //                    DBMessages.message = "Some Logical Problem";
        //                }

        //                growerbondinglist.Add(new GrowerBonding()
        //                {
        //                    ID = 0,
        //                    Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                    Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                    CaneType = cutcanetype,
        //                    category = cutcategory,
        //                    TCaneType = cutcanetype,
        //                    Tcategory = cutcategory,
        //                    Bond = cutcategorybond,
        //                    ComeFrom = "A"
        //                });

        //                growerbondinglist.Add(new GrowerBonding()
        //                {
        //                    ID = 0,
        //                    Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                    Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                    CaneType = cutcanetype,
        //                    category = cutcategory,
        //                    TCaneType = canetypecategorygoesto.Canetype,
        //                    Tcategory = canetypecategorygoesto.Category,
        //                    Bond = categorybond - cutcategorybond,
        //                    ComeFrom = "E"
        //                });
        //                //break;

        //            }
        //        }



        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        

        //    }
        //}

        //private void PriorityWiseEarlySepration(List<GrowerWiseBond> bondgrowerwise, List<PriorityCalendaring> prioritylist, List<canetypecategory> earlyconditions, decimal earlyshould)
        //{
        //    try
        //    {
        //        #region is early sepration on priority
        //        decimal rbond = 0, cutcategorybond = 0;
        //        int vill = 0, grow = 0;
        //        byte cutcanetype = 0, cutcategory = 0;
        //        vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault();
        //        grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault();
        //        foreach (PriorityCalendaring prioritycalendar in prioritylist.Where(w => w.CaneType == 1 & bondgrowerwise.Select(s => s.category).Distinct().Contains(w.Category)).Distinct())
        //        {

        //            if (prioritycalendar.CaneType == 1)
        //            {
        //                decimal categorybond = bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Sum(s => s.Bond);
        //                if (categorybond > 0)
        //                {
        //                    cutcanetype = prioritycalendar.CaneType;
        //                    cutcategory = prioritycalendar.Category;
        //                    if (categorybond + rbond >= earlyshould)
        //                    {
        //                        cutcategorybond = GetCCBond(rbond, categorybond, earlyshould);
        //                        rbond = earlyshould;
        //                        cutcanetype = prioritycalendar.CaneType;
        //                        cutcategory = prioritycalendar.Category;
        //                        var canetypecategorygoesto = earlyconditions.Where(w => w.Canetypefrom == cutcanetype & w.Categoryfrom == cutcategory).FirstOrDefault();

        //                        int gbcount = growerbondinglist.Where(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A").Count();
        //                        if (gbcount == 1)
        //                        {
        //                            growerbondinglist.RemoveAll(s => s.Vill == vill & s.Grow == grow & s.CaneType == cutcanetype & s.category == cutcategory & s.ComeFrom == "A");
        //                        }
        //                        else if (gbcount > 1)
        //                        {
        //                            DBMessages.message = "Some Logical Problem";
        //                        }


        //                        if (cutcategorybond > 0)
        //                            growerbondinglist.Add(new GrowerBonding()
        //                            {
        //                                ID = 0,
        //                                Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                                Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                                CaneType = cutcanetype,
        //                                category = cutcategory,
        //                                TCaneType = cutcanetype,
        //                                Tcategory = cutcategory,
        //                                Bond = cutcategorybond,
        //                                ComeFrom = "A"
        //                            });

        //                        if ((categorybond - cutcategorybond) > 0)
        //                            growerbondinglist.Add(new GrowerBonding()
        //                            {
        //                                ID = 0,
        //                                Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                                Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                                CaneType = cutcanetype,
        //                                category = cutcategory,
        //                                TCaneType = canetypecategorygoesto.Canetype,
        //                                Tcategory = canetypecategorygoesto.Category,
        //                                Bond = categorybond - cutcategorybond,
        //                                ComeFrom = "E"
        //                            });
        //                        //break;
        //                    }
        //                    else
        //                    {
        //                        cutcategorybond = 0;
        //                        rbond += categorybond;
        //                        growerbondinglist.Add(new GrowerBonding()
        //                        {
        //                            ID = 0,
        //                            Vill = bondgrowerwise.Select(s => s.Vill).FirstOrDefault(),
        //                            Grow = bondgrowerwise.Select(s => s.Grow).FirstOrDefault(),
        //                            CaneType = cutcanetype,
        //                            category = cutcategory,
        //                            TCaneType = cutcanetype,
        //                            Tcategory = cutcategory,
        //                            Bond = categorybond,
        //                            ComeFrom = "A"
        //                        });

        //                    }
        //                }
        //            }
        //            else
        //            {
        //                //if (bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Count() > 0)
        //                //{
        //                //    growerbondinglist.AddRange(bondgrowerwise.Where(w => w.CaneType == prioritycalendar.CaneType & w.category == prioritycalendar.Category).Select(s => new GrowerBonding
        //                //    {
        //                //        ID = s.ID,
        //                //        Vill = s.Vill,
        //                //        Grow = s.Grow,
        //                //        CaneType = s.CaneType,
        //                //        category = s.category,
        //                //        TCaneType = s.CaneType,
        //                //        Tcategory = s.category,
        //                //        Bond = s.Bond,
        //                //        ComeFrom = "A"
        //                //    }));
        //                //}
        //            }

        //        }
        //        #endregion
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        DBMessages.message = ex.Message;
        //    }
        //}

        //private bool UpdateBonding(List<GrowerSattaUpdate> growersattaupdatelist, List<GrowerBond> GrowerBonds, List<GrowerBonding> Growerbondinglist)
        //{
        //    try
        //    {
        //        string query = @"create table #tempsatta
        //                        (
        //                            vill int not null,
        //                            grow int not null,
        //                            bond decimal(7,3) not null,
        //                            satta decimal(7,3) not null
        //                        )";
        //        TableName = "#tempsatta";
        //        execute_non_query(query);
        //        DataTable tempdata = growersattaupdatelist.AsDataTable();
        //        BulkInsert(tempdata);
        //        query = @"update g set g_satta=t.satta , g_t_bond=t.bond from grower g join #tempsatta t on g_vill=t.vill and g_code=t.grow
        //                        drop table #tempsatta   ";
        //        execute_non_query(query);

        //        DataTable dtGrowerBonds = GrowerBonds.AsDataTable();
        //        TableName = "GrowerBond";
        //        BulkInsert(dtGrowerBonds);

        //        DataTable dtgrowerbonding = Growerbondinglist.AsDataTable();
        //        TableName = "growerbonding";
        //        BulkInsert(dtgrowerbonding);

        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        return false;
        //    }
        //}

        //private decimal GetCCArea(decimal finalbarea, decimal categorycanetypewisearea, decimal finalarea)
        //{
        //    try
        //    {
        //        decimal cutarea = (finalbarea + categorycanetypewisearea) - finalarea;
        //        return categorycanetypewisearea - cutarea;
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        return 0;
        //    }
        //}

        //private decimal GetCCBond(decimal finalbond, decimal CCQuintal, decimal finalsatta)
        //{
        //    try
        //    {
        //        decimal cutbond = (finalbond + CCQuintal) - finalsatta;
        //        return CCQuintal - cutbond;
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        return 0;
        //    }
        //}

        //public void callPercentBonding()
        //{
        //    try
        //    {

        //    }
        //    catch (Exception ex)
        //    {
        //        
        //    }
        //}
    }
}
