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
public class SeedReservationEntry:comman.Comman
    {
        public SeedReservationEntry()
        {

        }

        public DataRow selectSeedReservationById(string SR_DOC_NO)
        {
            string query = "Select * From SEED_RESERVATION where SR_DOC_NO=" + SR_DOC_NO + "";  
            return get_data_row( query);  
        }
        public void Start(string SR_DOC_NO, DateTime SR_DATE, string SR_VILL, string SR_GROW, string SR_VAR, string SR_QTY, string SR_AMOUNT, string SR_ADVANCE, string SR_Acdo, string sr_season, string SR_Rate)
        {
            data.Add("SR_DOC_NO", SR_DOC_NO, true);  
            data.Add("SR_DATE", SR_DATE.ToString("MM/dd/yyyy"));  
            data.Add("SR_VILL", SR_VILL);  
            data.Add("SR_GROW", SR_GROW);  
            data.Add("SR_VAR", SR_VAR);  
            data.Add("SR_QTY", SR_QTY);  
            data.Add("SR_AMOUNT", SR_AMOUNT);  
            data.Add("SR_ADVANCE", SR_ADVANCE);  
            data.Add("SR_Acdo", SR_Acdo);  
            data.Add("sr_season", sr_season);  
            data.Add("SR_Rate", SR_Rate);  
           

        }

        public DataSet selectSeedRsvAll(string SR_VILL, string VillCode, string VillName)
        {
            string sql = "Select SEED_RESERVATION.SR_DOC_NO,SEED_RESERVATION.SR_DATE,SEED_RESERVATION.SR_VILL,SEED_RESERVATION.SR_GROW ,SEED_RESERVATION.SR_QTY, SEED_RESERVATION.SR_AMOUNT,SEED_RESERVATION.SR_ADVANCE,SEED_RESERVATION.SR_Rate,Village.v_name," +
"(select g_name from Grower where g_code=SEED_RESERVATION.SR_GROW) as Grower from SEED_RESERVATION inner join  Village  on SEED_RESERVATION.SR_VILL=Village.v_code where 1=1";  
            if (!string.IsNullOrEmpty(SR_VILL))
            {
                sql = sql + "and SR_VILL like '" + SR_VILL + "%'";  
            }
            if (!string.IsNullOrEmpty(VillCode))
            {
                sql = sql + "and  SR_VILL like '" + VillCode + "%'";  
            }
            if (!string.IsNullOrEmpty(VillName))
            {
                sql = sql + "and v_name like '" + VillName + "%'";  
            }

            return get_data_set( sql);  

        }
        public void deleteby(string SR_DOC_NO)
        {
            data.Add("SR_DOC_NO", SR_DOC_NO, true);  


        }
    }
}
