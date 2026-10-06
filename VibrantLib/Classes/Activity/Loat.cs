using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes.Activity
{
    public class Loat : Comman
    {
        public Loat()
        {
            TableName = "LoadType";
        }
        public DataTable Getload()
        {
            return get_data_set("Select ID,Fort_Night,Cane_Category,  Total_Purchi, No_Of_Purchi, Cane_Type,Trans_Mode from LoadType ").Tables[0];
        }

        public string GetCategoryName(string CategoryCode)
        {
            return get_text_data("Select Name From Cane_type where Code=" + CategoryCode + "");
        }

        public string Getfortnight()
        {
            return get_text_data("Select s_cal_ftn from season");
        }


        public void start(string fortnight, string categorycode, string canetype, string modecode, string purchycount, string noofpurchy)
        {
            data.Clear();
            
            data.Add("Fort_Night", fortnight);
            data.Add("Cane_Category",canetype );
            data.Add("Cane_Type", categorycode);
            data.Add("Trans_Mode", modecode);
            data.Add("Total_Purchi", purchycount);
            data.Add("No_Of_Purchi", noofpurchy);

        }

        public void start(string fortnight, string categorycode, string canetype, string modecode, string purchycount, string noofpurchy, string ID, bool p4)
        {

            data.Clear();
           
            data.Add("Fort_Night", fortnight);
            data.Add("Cane_Category", categorycode);
            data.Add("Cane_Type", canetype);
            data.Add("Trans_Mode", modecode);
            data.Add("Total_Purchi", purchycount);
            data.Add("No_Of_Purchi", noofpurchy);
            data.Add("ID", ID, true);
            
            
            
        }

        public void Deleteby(string ID)
        {

            data.Clear();
            data.Add("ID", ID, true);
        }

        public DataTable GetLoatData(string Catagorycode)
        {
            DataSet ds = get_data_set("Select cane_type,ID from LoadType where cane_type=@Cane_Category", Parameter("Cane_Category", Catagorycode));

            if (ds != null)
            {
                return ds.Tables[0];
            }
            else
            {
                return null;
            }
        }

        public string GetCaneTypeName(string canetype)
        {
            return get_text_data("Select At_Name From activity_type where At_Code=" + canetype + "");
        }

        public int checkfortnight(string category, string canetypfe, string purchycount)
        {
            return Convert.ToInt32(get_text_data("select count(1) from  LoadType where  cane_type=" + category + " and cane_category=" + canetypfe + " and Total_Purchi=" + purchycount + ""));
          
        }

        public DataTable Getdata(string category, string canetypfe, string purchycount, string mode)
        {
            try
            {
                return get_data_set("Select Fort_Night,No_Of_Purchi,ID from LoadType  where  cane_type=" + category + " and Cane_Category=" + canetypfe + " and Total_Purchi=" + purchycount + " and Trans_Mode=" + mode + "").Tables[0];
            }
            catch (Exception ex)
            {               
                return null;
            }
            
        }

        public string Getmodename(string modename)
        {
            return get_text_data("Select md_name From mode where md_code=" + modename + "");
        }

        public string Getmodeweight(string modeweight)
        {
            return get_text_data("Select md_qty From mode where md_code=" + modeweight + "");
        }

      
    }
}
