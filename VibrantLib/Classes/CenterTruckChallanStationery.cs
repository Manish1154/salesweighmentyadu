using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
public class CenterTruckChallanStationery:comman.Comman
    {
        public CenterTruckChallanStationery()
        {
            TableName = "";
         }
        public string getCenterName(string code)
        {
            return get_text_data("Select c_name from Centre where c_code=@code", Parameter("@code", code));
        }

        public string CheckChallanNo(string fv, string tv)
        {
            return get_text_data("Select COUNT(*) count from ST_AT_CNT where st_ChallanNo between @fv and @tv", Parameter("@fv", fv), Parameter("@tv", tv));
        }
        public void saveChallanReceipt(string Code, string fv, string tv, DateTime Date,out string count)
        {
            count = "0";
            // using (SqlConnection connection = new SqlConnection(Constr.constr))
            //{
            //    //connection.Open();
            //    // SqlCommand // cmd = new SqlCommand();
            //    // cmd.Connection = connection;
            //    //cmd.CommandType = CommandType.StoredProcedure;
            //   string query = "saveChallan";
            //    SqlParameter outCount = new SqlParameter("@count", SqlDbType.Int) { Direction = ParameterDirection.Output };
            //    execute_Procedure(query,
            //    Parameter("@code", Code),
            //    Parameter("@fv", fv),
            //    Parameter("@tv", tv),
            //    Parameter("@date", Date.ToString("MM/dd/yyyy")),                
            //    outCount);
            //    //cmd.ExecuteScalar();
            //    count = outCount.Value.ToString();
            //    //connection.Close();
            //}
        }
    }
}
