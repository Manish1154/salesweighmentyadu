using Microsoft.ApplicationBlocks.Data;  
using System;  
using System.Collections.Generic;  
using System.Data;  
using System.Linq;  
using System.Text;  

namespace VibrantLib.Classes
{
    public class Target : comman.Comman
    {
        public DataSet GetSingleRecordActivity(string T_ACTIVITY)
        {
            string sql = "";  

            sql = "Select A_Name from activity where A_code='" + T_ACTIVITY + "'";  
            
            return get_data_set( sql);  


        }

        public DataSet GetSingleRecord(string T_ID)
        {
            string sql = "";
            if (T_ID != "")
            {
                sql = " select t.T_OFFICER,u.u_name,t.T_ACTIVITY,ac.A_Name,t.T_DAYS,t.T_UNIT,t.T_QTY,t.T_ST_DT,t.T_ENDDT from TARGET t  left outer join activity ac on ac.A_code=t.T_ACTIVITY left outer join Users u  on u.u_code=t.T_OFFICER where T_ID='"+T_ID+"'";  
            }
            else
            {
                sql = " select t.T_OFFICER,u.u_name,t.T_ACTIVITY,ac.A_Name,t.T_DAYS,t.T_UNIT,t.T_QTY,t.T_ST_DT,t.T_ENDDT from TARGET t  left outer join activity ac on ac.A_code=t.T_ACTIVITY left outer join Users u  on u.u_code=t.T_OFFICER";  
            }
            return get_data_set( sql);  


        }
        public DataSet SearchRecord(string Code, string Name, string ActivityName)
        {
            string sql = "";
            sql = " select T_id, t.T_OFFICER,u.u_name,t.T_ACTIVITY,ac.A_Name,t.T_DAYS,t.T_UNIT,t.T_QTY,t.T_ST_DT,t.T_ENDDT from TARGET t  left outer join activity ac on ac.A_code=t.T_ACTIVITY left outer join Users u  on u.u_code=t.T_OFFICER where isnull(t.T_OFFICER,'') like'%" + Code.Trim() + "%' and isnull(u.u_name,'') like'%" + Name.Trim() + "%'  and isnull(ac.A_Name,'') like'%" + ActivityName.Trim() + "%'";                        
            return get_data_set( sql);  
        }
        public void InserData(string T_OFFICER, string T_ACTIVITY, string T_DAYS, string T_UNIT, string T_QTY, DateTime T_ST_DT, DateTime T_ENDDT)
        {
           
            string sql = "";
            sql = "Insert into TARGET(T_OFFICER, T_ACTIVITY, T_DAYS, T_UNIT, T_QTY, T_ST_DT, T_ENDDT)values('" + T_OFFICER + "','" + T_ACTIVITY + "','" + T_DAYS + "','" + T_UNIT + "','" + T_QTY + "','" + T_ST_DT.ToString("MM/dd/yyyy") + "','" + T_ENDDT.ToString("MM/dd/yyyy") + "')";  
           execute_non_query( sql);  
           

        }
        public void UpdateData(string T_OFFICER, string T_ACTIVITY, string T_DAYS, string T_UNIT, string T_QTY, DateTime T_ST_DT, DateTime T_ENDDT,string ID)
        {

            string sql = "";
            sql = "update TARGET set  T_DAYS='" + T_DAYS + "',T_UNIT='" + T_UNIT + "',T_QTY='" + T_QTY + "',T_ST_DT='" + T_ST_DT.ToString("MM/dd/yyyy") + "',T_ENDDT='" + T_ENDDT.ToString("MM/dd/yyyy") + "', T_OFFICER='" + T_OFFICER + "', T_ACTIVITY='" + T_ACTIVITY + "' where T_ID='" + ID + "'";  
           execute_non_query( sql);  
          
        }
     /*   public void UpdateDataTargetEntry(string T_OFFICER, string T_ACTIVITY, string T_DAYS, string T_UNIT, string T_QTY, string T_ST_DT)
        {

            string sql = "";  
            sql = "update TARGET set  T_DAYS='" + T_DAYS + "',T_UNIT='" + T_UNIT + "',T_QTY='" + T_QTY + "',T_ST_DT='" + T_ST_DT + "' where T_OFFICER='" + T_OFFICER + "' and T_ACTIVITY='" + T_ACTIVITY + "'";  
           execute_non_query( sql);  

        }*/
        public void Deletedata(string T_ID)
        {
            string sql = "";  
            sql = "Delete from TARGET  where T_ID='"+T_ID+"'";  
           execute_non_query( sql);  
        }

        public string GetOfName(string ID)
        {
            return get_text_data("Select u_name from Users u join Officer_Category c on u.u_CategoryCode=c.OC_ID where c.OC_Name='Officer' and u.u_code='"+ID+"'");  
        }
    }
}
