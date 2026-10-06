using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
    public class Village 
    {
        

        public string get_village_Name(string code)
        {
            return oracle.OracleDb.get_String("select v_name from VIB_VILLAGE  where v_code='" + code + "'",Constr.constr);
        }
        public string get_SPECIAL_Flag(string code)
        {
            return oracle.OracleDb.get_String("select isnull(V_SPECIAL,0) from VIB_VILLAGE  where v_code='" + code + "'", Constr.constr);
        }

       
      


        
    }
}
