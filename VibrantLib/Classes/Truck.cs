using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
   public class Truck:Comman
    {
        public Truck()
        {
            TableName = "Trucks";  
        }



        public System.Data.DataTable get_grid_data(string code, string trcode, string trname)
        {
            string query = "Select tr_no,tr_code,tr_name,tr_minwt,tr_TokenCode from Trucks left outer join Transporter on  Trucks.tr_number=Transporter.TR_CODE where isnull(tr_no,'') like @code and isnull(tr_code,'') like @trcode  and isnull(tr_name,'') like @tr_name ";
            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@trcode", "%" + trcode.Trim() + "%"), Parameter("@tr_name", "%"+trname.Trim() + "%")).Tables[0];  

        }

        public void start(string truck_no,string islock,string minwt,string maxwt,string mintare, string transport,string token)
        {
            //tr_no,tr_lock,tr_minwt,tr_number
            //txtTruckNo.Text.Trim(),islock.ToString(),txtMinweight.Text.Trim(),txtMaxWeight.Text.Trim(),txtMinTare.Text.Trim(),txtTransCode.Text.Trim(),txtToken.Text
            data.Clear();
            data.Add("tr_no", truck_no, true);
            data.Add("tr_lock", islock);
            data.Add("tr_minwt", minwt);
            data.Add("tr_number", transport);
            data.Add("tr_TokenCode", token);
            data.Add("tr_maxgross", maxwt);
            data.Add("tr_mintr", mintare);
            //,

            
        }
        public void start(string code)
        {
            data.Clear();
            data.Add("tr_no", code, true);  
            

        }
        public DataRow get_single_record(string code)
        {
            string query = "Select tr_no,tr_maxgross,tr_mintr,tr_lock,tr_minwt,tr_number,tr_TokenCode from Trucks where tr_no=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }



        public string getTransportName(string code)
        {
           return get_text_data("Select TR_NAME from dbo.Transporter where TR_CODE=@code", Parameter("@code", code));
        }

        public DataRow CheckValidTruckNo(string TruckNo)
        {
            string Query = @"select tr_no,TR_TP_CD,TP_NAME,MD_CODE,MD_NAME,getdate() AS CruDate,isnull(TR_CATEG,0)TR_CATEG from VIB_TRUCKS  
left outer join VIB_TRANS on tp_code = VIB_TRUCKS.TR_TP_CD 
left outer join CENTRE_MODES_MAP on CMD_CODE=TR_MODE
left outer join VIB_MODES on CMD_MODECODE = MD_CODE
where tr_no='" + TruckNo + "'";
           return oracle.OracleDb.get_DataRow(Query,Constr.constr);
           
        }

        public string CheckTruckNoInTokenOrGross(string TruckNo)
        {           
            string data = get_text_data("select tt_Challan_No from Ttoken where tt_truck_No=@TruckNO", Parameter("TruckNO", TruckNo));
            if (data!=null && data.Length>0)
            {               
                return TruckNo +" IN TOKEN ON CHALLAN "+data;
            }
            data = get_text_data("select tg_chalan_no from TGross where tg_truck_no=@TruckNO", Parameter("TruckNO", TruckNo));
            if (data != null && data.Length > 0)
            {
                return TruckNo + " IN GROSS ON CHALLAN " + data;
            }
            return "";
        }




        public DataTable GetMinMaxTruckWeight(string TruckNo)
       {
           return get_data_set("Select tr_minwt,tr_maxgross from Trucks Where tr_no=@TruckNo", Parameter("TruckNo", TruckNo)).Tables[0];
       }

       public DataTable GetMinTareWT(string TruckNo)
       {
           return get_data_set("Select tr_mintr from Trucks Where tr_no=@TruckNo", Parameter("TruckNo", TruckNo)).Tables[0];
       }

       public string GetTruckNo(string TruckNo)
       {
           return get_text_data("select tr_no from Trucks where tr_no=@code ", Parameter("code", TruckNo));

       }
    }
}
