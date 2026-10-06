using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Model;

namespace VibrantLib.Classes.Activity
{
    public class Calendaring : comman.Comman
    {

        public DataRow getSeasonData()
        {
            string Query = "Select s_calmode, S_Cal_Col, S_Cal_FTN, S_OnlyRatoon_Percent_I, S_OnlyRatoon_Percent_II, S_Cal_ER_FTN_From, S_Cal_ER_FTN_To, S_Cal_GR_FTN_From, S_Cal_GR_FTN_To, S_Cal_RR_FTN_From, S_Cal_RR_FTN_To, S_Cal_EP_FTN_From, S_Cal_EP_FTN_To, S_Cal_GP_FTN_From, S_Cal_GP_FTN_To, S_Cal_RP_FTN_From, S_Cal_RP_FTN_To, S_SmallGrower_Quintal, S_SmallGrower_Ratoon_FTN_From,S_SmallGrower_Ratoon_FTN_To, S_SmallGrower_Plant_FTN_From, S_SmallGrower_Plant_FTN_To, S_Min_Quintal_Puchaey,(Select md_qty from  Mode where md_code=1)CartWeight,(SELECT isnull(MAX(I_ROWNO),0) FROM Indents)I_ROWNO,S_Sc_OnlyRatoon_Percent_I,S_Sc_OnlyRatoon_Percent_II,S_Sc_Cal_ER_FTN_From,S_Sc_Cal_ER_FTN_To,S_Sc_Cal_GR_FTN_From,S_Sc_Cal_GR_FTN_To,S_Sc_Cal_RR_FTN_From,S_Sc_Cal_RR_FTN_To,S_Sc_Cal_EP_FTN_From,S_Sc_Cal_EP_FTN_To,S_Sc_Cal_GP_FTN_From,S_Sc_Cal_GP_FTN_To,S_Sc_Cal_RP_FTN_From,S_Sc_Cal_RP_FTN_To,S_Ff_OnlyRatoon_Percent_I,S_Ff_OnlyRatoon_Percent_II,S_Ff_Cal_ER_FTN_From,S_Ff_Cal_ER_FTN_To,S_Ff_Cal_GR_FTN_From,S_Ff_Cal_GR_FTN_To,S_Ff_Cal_RR_FTN_From,S_Ff_Cal_RR_FTN_To,S_Ff_Cal_EP_FTN_From,S_Ff_Cal_EP_FTN_To,S_Ff_Cal_GP_FTN_From,S_Ff_Cal_GP_FTN_To,S_Ff_Cal_RP_FTN_From,S_Ff_Cal_RP_FTN_To,S_Cal_Scst,S_Cal_Ff, s_cal_OEP_EP_From, s_cal_OEP_EP_To, s_cal_OGP_GP_From, s_cal_OGP_GP_To, s_cal_ORP_RP_From, s_cal_ORP_RP_To, s_cal_ORR_RR_From, s_cal_ORR_RR_To, s_cal_OEGPlant_EP_From, s_cal_OEGPlant_EP_To, s_cal_OEGPlant_GP_From, s_cal_OEGPlant_GP_To, s_cal_OP_EP_From, s_cal_OP_EP_To, s_cal_OP_GP_From, s_cal_OP_GP_To, s_cal_OP_RP_From, s_cal_OP_RP_To, S_Sc_OP_EP_From, S_Sc_OP_EP_To, S_Sc_OP_GP_From, S_Sc_OP_GP_To, S_Sc_OP_RP_From, S_Sc_OP_RP_To, S_Sc_OEP_EP_From, S_Sc_OEP_EP_To, S_Sc_OGP_GP_From, S_Sc_OGP_GP_To, S_Sc_ORP_RP_From, S_Sc_ORP_RP_To, S_Sc_ORR_RR_From, S_Sc_ORR_RR_To, S_Sc_OEGP_EP_From, S_Sc_OEGP_EP_To, S_Sc_OEGP_GP_From, S_Sc_OEGP_GP_To, S_Ff_Cal_OP_EP_From, S_Ff_Cal_OP_EP_To, S_Ff_Cal_OP_GP_From, S_Ff_Cal_OP_GP_To, S_Ff_Cal_OP_RP_From, S_Ff_Cal_OP_Rp_To, S_Ff_Cal_OEP_EP_From, S_Ff_Cal_OEP_EP_To, S_Ff_Cal_OGP_GP_From, S_Ff_Cal_OGP_GP_To, S_Ff_Cal_ORP_RP_From, S_Ff_Cal_ORP_RP_To, S_Ff_Cal_ORR_RR_From, S_Ff_Cal_ORR_RR_To, S_Ff_Cal_OEGP_EP_From, S_Ff_Cal_OEGP_EP_To, S_Ff_Cal_OEGP_GP_From, S_Ff_Cal_OEGP_GP_To, s_cal_OER_ER_From, s_cal_OER_ER_To, S_Sc_OER_ER_From, S_Sc_OER_ER_To, S_Ff_Cal_OER_ER_From, S_Ff_Cal_OER_ER_To,s_cal_ORR_RR_FromII,s_cal_ORR_RR_ToII,S_Sc_ORR_RR_FromII,S_Sc_ORR_RR_ToII,S_Ff_Cal_ORR_RR_FromII,S_Ff_Cal_ORR_RR_ToII from Season";
            return get_data_row(Query);
        }


