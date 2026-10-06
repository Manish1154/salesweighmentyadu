using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class PurchaseTransfer : comman.Comman
    {

        public string getDate()
        {
            return get_text_data("Select convert(varchar,getdate(),103)");
        }

        public System.Data.DataSet getPurchaseData(DateTime date)
        {
            string Date = ((date.Day.ToString().Trim().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Trim().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year.ToString());
            return get_data_set("Select M_BD_CD 'Border',c_name 'Name',sum(ISNULL(M_GROSS,0)-ISNULL(M_TARE,0)-ISNULL(M_JOONA,0)) Qty from Purchase join Centre on c_code=M_BD_CD where Convert(varchar,M_DATE,103)='" + Date + "' and M_BD_CD>0 group by M_BD_CD,c_name");
        }
        public System.Data.DataSet getMillpurData(DateTime date)
        {
            string Date = ((date.Day.ToString().Trim().Length == 1 ? "0" + date.Day.ToString() : date.Day.ToString()) + "/" + (date.Month.ToString().Trim().Length == 1 ? "0" + date.Month.ToString() : date.Month.ToString()) + "/" + date.Year.ToString());
            return get_data_set("Select M_BD_CD 'Border',c_name 'Name',sum(ISNULL(M_GROSS,0)-ISNULL(M_TARE,0)-ISNULL(M_JOONA,0)) Qty from MILL_PUR join Centre on c_code=M_BD_CD where Convert(varchar,M_DATE,103)='" + Date + "' and M_BD_CD>0 group by M_BD_CD,c_name");
        }

        //public bool TransferDataMillPur_Purchase(DateTime date, string BCode)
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
        //            string query = "Insert into Purchase(M_NUMBER, M_DATE, M_CENTRE, M_Alt_Cen, M_SOC, M_MODE, M_VILL, M_GROW, M_CATEG, M_VAR, M_GROSS, M_TARE, M_JOONA, M_FinalWt, M_AMOUNT, M_SMP_AMT, M_ADDI_AMT, M_CounterNo, M_GrossSlipNo, M_BillNo, M_HologramNo, M_TROLLYNO, M_CANE_TYPE, M_CANE_QUAL, M_SH_SUP_Wt, M_EXC_SUP_Wt, M_PAY_LOCK, M_Pay_Lock_Dt, M_Pay_Lock_opr, M_TOK_NO, M_TOK_DT, M_TOK_TM, M_TOK_OPR, M_TOK_SHIFT, M_TOK_COUNTERNO, M_TOK_KANTANO, M_TOK_IMAGE, M_GROS_DT, M_GROS_OPR, M_GROS_SHIFT, M_GROS_COUNTERNO, M_GROS_FIMAGE, M_GROS_BIMAGE, M_CardNo, M_TARE_DT, M_TARE_OPR, M_SHIFT, M_IND_NO, M_IND_DT, M_IND_CN, M_W_CLERK, M_ADV_AMT, M_ADV_DT, M_SYS_DT, M_SYS_TM, M_CASHIER, M_SCROLL, m_adnl_amt, Token_no, M_REMARK, M_HHT, M_CENTRE_HHT, m_adv_Amt20, M_REMARK2, M_G_UNIQUE_NO, M_BILLA_NO, m_hologram_no, m_adv_paid, M_FImagName, M_BImagName, M_PAYABLE, M_BD_CD, M_PurDate, ID, M_cr_by, m_cr_date, M_ONLINE, M_FREE, M_TDUPCNT)  Select M_NUMBER, M_DATE, M_CENTRE, M_Alt_Cen, M_SOC, M_MODE, M_VILL, M_GROW, M_CATEG, M_VAR, M_GROSS, M_TARE, M_JOONA, M_FinalWt, M_AMOUNT, M_SMP_AMT, M_ADDI_AMT, M_CounterNo, M_GrossSlipNo, M_BillNo, M_HologramNo, M_TROLLYNO, M_CANE_TYPE, M_CANE_QUAL, M_SH_SUP_Wt, M_EXC_SUP_Wt, M_PAY_LOCK, M_Pay_Lock_Dt, M_Pay_Lock_opr, M_TOK_NO, M_TOK_DT, M_TOK_TM, M_TOK_OPR, M_TOK_SHIFT, M_TOK_COUNTERNO, M_TOK_KANTANO, M_TOK_IMAGE, M_GROS_DT, M_GROS_OPR, M_GROS_SHIFT, M_GROS_COUNTERNO, M_GROS_FIMAGE, M_GROS_BIMAGE, M_CardNo, M_TARE_DT, M_TARE_OPR, M_SHIFT, M_IND_NO, M_IND_DT, M_IND_CN, M_W_CLERK, M_ADV_AMT, M_ADV_DT, M_SYS_DT, M_SYS_TM, M_CASHIER, M_SCROLL, m_adnl_amt, Token_no, M_REMARK, M_HHT, M_CENTRE_HHT, m_adv_Amt20, M_REMARK2, M_G_UNIQUE_NO, M_BILLA_NO, m_hologram_no, m_adv_paid, M_FImagName, M_BImagName, M_PAYABLE, M_BD_CD, M_PurDate, ID, M_cr_by, m_cr_date, M_ONLINE, M_FREE, M_TDUPCNT from MILL_PUR where Convert(varchar,M_DATE,103)='" + Date + "' and M_BD_CD=" + BCode + "";
        //            execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query= "Delete from MILL_PUR where Convert(varchar,M_DATE,103)='" + Date + "' and M_BD_CD=" + BCode + "";
        //            execute_non_query(sqlTran,query);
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
        //public bool TransferDataPurchase_Millpur(DateTime date, string BCode)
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
        //            //change query29/11/2016
        //           string query = "SET IDENTITY_INSERT MILL_PUR ON  Insert into MILL_PUR (M_NUMBER, M_DATE, M_CENTRE, M_Alt_Cen, M_SOC, M_MODE, M_VILL, M_GROW, M_CATEG, M_VAR, M_GROSS, M_TARE, M_JOONA, M_FinalWt, M_AMOUNT, M_SMP_AMT, M_ADDI_AMT, M_CounterNo, M_GrossSlipNo, M_BillNo, M_HologramNo, M_TROLLYNO, M_CANE_TYPE, M_CANE_QUAL, M_SH_SUP_Wt, M_EXC_SUP_Wt, M_PAY_LOCK, M_Pay_Lock_Dt, M_Pay_Lock_opr, M_TOK_NO, M_TOK_DT, M_TOK_TM, M_TOK_OPR, M_TOK_SHIFT, M_TOK_COUNTERNO, M_TOK_KANTANO, M_TOK_IMAGE, M_GROS_DT, M_GROS_OPR, M_GROS_SHIFT, M_GROS_COUNTERNO, M_GROS_FIMAGE, M_GROS_BIMAGE, M_CardNo, M_TARE_DT, M_TARE_OPR, M_SHIFT, M_IND_NO, M_IND_DT, M_IND_CN, M_W_CLERK, M_ADV_AMT, M_ADV_DT, M_SYS_DT, M_SYS_TM, M_CASHIER, M_SCROLL, m_adnl_amt, Token_no, M_REMARK, M_HHT, M_CENTRE_HHT, m_adv_Amt20, M_REMARK2, M_G_UNIQUE_NO, M_BILLA_NO, m_hologram_no, m_adv_paid, M_FImagName, M_BImagName, M_PAYABLE, M_BD_CD, M_PurDate, ID, M_cr_by, m_cr_date, M_ONLINE, M_FREE, M_TDUPCNT)  Select M_NUMBER, M_DATE, M_CENTRE, M_Alt_Cen, M_SOC, M_MODE, M_VILL, M_GROW, M_CATEG, M_VAR, M_GROSS, M_TARE, M_JOONA, M_FinalWt, M_AMOUNT, M_SMP_AMT, M_ADDI_AMT, M_CounterNo, M_GrossSlipNo, M_BillNo, M_HologramNo, M_TROLLYNO, M_CANE_TYPE, M_CANE_QUAL, M_SH_SUP_Wt, M_EXC_SUP_Wt, M_PAY_LOCK, M_Pay_Lock_Dt, M_Pay_Lock_opr, M_TOK_NO, M_TOK_DT, M_TOK_TM, M_TOK_OPR, M_TOK_SHIFT, M_TOK_COUNTERNO, M_TOK_KANTANO, M_TOK_IMAGE, M_GROS_DT, M_GROS_OPR, M_GROS_SHIFT, M_GROS_COUNTERNO, M_GROS_FIMAGE, M_GROS_BIMAGE, M_CardNo, M_TARE_DT, M_TARE_OPR, M_SHIFT, M_IND_NO, M_IND_DT, M_IND_CN, M_W_CLERK, M_ADV_AMT, M_ADV_DT, M_SYS_DT, M_SYS_TM, M_CASHIER, M_SCROLL, m_adnl_amt, Token_no, M_REMARK, M_HHT, M_CENTRE_HHT, m_adv_Amt20, M_REMARK2, M_G_UNIQUE_NO, M_BILLA_NO, m_hologram_no, m_adv_paid, M_FImagName, M_BImagName, M_PAYABLE, M_BD_CD, M_PurDate, ID, M_cr_by, m_cr_date, M_ONLINE, M_FREE, M_TDUPCNT from Purchase where Convert(varchar,M_DATE,103)='" + Date + "' and M_BD_CD=" + BCode + "  SET IDENTITY_INSERT MILL_PUR OFF";
        //           execute_non_query(sqlTran, query);
        //            query= "Delete from Purchase where Convert(varchar,M_DATE,103)='" + Date + "' and M_BD_CD=" + BCode + "";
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

        public string CheckPurGrowerDed(string VillCode,string GrowerCode)
        {
            return get_text_data("Select P_MPUR_NO  from PurchasePay where P_VILL_CD='" + VillCode + "' and P_GRO_CD='" + GrowerCode + "' and P_PrGroDedAmt>0 ");
        }

        public string GetMillPurNoDed(string MillPurNo)
        {
            return get_text_data("Select P_MPUR_NO  from PurchasePay where P_MPUR_NO='" + MillPurNo + "' and P_PrGroDedAmt>0 ");
        }
        
        public string CheckValidMillPur(string MillPurNo)
        {
            return get_text_data("Select P_MPUR_NO  from PurchasePay where P_MPUR_NO='" + MillPurNo + "'");
        }

    }
}
