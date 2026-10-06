using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

namespace VibrantLib.Classes.Weighment
{
    public class Border_Trans_Loder:comman.Comman
    {
        public Border_Trans_Loder()
        {
            TableName = "Border_Trans_Loder";  
        }
        public void Start(string TransCode, string TransName,string LodCode,string LodName,string TruckNo)
        {
            data.Clear();
            data.Add("T_TrnsCode", TransCode, true);
            data.Add("T_TrnsName", TransName);
            data.Add("T_LodCd", LodCode);
            data.Add("T_LodName", LodName);
            data.Add("T_TruckNo", TruckNo);
        }

        public string GetBorderTransLoderName(string Code)
        {
            return get_text_data("Select T_TrnsName from Border_Trans_Loder where T_TrnsCode=@BTRLoderCode", Parameter("BTRLoderCode",Code));
        }

        public string GetBorderLoderName(string LoderCode)
        {
            return get_text_data("Select T_LodName from Border_Trans_Loder where T_LodCd=@LoderCode", Parameter("LoderCode", LoderCode));
        }

        public string GetBorderTransportCode(string TruckNo)
        {
            return get_text_data("Select T_TrnsCode from Border_Trans_Loder where T_TruckNo=@TruckNo", Parameter("TruckNo", TruckNo));
        }
    }
}
