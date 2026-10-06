using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
    public class PlantingReport : comman.Comman
    {

        public System.Data.DataTable getPlantingReport(string CircleFrom, string CircleTo, string VillFrom, string VillTo, DateTime dtFrom, DateTime dtTo,string VarietyFrom,string VarietyTo,string DivisionFrom,string DivisionTo,string Category,string Sowing,bool FidDate)
        {
            string Hed =get_text_data("Select UnitName from Unit");
            string sec = get_text_data("Select isnull(numaricvalue,0) from Parameters where id=7");
            string tds = get_text_data("Select isnull(numaricvalue,0) from Parameters where id=8");
            StringBuilder strb = new StringBuilder();
            strb.Append("Select sec=" + sec + ",tds=" + tds + ",'Header'='" + Hed + "', pl_LineNo,pl_Sheet_no,P.pl_villCode,pl_grower,g_name,g_father,v_name,vr_code,vr_name,vr_Cane_Type,Name,pl_date,pl_Area,pl_SowingType,pl_Crop,Crp.Cr_Name as CropName,Ci.CR_CODE,Ci.CR_NAME,UC.u_code,UC.u_name ,V_DivisionCode,Div_Name,UD.u_code as DivIncCode,UD.u_name as DivIncName,PGCount.VillGCount,sm_Code,sm_Name from Planting P join Grower on g_vill=P.pl_villCode and g_code=P.pl_grower join Village on v_code=P.pl_villCode join Division on Div_Code=V_DivisionCode join Variety on vr_code=P.pl_Variety join CIRCLE Ci on Ci.CR_CODE=v_circle join Users UC on UC.u_code=Ci.CR_OFFICER join Cane_type on Code=vr_Cane_Type join Users UD on UD.u_code=Div_OfficerCode join CROP Crp on Crp.Cr_Code=pl_Crop join ShowingMethod on sm_Code=P.pl_SowingMat join View_PlantingGrowerCount PGCount on  PGCount.pl_villCode=P.pl_villCode  where   Ci.CR_CODE between " + CircleFrom + " and " + CircleTo + " and   V_Code between " + VillFrom + " and " + VillTo + " and vr_code between " + VarietyFrom + " and " + VarietyTo + " and V_DivisionCode between " + DivisionFrom + " and " + DivisionTo + " ");
            if(FidDate)
            {
                strb.Append("  and CONVERT(date,pl_Cr_Date) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'");
            }
            else
            {
                strb.Append("  and CONVERT(date,pl_date) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' ");
            }
            if (Category.ToUpper()!="ALL")
            {
                strb.Append("  and Name='" + Category + "'");
            }
            if (Sowing.ToUpper()!="ALL")
            {
                strb.Append("  and pl_SowingType='"+Sowing+"'");
            }
            strb.Append("  order by Ci.CR_CODE,pl_villCode,P.pl_LineNo");
            return get_data_set(strb.ToString()).Tables[0];
        }
    }
}
