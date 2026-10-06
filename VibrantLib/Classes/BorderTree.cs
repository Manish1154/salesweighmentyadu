using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;

using sql_san;

namespace VibrantLib.Classes
{
   public class BorderTree :comman.Comman
    {
       public BorderTree()
        {
            TableName = "BorderTree";  
        }

        public DataRow selectBroderTreeById(string BCode)
        {
            string sql = "Select Bd_code,Bd_Name,Bd_HName,Bd_Discription from BorderTree where Bd_Code='"+BCode+"' ";  

            return get_data_row( sql);  
        }
        public DataSet selectBroderTreeAll(string BCode, string BName, string BDiscription)
        {
            string query = "Select Bd_code,Bd_Name,Bd_HName,Bd_Discription from BorderTree where isnull(Bd_code,'') like @BCode and isnull(Bd_Name,'') like @BName and isnull(Bd_Discription,'') like @BDiscription ";
            return get_data_set(query, Parameter("@BCode", "%" + BCode.Trim() + "%"), Parameter("@BName", "%" + BName.Trim() + "%"), Parameter("@BDiscription", "%" + BDiscription.Trim() + "%"));  
        }

        public void Start(string BCode, string BName, string BHName, string BDiscription)
        {            
            data.Clear();
            data.Add("Bd_code", BCode, true);
            data.Add("Bd_Name", BName);
            data.Add("Bd_HName", BHName);
            data.Add("Bd_Discription", BDiscription);
            data.Add("Cr_by", Constr.currentuser);
            data.Add("Cr_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void Start(string BCode, string BName, string BHName, string BDiscription,bool isupdate)
        {
            
            data.Clear();
            data.Add("Bd_code", BCode, true);
            data.Add("Bd_Name", BName);
            data.Add("Bd_HName", BHName);
            data.Add("Bd_Discription", BDiscription);
            data.Add("up_by", Constr.currentuser);
            data.Add("up_Date", Constr.getDateTime().ToString("MM/dd/yyyy HH:mm:ss"));
        }
        public void deleteby(string BCode)
        {
            data.Clear();
            data.Add("Bd_code", BCode, true);  
        }

       public string getBName(string BCode)
        {
            return get_text_data("select Bd_Name from BorderTree where Bd_Code=@BCode",Parameter("@BCode",BCode));
        }
    }
}
