using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace VibrantLib.Classes.Report
{
    public class SurveyReport :comman.Comman
    {
        public DataTable SurveyorWiseSurveyReport(string SocietyFrom,string SocietyTO,string VillFrom ,string VillTO,string SurveyorFrom,string SurveyorTO,DateTime DateFrom,DateTime DateTO)
        {
            string UnitName = get_text_data("Select UnitName from Unit");
            return get_data_set("SELECT distinct(gh_id),gh_plvill as gh_vill,v_name,gh_sup_cd,u_name,v_soc_cd,SO_NAME,gh_pl_rt,At_Name,vr_Cane_Type,Name,gh_area,gh_ent_date,gh_grow,'UnitName'='" + UnitName + "','DateFromTo'='" + DateFrom.ToString("dd/MM/yyyy") + "'+ 'TO' +'" + DateTO.ToString("dd/MM/yyyy") + "','VillGrow'=CONVERT(varchar,gh_plvill)+CONVERT(varchar,gh_grow)  FROM view_surveyerwisesurvey where gh_ent_date between '" + DateFrom.ToString("MM/dd/yyyy") + "' and '" + DateTO.ToString("MM/dd/yyyy") + "' and  v_soc_cd between " + SocietyFrom + " and " + SocietyTO + " and gh_plvill between " + VillFrom + " and " + VillTO + " and gh_sup_cd between " + SurveyorFrom + " and " + SurveyorTO + " group by v_soc_cd,gh_plvill,gh_grow,v_name,gh_sup_cd,u_name,SO_NAME,gh_pl_rt,At_Name,vr_Cane_Type,Name,gh_area,gh_ent_date,gh_id").Tables[0];
        }

        public DataTable CategoryVarietyWiseSurveyReport(string SocietyFrom, string SocietyTO,string FromDivision,string ToDivision,string FromCircle,string ToCircle, string VillFrom, string VillTO, string SurveyorFrom, string SurveyorTO,string CategoryName,string FromVariety,string ToVariety,string PlantRatoon, DateTime DateFrom, DateTime DateTO)
        {
            string UnitName = get_text_data("Select UnitName from Unit");
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT distinct(gh_id),gh_pl_rt,At_Name,vr_Cane_Type,Name,vr_code,vr_name,gh_area,'UnitName'='" + UnitName + "','DateFromTo'='" + DateFrom.ToString("dd/MM/yyyy") + "'+ 'TO' +'" + DateTO.ToString("dd/MM/yyyy") + "'  FROM View_CategoryVarietyWiseReport where gh_ent_date between '" + DateFrom.ToString("MM/dd/yyyy") + "' and '" + DateTO.ToString("MM/dd/yyyy") + "' and  v_soc_cd between " + SocietyFrom + " and " + SocietyTO + " and V_DivisionCode between " + FromDivision + " and " + ToDivision + " and v_circle between " + FromCircle + " and " + ToCircle + "  and gh_plvill between " + VillFrom + " and " + VillTO + " and gh_sup_cd between " + SurveyorFrom + " and " + SurveyorTO + "  and vr_code between " + FromVariety + " and " + ToVariety + "  ");
            if(CategoryName.ToUpper()!="ALL")
            {
                strb.Append(" and Name='" + CategoryName + "' ");
            }
            if(PlantRatoon.ToUpper()!="ALL")
            {
                strb.Append(" and At_Name='" + PlantRatoon + "'");
            }
            strb.Append("  order by vr_Cane_Type,Name,vr_code,vr_name");
            return get_data_set(strb.ToString()).Tables[0];

        }
    }
}
