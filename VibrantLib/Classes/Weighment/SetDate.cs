using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
namespace VibrantLib.Classes.Weighment
{
    public class SetDate:comman.Comman
    {
        public SetDate()
        {
            TableName = "Season";  
        }

        public void Start()
        {
            data.Clear();
            data.Add("S_Date","GetDate()", true);
        }
    }
}
