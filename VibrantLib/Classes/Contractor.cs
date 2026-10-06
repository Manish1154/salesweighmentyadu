using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
namespace VibrantLib.Classes
{
    public class Contractor:comman.Comman
    {
        public Contractor()
        {
            TableName = "Contract";  
        }        
        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select co_code, co_name, co_hindiname, co_father, co_phone_no, co_desc from Contract where isnull(co_code,'') like @code and isnull(co_name,'') like @name  and isnull(co_desc,'') like @discription ";  
            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  

        }
        public void start(string code,string name,string hindiname,string Description,string Father,string Phone,bool Is_Update)
        {       
            data.Clear();
            data.Add("co_code", code, true);
            data.Add("co_name", name);
            data.Add("co_hindiname", hindiname);
            data.Add("co_desc", Description);
            data.Add("co_father", Father);
            data.Add("co_phone_no", Phone);            
            if (Is_Update)
            {
                data.Add("up_by", Constr.currentuser);
                data.Add("up_Date", true);
            }
            else
            {
                data.Add("Cr_by", Constr.currentuser);
                data.Add("Cr_Date", true);
            }
        }
        public void start(string code)
        {
            data.Clear();
            data.Add("co_code", code, true);              
        }
        public DataRow get_single_record(string code)
        {           
            string query = "Select co_code, co_name, co_hindiname, co_father, co_phone_no, co_desc from Contract where co_code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

        public string GetContractName(string ContractCode)
        {
            return get_text_data("Select co_name from Contract where co_code=@Code", Parameter("Code", ContractCode));
        }

    }
}
