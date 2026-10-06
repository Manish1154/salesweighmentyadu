using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Activity
{
    public class UpdateLoaderAndTrans : comman.Comman
    {

        public System.Data.DataRow getDetials(string code)
        {
            return get_data_row("Select TR_CODE,TR_NAME,TR_FATHER,co_code,co_name,co_father,c_code,c_name,tt_date,tt_netWeight,tt_truckno from TTare join Transporter on TR_CODE=tt_trans join Contract on co_code=tt_loader join Centre on c_code=tt_center where tt_chalanNo=@code", Parameter("@code", code));
        }

        public System.Data.DataRow getTransData(string code)
        {
            return get_data_row("Select TR_CODE,TR_NAME,TR_FATHER from Transporter  where tr_code=@code", Parameter("@code", code));
        }

        public System.Data.DataRow getLoaderData(string code)
        {
            return get_data_row("Select Co_CODE,Co_NAME,Co_FATHER from Contract  where co_code=@code", Parameter("@code", code));
        }

        public string  GetTransportCode(string truckNo)
        {
            return get_text_data("Select tr_number from Trucks  where tr_no=@truckNo", Parameter("@truckNo", truckNo));
        }

        public bool UpdateTransAndLoader(string ChalanNo, string TransCode, string LoaderCode,string TruckNo)
        {
            return execute_non_query("update TTare set tt_trans='" + TransCode + "',tt_loader='" + LoaderCode + "',tt_truckno='" + TruckNo + "'  where tt_chalanNo='" + ChalanNo + "'");
        }

        public System.Data.DataTable getTruckDate()
        {
            return get_data_set("Select a.tr_no as TruckNo,a.tr_number as TransporterCode,TR_NAME as TransporterName from Trucks a join Transporter b on b.TR_CODE=a.tr_number").Tables[0];
        }
    }
}
