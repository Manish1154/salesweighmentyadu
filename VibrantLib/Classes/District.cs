using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  

namespace VibrantLib.Classes
{
    public class District:comman.Comman
    {

        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select DT_code, DT_name,DT_HinName,DT_Descri from District where DT_code='" + Id + "'";  
            }
            else
            {
                sql = "Select DT_code, DT_name,DT_HinName,DT_Descri from District";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord( string code,string Name)
        {
            string sql = "";  
           
                sql = "Select DT_code, DT_name,DT_HinName,DT_Descri from District where DT_code like'" + code.Trim() + "%' and DT_name like'" + Name.Trim() + "%'";  
           
               
            return get_data_set( sql);  


        }
        public void InserData(string Code, string Name,string HinName,string Descri)
        {
            string sql = "";
            sql = "Insert into District(DT_code, DT_name,DT_HinName,DT_Descri,Cr_by,Cr_date)values('" + Code + "','" + Name + "','" + HinName + "','" + Descri + "','"+Constr.currentuser+"',getdate())";  
           execute_non_query( sql);  

        }
        public void UpdateData(string Code, string Name,string HinName,string Descri )
        {

            string sql = "";
            sql = "update District set DT_name='" + Name + "',DT_HinName='" + HinName + "',DT_Descri='" + Descri + "',up_by='" + Constr.currentuser + "',up_Date=getdate() where DT_code='" + Code + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from District where DT_code='" + Code + "'";  
           execute_non_query( sql);  
        }

        public string getDestricName(string p)
        {
            return get_text_data("Select dt_name from District where DT_code=@code", Parameter("@code", p));
        }
    }
}
