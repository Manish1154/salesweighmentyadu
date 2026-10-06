using Microsoft.ApplicationBlocks.Data;
using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Weighment
{
   public class Cancel:comman.Comman
    {
       public bool CancelToken(string IndentNo)
       {
           bool opration = false;
           //// using (SqlConnection connection = new SqlConnection(Constr.constr))
           //{
           //    //connection.Open();
           //    SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
           //    try
           //    {
           //        //// SqlCommand // cmd = new SqlCommand();
           //        //// cmd.Connection = connection;
           //        //// cmd.Transaction = sqlTran;
           //        string query = "update cardnumber set sc_crd_run_status=0 where sc_cardnumber=(Select T_CardNo from Token where T_IndentNo=" + IndentNo + ")";
           //        //cmd.ExecuteNonQuery();
           //        //// cmd = new SqlCommand();
           //        //// cmd.Connection = connection;
           //        //// cmd.Transaction = sqlTran;
           //        execute_non_query(sqlTran, query);
           //        query = "delete from Token where T_IndentNo=" + IndentNo + "";
           //        execute_non_query(sqlTran, query);
           //        //// cmd = new SqlCommand();
           //        //// cmd.Connection = connection;
           //        //// cmd.Transaction = sqlTran;
           //        query = "update Issued set IS_STATUS=0 where IS_NO=" + IndentNo + "";
           //        execute_non_query(sqlTran, query);
           //        sqlTran.Commit();
           //        opration = true;
           //    }
           //    catch
           //    {
           //        sqlTran.Rollback();
           //        opration = false;
           //    }
           //}
           return opration;
       }

       public bool CancelGross(string IndentNo)
       {
           bool opration = false;
          //// // using (SqlConnection connection = new SqlConnection(Constr.constr))
          // {
          //     //connection.Open();
          //     SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
          //     try
          //     {
          //         // SqlCommand // cmd = new SqlCommand();
          //         // cmd.Connection = connection;
          //         // cmd.Transaction = sqlTran;
          //         string query = "insert into Token(T_CentreCode, T_alt_Cen, T_Shift, T_CounterNo, T_Date1, T_IndentNo, T_Dated, T_VillCode, T_GrowerCode, T_ModSupp, T_CaneCategory, T_CaneQuality, T_Cane_TYPE, T_Variety, T_BillaNo, T_HologramNo, T_TokenNo, T_TrollyNo, T_CardNo, T_CardSt, T_ImageName, T_KattaNo, T_IsFree, T_MargeFrom, T_BD_CD, T_Cr_by, T_up_by, T_Cr_Date, T_UP_Date, T_Date, T_Status, T_Unit) Select top 1    T_CentreCode, T_alt_Cen, T_Shift, T_CounterNo, T_Date1, T_IndentNo, T_Dated, T_VillCode, T_GrowerCode, T_ModSupp, T_CaneCategory, T_CaneQuality, T_Cane_TYPE, T_Variety, T_BillaNo, T_HologramNo, T_TokenNo, T_TrollyNo, T_CardNo, T_CardSt, T_ImageName, T_KattaNo, T_IsFree, T_MargeFrom, T_BD_CD,  T_Cr_by, T_up_by, T_Cr_Date, T_UP_Date, T_Date, T_Status, T_Unit from LOG_TOKEN where T_IndentNo=" + IndentNo + " order by LOG_DATE desc";
          //         execute_non_query(sqlTran,query);
          //         // cmd = new SqlCommand();
          //         // cmd.Connection = connection;
          //         // cmd.Transaction = sqlTran;
          //         query = "delete from gross where G_IndentNo=" + IndentNo + "";
          //         //cmd.ExecuteNonQuery();                   
          //         execute_non_query(sqlTran,query);
          //         sqlTran.Commit();
          //         opration = true;
          //     }
          //     catch
          //     {
          //         sqlTran.Rollback();
          //         opration = false;
          //     }
          // }
           return opration;  
       }

       public bool CancelTare(string IndentNo)
       {
           bool opration = false;
           // using (SqlConnection connection = new SqlConnection(Constr.constr))
           //{
           //    //connection.Open();
           //    SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
           //    try
           //    {
           //        // SqlCommand // cmd = new SqlCommand();
           //        // cmd.Connection = connection;
           //        // cmd.Transaction = sqlTran;
           //        string query = "update cardnumber set sc_crd_run_status=1 where sc_cardnumber=(Select M_CardNo from MILL_PUR where M_IND_NO=" + IndentNo + ")";
           //        execute_non_query(sqlTran,query);
           //        // cmd = new SqlCommand();
           //        // cmd.Connection = connection;
           //        // cmd.Transaction = sqlTran;
           //        query = "insert into Gross(G_Shift, G_CounterNo, G_Date1, G_IndentNo, G_TokenNo, G_VillCode, G_GrowerCode, G_Variety, G_ModSupp, G_CaneCategory, G_Trolly, G_GrossWt, G_GrossSlipNo, G_BillNo, G_HologramNo, G_Time, G_FImagName, G_BImagName,  G_Cr_by, G_up_by, G_Cr_Date, G_UP_Date, G_Date, G_Status, G_Unit, G_CardNo, G_TokCrby, G_TokShift, G_TokKatta, G_TokDatetime, G_TokCentre, G_Tok_Alt_Cen, G_TokCounterNo, G_BD_CD, G_TokImage, G_TokCaneQuality, G_TokCaneType, G_TokDDate) Select top 1 G_Shift, G_CounterNo, G_Date1, G_IndentNo, G_TokenNo, G_VillCode, G_GrowerCode, G_Variety, G_ModSupp, G_CaneCategory, G_Trolly, G_GrossWt, G_GrossSlipNo, G_BillNo, G_HologramNo, G_Time, G_FImagName, G_BImagName, G_Cr_by, G_up_by, G_Cr_Date, G_UP_Date, G_Date, G_Status, G_Unit, G_CardNo, G_TokCrby, G_TokShift, G_TokKatta, G_TokDatetime, G_TokCentre, G_Tok_Alt_Cen, G_TokCounterNo, G_BD_CD, G_TokImage, G_TokCaneQuality, G_TokCaneType, G_TokDDate from LOG_GROSS where G_IndentNo=" + IndentNo + " order by LOG_DATE desc";
           //        execute_non_query(sqlTran, query);
           //        // cmd = new SqlCommand();
           //        // cmd.Connection = connection;
           //        // cmd.Transaction = sqlTran;
           //        query = "delete from MILL_PUR where M_IND_NO=" + IndentNo + "";
           //        execute_non_query(sqlTran, query);
           //        sqlTran.Commit();
           //        opration = true;
           //    }
           //    catch
           //    {
           //        sqlTran.Rollback();
           //        opration = false;
           //    }
           //}
           return opration;  
       }
    }
}
