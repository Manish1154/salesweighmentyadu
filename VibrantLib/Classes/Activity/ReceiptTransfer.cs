using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class ReceiptTransfer : comman.Comman
    {
        public string getDate()
        {
            return get_text_data("Select convert(varchar,getdate(),103)");
        }


        public System.Data.DataSet getTTareData(DateTime date)
        {
            string Date = ((date.Day.ToString().Trim().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Trim().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year.ToString());
            return get_data_set("Select tt_BorderCode 'Border',c_name 'Name',sum(ISNULL(tt_grossWeight,0)-ISNULL(tt_tareWeight,0)-ISNULL(tt_joonaWeight,0)) Qty from TTare join Centre on c_code=tt_BorderCode where Convert(varchar,tt_date,103)='" + Date + "' and tt_BorderCode>0 group by tt_BorderCode,c_name");
        }

        public System.Data.DataSet getReceiptData(DateTime date)
        {
            string Date = ((date.Day.ToString().Trim().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Trim().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year.ToString());
            return get_data_set("Select tt_BorderCode 'Border',c_name 'Name',sum(ISNULL(tt_grossWeight,0)-ISNULL(tt_tareWeight,0)-ISNULL(tt_joonaWeight,0)) Qty from Receipt join Centre on c_code=tt_BorderCode where Convert(varchar,tt_date,103)='" + Date + "' and tt_BorderCode>0 group by tt_BorderCode,c_name");
        }

        //public bool TransferDataTTare_Receipt(DateTime date, string BCode)
        //{
        //    string Date = ((date.Day.ToString().Trim().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Trim().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year.ToString());
        //    bool opration = false;
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        ////connection.Open();
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {

        //            //// SqlCommand // cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            string query = "Insert into Receipt(tt_id, tt_Shift, tt_date, tt_gate_pass_no, tt_truckno, tt_chalanNo, tt_center, tt_nilltrip, tt_trans, tt_loader, tt_TareSlipNo, tt_centerBalance, tt_grossWeight, tt_tareWeight, tt_joonaWeight, tt_netWeight, tt_billano, tt_SH_SupWt, tt_Exc_SupWt, tt_CardNo, tt_CounterNo, tt_FImagName, tt_BImagName, tt_Clerk, tt_DpDate, tt_DispatchTime, tt_ArrivalDate, tt_ArrivalTime, tt_DriverName, tt_CaneCateg, tt_BorderCode, tt_PloatNill, tt_CaneType, tt_TokTokenNo, tt_TokDatetime, tt_TokShift, tt_TokCrBy, tt_TokKantaNo, tt_TokImagName, tt_TokCounterNo, tt_GroDateTime, tt_GroShift, tt_GroCrby, tt_GroCounterNo, tt_GroFImagName, tt_GroBImagName, tt_PAYABLE, tt_cr_by, tt_up_by, tt_cr_date, tt_up_date) Select tt_id, tt_Shift, tt_date, tt_gate_pass_no, tt_truckno, tt_chalanNo, tt_center, tt_nilltrip, tt_trans, tt_loader, tt_TareSlipNo, tt_centerBalance, tt_grossWeight, tt_tareWeight, tt_joonaWeight, tt_netWeight, tt_billano, tt_SH_SupWt, tt_Exc_SupWt, tt_CardNo, tt_CounterNo, tt_FImagName, tt_BImagName, tt_Clerk, tt_DpDate, tt_DispatchTime, tt_ArrivalDate, tt_ArrivalTime, tt_DriverName, tt_CaneCateg, tt_BorderCode, tt_PloatNill, tt_CaneType, tt_TokTokenNo, tt_TokDatetime, tt_TokShift, tt_TokCrBy, tt_TokKantaNo, tt_TokImagName, tt_TokCounterNo, tt_GroDateTime, tt_GroShift, tt_GroCrby, tt_GroCounterNo, tt_GroFImagName, tt_GroBImagName, tt_PAYABLE, tt_cr_by, tt_up_by, tt_cr_date, tt_up_date from Ttare where Convert(varchar,tt_date,103)='" + Date + "' and tt_BorderCode=" + BCode + "";
        //            execute_non_query(sqlTran, query);
        //            query = "Delete from ttare where Convert(varchar,tt_date,103)='" + Date + "' and tt_BorderCode=" + BCode + "";
        //            execute_non_query(sqlTran, query);
        //            sqlTran.Commit();
        //            opration = true;
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //    }



        //    return opration;
        //}

        //public bool TransferDataReceipt_TTare(DateTime date, string BCode)
        //{
        //    string Date = ((date.Day.ToString().Trim().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Trim().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year.ToString());
        //    bool opration = false;

        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        ////connection.Open();
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {

                    
        //            string query = " SET IDENTITY_INSERT ttare ON Insert into ttare (tt_id, tt_Shift, tt_date, tt_gate_pass_no, tt_truckno, tt_chalanNo, tt_center, tt_nilltrip, tt_trans, tt_loader, tt_TareSlipNo, tt_centerBalance, tt_grossWeight, tt_tareWeight, tt_joonaWeight, tt_netWeight, tt_billano, tt_SH_SupWt, tt_Exc_SupWt, tt_CardNo, tt_CounterNo, tt_FImagName, tt_BImagName, tt_Clerk, tt_DpDate, tt_DispatchTime, tt_ArrivalDate, tt_ArrivalTime, tt_DriverName, tt_CaneCateg, tt_BorderCode, tt_PloatNill, tt_CaneType, tt_TokTokenNo, tt_TokDatetime, tt_TokShift, tt_TokCrBy, tt_TokKantaNo, tt_TokImagName, tt_TokCounterNo, tt_GroDateTime, tt_GroShift, tt_GroCrby, tt_GroCounterNo, tt_GroFImagName, tt_GroBImagName, tt_PAYABLE, tt_cr_by, tt_up_by, tt_cr_date, tt_up_date) Select tt_id, tt_Shift, tt_date, tt_gate_pass_no, tt_truckno, tt_chalanNo, tt_center, tt_nilltrip, tt_trans, tt_loader, tt_TareSlipNo, tt_centerBalance, tt_grossWeight, tt_tareWeight, tt_joonaWeight, tt_netWeight, tt_billano, tt_SH_SupWt, tt_Exc_SupWt, tt_CardNo, tt_CounterNo, tt_FImagName, tt_BImagName, tt_Clerk, tt_DpDate, tt_DispatchTime, tt_ArrivalDate, tt_ArrivalTime, tt_DriverName, tt_CaneCateg, tt_BorderCode, tt_PloatNill, tt_CaneType, tt_TokTokenNo, tt_TokDatetime, tt_TokShift, tt_TokCrBy, tt_TokKantaNo, tt_TokImagName, tt_TokCounterNo, tt_GroDateTime, tt_GroShift, tt_GroCrby, tt_GroCounterNo, tt_GroFImagName, tt_GroBImagName, tt_PAYABLE, tt_cr_by, tt_up_by, tt_cr_date, tt_up_date from Receipt where Convert(varchar,tt_date,103)='" + Date + "' and tt_BorderCode=" + BCode + " SET IDENTITY_INSERT ttare off";
        //            execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query = "Delete from Receipt where Convert(varchar,tt_date,103)='" + Date + "' and tt_BorderCode=" + BCode + "";
        //            execute_non_query(sqlTran, query);
        //            sqlTran.Commit();
        //            opration = true;
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //    }
        //    return opration;
        //}
    }
}
