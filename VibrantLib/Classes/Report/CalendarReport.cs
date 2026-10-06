using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Report
{
    public class CalendarReport : Comman
    {
        public DataSet get_Report_Data(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        {
            string query = "select * from CalenderPrint where g_code BETWEEN @grower1 AND @grower2                      AND  v_code BETWEEN @vill1 AND @vill2                                                                      AND  v_code IN                                                                                              (SELECT v_code FROM Village WHERE                                                                          v_soc_cd between @soc1 and @soc2                                                                           and                                                                                                        V_DivisionCode between @div1 and @div2                                                                          and                                                                                                    v_cnt_cd between @cen1 and @cen2                                                                               and                                                                                                   v_circle between @circle1 and @circle2   and  V_Zone between @Zone1 and @Zone2 ) order by v_code,g_code";
            return get_data_set(query, Parameter("@grower1", grower1.Trim()),
                                       Parameter("@grower2", grower2.Trim()),
                                       Parameter("@vill1", vill1.Trim()),
                                       Parameter("@vill2", Vill2.Trim()),
                                       Parameter("@div1", div1.Trim()),
                                       Parameter("@div2", div2.Trim()),
                                       Parameter("@soc1", g_soccodeFrom.Trim()),
                                       Parameter("@soc2", g_soccodeTo.Trim()),
                                       Parameter("@cen1", centerfrom.Trim()),
                                       Parameter("@cen2", centerTo.Trim()),
                                       Parameter("@circle1", circle1.Trim()),
                                       Parameter("@circle2", circle2.Trim()),
                                       Parameter("@Zone1", Zone1.Trim()),
                                       Parameter("@Zone2", Zone2.Trim())
                );

        }

        public DataSet get_VillageGrower(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2)
        {
            string query = "Select  *  from CalenderPrintVillGrower where I_GROW BETWEEN @grower1 AND @grower2                      AND  I_VILL BETWEEN @vill1 AND @vill2                                                                      AND  I_VILL IN                                                                                              (SELECT v_code FROM Village WHERE                                                                          v_soc_cd between @soc1 and @soc2                                                                           and                                                                                                        V_DivisionCode between @div1 and @div2                                                                          and                                                                                                    v_cnt_cd between @cen1 and @cen2                                                                               and                                                                                                   v_circle between @circle1 and @circle2   and  V_Zone between @Zone1 and @Zone2 )  order by I_VILL,I_GROW";
            return get_data_set(query, Parameter("@grower1", grower1.Trim()),
                                       Parameter("@grower2", grower2.Trim()),
                                       Parameter("@vill1", vill1.Trim()),
                                       Parameter("@vill2", Vill2.Trim()),
                                       Parameter("@div1", div1.Trim()),
                                       Parameter("@div2", div2.Trim()),
                                       Parameter("@soc1", g_soccodeFrom.Trim()),
                                       Parameter("@soc2", g_soccodeTo.Trim()),
                                       Parameter("@cen1", centerfrom.Trim()),
                                       Parameter("@cen2", centerTo.Trim()),
                                       Parameter("@circle1", circle1.Trim()),
                                       Parameter("@circle2", circle2.Trim()),
                                       Parameter("@Zone1", Zone1.Trim()),
                                       Parameter("@Zone2", Zone2.Trim())
                );

        }

        public int getMaxFTn()
        {
            string text = get_text_data("Select top 1 S_Cal_FTN from Season");
            int ftn;
            int.TryParse(text, out ftn);
            return ftn;
        }
        public int getMaxCol()
        {
            string text = get_text_data("Select top 1 S_Cal_Col from Season");
            int col;
            int.TryParse(text, out col);
            return col;
        }

        VibrantLib.Classes.Season sea = new Season();
        public DataTable GetPreCalendarReport(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2,string RAT,string AUT,string PLA,string ECode,string GCode,string RCode)
        {
            string Hed = sea.GetUnitName();
            string query = "Select P.Vill,v_name,P.Grow,g_name,g_father,g_cnt_cd,c_name,g_TT,md_name,g_bquota,g_t_bond,ToTBQuota,g_phone1,g_Uni_Code,b_code,b_name,g_accnum,MB_Code,MB_Name,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+ECode+" THEN Purchy ELSE 0 END) ErPur,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+ECode+" THEN Purchy ELSE 0 END) EPPur,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+GCode+" THEN Purchy ELSE 0 END) GrPur,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+GCode+" THEN Purchy ELSE 0 END) GPPur,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+RCode+" THEN Purchy ELSE 0 END) RrPur,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+RCode+" THEN Purchy ELSE 0 END) RPPur,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+ECode+" THEN gb.FinalArea ELSE 0 END) ErArea,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+ECode+" THEN gb.FinalArea ELSE 0 END) EPArea,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+GCode+" THEN gb.FinalArea ELSE 0 END) GrArea,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+GCode+" THEN gb.FinalArea ELSE 0 END) GPArea,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+RCode+" THEN gb.FinalArea ELSE 0 END) RrArea,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+RCode+" THEN gb.FinalArea ELSE 0 END) RPArea,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+ECode+" THEN gb.Bond ELSE 0 END) ErSatta,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+ECode+" THEN gb.Bond ELSE 0 END) EPSatta,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+GCode+" THEN gb.Bond ELSE 0 END) GrSatta,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+GCode+" THEN gb.Bond ELSE 0 END) GPSatta,SUM(CASE WHEN  P.Category="+RAT+" and P.CaneType="+RCode+" THEN gb.Bond ELSE 0 END) RrSatta,SUM(CASE WHEN  P.Category="+PLA+" and P.CaneType="+RCode+" THEN gb.Bond ELSE 0 END) RPSatta,Hed='"+Hed+"' from View_PreCalPrint P join GrowerBond gb on gb.Vill=P.vill and gb.Grow=P.grow and gb.Category=P.Category and gb.CaneType=P.CaneType where  v_soc_cd between " + g_soccodeFrom + " and " + g_soccodeTo + " and V_Zone between " + Zone1 + " and " + Zone2 + " and V_DivisionCode   between " + div1 + " and " + div2 + " and g_cnt_cd between " + centerfrom + " and " + centerTo + " and v_circle between " + circle1 + " and " + circle2 + "  and P.Vill between " + vill1 + " and " + Vill2 + "  and P.Grow between " + grower1 + " and " + grower2 + "   group by P.Vill,v_name,P.Grow,g_name,g_father,g_cnt_cd,c_name,g_TT,md_name,g_bquota,g_t_bond,ToTBQuota,g_phone1,g_Uni_Code,b_code,b_name,g_accnum,MB_Code,MB_Name";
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
                ).Tables[0];
        }

        public DataTable GetCenetype()
        {
            return get_data_set("Select code,Name from Cane_type ").Tables[0];
        }
    }
}
