using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    class CentreToken:comman.Comman
    {
        public CentreToken()
        {
            TableName = "Ttoken";
        }
        public void start(string code, string name, string hindiname, string b_address, string b_maincd, string b_own_IFSC_Code, string b_other)
        {
            data.Clear();
            data.Add("b_code", code, true);
            data.Add("b_name", name);
            data.Add("b_hname", hindiname);
            data.Add("b_maincd", b_maincd);
            data.Add("b_address", b_address);
            data.Add("b_own_IFSC_Code", b_own_IFSC_Code);
            data.Add("b_other", b_other);
        }
    }
}
