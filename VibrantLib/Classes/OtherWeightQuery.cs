using System;
using System.Data;

namespace VibrantLib.Classes
{
    public class OtherWeightQuery
    {
        private readonly string sourceTable;

        public OtherWeightQuery() : this(false)
        {
        }

        public OtherWeightQuery(bool useBackup)
        {
            sourceTable = useBackup ? "dbo.VIB_OTHER_CANE_BACKUP" : "dbo.VIB_OTHER_CANE";
        }

        private static string DoNumberCondition(string doNumber)
        {
            if (string.IsNullOrWhiteSpace(doNumber))
                return "";
            return " AND VIB_OTHER_CANE.OTHER_IGP = N'" + doNumber.Trim().Replace("'", "''") + "'";
        }

        public DataTable Export(string doNumber)
        {
            return oracle.OracleDb.get_Table("select * from " + sourceTable + " AS VIB_OTHER_CANE WHERE 1=1" + DoNumberCondition(doNumber), Constr.constr);
        }

        private static string WeightTypeCondition(int weightType)
        {
            switch (weightType)
            {
                case 0: return "";
                case 1: return " AND OTH_WMNT_TYPE=1";
                case 2: return " AND OTH_WMNT_TYPE=2";
                default: throw new ArgumentOutOfRangeException("weightType");
            }
        }

        public DataTable TokenNoWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType = 0)
        {
            return TokenNoWiseDetail(itemfrom, itemto, dtfrom, dtTo, ReportDt, IsIncludeCancel, weightType, null);
        }

        public DataTable TokenNoWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType, string doNumber)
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
            Condition += WeightTypeCondition(weightType) + DoNumberCondition(doNumber);

            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,VIB_OTHER_CANE.OTHER_IGP,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser,
CASE WHEN OTH_CANCEL<>0 THEN '  CANCELLED' ELSE '' END AS CANCEL_STATUS
from " + sourceTable + @" AS VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "' " + Condition + " order by oth_no ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable ItemWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType = 0)
        {
            return ItemWiseDetail(itemfrom, itemto, dtfrom, dtTo, ReportDt, IsIncludeCancel, weightType, null);
        }

        public DataTable ItemWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType, string doNumber)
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
            Condition += WeightTypeCondition(weightType) + DoNumberCondition(doNumber);
            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,VIB_OTHER_CANE.OTHER_IGP,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser,
CASE WHEN OTH_CANCEL<>0 THEN '  CANCELLED' ELSE '' END AS CANCEL_STATUS
from " + sourceTable + @" AS VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "'  " + Condition + " order by IT_CODE,oth_token_date,oth_no ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable DateWiseItemWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType = 0)
        {
            return DateWiseItemWiseDetail(itemfrom, itemto, dtfrom, dtTo, ReportDt, IsIncludeCancel, weightType, null);
        }

        public DataTable DateWiseItemWiseDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType, string doNumber)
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
            Condition += WeightTypeCondition(weightType) + DoNumberCondition(doNumber);
            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,VIB_OTHER_CANE.OTHER_IGP,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser,
CASE WHEN OTH_CANCEL<>0 THEN '  CANCELLED' ELSE '' END AS CANCEL_STATUS
from " + sourceTable + @" AS VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "'   " + Condition + "  order by oth_token_date, IT_CODE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable PendingDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType = 0)
        {
            return PendingDetail(itemfrom, itemto, dtfrom, dtTo, ReportDt, IsIncludeCancel, weightType, null);
        }

        public DataTable PendingDetail(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType, string doNumber)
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
            Condition += WeightTypeCondition(weightType) + DoNumberCondition(doNumber);
            string q = @"select oth_no,IT_CODE,IT_DESC,oth_truck,VIB_OTHER_CANE.OTHER_IGP,Format(oth_token_date,'dd/MM/yyyy')oth_token_date,Format(oth_gross_date,'dd/MM/yyyy')oth_gross_date,Format(oth_TARE_date,'dd/MM/yyyy')oth_TARE_date,oth_gross,oth_tare,(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW,
(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType,OTH_SUPPLIER,vd_name,oth_token_oper,tokuser.user_name tokuser,grsuser.user_name grossuser,trsuser.user_name tareuser,
CASE WHEN OTH_CANCEL<>0 THEN '  CANCELLED' ELSE '' END AS CANCEL_STATUS
from " + sourceTable + @" AS VIB_OTHER_CANE 
left outer join VIB_OTH_VENDOR on vd_code=OTH_SUPPLIER
left outer join  VIB_OTHER_ITEM on oth_item=it_code
left outer join  VIBusers tokuser on rtrim(ltrim(oth_token_oper))=rtrim(ltrim(tokuser.user_login))
left outer join  VIBusers grsuser on rtrim(ltrim(oth_GROSS_oper))=rtrim(ltrim(grsuser.user_login))
left outer join  VIBusers trsuser on rtrim(ltrim(oth_tare_oper))=rtrim(ltrim(trsuser.user_login))
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "' and (oth_tare=0 or oth_gross=0)   " + Condition + "  order by oth_no";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

        public DataTable Summary(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType = 0)
        {
            return Summary(itemfrom, itemto, dtfrom, dtTo, ReportDt, IsIncludeCancel, weightType, null);
        }

        public DataTable Summary(string itemfrom, string itemto, DateTime dtfrom, DateTime dtTo, int ReportDt, bool IsIncludeCancel, int weightType, string doNumber)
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
            Condition += WeightTypeCondition(weightType) + DoNumberCondition(doNumber);
            string q = @"select IT_CODE,IT_DESC
,Format(oth_token_date,'DD/MM/YYYY')token_date,cast(oth_token_date as date)oth_token_date
,count(*)TVEH
,sum(case when oth_gross>0 then 1 else 0 end)AG
,sum(case when oth_tare>0 then 1 else 0 end)AT
,sum(case when (oth_tare=0 or oth_gross=0) then 1 else 0 end) PW
,sum(case when (oth_tare>0 and oth_gross>0) then 1 else 0 end) CW
,sum(case when (oth_tare>0 and oth_gross>0)  then (oth_gross-oth_tare) else 0 end) NetW
,(CASE WHEN OTH_WMNT_TYPE=1 THEN 'Outward' ELSE 'Inward' end)WtType
from " + sourceTable + @" AS VIB_OTHER_CANE left outer join  VIB_OTHER_ITEM on oth_item=it_code
where IT_CODE between " + itemfrom + " and " + itemto + " and  " + DateField + " Between '" + dtfrom.ToString("dd/MMM/yyyy") + "'  and '" + dtTo.ToString("dd/MMM/yyyy") + "'    " + Condition + "    group by IT_CODE,IT_DESC , Format(oth_token_date, 'DD/MM/YYYY') ,(CASE WHEN OTH_WMNT_TYPE = 1 THEN 'Outward' ELSE 'Inward' end) , oth_token_date order by oth_token_date, IT_CODE ";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }
    }
}
