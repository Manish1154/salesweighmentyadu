using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data;  
using System.Data.SqlClient;  
namespace VibrantLib.Classes
{
   public class Zone_item:comman.Comman
    {
       public DataSet GetZoneSingleRecord(string Id)
       {
           string sql = "";  
           if (Id != "")
           {
               sql = "Select Z_NAME from zone where Z_CODE='" + Id + "'";  
           } 
           return get_data_set( sql);  


       }
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select zi_zone,Z_Name as zi_name, zi_item, zi_op_qty, zi_op_amount from zone_item left outer join ZONE on zi_zone=Z_CODE where zi_zone='" + Id + "'";  
            }
            else
            {
                sql = "Select zi_zone,Z_Name as zi_name, zi_item, zi_op_qty, zi_op_amount from zone_item left outer join ZONE on zi_zone=Z_CODE";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord(string type, string Value)
        {
            string sql = "";  
            if (type == "Code")
            {
                sql = "Select zi_zone,Z_Name as zi_name, zi_item, zi_op_qty, zi_op_amount from zone_item left outer join ZONE on zi_zone=Z_CODE where isnull(zi_zone,'') like'%" + Value.Trim() + "%'";  
            }
            else
            {
                sql = "Select zi_zone,Z_Name as zi_name, zi_item, zi_op_qty, zi_op_amount from zone_item  join ZONE on zi_zone=Z_CODE and isnull(Z_Name,'') like'%" + Value.Trim() + "%'";  
            }
            return get_data_set( sql);  


        }
        public void InserData(string zi_zone,string zi_name,string zi_item,string zi_op_qty,string zi_op_amount)
        {
            //zi_zone, zi_name, zi_item, zi_op_qty, zi_op_amount
            string sql = "";  
            sql = "Insert into zone_item(zi_zone, zi_item, zi_op_qty, zi_op_amount)values('" + zi_zone + "','" + zi_item + "','" + zi_op_qty + "','" + zi_op_amount + "')";  
           execute_non_query( sql);  
           DataSet db= GetZoneSingleRecord(zi_zone);  
           if (db.Tables[0].Rows.Count < 1)
           {
               sql = "Insert into ZONE(Z_CODE, Z_NAME)values('" + zi_zone + "','" + zi_name + "')";  
              execute_non_query( sql);  
           }
           else
           {
               sql = "update ZONE set Z_NAME='" + zi_name + "' where Z_CODE='" + zi_zone + "'";  
              execute_non_query( sql);  
           }

        }
        public void UpdateData(string zi_zone, string zi_name, string zi_item, string zi_op_qty, string zi_op_amount)
        {

            string sql = "";  
            sql = "update zone_item set  zi_op_qty='" + zi_op_qty + "',zi_op_amount='" + zi_op_amount + "'" + " where zi_zone='" + zi_zone + "' and zi_item='" + zi_item + "'";  
           execute_non_query( sql);  
            sql = "update ZONE set Z_NAME='" + zi_name + "' where Z_CODE='" + zi_zone + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code,string itemcode)
        {
            string sql = "";  
            sql = "Delete from zone_item where zi_zone='" + Code + "' and zi_Item='" + itemcode + "'";  
           execute_non_query( sql);  
        }

        //public string get_Zone_name(string Z_CODE)
        //{
        //    return get_text_data("select Z_NAME from ZONE where Z_CODE=@Z_CODE", new SqlParameter("Z_CODE", Z_CODE));  
        //}
    }
}
