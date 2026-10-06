using System;  
using System.Collections.Generic;  
using System.Linq;  
using System.Text;  
using Microsoft.ApplicationBlocks.Data;  
using System.Data.SqlClient;  
using System.Data;  


namespace VibrantLib.Classes.Activity
{
public class DailyProgressActivity:comman.Comman
    {
        public DailyProgressActivity()
        {
            
        }

        public void Start(string Repno,string reportdate,string acdo,string activity,string village,string grower,string variety,string quantity,string type,string remark)
        {
            data.Clear();  
            data.Add("RepNo", Repno,true);  
            data.Add("Report_date", reportdate);  
            data.Add("acdo", acdo);  
            data.Add("activity",activity );  
            data.Add("village",village );  
            data.Add("Grower", grower);  
            data.Add("Variety", variety);  
            data.Add("quantity",quantity );  
            data.Add("type", type);  
            data.Add("remark", remark);  
        }
        public void Start(string Repno)
        {
            data.Clear();  
            data.Add("RepNo", Repno, true);  
           
        }

        //public DataSet selectDailyActivity(string Code, string Name, string Value)
        //{
        //    string sql = "select RepNo,Report_Date,ACDO,u.u_name as ACDOName,Activity,a.A_Name as ActivityName,Village,v.V_name as VillageName,Grower, g.g_name as GrowerName,Variety,vr.vr_name as VarietyName,Type,ct.name as TypeName,Quantity,Remark from DailyActivity da join Village v on da.village=v.v_code join grower g on da.grower=g.g_code join users u on da.acdo=u.u_code  join activity a on da.activity=A_Code join Variety vr on da.variety=vr.vr_code join Cane_Type ct on da.Type=ct.Code where RepNo LIKE @repno and ACDO LIKE @acdo and Activity Like @activity";  
        //    return get_data_set( sql, new SqlParameter("repno", "%" + Code + "%"), new SqlParameter("acdo", "%" + Name + "%"), new SqlParameter("activity", "%" + Value + "%"));  
         
        //}

        public DataRow SelectdailyActivityByid(string RepNo)
        {
            string sql = "select *  from DailyActivity where RepNo='" + RepNo + "'";  
            return get_data_row( sql);  

            
        }
    }
}