        public string g_soccodeFrom { get; set; }
        public string g_soccodeTo { get; set; }
        public string centerfrom { get; set; }
        public string centerTo { get; set; }
        public string vill1 { get; set; }
        public string Vill2 { get; set; }
        public string grower1 { get; set; }
        public string grower2 { get; set; }
        public string circle1 { get; set; }
        public string circle2 { get; set; }
        public string div1 { get; set; }
        public string div2 { get; set; }
        public string Zone1 { get; set; }
        public string Zone2 { get; set; }
        public string MinQPurchy { get; set; }

        public Calendaring()
        {
            g_soccodeFrom = "0";
            g_soccodeTo = "99";
            centerfrom = "0";
            centerTo = "999";
            vill1 = "0";
            Vill2 = "9999";
            grower1 = "0";
            grower2 = "99999";
            circle1 = "0";
            circle2 = "9999";
            div1 = "0";
            div2 = "999";
            Zone1 = "0";
            Zone2 = "999";
            MinQPurchy = "7";
        }

        public List<CalGrower> getGrowerData()
        {
            try
            {
                string Query = "SELECT g_code,g_vill,g_t_bond,g_sc_st,g_freedm_ftr,g_mode from grower g join (select distinct vill,grow from growerbond) b on g_vill=b.vill and g_code=b.grow WHERE G_MEMBER=0 and g_lock=0  and  g_code BETWEEN @grower1 AND @grower2  AND  g_vill BETWEEN @vill1 AND @vill2   AND  g_t_bond>=" + MinQPurchy + "  AND  g_vill IN (SELECT v_code FROM Village WHERE v_soc_cd between @soc1 and @soc2  and V_DivisionCode between @div1 and @div2 and  v_cnt_cd between @cen1 and @cen2  and  v_circle between @circle1 and @circle2 and  V_Zone between @Zone1 and @Zone2  ) ";
                DataSet ds = get_data_set(Query,
                     Parameter("@soc1", g_soccodeFrom),
                     Parameter("@soc2", g_soccodeTo),
                     Parameter("@cen1", centerfrom),
                     Parameter("@cen2", centerTo),
                     Parameter("@vill1", vill1),
                     Parameter("@vill2", Vill2),
                     Parameter("@grower1", grower1),
                     Parameter("@grower2", grower2),
                     Parameter("@circle1", circle1),
                     Parameter("@circle2", circle2),
                     Parameter("@div1", div1),
                     Parameter("@div2", div2),
                     Parameter("@Zone1", Zone1),
                     Parameter("@Zone2", Zone2)
                     );
                if (ds != null && ds.Tables.Count > 0)
                {
                    DataTable dt = ds.Tables[0];
                    return dt.AsEnumerable().Select(row => new CalGrower
                    {
                        Code = Convert.ToInt32(row["g_code"]),
                        Vill = Convert.ToInt32(row["g_vill"]),
                        TotalBond = Convert.ToDecimal(row["g_t_bond"]),
                        ScSt = Convert.ToInt32(row["g_sc_st"]),
                        FreedamFt = Convert.ToInt32(row["g_freedm_ftr"]),
                        Mode=Convert.ToByte(row["g_mode"])
                    }).ToList();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
               
                return null;
            }

        }
        //public DataSet getGrowerBondData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        //{
        //    string Query = "SELECT  gb_VillCode,gb_GroCode,gb_Bond_er,gb_Bond_ea,gb_Bond_ep,gb_Bond_gr,gb_Bond_ga,gb_Bond_gp,gb_Bond_rr,gb_Bond_ra,gb_Bond_rp,gb_Yield_er,gb_Yield_ea,gb_Yield_ep,gb_Yield_gr,gb_Yield_ga,gb_Yield_gp,gb_Yield_rr,gb_Yield_ra,gb_Yield_rp from GrowerBond gb join Grower g on gb.gb_GroCode=g.g_code and gb.gb_VillCode=g.g_vill  WHERE g_lock=0 and  g_code BETWEEN @grower1 AND @grower2  AND  g_vill BETWEEN @vill1 AND @vill2   AND  g_t_bond>0  AND  g_code in(Select gb_GroCode from GrowerBond where gb_VillCode=g_vill and gb_GroCode=g_code )  AND  g_vill IN (SELECT v_code FROM Village WHERE v_soc_cd between @soc1 and @soc2  and V_DivisionCode between @div1 and @div2 and  v_cnt_cd between @cen1 and @cen2  and  v_circle between @circle1 and @circle2 and  V_Zone between @Zone1 and @Zone2  )";
        //    DataSet ds = get_data_set(Query,
        //         Parameter("@soc1", g_soccodeFrom),
        //         Parameter("@soc2", g_soccodeTo),
        //         Parameter("@cen1", centerfrom),
        //         Parameter("@cen2", centerTo),
        //         Parameter("@vill1", vill1),
        //         Parameter("@vill2", Vill2),
        //         Parameter("@grower1", grower1),
        //         Parameter("@grower2", grower2),
        //         Parameter("@circle1", circle1),
        //         Parameter("@circle2", circle2),
        //         Parameter("@div1", div1),
        //         Parameter("@div2", div2),
        //         Parameter("@Zone1", Zone1),
        //         Parameter("@Zone2", Zone2)
        //         );
        //    if (ds != null && ds.Tables.Count > 0)
        //    {
        //        DataTable dt = ds.Tables[0];
        //        dt.AsEnumerable().Select(row => new CalGrower
        //        {
        //            Code=Convert.ToInt32(row["g_code"]),
        //            Vill = Convert.ToInt32(row["g_vill"]),
        //            TotalBond = Convert.ToInt32(row["g_t"]),
        //            ScSt = Convert.ToInt32(row["g_code"]),
        //            FreedamFt = Convert.ToInt32(row["g_code"]),
        //        }).ToList();
        //    }
        //}

        public DataSet getPlotGrowerBondData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        {
            string Query = "select Pgb_VillCode,Pgb_GroCode, Pgb_pl_no,Pgb_variety,Pgb_Yield,Pgb_prtflag,Pgb_Categ from  PlotGrowerBond pgb  join Grower g on pgb.Pgb_GroCode=g.g_code and  pgb.Pgb_VillCode=g.g_vill   WHERE g_lock=0  and  g_code BETWEEN @grower1 AND @grower2  AND  g_vill BETWEEN @vill1 AND @vill2   AND  g_t_bond>0  AND  g_code in(Select pgb_GroCode from GrowerBond where pgb_VillCode=g_vill and pgb_GroCode=g_code )  AND  g_vill IN (SELECT v_code FROM Village WHERE v_soc_cd between @soc1 and @soc2  and V_DivisionCode between @div1 and @div2 and  v_cnt_cd between @cen1 and @cen2  and  v_circle between @circle1 and @circle2 and  V_Zone between @Zone1 and @Zone2  )";
            return get_data_set(Query,
                 Parameter("@soc1", g_soccodeFrom),
                 Parameter("@soc2", g_soccodeTo),
                 Parameter("@cen1", centerfrom),
                 Parameter("@cen2", centerTo),
                 Parameter("@vill1", vill1),
                 Parameter("@vill2", Vill2),
                 Parameter("@grower1", grower1),
                 Parameter("@grower2", grower2),
                 Parameter("@circle1", circle1),
                 Parameter("@circle2", circle2),
                 Parameter("@div1", div1),
                 Parameter("@div2", div2),
                 Parameter("@Zone1", Zone1),
                 Parameter("@Zone2", Zone2)
                 );
        }
        public DataSet getCalPriority()
        {
            string Q = "Select * from PriorityCalendering";
            return get_data_set(Q);
        }
        public void insertIndent(DataTable dt, DataTable dtBond, out string Status)
        {
            Status = "";
            //// using (SqlConnection connection = new SqlConnection(Constr.constr))
            //{
            //    //connection.Open();
            //    // SqlCommand // cmd = new SqlCommand();
            //    // cmd.Connection = connection;
            //    //cmd.CommandType = CommandType.StoredProcedure;
            //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
            //    query = "Proc_Indent_Insert";
            //    Parameter("@Temp_tbl", dt);
            //    Parameter("@tblBond", dtBond);
            //    cmd.Parameters.Add(outCount);
            //    cmd.CommandTimeout = 10000;
            //    cmd.ExecuteNonQuery();
            //    Status = outCount.Value.ToString();
            //}

            //SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
            //execute_Procedure("Proc_Indent_Insert",

            //Parameter("@Temp_tbl", dt),
            //Parameter("@tblBond", dtBond),
            //outCount);
            //Status = outCount.Value.ToString();
        }



        public List<Model.Indent> GetAllIndents(int Growerfrom = 0, int growerto = 9999, int villfrom = 0, int villto = 9999, int socfrom = 0, int socto = 9999, int zonefrom = 0, int zoneto = 9999, int divisionfrom = 0, int divisionto = 9999, int centrefrom = 0, int centreto = 999, int circlefrom = 0, int circleto = 999)
        {
            try
            {

                DataSet indentstable = get_data_set(@"select * from indents join Village on v_code=I_VILL where 
                                                    I_VILL between @villfrom and @villto and 
                                                    I_GROW between @growfrom and @growto and 
                                                    v_soc_cd between @socfrom and @socto and
                                                    v_cnt_cd between @cntfrom and @cntto and 
                                                    v_circle between @circlefrom and @circleto and 
                                                    V_Zone between @zonefrom and @zoneto and
                                                    V_DivisionCode between @divisionfrom and @divisionto",
                                                    Parameter("villfrom", villfrom.ToString()),
                                                    Parameter("villto", villto.ToString()),
                                                    Parameter("growfrom", Growerfrom.ToString()),
                                                    Parameter("growto", growerto.ToString()),
                                                    Parameter("socfrom", socfrom.ToString()),
                                                    Parameter("socto", socto.ToString()),
                                                    Parameter("cntfrom", centrefrom.ToString()),
                                                    Parameter("cntto", centreto.ToString()),
                                                    Parameter("circlefrom", circlefrom.ToString()),
                                                    Parameter("circleto", circleto.ToString()),
                                                    Parameter("zonefrom", zonefrom.ToString()),
                                                    Parameter("zoneto", zoneto.ToString()),
                                                    Parameter("divisionfrom", divisionfrom.ToString()),
                                                    Parameter("divisionto", divisionto.ToString())
                                                );

                if (indentstable != null && indentstable.Tables.Count > 0)
                {
                    return indentstable.Tables[0].AsEnumerable().Select(s => new Model.Indent
                    {
                        I_VILL = (int)s["i_vill"],
                        I_GROW = (int)s["I_GROW"],
                        I_CATEG = (byte)s["I_CATEG"],
                        I_FTN = (byte)s["I_FTN"],
                        I_COL = (byte)s["I_COL"],
                        I_STATUS = (byte)s["I_STATUS"]

                    }).ToList();
                }
                return null;
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public List<LoadTable> GetLoadTypeList()
        {
            try
            {
                string query = "select trans_mode,Cane_type,at_category as Cane_Category,Total_Purchi,fort_night,No_Of_Purchi from LoadType l join activity_type a on l.cane_category=a.at_code ";
                DataTable dt = get_data_table(query);
                if (dt != null)
                {
                    return dt.AsEnumerable().Select(row => new LoadTable
                    {
                        Mode=Convert.ToInt32(row["trans_mode"]),
                        CaneType = Convert.ToInt32(row["Cane_type"]),
                        Category = Convert.ToInt32(row["Cane_Category"]),
                        TotalPurchy = Convert.ToInt32(row["Total_Purchi"]),
                        FortNight = Convert.ToInt32(row["fort_night"]),
                        purchycount = Convert.ToInt32(row["No_Of_Purchi"])

                    }).ToList();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
               
                return null;
            }
        }

        public bool InsertIndent(DataTable indents)
        {
            try
            {
                TableName = "Indents";
                return BulkInsert(indents);
            }
            catch (Exception ex)
            {
                
                return false;
            }
        }
        class SmallIndent
        {
            public int vill { get; set; }
            public int grow { get; set; }
            public int canetype { get; set; }
        }
        public List<VibrantLib.Model.Indent> CalculateReCal(List<VibrantLib.Model.Indent> indents)
        {
            try
            {
                string query = "select i_vill,i_grow,left(i_categ,1)canetype from indents where i_status>0 and  i_vill between @vill1 and @vill1 and i_grow between @grow1 and @grow2";
                DataTable dt = get_data_table(query,
                    Parameter("vill1", vill1),
                    Parameter("vill2", Vill2),
                    Parameter("grow1", grower1),
                    Parameter("grow2", grower2)
                    );
                List<SmallIndent> smallindent = new List<SmallIndent>();
                if (dt != null)
                {
                    smallindent = dt.AsEnumerable().Select(row => new SmallIndent
                      {
                          vill = Convert.ToInt32(row["i_vill"]),
                          grow = Convert.ToInt32(row["i_grow"]),
                          canetype = Convert.ToInt32(row["canetype"])

                      }).ToList();
                }

                /// find distinct vill ,grow
                /// 
                var growerlist = smallindent.Select(s => new { s.vill, s.grow }).Distinct();
                var canetypelist = smallindent.Select(s => s.canetype).Distinct();
                indents = indents.OrderBy(o => o.I_FTN).ThenBy(t=>t.I_COL).ToList();
                foreach (var grower in growerlist)
                {
                    var growerlistindent = indents.Where(w => w.I_VILL == grower.vill & w.I_GROW == grower.grow);
                    foreach (var canetype in canetypelist)
                    {
                        int issuedcount = smallindent.Where(w => w.vill == grower.vill & w.grow == grower.grow & w.canetype == canetype).Count();
                        int newcount = indents.Where(w => w.I_VILL == grower.vill & w.I_GROW == grower.grow & w.I_CATEG.ToString().Substring(0, 1) == canetype.ToString()).Count();
                        if (issuedcount > newcount)
                        {
                            foreach (var singlerecord in growerlistindent.Where(w => w.I_CATEG.ToString().Substring(0, 1) == canetype.ToString()).Take(newcount))
                            {
                                indents.Remove(singlerecord);
                            }
                            foreach (var singlerecord in growerlistindent.Take(issuedcount - newcount))
                            {
                                indents.Remove(singlerecord);
                            }
                        }
                        else
                        {
                            foreach (var singlerecord in growerlistindent.Take(issuedcount))
                            {
                                indents.Remove(singlerecord);
                            }
                        }
                    }
                }
                return indents;
            }
            catch (Exception ex)
            {
                
                return indents;
            }

        }
        public bool InsertIndent(DataTable indents, DataTable growprecals)
        {
            try
            {
                TableName = "Indents";
                if (BulkInsert(indents))
                {
                    TableName = "precalendar";
                    return BulkInsert(growprecals);
                }
                else
                {
                    return false;
                }

            }
            catch (Exception ex)
            {
               
                return false;
            }
        }

        public void DeletePreCal()
        {
            try
            {
                string query = "delete from precalendar where grow BETWEEN @grower1 AND @grower2  AND  vill BETWEEN @vill1 AND @vill2   AND  vill IN (SELECT v_code FROM Village WHERE v_soc_cd between @soc1 and @soc2  and V_DivisionCode between @div1 and @div2 and  v_cnt_cd between @cen1 and @cen2  and  v_circle between @circle1 and @circle2 and  V_Zone between @Zone1 and @Zone2  ) ";
                execute_non_query(query,
                     Parameter("@soc1", g_soccodeFrom),
                     Parameter("@soc2", g_soccodeTo),
                     Parameter("@cen1", centerfrom),
                     Parameter("@cen2", centerTo),
                     Parameter("@vill1", vill1),
                     Parameter("@vill2", Vill2),
                     Parameter("@grower1", grower1),
                     Parameter("@grower2", grower2),
                     Parameter("@circle1", circle1),
                     Parameter("@circle2", circle2),
                     Parameter("@div1", div1),
                     Parameter("@div2", div2),
                     Parameter("@Zone1", Zone1),
                     Parameter("@Zone2", Zone2)
                     );

            }
            catch (Exception ex)
            {
                
            }
        }

        public void DeleteCal(bool deleteifnotissued = false)
        {
            try
            {
                if (deleteifnotissued)
                {
                    string query = "delete from indents where i_status=0 and i_grow BETWEEN @grower1 AND @grower2  AND  i_vill BETWEEN @vill1 AND @vill2 ";
                    execute_non_query(query,
                         Parameter("@grower1", grower1),
                         Parameter("@grower2", grower2),
                         Parameter("@vill1", vill1),
                         Parameter("@vill2", Vill2)
                         );
                }
                else
                {
                    string query = "delete from indents where i_grow BETWEEN @grower1 AND @grower2  AND  i_vill BETWEEN @vill1 AND @vill2   AND  i_vill IN (SELECT v_code FROM Village WHERE v_soc_cd between @soc1 and @soc2  and V_DivisionCode between @div1 and @div2 and  v_cnt_cd between @cen1 and @cen2  and  v_circle between @circle1 and @circle2 and  V_Zone between @Zone1 and @Zone2  ) ";
                    execute_non_query(query,
                         Parameter("@soc1", g_soccodeFrom),
                         Parameter("@soc2", g_soccodeTo),
                         Parameter("@cen1", centerfrom),
                         Parameter("@cen2", centerTo),
                         Parameter("@vill1", vill1),
                         Parameter("@vill2", Vill2),
                         Parameter("@grower1", grower1),
                         Parameter("@grower2", grower2),
                         Parameter("@circle1", circle1),
                         Parameter("@circle2", circle2),
                         Parameter("@div1", div1),
                         Parameter("@div2", div2),
                         Parameter("@Zone1", Zone1),
                         Parameter("@Zone2", Zone2)
                         );
                }
            }
            catch (Exception ex)
            {
                
            }
        }
    }
}


