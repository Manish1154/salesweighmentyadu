using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
   public class PurchyAgainstLoan:comman.Comman
    {

       public PurchyAgainstLoan()
       {
           TableName = "PURCHYWISELOAN";
       }

        public System.Data.DataRow getMillPurchyData(string MillPurchyNo)
        {
            DataRow drData = get_data_row("Select v_code,v_name from Issued join Village on v_code=IS_VILL and IS_STATUS=5  where IS_NO=@MNo ", Parameter("@MNo", MillPurchyNo));            
            return drData;
        }

        public DataRow GetGrowerData(string MillPur, string Grow)
        {
            DataRow drData= get_data_row("Select g_name,g_father from Issued join GROWER on IS_VILL=g_vill and IS_GROW=g_code where g_code=@grow and IS_NO=@MNo", Parameter("@grow", Grow), Parameter("@MNo", MillPur));            
            return drData;
        }

        public string getLoanTypeName(string code)
        {
            return get_text_data("Select LT_LoanTName from LoanType where LT_LoanTCode=@code", Parameter("@code",code));
        }

        public string getApproveBy(string code)
        {
            return get_text_data("Select u_name from Users where u_code=@code", Parameter("@code", code));
        }

        public void start(string IndentNo,string VillCode,string GroCode,string LoanType,string ApprovedBy,string LoanAmount,string Document,string LoanDate)
        {
            data.Clear();           
            data.Add("PWL_INDNO", IndentNo);
            data.Add("PWL_GROW", GroCode);
            data.Add("PWL_VILL", VillCode);
            data.Add("PWL_TYPE", LoanType);
            data.Add("PWL_APPBY", ApprovedBy);
            data.Add("PWL_AMT", LoanAmount);
            data.Add("PWL_DATE", LoanDate);
            data.Add("PWL_DOC", Document);
            data.Add("PWL_CR_BY", Constr.currentuser);            
        }

        public DataTable GetGridData(string MillPurchyNo)
        {
            return get_data_set("Select PWL_ID ID,PWL_INDNO 'Indent No',V_name 'Vill',g_name 'Grow',LT_LoanTName 'Loan',PWL_AMT 'Amount' from PURCHYWISELOAN  join grower on g_vill=PWL_VILL and g_code=PWL_GROW  join Village on v_code=PWL_VILL  join LoanType on PWL_TYPE=LT_LoanTCode  where PWL_INDNO=@code", Parameter("@code", MillPurchyNo)).Tables[0];
        }

        public DataRow getLoanData(string id)
        {
            return get_data_row("Select PWL_INDNO,PWL_GROW,g_name,g_father,PWL_VILL,v_name,PWL_APPBY,u_name,PWL_AMT,convert(varchar,PWL_DATE,103)PWL_DATE, PWL_TYPE,LT_LoanTName,PWL_DOC from PURCHYWISELOAN   join grower on PWL_GROW=g_code and PWL_VILL=g_vill   join Village on PWL_VILL=v_code   join Users on u_code=PWL_APPBY   join LoanType on PWL_TYPE=LT_LoanTCode  where PWL_ID=@code", Parameter("@code", id));
        }       
        public void start(string IndentNo,string VillCode,string GroCode,string LoanType,string ApprovedBy,string LoanAmount,string Document,string LoanDate, string ID)
        {
            data.Clear();
            data.Add("PWL_ID", ID,true);        
            data.Add("PWL_INDNO", IndentNo);
            data.Add("PWL_GROW", GroCode);
            data.Add("PWL_VILL", VillCode);
            data.Add("PWL_TYPE", LoanType);
            data.Add("PWL_APPBY", ApprovedBy);
            data.Add("PWL_AMT", LoanAmount);
            data.Add("PWL_DATE", LoanDate);
            data.Add("PWL_DOC", Document);            
            data.Add("PWL_UP_BY", Constr.currentuser);
            data.Add("PWL_UP_DATE",true);    
        }

        public void start(string id)
        {
            data.Clear();
            data.Add("PWL_ID", id, true);
        }

        public string getPurchyLoan(string Code)
        {
            return get_text_data("Select isnull(SUM(PWL_AMT),0) from PURCHYWISELOAN where PWL_INDNO=@code", Parameter("@code", Code));
        }
    }
}
