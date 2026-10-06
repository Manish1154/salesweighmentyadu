using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes
{
public class Division : comman.Comman
    {
        public Division()
        {
            TableName = "Division";  
        }

        public DataRow selectDivisionById(string DivCode)
        {
            string sql = "Select e.Div_Code,e.Div_Name,e.Div_HinName,e.Div_Description,e.Div_Zone,z.Z_NAME,u.u_code,u.u_name from Division e left outer join ZONE Z on z.Z_CODE = e.Div_Zone left outer join Users u on e.Div_OfficerCode=u.u_code where e.Div_Code='" + DivCode + "' ";  

            return get_data_row( sql);  
        }
        public DataSet selectDivisionAll(string DivCode, string DivName, string DivZone , string DivDiscr,string officername)
        {
            string query = "Select e.Div_Code,e.Div_Name,e.Div_HinName,e.Div_Description,z.Z_NAME ,u.u_name from Division e left outer join ZONE Z on z.Z_CODE = e.Div_Zone  left outer join Users u on e.Div_OfficerCode=u.u_code where isnull(e.Div_Code,'') like @Divcode and isnull(e.Div_Name,'') like @Divname and isnull(z.Z_NAME,'') like @DivZone and isnull(e.Div_Description,'') like @DivDiscr and isnull(u.u_name,'') like @officername ";  
            return get_data_set(query, Parameter("@Divcode", "%" + DivCode.Trim() + "%"), Parameter("@Divname", "%" + DivName.Trim() + "%"), Parameter("@DivZone", "%" + DivZone.Trim() + "%"), Parameter("@DivDiscr", "%" + DivDiscr.Trim() + "%"), Parameter("@officername", "%" + officername.Trim() + "%"));  
        }
        /*
         Div_Cr_by
    Div_up_by
    Div_Cr_Date
    Div_UP_Date
         */
        public void Start(string DivCode, string DivName, string HinName, string DivZone, string DivDiscr, string Div_OfficerCode)
        {
            data.Clear();  
            data.Add("Div_Code", DivCode, true);  
            data.Add("Div_Name", DivName);  
            data.Add("Div_HinName", HinName);  
            data.Add("Div_Zone", DivZone);  
            data.Add("Div_Description", DivDiscr);  
            data.Add("Div_OfficerCode", Div_OfficerCode);
            data.Add("Div_Cr_by", Constr.currentuser);
            data.Add("Div_Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));  

        }
        public void Start(string DivCode, string DivName, string HinName, string DivZone, string DivDiscr, string Div_OfficerCode,bool isupdate)
        {
            data.Clear();
            data.Add("Div_Code", DivCode, true);
            data.Add("Div_Name", DivName);
            data.Add("Div_HinName", HinName);
            data.Add("Div_Zone", DivZone);
            data.Add("Div_Description", DivDiscr);
            data.Add("Div_OfficerCode", Div_OfficerCode);
            data.Add("Div_up_by", Constr.currentuser);
            data.Add("Div_up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }

        public void deleteby(string DivCode)
        {
            data.Clear();  
            data.Add("Div_Code", DivCode, true);  
        }



        public string getDiviName(string code)
        {
            return get_text_data("Select Div_Name from Division where Div_Code=@code", Parameter("@code", code));
        }
    }
}
