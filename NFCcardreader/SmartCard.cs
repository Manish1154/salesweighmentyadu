using VIBACR120;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace NFCcardreader
{
   public class SmartCard
    {
        clsSmartCardManager _clsSmartCardManager = new clsSmartCardManager();        
        public string getCardNumber(out bool Isconnected)
        {
            try
            {
                if (_clsSmartCardManager.Ensure_CardReaderOpen())
                {
                    if (_clsSmartCardManager.GetCardHexaSno().Length > 0)
                    {
                        string data = _clsSmartCardManager.GetCardHexaSno();                      
                        _clsSmartCardManager.Close_CardReader();
                        _clsSmartCardManager.Dispose();
                        Isconnected = true;
                        return data;
                    }
                    else if (_clsSmartCardManager.g_isConnected)
                    {                       
                        _clsSmartCardManager.Close_CardReader();
                        _clsSmartCardManager.Dispose();
                        Isconnected = true;
                        return "";
                    }
                }
                else
                {
                    MessageBox.Show("Reader Not Connected");
                    Isconnected = false;
                    return "";
                }
            }
            catch (Exception ex)
            {
                _clsSmartCardManager.Dispose();
                throw;
            }
            Isconnected = false;
            return "";
        }
    }
}
