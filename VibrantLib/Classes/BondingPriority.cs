using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

namespace VibrantLib.Classes
{
   public class BondingPriority :comman.Comman
    {
       public BondingPriority()
        {
            TableName = "View_ForPriority";
        }

      

       public DataTable get_all_priority()
       {
           string query = "select F.category,F.CaneType,Priority from View_ForPriority F join PriorityCalendaring P on P.CaneType=F.Code and P.Category=F.At_Category";
           DataSet ds = get_data_set(query);
           return ds.Tables.Count == 0 ? null : ds.Tables[0];
       }

       public void Start(string category, string canetype)
       {
           data.Clear();
           data.Add("Category", category);
           data.Add("Canetype", canetype);
          
          
          
        
       }
    }
}
