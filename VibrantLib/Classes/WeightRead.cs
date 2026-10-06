using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class WeightRead
    {
        public static string Read(SerialPort port)
        {
            return PlusSixChar(port);
        }
        private static string ReadDynamic(SerialPort port)
        {
            string s = "";
            try
            {
                int lenth = 0;
                string rowweight = port.ReadExisting();
                int StartCharposition = -1;
                char sighn = '+';
                for (int i = 0; i < rowweight.Length; i++)
                {
                    int asciiv = 0;
                    try
                    {
                        asciiv = (int)rowweight[i];
                    }
                    catch (Exception)
                    {
                    }

                    if (asciiv == 45)
                    {
                        sighn = '-';
                    }
                    if (asciiv >= 48 && asciiv <= 57)
                    {
                        if (StartCharposition < 0)
                            StartCharposition = i;
                        lenth++;

                    }
                    if (StartCharposition >= 0 && (asciiv < 48 || asciiv > 57))
                    {
                        break;
                    }

                }
                string weight = sighn.ToString() + rowweight.Substring(StartCharposition, lenth);
                int data = Convert.ToInt32(weight);
                s = data.ToString();
                port.DiscardInBuffer();
            }
            catch (Exception ex)
            {

            }
            return s;
        }

        private static string PlusSixChar(SerialPort port)
        {
            string s = "";
            try
            {
                string weightStr = port.ReadExisting();
                int StartCharposition = weightStr.IndexOf('+');
                if (StartCharposition >= 0)
                {
                    string k = weightStr.Substring(StartCharposition + 1, 6);
                    int data = Convert.ToInt32(k);
                    s = data.ToString();
                    port.DiscardInBuffer();
                    port.DiscardOutBuffer();
                }
            }
            catch (Exception ex)
            {

            }
            
            return s;
        }

    }
}
