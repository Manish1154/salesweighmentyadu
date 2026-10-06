using System;
using System.Data;

namespace VibrantLib.Classes
{
    public class OtherWeightQuery
    {
        public DataTable TokenNoWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel)
        {
            string DateField = " CAST(oth_token_date AS DATE) ";
            string Condition = "";
            if (ReportDt == 1)
            {
                DateField = " CAST(oth_rpt_date AS DATE) ";
            }
            if (!IsIncludeCancel)
            {
                Condition = " AND OTH_CANCEL=0";
            }

            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser
from VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "' " + Condition + " order by oth_no ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable ItemWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel)
        {
            string DateField = " CAST(oth_token_date AS DATE) ";
            if (ReportDt == 1)
            {
                DateField = " CAST(oth_rpt_date AS DATE) ";
            }
            string Condition = "";
            if (!IsIncludeCancel)
            {
                Condition = " AND OTH_CANCEL=0";
            }
            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser
from VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "'  " + Condition + " order by IT_CODE,oth_token_date,oth_no ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable DateWiseItemWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel)
        {
            string DateField = " CAST(oth_token_date AS DATE) ";
            if (ReportDt == 1)
            {
                DateField = " CAST(oth_rpt_date AS DATE) ";
            }
            string Condition = "";
            if (!IsIncludeCancel)
            {
                Condition = " AND OTH_CANCEL=0";
            }
            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser
from VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "'   " + Condition + "  order by oth_token_date, IT_CODE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable PendingDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel)
        {
            string DateField = " CAST(oth_token_date AS DATE) ";
            if (ReportDt == 1)
            {
                DateField = " CAST(oth_rpt_date AS DATE) ";
            }
            string Condition = "";
            if (!IsIncludeCancel)
            {
                Condition = " AND OTH_CANCEL=0";
            }
            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser
from VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "' and (oth_tare=0 or oth_gross=0)   " + Condition + "  order by oth_no";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable Summary(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel)
        {
            string DateField = " CAST(oth_token_date AS DATE) ";
            if (ReportDt == 1)
            {
                DateField = " CAST(oth_rpt_date AS DATE) ";
            }
            string Condition = "";
            if (!IsIncludeCancel)
            {
                Condition = " AND OTH_CANCEL=0";
            }
            string q = @"select IT_CODE,IT_DESC
,Format(oth_token_date,'DD/MM/YYYY')token_date,cast(oth_token_date as date)oth_token_date
,count(*)TVEH
,sum(case when oth_gross>0 then 1 else 0 end)AG
,sum(case when oth_tare>0 then 1 else 0 end)AT
,sum(case when (oth_tare=0 or oth_gross=0) then 1 else 0 end) PW
,sum(case when (oth_tare>0 and oth_gross>0) then 1 else 0 end) CW
,sum(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW
,(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType
from VIB_OTHER_CANE left outer join  VIB_OTHER_ITEM on oth_item=it_code
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "'    " + Condition + "    group by IT_CODE,IT_DESC , Format(oth_token_date, 'DD/MM/YYYY') ,(CASE WHEN OTH_WMNT_TYPE = 1 THEN 'Outward' ELSE 'Inward' end) , oth_token_date order by oth_token_date, IT_CODE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
    }
}
