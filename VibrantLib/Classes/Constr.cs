using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Configuration;
using System.Collections.Specialized;
using VibrantLib.Classes.comman;
using System.Data;
using VibrantLib.Model;
using System.Data.SqlClient;
using sql_san;
using Microsoft.Win32;

namespace VibrantLib.Classes
{
    public class Constr : Comman
    {


        public static string constr
        {
            get;
            set;
        }
        public static string Mainconstr
        {
            get;
            set;
        }
        public static SqlConnection TransCon { get; set; }
        public static string currentuser { get; set; }
        public static string UserName { get; set; }
        public static string EXEDate { get; set; }
        public static User user { get; set; }
        public static List<formaction> UserActions { get; set; }
        public static int PassControl { get; set; }
        public static string PassControlValue { get; set; }
        public static string currentuserName { get; set; }
        public static string DatabaseName { get; set; }
        public static DateTime logintime { get; set; }
        public static string CurrentFormName { get; set; }
        public static string ComPort { get; set; }
       

        public static int Unit { get; set; }

        //public DataRow ServerDetails()
        //{
        //    return oracle.OracleDb.get_Table("Select S_IMGPATH,S_URLID,S_URLPass from Season", Constr.constr).Rows[0];
        //}

        public static DateTime getDateTime()
        {           
            string D =  oracle.OracleDb.get_String("Select getdate()", Constr.constr);
            DateTime d;
            if (D == "")
                d = DateTime.Now;
            else
                d = DateTime.Parse(D);
            return d;

        }
        public static DateTime getDateTimeWL()
        {
            string D = oracle.OracleDb.get_StringWL("Select getdate()", Constr.constr);
            DateTime d;
            if (D == "")
                d = DateTime.Now;
            else
                d = DateTime.Parse(D);
            return d;

        }


        public static string PrintPort { get; set; }

        //public static Microsoft.Win32.RegistryKey RegistryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software").CreateSubKey("Microsoft").CreateSubKey("Feeds");

        internal static string GetGateCode()
        {
            efconn db = new efconn();
            return db.Seasons.Select(s => s.S_SGT_Cd).FirstOrDefault().ToString();
        }


        
    }
}
