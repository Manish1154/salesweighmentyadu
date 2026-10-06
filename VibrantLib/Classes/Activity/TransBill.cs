using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class TransBill : comman.Comman
    {
        public System.Data.DataTable getTransporter(string transfrom, string transto, string centrefrom, string centreto, DateTime dtfrom, DateTime dtTo)
        {
            string Q = "Select  TR_CODE,TR_NAME,tr_father,TR_PHONE from TTare join Transporter on TR_CODE=tt_trans join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE  where tt_TransBillPay_Status=0  and cast(tt_date as date) between '" + dtfrom.ToString("MM/dd/yyyy") + "' and '" + dtTo.ToString("MM/dd/yyyy") + "' and TR_CODE between " + transfrom + " and " + transto + " and c_CODE between " + centrefrom + " and " + centreto + " group by TR_CODE,TR_NAME,tr_father,TR_PHONE";
            return get_data_set(Q).Tables[0];
        }
        public string getHeader()
        {
            return get_text_data("Select UnitName from Unit");
        }
        public string getTotalDeduction(string TransCode, DateTime dtfrom, DateTime dtTo)
        {
            return get_text_data("Select ISNULL((Select sum(TD_Amount-TD_Rec_Amount) from Deduction where TD_Is_Trans=1    and CONVERT(date,TD_Date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'      and TD_Code=" + TransCode + "),0)Deduction");
        }
        public string getTotalBill(string TransCode, DateTime dtfrom, DateTime dtTo, string centrefrom, string centreto)
        {
            return get_text_data("with Data(Amount) as ( Select (SUM(tt_netWeight)*isnull(c_tp_rt,0))Amount from  TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE join Transporter on TR_CODE=tt_trans  where tt_TransBillPay_Status=0 and tt_trans=" + TransCode + " and c_CODE between " + centrefrom + " and " + centreto + " and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'   group by c_code,c_name,c_tp_rt ) Select cast(isnull(SUM(Amount),0) as decimal(18,2))Total from Data");
        }

        public System.Data.DataTable getCentreWise(string TransCode, DateTime dtfrom, DateTime dtTo, string centrefrom, string centreto)
        {
            return get_data_set("Select c_code,c_name,SUM(tt_netWeight)tt_netWeight,isnull(c_tp_rt,0)c_tp_rt,cast(SUM(tt_netWeight)*isnull(c_tp_rt,0) as decimal(18,2))Amount from TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE where tt_TransBillPay_Status=0 and tt_trans=" + TransCode + " and c_CODE between " + centrefrom + " and " + centreto + " and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "' group by c_code,c_name, c_tp_rt").Tables[0];
        }
        public System.Data.DataTable getDeductionDeatils(string TransCode, DateTime dtfrom, DateTime dtTo)
        {
            return get_data_set("Select DT_Name,(TD_Amount-TD_Rec_Amount)Amount from Deduction join DeductionType on TD_Ded_Type=DT_ID where (TD_Amount-TD_Rec_Amount)>0    and CONVERT(date,TD_Date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'        and TD_Is_Trans=1 and TD_Code=" + TransCode + "").Tables[0];
        }

        public bool RecoverDeduction(string Trans, DateTime dtfrom, DateTime dtTo)
        {
            return execute_non_query("Update Deduction set TD_Rec_Amount=TD_Amount where TD_Is_Trans=1     and CONVERT(date,TD_Date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'          and TD_Code=" + Trans + " and (TD_Amount-TD_Rec_Amount)>0");
        }

        public bool UpdateTransportPayStatus(string TransCode, DateTime dtfrom, DateTime dtTo, string centrefrom, string centreto)
        {
            string q = "Update TTare set tt_TransBillPay_Status=1 from TTare join St_Receipt on ST_NUMBER=tt_chalanNo join Centre on c_code=ST_CODE where tt_trans=" + TransCode + " and c_CODE between " + centrefrom + " and " + centreto + " and convert(date,tt_date) between '" + dtfrom.ToString("yyyy/MM/dd") + "' and '" + dtTo.ToString("yyyy/MM/dd") + "'";
            return execute_non_query(q);
        }

        public string getSecPercent()
        {
            return get_text_data("Select isnull(numaricvalue,0)numaricvalue from Parameters where id=9");
        }

        public bool InsertTransBill(DateTime dtfrom, DateTime dtTo, string p, decimal netwt, decimal SecD, decimal DieselDed, decimal OtherDed, decimal TotalBill, decimal Rem, decimal Amount)
        {           
            string Q = "insert into TransporterBill(TB_DATE_FROM, TB_DATE_TO, TB_TR_CODE, TB_FINAL_WT, TB_SEC, TB_DIESEL, TB_OTHER, TB_BILL_AMOUNT, TB_PAY_AMOUNT, TB_PAY_RAMOUNT, TB_CR_BY, TB_CR_DATE) values('" + dtfrom.ToString("MM/dd/yyyy") + "', '" + dtTo.ToString("MM/dd/yyyy") + "', '" + p + "','" + netwt + "' ,  '" + SecD + "', '" + DieselDed + "' , '" + OtherDed + "' ,  '" + TotalBill + "',  '" + Rem + "', '" + Amount + "','" + Constr.currentuser + "',getdate()) ";
            return execute_non_query(Q);
        }
    }
}
