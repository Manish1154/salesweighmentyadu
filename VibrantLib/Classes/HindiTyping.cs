using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class HindiTyping:comman.Comman
    {
        public int InsertTyping(string Data)
        {
            string query = "INSERT INTO HindiTyping(Ht_data)values(@Data)";
            if (execute_non_query(query, Parameter("@Data", Data)))
                return 1;
            else
                return 0;

        }
        public DataSet GetData()
        {
            return get_data_set("Select ht_id ID,ht_data Data from HindiTyping");
        }

        public bool DeleteData(string ID)
        {
            string query = "delete from HindiTyping where ht_id=@ID";
            return execute_non_query( query, Parameter("@ID", ID));
        }
    }
}
