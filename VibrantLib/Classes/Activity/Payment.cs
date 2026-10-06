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
public class Payment:comman.Comman
    {
        public Payment()
        {
            
        }
 
   
        public void AddPayment(string PY_NUMBER, string PY_DATE, string PY_BANK, string PY_CHQ_NO, string PY_CHQ_DATE, string PY_AMOUNT, string PY_VILLAGE, string PY_GROWER, string PY_TRANSPORTER, string PY_VOUCHER_NO, string PY_DOC_NO, string PY_SEASON)
        {
           execute_non_query( "Insert into PAYMENTS(PY_NUMBER, PY_DATE, PY_BANK,PY_CHQ_NO, PY_CHQ_DATE,PY_AMOUNT ,PY_VILLAGE,PY_GROWER,PY_TRANSPORTER,PY_VOUCHER_NO,PY_DOC_NO,PY_SEASON) values('" + PY_NUMBER + "','" + PY_DATE + "','" + PY_BANK + "','" + PY_CHQ_NO + "','" + PY_CHQ_DATE + "','" + PY_AMOUNT + "','" + PY_VILLAGE + "','" + PY_GROWER + "','" + PY_TRANSPORTER + "','" + PY_VOUCHER_NO + "','" + PY_DOC_NO + "','" + PY_SEASON + "')");  
        }

        public void UpdatePayment(string PY_NUMBER, string PY_DATE, string PY_BANK, string PY_CHQ_NO, string PY_CHQ_DATE, string PY_AMOUNT, string PY_VILLAGE, string PY_GROWER, string PY_TRANSPORTER, string PY_VOUCHER_NO, string PY_DOC_NO, string PY_SEASON)
        {
           execute_non_query( "Update PAYMENTS  set PY_DATE='" + PY_DATE + "', PY_BANK='" + PY_BANK + "',PY_CHQ_NO='" + PY_CHQ_NO + "' ,PY_CHQ_DATE='" + PY_CHQ_DATE + "',PY_AMOUNT='" + PY_AMOUNT + "', PY_VILLAGE='" + PY_VILLAGE + "',PY_GROWER='" + PY_GROWER + "',PY_TRANSPORTER='" + PY_TRANSPORTER + "',PY_VOUCHER_NO='" + PY_VOUCHER_NO + "',PY_DOC_NO='" + PY_DOC_NO + "',PY_SEASON='" + PY_SEASON + "',where PY_NUMBER='" + PY_NUMBER + "'");  
        }
        public void DeletePayment(string PY_NUMBER)
        {
           execute_non_query( "Delete From PAYMENTS where PY_NUMBER='" + PY_NUMBER + "'");  
        }
        public DataRow selectPaymentById(string PY_NUMBER)
        {
            string sql = "select *  from PAYMENTS  where PY_NUMBER='" + PY_NUMBER + "'";  

            return get_data_row( sql);  
        }
        public DataSet selectPaymentAll(string PY_NUMBER, string PY_VILLAGE, string VillageName)
        {
            string sql = "select Grower.g_name, Village.v_name,PAYMENTS.* from PAYMENTS inner join Grower on PAYMENTS.PY_GROWER=Grower.g_code inner join Village on PAYMENTS.PY_VILLAGE=Village.v_code  where 1=1";  
            if (!string.IsNullOrEmpty(PY_NUMBER))
            {
                sql = sql + "and PY_NUMBER like '" + PY_NUMBER + "%'";  
            }
            if (!string.IsNullOrEmpty(PY_VILLAGE))
            {
                sql = sql + "and  PY_VILLAGE like '" + PY_VILLAGE + "%'";  
            }
            if (!string.IsNullOrEmpty(VillageName))
            {
                sql = sql + "and v_name like '" + VillageName + "%'";  
            }


            return get_data_set( sql);  
        }

        public void Start(string PY_NUMBER, DateTime PY_DATE, string PY_BANK, string PY_CHQ_NO, DateTime PY_CHQ_DATE, string PY_AMOUNT, string PY_VILLAGE, string PY_GROWER, string PY_TRANSPORTER, string PY_VOUCHER_NO, string PY_DOC_NO, string PY_SEASON)
        {
            data.Add("PY_NUMBER", PY_NUMBER,true);  
            data.Add("PY_DATE", PY_DATE.ToString("MM/dd/yyyy"));  
            data.Add("PY_BANK", PY_BANK);  
            data.Add("PY_CHQ_NO", PY_CHQ_NO);  
            data.Add("PY_CHQ_DATE", PY_CHQ_DATE.ToString());  
            data.Add("PY_AMOUNT", PY_AMOUNT);  
            data.Add("PY_VILLAGE", PY_VILLAGE);  
            data.Add("PY_GROWER", PY_GROWER);  
            data.Add("PY_TRANSPORTER", PY_TRANSPORTER);  
            data.Add("PY_VOUCHER_NO", PY_VOUCHER_NO);  
            data.Add("PY_DOC_NO", PY_DOC_NO);  
            data.Add("PY_SEASON", PY_SEASON);  


        }

        public void deleteby(string PY_NUMBER)
        {
            data.Add("PY_NUMBER", PY_NUMBER, true);  
            


        }
    }
}
