using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using VibrantLib.Classes.comman;
using VibrantLib.Model;

namespace VibrantLib.Classes.Tool
{
    public class ConnectToServer:Comman
    {
        public List<ServerHistory> GetServerHistory()
        {
            List<ServerHistory> surverhistory = new List<ServerHistory>();
            try
            {
                //RegistryKey serverregistrykey = Constr.RegistryKey.CreateSubKey("servers");
                //foreach (string server in serverregistrykey.GetSubKeyNames())
                //{

                //    RegistryKey serverregistry = serverregistrykey.OpenSubKey(server);
                //    ServerHistory serverdata = new ServerHistory()
                //    {
                //        Server = serverregistry.GetValue("server").ToString(),
                //        Authentication = serverregistry.GetValue("auth").ToString(),
                //        UserID = serverregistry.GetValue("userid").ToString(),
                //        Password = serverregistry.GetValue("password").ToString()
                //    };
                //    surverhistory.Add(serverdata);
                //}

            }
            catch (Exception ex)
            {

            }

            return surverhistory;
        }
        public bool AddServer(ServerHistory serverdetail)
        {
            //try
            //{
            //    RegistryKey serverRegistryKey = Constr.RegistryKey.CreateSubKey("servers");
            //    string addedsubkey = serverdetail.Server + serverdetail.UserID;
            //    if (addedsubkey != "")
            //    {
            //        serverRegistryKey = serverRegistryKey.CreateSubKey(addedsubkey);
            //        serverRegistryKey.SetValue("server", serverdetail.Server);
            //        serverRegistryKey.SetValue("auth", serverdetail.Authentication);
            //        serverRegistryKey.SetValue("userid", serverdetail.UserID);
            //        serverRegistryKey.SetValue("password", serverdetail.Password);
            //        return true;
            //    }
            //    else
            //    {
            //        return false;
            //    }
            //}
            //catch (Exception ex)
            //{
            //    return false;
            //}
            return false;
        }

    }
}
