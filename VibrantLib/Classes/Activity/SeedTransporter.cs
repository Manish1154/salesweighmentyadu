using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  
using System.Data;  


namespace VibrantLib.Classes.Activity
{
public class SeedTransporter:comman.Comman
    {
        public SeedTransporter()
        {

        }
        public void start(string SlipNo,string Date,string Truckno,string transporter,string quantity,string Amount)
        {
            data.Clear();  
            data.Add("SlipNo",SlipNo,true);  
            data.Add("Date",Date);  
            data.Add("TruckNo",Truckno);  
            data.Add("Transporter",transporter);  
            data.Add("Quantity",quantity);  
            data.Add("Amount", Amount);  
        }
        public void start(string SlipNo)
        {
            data.Clear();  
            data.Add("SlipNo", SlipNo, true);  
          
        }
        //public DataSet selectSeedtransporter(string value,string code,string name)
        //{
        //    string query = "select SlipNo,Date,TruckNo,Transporter,c.co_name,Quantity,Amount from Seed_Transporter s join Contract c on s.Transporter=c.co_code where SlipNo like @slipno and TruckNo like @truck and Transporter like @transporter";  
        //    return get_data_set( query, new SqlParameter("slipno", "%" + value + "%"), new SqlParameter("truck", "%" + code + "%"), new SqlParameter("transporter", "%" + name + "%"));  
        //}
        //public DataRow selectseedtransporterbyid(string No)
        //{
        //    string query = "select * from Seed_Transporter where SlipNo=@slipno";  
        //    return get_data_row( query, new SqlParameter("@slipno", No));  
        //}
    }
}
