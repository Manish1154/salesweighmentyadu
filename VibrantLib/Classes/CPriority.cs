using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;

namespace VibrantLib.Classes
{
    public class CPriority : Comman
    {
        public CPriority()
        {
            TableName = "prioritycalendaring";
        }

        public List<PriorityCalendaring> GetCalendarPriorityList()
        {
            try
            {
                string query = "select id,category,canetype,priority from prioritycalendaring";
                DataTable dt = get_data_table(query);
                if (dt != null)
                {
                    return dt.AsEnumerable().Select(row => new PriorityCalendaring
                    {
                        ID=Convert.ToInt32(row["id"]),
                        Category=Convert.ToByte(row["category"]),
                        CaneType=Convert.ToByte(row["canetype"]),
                        Priority=Convert.ToByte(row["priority"])

                    }).ToList();
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
               
                return null;
            }
        }

    }
}
