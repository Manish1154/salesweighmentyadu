using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;

namespace VibrantLib.Classes
{
    public class SystemInfo
    {
        public static string GetHostName()
        {
            string HostName = "";
            try
            {
                HostName = System.Net.Dns.GetHostName().ToString();
                return HostName;
            }
            catch (Exception ex)
            {
                return "";
            }

        }

        public static string GetLocalIPAddress()
        {
            string LocalIp = "";
            try
            {
                IPHostEntry hostEntry = Dns.GetHostEntry(Dns.GetHostName());
                IPAddress currentIpAddress = hostEntry.AddressList.FirstOrDefault(address => address.AddressFamily == AddressFamily.InterNetwork);
                LocalIp = currentIpAddress.ToString();
                return LocalIp;
            }
            catch (Exception ex)
            {
                return "";
            }


        }
        public static string GetMACAddress()
        {
            string sMacAddress = "";
            try
            {
                NetworkInterface[] nics = NetworkInterface.GetAllNetworkInterfaces();
                sMacAddress = string.Empty;
                foreach (NetworkInterface adapter in nics)
                {
                    if (sMacAddress == String.Empty)
                    {
                        IPInterfaceProperties properties = adapter.GetIPProperties();
                        sMacAddress = adapter.GetPhysicalAddress().ToString();
                    }
                }
                return sMacAddress;
            }
            catch (Exception)
            {
                return sMacAddress;
            }

        }

        public static string GetCPUID()
        {
            string ID = "Demo";
            try
            {
                ManagementObjectCollection mbsList = null;
                ManagementObjectSearcher mbs = new ManagementObjectSearcher("Select * From Win32_processor");
                mbsList = mbs.Get();                
                foreach (ManagementObject mo in mbsList)
                {
                    ID = mo["ProcessorID"].ToString();
                }
                return ID;
            }
            catch (Exception ex)
            {

            }
            return ID;


        }
        public static string HDID()
        {
            string id = "Not Found";
            try
            {
                ManagementObject dsk = new ManagementObject(@"win32_logicaldisk.deviceid=""c:""");
                dsk.Get();
                 id = dsk["VolumeSerialNumber"].ToString();
            }
            catch (Exception)
            {
            }
           
            return id;
        }
        public static string GetComputer_InternetIP()
        {
            //string result = "";
            //try
            //{
            //    WebRequest request = WebRequest.Create("https://www.myip.com/");
            //    WebResponse response = request.GetResponse();
            //    StreamReader stream = new StreamReader(response.GetResponseStream());
            //    string ipAddress = stream.ReadToEnd();
            //    ipAddress = Regex.Replace(ipAddress, @"\s+", string.Empty);
            //    int pFrom = ipAddress.IndexOf("<spanid=\"ip\">");
            //    int pTo = ipAddress.LastIndexOf("</span><button");
            //    result = ipAddress.Substring(pFrom + 13, pTo - (pFrom + 13));
            //    return result;
            //}
            //catch (Exception ex)
            //{
            //    return result;
            //}
            return "0";
        }
    }
}
