using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient; 

namespace VibrantLib.Classes.Tool
{
   public class BakupRestore :comman.Comman
    {
       public BakupRestore() 
       { 
       }
       public void AddDatabaseFile(string databasename, string backuploc)
       {
          // string sql = "";
          // sql = "BACKUP DATABASE [" + databasename + "] TO DISK = '" + backuploc + "\\" + databasename + "-" + DateTime.Now.ToString("dd MMM yyyy HH-mm") + ".bak'";


            string sql = "BACKUP DATABASE [" + databasename + "] TO DISK = '" + backuploc + "\\" + databasename + "-" + DateTime.Now.ToString("dd MMM yyyy HH-mm") + ".bak'";
      
            execute_non_query(sql); 
       }

     

       public void AddDatabaseFile()
       {
           string sql = "";
           sql = "  EXEC sp_databases  ";
             execute_non_query(sql); 
       }

       public DataSet GetDatabaseName()
       {
           string sql = "";
           sql = "  select database_id,name from sys.databases d where d.database_id > 4  ";
          return get_data_set( sql);
       }
    }
}
