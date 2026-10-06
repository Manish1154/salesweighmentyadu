using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Report
{
    public class khatauni : Comman
    {
        public DataSet get_report_data(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2,string Member)
        {
            string query = "";
            query = @"select * from View_gashti_precalender where 
                    (so_code between @fromsoc and @tosoc) and 
                    (Z_CODE between @fromzone and @tozone) and 
                    (Div_Code between @fromdivision and @todivision) and 
                    (v_cnt_cd between @fromcentre and @tocentre) and 
                    (CR_CODE between @fromcircle and @tocircle) and 
                    (gh_vill between @fromvillage and @tovillage) and 
                    (g_code between @fromgrower and @togrower)  ";
            if (Member.ToUpper() == "MEMBER")
            {
                query += "  and G_MEMBER=0";
            }
            else if (Member.ToUpper() == "NON MEMBER")
            {
                query += "  and G_MEMBER=1";
            }
            query += "  order by g_name,g_code";
            return get_data_set(query, Parameter("@fromgrower", grower1.Trim()),
                                       Parameter("@togrower", grower2.Trim()),
                                       Parameter("@fromvillage", vill1.Trim()),
                                       Parameter("@tovillage", Vill2.Trim()),
                                       Parameter("@fromdivision", div1.Trim()),
                                       Parameter("@todivision", div2.Trim()),
                                       Parameter("@fromsoc", g_soccodeFrom.Trim()),
                                       Parameter("@tosoc", g_soccodeTo.Trim()),
                                       Parameter("@fromcentre", centerfrom.Trim()),
                                       Parameter("@tocentre", centerTo.Trim()),
                                       Parameter("@fromcircle", circle1.Trim()),
                                       Parameter("@tocircle", circle2.Trim()),
                                       Parameter("@fromzone", Zone1.Trim()),
                                       Parameter("@tozone", Zone2.Trim())
                );
        }
        public DataSet get_report_data(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, bool gasti, string Member, string varietyfrom, string varietyto, string category, string showing)
        {
            string query = "";
            query = @"select * from View_gashti_precalender where 
                    (so_code between @fromsoc and @tosoc) and 
                    (Z_CODE between @fromzone and @tozone) and 
                    (Div_Code between @fromdivision and @todivision) and 
                    (v_cnt_cd between @fromcentre and @tocentre) and 
                    (CR_CODE between @fromcircle and @tocircle) and 
                    (gh_plvill between @fromvillage and @tovillage) and 
                    (g_code between @fromgrower and @togrower) and (gh_vrcd  between @fromvariety and @tovariety)  ";
            if (Member.ToUpper() == "MEMBER")
            {
                query += "  and G_MEMBER=0";
            }
            else if (Member.ToUpper() == "NON MEMBER")
            {
                query += "  and G_MEMBER=1";
            }
            if (showing.ToUpper() == "PLANT")
            {
                query += "  and PL_PRTFLAG=0";
            }
            else if (showing.ToUpper() == "RATOON")
            {
                query += "  and PL_PRTFLAG=1";
            }
            else if (showing.ToUpper() == "Autumn")
            {
                query += "  and PL_PRTFLAG=9";
            }
            else if (showing.ToUpper() == "Ratoon + Autumn")
            {
                query += "  and PL_PRTFLAG in(1,9)";
            }
            if (category == "Early")
            {
                query += "  and vr_Cane_Type=1";
            }
            else if (category == "General")
            {
                query += "  and vr_Cane_Type=2";
            }
            else if (category == "Rejected")
            {
                query += "  and vr_Cane_Type=3";
            }
           
            query += "  order by g_name,g_code";
            return get_data_set(query, Parameter("@fromgrower", grower1.Trim()),
                                       Parameter("@togrower", grower2.Trim()),
                                       Parameter("@fromvillage", vill1.Trim()),
                                       Parameter("@tovillage", Vill2.Trim()),
                                       Parameter("@fromdivision", div1.Trim()),
                                       Parameter("@todivision", div2.Trim()),
                                       Parameter("@fromsoc", g_soccodeFrom.Trim()),
                                       Parameter("@tosoc", g_soccodeTo.Trim()),
                                       Parameter("@fromcentre", centerfrom.Trim()),
                                       Parameter("@tocentre", centerTo.Trim()),
                                       Parameter("@fromcircle", circle1.Trim()),
                                       Parameter("@tocircle", circle2.Trim()),
                                       Parameter("@fromzone", Zone1.Trim()),
                                        Parameter("@tozone", Zone2.Trim()),
                                        Parameter("@fromvariety", varietyfrom.Trim()),
                                       Parameter("@tovariety", varietyto.Trim())
                                      
                );
        }


        public DataSet get_report_data(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, bool gasti, string Member)
        {
            string query = "";
            query = @"select * from View_gashti_precalender where 
                    (so_code between @fromsoc and @tosoc) and 
                    (Z_CODE between @fromzone and @tozone) and 
                    (Div_Code between @fromdivision and @todivision) and 
                    (v_cnt_cd between @fromcentre and @tocentre) and 
                    (CR_CODE between @fromcircle and @tocircle) and 
                    (gh_plvill between @fromvillage and @tovillage) and 
                    (g_code between @fromgrower and @togrower)  ";
            if (Member.ToUpper() == "MEMBER")
            {
                query += "  and G_MEMBER=0";
            }
            else if (Member.ToUpper() == "NON MEMBER")
            {
                query += "  and G_MEMBER=1";
            }
           
            query += "  order by g_name,g_code";
            return get_data_set(query, Parameter("@fromgrower", grower1.Trim()),
                                       Parameter("@togrower", grower2.Trim()),
                                       Parameter("@fromvillage", vill1.Trim()),
                                       Parameter("@tovillage", Vill2.Trim()),
                                       Parameter("@fromdivision", div1.Trim()),
                                       Parameter("@todivision", div2.Trim()),
                                       Parameter("@fromsoc", g_soccodeFrom.Trim()),
                                       Parameter("@tosoc", g_soccodeTo.Trim()),
                                       Parameter("@fromcentre", centerfrom.Trim()),
                                       Parameter("@tocentre", centerTo.Trim()),
                                       Parameter("@fromcircle", circle1.Trim()),
                                       Parameter("@tocircle", circle2.Trim()),
                                       Parameter("@fromzone", Zone1.Trim()),
                                        Parameter("@tozone", Zone2.Trim())

                );
        }

        public DataSet get_report_data1(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, string Member)
        {
            string query = "";
            query = @"select g_code,g_name,g_father ,gh_no ,gh_srno ,isnull(gh_east,0) gh_east ,isnull(gh_west,0) gh_west ,isnull(gh_north,0) gh_north ,isnull(gh_south,0) gh_south ,isnull(gh_area,0) gh_area ,gh_vrcd ,vr_name ,PL_PRTFLAG ,At_Name ,gh_plvill ,v_name ,gh_sup_cd ,u_name ,md_name ,md_code ,SO_CODE ,SO_NAME ,isnull(SO_YIELD,0) SO_YIELD ,isnull(g_yield,0) g_yield ,prod_percent ,g_phone ,CR_NAME ,CR_CODE ,CR_OFFICER ,circle_office_name ,Div_Code ,Div_Name ,division_user_name ,division_user_code ,Z_CODE ,Z_NAME ,zone_user_code ,zone_user_name ,v_cnt_cd ,c_name ,g_vill 'gh_vill' ,header ,villagename ,g_alt_cn ,alt_centre_name ,g_bquota ,gh_ent_date ,gh_pl_dt ,gh_PERCENT ,G_MEMBER,isnull(g_Uni_Code,0) g_Uni_Code from View_KhatauniNo2 where  
                    (so_code between @fromsoc and @tosoc or so_code is null) and 
                    (Z_CODE between @fromzone and @tozone or Z_CODE is null) and 
                    (Div_Code between @fromdivision and @todivision or Div_Code is null) and 
                    (v_cnt_cd between @fromcentre and @tocentre or v_cnt_cd is null) and 
                    (CR_CODE between @fromcircle and @tocircle or CR_CODE is null) and 
                    (g_vill between @fromvillage and @tovillage or g_vill is null) and 
                    (g_code between @fromgrower and @togrower or g_code is null)  ";
            if (Member.ToUpper() == "MEMBER")
            {
                query += "  and G_MEMBER=0  ";
            }
            else if (Member.ToUpper() == "NON MEMBER")
            {
                query += "  and G_MEMBER=1  and gh_area>0";
            }
            query += "  order by g_name,g_code";
            return get_data_set(query, Parameter("@fromgrower", grower1.Trim()),
                                       Parameter("@togrower", grower2.Trim()),
                                       Parameter("@fromvillage", vill1.Trim()),
                                       Parameter("@tovillage", Vill2.Trim()),
                                       Parameter("@fromdivision", div1.Trim()),
                                       Parameter("@todivision", div2.Trim()),
                                       Parameter("@fromsoc", g_soccodeFrom.Trim()),
                                       Parameter("@tosoc", g_soccodeTo.Trim()),
                                       Parameter("@fromcentre", centerfrom.Trim()),
                                       Parameter("@tocentre", centerTo.Trim()),
                                       Parameter("@fromcircle", circle1.Trim()),
                                       Parameter("@tocircle", circle2.Trim()),
                                       Parameter("@fromzone", Zone1.Trim()),
                                       Parameter("@tozone", Zone2.Trim())
                );
        }
        public DataSet get_report_data1(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, bool gasti, string Member)
        {
            string query = "";
            query = @"select  g_code,g_name,g_father ,gh_no ,gh_srno ,isnull(gh_east,0) ,isnull(gh_west,0) ,isnull(gh_north,0) ,isnull(gh_south,0) ,isnull(gh_area,0) ,gh_vrcd ,vr_name ,PL_PRTFLAG ,At_Name ,gh_plvill ,v_name ,gh_sup_cd ,u_name ,md_name ,md_code ,SO_CODE ,SO_NAME ,isnull(SO_YIELD,0) ,isnull(g_yield,0) ,prod_percent ,g_phone ,CR_NAME ,CR_CODE ,CR_OFFICER ,circle_office_name ,Div_Code ,Div_Name ,division_user_name ,division_user_code ,Z_CODE ,Z_NAME ,zone_user_code ,zone_user_name ,v_cnt_cd 
,c_name ,gh_vill ,header ,villagename ,g_alt_cn ,alt_centre_name ,g_bquota ,gh_ent_date ,gh_pl_dt ,gh_PERCENT ,G_MEMBER from View_KhatauniNo2 where 
                    (so_code between @fromsoc and @tosoc) and 
                    (Z_CODE between @fromzone and @tozone) and 
                    (Div_Code between @fromdivision and @todivision) and 
                    (v_cnt_cd between @fromcentre and @tocentre) and 
                    (CR_CODE between @fromcircle and @tocircle) and 
                    (gh_plvill between @fromvillage and @tovillage) and 
                    (g_code between @fromgrower and @togrower)  ";
            if (Member.ToUpper() == "MEMBER")
            {
                query += "  and G_MEMBER=0";
            }
            else if (Member.ToUpper() == "NON MEMBER")
            {
                query += "  and G_MEMBER=1";
            }
            query += "  order by g_name,g_code";
            return get_data_set(query, Parameter("@fromgrower", grower1.Trim()),
                                       Parameter("@togrower", grower2.Trim()),
                                       Parameter("@fromvillage", vill1.Trim()),
                                       Parameter("@tovillage", Vill2.Trim()),
                                       Parameter("@fromdivision", div1.Trim()),
                                       Parameter("@todivision", div2.Trim()),
                                       Parameter("@fromsoc", g_soccodeFrom.Trim()),
                                       Parameter("@tosoc", g_soccodeTo.Trim()),
                                       Parameter("@fromcentre", centerfrom.Trim()),
                                       Parameter("@tocentre", centerTo.Trim()),
                                       Parameter("@fromcircle", circle1.Trim()),
                                       Parameter("@tocircle", circle2.Trim()),
                                       Parameter("@fromzone", Zone1.Trim()),
                                       Parameter("@tozone", Zone2.Trim())
                );
        }

        public DataRow get_report_sum_data(string query,int grower,int village)
        {
            DataRow dr = null;
            try
            {
                if (query == "")
                {
                    dr = get_data_set("select * from view_gasti_areasum where gh_vill=@village and gh_grow=@grower", Parameter("@grower", grower.ToString()), Parameter("@village", village.ToString())).Tables[0].Rows[0];
                }
                else
                {
                    dr = get_data_set(query, Parameter("@grower", grower.ToString()), Parameter("@village", village.ToString())).Tables[0].Rows[0];
                }
                
            }
            catch
            {
                dr = null;
            }
            return dr;
        }

        public DataRow get_report_sum_data2(int grower, int village)
        {
            DataRow dr = null;
            try
            {
                dr = get_data_set("select * from view_gasti_areasum2 where gh_vill=@village and gh_grow=@grower", Parameter("@grower", grower.ToString()), Parameter("@village", village.ToString())).Tables[0].Rows[0];

            }
            catch
            {
                dr = null;
            }
            return dr;
        }

    }
}
