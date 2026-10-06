using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;

namespace VibrantLib.Classes.Activity
{
    public class CPreCalendar : Comman
    {
        public CPreCalendar()
        {
            TableName = "precalendar";
        }

        public List<PreCalendar> GetPreCalendarList()
        {
            try
            {
                string query = "select id,vill,grow,category,canetype,bond,purchy,weight from precalendar ";
                DataTable dt = get_data_table(query);
                if (dt != null)
                {
                    return dt.AsEnumerable().Select(row => new PreCalendar
                    {
                        ID=Convert.ToInt32(row["id"]),
                        Vill = Convert.ToInt32(row["vill"]),
                        Grow = Convert.ToInt32(row["grow"]),
                        Category = Convert.ToByte(row["category"]),
                        CaneType = Convert.ToByte(row["canetype"]),
                        Bond = Convert.ToDecimal(row["bond"]),
                        Purchy = Convert.ToInt32(row["purchy"]),
                        Weight = Convert.ToByte(row["weight"]),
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
