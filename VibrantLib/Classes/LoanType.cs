using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

namespace VibrantLib.Classes
{
   public class LoanType : comman.Comman
    {
       public LoanType()
        {
            TableName = "LoanType";  
        }
       public DataRow selectLoanTypeById(string LoanTCode)
       {
           string sql = "SELECT LT_LoanTCode,Lt_LoanTypeGroup,LT_LoanTName,LT_HinName,LT_LoPriority,LT_Description,LT_LoanDed from LoanType where LT_LoanTCode='" + LoanTCode + "' ";

           return get_data_row( sql);
       }
       public DataSet selectLoanTypeAll(string LoanTCode, string LoanTName)
       {
           string query = "SELECT LT_LoanTCode,LT_LoanTName,LT_HinName,LT_LoPriority,LT_Description,LT_LoanDed from LoanType where isnull(LT_LoanTCode,'') like @LoanTCode and isnull(LT_LoanTName,'') like @LoanTName ";
           return get_data_set(query, Parameter("@LoanTCode", "%" + LoanTCode.Trim() + "%"), Parameter("@LoanTName", "%" + LoanTName.Trim() + "%"));
       }
       
       public void Start(string LoanTCode, string LoanTName, string HinName, string Description,string LoanDed,string Priority,string LoanGroup)
       {
           data.Clear();
           data.Add("LT_LoanTCode", LoanTCode, true);
           data.Add("LT_LoanTName", LoanTName);
           data.Add("LT_HinName", HinName);
           data.Add("LT_Description", Description);
           data.Add("LT_LoanDed", LoanDed);
           data.Add("LT_LoPriority", Priority);
           data.Add("Lt_LoanTypeGroup", LoanGroup);
           data.Add("Lt_Cr_by", Constr.currentuser);
           data.Add("Lt_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));   

       }
       public void Start(string LoanTCode, string LoanTName, string HinName, string Description, string LoanDed, bool isUpdate, string Priority, string LoanGroup)
       {
           data.Clear();
           data.Add("LT_LoanTCode", LoanTCode, true);
           data.Add("LT_LoanTName", LoanTName);
           data.Add("LT_HinName", HinName);
           data.Add("LT_Description", Description);
           data.Add("LT_LoanDed", LoanDed);
           data.Add("LT_LoPriority", Priority);
           data.Add("Lt_LoanTypeGroup", LoanGroup);
           data.Add("Lt_up_by", Constr.currentuser);
           data.Add("Lt_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
       }

       public void Start(string LoanTCode, string Priority)
       {
           data.Clear();
           data.Add("LT_LoanTCode", LoanTCode, true);
           data.Add("LT_LoPriority", Priority);
           data.Add("Lt_up_by", Constr.currentuser);
           data.Add("Lt_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
       }

       public void deleteby(string LoanTCode)
       {
           data.Clear();
           data.Add("LT_LoanTCode", LoanTCode, true);
       }

       public DataTable get_all_loantype()
       {
           string query = "select lt_loantcode,lt_loantname,lt_hinname,LT_LoPriority from loantype";
           DataSet ds = get_data_set(query);
           return ds.Tables.Count == 0 ? null : ds.Tables[0];
       }

       public string GetLoanPriority(string LoanPCode)
       {
           return get_text_data("Select LT_LoPriority from LoanType where LT_LoPriority=" + LoanPCode.Trim() + "");
       }

       public string GetLoanType(string code)
       {
           return get_text_data("select LT_LoanTName from LoanType where LT_LoanTCode=" + code + "");
       }
    }
}
