using System;
using System.IO.Ports;

namespace VibrantLib.Classes
{
    public class DigitizerType
    {
        public void getWeight(SerialPort port, int Digitizer, out string s)
        {
            try
            {
                switch (Digitizer)
                {
                    case 1:
                        {
                            if (!port.IsOpen)
                                port.Open();
                            string weightStr = port.ReadTo("+");
                            if (weightStr.Length < 6) { s = ""; return; }
                            string k = weightStr.Substring(0, 6);
                            k = k.Replace(" ", "");
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            return;
                        }
                    case 2:
                        {
                            port.DiscardInBuffer();
                            string rowweight = port.ReadTo(".=");
                            int lenth = rowweight.Length;
                            string weight = rowweight.Substring((lenth - 6));
                            weight = weight.Replace(" ", "");
                            s = (Convert.ToInt32(weight)).ToString();
                            break;
                        }
                    case 3:
                        {
                            string weightStr = port.ReadTo("W");
                            if (weightStr.Length < 7) { s = ""; return; }
                            string k = weightStr.Substring(weightStr.Length - 7);
                            k = k.Replace(" ", "");
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            port.DiscardInBuffer();
                            return;
                        }
                    case 4:
                        {
                            string weightStr = port.ReadTo("\u0003");
                            if (weightStr.Length < 7) { s = ""; return; }
                            string k = weightStr.Substring(weightStr.Length - 7);
                            k = k.Replace(" ", "");
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            port.DiscardInBuffer();
                            return;
                        }
                    case 5:
                        {
                            string weightStr = port.ReadTo("KG");
                            if (weightStr.Length < 8) { s = ""; return; }
                            string k = weightStr.Substring(weightStr.Length - 8);
                            k = k.Replace(" ", "");
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            port.DiscardInBuffer();
                            return;
                        }
                    case 6:
                        {
                            string weightStr = port.ReadTo("M");
                            if (weightStr.Length < 7) { s = ""; return; }
                            string k = weightStr.Substring(weightStr.Length - 7);
                            k = k.Replace(" ", "");
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            port.DiscardInBuffer();
                            return;
                        }
                    case 7:
                        {

                            string weightStr = port.ReadLine();
                            string k = weightStr.Replace(" ", "").Replace(":", "");
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            port.DiscardInBuffer();
                            port.DiscardOutBuffer();
                            return;
                        }
                    case 8:
                        {

                            string weightStr = port.ReadTo("\u0003");                           
                            if (weightStr.Length < 7) { s = ""; return; }
                            string k = weightStr.Substring(weightStr.Length - 6);
                            k = k.Replace(" ", "");                          
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            port.DiscardInBuffer();
                            port.DiscardOutBuffer();
                            return;
                        }
                    case 9:
                        {
                            string weightStr = port.ReadLine();
                            weightStr = weightStr.Replace("kg", "");
                            weightStr = weightStr.Replace("ww", "");
                            string k = weightStr.Replace(" ", "");
                            int data = Convert.ToInt32(k);
                            s = data.ToString();
                            port.DiscardInBuffer();                          
                            return;
                        }
                    default:
                        {
                            s = "";
                            break;
                        }
                }
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
