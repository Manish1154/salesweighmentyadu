using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  
using System.Data;  

namespace VibrantLib.Classes.Activity
{
public class Expenses : comman.Comman
    {
        public Expenses()
        {

        }
        public void start(string DocNo,string Date,string Zone,string Activity,string Officer,string AccountCode,string Amount,string StoreAmount,string LoanAmount,string CashAmount, string status)
        {
            data.Clear();  
            data.Add("DocNo", DocNo, true);  
            data.Add("Date",Date);  
            data.Add("Zone",Zone);  
            data.Add("Activity",Activity);  
            data.Add("Officer",Officer);  
            data.Add("AccountCode",AccountCode);  
            data.Add("Amount",Amount);  
            data.Add("StoreAmount",StoreAmount);  
            data.Add("LoanAmount",LoanAmount);  
            data.Add("CashAmount",CashAmount);  
            data.Add("Status",status);  
        }
        public void start(string DocNo)
        {
            data.Clear();  
            data.Add("DocNo", DocNo, true);  
            
        }
        //public DataSet selectExpenses(string No, string Code, string Name)
        //{
        //    string query = "Select DocNo,Date,Zone,Activity,Officer,AccountCode,Amount,StoreAmount,LoanAmount,CashAmount,Status from Expenses_Entry where DocNo like @No and Zone like @zone and Activity like @activity";  
        //    return get_data_set( query, new SqlParameter("No", "%" + No + "%"), new SqlParameter("zone", "%" + Code + "%"), new SqlParameter("activity", "%" + Name + "%"));  
        //}
        public DataRow selectExpensesbyId(string DocNo)
        {
            string query = "Select * From Expenses_Entry where DocNo="+DocNo+"";  
            return get_data_row(query);  
        }
    }
}
   
