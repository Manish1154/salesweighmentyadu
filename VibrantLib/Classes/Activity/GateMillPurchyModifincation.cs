using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
   public class GateMillPurchyModifincation:comman.Comman
    {
       public System.Data.DataRow getMillPurchyData(string Code)
       {
           string Gate = get_text_data("Select S_SGT_Cd from Season");
           return get_data_row("Select M_CATEG,M_IND_NO,c_code,c_name,v_code,v_name,g_code,g_name,g_father,md_code,md_name,Name,convert(varchar,M_DATE,103)M_DATE,M_GROSS,M_TARE,M_JOONA,M_FinalWt,M_AMOUNT from MILL_PUR join Issued on M_IND_NO=IS_NO and IS_STATUS=5 join Grower on g_code=M_GROW and g_vill=M_VILL join Village on M_VILL=v_code join Centre on c_code=M_CENTRE join Mode   on M_MODE=md_code join Cane_type on M_CATEG=code where M_CENTRE='" + Gate + "' and M_NUMBER=@code", Parameter("@code", Code));
       }

       public string getVillName(string Vill)
       {
           return get_text_data("Select v_name from village where v_code=@code", Parameter("@code", Vill));
       }

       public System.Data.DataRow getGrowerData(string vill, string grow)
       {
           return get_data_row("Select g_name,g_father from grower where g_vill=@vill and g_code=@code",Parameter("@vill",vill),Parameter("@code",grow));
       }

       //public bool MillPurchyUpdate(string MillPurchyNo, string Vill, string Grower,string IndentNo)
       //{
       //    bool opration = false;
       //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
       //    {
       //         //OracleTransaction
       //         ////connection.Open();
       //         OracleTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
       //        try
       //        {
       //            //// SqlCommand // cmd = new SqlCommand();
       //            //// cmd.Connection = connection;
       //            //// cmd.Transaction = sqlTran;
       //            string query = "update MILL_PUR set M_VILL='"+Vill+"',M_GROW='" + Grower + "' where M_NUMBER='"+ MillPurchyNo +"'";
       //            execute_non_query(sqlTran, query);
       //            //// cmd = new SqlCommand();
       //            //// cmd.Connection = connection;
       //            //// cmd.Transaction = sqlTran;
       //            query = "update Issued set IS_VILL='" + Vill + "', IS_GROW='" + Grower + "' where is_no='"+IndentNo+ "'";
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
