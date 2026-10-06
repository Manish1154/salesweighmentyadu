using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
  public  class PaymentLock:comman.Comman
    {
      public PaymentLock()
      {
          TableName = "MILL_PUR";
      }
      public DataRow getData(string purno)
      {
          string Query = "Select CONVERT(nvarchar,M_DATE,103) MDate,g_name,g_father,M_IND_NO,M_PAY_LOCK,M_FinalWt,M_AMOUNT from MILL_PUR m join Grower g on m.M_GROW=g.g_code and m.M_VILL=g.g_vill where m.M_NUMBER=@purno ";
          return get_data_row(Query, Parameter("@purno", purno));
      }

      public DataRow getDataP(string purno)
      {
          string Query = "Select CONVERT(nvarchar,M_DATE,103) MDate,g_name,g_father,M_IND_NO,M_PAY_LOCK,M_FinalWt,M_AMOUNT from Purchase m join Grower g on m.M_GROW=g.g_code and m.M_VILL=g.g_vill where m.M_NUMBER=@purno ";
          return get_data_row(Query, Parameter("@purno", purno));
      }

      public string getReasonName(string Code)
      {

          return get_text_data("Select re_Name from reason where re_code=@code", Parameter("@code", Code));
      }
      public string CheckAdvance(string purno)
      {
          string Query = "Select 1 from MILL_PUR where M_ADV_AMT=0 and M_NUMBER=@purno and not exists(Select 1 from Payment where P_MPUR_NO=M_NUMBER) and not exists(Select 1 from PurchasePay where P_MPUR_NO=M_NUMBER)";
          return get_text_data(Query, Parameter("@purno", purno));
      }

      public string CheckAdvanceP(string purno)
      {
          string Query = "Select 1 from Purchase where M_ADV_AMT=0 and M_NUMBER=@purno and not exists(Select 1 from Payment where P_MPUR_NO=M_NUMBER) and not exists(Select 1 from PurchasePay where P_MPUR_NO=M_NUMBER)";
          return get_text_data(Query, Parameter("@purno", purno));
      }

      public int LockPurchy(string code,string rcode)
      {
          string Query = "update MILL_PUR set M_PAY_LOCK="+rcode+",M_Pay_Lock_Dt='"+Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")+"',M_Pay_Lock_opr="+Constr.currentuser+" where M_NUMBER="+code+"";

        if(execute_non_query( Query))
        {
            return 1;
        }
        else
        {
            return 0;
        }
      }

      public int LockPurchyP(string code, string rcode)
      {
          string Query = "update Purchase set M_PAY_LOCK=" + rcode + ",M_Pay_Lock_Dt='" + Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss") + "',M_Pay_Lock_opr=" + Constr.currentuser + " where M_NUMBER=" + code + "";

          if(execute_non_query( Query))
          {
              return 1;
          }
          else
          {
              return 0;
          }
      }

      public string getLockCondition(string purno)
      {
          string Query = "Select 1 from MILL_PUR where M_PAY_LOCK=0 and M_NUMBER=@purno";
          return get_text_data(Query, Parameter("@purno", purno));
      }

      public string checkIsLocked(string purno)
      {
          string Query = "Select M_PAY_LOCK from MILL_PUR where M_NUMBER=@purno";
          return get_text_data(Query, Parameter("@purno", purno));
      }

      public string checkIsLockedP(string purno)
      {
          string Query = "Select M_PAY_LOCK from Purchase where M_NUMBER=@purno";
          return get_text_data(Query, Parameter("@purno", purno));
      }
    }
}
