using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

namespace VibrantLib.Classes.Weighment
{
    public class TGT:comman.Comman
    {
        public TGT()
        {
            TableName = "TGT";  
        }
        public void Start(string IndentNo, string WtType,string Number,string ModSupp,string Centre)
        {
            data.Clear();
            data.Add("TGT_IndentNo", IndentNo, true);
            data.Add("TGT_WTType", WtType);
            data.Add("TGT_Number", Number);
            data.Add("TGT_ModType", ModSupp);
            data.Add("TGT_Centre", Centre);
            data.Add("TGT_Date", true);
        }

        public string GetTokenCartTGTNumber(string ModeCode)
        {
            // return get_text_data("Select TGT_Number from TGT where TGT_ID=(select MAX(TGT_ID) from TGT where  TGT_ModType=@MCode and TGT_WTType='Token')", Parameter("MCode", ModeCode));
            return get_text_data("Select max(TGT_Number) from(Select TGT_Number from TGT where TGT_ID = (select MAX(TGT_ID) from TGT where TGT_ModType =@MCode and TGT_WTType = 'Token') union all Select max(T_TokenNo) from Token where T_ModSupp =@MCode)p", Parameter("MCode", ModeCode));
        }

        public string GetTokenTGTNumber(string ModeCode)
        {
            //return get_text_data("Select TGT_Number from TGT where TGT_ID=(select MAX(TGT_ID) from TGT where  TGT_ModType!=@MCode and TGT_WTType='Token')", Parameter("MCode", ModeCode));
            return get_text_data("Select max(TGT_Number) from(Select TGT_Number from TGT where TGT_ID = (select MAX(TGT_ID) from TGT where TGT_ModType !=@MCode and TGT_WTType = 'Token') union all Select max(T_TokenNo) from Token where T_ModSupp !=@MCode)p", Parameter("MCode", ModeCode));
        }

        public string GetGrossTGTNumber()
        {
            //return get_text_data("Select TGT_Number from TGT where TGT_ID=(select MAX(TGT_ID) from TGT where TGT_WTType='Gross')");
            return get_text_data("Select max(TGT_Number) from(Select TGT_Number from TGT where TGT_ID = (select MAX(TGT_ID) from TGT where TGT_WTType = 'Gross') union all select max(G_GrossSlipNo) from Gross )p");
        }

        public string GetTareTGTNumber()
        {
            //return get_text_data("Select TGT_Number from TGT where TGT_ID=(select MAX(TGT_ID) from TGT where TGT_WTType='Tare')");
            return get_text_data("Select max(TGT_Number) from(Select TGT_Number from TGT where TGT_ID = (select MAX(TGT_ID) from TGT where TGT_WTType = 'Tare') union all select max(M_NUMBER) from MILL_PUR where M_CENTRE = 293)p");
        }
    }
}
