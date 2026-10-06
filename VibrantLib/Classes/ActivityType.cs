using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;

namespace VibrantLib.Classes
{
    public class ActivityType : Comman
    {
        public ActivityType()
        {
            TableName = "activity_type";
        }

        public List<activity_type> GetActivityTypes()
        {
            try
            {
                string query = "select At_Code, At_Name, At_HName, At_category,at_categoryname, At_Description, Cr_by, up_by, Cr_Date, up_Date, Date, Status, Unit from activity_type";
                DataTable categories = get_data_table(query);
                if (categories != null)
                {
                    List<activity_type> categorylist = categories.AsEnumerable().Select(row => new activity_type
                    {
                        At_Code = Convert.ToInt16(row[0]),
                        At_Name=row[1].ToString(),
                        At_HName=row[2].ToString(),
                        At_category=Convert.ToByte(row[3]),
                        At_categoryname=row[4].ToString(),
                        At_Description=row[5].ToString(),
                        Cr_by=Convert.ToInt32(row[6]),
                        up_by=Convert.ToInt32(row[7]),
                        Cr_Date=Convert.ToDateTime(row[8]),
                        up_Date=Convert.ToDateTime(row[9]),
                        Date=Convert.ToDateTime(row[10]),
                        Status=Convert.ToByte(row[11]),
                        Unit=Convert.ToByte(row[12])
                    }).ToList();

                    return categorylist;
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

        public DataTable GetActivityType()
        {
            return get_data_set("Select At_Code,At_Name,At_category from activity_type").Tables[0];
        }

        public string GetCategoryName(string category)
        {
            try
            {
                string query = "select at_name from activity_type where At_category=@code";
                return get_text_data(query, Parameter("code", category));
            }
            catch (Exception ex)
            {
                
                return null;
            }
        }
    }
}
