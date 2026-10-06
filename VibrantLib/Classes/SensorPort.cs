using System;
using System.IO.Ports;
using System.Threading;

namespace VibrantLib.Classes
{
    public class SensorPort
    {
        public  void getData(SerialPort port, out bool ButtonPressed,out bool StartFound,out bool MidFound,out bool ENDFound,out bool IsOk,out decimal _VoltageFound)
        {
            try
            {
                ButtonPressed = false;
                StartFound = false;
                MidFound = false;
                ENDFound = false;
                _VoltageFound = 0;
                IsOk = false;
                Thread.Sleep(200);
                string MainData = port.ReadExisting();
                string[] lines = MainData.Split(new string[] { Environment.NewLine }, StringSplitOptions.None);
                if (lines.Length > 2)
                {
                    for (int i = (lines.Length - 1); i >= 0; i--)
                    {
                        string Data = lines[i].Trim();
                        string[] Mainlines = Data.Split(new string[] { "^^" }, StringSplitOptions.None);
                        if (Mainlines.Length == 6)
                        {                           
                            string LightData = Mainlines[0];
                            string GreenButtonData = Mainlines[1];
                            if (!(GreenButtonData.Equals("BTN:0") || GreenButtonData.Equals("BTN:1")))
                            {
                                continue;
                            }
                            string StartFlag = Mainlines[2];
                            if (!(StartFlag.Equals("Start:0") || StartFlag.Equals("Start:1")))
                            {
                                continue;
                            }
                            string MidFlag = Mainlines[3];
                            if (!(MidFlag.Equals("Mid:0") || MidFlag.Equals("Mid:1")))
                            {
                                continue;
                            }
                            string EndFlag = Mainlines[4];
                            if (!(EndFlag.Equals("End:0") || EndFlag.Equals("End:1")))
                            {
                                continue;
                            }
                            string Voltage = Mainlines[5];
                            string[] Vol = Voltage.Split(':');                          
                            if (Vol.Length != 2)
                            {
                                continue;
                            }
                            decimal.TryParse(Vol[1].ToLower(), out _VoltageFound);
                            if (GreenButtonData.Equals("BTN:1"))
                            {
                                ButtonPressed = true;
                            }
                            else
                            {
                                ButtonPressed = false;
                            }

                            if (StartFlag.Equals("Start:1"))
                            {
                                StartFound = true;
                            }
                            else
                            {
                                StartFound = false;
                            }

                            if (MidFlag.Equals("Mid:1"))
                            {
                                MidFound = true;
                            }
                            else
                            {
                                MidFound = false;
                            }
                            if (EndFlag.Equals("End:1"))
                            {
                                ENDFound = true;
                            }
                            else
                            {
                                ENDFound = false;
                            }
                            IsOk = true;
                            //string FinalData = LightData + " " + GreenButtonData + " " + StartFlag + " " + MidFlag + " " + EndFlag;
                            //AppendText("Data " + Hkl + "  " + FinalData, richTextBox1);
                            break;
                        }
                    }
                }
                port.DiscardInBuffer();
                port.DiscardOutBuffer();
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
