using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using Microsoft.ApplicationBlocks.Data;
using System.Data.SqlClient;
using VibrantLib.utility;
using sql_san;
using System.Windows.Forms;


namespace VibrantLib.Classes
{
    public class Seasoncl: comman.Comman
    {
        public Seasoncl()
        {
            TableName = "Databases";
            ConIndex = 1;

        }


        //public bool start(string name, string roll, string address, string fee, string month)
        //{
        //    //data.Clear();
        //    //data.Add("Season", name);
        //    //data.Add("ServerIP", roll);
        //    //data.Add("DatabaseName", address);
        //    //data.Add("UserName", fee);
        //    ////data.Add("Password", "cast('" + month + "' as varbinary)"); 
        //    bool s = false;
        //    string sql = "";
        //    // sql = "update  Databases Set  LastDB='" + 0 + "' where LastDB= '" + 1 + "'";
        //    sql = "Insert into Databases (Season,ServerIP,DatabaseName,UserName,Password) values('" + name + "','" + roll + "','" + address + "','" + fee + "',cast('" + month + "'as varbinary))";

        //    SqlHelper.ExecuteReader(connectionpool.sqlpool[ConIndex], CommandType.Text, sql);
        //    s = true;
        //    return s;
  

        //}

        public void start(string name, string roll, string address, string fee, string month,string ID, bool isUpdated)
        {
            //data.Clear();
            //data.Add("Season", name);
            //data.Add("ServerIP", roll);
            //data.Add("DatabaseName", address);
            //data.Add("UserName", fee);
            //data.Add("Password", month);
            //data.Add("ID", ID, true);
        }


        public int checkdata(string p1, string p2)
        {         
            return Convert.ToInt32(get_text_data("select count(1) from Databases where Season='" + p1 + "' and DatabaseName = '" + p2 + "' or Season = '" + p1 + "'"));
        }

        public void Deleteby(String ID)
        {
            data.Clear();
            data.Add("ID", ID, true);
        }

        

        public DataTable Getstudent()
        {
            return get_data_set("Select data =Season+'       '+DatabaseName from Databases").Tables[0];
        }
    }
}
