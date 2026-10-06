using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;

namespace VibrantLib.Classes
{
  public  class Transporter:Comman
    {
        public Transporter()
        {
            TableName = "Transporter";  
        }
        public System.Data.DataTable get_grid_data(string code, string name, string description)
        {
            string query = "Select TR_CODE, TR_NAME, TR_HINDINAME,TR_FATHER,TR_Phone, TR_DESCRIPTION from Transporter where isnull(TR_CODE,'') like @code and isnull(TR_NAME,'') like @name  and isnull(TR_DESCRIPTION,'') like @discription ";  
            return get_data_set(query, Parameter("@code", "%" + code.Trim() + "%"), Parameter("@name", "%" + name.Trim() + "%"), Parameter("@discription", "%" + description.Trim() + "%")).Tables[0];  
        }

        public void start(string code,string name,string hindiname,string Description,string Father,string Phone,bool Is_Update)
        {
            data.Clear();
            data.Add("TR_CODE", code, true);
            data.Add("TR_NAME", name);
            data.Add("TR_HINDINAME", hindiname);
            data.Add("TR_DESCRIPTION", Description);
            data.Add("TR_FATHER", Father);
            data.Add("TR_Phone", Phone);
            if (Is_Update)
            {
                data.Add("TR_UP_BY", Constr.currentuser);
                data.Add("TR_UP_DATE", true);
            }
            else
            {
                data.Add("TR_CR_BY", Constr.currentuser);
                data.Add("TR_CR_DATE", true);
            }
        }
        public void start(string code)
        {
            data.Clear();
            data.Add("TR_CODE", code, true);  
            

        }

        public DataRow get_single_record(string code)
        {
            string query = "Select TR_CODE, TR_NAME, TR_HINDINAME, TR_DESCRIPTION,TR_FATHER,TR_Phone from Transporter where TR_CODE=@code";  
            return get_data_row(query, Parameter("@code", code));  
        }
        
        public string GetTransportName(string TransporCode)
        {
            return oracle.OracleDb.get_String("Select tp_Name from VIB_TRANS where tp_code='" + TransporCode + "'",Constr.constr);
        }
        public string GetLoaderName(string LoaderCode)
        {
            return oracle.OracleDb.get_String("Select ld_Name from VIB_LOADER where ld_code='" + LoaderCode + "'", Constr.constr);
        }



    }
}
