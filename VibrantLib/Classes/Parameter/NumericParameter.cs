using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;

namespace VibrantLib.Classes.Parameter
{
    public class NumericParameter : comman.Comman
    {
        public System.Data.DataTable getPrameterGroup()
        {
            return get_data_set("Select PG_ID ID,PG_Name Name,PG_Remark Remark from PARAMETER_Group").Tables[0];
        }
        public bool AddParameter(string Group, string para, string des, string val)
        {
            return execute_non_query("INSERT INTO Numeric_Parameter (NP_ID,NP_VALUE,NP_GROUP,NP_DES,CR_BY) VALUES(@NP_ID,@NP_VALUE,@NP_GROUP,@NP_DES,@CR_BY)", Parameter("@NP_ID", para.ToString()), Parameter("@NP_VALUE", val.ToString()), Parameter("@NP_GROUP", Group.ToString()), Parameter("@NP_DES", des.ToString()), Parameter("@CR_BY", Constr.currentuser));
        }
        public DataSet GetData()
        {
            return get_data_set("Select NP_ID ID,NP_VALUE VALUE,NP_DES DESCRIPTION,PG_NAME 'Group Name' from Numeric_Parameter join PARAMETER_GROUP on NP_GROUP=PG_ID");
        }

        public bool DeleteData(string code)
        {
            return execute_non_query("Delete from Numeric_Parameter where NP_ID=@code", Parameter("@code", code));
        }

        public bool UpdateParameter(string Group, string para, string des, string val)
        {
            return execute_non_query("Update Numeric_Parameter set NP_VALUE=@NP_VALUE,NP_GROUP=@NP_GROUP,NP_DES=@NP_DES,UP_BY=@UP_BY,UP_DATE=GETDATE() where NP_ID=@NP_ID", Parameter("@NP_ID", para.ToString()), Parameter("@NP_VALUE", val.ToString()), Parameter("@NP_GROUP", Group.ToString()), Parameter("@NP_DES", des.ToString()), Parameter("@UP_BY", Constr.currentuser));
        }

        public string AmountPrinOrNot()
        {
            return get_text_data("select isnull(NP_VALUE,0)NP_VALUE from Numeric_Parameter where NP_ID=4");
        }
    }
}
