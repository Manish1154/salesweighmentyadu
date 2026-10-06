using VibrantLib.Classes.comman;
using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;  

namespace VibrantLib.Classes
{
   public class Soil:Comman
    {
       public Soil()
        {
            TableName = "soil";  
        }

        

        public System.Data.DataTable get_grid_data(string code, string name)
        {
            string query = "Select Sl_Code, Sl_Name,sl_hname,sl_description from soil where isnull(Sl_Code,'') like @code and isnull(Sl_Name,'') like @name  ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%")).Tables[0];  

        }

        public void start(string code,string name,string hindiname,string Description)
        {
          
            data.Clear();  
            data.Add("Sl_Code", code, true);  
            data.Add("Sl_Name", name);  
            data.Add("sl_hname", hindiname);  
            data.Add("sl_description", Description);
            data.Add("sl_Cr_By", Constr.currentuser);
            data.Add("sl_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));                     
        }
        public void start(string code, string name, string hindiname, string Description,bool IsUpdate)
        {

            data.Clear();
            data.Add("Sl_Code", code, true);
            data.Add("Sl_Name", name);
            data.Add("sl_hname", hindiname);
            data.Add("sl_description", Description);
            data.Add("sl_Up_By", Constr.currentuser);
            data.Add("sl_Up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();
            data.Add("Sl_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select Sl_Code, Sl_Name,sl_hname,sl_description from soil where Sl_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

       public string getSoliName(string Scode)
        {
            return get_text_data("Select Sl_Name from soil where Sl_Code=@code", Parameter("@code", Scode));
        }

       public DataTable GetSoilList()
       {
           return get_data_set("select Sl_Code,Sl_Name from SOIL").Tables[0];
       }
     /*   public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select Sl_Code, Sl_Name,sl_hname,sl_description from soil where Sl_Code='" + Id + "'";  
            }
            else
            {
                sql = "Select Sl_Code, Sl_Name,sl_hname,sl_description  from soil";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord(string type, string Value)
        {
            string sql = "";  
            if (type == "Code")
            {
                sql = "Select Sl_Code, Sl_Name,sl_hname,sl_description from soil where Sl_Code like'" + Value.Trim() + "%'";  
            }
            else
            {
                sql = "Select Sl_Code, Sl_Name,sl_hname,sl_description from soil where Sl_Name like'" + Value.Trim() + "%'";  
            }
            return get_data_set( sql);  


        }
        public void InserData(string Code, string Name,string hindiname,string description)
        {
            string sql = "";  
            sql = "Insert into soil(Sl_Code,Sl_Name,sl_hname,sl_description)values('" + Code + "','" + Name + "','"+hindiname+"','"+description+"')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string Code, string Name, string hindiname, string description)
        {

            string sql = "";  
            sql = "update soil set Sl_Name='" + Name + "',sl_hname='"+hindiname+"',sl_description='"+description+"' where Sl_Code='" + Code + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from soil where Sl_Code='" + Code + "'";  
           execute_non_query( sql);  
        }*/
    }
}
