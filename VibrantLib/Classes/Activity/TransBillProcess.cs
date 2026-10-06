using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Activity
{
    public class TransBillProcess : comman.Comman
    {
        public System.Data.DataTable getData(string transfrom, string transto, string centrefrom, string centreto, DateTime dtfrom, DateTime dtTo)
        {
            string Day = "", Month = "", Year = "";
            Day = (dtfrom.Day.ToString().Length == 1 ? "0" + dtfrom.Day.ToString() : dtfrom.Day.ToString());
            Month = (dtfrom.Month.ToString().Length == 1 ? "0" + dtfrom.Month.ToString() : dtfrom.Month.ToString());
            Year = dtfrom.Year.ToString();
            string Dtfrom = Day + "/" + Month + "/" + Year;
            Day = Month = Year = "";
            Day = (dtTo.Day.ToString().Length == 1 ? "0" + dtTo.Day.ToString() : dtTo.Day.ToString());
            Month = (dtTo.Month.ToString().Length == 1 ? "0" + dtTo.Month.ToString() : dtTo.Month.ToString());
            Year = dtTo.Year.ToString();
            string Dtto = Day + "/" + Month + "/" + Year;
            string Query = "sELECT tt_chalanNo,tt_center,tt_trans,tt_netWeight,Rate=(Select ISNULL(c_tp_rt,0) from Centre where c_code=tt_center),(tt_netWeight*(Select ISNULL(c_tp_rt,0) from Centre where c_code=tt_center))Amt,round((tt_netWeight*(Select ISNULL(c_tp_rt,0) from Centre where c_code=tt_center)),0)Rnd_Amt FROM temp_TTare where tt_TransBillPay_Status=0  and tt_center between @cntfrom and @cntto  and tt_trans between @transfrom and @transto and CONVERT(varchar,tt_date,103) between @dtfrom and @dtto and exists (select 1 from Centre where c_tag=0 and c_code=tt_center) and (Select ISNULL(c_tp_rt,0) from Centre where c_code=tt_center)>0 and not exists(select 1 from TRANS_BILL_PAY where TP_CHLN_NO=tt_chalanNo )";
            return get_data_set(Query, Parameter("@transfrom", transfrom), Parameter("@transto", transto), Parameter("@cntfrom", centrefrom), Parameter("cntto", centreto), Parameter("@dtfrom", Dtfrom), Parameter("@dtto", Dtto)).Tables[0];
        }

        //public string saveTransBill(DataTable dt,string ChalanNo)
        //{
        //    String Status = "";
        //    // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        //connection.Open();
        //            SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {                    
        //            // SqlCommand // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            //cmd.Transaction = tran;
        //            //cmd.CommandType = CommandType.StoredProcedure;
        //            SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
        //            execute_Procedure("TransBill_Process",
        //            Parameter("@tblTransBill", dt),
        //            Parameter("@user", Constr.currentuser),
        //            outCount);
                    
        //            Status = outCount.Value.ToString();
        //            // cmd = new SqlCommand();
        //            // cmd.Connection = connection;
        //            //cmd.Transaction = tran;
        //            //cmd.CommandType = CommandType.Text;
        //            string query = "Update temp_TTare set tt_TransBillPay_Status=1 where tt_chalanNo in(" + ChalanNo + ") ";
        //            execute_non_query(sqlTran, query);
        //            sqlTran.Commit();
        //        }
        //        catch (Exception ex)
        //        {
        //            sqlTran.Rollback();
        //            Status = "";
        //        }
        //    }
        //    return Status;
        //}

        public DataTable getSummary(string AllChalan)
        {
            string sql = "Select  TP_TRANS_CD,t.TR_NAME,Count(TP_CHLN_NO)Chalan,SUM(TP_WGT)Wgt,SUM(TP_AMT)Amt from TRANS_BILL_PAY tp join Transporter t on tp.TP_TRANS_CD=t.TR_CODE where TP_CHLN_NO in(" + AllChalan + ") group by TP_TRANS_CD,t.TR_NAME ";
            return get_data_set(sql).Tables[0];
        }

        public DataTable getReportData(string transfrom, string transto, string centrefrom, string centreto, DateTime dtfrom, DateTime dtTo)
        {
            string Header = get_text_data("Select UnitName from Unit");
            string Q = "Select isnull((Select SUM(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=1 and TD_Ded_Type=1 and TD_Code=TR_CODE),0)Diesel ,isnull((Select SUM(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=1 and TD_Ded_Type=2 and TD_Code=TR_CODE),0)Security ,isnull((Select SUM(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=1 and TD_Ded_Type=3 and TD_Code=TR_CODE),0)Other,'" + Header + "' Header,'" + dtfrom.ToString("dd/MM/yyyy") + "' dtfrom ,'" + dtTo.ToString("dd/MM/yyyy") + "' dtTo , TR_CODE,TR_NAME,tr_father,c_code,c_name,SUM(tt_netWeight)Qty,isnull(c_tp_rt,0)Rate,Cast((SUM(tt_netWeight)*isnull(c_tp_rt,0)) as decimal(10,2))Amount from TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE join Transporter on TR_CODE=tt_trans  where tt_TransBillPay_Status=0  and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and TR_CODE between " + transfrom + " and " + transto + " and c_CODE between " + centrefrom + " and " + centreto + " group by TR_CODE,TR_NAME,tr_father,c_code,c_name,c_tp_rt";
            return get_data_set(Q).Tables[0];
        }

        public DataTable getDeductionData(string transfrom, string transto, DateTime dtfrom, DateTime dtTo)
        {
            string Q = "Select DT_ID,DT_Name,TD_Code,sum(TD_Amount-TD_Rec_Amount)DedAmount from Deduction left outer join DeductionType on TD_Ded_Type= DT_ID where TD_Code between " + transfrom + " and " + transto + " and convert(date,TD_Date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'   group by DT_ID,DT_Name,TD_Code having sum(TD_Amount-TD_Rec_Amount)>0";
            return get_data_set(Q).Tables[0];
        }
    }
}
