using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
    public class VillageLadger : comman.Comman
    {
        
        public System.Data.DataTable getReportData(string SocietyFrom, string SocietyTo, string ZoneFrom, string ZoneTo, string DiviFrom, string DiviTo, string CenterFrom, string CenterTo, string VillageFrom, string VillageTo, string CircleFrom, string CircleTo)
        {
            string Header = get_text_data("Select UnitName from Unit");
            string query = "Select '" + Header + "' AS Header,* from View_villageladger     where SO_CODE between " + SocietyFrom + " and " + SocietyTo + "  and   Z_CODE between " + ZoneFrom + " and " + ZoneTo + " and   Div_Code between " + DiviFrom + " and " + DiviTo + "  and CR_CODE between " + CircleFrom + " and " + CircleTo + " and c_code between " + CenterFrom + " and " + CenterTo + " and v_code between " + VillageFrom + " and " + VillageTo + " order by SO_CODE,c_code,v_code ";
            DataTable dt= get_data_set(query).Tables[0];
            return dt;
        }
    }
}
