using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using VibrantLib.Classes.comman;  
using System.Data.SqlClient;  
using System.Data;  

namespace VibrantLib.Classes
{
public class Circle:Comman
    {
        public Circle()
        {
            TableName = "CIRCLE";  
        }

        

        public System.Data.DataTable get_grid_data(string code, string name, string description, string center,string officer)
        {
            string query = "select cr_code as Code,cr_name as Name,CR_HNAME as 'Hindi Name',c_name as Center,cr_discription as [Description],u_name as Officer from CIRCLE left outer join Centre on CR_CENTER=c_code left outer join users on cr_officer= u_code where ISNULL(cr_code,'') like @code and ISNULL(cr_name,'') like @name and ISNULL(c_name,'') like @center and ISNULL(cr_discription,'') like @discription and ISNULL(u_name,'') like @officer ";  


            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@center", "%" + center.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%"),Parameter("@officer","%"+officer.Trim()+"%")).Tables[0];  

        }
        /*
         CR_Cr_by
    CR_up_by
    CR_Cr_Date
    CR_Up_Date
         */

        public void start(string code,string name,string hindiname,string center,string Description,string circle_officer)
        {
            data.Clear();       
            data.Add("cr_code", code, true);  
            data.Add("cr_name", name);  
            data.Add("cr_hname", hindiname);  
            data.Add("cr_center", center);  
            data.Add("cr_discription", Description);  
            data.Add("CR_OFFICER", circle_officer);
            data.Add("cr_Cr_by", Constr.currentuser);
            data.Add("cr_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));    
        }
        public void start(string code, string name, string hindiname, string center, string Description, string circle_officer,bool isupdate)
        {
            data.Clear();
            data.Add("cr_code", code, true);
            data.Add("cr_name", name);
            data.Add("cr_hname", hindiname);
            data.Add("cr_center", center);
            data.Add("cr_discription", Description);
            data.Add("CR_OFFICER", circle_officer);
            data.Add("cr_up_by", Constr.currentuser);
            data.Add("cr_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss")); 
        }
        public void start(string code)
        {
            data.Clear();         
            data.Add("cr_code", code, true);              
        }

        public DataRow get_single_record(string code)
        {
            string query = "select cr_name,cr_center,cr_discription,cr_hname,c_name,u_code,u_name from circle  left outer join centre on cr_center=c_code left outer join users on cr_officer= u_code where cr_code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }
        public DataRow getCenterNamebyCode(string code)
        {
            string query = "Select c_name from Centre where c_code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

        public DataRow getOfficerNamebyCode(string code)
        {
            string query = "Select u_name from Users u join Officer_Category c on u.u_CategoryCode=c.OC_ID where c.OC_Name='Circle Incharge' and   u_code=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }

        public string GetCircleName(string code)
        {
            return get_text_data("select CR_NAME from CIRCLE where CR_CODE=" + code + "");
        }
    }
}
