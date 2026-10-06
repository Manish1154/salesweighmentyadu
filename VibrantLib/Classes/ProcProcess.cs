using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
   public class ProcProcess : Comman
    {
       public ProcProcess()
        {
            TableName = "Bank";  
        }
       public System.Data.DataTable getStatus()
       {
           string query = "Select * from ProcProcess";
           return get_data_set(query).Tables[0];

       }
    }
}
