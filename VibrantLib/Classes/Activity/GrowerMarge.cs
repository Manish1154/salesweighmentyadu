using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class GrowerMarge : comman.Comman
    {
        public string getVillageName(string code)
        {
            return get_text_data("Select V_Name from Village where V_Code=@code", Parameter("@code", code));
        }
        public System.Data.DataRow getGrowerData(string vill, string code)
        {
            return get_data_row("select g_name,g_father from grower where g_vill=@vill and g_code=@code", Parameter("@vill", vill), Parameter("@code", code));
        }


        //public bool Merge(string VillCode, string TransVillCode, string GrowerCode, string TransGrowerCode)
        //{
   
        //    bool opration = false;
        //   // // using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex] .BeginTransaction();
        //        try
        //        {
        //            ////connection.Open();
        //            //// SqlCommand // cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            string query = "";
        //            execute_non_query(sqlTran, query);
        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query = "";
        //            execute_non_query(sqlTran, query);
        //            sqlTran.Commit();
        //            opration = true;
        //        }
        //        catch
        //        {
        //            sqlTran.Rollback();
        //            opration = false;
        //        }
        //        finally
        //        {
                    
        //        }
        //    }
        //    return opration;
          
        //}
    }
}
