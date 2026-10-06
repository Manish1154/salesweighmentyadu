using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  
using System.Data;  


namespace VibrantLib.Classes.Activity
{
public class SoilData:comman.Comman
    {
        public SoilData()
        {

        }
        public void start(string sno, string date,string vill,string grow,string rsno,string pid,string crop,string land,string ph,string ec,string oga,string ogb,string phos,string potas)
        {
            data.Clear();  
            data.Add("st_sno",sno,true);  
             data.Add("st_date",date);  
             data.Add("st_vill",vill);  
             data.Add("st_grow",grow);  
             data.Add("st_rsno",rsno);  
             data.Add("st_pid",pid);  
             data.Add("st_n_crop",crop);  
             data.Add("st_land",land);  
             data.Add("st_ph",ph);  
             data.Add("st_ec",ec);  
              data.Add("st_oga",oga);  
              data.Add("st_ogb",ogb);  
              data.Add("st_phos",phos);  
              data.Add("st_potas", potas);  
        }
        public void start(string sno)
        {
            data.Clear();  
            data.Add("st_sno", sno, true);  
           
        }
        //public DataSet selectsoildata(string value,string code,string name)
        //{
        //    string query = "select st_sno as SlipNo,st_date as Date,st_vill as VillageCode,v.V_name as VillageName,st_grow as GrowerCode,g.g_name as GrowerName,st_rsno As Rsno,st_pid as PlotId,st_n_crop as NextCrop,st_land as LandType,st_ph as Ph,st_ec as Elec,st_oga as OraganicCarbonA,st_ogb asOraganicCarbonB,st_phos as Phosphorus,st_potas as Potash from SoilData SD join Village v on SD.st_vill=v.v_code join grower g on SD.st_grow=g.g_code where st_sno like @value and st_vill like @code and st_land like @name";  
        //    return get_data_set( query, new SqlParameter("value", "%" + value + "%"), new SqlParameter("code", "%" + code + "%"), new SqlParameter("name", "%" + name + "%"));  
        //}
        public DataRow selectsoilbyId(string No)
        {
            string query = "select * from SoilData where st_sno="+No+"";  
            return get_data_row( query);  
        }
    }
}
