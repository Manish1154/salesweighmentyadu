using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace VibrantLib.Classes
{
    public class PressMudQuery
    {

        public DataTable PMDetail(DateTime BFDate, DateTime BToDate, DateTime DFDate, DateTime DToDate, bool isChek, bool isLifted)
        {
            string Condition = "";
            if (isChek == true)
            {
                Condition += "and pd_status=6";
            }
            else
            {
                Condition += "and pd_status!=6";
            }
            if (isLifted == true)
            {
                Condition += " and oth_gross > 0 and oth_tare > 0 ";
            }
            if (BFDate != new DateTime())
            {
                Condition += " and CAST(pd_ent_dt AS DATE) Between'" + BFDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (BToDate != new DateTime())
            {
                Condition += " and '" + BToDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (DFDate != new DateTime())
            {
                Condition += " and CAST(pd_delv_dt AS DATE) Between'" + DFDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (BToDate != new DateTime())
            {
                Condition += " and '" + DToDate.ToString("dd/MMM/yyyy") + "'";
            }

            string q = @"select pd_token, pd_grow, g_name, g_father, pd_vill, v_name, pd_pm_qty, pd_status, pd_status_desc, Format(pd_delv_dt, 'dd-Mon-yyyy')pd_delv_dt
        ,Format(pd_ent_dt,'dd-Mon-yyyy')pd_ent_dt,ISNULL(sum(oth_gross-oth_tare),0)lftQty, Format(oth_tare_date,'dd-Mon-yyyy')oth_tare_date from
        Pressmud_Dtl LEFT OUTER JOIN other_cane on oth_pm_refno=pd_token join vib_grower on pd_grow = g_code and pd_vill = g_vill
        join vib_village on pd_vill = v_code where 1 =1 " + Condition;
            q += " GROUP by pd_token,pd_grow,g_name,g_father,pd_vill,v_name, pd_pm_qty,pd_status,pd_status_desc,pd_delv_dt,pd_ent_dt,oth_tare_date order by pd_ent_dt,pd_delv_dt,pd_token";

            return oracle.OracleDb.get_Table(q, Constr.constr);
        }


        public DataTable PMSummary(DateTime BFDate, DateTime BToDate, DateTime DFDate, DateTime DToDate, bool isChek, bool isLifted)
        {
            string Condition = "";

            if (isChek == true)
            {
                Condition += "and pd_status=6";
            }
            else
            {
                Condition += "and pd_status!=6";
            }
            if (isLifted == true)
            {
                Condition += " and oth_gross > 0 and oth_tare > 0 ";
            }
            if (BFDate != new DateTime())
            {
                Condition += " and cast(pd_ent_dt AS DATE) Between'" + BFDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (BToDate != new DateTime())
            {
                Condition += " and '" + BToDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (DFDate != new DateTime())
            {
                Condition += " and CAST(pd_delv_dt AS DATE) Between'" + DFDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (BToDate != new DateTime())
            {
                Condition += " and '" + DToDate.ToString("dd/MMM/yyyy") + "'";
            }
            string q = @"select Format(pd_delv_dt,'DD-Mon-YYYY')pd_delv_dt,
ISNULL(count(pd_token),0)NOS,ISNULL(sum(pd_pm_qty),0)Qty from Pressmud_Dtl LEFT OUTER JOIN other_cane on oth_pm_refno=pd_token where 1 =1  " + Condition;
            q += " GROUP  by  pd_delv_dt order by pd_delv_dt";
            return oracle.OracleDb.get_Table(q, Constr.constr);
        }

    }
}
