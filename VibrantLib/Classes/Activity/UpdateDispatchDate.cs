using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class UpdateDispatchDate : comman.Comman
    {

        public int updateDispatchDate(string Indentfrom, string IndentTo, DateTime BringingDate)
        {
            int val = 0;
            //// using (SqlConnection connection = new SqlConnection(Constr.constr))
            //{
            //    //connection.Open();
            //    // SqlCommand // cmd = new SqlCommand();
            //    // cmd.Connection = connection;
            //    //cmd.CommandType = CommandType.Text;
            //    query = "update ISSUED set IS_DS_DT='" + BringingDate.ToString("MM/dd/yyyy") + "' where IS_NO between " + Indentfrom + " and " + IndentTo + " and CONVERT(nvarchar,IS_DS_DT,103)='01/01/1900'";
            //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
            //    val = cmd.ExecuteNonQuery();
            //}
            if (execute_non_query("update ISSUED set IS_DS_DT='" + BringingDate.ToString("MM/dd/yyyy") + "' where IS_NO between " + Indentfrom + " and " + IndentTo + " and CONVERT(nvarchar,IS_DS_DT,103)='01/01/1900'"))
            {
                return 1;
            }
            else
            {
                return 0;
            }

        }

        public DataSet getAlreadyUpdatedDatePurchy(string indentfrom, string indentTo)
        {
            return get_data_set("Select IS_NO,CONVERT(nvarchar,IS_DS_DT,103) IS_DS_DT from ISSUED where CONVERT(nvarchar,IS_DS_DT,103)!='01/01/1900' and IS_NO between " + indentfrom + " and " + indentTo + " order by IS_DS_DT,IS_NO");
        }
    }
}
