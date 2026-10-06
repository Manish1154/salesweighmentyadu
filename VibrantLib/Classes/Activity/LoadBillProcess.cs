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
   public class LoadBillProcess:comman.Comman
    {
       public System.Data.DataTable getData(string Loaderfrom, string Loaderto, string centrefrom, string centreto, DateTime dtfrom, DateTime dtTo)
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
           string Query = "sELECT tt_chalanNo,tt_center,tt_loader,tt_netWeight,Rate=(Select ISNULL(c_ld_rt,0) from Centre where c_code=tt_center),(tt_netWeight*(Select ISNULL(c_ld_rt,0) from Centre where c_code=tt_center))Amt,round((tt_netWeight*(Select ISNULL(c_ld_rt,0) from Centre where c_code=tt_center)),0)Rnd_Amt FROM temp_TTare where tt_loadBillPay_Status=0   and tt_center between @cntfrom and @cntto and tt_loader between @ldfrom and @ldto and CONVERT(varchar,tt_date,103) between @dtfrom and @dtto and exists (select 1 from Centre where c_tag=0 and c_code=tt_center) and (Select ISNULL(c_ld_rt,0) from Centre where c_code=tt_center)>0 and not exists(select 1 from LOAD_BILL_PAY where LD_CHLN_NO=tt_chalanNo )";
           return get_data_set(Query, Parameter("@ldfrom", Loaderfrom), Parameter("@ldto", Loaderto), Parameter("@cntfrom", centrefrom), Parameter("cntto", centreto), Parameter("@dtfrom", Dtfrom), Parameter("@dtto", Dtto)).Tables[0];
       }
       //public string saveLoaderBill(DataTable dt,string ChalanNo)
       //{
       //    String Status = "";
       //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
       //    {
       //        ////connection.Open();
       //         SqlTransaction tran = connectionpool.sqlpool[ConIndex].BeginTransaction();
       //         try
       //         {
       //             //// SqlCommand // cmd = new SqlCommand();
       //             //// cmd.Connection = connection;
       //             ////cmd.Transaction = tran;
       //             ////cmd.CommandType = CommandType.StoredProcedure;
       //             SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
       //             execute_non_query(tran,"LoaderBill_Process",
       //             Parameter("@tblLoaderBill", dt),
       //             Parameter("@user", Constr.currentuser),
       //             outCount);                    
                    
       //             Status = outCount.Value.ToString();
                    
       //             string query = "Update temp_TTare set tt_loadBillPay_Status=1 where tt_chalanNo in(" + ChalanNo + ")";
       //             execute_non_query(tran,query);
       //             tran.Commit();
       //         }
       //         catch (Exception ex)
       //         {
       //             tran.Rollback();
       //             Status = "";
       //         }

       //    }
       //    return Status;
       //}

       public DataTable getSummary(string AllChalan)
       {
           string sql = "Select  c.co_code,c.co_name,Count(LD_CHLN_NO)Chalan,SUM(LD_WGT)Wgt,SUM(LD_AMT)Amt from LOAD_BILL_PAY ld join Contract c on ld.LD_LODR_CD=c.co_code where LD_CHLN_NO in(" + AllChalan + ") group by co_code,co_name ";
           return get_data_set(sql).Tables[0];
       }

       public DataTable getReportData(string transfrom, string transto, string centrefrom, string centreto, DateTime dtfrom, DateTime dtTo)
       {
           string Header = get_text_data("Select UnitName from Unit");
           string Q = "Select isnull((Select SUM(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=0 and TD_Ded_Type=1 and TD_Code=co_code),0)Diesel ,isnull((Select SUM(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=0 and TD_Ded_Type=2 and TD_Code=co_code),0)Security ,isnull((Select SUM(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=0 and TD_Ded_Type=3 and TD_Code=co_code),0)Other,'" + Header + "' Header,'" + dtfrom.ToString("dd/MM/yyyy") + "' dtfrom ,'" + dtTo.ToString("dd/MM/yyyy") + "' dtTo , co_CODE tr_code,co_name tr_name,co_father tr_father,c_code,c_name,SUM(tt_netWeight)Qty,isnull(c_ld_rt,0)Rate,Cast((SUM(tt_netWeight)*isnull(c_ld_rt,0)) as decimal(10,2))Amount from TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE join Contract on co_code=tt_loader  where tt_LoadBillPay_Status=0  and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and co_CODE between " + transfrom + " and " + transto + " and c_CODE between " + centrefrom + " and " + centreto + " group by co_CODE,co_name,co_father,c_code,c_name,c_ld_rt";
           return get_data_set(Q).Tables[0];
       }
    }
}
