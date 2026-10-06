using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using sql_san;


namespace VibrantLib.Classes.Weighment
{
    public class TruckTGT : comman.Comman
    {
        public TruckTGT()
        {
            TableName = "TruckTGT";  
        }

        public void Start(string ChallanNo, string WtType, string Number)
        {
            data.Clear();
            string Mode = get_text_data("Select md_code from Mode Where md_name like '%TRUCK%'");
            data.Add("TR_TGT_ChallanNo", ChallanNo, true);
            data.Add("TR_TGT_WTType", WtType);
            data.Add("TR_TGT_Number", Number);
            data.Add("TR_TGT_ModType", Mode);
            data.Add("TR_TGT_Date", true);
        }

        public string GetMaxTokenNo()
        {
            //return get_text_data("Select TR_TGT_Number from TruckTGT where TR_TGT_ID=(select MAX(TR_TGT_ID) from TruckTGT where TR_TGT_WTType='Token')");
            return get_text_data("Select max(TR_TGT_Number) from(Select TR_TGT_Number from TruckTGT where TR_TGT_ID = (select MAX(TR_TGT_ID) from TruckTGT where TR_TGT_WTType = 'Token') union all select max(tt_TokenNo) from Ttoken )p");

        }

        public string GetMaxGrossNO()
        {
            //return get_text_data("Select TR_TGT_Number from TruckTGT where TR_TGT_ID=(select MAX(TR_TGT_ID) from TruckTGT where TR_TGT_WTType='Gross')");
            return get_text_data("Select max(TR_TGT_Number) from(Select TR_TGT_Number from TruckTGT where TR_TGT_ID = (select MAX(TR_TGT_ID) from TruckTGT where TR_TGT_WTType = 'Gross') union all select max(tg_gate_pass_no) from TGross )p");
        }

        public string GetMaxTareNo()
        {
            // return get_text_data("Select TR_TGT_Number from TruckTGT where TR_TGT_ID=(select MAX(TR_TGT_ID) from TruckTGT where TR_TGT_WTType='Tare')");
            return get_text_data("Select max(TR_TGT_Number) from(Select TR_TGT_Number from TruckTGT where TR_TGT_ID = (select MAX(TR_TGT_ID) from TruckTGT where TR_TGT_WTType = 'Tare') union all select max(tt_TareSlipNo) from TTare )p");
        }
    }
}
