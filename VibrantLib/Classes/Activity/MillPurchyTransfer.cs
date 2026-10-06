using sql_san;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class MillPurchyTransfer:comman.Comman
    {

        public System.Data.DataRow getMillPurchyData(string Code)
        {
            return get_data_row("Select M_CATEG,M_IND_NO,c_code,c_name,v_code,v_name,g_code,g_name,g_father,md_code,md_name,Name,convert(varchar,M_DATE,103)M_DATE,M_GROSS,M_TARE,M_JOONA,M_FinalWt,M_AMOUNT from MILL_PUR join Issued on M_IND_NO=IS_NO and IS_STATUS=5 join Grower on g_code=M_GROW and g_vill=M_VILL join Village on M_VILL=v_code join Centre on c_code=M_CENTRE join Mode   on M_MODE=md_code join Cane_type on M_CATEG=code where M_NUMBER=@code", Parameter("@code", Code));
        }

        public System.Data.DataRow getIssuedData(string Code)
        {
            return get_data_row("Select g_code,g_name,g_father,v_code,v_name,IS_CATEG from Issued join Grower on g_vill=IS_VILL and g_code=IS_GROW join Village on v_code=IS_VILL where  IS_STATUS=0 and  IS_NO=@isno", Parameter("@isno", Code));
        }

        //public bool TransferMillPurchy(string MillPurchyNo,string MillPurchyIndent,string IndentNo,string Vill,string Grower)
        //{           
        //    bool opration = false;
        //    //// using (SqlConnection connection = new SqlConnection(Constr.constr))
        //    {
        //      //  //connection.Open();
        //        SqlTransaction sqlTran = connectionpool.sqlpool[ConIndex].BeginTransaction();
        //        try
        //        {
        //            //// SqlCommand // cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            string query = "update MILL_PUR set M_IND_NO='"+IndentNo+"',M_VILL='"+Vill+"',M_GROW='"+Grower+"' where M_NUMBER='"+MillPurchyNo+ "'";
        //            execute_non_query(sqlTran, query);

        //            //// cmd = new SqlCommand();
        //            //// cmd.Connection = connection;
        //            //// cmd.Transaction = sqlTran;
        //            query = "update issued set IS_STATUS=5 where IS_NO='"+IndentNo+"'";
        //            execute_non_query(sqlTran, query);                   

        //            query = "update issued set IS_STATUS=0 where IS_NO='"+MillPurchyIndent+"'";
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
