using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VibrantLib.Classes;
using VibrantLib.Classes.comman;

namespace VibrantLib.Parameters
{
    public class ParameterGroup:Comman
    {

        public int InsertGroup(string Name, string Remark)
        {
            string query = "INSERT INTO PARAMETER_Group(PG_Name,PG_Remark, CR_BY)values(@Name,@Remark,@user)";
            if(execute_non_query( query, Parameter("@Name", Name), Parameter("@Remark", Remark), Parameter("@user", Constr.currentuser)))
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }

        public DataSet GetData()
        {
            return get_data_set("Select PG_ID ID,PG_Name Name,PG_Remark Remark from PARAMETER_Group");
        }

        public bool DeleteData(string code)
        {
            string query = "delete from PARAMETER_Group where PG_ID=@ID";
            return execute_non_query( query, Parameter("@ID", code));
        }

        public int UpdateTyping(string ID, string Name, string Remark)
        {
            string query = "Update PARAMETER_Group set PG_Name=@Name,PG_Remark=@Remark,UP_DATE=GETDATE(), UP_BY=@user where PG_ID=@ID";
            if(execute_non_query( query, Parameter("@Name", Name), Parameter("@Remark", Remark), Parameter("@user", Constr.currentuser), Parameter("@ID", ID)))
            {
                return 1;
            }
            else
            {
                return 0;
            }
        }
    }
}
