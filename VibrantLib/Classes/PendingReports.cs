using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;

namespace VibrantLib.Classes
{
    public class PendingReports
    {
        public DataTable CentreToken(DateTime FDate, DateTime ToDate)
        {
            string Condition = "";
            if (FDate != new DateTime())
            {
                Condition += " CAST(TT_Date AS DATE) Between'" + FDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (ToDate!=new DateTime())
            {
                Condition += " and '" + ToDate.ToString("dd/MMM/yyyy") + "'";
            }
           
            string query = @"select tt_no,Format(TT_Date,'dd/MM/yyyy')TT_Date,TT_Time,tt_cnt,c_name,tt_truck,TT_CHLN,TT_CCLERK
from vib_t_token  left outer join vib_centre on c_code=TT_cnt where " + Condition+ " order by TT_DATE_TIME";
            return oracle.OracleDb.get_Dataset(query, Constr.constr).Tables[0];
           
        }
        public DataTable GateCane(string Mode,DateTime FDate, DateTime ToDate)
        {
            string Condition = "";
            if (FDate != new DateTime())
            {
                Condition += " cast(Gr_Date as date) Between'" + FDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (ToDate != new DateTime())
            {
                Condition += " and '" + ToDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (Mode.Length > 0 && Mode!="0")
            {
                Condition += " and gr_mode="+Mode;
            }
            string query = @"select GR_No,Format(Gr_Date,'dd/MM/yyyy')Gr_Date, Gr_Time,Gr_vill,v_name,gr_growr,g_name,
gr_indno, gr_token,Format(GR_t_DT,'dd/MM/yyyy')GR_t_DT,GR_T_TM,gr_mode,md_name,gr_opr,gr_qty from
vib_gross LEFT OUTER join vib_village on v_code = gr_vill left outer join vib_grower on g_code = gr_growr
and g_vill = Gr_vill left outer join vib_modes on md_code = gr_mode Where " + Condition + " ORDER BY GR_DATE_TIME"; 
            return oracle.OracleDb.get_Dataset(query, Constr.constr).Tables[0];
        }
        public DataTable GrosPending(string Mode, DateTime FDate, DateTime ToDate)
        {
            string Condition = "";
          
            if (FDate != new DateTime())
            {
                Condition += " CAST(Tk_Date AS DATE) Between'" + FDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (ToDate != new DateTime())
            {
                Condition += " and '" + ToDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (Mode.Length > 0 && Mode!="0")
            {
                Condition += " and tk_mode=" + Mode;
            }
            string query = @"select Tk_no,FORMAT(Tk_Date,'dd/MM/yyyy')Tk_Date,Tk_Time,tk_vill,v_name,tk_grower,g_name,tk_indno,tk_mode,md_name,tk_opr,tk_card_no 
from vib_token LEFT OUTER join vib_village on v_code = tk_vill left outer join vib_grower on g_code = tk_grower
and g_vill = tk_vill left outer join vib_modes on md_code =tk_mode where " + Condition+ " ORDER BY TK_DATE_TIME";
            return oracle.OracleDb.get_Dataset(query, Constr.constr).Tables[0];
        }
      
        public DataTable CentreTP(DateTime FDate, DateTime ToDate)
        {
            string Condition = "";

            if (FDate != new DateTime())
            {
                Condition += " and CAST(t_g_date AS DATE) Between'" + FDate.ToString("dd/MMM/yyyy") + "'";
            }
            if (ToDate != new DateTime())
            {
                Condition += " and '" + ToDate.ToString("dd/MMM/yyyy") + "'";
            }
           
            string query = @"select T_GETPASS,Format(t_g_date,'dd/MM/yyyy')T_G_DATE,T_TRUCK,T_GROSS ,T_CHALLAN,T_G_CLERK,t_tOKEN,Format(T_DATE,'dd/MM/yyyy')T_DATE,t_time,T_CENTRE,C_NAME FROM 
VIB_TRUCKDAT JOIN VIB_CENTRE ON C_CODE = T_CENTRE where t_tare = 0 " + Condition+ " ORDER BY T_GR_DATE_TIME";
            return oracle.OracleDb.get_Dataset(query, Constr.constr).Tables[0];
        }
    }
}
