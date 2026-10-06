using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class LoadBill : comman.Comman
    {
        public System.Data.DataTable getLoader(string Loadfrom, string Loadto, string centrefrom, string centreto, DateTime dtfrom, DateTime dtTo)
        {
            string Q = "Select  co_code,co_name,co_father,co_phone_no from TTare join Contract on co_code=tt_loader join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE  where tt_LoadBillPay_Status=0  and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and co_code between " + Loadfrom + " and " + Loadto + " and c_CODE between " + centrefrom + " and " + centreto + " group by co_code,co_name,co_father,co_phone_no";
            return get_data_set(Q).Tables[0];
        }
        public string getHeader()
        {
            return get_text_data("Select UnitName from Unit");
        }
        public string getTotalDeduction(string LoadCode, DateTime dtfrom, DateTime dtTo)
        {
            return get_text_data("Select ISNULL((Select sum(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=0 and CONVERT(date,TD_Date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' and TD_Code=" + LoadCode + "),0)Deduction");
        }
        public string getTotalBill(string LoadCode, DateTime dtfrom, DateTime dtTo, string centrefrom, string centreto)
        {
            return get_text_data("with Data(Amount) as ( Select (SUM(tt_netWeight)*isnull(c_ld_rt,0))Amount from  TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE join Contract c on co_CODE=tt_loader  where tt_LoadBillPay_Status=0 and tt_loader=" + LoadCode + " and c_CODE between " + centrefrom + " and " + centreto + " and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'   group by c_code,c_name,c_ld_rt ) Select cast(isnull(SUM(Amount),0) as decimal(18,2))Total from Data");
        }

        public System.Data.DataTable getCentreWise(string LoaderCode, DateTime dtfrom, DateTime dtTo, string centrefrom, string centreto)
        {
            return get_data_set("Select c_code,c_name,SUM(tt_netWeight)tt_netWeight,isnull(c_ld_rt,0)c_ld_rt,cast(SUM(tt_netWeight)*isnull(c_ld_rt,0) as decimal(18,2))Amount from TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE where tt_LoadBillPay_Status=0 and tt_loader=" + LoaderCode + " and c_CODE between " + centrefrom + " and " + centreto + " and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' group by c_code,c_name, c_ld_rt").Tables[0];
        }
        public System.Data.DataTable getDeductionDeatils(string Loader, DateTime dtfrom, DateTime dtTo)
        {
            return get_data_set("Select DT_Name,(TD_Amount-TD_Rec_Amount)Amount from Deduction join DeductionType on TD_Ded_Type=DT_ID where (TD_Amount-TD_Rec_Amount)>0 and TD_Is_Trans=0       and CONVERT(date,TD_Date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'       and TD_Code=" + Loader + "").Tables[0];
        }

        public bool RecoverDeduction(string Loader, DateTime dtfrom, DateTime dtTo)
        {
            return execute_non_query("Update Deduction set TD_Rec_Amount=TD_Amount where TD_Is_Trans=0      and CONVERT(date,TD_Date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'         and TD_Code=" + Loader + " and (TD_Amount-TD_Rec_Amount)>0");
        }

        public bool UpdateLoaderPayStatus(string Loader, DateTime dtfrom, DateTime dtTo, string centrefrom, string centreto)
        {
            string q = "Update TTare set tt_LoadBillPay_Status=1 from TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE where tt_loader=" + Loader + " and c_CODE between " + centrefrom + " and " + centreto + " and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'";
            return execute_non_query(q);
        }

        public string getTDSPercent()
        {
            return get_text_data("Select isnull(numaricvalue,0)numaricvalue from Parameters where id=8");
        }

        public string getSecPercent()
        {
            return get_text_data("Select isnull(numaricvalue,0)numaricvalue from Parameters where id=7");
        }

        public bool InsertLoadBill(DateTime dtfrom, DateTime dtTo, string p, decimal netwt, decimal SecD, decimal TDSDed, decimal OtherDed, decimal TotalBill, decimal Rem, decimal Amount)
        {
            string Q = "insert into LoaderBill( LB_DATE_FROM, LB_DATE_TO, LB_LO_CODE, LB_FINAL_WT, LB_SEC, LB_TDS, LB_OTHER, LB_BILL_AMOUNT, LB_PAY_AMOUNT, LB_PAY_RAMOUNT, LB_CR_BY, LB_CR_DATE) values('" + dtfrom.ToString("MM/dd/yyyy") + "', '" + dtTo.ToString("MM/dd/yyyy") + "', '" + p + "','" + netwt + "' ,  '" + SecD + "', '" + TDSDed + "' , '" + OtherDed + "' ,  '" + TotalBill + "',  '" + Rem + "', '" + Amount + "','" + Constr.currentuser + "',getdate()) ";
            return execute_non_query(Q);
        }
    }
}
