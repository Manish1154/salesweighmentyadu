using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
   public class Alignment
    {
        public string PutLeft(string Data, Char PutChar, int len)
        {
            if (Data == null) { Data = ""; }
            Data = Data.Trim();
            if (Data.Length == len)
            {
                return Data;
            }
            else if (Data.Length > len)
            {
                return Data.Substring(0, len);
            }
            else if (Data.Length < len)
            {
                int rem = len - Data.Length;
                string RDate = new string(PutChar, rem);
                return Data = RDate + Data;
            }
            return "";
        }
        public string PutRight(string Data, Char PutChar, int len)
        {
            if (Data == null) { Data = ""; }

            if (Data.Length > len)
            {
                Data = Data.Substring(0, len);
            }
            Data = Data.Trim();
            if (Data.Length == len)
            {
                return Data;
            }
            else if (Data.Length > len)
            {
                return Data.Substring(0, len);
            }
            else if (Data.Length < len)
            {
                int rem = len - Data.Length;
                string RDate = new string(PutChar, rem);
                return Data = Data + RDate;
            }
            return "";
        }
    }
}
