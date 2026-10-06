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
public class PaymentRecieptEntry : comman.Comman
    {
        public PaymentRecieptEntry()
        {

        }
        public DataRow selectPaymentRecieptById(string PYR_SlipNo)
        {
            string sql = "select *  from PaymentRecieptEntry  where PYR_SlipNo='" + PYR_SlipNo + "'";  

            return get_data_row( sql);  
        }
        public DataSet selectAllPaymentReciept(string PYR_SlipNo, string PYR_Village, string VillageName)
        {
            string sql = "select Grower.g_name, Village.v_name,activity.A_Name,PaymentRecieptEntry.* from PaymentRecieptEntry inner join Grower on PaymentRecieptEntry.PYR_Grower=Grower.g_code inner join Village on PaymentRecieptEntry.PYR_Village=Village.v_code  inner join Activity on PaymentRecieptEntry.PYR_Activity=activity.A_code where 1=1";  
            if (!string.IsNullOrEmpty(PYR_SlipNo))
            {
                sql = sql + "and PYR_SlipNo like '" + PYR_SlipNo + "%'";  
            }
            if (!string.IsNullOrEmpty(PYR_Village))
            {
                sql = sql + "and  PYR_Village like '" + PYR_Village + "%'";  
            }
            if (!string.IsNullOrEmpty(VillageName))
            {
                sql = sql + "and v_name like '" + VillageName + "%'";  
            }


            return get_data_set( sql);  
        }

        public void Start(string PYR_SlipNo, DateTime PYR_Date, string PYR_Amount, string PYR_Village, string PYR_Grower, string PYR_Activity, string PYR_Remark)
        {
            data.Add("PYR_SlipNo", PYR_SlipNo, true);  
            data.Add("PYR_Date", PYR_Date.ToString("MM/dd/yyyy"));  
            data.Add("PYR_Amount", PYR_Amount);  
            data.Add("PYR_Village", PYR_Village);  
            data.Add("PYR_Grower", PYR_Grower);  
            data.Add("PYR_Activity", PYR_Activity);  
            data.Add("PYR_Remark", PYR_Remark);  


        }
        public void start(string PYR_SlipNo)
        {
            data.Clear();  
            data.Add("PYR_SlipNo", PYR_SlipNo, true);  

        }

    }
}
