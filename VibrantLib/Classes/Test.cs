using sql_san;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes
{
   public class Test:comman.Comman
    {
       //public void InsertData(byte[] tobyte)
       //{
           
          
       //    // using (SqlConnection connection = new SqlConnection(Constr.constr))
       //    {

       //        //connection.Open();
       //        // SqlCommand // cmd = new SqlCommand();
       //        // cmd.Connection = connection;
       //        //cmd.CommandType = CommandType.Text;                
       //        string query = "insert into TestBinary(val)values(@val)";
       //        SqlParameter p=new SqlParameter();
       //        p.Value = tobyte;
       //        p.SqlDbType = SqlDbType.VarBinary;
       //        p.ParameterName = "@val";
       //        //cmd.Parameters.Add(p);
       //        execute_non_query(query, p);            
       //    }
          
       //}
       public void UpdateData()
       {
           //DataTable dt = get_data_set("Select u_code,U_password,U_ContactNumber from Users").Tables[0];
           //foreach (DataRow dr in dt.Rows)
           //{

           //    // using (SqlConnection connection = new SqlConnection(Constr.constr))
           //    {

           //        //connection.Open();
           //        // SqlCommand // cmd = new SqlCommand();
           //        // cmd.Connection = connection;
           //        //cmd.CommandType = CommandType.Text;
           //        string query = "Update Users set U_password=@pass,U_ContactNumber=@contact where U_code=@code";
           //        SqlParameter p = new SqlParameter();
           //        p.Value = utility.utility.StringToByts(dr["U_password"].ToString());
           //        p.SqlDbType = SqlDbType.VarBinary;
           //        p.ParameterName = "@pass";
           //        //cmd.Parameters.Add(p);
           //        SqlParameter p2 = new SqlParameter();
           //        p2.Value = utility.utility.StringToByts(dr["U_ContactNumber"].ToString());
           //        p2.SqlDbType = SqlDbType.VarBinary;
           //        p2.ParameterName = "@contact";
           //        //cmd.Parameters.Add(p2);
           //        SqlParameter p3 = new SqlParameter();
           //        p3.Value = dr["u_code"];
           //        p3.SqlDbType = SqlDbType.Int;
           //        p3.ParameterName = "@code";
           //        //cmd.Parameters.Add(p3);
           //        execute_non_query(query, p, p2, p3);
           //    }              
           //}

           

       }
     
       public DataTable getBinaryData()
       {
           return get_data_set("Select u_contactNumber from Users where u_Code=123").Tables[0];
       }

       public double getBorderRate(DateTime TokDate, string BoderCode, string p2)
       {
           double Rate = 0;
           DataTable dt = get_data_set("Select B_ERRATE,B_GRRATE,B_RRRATE From BorderRate where B_DATE=(Select Max(B_DATE) from BorderRate where CONVERT(nvarchar,B_DATE,111)<='" + TokDate.ToString("yyyy") + "/" + TokDate.ToString("MM") + "/" + TokDate.ToString("dd") + "' and B_CODE=" + BoderCode + "  and B_Flag=0) and B_CODE=" + BoderCode + "  and B_Flag=0").Tables[0];
           if (dt.Rows.Count > 0)
           {
               if ("EARLY" == "EARLY")
               {
                   Rate = Convert.ToDouble(dt.Rows[0]["B_ERRATE"].ToString());
               }
               else if ("GENERAL" == "GENERAL")
               {
                   Rate = Convert.ToDouble(dt.Rows[0]["B_GRRATE"].ToString());
               }
               else if ("REJECTED" == "REJECTED")
               {
                   Rate = Convert.ToDouble(dt.Rows[0]["B_RRRATE"].ToString());
               }
           }
           return Rate;
       }
    }
}
