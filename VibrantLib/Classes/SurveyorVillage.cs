using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
   public class SurveyorVillage:Comman
    {
        public SurveyorVillage()
        {
            TableName = "SurveyorVillage";
        }

        public void start(string clerk,string villagecode)
        {
            data.Clear();
            data.Add("sv_Surveyor", clerk);
            data.Add("sv_Vill", villagecode);
            data.Add("sv_cr_by", Constr.currentuser);
            data.Add("sv_up_by", "0");
            data.Add("sv_cr_date", true);
            data.Add("sv_up_date", true);
            data.Add("sv_status", "1");

        }

        public DataTable  GetSurveyorVillage(string SurveyorCode)
        {
            return get_data_set("Select sv_Surveyor 'Surveyor Code',sv_Vill 'Village Code',v_name 'Village Name' from SurveyorVillage join Village on v_code=sv_Vill where sv_Surveyor=@SuvCode", Parameter("SuvCode", SurveyorCode)).Tables[0];
        }

        public DataTable GetDateSurveySupplyReport(string Hed, string SocietyFrom, string SocietyTo, string VillageFrom, string VillageTo, string GrowerFrom, string GrowerTO, string cmbCane)
        {
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT g_vill,g_code,g_name,g_father,V_name,V_soc_cd,So_Name,So_YIELD,variety,Categ,PRACD,PRAName,ghVrCode,ghVrName,ghCatCode,ghCatName,isnull(Area,0) as Area,SupVrCode,SupVrName,SupCatCode,SupCatName,isnull(SupWt,0) as SupWt,ghPRAcd,ghPRAName,SupPRACd,SupPRAName ,Hed='" + Hed + "' from View_SurveySupplyReport where v_soc_cd between " + SocietyFrom + " and " + SocietyTo + " and g_vill between " + VillageFrom + " and " + VillageTo + " and g_code between " + GrowerFrom + " and " + GrowerTO + " ");
            if (cmbCane == "Surveyed and supplying cane")
            {
                strb.Append("  and g_code  in (Select gh_grow from Gashti where gh_vill=g_vill and gh_grow=g_code ) and g_code in (Select M_GROW from MILL_PUR where M_VILL=g_vill and M_GROW=g_code )");
            }
            else if (cmbCane == "Surveyed but not supplying")
            {
                strb.Append(" and g_code not in (Select M_GROW from MILL_PUR where M_VILL=g_vill and M_GROW=g_code ) and isnull(Area,0)>0");
            }
            else if (cmbCane == "Supplying but not surveyed")
            {
                strb.Append(" and g_code not in (Select gh_grow from Gashti where gh_vill=g_vill and gh_grow=g_code ) and isnull(SupWt,0)>0");
            }
            else if (cmbCane == "No surveyed and No Supplying")
            {
                strb.Append("  and g_code not in (Select gh_grow from Gashti where gh_vill=g_vill and gh_grow=g_code ) and g_code not in (Select M_GROW from MILL_PUR where M_VILL=g_vill and M_GROW=g_code ) ");
            }
            strb.Append("  group by g_vill,g_code,g_name,g_father,V_name,V_soc_cd,So_Name,So_YIELD,variety,Categ,PRACD,PRAName,ghVrCode,ghVrName,ghCatCode,ghCatName,isnull(Area,0),SupVrCode,SupVrName,SupCatCode,SupCatName,isnull(SupWt,0) ,ghPRAcd,ghPRAName,SupPRACd,SupPRAName  order by g_vill,g_code");
            return get_data_set(strb.ToString()).Tables[0];
        }

    }
}
