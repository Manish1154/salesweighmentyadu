using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Report
{
    public class LoanReport : comman.Comman
    {

        public System.Data.DataSet getGrowerWiseLoanData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, DateTime dtFrom, DateTime dtTo, string LoanTypeFrom, string LoanTypeTo)
        {
            string DateFrom = dtFrom.Year.ToString() + "-" + (dtFrom.Month.ToString().Trim().Length == 1 ? "0" + dtFrom.Month.ToString() : dtFrom.Month.ToString()) + "-"+(dtFrom.Day.ToString().Trim().Length == 1 ? "0" + dtFrom.Day.ToString() : dtFrom.Day.ToString());
            string DateTo = dtTo.Year.ToString() + "-" + (dtTo.Month.ToString().Trim().Length == 1 ? "0" + dtTo.Month.ToString() : dtTo.Month.ToString()) + "-" + (dtTo.Day.ToString().Trim().Length == 1 ? "0" + dtTo.Day.ToString() : dtTo.Day.ToString());            
            string Header = get_text_data("Select UnitName from Unit");
            string q = "Select '" + Header + "' 'Header','" + dtFrom.ToString("dd/MM/yyyy") + "' 'DateFrom','" + dtTo.ToString("dd/MM/yyyy") + "' 'DateTo',so_code,SO_NAME,v_code,v_name,g_code,g_name,g_father,LT_LoanTCode 'LoanTypeCode',LT_LoanTName 'LoanTypeName',sum(Lo_Amount)'Loan Amount',sum(Lo_RecAmount)'Rec. Amount',(sum(Lo_Amount)-sum(Lo_RecAmount))'Balance' from grower join Loan on Lo_VillCode=g_vill and Lo_GrowerCode=g_code join Village on v_code=g_vill left outer join Society on SO_CODE=g_soc_cd left outer join LoanType on LT_LoanTCode=Lo_Type where LT_LoanTCode between " + LoanTypeFrom + " and " + LoanTypeTo + " and CONVERT(date,Lo_LoanDate) between '" + DateFrom + "' and '" + DateTo + "' and  g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2    AND  g_vill IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ) group by so_code,SO_NAME,v_code,v_name,g_code,g_name,g_father,LT_LoanTCode,LT_LoanTName order by v_code,g_code";
            return get_data_set(q,
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),
                Parameter("@grower1", grower1),
                Parameter("@grower2", grower2),
                Parameter("@circle1", circle1),
                Parameter("@circle2", circle2),
                Parameter("@div1", div1),
                Parameter("@div2", div2),
                Parameter("@Zone1", Zone1),
                Parameter("@Zone2", Zone2)
                );
        }

        public System.Data.DataSet getLoanSummeryData(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, DateTime dtFrom, DateTime dtTo, string LoanTypeFrom, string LoanTypeTo)
        {
            string DateFrom = dtFrom.Year.ToString() + "-" + (dtFrom.Month.ToString().Trim().Length == 1 ? "0" + dtFrom.Month.ToString() : dtFrom.Month.ToString()) + "-" + (dtFrom.Day.ToString().Trim().Length == 1 ? "0" + dtFrom.Day.ToString() : dtFrom.Day.ToString());
            string DateTo = dtTo.Year.ToString() + "-" + (dtTo.Month.ToString().Trim().Length == 1 ? "0" + dtTo.Month.ToString() : dtTo.Month.ToString()) + "-" + (dtTo.Day.ToString().Trim().Length == 1 ? "0" + dtTo.Day.ToString() : dtTo.Day.ToString());
            string Header = get_text_data("Select UnitName from Unit");
            string SocietyLoanType = getSocietyLoanType();
            string q = "Select '" + Header + "' 'Header','" + dtFrom.ToString("dd/MM/yyyy") + "' 'DateFrom','" + dtTo.ToString("dd/MM/yyyy") + "' 'DateTo',so_code,So_name,c_code,c_name,sum(case when Lo_Type  in(" + SocietyLoanType + ") then Lo_Amount else 0 end)'Society Loan',sum(case when Lo_Type  in(" + SocietyLoanType + ") then Lo_RecAmount else 0 end)'Society Loan Rec',(sum(case when Lo_Type  in(" + SocietyLoanType + ") then Lo_Amount else 0 end)-sum(case when Lo_Type  in(" + SocietyLoanType + ") then Lo_RecAmount else 0 end))'Bal Society Loan',sum(case when Lo_Type  not  in(" + SocietyLoanType + ") then Lo_Amount else 0 end)'Mill Loan',sum(case when Lo_Type  not  in(" + SocietyLoanType + ") then Lo_RecAmount else 0 end)'Mill Loan Rec',(sum(case when Lo_Type not in(" + SocietyLoanType + ") then Lo_Amount else 0 end)-sum(case when Lo_Type not in(" + SocietyLoanType + ") then Lo_RecAmount else 0 end))'Bal Mill Loan' from Loan left outer join Village on v_code=Lo_VillCode left outer join Society on SO_CODE=v_soc_cd left outer join Centre on  c_code=v_cnt_cd where Lo_Type between " + LoanTypeFrom + " and " + LoanTypeTo + " and CONVERT(date,Lo_LoanDate) between '" + DateFrom + "' and '" + DateTo + "'  AND  v_Code IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ) group by so_code,So_name,c_code,c_name order by  SO_CODE,c_code";
            return get_data_set(q,
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),                
                Parameter("@circle1", circle1),
                Parameter("@circle2", circle2),
                Parameter("@div1", div1),
                Parameter("@div2", div2),
                Parameter("@Zone1", Zone1),
                Parameter("@Zone2", Zone2)
                );
        }

        private string getSocietyLoanType()
        {
            DataTable dt = get_data_set("Select LT_LoanTCode from LoanType where Lt_loanTypeGroup=2").Tables[0];
            StringBuilder strb=new StringBuilder();
            if (dt != null)
            {
                foreach (DataRow dr in dt.Rows)
                {
                    strb.Append(dr["LT_LoanTCode"].ToString() + ",");
                }
            }
            string Types = strb.ToString();
            if (Types.Length > 0)
            {
                Types = Types.Substring(0, Types.Length - 1);
            }
            return Types;
       }

        public System.Data.DataSet getLoanCheckList(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string grower1, string grower2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, DateTime dtFrom, DateTime dtTo, string LoanTypeFrom, string LoanTypeTo)
        {
            string DateFrom = dtFrom.Year.ToString() + "-" + (dtFrom.Month.ToString().Trim().Length == 1 ? "0" + dtFrom.Month.ToString() : dtFrom.Month.ToString()) + "-"+(dtFrom.Day.ToString().Trim().Length == 1 ? "0" + dtFrom.Day.ToString() : dtFrom.Day.ToString());
            string DateTo = dtTo.Year.ToString() + "-" + (dtTo.Month.ToString().Trim().Length == 1 ? "0" + dtTo.Month.ToString() : dtTo.Month.ToString()) + "-" + (dtTo.Day.ToString().Trim().Length == 1 ? "0" + dtTo.Day.ToString() : dtTo.Day.ToString());            
            string Header = get_text_data("Select UnitName from Unit");
            string q = "Select '" + Header + "' 'Header','" + dtFrom.ToString("dd/MM/yyyy") + "' 'DateFrom','" + dtTo.ToString("dd/MM/yyyy") + "' 'DateTo',v_code,v_name,g_code,g_name,g_father,LT_LoanTCode,LT_LoanTName,u2.u_name 'AppBy',u1.u_name 'EnterBy',Sum(Lo_Amount)Loan,sum(Lo_RecAmount)Rec,Sum(Lo_Amount)-sum(Lo_RecAmount)Bal  from Loan left outer join LoanType on LT_LoanTCode=Lo_Type join Village on v_code=Lo_VillCode left outer join Grower on g_vill=Lo_VillCode and g_code=Lo_GrowerCode left outer join Users u1 on u1.u_code=Lo_cr_by left outer join Users u2 on u2.u_code=Lo_Appby where LT_LoanTCode between " + LoanTypeFrom + " and " + LoanTypeTo + " and  CONVERT(date,Lo_LoanDate) between '" + DateFrom + "' and '" + DateTo + "' and  g_code BETWEEN @grower1 AND @grower2       AND  g_vill BETWEEN @vill1 AND @vill2    AND  g_vill IN                    (SELECT v_code FROM Village WHERE                      v_soc_cd between @soc1 and @soc2                    and       V_DivisionCode between @div1 and @div2         and      v_cnt_cd between @cen1 and @cen2       and        v_circle between @circle1 and @circle2        and         V_Zone between @Zone1 and @Zone2      ) group by v_code,v_name,g_code,g_name,g_father,LT_LoanTCode,LT_LoanTName,u2.u_name,u1.u_name order by v_code,G_code ";
            return get_data_set(q,
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),
                Parameter("@grower1", grower1),
                Parameter("@grower2", grower2),
                Parameter("@circle1", circle1),
                Parameter("@circle2", circle2),
                Parameter("@div1", div1),
                Parameter("@div2", div2),
                Parameter("@Zone1", Zone1),
                Parameter("@Zone2", Zone2)
                );
        }


        public System.Data.DataSet getLoanSummeryData1(string g_soccodeFrom, string g_soccodeTo, string centerfrom, string centerTo, string vill1, string Vill2, string circle1, string circle2, string div1, string div2, string Zone1, string Zone2, DateTime dtFrom, DateTime dtTo, string LoanTypeFrom, string LoanTypeTo)
        {
            string DateFrom = dtFrom.Year.ToString() + "-" + (dtFrom.Month.ToString().Trim().Length == 1 ? "0" + dtFrom.Month.ToString() : dtFrom.Month.ToString()) + "-" + (dtFrom.Day.ToString().Trim().Length == 1 ? "0" + dtFrom.Day.ToString() : dtFrom.Day.ToString());
            string DateTo = dtTo.Year.ToString() + "-" + (dtTo.Month.ToString().Trim().Length == 1 ? "0" + dtTo.Month.ToString() : dtTo.Month.ToString()) + "-" + (dtTo.Day.ToString().Trim().Length == 1 ? "0" + dtTo.Day.ToString() : dtTo.Day.ToString());
            string Header = get_text_data("Select UnitName from Unit");
            string SocietyLoanType = getSocietyLoanType();
            string q = "Select '" + Header + "' 'Header','" + dtFrom.ToString("dd/MM/yyyy") + "' 'DateFrom','" + dtTo.ToString("dd/MM/yyyy") + "' 'DateTo',so_code,So_name,c_code,c_name,isnull(SUM(case when Lo_Type  in(" + SocietyLoanType + ") then LoanAmt else 0 end),0) as SocLoanAmt,isnull(SUM(case when Lo_Type Not in(" + SocietyLoanType + ") then LoanAmt else 0 end),0) as MillLoanAmt ,TotalLoanAmt=ISnull(SUM(LoanAmt),0),isnull(SUM(Amount),0) as DueAmt,PayAmt=(isnull(SUM(Amount),0)-ISnull(SUM(LoanAmt),0)) from View_LoanRecover left outer join View_LoanRecover1 on M_VILL=Lo_villcode and M_GROW=Lo_growercode  where Lo_Type between " + LoanTypeFrom + " and " + LoanTypeTo + " and CONVERT(date,Lo_LoanDate) between '" + DateFrom + "' and '" + DateTo + "'  AND       So_code between @soc1 and @soc2 and V_DivisionCode between @div1 and @div2  and C_code between @cen1 and @cen2 and  v_circle between @circle1 and @circle2 and V_Zone between @Zone1 and @Zone2  AND  lo_VillCode BETWEEN @vill1 AND @vill2   group by so_code,So_name,c_code,c_name order by  SO_CODE,c_code";
            return get_data_set(q,
                Parameter("@soc1", g_soccodeFrom),
                Parameter("@soc2", g_soccodeTo),
                Parameter("@cen1", centerfrom),
                Parameter("@cen2", centerTo),
                Parameter("@vill1", vill1),
                Parameter("@vill2", Vill2),
                Parameter("@circle1", circle1),
                Parameter("@circle2", circle2),
                Parameter("@div1", div1),
                Parameter("@div2", div2),
                Parameter("@Zone1", Zone1),
                Parameter("@Zone2", Zone2)
                );
        }

    }
}
