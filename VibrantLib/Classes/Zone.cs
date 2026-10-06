using VibrantLib.Classes.comman;  
using Microsoft.ApplicationBlocks.Data;  
using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  

namespace VibrantLib.Classes
{
   public class Zone:Comman
    {
       public Zone()
        {
            TableName = "ZONE";  
        }

       public System.Data.DataTable get_grid_data(string code, string Name, string Description, string Society, string ZoneOfficerName)
        {
            string query = "Select Z_CODE, Z_NAME, Z_HName, Z_Description,so_name,u_name from dbo.ZONE left outer join Society on ZONE.Z_SocietyCode=Society.so_code left outer join Users on ZONE.Z_ZoneOfficerCode=Users.u_code where isnull(Z_CODE,'') like @code and isnull(Z_NAME,'') like @name and isnull(Z_Description,'') like @discription and isnull(so_name,'') like  @Society   and isnull(u_name,'') like @ZoneOfficerName ";  
            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + Name.Trim() + "%"), Parameter("@discription", "%" + Description.Trim() + "%"), Parameter("@Society", "%" + Society.Trim() + "%"), Parameter("@ZoneOfficerName", "%" + ZoneOfficerName.Trim() + "%")).Tables[0];  
        }      
       public void start(string Z_CODE, string Z_NAME, string Z_HName, int Z_SocietyCode, string Z_Description, string ZoneOfficerCode) 
        {
            //(Z_CODE, Z_NAME, Z_HName, Z_SocietyCode, Z_Description,Z_ZoneOfficerCode)
            data.Clear();  
            data.Add("Z_CODE", Z_CODE, true);  
            data.Add("Z_NAME", Z_NAME);  
            data.Add("Z_HName", Z_HName);             
            data.Add("Z_Description", Z_Description);  
            data.Add("Z_ZoneOfficerCode", ZoneOfficerCode);  
            data.Add("Z_SocietyCode", Z_SocietyCode.ToString());              
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("Z_CODE", code, true);              
        }
        public DataRow get_single_record(string code)
        {
            string query = "Select Z_CODE, Z_NAME, Z_HName, Z_SocietyCode, Z_Description,so_name,u_code,u_name from dbo.ZONE left outer join Society on ZONE.Z_SocietyCode=Society.so_code left outer join Users on ZONE.Z_ZoneOfficerCode=Users.u_code where Z_CODE=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }
       
        public string GetZoneName(string Code)
        {
            return get_text_data("Select Z_NAME from ZONE where Z_CODE=" + Code + "");  
        }

       /*
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
               sql = "Select Z_CODE, Z_NAME, Z_HName, Z_SocietyCode, Z_Description,so_name,u_code,u_name from dbo.ZONE join Society on ZONE.Z_SocietyCode=Society.so_code join Users on ZONE.Z_ZoneOfficerCode=Users.u_code where Z_CODE='" + Id + "'";   return get_data_set( sql);  
        }

        public DataSet SearchRecord(string code, string Name, string Description, string Society, string ZoneOfficerName)
        {
            //need to update
            string sql = "Select Z_CODE, Z_NAME, Z_HName, Z_Description,so_name,u_name from dbo.ZONE left outer join Society on ZONE.Z_SocietyCode=Society.so_code left outer join Users on ZONE.Z_ZoneOfficerCode=Users.u_code where isnull(Z_CODE,'') like '%" + code + "%' and isnull(Z_NAME,'') like '%" + Name + "%' and isnull(Z_Description,'') like '%" + Description + "%' and isnull(so_name,'') like '%" + Society + "%'  and isnull(u_name,'') like '%" + ZoneOfficerName + "%'";              
            return get_data_set( sql);  
        }

        public void InserData(string Z_CODE, string Z_NAME, string Z_HName, int Z_SocietyCode, string Z_Description, string ZoneOfficerCode)
        {
            string sql = "";  
            sql = "Insert into ZONE(Z_CODE, Z_NAME, Z_HName, Z_SocietyCode, Z_Description,Z_ZoneOfficerCode)values('" + Z_CODE + "','" + Z_NAME + "','" + Z_HName + "','" + Z_SocietyCode + "','" + Z_Description + "','" + ZoneOfficerCode + "')";  
           execute_non_query( sql);  

        }

        public void UpdateData(string Z_CODE, string Z_NAME, string Z_HName, int Z_SocietyCode, string Z_Description, string ZoneOfficerCode)
        {

            string sql = "";  
            sql = "update ZONE set Z_NAME='" + Z_NAME + "',Z_HName='" + Z_HName + "',Z_SocietyCode='" + Z_SocietyCode + "',Z_ZoneOfficerCode='" + ZoneOfficerCode + "',Z_Description='" + Z_Description + "' where Z_CODE='" + Z_CODE + "'";  
           execute_non_query( sql);  
        }

        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from ZONE where Z_CODE='" + Code + "'";  
           execute_non_query( sql);  
        }
        */



        public string GetZoneNameFocus(string ZoneCode)
        {
            try
            {
                return get_text_data("select Z_NAME from ZONE where Z_CODE=@code", Parameter("code", ZoneCode));
            }
            catch (Exception ex)
            {
                return "";
            }
        }
    }
}