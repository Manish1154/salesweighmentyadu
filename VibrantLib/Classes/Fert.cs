using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;
using VibrantLib.Classes.comman;  
namespace VibrantLib.Classes
{
public class Fert : Comman
    {

        public Fert()
        {
            TableName = "Fertilizer";  
        }



        public System.Data.DataTable get_grid_data(string code, string name, string hname, string description)
        {
            string sql = "Select fz_code,fz_name,fz_hname,fz_n_per,fz_p_per,fz_k_per,fz_unit,fz_rate,fz_fartilizer_type,fz_Description from Fertilizer where isnull(fz_code,'') like @code and isnull(fz_name,'') like @name and isnull(fz_hname,'') like @hname and isnull(fz_Description,'') like @description ";
            return get_data_set(sql, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@hname", "%" + hname.Trim() + "%"), Parameter("@description", "%" + description.Trim() + "%")).Tables[0];  
        }
        /*
         fz_cr_by
    fz_up_by
    fz_Cr_Date
    fz_up_Date
         */
        public void start(string Code, string Name, string hname, string nper, string pper, string kper, string unit, string rate, string type, string Description)
        {           
            data.Clear();
            data.Add("fz_code", Code, true);
            data.Add("fz_name", Name);
            data.Add("fz_hname", hname);  
            data.Add("fz_n_per", nper);
            data.Add("fz_p_per", pper);
            data.Add("fz_k_per", kper);
            data.Add("fz_unit", unit);
            data.Add("fz_rate", rate);
            data.Add("fz_fartilizer_type", type);
            data.Add("fz_Description", Description);
            data.Add("fz_Cr_by", Constr.currentuser);
            data.Add("fz_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));      
        }
        public void start(string Code, string Name, string hname, string nper, string pper, string kper, string unit, string rate, string type, string Description,bool isUpdate)
        {
            data.Clear();
            data.Add("fz_code", Code, true);
            data.Add("fz_name", Name);
            data.Add("fz_hname", hname);
            data.Add("fz_n_per", nper);
            data.Add("fz_p_per", pper);
            data.Add("fz_k_per", kper);
            data.Add("fz_unit", unit);
            data.Add("fz_rate", rate);
            data.Add("fz_fartilizer_type", type);
            data.Add("fz_Description", Description);
            data.Add("fz_up_by", Constr.currentuser);
            data.Add("fz_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));  
        }
        public void start(string code)
        {
            data.Clear();
            data.Add("fz_code", code, true);             
        }
        public DataRow get_single_record(string code)
        {
            string query = "Select fz_code,fz_name,fz_hname,fz_n_per,fz_p_per,fz_k_per,fz_unit,fz_rate,fz_fartilizer_type,fz_Description from Fertilizer where fz_code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

       /* public DataSet GetSingleRecord(string Id)
        {
            string sql = "";  
            if (Id != "")
            {
                sql = "Select fz_code,fz_name,fz_hname,fz_n_per,fz_p_per,fz_k_per,fz_unit,fz_rate,fz_fartilizer_type from Fertilizer where fz_code='" + Id + "'";  
            }
            else
            {
                sql = "Select fz_code,fz_name,fz_hname,fz_n_per,fz_p_per,fz_k_per,fz_unit,fz_rate,fz_fartilizer_type from Fertilizer";  
            }
            return get_data_set( sql);  
        }
        public DataSet SearchRecord(string code,string name)
        {
            string sql = "";  
               sql = "Select fz_code,fz_name,fz_hname,fz_n_per,fz_p_per,fz_k_per,fz_unit,fz_rate from Fertilizer where fz_code like'" + code.Trim() + "%' and fz_name like'" + name.Trim() + "%'";                                      
            return get_data_set( sql);  


        }
        public void InserData(string Code, string Name, string hname, string nper, string pper, string kper, string unit, string rate,string type)
        {
            string sql = "";  
            sql = "Insert into Fertilizer(fz_code,fz_name,fz_hname,fz_n_per,fz_p_per,fz_k_per,fz_unit,fz_rate,fz_fartilizer_type)values('" + Code + "','" + Name + "','" + hname + "','" + nper + "','" + pper + "','" + kper + "','" + unit + "','" + rate + "','"+type+"')";  
           execute_non_query( sql);  

        }
        public void UpdateData(string Code, string Name, string hname, string nper, string pper, string kper, string unit, string rate,string type)
        {

            string sql = "";  
            sql = "update Fertilizer set fz_name='" + Name + "',fz_hname='" + hname + "',fz_n_per='" + nper + "',fz_p_per='" + pper + "',fz_k_per='" + kper + "',fz_unit='" + unit + "',fz_rate='" + rate + "',fz_fartilizer_type='"+type+"' where fz_code='" + Code + "'";  
           execute_non_query( sql);  
        }
        public void Deletedata(string Code)
        {
            string sql = "";  
            sql = "Delete from Fertilizer where fz_code='" + Code + "'";  
           execute_non_query( sql);  
        }

        public bool ifExists(string Code)
        {
            string sql = "";  
            sql = "Select fz_code from Fertilizer where fz_code='" + Code + "'";  

            object obj = get_text_data( CommandType.Text, sql);  
            if (obj != null)
                return true;  

            return false;  
        }
        */

        public string getFerName(string code)
        {
            return get_text_data("Select fz_name from Fertilizer where fz_code=@code",Parameter("@code",code));
        }
    }
}
