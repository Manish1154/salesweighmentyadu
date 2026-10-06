using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace VibrantLib.Classes.Report
{
    public  class CenterWiseIndentReport :comman.Comman
    {
        public DataTable GetRecordsToFillCombo(String valuefield, String displayfield, String tablename)
        {
            DataTable dt;
            String sql;
            sql = "select distinct " + displayfield + "," + valuefield + " from " + tablename + " order by " + valuefield + "";
            dt = get_data_set(sql).Tables[0];
            return dt;
        }

        public void FillComboo(String valuefield, String displayfield, String tablename, ComboBox ddl)
        {
            DataTable dt;
            dt = GetRecordsToFillCombo(valuefield, displayfield, tablename);
            ddl.ValueMember = valuefield.Trim();
            ddl.DisplayMember = displayfield.Trim();
            ddl.DataSource = dt;
            if (dt.Rows.Count > 0)
            {
                ddl.SelectedIndex = 0;
            }
        }

        public DataTable GetDateCenterWiseIndentReport(DateTime FromDate,DateTime ToDate,string SocietyFrom,string SocietyTo,string CentreFrom,string CentreTo)
        {
            Season se = new Season();
            string Hed=se.GetUnitName();
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT cr_SocCode,cr_CentreCode,SO_NAME,c_name,cr_Date,cr_CalNo,cr_SheetNo,cr_SerialNo,cr_ERIndentQty,cr_GRIndentQty,cr_RRIndentQty,cr_EPIndentQty,cr_RPIndentQty,cr_GPIndentQty,cr_ERIssuedQty,cr_GRIssuedQty,cr_RRIssuedQty,cr_EPIssuedQty,cr_GPIssuedQty,cr_RPIssuedQty,cr_IssuedNoCarts,cr_IssuedNoTrolly,cr_WAICarts,cr_WAITrolly,cr_WAICartsQty,cr_WAITrollyQty,cr_TPNoOfCarts,cr_TPNoOfTrolly,cr_TPCartQty,cr_TPTrollyQty,'Hed'='"+Hed+"','FromDate'='"+FromDate.ToString("dd/MM/yyyy")+"'+' TO '+'"+ToDate+"' from View_CentreWiseIndentReport where cr_Date between '"+FromDate.ToString("MM/dd/yyyy")+"' and '"+ToDate.ToString("MM/dd/yyyy")+"' ");
            strb.Append(" and cr_SocCode between " + SocietyFrom + " and " + SocietyTo + " and cr_CentreCode between " + CentreFrom + " and " + CentreTo + " ");
            return get_data_set(strb.ToString()).Tables[0];
        }

        public DataTable GetMussanaData(DateTime FromDate,DateTime TODate,string FromCentre,string ToCentre,string Type)
        {
            Season se = new Season();
            string Hed = se.GetUnitName();
            StringBuilder strb = new StringBuilder();
            strb.Append("SELECT IS_DS_DT,IS_SRNO,g_Uni_Code,g_code,g_vill,g_name,g_father,v_name,g_cnt_cd,c_name,IS_FTN,IS_COL,'Type'='"+Type+"','HEd'='"+Hed+"','FromDate'='"+FromDate.ToString("dd/MM/yyyy")+"'+' TO '+'"+TODate.ToString("dd/MM/yyyy")+"' from View_MussannaReport where IS_DS_DT between '" + FromDate.ToString("MM/dd/yyyy") + "' and '" + TODate.ToString("MM/dd/yyyy") + "' and g_cnt_cd between "+FromCentre+" and "+ToCentre+" ");
            return get_data_set(strb.ToString()).Tables[0];
        }
    }
}
