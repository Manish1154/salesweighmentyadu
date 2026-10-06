using Microsoft.ApplicationBlocks.Data;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;


namespace VibrantLib.Classes
{
  public  class Historycl :comman.Comman
    {
       public Historycl()
        {
            TableName = "HISTORY";
        }



       //public string getvillName(string p)
       //{
       //    return get_text_data("Select v_name from History where v_code=@code", Parameter("@code", code));
       //}




       public DataTable Getstudent(  string village,string grower)
       {
           return get_data_set("select    H_ID,H_Year,H_EarlySup,H_GenralSup,H_RejectSup,H_Seed,H_Early_Area,H_Genral_Area,H_Rejected_Area from  HISTORY where H_Village='" + village + "'and H_Grower='" + grower + "' ").Tables[0];
       }


       public void insertdata(string vill, string grow, string name, string roll, string address, string month, string fee, string total, string garea, string rarea)
       {
           data.Clear();
           data.Add("H_Village", vill);
           data.Add("H_Grower", grow);
           data.Add("H_Year", name);
           data.Add("H_EarlySup", roll);
           data.Add("H_GenralSup", address);
           data.Add("H_Seed", month);
           //data.Add("H_Oth_Sup", "0");
           data.Add("H_RejectSup", fee);        
           data.Add("H_Early_Area", total);
           data.Add("H_Genral_Area", garea);
           data.Add("H_Rejected_Area", rarea);
           //data.Add("H_Bonding_Area", "0");
          
         
         
           
       
       }

       public void insertdata(string name, string roll, string address, string fee, string month, string total, string garea, string rarea,string H_ID)
       {
           data.Clear();
           data.Add("H_Year", name,true);
           data.Add("H_EarlySup", roll);
           data.Add("H_GenralSup", address);
           data.Add("H_RejectSup", fee);
           data.Add("H_Seed", month);
           data.Add("H_Early_Area", total);
           data.Add("H_Genral_Area", garea);
           data.Add("H_Rejected_Area", rarea);
           data.Add("H_ID", H_ID, true);
       }

      

       public int checkdata(string txtstdname)
       {
           return Convert.ToInt32(get_text_data("select count(1) from History where H_Year='" + txtstdname + "' "));
       }



      

       //public object getvillname(string p)
       //{
       //   return get_text_data("select v_name from Village where v_code='"+p+"'");
       //}

       public DataTable GetDataOnYear(string Vill,string Grower,string Year)
       {
           return get_data_set("select H_Year,H_EarlySup,H_GenralSup,H_RejectSup,H_Seed,H_Early_Area,H_Genral_Area,H_Rejected_Area,H_ID from  HISTORY where H_Village=" + Vill + " and H_Grower=" + Grower + " and  H_Year="+Year+" ").Tables[0];
       }

       public string getgrowername(string p)
       {
           return get_text_data("select g_name from Grower where g_code='" + p + "'");
       }

       public string getvillagename(string p)
       {
           return get_text_data("select v_name from Village where v_code='" + p + "'");
       }











    }
}
