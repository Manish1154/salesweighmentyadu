using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Payment.CashPayment
{
   public class PaymentDateOpen:comman.Comman
    {
       public PaymentDateOpen()
       {
           TableName = "CashPaymentOpen";
       }
        public string getSocietyName(string Code)
        {
            return get_text_data("Select so_name from society where so_code=@code", Parameter("@code", Code));
        }

        public string getCentreName(string Code)
        {
            return get_text_data("Select c_name from Centre where c_code=@code", Parameter("@code", Code));
        }
        public void start(string soc, string centre, string ear, string gen, string rej,DateTime dt)
        {
            
            data.Clear();
            //OP_SOC, OP_CNT, OP_DT, OP_EAR, OP_GEN, OP_REJ, OP_FLAG, OP_CR_BY, OP_CR_DATE             
            data.Add("OP_SOC", soc);
            data.Add("OP_CNT", centre);
            data.Add("OP_DT", dt.ToString("MM/dd/yyyy"));
            data.Add("OP_EAR", ear);
            data.Add("OP_GEN", gen);
            data.Add("OP_REJ", rej);
            data.Add("OP_FLAG", "0");
            data.Add("OP_CR_BY", Constr.currentuser);
            data.Add("OP_CR_DATE", true);            
        }

        public string CheckData(string soc, string cnt, DateTime dt)
        {
            string Date = ((dt.Day.ToString().Trim().Length == 1 ? "0" + dt.Day.ToString() : dt.Day.ToString()) + "/" + (dt.Month.ToString().Trim().Length == 1 ? "0" + dt.Month.ToString() : dt.Month.ToString()) + "/" + dt.Year.ToString());
            return get_text_data("Select top 1 1  from dbo.CashPaymentOpen where op_soc=@soc and op_cnt=@cnt and CONVERT(varchar,op_dt,103)=@dt", Parameter("@soc", soc), Parameter("@cnt", cnt), Parameter("@dt", Date));
        }
    }
}
