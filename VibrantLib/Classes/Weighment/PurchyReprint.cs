using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
   public class PurchyReprint:comman.Comman
    {

       public System.Data.DataRow getIndentData(string Code)
       {
           return get_data_row("Select v_code,v_name from MILL_PUR  join Village on v_code=M_VILL  where M_IND_NO=@code", Parameter("@code", Code));
       }

       public DataRow getGrowerName(string indent, string grow)
       {
           return get_data_row("Select g_code,g_name,g_father from MILL_PUR  join grower  on g_vill=M_VILL and g_code=M_GROW where g_code=@code and M_IND_NO=@ind ", Parameter("@code", grow), Parameter("@ind", indent));
       }

       public string getMNumber(string code)
       {
           return get_text_data("Select M_NUMBER from MILL_PUR Where M_IND_NO=@code", Parameter("@code", code));
       }

       public string getCentreName(string centre, string chalan)
       {
           return get_text_data("Select c_name from Centre join St_Receipt on c_code=ST_CODE where ST_NUMBER=@chalan and c_code=@Ccode", Parameter("@Ccode", centre), Parameter("@chalan", chalan));
       }

       public string CheckChalan(string Chalan)
       {
           return get_text_data("Select tt_TareSlipNo from TTare where tt_chalanNo=@chalan", Parameter("@chalan", Chalan));
       }

       public bool UpdateReprintStartus(string M_Number)
       {
          return execute_non_query("Update MILL_PUR set M_Reprint=(isnull(M_Reprint,0)+1) where M_NUMBER="+M_Number+"");
       }

       public string GetUserName(string ChallanNo)
       {
           return get_text_data("Select U_name from Users where u_code=(Select tt_cr_by from TTare where tt_chalanNo=" + ChallanNo + ")");
       }

    }
}
