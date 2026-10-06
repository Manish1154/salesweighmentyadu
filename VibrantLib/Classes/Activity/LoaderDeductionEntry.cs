using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
  public class LoaderDeductionEntry:comman.Comman
    {
      public LoaderDeductionEntry()
      {
          TableName = "Deduction";
      }
      public string getLoaderName(string Code)
      {
          return get_text_data("Select Co_Name from Contract where Co_Code=@code", Parameter("@code", Code));
      }

      public string getDedName(string Code)
      {
          return get_text_data("Select DT_Name from DeductionType where DT_IsLoad=1 and DT_ID=@code", Parameter("@code", Code));
      }

      public string getUserName(string Code)
      {
          return get_text_data("Select u_name from Users where U_code=@code", Parameter("@code", Code));
      }
      public void start(string TransCode, string DedType, string ApprovedBy, string Document, DateTime dt, string DedAmount, string Desc)
      {
          data.Clear();
          data.Add("TD_Code", TransCode);
          data.Add("TD_Ded_Type", DedType);
          data.Add("TD_AppBY", ApprovedBy);
          data.Add("TD_Doc", Document);
          data.Add("TD_Date", dt.ToString("MM/dd/yyyy"));
          data.Add("TD_Des", Desc);
          data.Add("TD_Amount", DedAmount);//
          data.Add("TD_IS_Trans", "0");
          data.Add("TD_Cr_By", Constr.currentuser);
          data.Add("TD_Cr_Date", true);
      }

      public System.Data.DataTable GetDataForGrid(string Code)
      {
          return get_data_set("Select TD_ID ID, co_code 'Loader Code',co_name 'Name',DT_Name 'Type Name',TD_Amount 'Amount',u_name 'Approve By' from Deduction  join  Contract on Co_Code=TD_Code  join  DeductionType on DT_ID=TD_Ded_Type   join  Users on u_code=TD_AppBY   where TD_Code=@code and TD_IS_Trans=0", Parameter("@code", Code)).Tables[0];
      }

      public System.Data.DataRow getTransportDedByID(string ID)
      {
          return get_data_row("Select TD_COde,TD_Ded_Type,TD_Amount,TD_AppBY,TD_Date,TD_Ded_Type,TD_Des,TD_Doc,TD_AppBY  from Deduction where TD_IS_Trans=0 and td_Status=1 and TD_ID=@code", Parameter("@code", ID));
      }

      public void start(string TransCode, string DedType, string ApprovedBy, string Document, DateTime dt, string DedAmount, string Desc, string TranID)
      {
          data.Clear();
          data.Add("TD_ID", TranID, true);
          data.Add("TD_Code", TransCode);
          data.Add("TD_Ded_Type", DedType);
          data.Add("TD_AppBY", ApprovedBy);
          data.Add("TD_Doc", Document);
          data.Add("TD_Date", dt.ToString("MM/dd/yyyy"));
          data.Add("TD_Des", Desc);
          data.Add("TD_Amount", DedAmount);
          data.Add("TD_IS_Trans", "0");
          data.Add("TD_Up_By", Constr.currentuser);
          data.Add("TD_Up_Date", true);
      }
      public void start(string TranID)
      {
          data.Clear();
          data.Add("TD_ID", TranID, true);
      }
    }
}
