using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using VibrantLib.Model;

namespace VibrantLib.Classes
{
    public class ServerConnection:comman.Comman
    {
        public bool SaveServerConnection(string server,string userid,string password)
        {
            try
            {
                RegistryKey RegistryKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey("Software").CreateSubKey("Microsoft").CreateSubKey("Vib");
                RegistryKey.SetValue("server", server);
                RegistryKey.SetValue("userid", userid);
                RegistryKey.SetValue("password", password);
                RegistryKey.Close();
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
            

        }
        public MainServerConnection ReadServerConnection()
        {
            try
            {
                RegistryKey RegistryKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey("Software").OpenSubKey("Microsoft").OpenSubKey("Vib");
                MainServerConnection con = new MainServerConnection() { 
                  Server=  RegistryKey.GetValue("server","").ToString(),
                  UserID=  RegistryKey.GetValue("userid", "").ToString(),
                  Password=  RegistryKey.GetValue("password", "").ToString()
                };
                
                RegistryKey.Close();
                return con;
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public MDatabase ReadUserDatabase(string user, string dbdid)
        {
            try
            {
                // get user database or get current database
                Clerks clerk = new Clerks();
                clerk.ConIndex = 0;
                if(clerk.IsUserExist(user))
                {
                    UserDatabases userdatabase=new UserDatabases();
                    return userdatabase.GetActiveDatabaseForUser(dbdid);
                    
                }
                else
                {
                    utility.utility.LibraryErrorMsg = "User Not Exist";
                    return null;
                }
            }
            catch (Exception ex)
            {
                utility.utility.LibraryErrorMsg = ex.Message;
                return null;
            }
        }
    }
}
