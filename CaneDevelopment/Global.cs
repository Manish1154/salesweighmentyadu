using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CaneDevelopment
{
    public class Global
    {
        public static string ShowStatusMessage
        {
            get
            {
                return Program.mainform.SetStatusMessage;
            }
            set
            {
                Program.mainform.SetStatusMessage = value;
            }
        }
        public static string ShowStatus
        {
            get
            {
                return Program.mainform.Current_Status;
            }
            set
            {
                Program.mainform.Current_Status = value;
            }
        }
    }
}
