using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Classes;

namespace CMS.Class.Report
{
   public class CentreWiseMill
    {
       public DataSet getCenterWiseMillPurchyNo(string CentreFrom, string CentreTo)
       {
           DataSet ds = new DataSet();
           SqlConnection con = new SqlConnection();
           con.ConnectionString = Constr.constr;
           con.Open();
           SqlCommand com = new SqlCommand();
           com.Connection = con;
           com.CommandType = CommandType.StoredProcedure;
           com.CommandText = "Proc_CenterWiseMillPurchyNo";
           com.Parameters.Add(new SqlParameter("@centreFrom", CentreFrom));
           com.Parameters.Add(new SqlParameter("@centreTo", CentreTo));              
           SqlDataAdapter da = new SqlDataAdapter(com);
           da.Fill(ds);
           return ds;
       }

       public DataSet getCenterWiseMillPurchyNoTemp(string CentreFrom, string CentreTo)
       {
           DataSet ds = new DataSet();
           SqlConnection con = new SqlConnection();
           con.ConnectionString = Constr.constr;
           con.Open();
           SqlCommand com = new SqlCommand();
           com.Connection = con;
           com.CommandType = CommandType.StoredProcedure;
           com.CommandText = "Proc_CenterWiseMillPurchyNoTemp";
           com.Parameters.Add(new SqlParameter("@centreFrom", CentreFrom));
           com.Parameters.Add(new SqlParameter("@centreTo", CentreTo));
           SqlDataAdapter da = new SqlDataAdapter(com);
           da.Fill(ds);
           return ds;
       }
    }
}
