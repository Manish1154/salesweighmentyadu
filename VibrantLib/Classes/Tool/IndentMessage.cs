using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Tool
{
  public  class IndentMessage:comman.Comman
    {
        
        public DataTable getIndentData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2,DateTime dtFrom,DateTime dtTo)
        {
            string Q = "Select IS_NO 'Indent No',v_code Village,v_name 'Village Name',g_code Grower,g_name 'Grower Name',g_father Father,g_phone Phone,c_code Centre,c_name 'Centre Name',IS_IS_DT'Issued Date',IS_DS_DT'Dispatch Date' from Issued join Village on v_code=IS_VILL join Grower on g_vill=IS_VILL and g_code=IS_GROW join Centre on c_code=IS_CENTRE where len(g_phone)=10 and IS_MSG_FLAG=0 and CONVERT(date,IS_DS_DT) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2    AND  g_vill IN   (SELECT v_code FROM Village WHERE v_soc_cd between @soc1 and @soc2 and      v_cnt_cd between @cen1 and @cen2)";
            return get_data_set(Q,
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),
                Parameter("@grower1", grower1),
                Parameter("@grower2", grower2)     
                ).Tables[0];
        }

        public bool updateIndentMessageFlag(string indentNo)
        {
            return execute_non_query("Update issued set IS_MSG_FLAG=1 where IS_NO="+indentNo+"");

        }

        public DataTable getWeighmentData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, DateTime dtFrom, DateTime dtTo)
        {
            string Q = "Select M_NUMBER 'Mill Purchy Number',M_IND_NO 'Indent No',v_code Village,v_name 'Village Name',g_code Grower,g_name 'Grower Name',g_father Father,g_phone Phone,M_categ Categ,(M_GROSS-M_TARE-M_JOONA)FinalWt,M_PurDate M_DATE,M_amount Amount  from MILL_PUR  join Village on v_code=M_VILL  join Grower on g_code=M_GROW and g_vill=M_VILL  where len(g_phone)=10 and M_MsgStatus=0 and CONVERT(date,M_DATE) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2    AND   v_soc_cd between @soc1 and @soc2 and v_cnt_cd between @cen1 and @cen2";
            return get_data_set(Q,
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),
                Parameter("@grower1", grower1),
                Parameter("@grower2", grower2)
                ).Tables[0];
        }
        public bool updateWeighmentMessageFlag(string Code)
        {
            return execute_non_query("Update MILL_PUR set M_MsgStatus=1 where M_NUMBER='"+Code+"'");
        }
        
        public DataTable getPaymentData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, DateTime dtFrom, DateTime dtTo)
        {
            string Q = "Select v_code Village,v_name 'Village Name',g_code Grower,g_name 'Grower Name',g_father Father,g_phone Phone,sum(P_PrPurPAYAMT)Amount,P_PAY_DATE 'Pay Date',P_DATE_FR 'Advice From',P_DATE_TO 'Advice To' from Payment  join Village on v_code=P_VILL_CD  join Grower on g_code=P_GRO_CD and g_vill=P_VILL_CD  where len(g_phone)=10 and P_MsgStatus=0 and CONVERT(date,P_DATE_FR) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'  and CONVERT(date,P_DATE_TO) between '" + dtFrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'  and g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2    AND   v_soc_cd between @soc1 and @soc2 and v_cnt_cd between @cen1 and @cen2 group by v_code,v_name,g_code,g_name,g_father,g_phone,P_PAY_DATE,P_DATE_FR,P_DATE_TO order by v_code,g_code,P_DATE_FR,P_DATE_TO";
            return get_data_set(Q,
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),
                Parameter("@grower1", grower1),
                Parameter("@grower2", grower2)
                ).Tables[0];
        }
        public bool updatePaymentMessageFlag(DateTime AdviceFrom,DateTime AdviceTo,string Vill,string Grow)
        {
            return execute_non_query("Update Payment set P_MsgStatus=1 where convert(date,P_DATE_FR)='" + AdviceFrom.ToString("MM/dd/yyy") + "' and convert(date,P_DATE_TO)='" + AdviceTo.ToString("MM/dd/yyy") + "' and P_VILL_CD="+Vill+" and P_GRO_CD="+Grow+"");
        }
    }
}
