using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;

namespace VibrantLib.Classes
{
    public class CCalSettingC:Comman
    {
        public CCalSettingC()
        {
            TableName = "calsetting";
        }

        //public bool Start(string canetype,string category,bool twopart)
        //{
        //    try
        //    {

        //        data.Clear();
        //        data.Add("CaneType", canetype);
        //        data.Add("Category", category);
        //        data.Add("InTwoPart", twopart == true ? "1" : "0");
        //        return true;
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //        return false;
        //    }
        //}

        //public static int GetStringWidth(string text)
        //{
        //    try
        //    {
        //        using (Graphics g=)
        //        {
        //            SizeF size = g.MeasureString(text, lbl.Font, 495);
        //            lbl.Height = (int)Math.Ceiling(size.Height);
        //            lbl.Text = text;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        
        //    }
        //}
        public List<CalSettingC> GetCalendarSettingCriteria()
        {
            try
            {
                string query = "select id,name,canetype,category,intwopart,status from calsettingc";
                DataTable settingcriteria = get_data_table(query);
                if(settingcriteria!=null)
                {
                   List<CalSettingC> criterialist= settingcriteria.AsEnumerable().Select(row => new CalSettingC
                    {
                        ID=Convert.ToByte(row["id"]),
                        Name=row["name"].ToString(),
                        CaneType=row["canetype"].ToString(),
                        Category=row["category"].ToString(),
                        InTwoPart=Convert.ToBoolean(row["intwopart"]),
                        Status=Convert.ToBoolean(row["status"])
                    }).ToList();
                   return criterialist;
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
