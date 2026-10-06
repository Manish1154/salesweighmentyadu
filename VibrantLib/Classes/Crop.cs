using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using VibrantLib.Classes.comman;  

namespace VibrantLib.Classes
{
    public class Crop:Comman
    {
        public Crop()
        {
            TableName = "CROP";  
        }
        //ISNULL(
        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string sql = "Select Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description from CROP where ISNULL(Cr_Code,'') like @Code and ISNULL(Cr_Name,'') like @Name and ISNULL(cr_description,'') like @Des";  


           return get_data_set(sql, Parameter("@Code", "%" + code.Trim() + "%"), Parameter("@Name", "%" + name.Trim() + "%"), Parameter("@Des", "%" + description.Trim() + "%")).Tables[0];  

        }
        /*Cr_Cr_by	int
Cr_up_by	int
Cr_Cr_Date	datetime
Cr_up_Date	datetime*/
        public void start(string Code, string Name, string Cr_Period, string hname, string description)
        {
           
            data.Clear();  
            //Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description
            data.Add("Cr_Code", Code, true);  
            data.Add("Cr_Name", Name);  
            data.Add("Cr_Period", Cr_Period);  
            data.Add("cr_hname", hname);  
            data.Add("cr_description", description);
            data.Add("Cr_Cr_by", Constr.currentuser);
            data.Add("Cr_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));     
        }
        public void start(string Code, string Name, string Cr_Period, string hname, string description,bool isupdate)
        {

            data.Clear();
            //Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description
            data.Add("Cr_Code", Code, true);
            data.Add("Cr_Name", Name);
            data.Add("Cr_Period", Cr_Period);
            data.Add("cr_hname", hname);
            data.Add("cr_description", description);
            data.Add("Cr_up_by", Constr.currentuser);
            data.Add("Cr_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void start(string code)
        {
            data.Clear();  
            data.Add("Cr_Code", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description from CROP where  Cr_Code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }
        
        public string GetCropName(string CropCode)
        {
            return get_text_data("Select Cr_Name from CROP where Cr_Code='"+CropCode+"'");
        }
    

        /*
        public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description from CROP where Cr_Code='" + Id + "'";  
            }
            else
            {
                sql = "Select Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description from CROP";  
            }
            return get_data_set( sql);  

        }
        public DataSet SearchRecord(string code, string name,string description)
        {
            string sql = "";  

            sql = "Select Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description from CROP where Cr_Code like'%" + code + "%' and Cr_Name like'%" + name + "%' and cr_description like'%" + description + "%'";  

            return get_data_set( sql);  

        }
        public void InserData(string Code, string Name, string Cr_Period, string hname, string description) 
        {
            string sql = "";  
            sql = "Insert into CROP(Cr_Code, Cr_Name, Cr_Period,cr_hname,cr_description)values(@code,@name,@period,@hname,@description)";  

           execute_non_query( sql,Parameter("@code",Code),
                Parameter("@name", Name),
                Parameter("@period", Cr_Period),
                Parameter("@hname", hname),
                Parameter("@description", description)
                );  

        }
        public void UpdateData(string Code, string Name, string Cr_Period, string hname, string description)
        {

            string sql = "";  
            sql = "update CROP set Cr_Name='@name',Cr_Period='" + Cr_Period + "',Cr_hname='" + hname + "',Cr_description='" + description + "' where Cr_Code='" + Code + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from CROP where Cr_Code='" + Code + "'";  
           execute_non_query( sql);  
        }
         */


        public string get_crop_name(string cropcode)
        {
            return get_text_data("select cr_name from crop where cr_code=@code", Parameter("@code", cropcode));
        }
    }
}
