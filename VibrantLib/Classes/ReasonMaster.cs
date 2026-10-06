using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  

namespace VibrantLib.Classes
{
public class ReasonMaster :comman.Comman
    {
        public ReasonMaster()
        {
        }

        public DataRow selectReasionById(string ReCode)
        {
            string sql = "select re_code,re_name,re_hname,re_description from reason where re_code='" + ReCode + "' ";  

            return get_data_row( sql);  
        }
        public DataSet selectReasionAll(string ReCode, string ReName)
        {
            string query = "select re_code,re_name,re_hname,re_description from reason where isnull(re_code,'') like @Recode and isnull(re_name,'') like @Rename ";  
            return get_data_set(query, Parameter("@Recode", "%" + ReCode.Trim() + "%"), Parameter("@Rename", "%" + ReName.Trim() + "%"));  
        }

        public void Start(string ReCode, string ReName, string HinName, string Description)
        {
            data.Clear();  
            data.Add("re_code", ReCode, true);  
            data.Add("re_name", ReName);  
            data.Add("re_hname", HinName);  
            data.Add("re_description", Description);  

        }

        public void deleteby(string ReCode)
        {
            data.Clear();  
            data.Add("re_code", ReCode, true);  
        }

        public string GetReasonName(string ReasonCode)
        {
            return get_text_data("Select re_name from dbo.reason where re_code=@TrCode", Parameter("TrCode", ReasonCode));

        }
    }
}
