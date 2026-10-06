using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using VibrantLib.Classes.comman;  
namespace VibrantLib.Classes
{
   public class TypeActivity:Comman
    {
       public TypeActivity()
        {
            TableName = "activity_type";  
        }
             
       public System.Data.DataTable get_grid_data(string code, string name, string description, string hname)
        {
            string query = "Select At_Code, At_Name, At_HName, At_Description from activity_type where At_Code like @code and At_Name like @name  and isnull(At_HName,'') like @hname and isnull(At_Description,'') like @description ";  
            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@description", "%" + description.Trim() + "%"), Parameter("@hname", "%" + hname.Trim() + "%")).Tables[0];  

        }

       public void start(string code, string name, string hindiname, string Description) 
        {
           //At_Code, At_Name, At_HName, At_Description
            data.Clear();  
            data.Add("At_Code", code, true);  
            data.Add("At_Name", name);  
            data.Add("At_HName", hindiname);  
            data.Add("At_Description", Description);                          
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("At_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select At_Code, At_Name, At_HName, At_Description from dbo.activity_type where At_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select At_Code, At_Name from activity_type where At_Code='" + Id + "'";  
            }
            else
            {
                sql = "Select At_Code, At_Name from activity_type";  
            }
            return get_data_set( sql);  


        }
        /*public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select At_Code, At_Name from activity_type where At_Code='" + Id + "'";  
            }
            else
            {
                sql = "Select At_Code, At_Name from activity_type";   
            }
            return get_data_set(sql);  


        }

        public DataSet SearchRecord(string Code,string Name)
        {
            string sql = "";  
            sql = "Select At_Code, At_Name from activity_type where At_Code like'" + Code.Trim() + "%' and  At_Name like'" + Name.Trim() + "%'";              
            return get_data_set( sql);  


        }
        public void InserData(string Code,string Name)
        {
            string sql = "";  
            sql = "Insert into activity_type(At_Code,At_Name)values('"+Code+"','"+Name+"')";  
            SqlHelper.ExecuteNonQuery(Constr.constr,CommandType.Text,sql);  
        
       }

        public void UpdateData (string Code,string Name)
        {
        
              string sql = "";  
              sql = "update activity_type set At_Name='" + Name + "' where At_Code='"+Code+"'";  
            SqlHelper.ExecuteNonQuery(Constr.constr,CommandType.Text,sql);  
        }

        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from activity_type where At_Code='"+Code+"'";  
            SqlHelper.ExecuteNonQuery(Constr.constr,CommandType.Text,sql);  
        }
       */






        public string GetUserName(string clerkcode)
        {
            return get_text_data("select At_Name from activity_type where At_Code=@ucode", Parameter("ucode", clerkcode));

        }
    }
}
