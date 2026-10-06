using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Enquiry
{
    public class CardEnquiry:comman.Comman
    {
        public System.Data.DataRow getCardDeatils(string cardnumber)
        {
            return get_data_row("Select sc_number,sc_cardnumber,sc_status,sc_crd_run_status,sc_mode,md_name from cardnumber join Mode on md_code=sc_mode where sc_cardnumber=@code", Parameter("@code", cardnumber));
        }
    }
}
