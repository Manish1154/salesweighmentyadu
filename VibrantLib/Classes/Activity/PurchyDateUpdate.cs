using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Activity
{
    public class PurchyDateUpdate:comman.Comman
    {
        public DataRow getPurchyData(string Purchyno)
        {
            string query = "Select v_code,v_name,g_code,g_name,g_father,convert(varchar,IS_DS_DT,105)BringingDt from Issued join Grower on IS_VILL=g_vill and IS_GROW=g_code  join Village  on v_code=g_vill where  IS_NO=@code and IS_STATUS=0 and (Is_date_Update is null or Is_date_Update=01/01/1900)";
            return get_data_row(query, Parameter("@code", Purchyno));
        }

        public DataRow CheckGrower(string pno, string growcode,string vill)
        {
            return get_data_row("Select g_name,g_father from grower where g_vill=@vill and g_code=@grow and exists (select 1 from Issued where is_no=@isno and is_vill=@vill and is_grow=@grow)", Parameter("@vill", vill), Parameter("@grow", growcode), Parameter("@isno", pno));
        }

        public bool UpdatePurchy(string pno, DateTime dt)
        {
            return execute_non_query("update ISSUED set Is_date_Update=getdate(), IS_DS_DT=@dt,IS_up_by='" + Constr.currentuser + "',IS_up_Date=GETDATE() where IS_NO=@isno", Parameter("@pno", pno), Parameter("@isno", pno), Parameter("@dt", dt.ToString("MM/dd/yyyy")));
        }
    }
}
