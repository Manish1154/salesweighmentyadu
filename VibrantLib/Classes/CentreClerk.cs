using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VibrantLib.Classes.comman;
using sql_san;

namespace VibrantLib.Classes
{
    /// <summary>
    /// created => 2016-9-15
    /// class for mapping clerk and centre
    /// </summary>
 

    public class CentreClerk:Comman
    {
        public CentreClerk()
        {
            TableName = "centreclerk";
        }
        public void start(string centre,string clerk)
        {
            // clean data
            data.Clear();
            // adding data to table 
            data.Add("cc_centre", centre);
            data.Add("cc_clerk", clerk);
            data.Add("cr_by", Constr.currentuser);
        }

        public void start(string id,string centre, string clerk)
        {
            // clean data
            data.Clear();
            // add Primary key 
            data.Add("cc_id", id,true);
            // adding data to table 
            data.Add("cc_centre", centre);
            data.Add("cc_clerk", clerk);
            data.Add("up_by", Constr.currentuser);
        }

        public DataTable GetGridData()
        {
            DataTable griddata = null;
            DataSet dataset = get_data_set("select cc_id id,cc_centre centre,c_name centrename,cc_clerk clerk,u_name clerkname from CentreClerk left join centre on c_code=cc_centre join VisplMain.dbo.users on cc_clerk=u_code");
            if(dataset!=null && dataset.Tables.Count>0)
            {
                griddata = dataset.Tables[0];
            }
            return griddata;
        }

        public void start(string CentreClerkID)
        {
            // clean data
            data.Clear();
            // add Primary key 
            data.Add("cc_id", CentreClerkID, true);
            
        }

        public bool IsCentreExist(string CentreCode)
        {
            bool flag = false;
            string centre = get_text_data("select cc_centre from centreclerk where cc_centre=@centre", Parameter("centre", CentreCode));
            if(centre!="")
            {
                flag = true;
            }
            return flag;
        }

        public DataRow GetRecordByCentre(string CentreCode)
        {
            DataRow dr = get_data_row("select cc_id,cc_centre,cc_clerk from centreclerk where cc_centre=@centre", Parameter("centre", CentreCode));
            return dr;
        }

       
    }
}
