using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
    public class ModeUpdationReport:comman.Comman
    {

        public System.Data.DataTable getIssuedModeData(string FromDt, string ToDt)
        {
            string data = get_text_data("Select UnitName from Unit where UnitID=1");
            return get_data_set("with data(v_code,md_name,v_name,PM_PV,PM_NV,NewMode,g_code,g_name,g_father,PM_UP_DATE,g_Uni_Code) as ( Select v_code,md_name,v_name,PM_PV,PM_NV,(Select md_name from Mode where md_code=PM_NV)NewMode,g_code,g_name,g_father,PM_UP_DATE,g_Uni_Code from LOG_PURCHYMODIFICATION join  issued on IS_NO=PM_INDNO join Grower on  g_vill=IS_VILL and g_code=IS_GROW join Village on v_code=IS_VILL join Mode on PM_PV=md_code where PM_ACTION='Mode' ) Select   v_code 'Village Code',v_name 'Village Name',g_code 'Grower Code',g_name 'Grower Name',g_father 'Grower Father',PM_PV 'Previous Mode',md_name 'Previous Mode Name' ,PM_NV 'New Mode',NewMode 'NewModeName',g_Uni_Code 'Unicode','" + data + "' 'Unit Name',convert(varchar,PM_UP_DATE,103) as dd from data  where PM_PV!=PM_NV and convert(varchar,PM_UP_DATE,103) between '" + FromDt + "' and '" + ToDt + "' group by v_code,v_name,g_code,g_name,g_father,PM_PV,PM_NV,g_Uni_Code,md_name,NewMode,convert(varchar,PM_UP_DATE,103) ").Tables[0];
        }

        public System.Data.DataTable getIssuedCategData(string FromDt, string ToDt)
        {
            string data = get_text_data("Select UnitName from Unit where UnitID=1");
            return get_data_set("with data(v_code,name,v_name,PM_PV,PM_NV,NewCateg,g_code,g_name,g_father,PM_UP_DATE,g_Uni_Code) as ( Select v_code,Name,v_name,PM_PV,PM_NV, (Select Name from Cane_type where Code=(case when PM_NV>10 then PM_NV/10 else PM_NV end))NewCateg, g_code,g_name,g_father,PM_UP_DATE,g_Uni_Code from  LOG_PURCHYMODIFICATION join  issued on IS_NO=PM_INDNO  join Grower on  g_vill=IS_VILL and g_code=IS_GROW join  Village on v_code=IS_VILL join Cane_type on (case when PM_PV>10 then PM_PV/10 else PM_PV end) =Code where PM_ACTION='Categ'  ) Select   v_code 'Village Code',v_name 'Village Name',g_code 'Grower Code',g_name 'Grower Name',g_father 'Grower Father',PM_PV 'Previous Mode', name 'Previous Mode Name' ,PM_NV 'New Mode',NewCateg 'NewModeName',g_Uni_Code 'Unicode','" + data + "' 'Unit Name', convert(varchar,PM_UP_DATE,103) as dd from data  where PM_PV!=PM_NV and convert(varchar,PM_UP_DATE,103) between '" + FromDt + "' and '" + ToDt + "' group by v_code,v_name,g_code,g_name,g_father,PM_PV,PM_NV,g_Uni_Code,name,NewCateg,convert(varchar,PM_UP_DATE,103) ").Tables[0];
        }
    }
}
