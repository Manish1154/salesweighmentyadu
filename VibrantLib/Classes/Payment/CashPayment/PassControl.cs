using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VibrantLib.Classes.Payment.CashPayment
{
   public class PassControl:comman.Comman
    {

        public string getPassword(string pass)
        {
            return get_text_data("Select TOP 1 1 from REMARK WHERE R_ID=2 and R_VALUE=@pass", Parameter("@pass", pass));
        }
    }
}
