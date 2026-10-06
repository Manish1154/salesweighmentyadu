using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Activity
{
    public class DisplayCdf:comman.Comman
    {
        public string getSocietyName(string code)
        {
            return get_text_data("Select so_name from SOCIETY where so_code=@code", Parameter("@code", code));
        }
        public string get_CentreName(string soc, string code)
        {
            return get_text_data("Select c_name from Centre where c_code=@code and c_soc_cd=@soc", Parameter("@code", code), Parameter("@soc", soc));
        }
        public DataRow get_single_record(string code, DateTime date, string SheetNo, string calno)
        {
            string query = "Select cr_CentreCode, cr_SocCode,CONVERT(nvarchar,cr_Date,103) cr_Date, cr_CalNo, cr_SheetNo, cr_SerialNo, cr_ERIndentQty, cr_GRIndentQty, cr_RRIndentQty, cr_EPIndentQty, cr_GPIndentQty, cr_RPIndentQty, cr_ERIssuedQty, cr_GRIssuedQty, cr_RRIssuedQty, cr_EPIssuedQty, cr_GPIssuedQty, cr_RPIssuedQty, cr_IssuedNoCarts, cr_IssuedNoTrolly from CDF_Req where cr_CalNo=@calno and cr_CentreCode=@code and cr_SheetNo=@sheetno and CONVERT(nvarchar,cr_Date,103)=@date";
            return get_data_row(query, Parameter("@calno", calno), Parameter("@code", code), Parameter("@sheetno", SheetNo), Parameter("@date", (date.Day.ToString().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year));
        }
        public DataSet getData()
        {
            string Query = "Select cr_SocCode, cr_CentreCode ,CONVERT(nvarchar,cr_Date,103) cr_Date,cr_calno, cr_SheetNo, cr_ERIndentQty, cr_GRIndentQty, cr_RRIndentQty from CDF_Req order by cr_Date desc ";
            return get_data_set(Query);
        }

        public DataSet getDataBySoc(string soc)
        {
            string Query = "Select cr_SocCode, cr_CentreCode ,CONVERT(nvarchar,cr_Date,103) cr_Date,cr_calno, cr_SheetNo, cr_ERIndentQty, cr_GRIndentQty, cr_RRIndentQty from CDF_Req where  cr_SocCode=@soc  order by cr_Date desc ";
            return get_data_set(Query,Parameter("@soc",soc));
        }

        public DataSet getDataBySoc_cnt(string soc, string centre)
        {
            string Query = "Select cr_SocCode, cr_CentreCode ,CONVERT(nvarchar,cr_Date,103) cr_Date,cr_calno, cr_SheetNo, cr_ERIndentQty, cr_GRIndentQty, cr_RRIndentQty from CDF_Req where cr_SocCode=@soc  and cr_CentreCode=@centre  order by cr_Date desc ";
            return get_data_set(Query, Parameter("@soc", soc), Parameter("@centre", centre));
        }

        public DataSet getDataBySoc_cnt_dt(string soc, string centre, string date)
        {
            string Query = "Select cr_SocCode, cr_CentreCode ,CONVERT(nvarchar,cr_Date,103) cr_Date,cr_calno, cr_SheetNo, cr_ERIndentQty, cr_GRIndentQty, cr_RRIndentQty from CDF_Req where cr_SocCode=@soc  and cr_CentreCode=@centre and CONVERT(nvarchar,cr_Date,103)=@date  order by cr_Date desc ";
            return get_data_set(Query, Parameter("@soc", soc), Parameter("@centre", centre), Parameter("@date", date));
        }

        public DataSet getDataBySoc_cnt_dt_cal(string soc, string centre, string date, string calno)
        {
            string Query = "Select cr_SocCode, cr_CentreCode ,CONVERT(nvarchar,cr_Date,103) cr_Date,cr_calno, cr_SheetNo, cr_ERIndentQty, cr_GRIndentQty, cr_RRIndentQty from CDF_Req where cr_SocCode=@soc  and cr_CentreCode=@centre and CONVERT(nvarchar,cr_Date,103)=@date and cr_calno=@calno  order by cr_Date desc ";
            return get_data_set(Query, Parameter("@soc", soc), Parameter("@centre", centre), Parameter("@date", date), Parameter("@calno", calno));
        }
    }
}
