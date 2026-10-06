using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using System.Data;  
using System.Configuration;  
using System.Web;  

using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes.Activity
{
public class SeedGatePassEntry:comman.Comman
    {


        public SeedGatePassEntry()
        {

        }

        public DataRow selectSeedGatePassEntryById(string SG_NUMBER)
        {
            string sql = "select * from SEED_GATEPASS  where SG_NUMBER='" + SG_NUMBER + "'";  

            return get_data_row( sql);  
        }
        public DataSet selectAllSeedGatePass(string VillCode, string SG_VILL, string v_name)
        {
            string sql = "select Sg.SG_NUMBER,Sg.SG_DATE,Sg.SG_TRUCK,Sg.SG_VILL,v.v_name,Sg.SG_GROW,g.g_name,Sg.SG_ARR_DATE,Sg.SG_DEP_DATE from SEED_GATEPASS Sg inner join Village v on Sg.SG_VILL=v.v_code inner join Grower g on Sg.SG_GROW=g.g_code where 1=1";  
            if (!string.IsNullOrEmpty(VillCode))
            {
                sql = sql + "and SG_VILL like '" + VillCode + "%'";  
            }
            if (!string.IsNullOrEmpty(SG_VILL))
            {
                sql = sql + "and  SG_VILL like '" + SG_VILL + "%'";  
            }
            if (!string.IsNullOrEmpty(v_name))
            {
                sql = sql + "and v_name like '" + v_name + "%'";  
            }


            return get_data_set( sql);  
        }

        public void Start(string SG_NUMBER, DateTime SG_DATE, string SG_TRUCK, string SG_VILL, string SG_GROW, string SG_VAR, string SG_ACDO, DateTime SG_ARR_DATE, DateTime SG_DEP_DATE,string SG_IGP_NUMBER,string SG_TR1_CODE,string SG_TR2_CODE,string SG_TRAVEL1,string SG_TRAVEL2,string SG_QUANTITY,string sg_season,string SG_GROSS,string SG_TARE,string SG_DEDUCTION,string SG_CANEPRICE,string SG_PREMIUM,string SG_HARWESTING,string SG_TRANSPORT,string SG_TOLLTAX,string sg_place,string sg_advance)
        {
            data.Clear();  
            data.Add("SG_NUMBER", SG_NUMBER,true);  
            data.Add("SG_DATE", SG_DATE.ToString("MM/dd/yyyy"));  
            data.Add("SG_TRUCK", SG_TRUCK);  
            data.Add("SG_VILL", SG_VILL);  
            data.Add("SG_GROW", SG_GROW);  
            data.Add("SG_VAR", SG_VAR);  
            data.Add("SG_ACDO", SG_ACDO);  
            data.Add("SG_ARR_DATE", SG_ARR_DATE.ToString("MM/dd/yyyy"));  
            data.Add("SG_DEP_DATE", SG_DEP_DATE.ToString("MM/dd/yyyy"));  
            data.Add("SG_IGP_NUMBER", SG_IGP_NUMBER);  
            data.Add("SG_TR1_CODE", SG_TR1_CODE);  
            data.Add("SG_TR2_CODE", SG_TR2_CODE);  
            data.Add("SG_TRAVEL1", SG_TRAVEL1);  
            data.Add("SG_TRAVEL2", SG_TRAVEL2);  
            data.Add("SG_QUANTITY", SG_QUANTITY);  
            data.Add("sg_season", sg_season);  

            data.Add("SG_GROSS", SG_GROSS);  
            data.Add("SG_TARE", SG_TARE);  
            data.Add("SG_DEDUCTION", SG_DEDUCTION);  
            data.Add("SG_CANEPRICE", SG_CANEPRICE);  
            data.Add("SG_PREMIUM", SG_PREMIUM);  

            data.Add("SG_HARWESTING", SG_HARWESTING);  
            data.Add("SG_TRANSPORT", SG_TRANSPORT);  
            data.Add("SG_TOLLTAX", SG_TOLLTAX);  
            data.Add("sg_place", sg_place);  
            data.Add("sg_advance", sg_advance);  
          
         
            



        }


        public void deleteby(string SG_NUMBER)
        {
            data.Clear();  
            data.Add("SG_NUMBER", SG_NUMBER);  
        }
    }


}
