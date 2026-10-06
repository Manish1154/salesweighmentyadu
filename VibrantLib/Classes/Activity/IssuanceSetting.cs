using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Parameters;

namespace VibrantLib.Classes.Activity
{
   public class IssuanceSetting:comman.Comman
    {
       public DataRow get_single_record()
       {
           string query = "Select top 1   S_LastSupTicket,S_LastSupTicketFac,S_TrollyPurchyMode,S_ExcessSup,S_ExcessSupMode,S_BurtCaneMode,S_CropCutMode,S_NormalMaxPurchy,S_BacklogMaxPurchy,S_MaxNoBadCane,S_BurntCaneSerial,S_CropCutSerial,S_PriorityPurchySerial,S_LoanPurchySerial,S_MinLoanPurchyAmount,S_LoanPurchyMode,S_JamaJariSerial from Season";
           return get_data_row(query);
       }
       public int updateSetting(string S_LastSupTicket, string S_LastSupTicketFac, string S_TrollyPurchyMode, string S_ExcessSup, string S_ExcessSupMode, string S_BurtCaneMode, string S_CropCutMode, string S_NormalMaxPurchy, string S_BacklogMaxPurchy, string S_MaxNoBadCane, string S_BurntCaneSerial, string S_CropCutSerial, string S_PriorityPurchySerial, string S_LoanPurchySerial, string S_MinLoanPurchyAmount, string S_LoanPurchyMode, string S_JamaJariSerial,bool lastissue)
       {
           //// using (SqlConnection connection = new SqlConnection(Constr.constr))
           {
               ////connection.Open();
               //// SqlCommand // cmd = new SqlCommand();
               string Query = "update Season set S_LastSupTicket=" + S_LastSupTicket + ",S_LastSupTicketFac=" + S_LastSupTicketFac + ",S_TrollyPurchyMode=" + S_TrollyPurchyMode + ",S_ExcessSup=" + S_ExcessSup + ",S_ExcessSupMode=" + S_ExcessSupMode + ",S_BurtCaneMode=" + S_BurtCaneMode + ",S_CropCutMode=" + S_CropCutMode + ",S_NormalMaxPurchy=" + S_NormalMaxPurchy + ",S_BacklogMaxPurchy=" + S_BacklogMaxPurchy + ",S_MaxNoBadCane=" + S_MaxNoBadCane + ",S_BurntCaneSerial=" + S_BurntCaneSerial + ",S_CropCutSerial=" + S_CropCutSerial + ",S_PriorityPurchySerial=" + S_PriorityPurchySerial + ",S_LoanPurchySerial=" + S_LoanPurchySerial + ",S_MinLoanPurchyAmount=" + S_MinLoanPurchyAmount + ",S_LoanPurchyMode=" + S_LoanPurchyMode + ",S_JamaJariSerial=" + S_JamaJariSerial + "";
               int a = 0;
               if(execute_non_query(Query))
               {
                   ControlParameters param = new ControlParameters();
                   if (execute_non_query("update parameters set booleanvalue=" + Convert.ToInt32(lastissue) + " where name='" + param.GetDatabaseKey(m => m.IssueLastPurchyAccordingMode)+"'"))
                   {
                       a = 1;
                   }
               }
               return a;
           }
       }
    }
}
