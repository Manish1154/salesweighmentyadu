using System;
using System.IO.Ports;

namespace MandiWeighment
{
    internal sealed class DigitizerType
    {
        internal void getWeight(SerialPort port, int digitizer, out string value)
        {
            string weight;
            switch (digitizer)
            {
                case 1:
                    if (!port.IsOpen)
                        port.Open();
                    weight = port.ReadTo("+");
                    if (weight.Length < 6) { value = ""; return; }
                    weight = weight.Substring(0, 6);
                    break;
                case 2:
                    port.DiscardInBuffer();
                    weight = port.ReadTo(".=");
                    weight = weight.Substring(weight.Length - 6);
                    break;
                case 3:
                    weight = port.ReadTo("W");
                    if (weight.Length < 7) { value = ""; return; }
                    weight = weight.Substring(weight.Length - 7);
                    break;
                case 4:
                    weight = port.ReadTo("\u0003");
                    if (weight.Length < 7) { value = ""; return; }
                    weight = weight.Substring(weight.Length - 7);
                    break;
                case 5:
                    weight = port.ReadTo("KG");
                    if (weight.Length < 8) { value = ""; return; }
                    weight = weight.Substring(weight.Length - 8);
                    break;
                case 6:
                    weight = port.ReadTo("M");
                    if (weight.Length < 7) { value = ""; return; }
                    weight = weight.Substring(weight.Length - 7);
                    break;
                case 7:
                    weight = port.ReadLine().Replace(":", "");
                    break;
                case 8:
                    weight = port.ReadTo("\u0003");
                    if (weight.Length < 7) { value = ""; return; }
                    weight = weight.Substring(weight.Length - 6);
                    break;
                case 9:
                    weight = port.ReadLine().Replace("kg", "").Replace("ww", "");
                    break;
                default:
                    value = "";
                    return;
            }
            value = Convert.ToInt32(weight.Replace(" ", "")).ToString();
            if (digitizer >= 3)
                port.DiscardInBuffer();
            if (digitizer == 7 || digitizer == 8)
                port.DiscardOutBuffer();
        }
    }
}
