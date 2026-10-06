using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;

namespace VibrantLib.Classes
{
    public class CaneType : Comman
    {
        public CaneType()
        {
            TableName = "CalSettingc";
        }
        public System.Data.DataTable getCaneType()
        {
            string query = "Select code,name from Cane_type where code>0";
            return get_data_set(query).Tables[0];
        }
     
        public System.Data.DataTable getActivity_type()
        {
            string query = "Select a1.at_category,(Select top 1 at_name from Activity_type a2 where a2.at_category=a1.at_category)at_name from Activity_type a1 where a1.at_category>0 group  by a1.at_category";
            return get_data_set(query).Tables[0];
        }
        public System.Data.DataTable getGridData()
        {
            string query = "Select ID, Name, CaneType Category, Category CaneType, InTwoPart from CalSettingc";
            return get_data_set(query).Tables[0];
        }
        public void Start(string Name, string CaneType, string Category, string InTwoPart)
        {
            data.Clear();
            data.Add("Name", Name);
            data.Add("category", CaneType);
            data.Add("canetype", Category);
            data.Add("InTwoPart", InTwoPart);
        }
        public void Start(string id, string Name, string CaneType, string Category, string InTwoPart)
        {
            data.Clear();
            data.Add("ID", id, true);
            data.Add("Name", Name);
            data.Add("category", CaneType);
            data.Add("canetype", Category);
            data.Add("InTwoPart", InTwoPart);
        }
        public bool DeleteData(string ID)
        {
            string query = "delete from CalSettingc where ID=@ID";
            return execute_non_query(query, Parameter("@ID", ID));
        }
        public DataRow getDataRow(string ID)
        {
            return get_data_row("Select ID, Name, CaneType, Category, InTwoPart from CalSettingc where ID=@ID", Parameter("@ID", ID));
        }

        public string GetName(string ctype)
        {
            try
            {
                string query = "select name from cane_type where code=@code";
                return get_text_data(query, Parameter("code", ctype));
            }
            catch (Exception ex)
            {
                
                return null;
            }
        }

        public DataTable GetCaneType()
        {
            return get_data_set("Select Code ,Name from cane_type").Tables[0];
        }
        
    }
}
