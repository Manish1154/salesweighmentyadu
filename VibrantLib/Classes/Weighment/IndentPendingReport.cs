using sql_san;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class IndentPendingReport : comman.Comman
    {

        public System.Data.DataTable GetIndentData(DateTime dtFrom, DateTime dtTo)
        {
            string DateFrom = ((dtFrom.Day.ToString().Trim().Length == 1 ? "0" + dtFrom.Day.ToString() : dtFrom.Day.ToString()) + "/" + (dtFrom.Month.ToString().Trim().Length == 1 ? "0" + dtFrom.Month.ToString() : dtFrom.Month.ToString()) + "/" + dtFrom.Year.ToString());
            string DateTo = ((dtTo.Day.ToString().Trim().Length == 1 ? "0" + dtTo.Day.ToString() : dtTo.Day.ToString()) + "/" + (dtTo.Month.ToString().Trim().Length == 1 ? "0" + dtTo.Month.ToString() : dtTo.Month.ToString()) + "/" + dtTo.Year.ToString());
            string Header = get_text_data("Select UnitName from Unit");
            return get_data_set("Select c_code,c_name,'" + DateFrom + "' as DateFrom, '" + DateTo + "' as DateTo,'" + Header + "' as Header, CONVERT(varchar,IS_DS_DT,103)Date, IssuedToatalCart=sum(case when IS_MODE=1 then 1 else 0 end), IssuedToatalTripler=sum(case when IS_MODE=2 then 1 else 0 end),  IssuedToatalTrolly=sum(case when IS_MODE>=3 then 1 else 0 end),  RecToatalCart=sum(case when IS_MODE=1 and IS_STATUS=5 then 1 else 0 end), RecToatalTripler=sum(case when IS_MODE=2 and IS_STATUS=5 then 1 else 0 end), RecToatalTrolly=sum(case when IS_MODE>=3 and IS_STATUS=5 then 1 else 0 end), RemToatalCart=sum(case when IS_MODE=1 then 1 else 0 end)-sum(case when IS_MODE=1 and IS_STATUS=5 then 1 else 0 end), RemToatalTripler=sum(case when IS_MODE=2 then 1 else 0 end)-sum(case when IS_MODE=2 and IS_STATUS=5 then 1 else 0 end),  RemToatalTrolly=sum(case when IS_MODE>=3 then 1 else 0 end)-sum(case when IS_MODE>=3 and IS_STATUS=5 then 1 else 0 end) from Issued join Centre on c_code=IS_CENTRE where CONVERT(varchar,IS_DS_DT,103) between '" + DateFrom + "' and '" + DateTo + "' group by CONVERT(varchar,IS_DS_DT,103),c_code,c_name order by CONVERT(varchar,IS_DS_DT,103)").Tables[0];
        }
    }
}
