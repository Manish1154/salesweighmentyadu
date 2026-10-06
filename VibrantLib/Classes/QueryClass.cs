using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes
{
    public class QueryClass
    {
        public DataSet BindaAPIGetData()
        {
            string Query = @"select entity_type,entity_code,fact_licence,entity_gate,other_token_counter,oth_item,oth_truck,OTH_TRANSPORTER,vehicle_insu_comp,vehicle_insurance,vehicle_insu_validdate,
vehicle_owner,owner_mobile,vehicle_driver,driver_mobile,Driver_licence,vt_name,oth_gross,oth_tare,oth_gross - oth_tare as net,oth_gross_date,OTH_GROSS_TIME,OTH_TARE_DATE,OTH_TARE_TIME,oth_no,'FL' AS GATEPASSTYPE
FROM SEASON, VIB_OTHER_CANE
left join truck_master on Vehicle_Code = OTH_TRUCK
left join VehicleType on vt_code = Vehicle_Type
where oth_no = 7890";
            //return OracleDb.get_Dataset(Query, Constr.constr);
            return oracle.OracleDb.get_Dataset(Query, Constr.constr);
        }
    }
}
