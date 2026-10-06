using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  
using System.Data;  


namespace VibrantLib.Classes.Activity
{
public class ZoneTransfer:comman.Comman
    {
         public ZoneTransfer()
        {
            
        }
        public void start(string docno, string srno,string date,string zone,string officer,string item,string qty,string amount)
         {
             data.Clear();  
             data.Add("ZT_DOCNO", docno,true);  
             data.Add("ZT_SRNO", srno,true);  
             data.Add("ZT_DATE", date);  
             data.Add("ZT_ZONE", zone);  
             data.Add("ZT_officer", officer);  
             data.Add("ZT_ITEM", item);  
             data.Add("ZT_QTY", qty);  
             data.Add("ZT_AMOUNT", amount);  
         }
        public void start(string docno, string srno)
        {
            data.Clear();  
            data.Add("ZT_DOCNO", docno, true);  
            data.Add("ZT_SRNO", srno, true);  
           
        }
         //public DataSet selectZoneTransfer(string no)
         //{
         //    string query = "select ZT_DOCNO as DocNO,ZT_SRNO as SRNO, ZT_DATE as Date,ZT_ZONE as ZoneCode,z.Z_NAME as ZoneName,ZT_officer as OfficerCode,o.O_NAME,ZT_ITEM as ItemCode,i.I_NAME as ItemName, ZT_QTY as Quantity,ZT_AMOUNT as Amount From ZONE_TRANSFER zt join dbo.ZONE z on zt.ZT_ZONE=z.Z_CODE join OFFICER o on zt.ZT_officer=o.O_CODE join ITEM i on zt.ZT_ITEM=i.I_CODE where ZT_DOCNO like @no";  
         //    return get_data_set( query, new SqlParameter("no", "%" + no + "%"));  
         //}
        //public DataRow SelectZoneTransferByid(string DocNo)
        //{
        //    string sql = "select *  from ZONE_TRANSFER where ZT_DOCNO='" + DocNo + "'";  
        //    return get_data_row( sql);  
        //}

    
    }
}
