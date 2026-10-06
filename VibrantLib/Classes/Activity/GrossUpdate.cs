using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class GrossUpdate : comman.Comman
    {

        public System.Data.DataRow getGrossData(string Code)
        {
            return get_data_row("select v_code,v_name,g_code,g_name,g_father,vr_code,vr_name,c_code,c_name,md_code,md_name,ct.Code,ct.Name,G_GrossWt,G_BillNo,G_IndentNo,G_TokenNo,G_Trolly,g.G_Cr_Date from Gross G join Cane_type M on M.Code=G.G_CaneCategory join Village v on v.v_code=G.G_VillCode join Grower gr on gr.g_vill=g.G_VillCode and gr.g_code=g.G_GrowerCode join Variety vr on vr.vr_code=G.G_Variety join Centre  on c_code=G.G_TokCentre join Mode  on md_code=G.G_ModSupp join Cane_type ct on ct.Code=G.G_CaneCategory where G_IndentNo=@code",Parameter("@code",Code));
        }

        public string getVarietyName(string vrcode, string CaneType)
        {
            return get_text_data("Select vr_name from Variety where vr_code=@vrcode and vr_cane_type=@CaneType and vr_Lock=0", Parameter("@vrcode", vrcode), Parameter("@CaneType", CaneType));
        }

        public bool UpdateGross(string Indent, string CaneType, string variety)
        {
            return execute_non_query("Update Gross set G_CaneCategory=@CaneType,G_Variety=@variety,G_up_by='" + Constr.currentuser + "',G_UP_Date=GETDATE() where G_IndentNo=@indent", Parameter("@indent", Indent), Parameter("@CaneType", CaneType), Parameter("@variety", variety));           
        }
    }
}
