using sql_san;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
    public class PendingTokenList : comman.Comman
    {
        public System.Data.DataTable getPendingIndent(int Hours, int Minutes)
        {
            string Header = get_text_data("Select UnitName from Unit");
            return get_data_set("Select '" + Header + "' as Header, T_IndentNo,T_TokenNo,T_Shift,T_BillaNo 'Card No',CONVERT(varchar,T_Date1,103)Date,LTRIM(RIGHT(CONVERT(VARCHAR, T_Date1, 100), 7))Time,v_code,v_name,g_code,g_name,g_father,md_name,(DATEDIFF(MINUTE,T_Date1,GETDATE()))/60 'Hour',DATEDIFF(MINUTE,T_Date1,GETDATE())%60 'Minute' from Token t join issued i on t.T_IndentNo=i.IS_NO join Grower g on g.g_code=i.IS_GROW and g.g_vill=i.IS_VILL join Village v on v.v_code=i.IS_VILL join Mode    m on m.md_code=i.IS_MODE where (((DATEDIFF(MINUTE,T_Date1,GETDATE()))/60)>" + Hours.ToString() + ") or (((DATEDIFF(MINUTE,T_Date1,GETDATE()))/60)=" + Hours.ToString() + " and (DATEDIFF(MINUTE,T_Date1,GETDATE())%60)>=" + Minutes.ToString() + ") order by DATEDIFF(MINUTE,GETDATE(),T_Date1)  ").Tables[0];
        }

        public System.Data.DataTable getPendingIndentReciept(int Hours, int Minutes)
        {
            string Header = get_text_data("Select UnitName from Unit");
            return get_data_set("Select '" + Header + "' as Header, tt_TokenNo 'TokenNo',tt_Shift 'Shift',tt_billaNo 'CardNo',CONVERT(varchar,tt_cr_date,103)Date,LTRIM(RIGHT(CONVERT(VARCHAR, tt_cr_date, 100), 7))Time,c.c_code,c.c_name,TR_CODE,TR_NAME,(DATEDIFF(MINUTE,tt_cr_date,GETDATE()))/60 'Hour',DATEDIFF(MINUTE,tt_cr_date,GETDATE())%60 'Minute' from TToken t  join St_Receipt s on t.tt_Challan_No=s.ST_NUMBER join Centre c on s.ST_CODE=c.c_code join Transporter tr on tr.TR_CODE=t.tt_transporter where  (((DATEDIFF(MINUTE,tt_cr_date,GETDATE()))/60)>" + Hours.ToString() + ") or (((DATEDIFF(MINUTE,tt_cr_date,GETDATE()))/60)=" + Hours.ToString() + " and (DATEDIFF(MINUTE,tt_cr_date,GETDATE())%60)>=" + Minutes.ToString() + ") order by DATEDIFF(MINUTE,GETDATE(),tt_cr_date)  ").Tables[0];
        }
    }
}
