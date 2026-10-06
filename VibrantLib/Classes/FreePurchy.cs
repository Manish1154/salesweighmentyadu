using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
   public class FreePurchy: comman.Comman
    {
       public string getPlantPurchy(string vill,string Code)
       {
           string sql = "Select convert(varchar,isnull(COUNT(*),0))+'/'+convert(varchar,isnull(SUM(case when I_STATUS!=0 then 1 else 0 end),0))Data from Indents where I_VILL='"+vill+"' and I_GROW='"+Code+"' and I_TCategory=3";
           return get_text_data(sql);
       }

       public string GenrateFreePurchi(string vill, string Grower, string caneType, string Categ, DateTime dt)
       {
           if (caneType == "1")
           {
               caneType = "13";
           }
           else if (caneType == "2")
           {
               caneType = "23";
           }
           else if (caneType == "3")
           {
               caneType = "33";
           }
    
           Categ = "3";
           object obj = SqlHelper.ExecuteScalar(Constr.constr, "[dbo].[GenrateFreePurchi]", new object[] { (object)vill, (object)Grower, (object)dt, (object)caneType, (object)Categ }); ;
           if (obj != null)
               return obj.ToString();
           return "0";
       }

       public System.Data.DataSet getPrintData(string srpno)
       {

           DataSet ds = new DataSet();
           SqlConnection con = new SqlConnection();
           con.ConnectionString = Constr.constr;
           con.Open();
           SqlCommand com = new SqlCommand();
           com.Connection = con;
           com.Parameters.Add(new SqlParameter("@Spr_no", srpno));
           com.CommandType = CommandType.StoredProcedure;
           com.CommandText = "Sp_PurchiPrint";
           SqlDataAdapter da = new SqlDataAdapter(com);
           da.Fill(ds);
           return ds;       
       }

        public string getPurchyStatus(string PurchyNo)
        {
           return get_text_data("select 1 from Issued where is_status=0 and is_vill=0 and is_grow=0 and is_rowno="+PurchyNo);

        }

        public bool updatePurchy(string Purchy, string Vill, string Grow)
        {            
            return execute_non_query("update issued set is_vill='"+Vill+"', is_grow='"+Grow+"' where is_rowno='"+Purchy+"' and is_status=0 and is_vill=0 and is_grow=0");                 
        }
    }
}
